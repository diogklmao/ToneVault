using ToneVault.Models;

namespace ToneVault.Extensions;

public static class DisplayExtensions
{
    public static string ToDisplayName(this ToneCategory category) => category switch
    {
        ToneCategory.Clean => "Limpo",
        ToneCategory.Crunch => "Crunch",
        ToneCategory.Rhythm => "Ritmo",
        ToneCategory.Lead => "Solo",
        ToneCategory.HighGain => "Alto ganho",
        ToneCategory.Ambient => "Ambiente",
        _ => category.ToString()
    };

    public static string ToDisplayName(this EffectType type) => type switch
    {
        EffectType.Compressor => "Compressor",
        EffectType.Overdrive => "Overdrive",
        EffectType.Distortion => "Distorção",
        EffectType.Fuzz => "Fuzz",
        EffectType.Chorus => "Chorus",
        EffectType.Phaser => "Phaser",
        EffectType.Flanger => "Flanger",
        EffectType.Delay => "Delay",
        EffectType.Reverb => "Reverb",
        EffectType.EQ => "Equalizador",
        EffectType.NoiseGate => "Noise gate",
        EffectType.Wah => "Wah",
        EffectType.Modulation => "Modulação",
        _ => type.ToString()
    };

    public static string ToDisplayName(this PresetSource source) => source switch
    {
        PresetSource.AlbumTone => "Tom de álbum",
        PresetSource.UserPreset => "Preset pessoal",
        _ => source.ToString()
    };
}
