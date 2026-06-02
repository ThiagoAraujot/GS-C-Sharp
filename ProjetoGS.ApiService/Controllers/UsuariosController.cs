using System.Net.Mail;
using Microsoft.AspNetCore.Mvc;
using ProjetoGS.ApiService.DTOs;
using ProjetoGS.ApiService.Models;
using ProjetoGS.ApiService.Repositories.Interfaces;

namespace ProjetoGS.ApiService.Controllers;

[ApiController]
[Route("api/usuarios")]
public class UsuariosController : ControllerBase
{
    private const int WorkFactor = 11;
    private static readonly string[] PerfisValidos = { "Pesquisador", "Administrador" };

    private readonly IUsuarioRepository _usuarioRepository;

    public UsuariosController(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar([FromBody] RegistrarUsuarioDto dto)
    {
        if (dto is null)
        {
            return BadRequest(new { mensagem = "Dados de registro ausentes." });
        }

        if (string.IsNullOrWhiteSpace(dto.Nome))
        {
            return BadRequest(new { mensagem = "O campo Nome é obrigatório." });
        }

        if (string.IsNullOrWhiteSpace(dto.Email) || !EmailValido(dto.Email))
        {
            return BadRequest(new { mensagem = "O campo Email é inválido." });
        }

        if (string.IsNullOrWhiteSpace(dto.Senha))
        {
            return BadRequest(new { mensagem = "O campo Senha é obrigatório." });
        }

        if (string.IsNullOrWhiteSpace(dto.Perfil) || !PerfisValidos.Contains(dto.Perfil))
        {
            return BadRequest(new { mensagem = "O campo Perfil deve ser \"Pesquisador\" ou \"Administrador\"." });
        }

        if (await _usuarioRepository.EmailExistsAsync(dto.Email))
        {
            return Conflict(new { mensagem = "O Email informado já está registrado." });
        }

        var usuario = new Usuario
        {
            Nome = dto.Nome,
            Email = dto.Email,
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha, WorkFactor),
            Perfil = dto.Perfil,
            CriadoEm = DateTime.UtcNow
        };

        await _usuarioRepository.AddAsync(usuario);

        var resposta = new UsuarioRespostaDto(usuario.Id, usuario.Nome, usuario.Email, usuario.Perfil);
        return Created($"/api/usuarios/{usuario.Id}", resposta);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (dto is null || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Senha))
        {
            return Unauthorized(new { mensagem = "Credenciais inválidas." });
        }

        var usuario = await _usuarioRepository.GetByEmailAsync(dto.Email);
        if (usuario is null)
        {
            return Unauthorized(new { mensagem = "Credenciais inválidas." });
        }

        if (!BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.SenhaHash))
        {
            return Unauthorized(new { mensagem = "Credenciais inválidas." });
        }

        var resposta = new UsuarioRespostaDto(usuario.Id, usuario.Nome, usuario.Email, usuario.Perfil);
        return Ok(resposta);
    }

    private static bool EmailValido(string email)
    {
        return MailAddress.TryCreate(email, out var endereco)
            && endereco.Address == email
            && email.Contains('.', StringComparison.Ordinal);
    }
}
