using System.ComponentModel.DataAnnotations;

namespace ProjetoGS.Web.Models.ViewModels;

/// <summary>
/// Login form model with data-annotation validation (Requirement 10, 13.8).
/// </summary>
public class LoginVm
{
    [Required(ErrorMessage = "O campo Email é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um Email válido.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo Senha é obrigatório.")]
    [DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string Senha { get; set; } = string.Empty;
}

/// <summary>
/// Registration form model with data-annotation validation (Requirement 7, 13.9).
/// </summary>
public class RegistrarVm
{
    [Required(ErrorMessage = "O campo Nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O campo Nome deve ter no máximo 100 caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo Email é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um Email válido.")]
    [StringLength(150, ErrorMessage = "O campo Email deve ter no máximo 150 caracteres.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo Senha é obrigatório.")]
    [DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string Senha { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecione um Perfil.")]
    [Display(Name = "Perfil")]
    public string Perfil { get; set; } = "Pesquisador";
}

/// <summary>
/// Identity data returned by the API login endpoint, mirroring UsuarioRespostaDto
/// (never carries the SenhaHash).
/// </summary>
public class UsuarioRespostaVm
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Perfil { get; set; } = string.Empty;
}
