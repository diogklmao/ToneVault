using Microsoft.AspNetCore.Mvc;
using ToneVault.Extensions;
using ToneVault.Models;
using ToneVault.Services;
using ToneVault.ViewModels;

namespace ToneVault.Controllers;

[Route("tones")]
public class AlbumTonesController : Controller
{
    private readonly IPresetService _presets;

    public AlbumTonesController(IPresetService presets)
    {
        _presets = presets;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(
        string? search,
        ToneCategory? category,
        string? artist,
        string? album,
        bool favoritesOnly = false,
        PresetSortOption sort = PresetSortOption.Featured,
        CancellationToken cancellationToken = default)
    {
        var model = await _presets.GetAlbumTonesAsync(
            new PresetQuery
            {
                Search = search,
                Category = category,
                Artist = artist,
                Album = album,
                FavoritesOnly = favoritesOnly,
                Sort = sort
            },
            cancellationToken);

        ViewData["Title"] = "Tons de álbum";
        ViewData["Section"] = "Tons de álbum";
        ViewData["ActiveNav"] = "tones";

        return View(model);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var preset = await _presets.GetAlbumToneAsync(id, cancellationToken);

        if (preset is null)
        {
            return NotFound();
        }

        RecentPresets.Record(HttpContext, preset.Id);
        ViewData["Title"] = preset.Name;
        ViewData["Section"] = "Tons de álbum";
        ViewData["ActiveNav"] = "tones";

        return View(preset);
    }
}
