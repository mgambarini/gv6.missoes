using Microsoft.EntityFrameworkCore;
using BazarMissionario.Shared.Data;
using BazarMissionario.Shared.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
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
}

app.MapRazorPages();

app.Run();
