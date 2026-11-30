using ToneVault.Models;

namespace ToneVault.ViewModels;

/// <summary>
/// Shared read model for the album catalogue, personal library and favorites.
/// All filtering and counting is performed by the preset service against the database.
/// </summary>
public class PresetListViewModel
{
    public IReadOnlyList<Preset> Presets { get; init; } = Array.Empty<Preset>();

    public IReadOnlyList<CategoryCount> CategoryCounts { get; init; } = Array.Empty<CategoryCount>();

    public IReadOnlyList<string> Artists { get; init; } = Array.Empty<string>();

    public IReadOnlyList<string> Albums { get; init; } = Array.Empty<string>();

    public IReadOnlyList<PresetSortOptionItem> SortOptions { get; init; } = Array.Empty<PresetSortOptionItem>();

    public string? Search { get; init; }

    public ToneCategory? SelectedCategory { get; init; }

    public string? SelectedArtist { get; init; }

    public string? SelectedAlbum { get; init; }

    public bool FavoritesOnly { get; init; }

    public PresetSortOption Sort { get; init; }

    public int TotalCount { get; init; }

    public int ResultCount => Presets.Count;

    public bool HasFilters =>
        !string.IsNullOrWhiteSpace(Search) ||
        SelectedCategory is not null ||
        !string.IsNullOrWhiteSpace(SelectedArtist) ||
        !string.IsNullOrWhiteSpace(SelectedAlbum) ||
        FavoritesOnly;
}
