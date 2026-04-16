using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using BazarMissionario.Shared.Repositories;

namespace BazarMissionario.Admin.Controllers;

[Authorize]
public class FinanceiroController : Controller
{
    private readonly IExpositoresRepository _expositoresRepository;

    public FinanceiroController(IExpositoresRepository expositoresRepository)
    {
        _expositoresRepository = expositoresRepository;
    }

    public async Task<IActionResult> Expositores(string? busca = null, int? expositorId = null)
    {
        var expositores = await _expositoresRepository.GetAllAsync(busca, ativo: null);
        ViewBag.Busca = busca;
        ViewBag.Expositores = new SelectList(expositores, "Id", "Nome", expositorId);
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ConsultarExpositor(int expositorId)
    {
        return RedirectToAction("Edit", "Expositores", new { id = expositorId });
    }

    public IActionResult Produtos()
    {
        return View();
    }
}
