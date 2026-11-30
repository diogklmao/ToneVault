using System.ComponentModel.DataAnnotations;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ToneVault.Data;
using ToneVault.Models;
using ToneVault.ViewModels;

namespace ToneVault.Services;

/// <summary>
/// Database-backed operations for the catalogue, personal library and favorites.
/// Controllers stay thin; validation and effect-chain reconciliation live here.
/// </summary>
public class PresetService : IPresetService
{
    private const int MaxEffects = 12;
    private const int MaxParametersPerEffect = 20;

    private static readonly JsonSerializerOptions ParameterJsonOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly ToneVaultDbContext _db;

    public PresetService(ToneVaultDbContext db)
    {
        _db = db;
    }

    public Task<List<Preset>> GetUniverseAsync(CancellationToken cancellationToken) =>
        DetailsQuery().OrderBy(preset => preset.Id).ToListAsync(cancellationToken);

    public Task<PresetListViewModel> GetAlbumTonesAsync(
        PresetQuery query,
        CancellationToken cancellationToken = default) =>
        BuildListAsync(PresetCollectionScope.AlbumTones, query, cancellationToken);

    public Task<PresetListViewModel> GetLibraryAsync(
        PresetQuery query,
        CancellationToken cancellationToken = default) =>
        BuildListAsync(PresetCollectionScope.Library, query, cancellationToken);

    public Task<PresetListViewModel> GetFavoritesAsync(
        PresetQuery query,
        CancellationToken cancellationToken = default) =>
        BuildListAsync(PresetCollectionScope.Favorites, query, cancellationToken);

    public Task<Preset?> GetAlbumToneAsync(int id, CancellationToken cancellationToken = default) =>
        DetailsQuery()
            .FirstOrDefaultAsync(
                preset => preset.Id == id && preset.Source == PresetSource.AlbumTone,
                cancellationToken);

    public Task<Preset?> GetUserPresetAsync(int id, CancellationToken cancellationToken = default) =>
        DetailsQuery()
            .FirstOrDefaultAsync(
                preset => preset.Id == id && preset.Source == PresetSource.UserPreset,
                cancellationToken);

    public async Task<PresetEditorViewModel> CreateEditorAsync(CancellationToken cancellationToken = default)
    {
        return new PresetEditorViewModel
        {
            EffectSuggestions = await GetEffectSuggestionsAsync(cancellationToken)
        };
    }

    public async Task<PresetEditorViewModel?> GetEditorAsync(int id, CancellationToken cancellationToken = default)
    {
        var preset = await _db.Presets
            .AsNoTracking()
            .Include(item => item.Album)
            .Include(item => item.Effects)
                .ThenInclude(presetEffect => presetEffect.Effect)
            .FirstOrDefaultAsync(
                item => item.Id == id && item.Source == PresetSource.UserPreset,
                cancellationToken);

        if (preset is null)
        {
            return null;
        }

        return new PresetEditorViewModel
        {
            Id = preset.Id,
            Name = preset.Name,
            Artist = preset.Artist ?? preset.Album?.Artist ?? string.Empty,
            AlbumTitle = preset.AlbumTitle ?? preset.Album?.Title,
            SongReference = preset.SongReference,
            Category = preset.Category,
            Description = preset.Description,
            Guitar = preset.Guitar,
            Tuning = preset.Tuning,
            Amplifier = preset.Amplifier,
            Cabinet = preset.Cabinet,
            Gain = preset.Gain,
            Bass = preset.Bass,
            Mid = preset.Mid,
            Treble = preset.Treble,
            Presence = preset.Presence,
            Volume = preset.Volume,
            AdditionalParameters = preset.AdditionalParameters,
            Notes = preset.Notes,
            Effects = preset.Effects
                .OrderBy(item => item.Position)
                .Select(item => new EffectEditorViewModel
                {
                    Name = item.Effect.Name,
                    Type = item.Effect.Type,
                    IsEnabled = item.IsEnabled,
                    Parameters = item.Parameters
                        .Select(parameter => new EffectParameterViewModel
                        {
                            Key = parameter.Key,
                            Value = parameter.Value
                        })
                        .ToList()
                })
                .ToList(),
            EffectSuggestions = await GetEffectSuggestionsAsync(cancellationToken)
        };
    }

