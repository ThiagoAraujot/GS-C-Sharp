using ProjetoGS.Web.Models.ViewModels;

namespace ProjetoGS.Web.Services;

/// <summary>
/// Encapsulates all HttpClient calls to the ApiService Tecnologias endpoints
/// (Requirement 9.3). Every method throws <see cref="ApiServiceException"/> on
/// failure/timeout/non-success so callers never present stale data.
/// </summary>
public interface ITecnologiaService
{
    Task<List<TecnologiaVm>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<TecnologiaVm?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task CreateAsync(TecnologiaFormVm vm, CancellationToken cancellationToken = default);

    Task UpdateAsync(int id, TecnologiaFormVm vm, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
