namespace ProjetoGS.ApiService.Models;

public class CategoriaImpacto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string? Icone { get; set; }

    public ICollection<Tecnologia> Tecnologias { get; set; } = new List<Tecnologia>();
}
