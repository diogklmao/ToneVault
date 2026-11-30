namespace ToneVault.ViewModels;

public enum PresetSortOption
{
    Featured,
    Newest,
    Name,
    Artist,
    Album
}

public record PresetSortOptionItem(string Value, string Label);

public static class PresetSortOptionExtensions
{
    public static string ToDisplayName(this PresetSortOption option) => option switch
    {
        PresetSortOption.Featured => "Em destaque",
        PresetSortOption.Newest => "Mais recentes",
        PresetSortOption.Name => "Nome (A–Z)",
        PresetSortOption.Artist => "Artista (A–Z)",
        PresetSortOption.Album => "Álbum (A–Z)",
        _ => option.ToString()
    };
}
