using System.Net;
using System.Net.Http.Json;
using ProjetoGS.Web.Models.ViewModels;

namespace ProjetoGS.Web.Services;

/// <summary>
/// Typed HttpClient service for the Categorias API endpoints, using
/// System.Net.Http.Json for concise JSON calls (Requirement 9.2, 9.3).
/// </summary>
public class CategoriaService : ICategoriaService
{
    private readonly HttpClient _httpClient;

    public CategoriaService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<CategoriaVm>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.GetAsync("/api/categorias", cancellationToken);
            EnsureSuccess(response, "Não foi possível carregar as categorias.");

            var categorias = await response.Content
                .ReadFromJsonAsync<List<CategoriaVm>>(cancellationToken);
            return categorias ?? new List<CategoriaVm>();
        }
        catch (Exception ex) when (IsTransport(ex))
        {
            throw new ApiServiceException("Falha de comunicação ao carregar as categorias.", ex);
        }
    }

    public async Task<CategoriaVm?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.GetAsync($"/api/categorias/{id}", cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            EnsureSuccess(response, "Não foi possível carregar a categoria.");

            return await response.Content.ReadFromJsonAsync<CategoriaVm>(cancellationToken);
        }
        catch (Exception ex) when (IsTransport(ex))
        {
            throw new ApiServiceException("Falha de comunicação ao carregar a categoria.", ex);
        }
    }

    public async Task CreateAsync(CategoriaFormVm vm, CancellationToken cancellationToken = default)
    {
        var payload = ToPayload(vm);
        try
        {
            using var response = await _httpClient.PostAsJsonAsync("/api/categorias", payload, cancellationToken);
            EnsureSuccess(response, "Não foi possível criar a categoria.");
        }
        catch (Exception ex) when (IsTransport(ex))
        {
            throw new ApiServiceException("Falha de comunicação ao criar a categoria.", ex);
        }
    }

    public async Task UpdateAsync(int id, CategoriaFormVm vm, CancellationToken cancellationToken = default)
    {
        var payload = ToPayload(vm);
        try
        {
            using var response = await _httpClient.PutAsJsonAsync($"/api/categorias/{id}", payload, cancellationToken);
            EnsureSuccess(response, "Não foi possível atualizar a categoria.");
        }
        catch (Exception ex) when (IsTransport(ex))
        {
            throw new ApiServiceException("Falha de comunicação ao atualizar a categoria.", ex);
        }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.DeleteAsync($"/api/categorias/{id}", cancellationToken);

            // 409 means the category is referenced by a technology and cannot be removed.
            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                return false;
            }

            EnsureSuccess(response, "Não foi possível remover a categoria.");
            return true;
        }
        catch (Exception ex) when (IsTransport(ex))
        {
            throw new ApiServiceException("Falha de comunicação ao remover a categoria.", ex);
        }
    }

    private static object ToPayload(CategoriaFormVm vm) => new
    {
        nome = vm.Nome,
        descricao = vm.Descricao,
        icone = vm.Icone
    };

    private static void EnsureSuccess(HttpResponseMessage response, string message)
    {
        if (!response.IsSuccessStatusCode)
        {
            throw new ApiServiceException($"{message} (HTTP {(int)response.StatusCode})");
        }
    }

    private static bool IsTransport(Exception ex) =>
        ex is HttpRequestException or TaskCanceledException or OperationCanceledException;
}
