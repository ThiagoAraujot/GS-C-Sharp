namespace ProjetoGS.ApiService.Models;

public class Tecnologia
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public int? AnoOrigem { get; set; }
    public string? MissaoEspacialRelacionada { get; set; }
    public string? ImagemUrl { get; set; }

    public int CategoriaImpactoId { get; set; }
    public CategoriaImpacto? CategoriaImpacto { get; set; }

    public DateTime CriadoEm { get; set; }

    public int CriadoPorUsuarioId { get; set; }
    public Usuario? CriadoPorUsuario { get; set; }
}
