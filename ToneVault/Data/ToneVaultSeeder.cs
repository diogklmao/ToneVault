using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ToneVault.Models;

namespace ToneVault.Data;

/// <summary>
/// Seeds the album-tone catalogue. Album tones are original, fan-made
/// approximations inspired by the referenced recordings; they are not
/// official artist or studio presets.
///
/// The seed is reconciled on startup so Phase 1 data is migrated in place:
/// editorial fields and effect chains are refreshed, while personal data
/// (favorites, library presets) is left untouched.
/// </summary>
public static class ToneVaultSeeder
{
    private static readonly JsonSerializerOptions ParameterJsonOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private static readonly AlbumSeed[] Albums =
    {
        new()
        {
            Key = "MetallicaBlack",
            Title = "Metallica",
            Artist = "Metallica",
            ReleaseYear = 1991,
            ArtworkUrl = "/images/albums/metallica.jpg"
        },
        new()
        {
            Key = "MasterOfPuppets",
            Title = "Master of Puppets",
            Artist = "Metallica",
            ReleaseYear = 1986,
            ArtworkUrl = "/images/albums/master-of-puppets.jpg"
        },
        new()
        {
            Key = "Appetite",
            Title = "Appetite for Destruction",
            Artist = "Guns N' Roses",
            ReleaseYear = 1987,
            ArtworkUrl = "/images/albums/appetite-for-destruction.jpg"
        },
        new()
        {
            Key = "BackInBlack",
            Title = "Back in Black",
            Artist = "AC/DC",
            ReleaseYear = 1980,
            ArtworkUrl = "/images/albums/back-in-black.jpg"
        },
        new()
        {
            Key = "Nevermind",
            Title = "Nevermind",
            Artist = "Nirvana",
            ReleaseYear = 1991,
            ArtworkUrl = "/images/albums/nevermind.jpg"
        },
        new()
        {
            Key = "DarkSide",
            Title = "The Dark Side of the Moon",
            Artist = "Pink Floyd",
            ReleaseYear = 1973,
            ArtworkUrl = "/images/albums/dark-side-of-the-moon.jpg"
        },
        new()
        {
            Key = "NumberBeast",
            Title = "The Number of the Beast",
            Artist = "Iron Maiden",
            ReleaseYear = 1982,
            ArtworkUrl = "/images/albums/number-of-the-beast.svg"
        },
        new()
        {
            Key = "Paranoid",
            Title = "Paranoid",
            Artist = "Black Sabbath",
            ReleaseYear = 1970,
            ArtworkUrl = "/images/albums/paranoid.svg"
        },
        new()
        {
            Key = "LedZeppelinIV",
            Title = "Led Zeppelin IV",
            Artist = "Led Zeppelin",
            ReleaseYear = 1971,
            ArtworkUrl = "/images/albums/led-zeppelin-iv.svg"
        },
        new()
        {
            Key = "Razorblade",
            Title = "Razorblade Romance",
            Artist = "HIM",
            ReleaseYear = 1999,
            ArtworkUrl = "/images/albums/razorblade-romance.svg"
        }
    };

