using ToneVault.Models;

namespace ToneVault.ViewModels;

public class DashboardViewModel
{
    public Preset? FeaturedPreset { get; init; }

    public IReadOnlyList<Preset> MoreTones { get; init; } = Array.Empty<Preset>();

    public IReadOnlyList<CategoryCount> Categories { get; init; } = Array.Empty<CategoryCount>();

    public IReadOnlyList<Preset> RecentPresets { get; init; } = Array.Empty<Preset>();

    public int AlbumToneCount { get; init; }

    public int AlbumCount { get; init; }

    public int EffectCount { get; init; }

    public int UserPresetCount { get; init; }

    public int FavoriteCount { get; init; }
}
