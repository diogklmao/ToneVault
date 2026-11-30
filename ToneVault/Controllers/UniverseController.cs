using Microsoft.AspNetCore.Mvc;
using ToneVault.Services;

namespace ToneVault.Controllers;

[Route("universo")]
public class UniverseController(IPresetService presets) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Tone Universe";
        ViewData["Section"] = "Tone Universe";
        ViewData["ActiveNav"] = "universe";
        return View(await presets.GetUniverseAsync(cancellationToken));
    }
}
