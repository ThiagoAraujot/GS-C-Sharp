using ProjetoGS.ApiService.Models;

namespace ProjetoGS.ApiService.Repositories.Interfaces;

public interface ITecnologiaRepository : IRepository<Tecnologia>
{
    Task<IEnumerable<Tecnologia>> GetAllWithRelationsAsync();
}
