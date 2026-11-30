using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ToneVault.Models;

/// <summary>
/// A complete guitar tone: guitar and tuning, amplifier and cabinet,
/// tone-stack values, and an ordered chain of effects.
/// Album tones carry an editorial Album relation; personal presets use
/// the free-text Artist and AlbumTitle fields.
/// </summary>
public class Preset
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome do preset é obrigatório.")]
    [StringLength(120, ErrorMessage = "O nome não pode ter mais de 120 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [StringLength(600, ErrorMessage = "A descrição não pode ter mais de 600 caracteres.")]
    public string Description { get; set; } = string.Empty;

    /// <summary>Free-text artist used by personal presets.</summary>
    [StringLength(120, ErrorMessage = "O artista não pode ter mais de 120 caracteres.")]
    public string? Artist { get; set; }

    public int? AlbumId { get; set; }
    public Album? Album { get; set; }

    /// <summary>Free-text album used by personal presets.</summary>
    [StringLength(120, ErrorMessage = "O álbum não pode ter mais de 120 caracteres.")]
    public string? AlbumTitle { get; set; }

    [StringLength(160, ErrorMessage = "A referência da música não pode ter mais de 160 caracteres.")]
    public string? SongReference { get; set; }

    public ToneCategory Category { get; set; }

    public PresetSource Source { get; set; } = PresetSource.AlbumTone;

    [Required(ErrorMessage = "Indica a guitarra usada.")]
    [StringLength(120, ErrorMessage = "A guitarra não pode ter mais de 120 caracteres.")]
    public string Guitar { get; set; } = string.Empty;

    [Required(ErrorMessage = "Indica a afinação.")]
    [StringLength(60, ErrorMessage = "A afinação não pode ter mais de 60 caracteres.")]
    public string Tuning { get; set; } = "E standard";

    [Required(ErrorMessage = "Indica o amplificador.")]
    [StringLength(120, ErrorMessage = "O amplificador não pode ter mais de 120 caracteres.")]
    public string Amplifier { get; set; } = string.Empty;

    [Required(ErrorMessage = "Indica a coluna.")]
    [StringLength(120, ErrorMessage = "A coluna não pode ter mais de 120 caracteres.")]
    public string Cabinet { get; set; } = string.Empty;

    [Range(0, 10, ErrorMessage = "O ganho deve estar entre 0 e 10.")]
    public int Gain { get; set; }

    [Range(0, 10, ErrorMessage = "Os graves devem estar entre 0 e 10.")]
    public int Bass { get; set; }

    [Range(0, 10, ErrorMessage = "Os médios devem estar entre 0 e 10.")]
    public int Mid { get; set; }

    [Range(0, 10, ErrorMessage = "Os agudos devem estar entre 0 e 10.")]
    public int Treble { get; set; }

    [Range(0, 10, ErrorMessage = "A presença deve estar entre 0 e 10.")]
    public int Presence { get; set; }

    [Range(0, 10, ErrorMessage = "O volume deve estar entre 0 e 10.")]
    public int Volume { get; set; } = 5;

    [StringLength(600, ErrorMessage = "Os parâmetros adicionais não podem ter mais de 600 caracteres.")]
    public string? AdditionalParameters { get; set; }

    [StringLength(1200, ErrorMessage = "As notas não podem ter mais de 1200 caracteres.")]
    public string? Notes { get; set; }

    public bool IsFavorite { get; set; }

    public bool IsFeatured { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<PresetEffect> Effects { get; set; } = new List<PresetEffect>();

    [NotMapped]
    public string DisplayArtist =>
        Album?.Artist ?? (string.IsNullOrWhiteSpace(Artist) ? "Artista desconhecido" : Artist);

    [NotMapped]
    public string DisplayAlbumTitle =>
        Album?.Title ?? AlbumTitle ?? string.Empty;

    [NotMapped]
    public string ArtworkUrl =>
        Album?.ArtworkUrl ?? "/images/albums/default-preset.svg";

    [NotMapped]
    public string CategoryClass =>
        Category.ToString().ToLowerInvariant();
}
