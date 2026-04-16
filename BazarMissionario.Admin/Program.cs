using BazarMissionario.Shared.Data;
using BazarMissionario.Shared.Models;
using BazarMissionario.Shared.Repositories;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IExpositoresRepository, ExpositoresRepository>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Conta/Login";
        options.LogoutPath = "/Conta/Sair";
        options.AccessDeniedPath = "/Conta/Login";
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    db.Database.ExecuteSqlRaw("""
        CREATE TABLE IF NOT EXISTS "TiposProduto" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_TiposProduto" PRIMARY KEY AUTOINCREMENT,
            "Descricao" TEXT NOT NULL,
            "Ativo" INTEGER NOT NULL
        );
        """);

    db.Database.ExecuteSqlRaw("""
        CREATE TABLE IF NOT EXISTS "EstoqueProdutos" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_EstoqueProdutos" PRIMARY KEY AUTOINCREMENT,
            "TipoProdutoId" INTEGER NOT NULL,
            "Nome" TEXT NOT NULL,
            "Quantidade" INTEGER NOT NULL,
            "DataCompra" TEXT NOT NULL,
            "ValorCusto" TEXT NOT NULL,
            "ValorVenda" TEXT NOT NULL,
            "Ativo" INTEGER NOT NULL,
            CONSTRAINT "FK_EstoqueProdutos_TiposProduto_TipoProdutoId" FOREIGN KEY ("TipoProdutoId") REFERENCES "TiposProduto" ("Id") ON DELETE CASCADE
        );
        """);

    var conn = db.Database.GetDbConnection();
    if (conn.State != ConnectionState.Open)
    {
        conn.Open();
    }

    var hasDataCompra = false;
    using (var cmd = conn.CreateCommand())
    {
        cmd.CommandText = "PRAGMA table_info('EstoqueProdutos');";
        using var reader = cmd.ExecuteReader();
        var nameIndex = reader.GetOrdinal("name");
        while (reader.Read())
        {
            var col = reader.GetString(nameIndex);
            if (string.Equals(col, "DataCompra", StringComparison.OrdinalIgnoreCase))
            {
                hasDataCompra = true;
                break;
            }
        }
    }

    if (!hasDataCompra)
    {
        db.Database.ExecuteSqlRaw("""ALTER TABLE "EstoqueProdutos" ADD COLUMN "DataCompra" TEXT NOT NULL DEFAULT (CURRENT_TIMESTAMP);""");
    }

    db.Database.ExecuteSqlRaw("""
        CREATE TABLE IF NOT EXISTS "TiposEvento" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_TiposEvento" PRIMARY KEY AUTOINCREMENT,
            "Descricao" TEXT NOT NULL,
            "Ativo" INTEGER NOT NULL
        );
        """);

    db.Database.ExecuteSqlRaw("""
        CREATE TABLE IF NOT EXISTS "Eventos" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_Eventos" PRIMARY KEY AUTOINCREMENT,
            "Nome" TEXT NOT NULL,
            "DataInicio" TEXT NULL,
            "DataFim" TEXT NULL,
            "TipoEventoId" INTEGER NULL,
            "Ativo" INTEGER NOT NULL,
            CONSTRAINT "FK_Eventos_TiposEvento_TipoEventoId" FOREIGN KEY ("TipoEventoId") REFERENCES "TiposEvento" ("Id") ON DELETE RESTRICT
        );
        """);

    db.Database.ExecuteSqlRaw("""
        CREATE TABLE IF NOT EXISTS "Campanhas" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_Campanhas" PRIMARY KEY AUTOINCREMENT,
            "Nome" TEXT NOT NULL,
            "EventoId" INTEGER NULL,
            "Ativo" INTEGER NOT NULL,
            "DataCadastro" TEXT NOT NULL,
            CONSTRAINT "FK_Campanhas_Eventos_EventoId" FOREIGN KEY ("EventoId") REFERENCES "Eventos" ("Id") ON DELETE RESTRICT
        );
        """);

    db.Database.ExecuteSqlRaw("""
        CREATE TABLE IF NOT EXISTS "CampanhaProdutos" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_CampanhaProdutos" PRIMARY KEY AUTOINCREMENT,
            "CampanhaId" INTEGER NOT NULL,
            "EstoqueProdutoId" INTEGER NOT NULL,
            "QuantidadeLiberada" INTEGER NOT NULL,
            CONSTRAINT "FK_CampanhaProdutos_Campanhas_CampanhaId" FOREIGN KEY ("CampanhaId") REFERENCES "Campanhas" ("Id") ON DELETE CASCADE,
            CONSTRAINT "FK_CampanhaProdutos_EstoqueProdutos_EstoqueProdutoId" FOREIGN KEY ("EstoqueProdutoId") REFERENCES "EstoqueProdutos" ("Id") ON DELETE CASCADE
        );
        """);

    db.Database.ExecuteSqlRaw("""
        CREATE TABLE IF NOT EXISTS "Vendas" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_Vendas" PRIMARY KEY AUTOINCREMENT,
            "DataVenda" TEXT NOT NULL,
            "Total" TEXT NOT NULL,
            "Cancelada" INTEGER NOT NULL
        );
        """);

    db.Database.ExecuteSqlRaw("""
        CREATE TABLE IF NOT EXISTS "VendaItens" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_VendaItens" PRIMARY KEY AUTOINCREMENT,
            "VendaId" INTEGER NOT NULL,
            "EstoqueProdutoId" INTEGER NOT NULL,
            "TipoProdutoDescricao" TEXT NOT NULL,
            "ProdutoNome" TEXT NOT NULL,
            "Quantidade" INTEGER NOT NULL,
            "ValorUnitario" TEXT NOT NULL,
            "ValorTotal" TEXT NOT NULL,
            CONSTRAINT "FK_VendaItens_Vendas_VendaId" FOREIGN KEY ("VendaId") REFERENCES "Vendas" ("Id") ON DELETE CASCADE,
            CONSTRAINT "FK_VendaItens_EstoqueProdutos_EstoqueProdutoId" FOREIGN KEY ("EstoqueProdutoId") REFERENCES "EstoqueProdutos" ("Id") ON DELETE RESTRICT
        );
        """);

    var hasCampanhaId = false;
    using (var cmd = conn.CreateCommand())
    {
        cmd.CommandText = "PRAGMA table_info('Vendas');";
        using var reader = cmd.ExecuteReader();
        var nameIndex = reader.GetOrdinal("name");
        while (reader.Read())
        {
            var col = reader.GetString(nameIndex);
            if (string.Equals(col, "CampanhaId", StringComparison.OrdinalIgnoreCase))
            {
                hasCampanhaId = true;
                break;
            }
        }
    }

    if (!hasCampanhaId)
    {
        db.Database.ExecuteSqlRaw("""ALTER TABLE "Vendas" ADD COLUMN "CampanhaId" INTEGER NULL REFERENCES "Campanhas" ("Id") ON DELETE SET NULL;""");
    }

    if (!db.TiposExpositor.Any())
    {
        db.TiposExpositor.AddRange(
            new TipoExpositor { Id = 1, Descricao = "Pessoa Física", Ativo = true },
            new TipoExpositor { Id = 2, Descricao = "Pessoa Jurídica", Ativo = true },
            new TipoExpositor { Id = 3, Descricao = "Produtor Rural", Ativo = true },
            new TipoExpositor { Id = 4, Descricao = "Cooperativa", Ativo = true }
        );
        db.SaveChanges();
    }

    if (!db.TiposProduto.Any())
    {
        db.TiposProduto.AddRange(
            new TipoProduto { Descricao = "Refrigerante", Ativo = true },
            new TipoProduto { Descricao = "Água", Ativo = true },
            new TipoProduto { Descricao = "Suco", Ativo = true },
            new TipoProduto { Descricao = "Espetinho", Ativo = true }
        );
        db.SaveChanges();
    }
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
