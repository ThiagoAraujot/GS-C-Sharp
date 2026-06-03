using ProjetoGS.Web.Models.ViewModels;

namespace ProjetoGS.Web.Services;

/// <summary>
/// Encapsulates HttpClient calls to the ApiService Usuarios endpoints (Requirement 9.3).
/// </summary>
public interface IUsuarioService
{
    /// <summary>
    /// Authenticates against the API. Returns the identity data on success, or null when
    /// the API responds with HTTP 401 (invalid credentials). Throws
    /// <see cref="ApiServiceException"/> on failure/timeout/other non-success status.
    /// </summary>
    Task<UsuarioRespostaVm?> LoginAsync(string email, string senha, CancellationToken cancellationToken = default);

    /// <summary>
    /// Registers a new user. Returns true on success, or false when the API responds with
    /// HTTP 409 (email already registered). Throws <see cref="ApiServiceException"/> on
    /// failure/timeout/other non-success status.
    /// </summary>
    Task<bool> RegistrarAsync(RegistrarVm vm, CancellationToken cancellationToken = default);
}
