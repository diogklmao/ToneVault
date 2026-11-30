using ToneVault.Models;
using ToneVault.ViewModels;

namespace ToneVault.Services;

public interface IPresetService
{
    Task<List<Preset>> GetUniverseAsync(CancellationToken cancellationToken);

    Task<PresetListViewModel> GetAlbumTonesAsync(PresetQuery query, CancellationToken cancellationToken = default);

    Task<PresetListViewModel> GetLibraryAsync(PresetQuery query, CancellationToken cancellationToken = default);

    Task<PresetListViewModel> GetFavoritesAsync(PresetQuery query, CancellationToken cancellationToken = default);

    Task<Preset?> GetAlbumToneAsync(int id, CancellationToken cancellationToken = default);

    Task<Preset?> GetUserPresetAsync(int id, CancellationToken cancellationToken = default);

    Task<PresetEditorViewModel> CreateEditorAsync(CancellationToken cancellationToken = default);

    Task<PresetEditorViewModel?> GetEditorAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetEffectSuggestionsAsync(CancellationToken cancellationToken = default);

    Task<Preset> CreateAsync(PresetEditorViewModel model, CancellationToken cancellationToken = default);

    Task<Preset?> UpdateAsync(int id, PresetEditorViewModel model, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<bool?> ToggleFavoriteAsync(int id, CancellationToken cancellationToken = default);

    Task<Preset?> SaveAlbumToneToLibraryAsync(int id, CancellationToken cancellationToken = default);
}

public class PresetQuery
{
    public string? Search { get; init; }

    public ToneCategory? Category { get; init; }

    public string? Artist { get; init; }

    public string? Album { get; init; }

    public bool FavoritesOnly { get; init; }

    public PresetSortOption Sort { get; init; }
}
