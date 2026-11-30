using System.ComponentModel.DataAnnotations;

namespace ToneVault.Models;

/// <summary>
/// A pedal or studio processor that can appear in a preset's chain.
/// Effects are reusable across presets.
/// </summary>
public class Effect
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public EffectType Type { get; set; }

    public ICollection<PresetEffect> PresetEffects { get; set; } = new List<PresetEffect>();
}
