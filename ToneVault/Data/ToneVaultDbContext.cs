using Microsoft.EntityFrameworkCore;
using ToneVault.Models;

namespace ToneVault.Data;

public class ToneVaultDbContext : DbContext
{
    public ToneVaultDbContext(DbContextOptions<ToneVaultDbContext> options)
        : base(options)
    {
    }

    public DbSet<Album> Albums => Set<Album>();
    public DbSet<Preset> Presets => Set<Preset>();
    public DbSet<Effect> Effects => Set<Effect>();
    public DbSet<PresetEffect> PresetEffects => Set<PresetEffect>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Album>(album =>
        {
            album.HasIndex(a => new { a.Artist, a.Title }).IsUnique();
        });

        modelBuilder.Entity<Preset>(preset =>
        {
            preset.Property(p => p.Category).HasConversion<string>().HasMaxLength(20);
            preset.Property(p => p.Source).HasConversion<string>().HasMaxLength(20);
            preset.Property(p => p.Volume).HasDefaultValue(5);
            preset.HasIndex(p => p.Source);
            preset.HasIndex(p => p.IsFavorite);
            preset.HasIndex(p => p.Artist);

            preset.HasOne(p => p.Album)
                .WithMany(a => a.Presets)
                .HasForeignKey(p => p.AlbumId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Effect>(effect =>
        {
            effect.Property(e => e.Type).HasConversion<string>().HasMaxLength(20);
            effect.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<PresetEffect>(presetEffect =>
        {
            presetEffect.HasIndex(pe => new { pe.PresetId, pe.Position }).IsUnique();

            presetEffect.HasOne(pe => pe.Preset)
                .WithMany(p => p.Effects)
                .HasForeignKey(pe => pe.PresetId)
                .OnDelete(DeleteBehavior.Cascade);

            presetEffect.HasOne(pe => pe.Effect)
                .WithMany(e => e.PresetEffects)
                .HasForeignKey(pe => pe.EffectId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
