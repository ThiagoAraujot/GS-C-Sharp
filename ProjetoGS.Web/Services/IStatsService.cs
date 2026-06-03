using ProjetoGS.Web.Models.ViewModels;

namespace ProjetoGS.Web.Services;

/// <summary>
/// Encapsulates the HttpClient call to the ApiService statistics endpoint used by
/// the Dashboard (Requirement 9.3, 12.1).
/// </summary>
public interface IStatsService
{
    /// <summary>
    /// Retrieves aggregated catalog statistics. Throws <see cref="ApiServiceException"/>
    /// on failure/timeout/non-success so the Dashboard never presents stale data.
    /// </summary>
    Task<StatsVm> GetStatsAsync(CancellationToken cancellationToken = default);
}
