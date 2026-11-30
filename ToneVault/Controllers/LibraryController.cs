using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToneVault.Extensions;
using ToneVault.Models;
using ToneVault.Services;
using ToneVault.ViewModels;

namespace ToneVault.Controllers;

[Route("library")]
public class LibraryController : Controller
{
    private readonly IPresetService _presets;

    public LibraryController(IPresetService presets)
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
        PresetSortOption sort = PresetSortOption.Newest,
        CancellationToken cancellationToken = default)
    {
        var model = await _presets.GetLibraryAsync(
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

        ViewData["Title"] = "A minha biblioteca";
        ViewData["Section"] = "A minha biblioteca";
        ViewData["ActiveNav"] = "library";

        return View(model);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var preset = await _presets.GetUserPresetAsync(id, cancellationToken);

        if (preset is null)
        {
            return NotFound();
        }

        RecentPresets.Record(HttpContext, preset.Id);
        ViewData["Title"] = preset.Name;
        ViewData["Section"] = "A minha biblioteca";
        ViewData["ActiveNav"] = "library";

        return View(preset);
    }

    [HttpGet("new")]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var model = await _presets.CreateEditorAsync(cancellationToken);

        ViewData["Title"] = "Criar preset";
        ViewData["Section"] = "Novo preset";
        ViewData["ActiveNav"] = "library";

        return View("Editor", model);
    }

    [HttpGet("{id:int}/duplicate")]
    public async Task<IActionResult> Duplicate(int id, CancellationToken cancellationToken)
    {
        var model = await _presets.GetEditorAsync(id, cancellationToken);
        if (model is null) return NotFound();

        model.Id = null;
        model.Name = $"Cópia de {model.Name[..Math.Min(model.Name.Length, 111)]}";
        PrepareEditorViewData("Duplicar preset", "Duplicar preset");
        return View("Editor", model);
    }

    [HttpPost("new")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [FromForm] PresetEditorViewModel model,
        CancellationToken cancellationToken)
    {
        PrepareEditorViewData("Criar preset", "Novo preset");

        if (!ModelState.IsValid)
        {
            model.EffectSuggestions = await _presets.GetEffectSuggestionsAsync(cancellationToken);
            return View("Editor", model);
        }

        try
        {
            var preset = await _presets.CreateAsync(model, cancellationToken);
            TempData["Success"] = "Preset criado e guardado na tua biblioteca.";
            return RedirectToAction(nameof(Details), new { id = preset.Id });
        }
        catch (ValidationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                string.Empty,
                "Não foi possível guardar o preset. Verifica os dados e tenta novamente.");
        }

        model.EffectSuggestions = await _presets.GetEffectSuggestionsAsync(cancellationToken);
        return View("Editor", model);
    }

    [HttpGet("{id:int}/edit")]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var model = await _presets.GetEditorAsync(id, cancellationToken);

        if (model is null)
        {
            return NotFound();
        }

        PrepareEditorViewData("Editar preset", "Editar preset");

        return View("Editor", model);
    }

    [HttpPost("{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [FromForm] PresetEditorViewModel model,
        CancellationToken cancellationToken)
    {
        PrepareEditorViewData("Editar preset", "Editar preset");
        model.Id = id;

        if (!ModelState.IsValid)
        {
            model.EffectSuggestions = await _presets.GetEffectSuggestionsAsync(cancellationToken);
            return View("Editor", model);
        }

        try
        {
            var preset = await _presets.UpdateAsync(id, model, cancellationToken);

            if (preset is null)
            {
                return NotFound();
            }

            TempData["Success"] = "Alterações guardadas com sucesso.";
            return RedirectToAction(nameof(Details), new { id = preset.Id });
        }
        catch (ValidationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                string.Empty,
                "Não foi possível guardar as alterações. Verifica os dados e tenta novamente.");
        }

        model.EffectSuggestions = await _presets.GetEffectSuggestionsAsync(cancellationToken);
        return View("Editor", model);
    }

    [HttpGet("{id:int}/delete")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var preset = await _presets.GetUserPresetAsync(id, cancellationToken);

        if (preset is null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Eliminar preset";
        ViewData["Section"] = "Eliminar preset";
        ViewData["ActiveNav"] = "library";

        return View(preset);
    }

    [HttpPost("{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        try
        {
            var deleted = await _presets.DeleteAsync(id, cancellationToken);

            if (!deleted)
            {
                return NotFound();
            }

            TempData["Success"] = "Preset eliminado da biblioteca.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Não foi possível eliminar o preset. Tenta novamente.";
            return RedirectToAction(nameof(Delete), new { id });
        }
    }

    [HttpPost("save/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveFromAlbum(int id, CancellationToken cancellationToken)
    {
        var copy = await _presets.SaveAlbumToneToLibraryAsync(id, cancellationToken);

        if (copy is null)
        {
            return NotFound();
        }

        TempData["Success"] = "Tom de álbum guardado na tua biblioteca. Podes editá-lo livremente.";
        return RedirectToAction(nameof(Details), new { id = copy.Id });
    }

    private void PrepareEditorViewData(string title, string section)
    {
        ViewData["Title"] = title;
        ViewData["Section"] = section;
        ViewData["ActiveNav"] = "library";
    }
}
