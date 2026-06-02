namespace ProjetoGS.ApiService.DTOs;

public class StatsDto
{
    public int TotalTecnologias { get; set; }
    public int TotalMissoesMapeadas { get; set; }
    public int TotalSetoresBeneficiados { get; set; }
    public List<TecnologiaPorCategoriaDto> TecnologiasPorCategoria { get; set; } = new();
    public List<UltimoCadastroDto> UltimosCadastros { get; set; } = new();
}

public record TecnologiaPorCategoriaDto(string Categoria, int Total, double Percentual);

public record UltimoCadastroDto(int Id, string Nome, string Categoria, string Missao, DateTime CriadoEm);
