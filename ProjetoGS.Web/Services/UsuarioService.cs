using System.Net;
using System.Net.Http.Json;
using ProjetoGS.Web.Models.ViewModels;

namespace ProjetoGS.Web.Services;

/// <summary>
/// Typed HttpClient service for the Usuarios API endpoints, using
/// System.Net.Http.Json for concise JSON calls (Requirement 9.2, 9.3).
/// </summary>
public class UsuarioService : IUsuarioService
{
    private readonly HttpClient _httpClient;

    public UsuarioService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<UsuarioRespostaVm?> LoginAsync(string email, string senha, CancellationToken cancellationToken = default)
    {
        var payload = new { email, senha };
        try
        {
            using var response = await _httpClient.PostAsJsonAsync("/api/usuarios/login", payload, cancellationToken);

            // 401 => invalid credentials: surface as null, not an error.
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return null;
            }

            EnsureSuccess(response, "Não foi possível efetuar o login.");

            return await response.Content.ReadFromJsonAsync<UsuarioRespostaVm>(cancellationToken);
        }
        catch (Exception ex) when (IsTransport(ex))
        {
            throw new ApiServiceException("Falha de comunicação ao efetuar o login.", ex);
        }
    }

    public async Task<bool> RegistrarAsync(RegistrarVm vm, CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            nome = vm.Nome,
            email = vm.Email,
            senha = vm.Senha,
            perfil = vm.Perfil
        };

        try
        {
            using var response = await _httpClient.PostAsJsonAsync("/api/usuarios/registrar", payload, cancellationToken);

            // 409 => email already registered: surface as false, not an error.
            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                return false;
            }

            EnsureSuccess(response, "Não foi possível concluir o registro.");
            return true;
        }
        catch (Exception ex) when (IsTransport(ex))
        {
            throw new ApiServiceException("Falha de comunicação ao concluir o registro.", ex);
        }
    }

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
