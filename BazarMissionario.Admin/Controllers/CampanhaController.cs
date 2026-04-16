using BazarMissionario.Shared.Data;
using BazarMissionario.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BazarMissionario.Admin.Controllers;

[Authorize]
public class CampanhaController : Controller
{
    private readonly AppDbContext _db;

    public CampanhaController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var campanhas = await _db.Campanhas
            .Include(c => c.Evento)
            .OrderByDescending(c => c.Id)
            .ToListAsync();
        return View(campanhas);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Eventos = new SelectList(await _db.Eventos.Where(e => e.Ativo).ToListAsync(), "Id", "Nome");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Campanha campanha)
    {
        if (ModelState.IsValid)
        {
            _db.Campanhas.Add(campanha);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = campanha.Id });
        }
        ViewBag.Eventos = new SelectList(await _db.Eventos.Where(e => e.Ativo).ToListAsync(), "Id", "Nome", campanha.EventoId);
        return View(campanha);
    }

    public async Task<IActionResult> Details(int id)
    {
        var campanha = await _db.Campanhas
            .Include(c => c.Evento)
            .Include(c => c.Produtos)
                .ThenInclude(p => p.EstoqueProduto)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (campanha == null) return NotFound();

        ViewBag.ProdutosDisponiveis = new SelectList(await _db.EstoqueProdutos.Where(e => e.Ativo).ToListAsync(), "Id", "Nome");

        return View(campanha);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddProduto(int campanhaId, int estoqueProdutoId, int quantidadeLiberada)
    {
        var campanha = await _db.Campanhas.Include(c => c.Produtos).FirstOrDefaultAsync(c => c.Id == campanhaId);
        if (campanha == null) return NotFound();

        var produtoExistente = campanha.Produtos.FirstOrDefault(p => p.EstoqueProdutoId == estoqueProdutoId);
        if (produtoExistente != null)
        {
            produtoExistente.QuantidadeLiberada += quantidadeLiberada;
        }
        else
        {
            campanha.Produtos.Add(new CampanhaProduto
            {
                CampanhaId = campanhaId,
                EstoqueProdutoId = estoqueProdutoId,
                QuantidadeLiberada = quantidadeLiberada
            });
        }

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = campanhaId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveProduto(int id)
    {
        var produto = await _db.CampanhaProdutos.FindAsync(id);
        if (produto != null)
        {
            _db.CampanhaProdutos.Remove(produto);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = produto.CampanhaId });
        }
        return RedirectToAction(nameof(Index));
    }
}
