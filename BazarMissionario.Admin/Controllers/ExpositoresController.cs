using BazarMissionario.Shared.Models;
using BazarMissionario.Shared.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BazarMissionario.Admin.Controllers;

[Authorize]
public class ExpositoresController : Controller
{
    private readonly IExpositoresRepository _repo;

    public ExpositoresController(IExpositoresRepository repo)
    {
        _repo = repo;
    }

    public async Task<IActionResult> Index(string? busca, bool? ativo)
    {
        ViewBag.Busca = busca;
        ViewBag.Ativo = ativo;

        var expositores = await _repo.GetAllAsync(busca, ativo);
        return View(expositores);
    }

    public async Task<IActionResult> Details(int id)
    {
        var expositor = await _repo.GetByIdAsync(id);
        if (expositor == null)
        {
            return NotFound();
        }

        return View(expositor);
    }

    public async Task<IActionResult> Create()
    {
        await CarregarTiposViewBag();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Expositor expositor)
    {
        if (!string.IsNullOrWhiteSpace(expositor.CnpjCpf) && await _repo.CnpjCpfExisteAsync(expositor.CnpjCpf))
        {
            ModelState.AddModelError(nameof(expositor.CnpjCpf), "CNPJ/CPF já cadastrado.");
        }

        if (!ModelState.IsValid)
        {
            await CarregarTiposViewBag(expositor.TipoExpositorId);
            return View(expositor);
        }

        await _repo.AddAsync(expositor);
        TempData["Sucesso"] = $"Expositor <strong>{expositor.Nome}</strong> cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var expositor = await _repo.GetByIdAsync(id);
        if (expositor == null)
        {
            return NotFound();
        }

        await CarregarTiposViewBag(expositor.TipoExpositorId);
        return View(expositor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Expositor expositor)
    {
        if (id != expositor.Id)
        {
            return BadRequest();
        }

        if (!string.IsNullOrWhiteSpace(expositor.CnpjCpf) && await _repo.CnpjCpfExisteAsync(expositor.CnpjCpf, ignorarId: id))
        {
            ModelState.AddModelError(nameof(expositor.CnpjCpf), "CNPJ/CPF já cadastrado para outro expositor.");
        }

        if (!ModelState.IsValid)
        {
            await CarregarTiposViewBag(expositor.TipoExpositorId);
            return View(expositor);
        }

        if (!await _repo.ExistsAsync(id))
        {
            return NotFound();
        }

        await _repo.UpdateAsync(expositor);
        TempData["Sucesso"] = $"Expositor <strong>{expositor.Nome}</strong> atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var expositor = await _repo.GetByIdAsync(id);
        if (expositor == null)
        {
            return NotFound();
        }

        return View(expositor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var expositor = await _repo.GetByIdAsync(id);
        if (expositor == null)
        {
            return NotFound();
        }

        var nome = expositor.Nome;
        await _repo.DeleteAsync(id);
        TempData["Sucesso"] = $"Expositor <strong>{nome}</strong> excluído com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleAtivo(int id)
    {
        var expositor = await _repo.GetByIdAsync(id);
        if (expositor == null)
        {
            return NotFound();
        }

        expositor.Ativo = !expositor.Ativo;
        await _repo.UpdateAsync(expositor);

        var status = expositor.Ativo ? "ativado" : "inativado";
        TempData["Sucesso"] = $"Expositor <strong>{expositor.Nome}</strong> {status} com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarTiposViewBag(int? selecionado = null)
    {
        var tipos = await _repo.GetTiposAsync();
        ViewBag.TipoExpositorId = new SelectList(tipos, "Id", "Descricao", selecionado);
    }
}