    private static readonly PresetSeed[] Presets =
    {
        new()
        {
            Name = "Enter Sandman",
            Description = "Um riff poderoso e agressivo, com um som pesado e definido, inspirado no clássico dos Metallica. Ritmo compacto e agressivo, com o Tube Screamer a apertar o ataque e o gate a cortar o ruído entre palm mutes. O EQ retira médios para abrir espaço aos graves sem perder definição.",
            AlbumKey = "MetallicaBlack",
            SongReference = "Enter Sandman",
            Category = ToneCategory.Rhythm,
            Guitar = "ESP Eclipse (humbuckers ativos)",
            Tuning = "Eb standard",
            Amplifier = "Mesa/Boogie Dual Rectifier",
            Cabinet = "4x12\" Celestion Vintage 30",
            Gain = 8,
            Bass = 6,
            Mid = 4,
            Treble = 6,
            Presence = 5,
            Volume = 7,
            AdditionalParameters = "Palm mute com palheta rígida; controla a dinâmica com a mão direita.",
            Notes = "A afinação em Eb ajuda a manter as cordas mais soltas. Usa menos ganho do que parece: o overdrive e o EQ fazem a maior parte do trabalho.",
            IsFeatured = true,
            Effects = new[]
            {
                Fx("ISP Decimator", EffectType.NoiseGate, ("Limiar", "7,0"), ("Decaimento", "3,0")),
                Fx("Ibanez TS808 Tube Screamer", EffectType.Overdrive, ("Drive", "0,0"), ("Tonalidade", "5,0"), ("Nível", "7,0")),
                Fx("MXR 6-Band EQ", EffectType.EQ, ("100 Hz", "+2 dB"), ("400 Hz", "-1 dB"), ("800 Hz", "-2 dB"), ("3,2 kHz", "+1 dB"))
            }
        },
        new()
        {
            Name = "Master of Puppets",
            Description = "Alto ganho de thrash com médios presentes e graves controlados. O overdrive serve só para apertar o ataque; o equalizador esculpe a zona dos 800 Hz e o gate segura o tremolo picking.",
            AlbumKey = "MasterOfPuppets",
            SongReference = "Master of Puppets",
            Category = ToneCategory.HighGain,
            Guitar = "ESP/LTD com humbuckers",
            Tuning = "E standard",
            Amplifier = "Mesa/Boogie Mark IIC+",
            Cabinet = "4x12\" Celestion G12-65",
            Gain = 9,
            Bass = 5,
            Mid = 7,
            Treble = 6,
            Presence = 6,
            Volume = 7,
            AdditionalParameters = "Tremolo picking alternado e preciso; palheta rígida.",
            Notes = "O segredo está na articulação da mão direita. Se o som ficar confuso, baixa o ganho antes de mexer no EQ.",
            Effects = new[]
            {
                Fx("ISP Decimator", EffectType.NoiseGate, ("Limiar", "7,5"), ("Decaimento", "3,5")),
                Fx("Ibanez TS9 Tube Screamer", EffectType.Overdrive, ("Drive", "1,0"), ("Tonalidade", "5,0"), ("Nível", "7,0")),
                Fx("Boss GE-7 Equalizer", EffectType.EQ, ("100 Hz", "+2 dB"), ("400 Hz", "-2 dB"), ("800 Hz", "+1 dB"), ("3,2 kHz", "+2 dB"))
            }
        },
        new()
        {
            Name = "Sweet Child O' Mine",
            Description = "Lead de hard rock com médios quentes e sustain natural. O Phase 90 dá movimento ao arpejo de entrada e o delay curto alarga o solo sem lavar os slides.",
            AlbumKey = "Appetite",
            SongReference = "Sweet Child O' Mine",
            Category = ToneCategory.Lead,
            Guitar = "Gibson Les Paul Standard",
            Tuning = "Eb standard",
            Amplifier = "Marshall JCM800 2203",
            Cabinet = "4x12\" Celestion G12T-75",
            Gain = 7,
            Bass = 5,
            Mid = 7,
            Treble = 6,
            Presence = 6,
            Volume = 7,
            AdditionalParameters = "Volume da guitarra a 8 nas partes limpas; pickup do braço no solo.",
            Notes = "O arpejo inicial pede pouco ganho e muita dinâmica. Usa o volume da guitarra para limpar o som em vez de mudar de canal.",
            Effects = new[]
            {
                Off("Dunlop Cry Baby GCB95", EffectType.Wah, ("Pedal", "5,0")),
                Fx("MXR Phase 90", EffectType.Phaser, ("Velocidade", "2,0"), ("Profundidade", "4,0")),
                Fx("Boss DD-3 Digital Delay", EffectType.Delay, ("Tempo", "420 ms"), ("Repetição", "3,0"), ("Mistura", "2,5"))
            }
        },
        new()
        {
            Name = "Back in Black",
            Description = "Crunch de rock clássico com o amplificador no limite e pouca ajuda de pedais. Graves firmes, agudos abertos e uma dinâmica que responde ao toque da mão direita.",
            AlbumKey = "BackInBlack",
            SongReference = "Back in Black",
            Category = ToneCategory.Crunch,
            Guitar = "Gibson SG Standard",
            Tuning = "E standard",
            Amplifier = "Marshall Super Lead 1959",
            Cabinet = "4x12\" Celestion G12M Greenback",
            Gain = 5,
            Bass = 5,
            Mid = 6,
            Treble = 7,
            Presence = 6,
            Volume = 8,
            AdditionalParameters = "Controla o crunch com o volume da guitarra.",
            Notes = "Grava com o amplificador alto e a guitarra a 7–8. O ataque da palheta é mais importante do que qualquer ganho extra.",
            Effects = new[]
            {
                Fx("MXR Micro Amp", EffectType.Overdrive, ("Ganho", "2,0"), ("Nível", "6,0"))
            }
        },
        new()
        {
            Name = "Smells Like Teen Spirit",
            Description = "Distorção suja e imediata, com o DS-1 a empurrar um amplificador praticamente limpo. Menos ganho e mais volume mantêm os acordes abertos definidos.",
            AlbumKey = "Nevermind",
            SongReference = "Smells Like Teen Spirit",
            Category = ToneCategory.HighGain,
            Guitar = "Fender Mustang (single-coil)",
            Tuning = "Eb standard",
            Amplifier = "Mesa/Boogie Studio .22",
            Cabinet = "2x12\" Celestion G12H",
            Gain = 7,
            Bass = 6,
            Mid = 5,
            Treble = 7,
            Presence = 5,
            Volume = 8,
            AdditionalParameters = "Acordes abertos e palhetada forte; o chorus está desativado neste preset.",
            Notes = "O DS-1 faz quase tudo. Se o som ficar demasiado comprimido, baixa a distorção e sobe o volume do pedal.",
            Effects = new[]
            {
                Fx("Boss DS-1 Distortion", EffectType.Distortion, ("Distorção", "8,0"), ("Tonalidade", "6,0"), ("Nível", "6,0")),
                Off("Electro-Harmonix Small Clone", EffectType.Chorus, ("Velocidade", "2,0"), ("Profundidade", "5,0"))
            }
        },
        new()
        {
            Name = "Time",
            Description = "Ambiente de solo com fuzz encorpado, delay longo e reverb amplo. As notas sustentam-se e o vibrato fica em primeiro plano.",
            AlbumKey = "DarkSide",
            SongReference = "Time",
            Category = ToneCategory.Ambient,
            Guitar = "Fender Stratocaster '57",
            Tuning = "E standard",
            Amplifier = "Hiwatt DR103 Custom 100",
            Cabinet = "4x12\" Fane",
            Gain = 6,
            Bass = 5,
            Mid = 6,
            Treble = 5,
            Presence = 6,
            Volume = 7,
            AdditionalParameters = "Vibrato largo e notas deixadas a morrer no delay.",
            Notes = "Toca frases lentas e deixa o delay repetir. O fuzz deve ficar encorpado, mas não ao ponto de esconder a articulação.",
            Effects = new[]
            {
                Fx("EHX Big Muff Ram's Head", EffectType.Fuzz, ("Sustain", "6,0"), ("Tonalidade", "4,0"), ("Volume", "6,0")),
                Fx("Boss DD-2 Digital Delay", EffectType.Delay, ("Tempo", "480 ms"), ("Repetição", "4,0"), ("Mistura", "3,5")),
                Fx("Lexicon Hall", EffectType.Reverb, ("Decaimento", "5,5 s"), ("Pré-delay", "40 ms"), ("Mistura", "3,0"))
            }
        },
        new()
        {
            Name = "The Trooper",
            Description = "Lead de heavy metal com ataque afiado, médios altos e delay curto para dar largura às harmonias. O phase abre o som nos harmónicos.",
            AlbumKey = "NumberBeast",
            SongReference = "The Trooper",
            Category = ToneCategory.Lead,
            Guitar = "Fender Stratocaster (humbucker)",
            Tuning = "E standard",
            Amplifier = "Marshall JCM800 2203",
            Cabinet = "4x12\" Celestion G12-65",
            Gain = 7,
            Bass = 4,
            Mid = 7,
            Treble = 7,
            Presence = 6,
            Volume = 7,
            AdditionalParameters = "Delay discreto; harmonias com articulação igual.",
            Notes = "As duas guitarras precisam de dinâmica semelhante. Evita ganho excessivo para não perder a definição das terceiras.",
            Effects = new[]
            {
                Fx("Boss DS-1 Distortion", EffectType.Distortion, ("Distorção", "5,0"), ("Tonalidade", "6,0"), ("Nível", "7,0")),
                Fx("MXR Phase 90", EffectType.Phaser, ("Velocidade", "2,0"), ("Profundidade", "3,0")),
                Fx("Boss DD-2 Digital Delay", EffectType.Delay, ("Tempo", "320 ms"), ("Repetição", "2,5"), ("Mistura", "2,0"))
            }
        },
        new()
        {
            Name = "Paranoid",
            Description = "Ritmo pesado e direto: o treble booster empurra o amplificador para saturação e os médios cortam a mixagem. Um som mais cru do que o alto ganho moderno.",
            AlbumKey = "Paranoid",
            SongReference = "Paranoid",
            Category = ToneCategory.Rhythm,
            Guitar = "Gibson SG Special (P-90)",
            Tuning = "E standard",
            Amplifier = "Laney Supergroup LA100BL",
            Cabinet = "4x12\" Celestion G12H",
            Gain = 8,
            Bass = 5,
            Mid = 6,
            Treble = 7,
            Presence = 5,
            Volume = 8,
            AdditionalParameters = "Riff com palhetada firme; deixa o amplificador responder.",
            Notes = "O booster é o que dá mordida. Se o som ficar estridente, baixa a presença do amplificador antes de reduzir o booster.",
            Effects = new[]
            {
                Fx("Dallas Rangemaster Treble Booster", EffectType.Overdrive, ("Ganho", "7,0"), ("Nível", "6,0")),
                Fx("Boss GE-7 Equalizer", EffectType.EQ, ("100 Hz", "+1 dB"), ("400 Hz", "+1 dB"), ("800 Hz", "+2 dB"), ("3,2 kHz", "+1 dB"))
            }
        },
        new()
        {
            Name = "Whole Lotta Love",
            Description = "Crunch de blues rock com fuzz para o solo e wah para o groove. O amplificador no limite e os graves soltos fazem o riff respirar.",
            AlbumKey = "LedZeppelinIV",
            SongReference = "Whole Lotta Love",
            Category = ToneCategory.Crunch,
            Guitar = "Gibson Les Paul Standard",
            Tuning = "E standard",
            Amplifier = "Marshall Super Lead 1959",
            Cabinet = "4x12\" Celestion G12M Greenback",
            Gain = 6,
            Bass = 6,
            Mid = 6,
            Treble = 6,
            Presence = 5,
            Volume = 8,
            AdditionalParameters = "Usa o wah apenas nas passagens de groove; o fuzz entra no solo.",
            Notes = "O som deve soar solto e um pouco imprevisível. Toca com dinâmica em vez de comprimir tudo com ganho.",
            Effects = new[]
            {
                Off("Boss CE-1 Chorus Ensemble", EffectType.Chorus, ("Velocidade", "1,0"), ("Profundidade", "3,0"), ("Mistura", "2,0")),
                Fx("Sola Sound Tone Bender", EffectType.Fuzz, ("Fuzz", "7,0"), ("Volume", "6,0")),
                Fx("Dunlop Cry Baby GCB95", EffectType.Wah, ("Pedal", "5,0"))
            }
        },
        new()
        {
            Name = "Join Me in Death",
            Description = "Limpo gótico com chorus largo, delay suave e reverb profundo. A guitarra fica atrás da voz e mantém o ambiente melancólico do tema.",
            AlbumKey = "Razorblade",
            SongReference = "Join Me in Death",
            Category = ToneCategory.Clean,
            Guitar = "Gibson Les Paul Custom",
            Tuning = "D standard",
            Amplifier = "Fender Twin Reverb",
            Cabinet = "2x12\" Jensen C12K",
            Gain = 3,
            Bass = 5,
            Mid = 4,
            Treble = 6,
            Presence = 5,
            Volume = 6,
            AdditionalParameters = "Volume da guitarra a 7 para limpar ainda mais; dedilhado suave.",
            Notes = "Deixa o chorus e o reverb criarem espaço. Evita palm mutes e ataques fortes para não quebrar a atmosfera.",
            Effects = new[]
            {
                Fx("Boss CH-1 Super Chorus", EffectType.Chorus, ("Velocidade", "1,5"), ("Profundidade", "5,0"), ("Mistura", "4,0")),
                Fx("Boss DD-3 Digital Delay", EffectType.Delay, ("Tempo", "500 ms"), ("Repetição", "2,5"), ("Mistura", "3,0")),
                Fx("Fender Spring Reverb", EffectType.Reverb, ("Decaimento", "5,0"), ("Mistura", "4,0"))
            }
        }
    };

