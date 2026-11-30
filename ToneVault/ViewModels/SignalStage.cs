using ToneVault.Extensions;
using ToneVault.Models;

namespace ToneVault.ViewModels;

public record SignalStage(
    string Label, string Name, string Kind, string Role, string Explanation,
    IReadOnlyDictionary<string, string> Settings, EffectType? PedalType = null, bool IsEnabled = true)
{
    public static IReadOnlyList<SignalStage> From(Preset preset)
    {
        var stages = new List<SignalStage>
        {
            new("Entrada", "Guitarra", preset.Guitar, "input",
                "A corda vibra e os captadores transformam essa vibração num sinal elétrico. É aqui que o percurso começa.",
                new Dictionary<string, string> { ["Guitarra"] = preset.Guitar, ["Afinação"] = preset.Tuning })
        };
        foreach (var item in preset.Effects.OrderBy(e => e.Position))
        {
            var type = item.Effect.Type;
            stages.Add(new(item.Position.ToString("D2"), item.Effect.Name, type.ToDisplayName(), "effect",
                Explain(type), item.Parameters, type, item.IsEnabled));
        }
        stages.Add(new("Amp", preset.Amplifier, "Amplificador", "amp",
            "O amplificador dá corpo ao sinal. O ganho influencia a saturação; a equalização permite dar mais ou menos peso aos graves, médios e agudos.",
            new Dictionary<string, string>
            {
                ["Ganho"] = $"{preset.Gain} / 10", ["Graves"] = $"{preset.Bass} / 10",
                ["Médios"] = $"{preset.Mid} / 10", ["Agudos"] = $"{preset.Treble} / 10",
                ["Presença"] = $"{preset.Presence} / 10", ["Volume"] = $"{preset.Volume} / 10"
            }));
        stages.Add(new("Saída", preset.Cabinet, "Coluna", "output",
            "A coluna dá ao som o carácter dos altifalantes e da caixa. É a última etapa representada neste preset.",
            new Dictionary<string, string> { ["Coluna"] = preset.Cabinet }));
        return stages;
    }

    private static string Explain(EffectType type) => type switch
    {
        EffectType.Compressor => "Reduz a diferença entre as notas fortes e as suaves. Um ataque mais regular pode fazer sobressair notas que quase se perdiam.",
        EffectType.Overdrive => "Acrescenta saturação ao sinal. Uma palhetada mais forte pode ganhar mais grão e destacar o ataque da nota.",
        EffectType.Distortion => "Recorta o sinal para criar um som mais denso e rico em harmónicos. As notas podem parecer prolongar-se por mais tempo.",
        EffectType.Fuzz => "Recorta o sinal de forma intensa. O resultado típico é uma textura áspera, quase a zumbir.",
        EffectType.Chorus => "Mistura o sinal com uma cópia ligeiramente atrasada cuja afinação oscila. Uma só guitarra pode parecer tocar a dobrar.",
        EffectType.Phaser => "Mistura o sinal com uma versão cuja fase foi alterada. Algumas frequências perdem força num movimento de vaivém.",
        EffectType.Flanger => "Mistura a guitarra com uma cópia de atraso muito curto e variável. Isto cria o varrimento metálico característico do efeito.",
        EffectType.Delay => "Repete a nota depois de um intervalo. A distância entre repetições cria um eco que pode acompanhar o ritmo.",
        EffectType.Reverb => "Acrescenta reflexões que sugerem um espaço à volta da guitarra. A cauda continua a ouvir-se depois da nota.",
        EffectType.EQ => "Aumenta ou reduz bandas de frequências. Podes pensar nos graves como o peso do som e nos agudos como o brilho.",
        EffectType.NoiseGate => "Atenua o sinal quando este fica abaixo de um limiar. Ajuda a reduzir o ruído nas pausas entre notas.",
        EffectType.Wah => "Desloca a zona de frequências em destaque. O movimento do filtro dá à guitarra um carácter semelhante ao de uma vogal.",
        EffectType.Modulation => "Faz variar uma característica do sinal ao longo do tempo, acrescentando movimento a uma nota sustentada.",
        _ => "Este efeito recebe o sinal da etapa anterior e passa o resultado à etapa seguinte."
    };
}
