using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProjetoGS.Web.Models;
using ProjetoGS.Web.Models.ViewModels;
using ProjetoGS.Web.Services;

namespace ProjetoGS.Web.Controllers;

/// <summary>
/// Serves the Dashboard at the route "/" (Requirements 12, 13.1). All catalog metrics are
/// retrieved exclusively through the Services layer over HTTP via <see cref="IStatsService"/>.
/// The Stats_Endpoint request is bounded by a 10-second timeout; on failure or timeout the
/// page shows an error indication and never presents partial or stale data (Requirement 12.9).
/// </summary>
public class HomeController : Controller
{
    private const int StatsTimeoutSeconds = 10;

    private readonly IStatsService _statsService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IStatsService statsService, ILogger<HomeController> logger)
    {
        _statsService = statsService;
        _logger = logger;
    }

    // GET / (Requirements 12.1, 13.1) — the Dashboard.
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        // Enforce the stricter 10-second dashboard timeout (Requirement 12.9) by linking a
        // timeout token to the request-abort token and passing it down to the Services layer.
        using var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(StatsTimeoutSeconds));
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken, timeoutCts.Token);

        try
        {
            var stats = await _statsService.GetStatsAsync(linkedCts.Token);
            return View(stats);
        }
        catch (ApiServiceException ex)
        {
            // Failure or timeout: show an error indication, never stale data (Requirement 12.9).
            _logger.LogWarning(ex, "Falha ao carregar as estatísticas do Dashboard.");
            ViewBag.ErrorMessage =
                "Não foi possível carregar as estatísticas do catálogo no momento. Tente novamente.";
            return View(model: null);
        }
        catch (OperationCanceledException ex) when (timeoutCts.IsCancellationRequested)
        {
            // The 10-second timeout elapsed before the request was not the client aborting.
            _logger.LogWarning(ex, "Tempo limite excedido ao carregar as estatísticas do Dashboard.");
            ViewBag.ErrorMessage =
                "O tempo limite para carregar as estatísticas do catálogo foi excedido. Tente novamente.";
            return View(model: null);
        }
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
