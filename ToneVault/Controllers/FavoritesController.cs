using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToneVault.Models;
using ToneVault.Services;
using ToneVault.ViewModels;

namespace ToneVault.Controllers;

[Route("favorites")]
public class FavoritesController : Controller
{
    private readonly IPresetService _presets;

    public FavoritesController(IPresetService presets)
    {
        _presets = presets;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(
        string? search,
        ToneCategory? category,
        string? artist,
        string? album,
        PresetSortOption sort = PresetSortOption.Newest,
        CancellationToken cancellationToken = default)
    {
        var model = await _presets.GetFavoritesAsync(
            new PresetQuery
            {
                Search = search,
                Category = category,
                Artist = artist,
                Album = album,
                Sort = sort
            },
            cancellationToken);

        ViewData["Title"] = "Favoritos";
        ViewData["Section"] = "Favoritos";
        ViewData["ActiveNav"] = "favorites";

        return View(model);
    }

    [HttpPost("toggle")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(
        int id,
        string? returnUrl,
        CancellationToken cancellationToken)
    {
        try
        {
            var isFavorite = await _presets.ToggleFavoriteAsync(id, cancellationToken);

            if (isFavorite is null)
            {
                return NotFound();
            }

            TempData["Success"] = isFavorite.Value
                ? "Preset adicionado aos favoritos."
                : "Preset removido dos favoritos.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Não foi possível atualizar os favoritos. Tenta novamente.";
        }

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction(nameof(Index));
    }
}
