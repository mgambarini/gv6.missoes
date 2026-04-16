using BazarMissionario.Admin.Infrastructure;
using BazarMissionario.Admin.Models;
using BazarMissionario.Shared.Data;
using BazarMissionario.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BazarMissionario.Admin.Controllers;

[Authorize]
public class VendasController : Controller
{
    private const string CarrinhoKey = "vendas.carrinho";
    private readonly AppDbContext _db;

    public VendasController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = HttpContext.Session.GetJson<VendaCaixaViewModel>(CarrinhoKey) ?? new VendaCaixaViewModel();

        var campanhasAtivas = await _db.Campanhas
            .Where(c => c.Ativo)
            .OrderBy(c => c.Nome)
            .ToListAsync();
        ViewBag.Campanhas = campanhasAtivas;

        if (model.CampanhaId.HasValue)
        {
            var campanhaProdutos = await _db.CampanhaProdutos
                .Where(cp => cp.CampanhaId == model.CampanhaId)
                .ToDictionaryAsync(cp => cp.EstoqueProdutoId, cp => cp.QuantidadeLiberada);
            
            ViewBag.CampanhaProdutos = campanhaProdutos;

            var ids = campanhaProdutos.Keys.ToList();
            var estoqueCampanha = await _db.EstoqueProdutos
                .Include(e => e.TipoProduto)
                .Where(e => e.Ativo && ids.Contains(e.Id))
                .OrderBy(e => e.TipoProduto!.Descricao)
                .ThenBy(e => e.Nome)
                .ToListAsync();
            ViewBag.Estoque = estoqueCampanha;
        }
        else
        {
            ViewBag.CampanhaProdutos = new Dictionary<int, int>();

            var estoque = await _db.EstoqueProdutos
                .Include(e => e.TipoProduto)
                .Where(e => e.Ativo && e.Quantidade > 0)
                .OrderBy(e => e.TipoProduto!.Descricao)
                .ThenBy(e => e.Nome)
                .ToListAsync();
            ViewBag.Estoque = estoque;
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SetCampanha(int? campanhaId)
    {
        var model = HttpContext.Session.GetJson<VendaCaixaViewModel>(CarrinhoKey) ?? new VendaCaixaViewModel();
        model.CampanhaId = campanhaId;
        HttpContext.Session.SetJson(CarrinhoKey, model);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AtualizarQuantidades(Dictionary<int, int> quantidades)
    {
        var estoqueIds = quantidades
            .Where(kv => kv.Value > 0)
            .Select(kv => kv.Key)
            .Distinct()
            .ToList();

        if (estoqueIds.Count == 0)
        {
            HttpContext.Session.Remove(CarrinhoKey);
            return RedirectToAction(nameof(Index));
        }

        var estoques = await _db.EstoqueProdutos
            .Include(e => e.TipoProduto)
            .Where(e => estoqueIds.Contains(e.Id) && e.Ativo)
            .ToListAsync();

        var carrinho = new VendaCaixaViewModel();
        var modelAnterior = HttpContext.Session.GetJson<VendaCaixaViewModel>(CarrinhoKey) ?? new VendaCaixaViewModel();
        carrinho.CampanhaId = modelAnterior.CampanhaId;

        Dictionary<int, int>? campanhaProdutos = null;
        if (carrinho.CampanhaId.HasValue)
        {
            campanhaProdutos = await _db.CampanhaProdutos
                .Where(cp => cp.CampanhaId == carrinho.CampanhaId)
                .ToDictionaryAsync(cp => cp.EstoqueProdutoId, cp => cp.QuantidadeLiberada);
        }

        foreach (var id in estoqueIds)
        {
            var qtd = quantidades.TryGetValue(id, out var v) ? v : 0;
            if (qtd <= 0)
            {
                continue;
            }

            if (qtd > 20)
            {
                qtd = 20;
            }

            var estoque = estoques.FirstOrDefault(e => e.Id == id);
            if (estoque == null)
            {
                continue;
            }

            if (qtd > estoque.Quantidade)
            {
                TempData["Erro"] = $"Estoque insuficiente para {estoque.Nome}. Disponível: {estoque.Quantidade}.";
                return RedirectToAction(nameof(Index));
            }

            if (campanhaProdutos != null)
            {
                if (!campanhaProdutos.TryGetValue(id, out var liberada))
                {
                    TempData["Erro"] = $"Produto {estoque.Nome} não está liberado para esta campanha.";
                    return RedirectToAction(nameof(Index));
                }

                if (qtd > liberada)
                {
                    TempData["Erro"] = $"Quantidade de {estoque.Nome} excede o liberado para a campanha ({liberada} un).";
                    return RedirectToAction(nameof(Index));
                }
            }

            carrinho.Itens.Add(new VendaCarrinhoItem
            {
                EstoqueProdutoId = estoque.Id,
                TipoProduto = estoque.TipoProduto?.Descricao ?? "",
                Produto = estoque.Nome,
                Quantidade = qtd,
                ValorUnitario = estoque.ValorVenda
            });
        }

        HttpContext.Session.SetJson(CarrinhoKey, carrinho);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdicionarItem(int estoqueProdutoId, int quantidade)
    {
        if (quantidade <= 0)
        {
            TempData["Erro"] = "Informe a quantidade.";
            return RedirectToAction(nameof(Index));
        }

        var estoque = await _db.EstoqueProdutos
            .Include(e => e.TipoProduto)
            .FirstOrDefaultAsync(e => e.Id == estoqueProdutoId);

        if (estoque == null || !estoque.Ativo)
        {
            TempData["Erro"] = "Produto não encontrado.";
            return RedirectToAction(nameof(Index));
        }

        var carrinho = HttpContext.Session.GetJson<VendaCaixaViewModel>(CarrinhoKey) ?? new VendaCaixaViewModel();
        var existente = carrinho.Itens.FirstOrDefault(i => i.EstoqueProdutoId == estoqueProdutoId);
        var qtdNoCarrinho = existente?.Quantidade ?? 0;

        if (qtdNoCarrinho + quantidade > estoque.Quantidade)
        {
            TempData["Erro"] = $"Estoque insuficiente. Disponível: {estoque.Quantidade}.";
            return RedirectToAction(nameof(Index));
        }

        if (carrinho.CampanhaId.HasValue)
        {
            var campanhaProduto = await _db.CampanhaProdutos
                .FirstOrDefaultAsync(cp => cp.CampanhaId == carrinho.CampanhaId && cp.EstoqueProdutoId == estoqueProdutoId);
            
            if (campanhaProduto == null)
            {
                TempData["Erro"] = "Produto não liberado para esta campanha.";
                return RedirectToAction(nameof(Index));
            }

            if ((qtdNoCarrinho + quantidade) > campanhaProduto.QuantidadeLiberada)
            {
                TempData["Erro"] = $"Quantidade excede o liberado para a campanha ({campanhaProduto.QuantidadeLiberada} un).";
                return RedirectToAction(nameof(Index));
            }
        }

        var valorUnitario = estoque.ValorVenda;
        if (existente == null)
        {
            carrinho.Itens.Add(new VendaCarrinhoItem
            {
                EstoqueProdutoId = estoqueProdutoId,
                TipoProduto = estoque.TipoProduto?.Descricao ?? "",
                Produto = estoque.Nome,
                Quantidade = quantidade,
                ValorUnitario = valorUnitario
            });
        }
        else
        {
            existente.Quantidade += quantidade;
            existente.ValorUnitario = valorUnitario;
        }

        HttpContext.Session.SetJson(CarrinhoKey, carrinho);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoverItem(int estoqueProdutoId)
    {
        var carrinho = HttpContext.Session.GetJson<VendaCaixaViewModel>(CarrinhoKey) ?? new VendaCaixaViewModel();
        carrinho.Itens.RemoveAll(i => i.EstoqueProdutoId == estoqueProdutoId);
        HttpContext.Session.SetJson(CarrinhoKey, carrinho);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Limpar()
    {
        HttpContext.Session.Remove(CarrinhoKey);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Finalizar()
    {
        var carrinho = HttpContext.Session.GetJson<VendaCaixaViewModel>(CarrinhoKey);
        if (carrinho == null || carrinho.Itens.Count == 0)
        {
            TempData["Erro"] = "Carrinho vazio.";
            return RedirectToAction(nameof(Index));
        }

        await using var tx = await _db.Database.BeginTransactionAsync();

        var estoqueIds = carrinho.Itens.Select(i => i.EstoqueProdutoId).Distinct().ToList();
        var estoques = await _db.EstoqueProdutos
            .Include(e => e.TipoProduto)
            .Where(e => estoqueIds.Contains(e.Id))
            .ToListAsync();

        foreach (var item in carrinho.Itens)
        {
            var estoque = estoques.FirstOrDefault(e => e.Id == item.EstoqueProdutoId);
            if (estoque == null || !estoque.Ativo)
            {
                TempData["Erro"] = "Um dos itens não está mais disponível.";
                return RedirectToAction(nameof(Index));
            }

            if (estoque.Quantidade < item.Quantidade)
            {
                TempData["Erro"] = $"Estoque insuficiente para {estoque.Nome}. Disponível: {estoque.Quantidade}.";
                return RedirectToAction(nameof(Index));
            }
        }

        var venda = new Venda
        {
            DataVenda = DateTime.Now,
            Total = carrinho.Total,
            Cancelada = false,
            CampanhaId = carrinho.CampanhaId
        };

        _db.Vendas.Add(venda);
        await _db.SaveChangesAsync();

        foreach (var item in carrinho.Itens)
        {
            var estoque = estoques.First(e => e.Id == item.EstoqueProdutoId);
            estoque.Quantidade -= item.Quantidade;

            if (carrinho.CampanhaId.HasValue)
            {
                var campanhaProduto = await _db.CampanhaProdutos
                    .FirstOrDefaultAsync(cp => cp.CampanhaId == carrinho.CampanhaId && cp.EstoqueProdutoId == estoque.Id);
                
                if (campanhaProduto != null)
                {
                    campanhaProduto.QuantidadeLiberada -= item.Quantidade;
                }
            }

            _db.VendaItens.Add(new VendaItem
            {
                VendaId = venda.Id,
                EstoqueProdutoId = estoque.Id,
                TipoProdutoDescricao = estoque.TipoProduto?.Descricao ?? item.TipoProduto,
                ProdutoNome = estoque.Nome,
                Quantidade = item.Quantidade,
                ValorUnitario = estoque.ValorVenda,
                ValorTotal = item.Quantidade * estoque.ValorVenda
            });
        }

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        HttpContext.Session.Remove(CarrinhoKey);
        return RedirectToAction(nameof(Recibo), new { id = venda.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Recibo(int id)
    {
        var venda = await _db.Vendas.FirstOrDefaultAsync(v => v.Id == id);
        if (venda == null)
        {
            return NotFound();
        }

        var itens = await _db.VendaItens
            .Where(i => i.VendaId == id)
            .OrderBy(i => i.TipoProdutoDescricao)
            .ThenBy(i => i.ProdutoNome)
            .ToListAsync();

        ViewBag.ReciboPrefixo = "02";
        ViewBag.ReciboTitulo1 = "Programação - Missões , ";
        ViewBag.ReciboTitulo2 = "Missões pibpenha";
        ViewBag.ReciboConsumo = "Consumir no local";
        ViewBag.Itens = itens;
        return View(venda);
    }
}