    public static async Task SeedAsync(ToneVaultDbContext db, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        // Albums -----------------------------------------------------------------
        var albumMap = new Dictionary<string, Album>(StringComparer.OrdinalIgnoreCase);
        var storedAlbums = await db.Albums.ToListAsync(cancellationToken);

        foreach (var seed in Albums)
        {
            var album = storedAlbums.FirstOrDefault(item =>
                string.Equals(item.Artist, seed.Artist, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(item.Title, seed.Title, StringComparison.OrdinalIgnoreCase));

            if (album is null)
            {
                album = new Album
                {
                    Title = seed.Title,
                    Artist = seed.Artist,
                    ReleaseYear = seed.ReleaseYear,
                    ArtworkUrl = seed.ArtworkUrl
                };

                db.Albums.Add(album);
                storedAlbums.Add(album);
            }
            else
            {
                album.ReleaseYear = seed.ReleaseYear;
                album.ArtworkUrl = seed.ArtworkUrl;
            }

            albumMap[seed.Key] = album;
        }

        // Effects ----------------------------------------------------------------
        var effectMap = (await db.Effects.ToListAsync(cancellationToken))
            .ToDictionary(effect => effect.Name, StringComparer.OrdinalIgnoreCase);

        Effect ResolveEffect(string name, EffectType type)
        {
            if (!effectMap.TryGetValue(name, out var effect))
            {
                effect = new Effect { Name = name, Type = type };
                db.Effects.Add(effect);
                effectMap[name] = effect;
            }

            return effect;
        }

        // Remove album tones from earlier seed revisions that are no longer curated.
        var seedNames = Presets
            .Select(preset => preset.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var storedAlbumTones = await db.Presets
            .Where(preset => preset.Source == PresetSource.AlbumTone)
            .Include(preset => preset.Effects)
            .ToListAsync(cancellationToken);

        var staleAlbumTones = storedAlbumTones
            .Where(preset => !seedNames.Contains(preset.Name))
            .ToList();

        if (staleAlbumTones.Count > 0)
        {
            db.Presets.RemoveRange(staleAlbumTones);
            await db.SaveChangesAsync(cancellationToken);

            storedAlbumTones = await db.Presets
                .Where(preset => preset.Source == PresetSource.AlbumTone)
                .Include(preset => preset.Effects)
                .ToListAsync(cancellationToken);
        }

        var presetMap = storedAlbumTones
            .GroupBy(preset => preset.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                group => group.Key,
                group => group.First(),
                StringComparer.OrdinalIgnoreCase);

        // Presets and ordered effect chains -------------------------------------
        foreach (var seed in Presets)
        {
            var album = albumMap[seed.AlbumKey];

            if (!presetMap.TryGetValue(seed.Name, out var preset))
            {
                preset = new Preset
                {
                    Name = seed.Name,
                    Source = PresetSource.AlbumTone,
                    CreatedAt = now,
                    UpdatedAt = now
                };

                db.Presets.Add(preset);
                presetMap[seed.Name] = preset;
            }

            preset.Name = seed.Name;
            preset.Description = seed.Description;
            preset.Artist = null;
            preset.Album = album;
            preset.AlbumId = album.Id == 0 ? null : album.Id;
            preset.AlbumTitle = null;
            preset.SongReference = seed.SongReference;
            preset.Category = seed.Category;
            preset.Source = PresetSource.AlbumTone;
            preset.Guitar = seed.Guitar;
            preset.Tuning = seed.Tuning;
            preset.Amplifier = seed.Amplifier;
            preset.Cabinet = seed.Cabinet;
            preset.Gain = seed.Gain;
            preset.Bass = seed.Bass;
            preset.Mid = seed.Mid;
            preset.Treble = seed.Treble;
            preset.Presence = seed.Presence;
            preset.Volume = seed.Volume;
            preset.AdditionalParameters = seed.AdditionalParameters;
            preset.Notes = seed.Notes;
            preset.IsFeatured = seed.IsFeatured;

            SyncEffects(db, preset, seed.Effects, ResolveEffect);
        }

        await db.SaveChangesAsync(cancellationToken);

        // Keep the editorial album table tidy without touching albums referenced
        // by personal presets or other data.
        var referencedAlbumIds = await db.Presets
            .Where(preset => preset.AlbumId != null)
            .Select(preset => preset.AlbumId!.Value)
            .Distinct()
            .ToListAsync(cancellationToken);

        var staleAlbums = storedAlbums
            .Where(album => album.Id != 0 && !referencedAlbumIds.Contains(album.Id))
            .ToList();

        if (staleAlbums.Count > 0)
        {
            db.Albums.RemoveRange(staleAlbums);
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private static void SyncEffects(
        ToneVaultDbContext db,
        Preset preset,
        IReadOnlyList<EffectSeed> seedEffects,
        Func<string, EffectType, Effect> resolveEffect)
    {
        var existingByPosition = preset.Effects
            .GroupBy(presetEffect => presetEffect.Position)
            .ToDictionary(group => group.Key, group => group.First());

        for (var index = 0; index < seedEffects.Count; index++)
        {
            var seed = seedEffects[index];
            var position = index + 1;
            var parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var (key, value) in seed.Parameters)
            {
                parameters[key] = value;
            }

            var parametersJson = JsonSerializer.Serialize(parameters, ParameterJsonOptions);

            if (existingByPosition.TryGetValue(position, out var presetEffect))
            {
                presetEffect.Effect = resolveEffect(seed.Name, seed.Type);
                presetEffect.IsEnabled = seed.IsEnabled;
                presetEffect.ParametersJson = parametersJson;
            }
            else
            {
                preset.Effects.Add(new PresetEffect
                {
                    Position = position,
                    Effect = resolveEffect(seed.Name, seed.Type),
                    IsEnabled = seed.IsEnabled,
                    ParametersJson = parametersJson
                });
            }
        }

        foreach (var presetEffect in preset.Effects
                     .Where(item => item.Position > seedEffects.Count)
                     .ToList())
        {
            preset.Effects.Remove(presetEffect);
            db.PresetEffects.Remove(presetEffect);
        }
    }

    private static EffectSeed Fx(
        string name,
        EffectType type,
        params (string Key, string Value)[] parameters) =>
        new()
        {
            Name = name,
            Type = type,
            IsEnabled = true,
            Parameters = parameters
        };

    private static EffectSeed Off(
        string name,
        EffectType type,
        params (string Key, string Value)[] parameters) =>
        new()
        {
            Name = name,
            Type = type,
            IsEnabled = false,
            Parameters = parameters
        };

    private sealed class AlbumSeed
    {
        public required string Key { get; init; }

        public required string Title { get; init; }

        public required string Artist { get; init; }

        public required int ReleaseYear { get; init; }

        public required string ArtworkUrl { get; init; }
    }

    private sealed class EffectSeed
    {
        public required string Name { get; init; }

        public required EffectType Type { get; init; }

        public required bool IsEnabled { get; init; }

        public required (string Key, string Value)[] Parameters { get; init; }
    }

    private sealed class PresetSeed
    {
        public required string Name { get; init; }

        public required string Description { get; init; }

        public required string AlbumKey { get; init; }

        public required string SongReference { get; init; }

        public required ToneCategory Category { get; init; }

        public required string Guitar { get; init; }

        public required string Tuning { get; init; }

        public required string Amplifier { get; init; }

        public required string Cabinet { get; init; }

        public required int Gain { get; init; }

        public required int Bass { get; init; }

        public required int Mid { get; init; }

        public required int Treble { get; init; }

        public required int Presence { get; init; }

        public required int Volume { get; init; }

        public string? AdditionalParameters { get; init; }

        public string? Notes { get; init; }

        public bool IsFeatured { get; init; }

        public required EffectSeed[] Effects { get; init; }
    }
}
