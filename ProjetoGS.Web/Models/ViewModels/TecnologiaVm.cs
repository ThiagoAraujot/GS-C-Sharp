using System.ComponentModel.DataAnnotations;

namespace ProjetoGS.Web.Models.ViewModels;

/// <summary>
/// Read model for a cataloged technology, mirroring the API Tecnologia contract
/// (includes the eager-loaded category for listing/details).
/// </summary>
public class TecnologiaVm
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;

    public int? AnoOrigem { get; set; }

    public string? MissaoEspacialRelacionada { get; set; }

    public string? ImagemUrl { get; set; }

    public int CategoriaImpactoId { get; set; }

    public CategoriaVm? CategoriaImpacto { get; set; }

    public DateTime CriadoEm { get; set; }

    public int CriadoPorUsuarioId { get; set; }
}

/// <summary>
/// Form model for creating/editing a technology, mirroring the API TecnologiaInputDto
/// with data-annotation validation matching the API rules (Requirement 5.4/5.7).
/// </summary>
public class TecnologiaFormVm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O campo Nome é obrigatório.")]
    [StringLength(150, ErrorMessage = "O campo Nome deve ter no máximo 150 caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo Descrição é obrigatório.")]
    [Display(Name = "Descrição")]
    public string Descricao { get; set; } = string.Empty;

    [Range(1900, 2100, ErrorMessage = "O campo Ano de Origem deve estar entre 1900 e 2100.")]
    [Display(Name = "Ano de Origem")]
    public int? AnoOrigem { get; set; }

    [StringLength(150, ErrorMessage = "O campo Missão Espacial deve ter no máximo 150 caracteres.")]
    [Display(Name = "Missão Espacial Relacionada")]
    public string? MissaoEspacialRelacionada { get; set; }

    [StringLength(255, ErrorMessage = "O campo Imagem deve ter no máximo 255 caracteres.")]
    [Display(Name = "URL da Imagem")]
    public string? ImagemUrl { get; set; }

    [Required(ErrorMessage = "Selecione uma categoria.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione uma categoria.")]
    [Display(Name = "Categoria de Impacto")]
    public int CategoriaImpactoId { get; set; }

    public int CriadoPorUsuarioId { get; set; }

    /// <summary>
    /// Options for the category dropdown rendered on the create/edit forms.
    /// </summary>
    public IEnumerable<CategoriaVm> Categorias { get; set; } = new List<CategoriaVm>();
}
