using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToneVault.Data;
using ToneVault.Extensions;
using ToneVault.Models;
using ToneVault.ViewModels;

namespace ToneVault.Controllers;

public class HomeController : Controller
{
    private readonly ToneVaultDbContext _db;

    public HomeController(ToneVaultDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var albumTones = await _db.Presets
            .AsNoTracking()
            .Include(preset => preset.Album)
            .Include(preset => preset.Effects)
                .ThenInclude(presetEffect => presetEffect.Effect)
            .Where(preset => preset.Source == PresetSource.AlbumTone)
            .OrderBy(preset => preset.Id)
            .ToListAsync(cancellationToken);

        var featuredPreset = albumTones.FirstOrDefault(preset => preset.IsFeatured)
                             ?? albumTones.FirstOrDefault();

        var recentIds = RecentPresets.Read(Request);
        var recent = recentIds.Length == 0 ? new List<Preset>() : await _db.Presets
            .AsNoTracking().Include(preset => preset.Album)
            .Where(preset => recentIds.Contains(preset.Id)).ToListAsync(cancellationToken);

        var model = new DashboardViewModel
        {
            FeaturedPreset = featuredPreset,
            RecentPresets = recent.OrderBy(p => Array.IndexOf(recentIds, p.Id)).ToList(),
            MoreTones = albumTones
                .Where(preset => preset.Id != featuredPreset?.Id)
                .Take(5)
                .ToList(),
            Categories = albumTones
                .GroupBy(preset => preset.Category)
                .OrderBy(group => group.Key)
                .Select(group => new CategoryCount(group.Key, group.Count()))
                .ToList(),
            AlbumToneCount = albumTones.Count,
            AlbumCount = await _db.Albums.CountAsync(cancellationToken),
            EffectCount = await _db.Effects.CountAsync(cancellationToken),
            UserPresetCount = await _db.Presets
                .CountAsync(preset => preset.Source == PresetSource.UserPreset, cancellationToken),
            FavoriteCount = await _db.Presets
                .CountAsync(preset => preset.IsFavorite, cancellationToken)
        };

        ViewData["Title"] = "Visão geral";
        ViewData["Section"] = "Visão geral";
        ViewData["ActiveNav"] = "overview";

        return View(model);
    }

    [Route("status/{code:int}")]
    public IActionResult Status(int code)
    {
        ViewData["Title"] = code == 404 ? "Página não encontrada" : "Pedido não concluído";
        ViewData["Section"] = "Estado do pedido";
        ViewData["ActiveNav"] = string.Empty;

        return View(code);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        ViewData["Section"] = "Erro";
        ViewData["Title"] = "Erro";

        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
