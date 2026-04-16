using BazarMissionario.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace BazarMissionario.Shared.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Expositor> Expositores => Set<Expositor>();
    public DbSet<TipoExpositor> TiposExpositor => Set<TipoExpositor>();
    public DbSet<TipoProduto> TiposProduto => Set<TipoProduto>();
    public DbSet<EstoqueProduto> EstoqueProdutos => Set<EstoqueProduto>();
    public DbSet<Venda> Vendas => Set<Venda>();
    public DbSet<VendaItem> VendaItens => Set<VendaItem>();
    public DbSet<TipoEvento> TiposEvento => Set<TipoEvento>();
    public DbSet<Evento> Eventos => Set<Evento>();
    public DbSet<Campanha> Campanhas => Set<Campanha>();
    public DbSet<CampanhaProduto> CampanhaProdutos => Set<CampanhaProduto>();
}
