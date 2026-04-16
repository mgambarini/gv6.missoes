using BazarMissionario.Admin.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BazarMissionario.Admin.Controllers;

[Authorize]
public class TipoExpositorController : Controller
{
    private static readonly List<TipoExpositorItem> Itens = new();
    private static int _nextId = 1;

    [HttpGet]
    public IActionResult Index(int? id = null)
    {
        TipoExpositorItem model;
        if (id.HasValue)
        {
            model = Itens.FirstOrDefault(x => x.Id == id.Value) ?? new TipoExpositorItem();
        }
        else
        {
            model = Itens.FirstOrDefault() ?? new TipoExpositorItem();
        }

        ViewBag.Codigos = new SelectList(Itens, "Id", "Id", model.Id == 0 ? null : model.Id);
        ViewBag.Classificacoes = new SelectList(new[] { "Alimentos", "Artesanato", "Floricultura" }, model.Classificacao);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Salvar(TipoExpositorItem input)
    {
        if (string.IsNullOrWhiteSpace(input.Descricao))
        {
            ModelState.AddModelError(nameof(input.Descricao), "Informe a descrição.");
        }

        if (string.IsNullOrWhiteSpace(input.Classificacao))
        {
            ModelState.AddModelError(nameof(input.Classificacao), "Selecione a classificação.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Codigos = new SelectList(Itens, "Id", "Id", input.Id == 0 ? null : input.Id);
            ViewBag.Classificacoes = new SelectList(new[] { "Alimentos", "Artesanato", "Floricultura" }, input.Classificacao);
            return View("Index", input);
        }

        if (input.Id == 0)
        {
            input.Id = _nextId++;
            Itens.Add(input);
        }
        else
        {
            var existing = Itens.FirstOrDefault(x => x.Id == input.Id);
            if (existing == null)
            {
                Itens.Add(input);
                _nextId = Math.Max(_nextId, input.Id + 1);
            }
            else
            {
                existing.Descricao = input.Descricao;
                existing.Classificacao = input.Classificacao;
            }
        }

        return RedirectToAction(nameof(Index), new { id = input.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Excluir(int id)
    {
        var existing = Itens.FirstOrDefault(x => x.Id == id);
        if (existing != null)
        {
            Itens.Remove(existing);
        }

        return RedirectToAction(nameof(Index));
    }
}
