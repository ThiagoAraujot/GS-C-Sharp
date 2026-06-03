using System.ComponentModel.DataAnnotations;

namespace ProjetoGS.Web.Models.ViewModels;

/// <summary>
/// Read model for an impact category, mirroring the API CategoriaImpacto contract.
/// </summary>
public class CategoriaVm
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string? Descricao { get; set; }

    public string? Icone { get; set; }
}

/// <summary>
/// Form model for creating/editing a category, mirroring the API CategoriaInputDto
/// with data-annotation validation matching the API rules (Requirement 6.4/6.7).
/// </summary>
public class CategoriaFormVm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O campo Nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O campo Nome deve ter no máximo 100 caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(255, ErrorMessage = "O campo Descrição deve ter no máximo 255 caracteres.")]
    [Display(Name = "Descrição")]
    public string? Descricao { get; set; }

    [StringLength(50, ErrorMessage = "O campo Ícone deve ter no máximo 50 caracteres.")]
    [Display(Name = "Ícone")]
    public string? Icone { get; set; }
}
