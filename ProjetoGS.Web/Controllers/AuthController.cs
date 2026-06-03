using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using ProjetoGS.Web.Models.ViewModels;
using ProjetoGS.Web.Services;

namespace ProjetoGS.Web.Controllers;

/// <summary>
/// Owns cookie-based authentication with Claims for the MVC front-end
/// (Requirements 10, 13.8, 13.9, 13.10). All credential verification is delegated
/// to the ApiService through <see cref="IUsuarioService"/>; this controller only
/// builds the <see cref="ClaimsPrincipal"/> and manages the auth cookie.
/// </summary>
public class AuthController : Controller
{
    private readonly IUsuarioService _usuarioService;

    public AuthController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    // GET /Auth/Login (Requirement 13.8)
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginVm());
    }

    // POST /Auth/Login (Requirements 10.2, 10.3, 10.6)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVm vm, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        UsuarioRespostaVm? usuario;
        try
        {
            usuario = await _usuarioService.LoginAsync(vm.Email, vm.Senha);
        }
        catch (ApiServiceException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }

        // null => API responded 401: invalid credentials. Do not create a
        // ClaimsPrincipal or issue a cookie (Requirement 10.6).
        if (usuario is null)
        {
            ModelState.AddModelError(string.Empty, "Email ou senha inválidos.");
            return View(vm);
        }

        // Build the Claims_Principal from the API identity data (Requirement 10.2).
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.Nome),
            new(ClaimTypes.Email, usuario.Email),
            new(ClaimTypes.Role, usuario.Perfil)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        // Issue the authentication cookie (Requirement 10.3).
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        // Redirect to the Dashboard "/".
        return RedirectToAction("Index", "Home");
    }

    // GET /Auth/Register (Requirement 13.9)
    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegistrarVm());
    }

    // POST /Auth/Register (Requirements 7.1, 7.2)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegistrarVm vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        bool registrado;
        try
        {
            registrado = await _usuarioService.RegistrarAsync(vm);
        }
        catch (ApiServiceException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }

        // false => API responded 409: email already registered.
        if (!registrado)
        {
            ModelState.AddModelError(nameof(RegistrarVm.Email), "Este Email já está registrado.");
            return View(vm);
        }

        TempData["SuccessMessage"] = "Registro concluído com sucesso. Faça login para continuar.";
        return RedirectToAction(nameof(Login));
    }

    // GET/POST /Auth/Logout (Requirements 10.4, 13.10)
    [HttpGet]
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }
}
