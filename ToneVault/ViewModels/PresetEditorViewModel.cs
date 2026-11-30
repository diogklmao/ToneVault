using System.ComponentModel.DataAnnotations;
using ToneVault.Models;

namespace ToneVault.ViewModels;

public class PresetEditorViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Indica o nome do preset.")]
    [StringLength(120, ErrorMessage = "O nome não pode ter mais de 120 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Indica o artista ou a banda.")]
    [StringLength(120, ErrorMessage = "O artista não pode ter mais de 120 caracteres.")]
    public string Artist { get; set; } = string.Empty;

    [StringLength(120, ErrorMessage = "O álbum não pode ter mais de 120 caracteres.")]
    public string? AlbumTitle { get; set; }

    [StringLength(160, ErrorMessage = "A referência da música não pode ter mais de 160 caracteres.")]
    public string? SongReference { get; set; }

    [Required(ErrorMessage = "Escolhe uma categoria.")]
    public ToneCategory Category { get; set; } = ToneCategory.Clean;

    [Required(ErrorMessage = "Escreve uma descrição.")]
    [StringLength(600, MinimumLength = 10, ErrorMessage = "A descrição deve ter entre 10 e 600 caracteres.")]
    public string Description { get; set; } = string.Empty;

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
    public int Gain { get; set; } = 5;

    [Range(0, 10, ErrorMessage = "Os graves devem estar entre 0 e 10.")]
    public int Bass { get; set; } = 5;

    [Range(0, 10, ErrorMessage = "Os médios devem estar entre 0 e 10.")]
    public int Mid { get; set; } = 5;

    [Range(0, 10, ErrorMessage = "Os agudos devem estar entre 0 e 10.")]
    public int Treble { get; set; } = 5;

    [Range(0, 10, ErrorMessage = "A presença deve estar entre 0 e 10.")]
    public int Presence { get; set; } = 5;

    [Range(0, 10, ErrorMessage = "O volume deve estar entre 0 e 10.")]
    public int Volume { get; set; } = 6;

    [StringLength(600, ErrorMessage = "Os parâmetros adicionais não podem ter mais de 600 caracteres.")]
    public string? AdditionalParameters { get; set; }

    [StringLength(1200, ErrorMessage = "As notas não podem ter mais de 1200 caracteres.")]
    public string? Notes { get; set; }

    public List<EffectEditorViewModel> Effects { get; set; } = new();

    public IReadOnlyList<string> EffectSuggestions { get; set; } = Array.Empty<string>();
}

public class EffectEditorViewModel
{
    [Required(ErrorMessage = "Indica o nome do efeito.")]
    [StringLength(100, ErrorMessage = "O nome do efeito não pode ter mais de 100 caracteres.")]
    public string Name { get; set; } = string.Empty;

    public EffectType Type { get; set; } = EffectType.Overdrive;

    public bool IsEnabled { get; set; } = true;

    public List<EffectParameterViewModel> Parameters { get; set; } = new();
}

public class EffectParameterViewModel
{
    [StringLength(40, ErrorMessage = "O nome do parâmetro não pode ter mais de 40 caracteres.")]
    public string Key { get; set; } = string.Empty;

    [StringLength(60, ErrorMessage = "O valor do parâmetro não pode ter mais de 60 caracteres.")]
    public string Value { get; set; } = string.Empty;
}
