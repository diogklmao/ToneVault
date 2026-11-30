using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ToneVault.Data.Migrations;

/// <inheritdoc />
public partial class _20261120164409_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Albums",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Title = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                Artist = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                ReleaseYear = table.Column<int>(type: "INTEGER", nullable: false),
                ArtworkUrl = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Albums", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Effects",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Type = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Effects", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Presets",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 600, nullable: false),
                Category = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                Source = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                AlbumId = table.Column<int>(type: "INTEGER", nullable: true),
                SongReference = table.Column<string>(type: "TEXT", maxLength: 160, nullable: true),
                Guitar = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                Tuning = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                Amplifier = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                Cabinet = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                Gain = table.Column<int>(type: "INTEGER", nullable: false),
                Bass = table.Column<int>(type: "INTEGER", nullable: false),
                Mid = table.Column<int>(type: "INTEGER", nullable: false),
                Treble = table.Column<int>(type: "INTEGER", nullable: false),
                Presence = table.Column<int>(type: "INTEGER", nullable: false),
                Notes = table.Column<string>(type: "TEXT", maxLength: 1200, nullable: true),
                IsFavorite = table.Column<bool>(type: "INTEGER", nullable: false),
                IsFeatured = table.Column<bool>(type: "INTEGER", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Presets", x => x.Id);
                table.ForeignKey(
                    name: "FK_Presets_Albums_AlbumId",
                    column: x => x.AlbumId,
                    principalTable: "Albums",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "PresetEffects",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                PresetId = table.Column<int>(type: "INTEGER", nullable: false),
                EffectId = table.Column<int>(type: "INTEGER", nullable: false),
                Position = table.Column<int>(type: "INTEGER", nullable: false),
                IsEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                ParametersJson = table.Column<string>(type: "TEXT", maxLength: 800, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PresetEffects", x => x.Id);
                table.ForeignKey(
                    name: "FK_PresetEffects_Effects_EffectId",
                    column: x => x.EffectId,
                    principalTable: "Effects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PresetEffects_Presets_PresetId",
                    column: x => x.PresetId,
                    principalTable: "Presets",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Albums_Artist_Title",
            table: "Albums",
            columns: new[] { "Artist", "Title" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Effects_Name",
            table: "Effects",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PresetEffects_EffectId",
            table: "PresetEffects",
            column: "EffectId");

        migrationBuilder.CreateIndex(
            name: "IX_PresetEffects_PresetId_Position",
            table: "PresetEffects",
            columns: new[] { "PresetId", "Position" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Presets_AlbumId",
            table: "Presets",
            column: "AlbumId");

        migrationBuilder.CreateIndex(
            name: "IX_Presets_IsFavorite",
            table: "Presets",
            column: "IsFavorite");

        migrationBuilder.CreateIndex(
            name: "IX_Presets_Source",
            table: "Presets",
            column: "Source");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PresetEffects");

        migrationBuilder.DropTable(
            name: "Effects");

        migrationBuilder.DropTable(
            name: "Presets");

        migrationBuilder.DropTable(
            name: "Albums");
    }
}
