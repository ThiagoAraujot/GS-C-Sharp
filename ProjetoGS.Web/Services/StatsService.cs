using System.Net.Http.Json;
using ProjetoGS.Web.Models.ViewModels;

namespace ProjetoGS.Web.Services;

/// <summary>
/// Typed HttpClient service for the statistics endpoint, using
/// System.Net.Http.Json for concise JSON calls (Requirement 9.2, 9.3).
/// </summary>
public class StatsService : IStatsService
{
    private readonly HttpClient _httpClient;

    public StatsService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<StatsVm> GetStatsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.GetAsync("/api/tecnologias/stats", cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                throw new ApiServiceException(
                    $"Não foi possível carregar as estatísticas do catálogo. (HTTP {(int)response.StatusCode})");
            }

            var stats = await response.Content.ReadFromJsonAsync<StatsVm>(cancellationToken);
            return stats ?? throw new ApiServiceException("As estatísticas do catálogo retornaram vazias.");
        }
        catch (Exception ex) when (
            ex is HttpRequestException or TaskCanceledException or OperationCanceledException)
        {
            throw new ApiServiceException("Falha de comunicação ao carregar as estatísticas do catálogo.", ex);
        }
    }
}
