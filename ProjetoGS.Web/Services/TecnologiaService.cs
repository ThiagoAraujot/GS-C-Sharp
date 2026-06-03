using System.Net;
using System.Net.Http.Json;
using ProjetoGS.Web.Models.ViewModels;

namespace ProjetoGS.Web.Services;

/// <summary>
/// Typed HttpClient service for the Tecnologias API endpoints, using
/// System.Net.Http.Json for concise JSON calls (Requirement 9.2, 9.3).
/// </summary>
public class TecnologiaService : ITecnologiaService
{
    private readonly HttpClient _httpClient;

    public TecnologiaService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<TecnologiaVm>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.GetAsync("/api/tecnologias", cancellationToken);
            EnsureSuccess(response, "Não foi possível carregar as tecnologias.");

            var tecnologias = await response.Content
                .ReadFromJsonAsync<List<TecnologiaVm>>(cancellationToken);
            return tecnologias ?? new List<TecnologiaVm>();
        }
        catch (Exception ex) when (IsTransport(ex))
        {
            throw new ApiServiceException("Falha de comunicação ao carregar as tecnologias.", ex);
        }
    }

    public async Task<TecnologiaVm?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.GetAsync($"/api/tecnologias/{id}", cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            EnsureSuccess(response, "Não foi possível carregar a tecnologia.");

            return await response.Content.ReadFromJsonAsync<TecnologiaVm>(cancellationToken);
        }
        catch (Exception ex) when (IsTransport(ex))
        {
            throw new ApiServiceException("Falha de comunicação ao carregar a tecnologia.", ex);
        }
    }

    public async Task CreateAsync(TecnologiaFormVm vm, CancellationToken cancellationToken = default)
    {
        var payload = ToPayload(vm);
        try
        {
            using var response = await _httpClient.PostAsJsonAsync("/api/tecnologias", payload, cancellationToken);
            EnsureSuccess(response, "Não foi possível criar a tecnologia.");
        }
        catch (Exception ex) when (IsTransport(ex))
        {
            throw new ApiServiceException("Falha de comunicação ao criar a tecnologia.", ex);
        }
    }

    public async Task UpdateAsync(int id, TecnologiaFormVm vm, CancellationToken cancellationToken = default)
    {
        var payload = ToPayload(vm);
        try
        {
            using var response = await _httpClient.PutAsJsonAsync($"/api/tecnologias/{id}", payload, cancellationToken);
            EnsureSuccess(response, "Não foi possível atualizar a tecnologia.");
        }
        catch (Exception ex) when (IsTransport(ex))
        {
            throw new ApiServiceException("Falha de comunicação ao atualizar a tecnologia.", ex);
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.DeleteAsync($"/api/tecnologias/{id}", cancellationToken);
            EnsureSuccess(response, "Não foi possível remover a tecnologia.");
        }
        catch (Exception ex) when (IsTransport(ex))
        {
            throw new ApiServiceException("Falha de comunicação ao remover a tecnologia.", ex);
        }
    }

    private static object ToPayload(TecnologiaFormVm vm) => new
    {
        nome = vm.Nome,
        descricao = vm.Descricao,
        anoOrigem = vm.AnoOrigem,
        missaoEspacialRelacionada = vm.MissaoEspacialRelacionada,
        imagemUrl = vm.ImagemUrl,
        categoriaImpactoId = vm.CategoriaImpactoId,
        criadoPorUsuarioId = vm.CriadoPorUsuarioId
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
