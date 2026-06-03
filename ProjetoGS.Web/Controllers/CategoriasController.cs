using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjetoGS.Web.Models.ViewModels;
using ProjetoGS.Web.Services;

namespace ProjetoGS.Web.Controllers;

/// <summary>
/// Serves the category management pages (Requirement 13.7) and delegates all data access
/// to <see cref="ICategoriaService"/> over HTTP. Category management is administrative:
/// every action is restricted to the Administrador role (Requirements 11.2, 11.3, 11.5,
/// 13.7 — Property 7), so the attribute is applied at the controller level. Unauthenticated
/// users are redirected to /Auth/Login and an authenticated Pesquisador is denied access.
/// <see cref="ApiServiceException"/> is caught so the user sees an error indication and never
/// stale data (Requirements 9.6, 9.7).
/// </summary>
[Authorize(Roles = "Administrador")]
public class CategoriasController : Controller
{
    private readonly ICategoriaService _categoriaService;

    public CategoriasController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    // GET /Categorias (Requirement 13.7) — Administrador only.
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try
        {
            var categorias = await _categoriaService.GetAllAsync(cancellationToken);
            return View(categorias);
        }
        catch (ApiServiceException ex)
        {
            // Show an error indication, never partial/stale data (Requirement 9.6/9.7).
            ViewBag.ErrorMessage = ex.Message;
            return View(new List<CategoriaVm>());
        }
    }

    // GET /Categorias/Create (Requirements 11.2, 13.7) — Administrador only.
    [HttpGet]
    public IActionResult Create()
    {
        return View(new CategoriaFormVm());
    }

    // POST /Categorias/Create (Requirements 11.2, 11.5, 13.7) — Administrador only.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoriaFormVm vm, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        try
        {
            await _categoriaService.CreateAsync(vm, cancellationToken);
        }
        catch (ApiServiceException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }

        TempData["SuccessMessage"] = "Categoria criada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Categorias/Edit/{id} (Requirements 11.2, 13.7) — Administrador only.
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        try
        {
            var categoria = await _categoriaService.GetByIdAsync(id, cancellationToken);
            if (categoria is null)
            {
                return NaoEncontrada();
            }

            return View(MapearParaFormulario(categoria));
        }
        catch (ApiServiceException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    // POST /Categorias/Edit/{id} (Requirements 11.2, 11.5, 13.7) — Administrador only.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoriaFormVm vm, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        try
        {
            await _categoriaService.UpdateAsync(id, vm, cancellationToken);
        }
        catch (ApiServiceException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }

        TempData["SuccessMessage"] = "Categoria atualizada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Categorias/Delete/{id} (Requirements 11.2, 13.7) — Administrador only.
    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            var categoria = await _categoriaService.GetByIdAsync(id, cancellationToken);
            if (categoria is null)
            {
                return NaoEncontrada();
            }

            return View(categoria);
        }
        catch (ApiServiceException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    // POST /Categorias/Delete/{id} (Requirements 11.2, 11.5, 13.7) — Administrador only.
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        try
        {
            // DeleteAsync returns false when the API reports HTTP 409 (in-use category).
            // The record is left unchanged; surface a friendly message (Requirement 6.9).
            var removed = await _categoriaService.DeleteAsync(id, cancellationToken);
            if (!removed)
            {
                TempData["ErrorMessage"] =
                    "Esta categoria está em uso por uma ou mais tecnologias e não pode ser removida.";
                return RedirectToAction(nameof(Index));
            }
        }
        catch (ApiServiceException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Categoria removida com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Returns a friendly not-found page with HTTP 404.</summary>
    private IActionResult NaoEncontrada()
    {
        Response.StatusCode = StatusCodes.Status404NotFound;
        return View("NotFound");
    }

    private static CategoriaFormVm MapearParaFormulario(CategoriaVm categoria) => new()
    {
        Id = categoria.Id,
        Nome = categoria.Nome,
        Descricao = categoria.Descricao,
        Icone = categoria.Icone
    };
}
