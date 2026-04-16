using BazarMissionario.Shared.Data;
using BazarMissionario.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace BazarMissionario.Shared.Repositories;

public class ExpositoresRepository : IExpositoresRepository
{
    private readonly AppDbContext _context;

    public ExpositoresRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Expositor>> GetAllAsync(string? busca = null, bool? ativo = null)
    {
        var query = _context.Expositores
            .Include(e => e.TipoExpositor)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            query = query.Where(e =>
                e.Nome.Contains(busca) ||
                (e.CnpjCpf != null && e.CnpjCpf.Contains(busca)) ||
                (e.Responsavel != null && e.Responsavel.Contains(busca)));
        }

        if (ativo.HasValue)
        {
            query = query.Where(e => e.Ativo == ativo.Value);
        }

        return await query.OrderBy(e => e.Nome).ToListAsync();
    }

    public async Task<Expositor?> GetByIdAsync(int id) =>
        await _context.Expositores
            .Include(e => e.TipoExpositor)
            .FirstOrDefaultAsync(e => e.Id == id);

    public async Task AddAsync(Expositor expositor)
    {
        expositor.DataCadastro = DateTime.Now;
        _context.Expositores.Add(expositor);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Expositor expositor)
    {
        _context.Expositores.Update(expositor);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var expositor = await _context.Expositores.FindAsync(id);
        if (expositor != null)
        {
            _context.Expositores.Remove(expositor);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id) =>
        await _context.Expositores.AnyAsync(e => e.Id == id);

    public async Task<bool> CnpjCpfExisteAsync(string cnpjCpf, int? ignorarId = null)
    {
        var query = _context.Expositores.Where(e => e.CnpjCpf == cnpjCpf);
        if (ignorarId.HasValue)
        {
            query = query.Where(e => e.Id != ignorarId.Value);
        }

        return await query.AnyAsync();
    }

    public async Task<IEnumerable<TipoExpositor>> GetTiposAsync() =>
        await _context.TiposExpositor
            .Where(t => t.Ativo)
            .OrderBy(t => t.Descricao)
            .ToListAsync();
}
