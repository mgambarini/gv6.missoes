using BazarMissionario.Shared.Data;
using BazarMissionario.Shared.Models;
using BazarMissionario.Admin.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BazarMissionario.Admin.Controllers;

[Authorize]
public class EstoqueProdutosController : Controller
{
    private readonly AppDbContext _db;

    public EstoqueProdutosController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? id = null)
    {
        var tipos = await _db.TiposProduto.Where(t => t.Ativo).OrderBy(t => t.Descricao).ToListAsync();
        ViewBag.TiposProduto = new SelectList(tipos, "Id", "Descricao");

        var lista = await _db.EstoqueProdutos
            .Include(x => x.TipoProduto)
            .OrderBy(x => x.TipoProduto!.Descricao)
            .ThenBy(x => x.Nome)
            .ToListAsync();

        ViewBag.Lista = lista;

        EstoqueCompraViewModel model;
        if (id.HasValue)
        {
            var estoque = await _db.EstoqueProdutos.FirstOrDefaultAsync(x => x.Id == id.Value);
            if (estoque == null)
            {
                model = new EstoqueCompraViewModel();
            }
            else
            {
                model = new EstoqueCompraViewModel
                {
                    Id = estoque.Id,
                    TipoProdutoId = estoque.TipoProdutoId,
                    Nome = estoque.Nome,
                    EstoqueAtual = estoque.Quantidade,
                    QuantidadeCompra = 0,
                    DataCompra = estoque.DataCompra,
                    ValorCusto = estoque.ValorCusto,
                    ValorVenda = estoque.ValorVenda,
                    Ativo = estoque.Ativo
                };
            }
        }
        else
        {
            model = new EstoqueCompraViewModel();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Salvar(EstoqueCompraViewModel input)
    {
        if (!ModelState.IsValid)
        {
            var tipos = await _db.TiposProduto.Where(t => t.Ativo).OrderBy(t => t.Descricao).ToListAsync();
            ViewBag.TiposProduto = new SelectList(tipos, "Id", "Descricao", input.TipoProdutoId);
            ViewBag.Lista = await _db.EstoqueProdutos.Include(x => x.TipoProduto).ToListAsync();
            return View("Index", input);
        }

        var nomeNormalizado = (input.Nome ?? "").Trim();
        if (string.IsNullOrWhiteSpace(nomeNormalizado))
        {
            ModelState.AddModelError(nameof(input.Nome), "Informe o nome do produto.");
        }

        if (input.QuantidadeCompra <= 0)
        {
            ModelState.AddModelError(nameof(input.QuantidadeCompra), "Informe a quantidade comprada.");
        }

        if (!ModelState.IsValid)
        {
            var tipos = await _db.TiposProduto.Where(t => t.Ativo).OrderBy(t => t.Descricao).ToListAsync();
            ViewBag.TiposProduto = new SelectList(tipos, "Id", "Descricao", input.TipoProdutoId);
            ViewBag.Lista = await _db.EstoqueProdutos.Include(x => x.TipoProduto).ToListAsync();
            return View("Index", input);
        }

        var nomeKey = nomeNormalizado.ToLower();

        if (!input.Id.HasValue || input.Id.Value == 0)
        {
            var existing = await _db.EstoqueProdutos.FirstOrDefaultAsync(x =>
                x.TipoProdutoId == input.TipoProdutoId &&
                x.Nome.ToLower() == nomeKey);

            if (existing == null)
            {
                _db.EstoqueProdutos.Add(new EstoqueProduto
                {
                    TipoProdutoId = input.TipoProdutoId,
                    Nome = nomeNormalizado,
                    Quantidade = input.QuantidadeCompra,
                    DataCompra = input.DataCompra,
                    ValorCusto = input.ValorCusto,
                    ValorVenda = input.ValorVenda,
                    Ativo = input.Ativo
                });
            }
            else
            {
                existing.Quantidade += input.QuantidadeCompra;
                existing.DataCompra = input.DataCompra;
                existing.ValorCusto = input.ValorCusto;
                existing.ValorVenda = input.ValorVenda;
                existing.Ativo = input.Ativo;
            }
        }
        else
        {
            var existing = await _db.EstoqueProdutos.FirstOrDefaultAsync(x => x.Id == input.Id.Value);
            if (existing == null)
            {
                return RedirectToAction(nameof(Index));
            }

            existing.TipoProdutoId = input.TipoProdutoId;
            existing.Nome = nomeNormalizado;
            existing.Quantidade += input.QuantidadeCompra;
            existing.DataCompra = input.DataCompra;
            existing.ValorCusto = input.ValorCusto;
            existing.ValorVenda = input.ValorVenda;
            existing.Ativo = input.Ativo;
        }

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var existing = await _db.EstoqueProdutos.FirstOrDefaultAsync(x => x.Id == id);
        if (existing != null)
        {
            _db.EstoqueProdutos.Remove(existing);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
