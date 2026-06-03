using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjetoGS.Web.Models.ViewModels;
using ProjetoGS.Web.Services;

namespace ProjetoGS.Web.Controllers;

/// <summary>
/// Serves the technologies front-end pages (Requirement 13.2–13.6, 13.11) and enforces
/// role-based authorization (Requirement 11): Create/Delete are Administrador-only,
/// Edit requires any authenticated user, and Index/Details are viewable anonymously.
/// All catalog data is retrieved exclusively through the Services layer over HTTP;
/// <see cref="ApiServiceException"/> is caught so the user sees an error indication and
/// never stale data (Requirements 9.6, 9.7).
/// </summary>
public class TecnologiasController : Controller
{
    private readonly ITecnologiaService _tecnologiaService;
    private readonly ICategoriaService _categoriaService;

    public TecnologiasController(
        ITecnologiaService tecnologiaService,
        ICategoriaService categoriaService)
    {
        _tecnologiaService = tecnologiaService;
        _categoriaService = categoriaService;
    }

    // GET /Tecnologias (Requirement 13.2) — viewable by anyone.
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try
        {
            var tecnologias = await _tecnologiaService.GetAllAsync(cancellationToken);
            return View(tecnologias);
        }
        catch (ApiServiceException ex)
        {
            // Show an error indication, never partial/stale data (Requirement 9.6/9.7).
            ViewBag.ErrorMessage = ex.Message;
            return View(new List<TecnologiaVm>());
        }
    }

    // GET /Tecnologias/Details/{id} (Requirements 13.3, 13.11) — viewable by anyone.
    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        try
        {
            var tecnologia = await _tecnologiaService.GetByIdAsync(id, cancellationToken);
            if (tecnologia is null)
            {
                return NaoEncontrada();
            }

            await ResolverCategoriaAsync(tecnologia, cancellationToken);
            return View(tecnologia);
        }
        catch (ApiServiceException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    // GET /Tecnologias/Create (Requirement 13.4) — Administrador only.
    [HttpGet]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var vm = new TecnologiaFormVm();
        try
        {
            await PopularCategoriasAsync(vm, cancellationToken);
        }
        catch (ApiServiceException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }

        return View(vm);
    }

    // POST /Tecnologias/Create (Requirements 11.1, 13.4) — Administrador only.
    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TecnologiaFormVm vm, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return await RedisplayFormAsync(vm, cancellationToken);
        }

        // Stamp the authenticated user's id from the NameIdentifier claim.
        vm.CriadoPorUsuarioId = ObterUsuarioId();

        try
        {
            await _tecnologiaService.CreateAsync(vm, cancellationToken);
        }
        catch (ApiServiceException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return await RedisplayFormAsync(vm, cancellationToken);
        }

        TempData["SuccessMessage"] = "Tecnologia criada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Tecnologias/Edit/{id} (Requirements 13.5, 13.11) — any authenticated user.
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        try
        {
            var tecnologia = await _tecnologiaService.GetByIdAsync(id, cancellationToken);
            if (tecnologia is null)
            {
                return NaoEncontrada();
            }

            var vm = MapearParaFormulario(tecnologia);
            await PopularCategoriasAsync(vm, cancellationToken);
            return View(vm);
        }
        catch (ApiServiceException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    // POST /Tecnologias/Edit/{id} (Requirement 13.5) — any authenticated user.
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TecnologiaFormVm vm, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return await RedisplayFormAsync(vm, cancellationToken);
        }

        try
        {
            await _tecnologiaService.UpdateAsync(id, vm, cancellationToken);
        }
        catch (ApiServiceException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return await RedisplayFormAsync(vm, cancellationToken);
        }

        TempData["SuccessMessage"] = "Tecnologia atualizada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Tecnologias/Delete/{id} (Requirements 13.6, 13.11) — Administrador only.
    [HttpGet]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            var tecnologia = await _tecnologiaService.GetByIdAsync(id, cancellationToken);
            if (tecnologia is null)
            {
                return NaoEncontrada();
            }

            await ResolverCategoriaAsync(tecnologia, cancellationToken);
            return View(tecnologia);
        }
        catch (ApiServiceException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    // POST /Tecnologias/Delete/{id} (Requirement 11.1) — Administrador only.
    [HttpPost]
    [ActionName("Delete")]
    [Authorize(Roles = "Administrador")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        try
        {
            await _tecnologiaService.DeleteAsync(id, cancellationToken);
        }
        catch (ApiServiceException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Tecnologia removida com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Returns a friendly not-found page with HTTP 404 (Requirement 13.11).</summary>
    private IActionResult NaoEncontrada()
    {
        Response.StatusCode = StatusCodes.Status404NotFound;
        return View("NotFound");
    }

    /// <summary>Re-renders a create/edit form, repopulating the category dropdown.</summary>
    private async Task<IActionResult> RedisplayFormAsync(TecnologiaFormVm vm, CancellationToken cancellationToken)
    {
        try
        {
            await PopularCategoriasAsync(vm, cancellationToken);
        }
        catch (ApiServiceException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        var viewName = vm.Id == 0 ? nameof(Create) : nameof(Edit);
        return View(viewName, vm);
    }

    /// <summary>Loads the category options for the dropdown on the create/edit forms.</summary>
    private async Task PopularCategoriasAsync(TecnologiaFormVm vm, CancellationToken cancellationToken)
    {
        vm.Categorias = await _categoriaService.GetAllAsync(cancellationToken);
    }

    /// <summary>
    /// Resolves the category for display on Details/Delete. The API get-by-id does not
    /// eager-load the relation, so fetch the category name when it is missing. A failure
    /// here is non-fatal: the page still renders without the category label.
    /// </summary>
    private async Task ResolverCategoriaAsync(TecnologiaVm tecnologia, CancellationToken cancellationToken)
    {
        if (tecnologia.CategoriaImpacto is not null || tecnologia.CategoriaImpactoId <= 0)
        {
            return;
        }

        try
        {
            tecnologia.CategoriaImpacto = await _categoriaService.GetByIdAsync(
                tecnologia.CategoriaImpactoId, cancellationToken);
        }
        catch (ApiServiceException)
        {
            // Leave the category unresolved; the view falls back to the id.
        }
    }

    private static TecnologiaFormVm MapearParaFormulario(TecnologiaVm tecnologia) => new()
    {
        Id = tecnologia.Id,
        Nome = tecnologia.Nome,
        Descricao = tecnologia.Descricao,
        AnoOrigem = tecnologia.AnoOrigem,
        MissaoEspacialRelacionada = tecnologia.MissaoEspacialRelacionada,
        ImagemUrl = tecnologia.ImagemUrl,
        CategoriaImpactoId = tecnologia.CategoriaImpactoId,
        CriadoPorUsuarioId = tecnologia.CriadoPorUsuarioId
    };

    private int ObterUsuarioId()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idClaim, out var id) ? id : 0;
    }
}
