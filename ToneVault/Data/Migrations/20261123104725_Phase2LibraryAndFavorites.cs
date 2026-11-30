using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ToneVault.Data.Migrations;

/// <inheritdoc />
public partial class _20261123104725_Phase2LibraryAndFavorites : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "AdditionalParameters",
            table: "Presets",
            type: "TEXT",
            maxLength: 600,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "AlbumTitle",
            table: "Presets",
            type: "TEXT",
            maxLength: 120,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Artist",
            table: "Presets",
            type: "TEXT",
            maxLength: 120,
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "Volume",
            table: "Presets",
            type: "INTEGER",
            nullable: false,
            defaultValue: 5);

        migrationBuilder.CreateIndex(
            name: "IX_Presets_Artist",
            table: "Presets",
            column: "Artist");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Presets_Artist",
            table: "Presets");

        migrationBuilder.DropColumn(
            name: "AdditionalParameters",
            table: "Presets");

        migrationBuilder.DropColumn(
            name: "AlbumTitle",
            table: "Presets");

        migrationBuilder.DropColumn(
            name: "Artist",
            table: "Presets");

        migrationBuilder.DropColumn(
            name: "Volume",
            table: "Presets");
    }
}
