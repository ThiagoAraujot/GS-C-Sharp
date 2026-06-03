using ProjetoGS.Web.Models.ViewModels;

namespace ProjetoGS.Web.Services;

/// <summary>
/// Encapsulates all HttpClient calls to the ApiService Categorias endpoints
/// (Requirement 9.3). Methods throw <see cref="ApiServiceException"/> on
/// failure/timeout/non-success so callers never present stale data.
/// </summary>
public interface ICategoriaService
{
    Task<List<CategoriaVm>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<CategoriaVm?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task CreateAsync(CategoriaFormVm vm, CancellationToken cancellationToken = default);

    Task UpdateAsync(int id, CategoriaFormVm vm, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a category. Returns false when the API reports HTTP 409 (the category is
    /// in use by one or more technologies); throws on any other failure.
    /// </summary>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
