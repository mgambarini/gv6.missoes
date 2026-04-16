using BazarMissionario.Shared.Models;

namespace BazarMissionario.Shared.Repositories;

public interface IExpositoresRepository
{
    Task<IEnumerable<Expositor>> GetAllAsync(string? busca = null, bool? ativo = null);
    Task<Expositor?> GetByIdAsync(int id);
    Task AddAsync(Expositor expositor);
    Task UpdateAsync(Expositor expositor);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> CnpjCpfExisteAsync(string cnpjCpf, int? ignorarId = null);
    Task<IEnumerable<TipoExpositor>> GetTiposAsync();
}
