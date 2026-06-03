namespace ProjetoGS.Web.Models.ViewModels;

/// <summary>
/// Dashboard statistics model mirroring the API StatsDto contract (Requirement 8).
/// </summary>
public class StatsVm
{
    public int TotalTecnologias { get; set; }

    public int TotalMissoesMapeadas { get; set; }

    public int TotalSetoresBeneficiados { get; set; }

    public List<TecnologiaPorCategoriaVm> TecnologiasPorCategoria { get; set; } = new();

    public List<UltimoCadastroVm> UltimosCadastros { get; set; } = new();
}

/// <summary>
/// Per-category aggregation entry mirroring the API TecnologiaPorCategoriaDto.
/// </summary>
public class TecnologiaPorCategoriaVm
{
    public string Categoria { get; set; } = string.Empty;

    public int Total { get; set; }

    public double Percentual { get; set; }
}

/// <summary>
/// Latest-registration entry mirroring the API UltimoCadastroDto.
/// </summary>
public class UltimoCadastroVm
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Categoria { get; set; } = string.Empty;

    public string Missao { get; set; } = string.Empty;

    public DateTime CriadoEm { get; set; }
}