    public async Task<IReadOnlyList<string>> GetEffectSuggestionsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _db.Effects
            .AsNoTracking()
            .OrderBy(effect => effect.Name)
            .Select(effect => effect.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Preset> CreateAsync(
        PresetEditorViewModel model,
        CancellationToken cancellationToken = default)
    {
        ValidateEditor(model);

        var now = DateTime.UtcNow;
        var preset = new Preset
        {
            Source = PresetSource.UserPreset,
            IsFavorite = false,
            IsFeatured = false,
            CreatedAt = now,
            UpdatedAt = now
        };

        ApplyEditor(preset, model);
        await AddEffectsAsync(preset, model.Effects, cancellationToken);

        _db.Presets.Add(preset);
        await _db.SaveChangesAsync(cancellationToken);

        return preset;
    }

    public async Task<Preset?> UpdateAsync(
        int id,
        PresetEditorViewModel model,
        CancellationToken cancellationToken = default)
    {
        ValidateEditor(model);

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var preset = await _db.Presets.FirstOrDefaultAsync(
            item => item.Id == id && item.Source == PresetSource.UserPreset,
            cancellationToken);

        if (preset is null)
        {
            return null;
        }

        ApplyEditor(preset, model);
        preset.UpdatedAt = DateTime.UtcNow;

        // Persist the scalar edits and remove the old chain first so the unique
        // (PresetId, Position) index cannot clash with the replacement rows.
        await _db.SaveChangesAsync(cancellationToken);
        await _db.PresetEffects
            .Where(effect => effect.PresetId == id)
            .ExecuteDeleteAsync(cancellationToken);

        await AddEffectsAsync(preset, model.Effects, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return preset;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var preset = await _db.Presets
            .Include(item => item.Effects)
            .FirstOrDefaultAsync(
                item => item.Id == id && item.Source == PresetSource.UserPreset,
                cancellationToken);

        if (preset is null)
        {
            return false;
        }

        _db.Presets.Remove(preset);
        await _db.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool?> ToggleFavoriteAsync(int id, CancellationToken cancellationToken = default)
    {
        var preset = await _db.Presets.FirstOrDefaultAsync(
            item => item.Id == id,
            cancellationToken);

        if (preset is null)
        {
            return null;
        }

        preset.IsFavorite = !preset.IsFavorite;
        await _db.SaveChangesAsync(cancellationToken);

        return preset.IsFavorite;
    }

    public async Task<Preset?> SaveAlbumToneToLibraryAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var source = await DetailsQuery()
            .FirstOrDefaultAsync(
                item => item.Id == id && item.Source == PresetSource.AlbumTone,
                cancellationToken);

        if (source is null)
        {
            return null;
        }

        var now = DateTime.UtcNow;
        var copy = new Preset
        {
            Name = source.Name,
            Description = source.Description,
            Artist = source.Album?.Artist ?? source.Artist,
            AlbumTitle = source.Album?.Title ?? source.AlbumTitle,
            SongReference = source.SongReference,
            Category = source.Category,
            Source = PresetSource.UserPreset,
            Guitar = source.Guitar,
            Tuning = source.Tuning,
            Amplifier = source.Amplifier,
            Cabinet = source.Cabinet,
            Gain = source.Gain,
            Bass = source.Bass,
            Mid = source.Mid,
            Treble = source.Treble,
            Presence = source.Presence,
            Volume = source.Volume,
            AdditionalParameters = source.AdditionalParameters,
            Notes = source.Notes,
            IsFavorite = false,
            IsFeatured = false,
            CreatedAt = now,
            UpdatedAt = now
        };

        foreach (var presetEffect in source.Effects.OrderBy(item => item.Position))
        {
            copy.Effects.Add(new PresetEffect
            {
                Position = presetEffect.Position,
                EffectId = presetEffect.EffectId,
                IsEnabled = presetEffect.IsEnabled,
                ParametersJson = presetEffect.ParametersJson
            });
        }

        _db.Presets.Add(copy);
        await _db.SaveChangesAsync(cancellationToken);

        return copy;
    }

    private async Task<PresetListViewModel> BuildListAsync(
        PresetCollectionScope scope,
        PresetQuery query,
        CancellationToken cancellationToken)
    {
        IQueryable<Preset> baseQuery = _db.Presets.AsNoTracking();

        baseQuery = scope switch
        {
            PresetCollectionScope.AlbumTones => baseQuery.Where(
                preset => preset.Source == PresetSource.AlbumTone),
            PresetCollectionScope.Library => baseQuery.Where(
                preset => preset.Source == PresetSource.UserPreset),
            PresetCollectionScope.Favorites => baseQuery.Where(
                preset => preset.IsFavorite),
            _ => baseQuery
        };

        var totalCount = await baseQuery.CountAsync(cancellationToken);

        var groupedCounts = await baseQuery
            .GroupBy(preset => preset.Category)
            .Select(group => new { Category = group.Key, Count = group.Count() })
            .ToListAsync(cancellationToken);

        var categoryCounts = groupedCounts
            .Select(item => new CategoryCount(item.Category, item.Count))
            .OrderBy(item => item.Category)
            .ToList();

        var artistValues = await baseQuery
            .Select(preset => preset.Album != null ? preset.Album.Artist : preset.Artist)
            .Where(value => value != null)
            .Distinct()
            .ToListAsync(cancellationToken);

        var artists = artistValues
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Select(value => value!)
            .OrderBy(value => value, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var albumValues = await baseQuery
            .Select(preset => preset.Album != null ? preset.Album.Title : preset.AlbumTitle)
            .Where(value => value != null)
            .Distinct()
            .ToListAsync(cancellationToken);

        var albums = albumValues
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Select(value => value!)
            .OrderBy(value => value, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var filtered = baseQuery;

        var term = query.Search?.Trim();
        if (!string.IsNullOrWhiteSpace(term))
        {
            // SQLite LIKE is case-insensitive for ASCII, unlike instr(), so the
            // catalogue search behaves as users expect for names and albums.
            var pattern = $"%{EscapeLike(term)}%";

            filtered = filtered.Where(preset =>
                EF.Functions.Like(preset.Name, pattern, "\\") ||
                (preset.Artist != null && EF.Functions.Like(preset.Artist, pattern, "\\")) ||
                (preset.AlbumTitle != null && EF.Functions.Like(preset.AlbumTitle, pattern, "\\")) ||
                (preset.SongReference != null && EF.Functions.Like(preset.SongReference, pattern, "\\")) ||
                (preset.Album != null &&
                 (EF.Functions.Like(preset.Album.Artist, pattern, "\\") ||
                  EF.Functions.Like(preset.Album.Title, pattern, "\\"))));
        }

        if (query.Category is not null)
        {
            filtered = filtered.Where(preset => preset.Category == query.Category);
        }

        var artistFilter = query.Artist?.Trim();
        if (!string.IsNullOrWhiteSpace(artistFilter))
        {
            filtered = filtered.Where(preset =>
                (preset.Album != null ? preset.Album.Artist : preset.Artist) == artistFilter);
        }

        var albumFilter = query.Album?.Trim();
        if (!string.IsNullOrWhiteSpace(albumFilter))
        {
            filtered = filtered.Where(preset =>
                (preset.Album != null ? preset.Album.Title : preset.AlbumTitle) == albumFilter);
        }

        if (query.FavoritesOnly)
        {
            filtered = filtered.Where(preset => preset.IsFavorite);
        }

        var sort = scope == PresetCollectionScope.AlbumTones
            ? query.Sort
            : query.Sort == PresetSortOption.Featured
                ? PresetSortOption.Newest
                : query.Sort;

        var presets = await ApplySort(filtered, sort)
            .Include(preset => preset.Album)
            .Include(preset => preset.Effects)
                .ThenInclude(presetEffect => presetEffect.Effect)
            .ToListAsync(cancellationToken);

        return new PresetListViewModel
        {
            Presets = presets,
            CategoryCounts = categoryCounts,
            Artists = artists,
            Albums = albums,
            SortOptions = BuildSortOptions(scope),
            Search = query.Search,
            SelectedCategory = query.Category,
            SelectedArtist = query.Artist,
            SelectedAlbum = query.Album,
            FavoritesOnly = query.FavoritesOnly,
            Sort = sort,
            TotalCount = totalCount
        };
    }

    private static IOrderedQueryable<Preset> ApplySort(
        IQueryable<Preset> query,
        PresetSortOption sort) => sort switch
    {
        PresetSortOption.Newest => query
            .OrderByDescending(preset => preset.UpdatedAt)
            .ThenBy(preset => preset.Name),
        PresetSortOption.Name => query
            .OrderBy(preset => preset.Name),
        PresetSortOption.Artist => query
            .OrderBy(preset => preset.Album != null ? preset.Album.Artist : preset.Artist)
            .ThenBy(preset => preset.Name),
        PresetSortOption.Album => query
            .OrderBy(preset => preset.Album != null ? preset.Album.Title : preset.AlbumTitle)
            .ThenBy(preset => preset.Name),
        _ => query
            .OrderByDescending(preset => preset.IsFeatured)
            .ThenBy(preset => preset.Name)
    };

    private static IReadOnlyList<PresetSortOptionItem> BuildSortOptions(PresetCollectionScope scope)
    {
        var options = new List<PresetSortOptionItem>();

        if (scope == PresetCollectionScope.AlbumTones)
        {
            options.Add(new PresetSortOptionItem(
                nameof(PresetSortOption.Featured),
                PresetSortOption.Featured.ToDisplayName()));
        }

        options.Add(new PresetSortOptionItem(
            nameof(PresetSortOption.Newest),
            PresetSortOption.Newest.ToDisplayName()));
        options.Add(new PresetSortOptionItem(
            nameof(PresetSortOption.Name),
            PresetSortOption.Name.ToDisplayName()));
        options.Add(new PresetSortOptionItem(
            nameof(PresetSortOption.Artist),
            PresetSortOption.Artist.ToDisplayName()));
        options.Add(new PresetSortOptionItem(
            nameof(PresetSortOption.Album),
            PresetSortOption.Album.ToDisplayName()));

        return options;
    }

    private IQueryable<Preset> DetailsQuery() =>
        _db.Presets
            .AsNoTracking()
            .Include(preset => preset.Album)
            .Include(preset => preset.Effects)
                .ThenInclude(presetEffect => presetEffect.Effect);

    private async Task AddEffectsAsync(
        Preset preset,
        IEnumerable<EffectEditorViewModel> effects,
        CancellationToken cancellationToken)
    {
        var existingEffects = await _db.Effects.ToListAsync(cancellationToken);
        var effectMap = existingEffects.ToDictionary(
            effect => effect.Name,
            StringComparer.OrdinalIgnoreCase);

        var position = 1;

        foreach (var input in effects)
        {
            var name = input.Name.Trim();

            if (!effectMap.TryGetValue(name, out var effect))
            {
                effect = new Effect
                {
                    Name = name,
                    Type = input.Type
                };

                _db.Effects.Add(effect);
                effectMap[name] = effect;
            }

            var parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var parameter in input.Parameters)
            {
                var key = parameter.Key?.Trim();
                if (string.IsNullOrEmpty(key))
                {
                    continue;
                }

                parameters[key] = parameter.Value?.Trim() ?? string.Empty;
            }

            preset.Effects.Add(new PresetEffect
            {
                Position = position++,
                Effect = effect,
                IsEnabled = input.IsEnabled,
                ParametersJson = JsonSerializer.Serialize(parameters, ParameterJsonOptions)
            });
        }
    }

    private static void ApplyEditor(Preset preset, PresetEditorViewModel model)
    {
        preset.Name = model.Name.Trim();
        preset.Artist = model.Artist.Trim();
        preset.AlbumTitle = Clean(model.AlbumTitle);
        preset.SongReference = Clean(model.SongReference);
        preset.Category = model.Category;
        preset.Description = model.Description.Trim();
        preset.Guitar = model.Guitar.Trim();
        preset.Tuning = model.Tuning.Trim();
        preset.Amplifier = model.Amplifier.Trim();
        preset.Cabinet = model.Cabinet.Trim();
        preset.Gain = model.Gain;
        preset.Bass = model.Bass;
        preset.Mid = model.Mid;
        preset.Treble = model.Treble;
        preset.Presence = model.Presence;
        preset.Volume = model.Volume;
        preset.AdditionalParameters = Clean(model.AdditionalParameters);
        preset.Notes = Clean(model.Notes);
        preset.AlbumId = null;
        preset.Album = null;
    }

    private static void ValidateEditor(PresetEditorViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
        {
            throw new ValidationException("Indica o nome do preset.");
        }

        if (string.IsNullOrWhiteSpace(model.Artist))
        {
            throw new ValidationException("Indica o artista ou a banda.");
        }

        if (string.IsNullOrWhiteSpace(model.Description))
        {
            throw new ValidationException("Escreve uma descrição para o preset.");
        }

        if (string.IsNullOrWhiteSpace(model.Guitar) ||
            string.IsNullOrWhiteSpace(model.Tuning) ||
            string.IsNullOrWhiteSpace(model.Amplifier) ||
            string.IsNullOrWhiteSpace(model.Cabinet))
        {
            throw new ValidationException("Preenche os dados da guitarra, afinação, amplificador e coluna.");
        }

        if (model.Effects.Count > MaxEffects)
        {
            throw new ValidationException($"Podes adicionar no máximo {MaxEffects} efeitos.");
        }

        foreach (var effect in model.Effects)
        {
            if (string.IsNullOrWhiteSpace(effect.Name))
            {
                throw new ValidationException("Todos os efeitos precisam de um nome.");
            }

            if (effect.Parameters.Count > MaxParametersPerEffect)
            {
                throw new ValidationException(
                    $"Cada efeito pode ter no máximo {MaxParametersPerEffect} parâmetros.");
            }
        }
    }

    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string EscapeLike(string value) =>
        value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    private enum PresetCollectionScope
    {
        AlbumTones,
        Library,
        Favorites
    }
}
