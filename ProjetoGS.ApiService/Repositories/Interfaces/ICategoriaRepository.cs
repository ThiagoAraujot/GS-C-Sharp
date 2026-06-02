using ProjetoGS.ApiService.Models;

namespace ProjetoGS.ApiService.Repositories.Interfaces;

public interface ICategoriaRepository : IRepository<CategoriaImpacto>
{
    Task<bool> IsInUseAsync(int categoriaId);
}
