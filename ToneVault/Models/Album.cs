using System.ComponentModel.DataAnnotations;

namespace ToneVault.Models;

/// <summary>
/// A record that inspires one or more album tones. Artwork is stored
/// as a local, originally created SVG so the catalogue ships without
/// third-party image assets.
/// </summary>
public class Album
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string Artist { get; set; } = string.Empty;

    [Range(1950, 2100)]
    public int ReleaseYear { get; set; }

    [Required, StringLength(200)]
    public string ArtworkUrl { get; set; } = string.Empty;

    public ICollection<Preset> Presets { get; set; } = new List<Preset>();
}
