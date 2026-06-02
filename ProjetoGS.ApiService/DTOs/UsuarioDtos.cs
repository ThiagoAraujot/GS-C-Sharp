namespace ProjetoGS.ApiService.DTOs;

public record RegistrarUsuarioDto(string Nome, string Email, string Senha, string Perfil);

public record LoginDto(string Email, string Senha);

public record UsuarioRespostaDto(int Id, string Nome, string Email, string Perfil);
