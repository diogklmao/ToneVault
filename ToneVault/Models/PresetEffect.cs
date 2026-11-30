using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace ToneVault.Models;

/// <summary>
/// Joins an effect to a preset, preserving its order in the signal chain.
/// Parameters are stored as a small JSON object because the set of knobs
/// differs from pedal to pedal and is edited as a whole in the tone editor.
/// </summary>
public class PresetEffect
{
    public int Id { get; set; }

    public int PresetId { get; set; }
    public Preset Preset { get; set; } = null!;

    public int EffectId { get; set; }
    public Effect Effect { get; set; } = null!;

    /// <summary>1-based position in the signal chain.</summary>
    [Range(1, 99)]
    public int Position { get; set; }

    public bool IsEnabled { get; set; } = true;

    [StringLength(800)]
    public string ParametersJson { get; set; } = "{}";

    [NotMapped]
    public IReadOnlyDictionary<string, string> Parameters
    {
        get
        {
            if (string.IsNullOrWhiteSpace(ParametersJson))
            {
                return new Dictionary<string, string>();
            }

            try
            {
                return JsonSerializer.Deserialize<Dictionary<string, string>>(ParametersJson)
                       ?? new Dictionary<string, string>();
            }
            catch (JsonException)
            {
                return new Dictionary<string, string>();
            }
        }
    }
}
