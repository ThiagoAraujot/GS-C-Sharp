using Microsoft.AspNetCore.Mvc;
using ProjetoGS.ApiService.DTOs;
using ProjetoGS.ApiService.Models;
using ProjetoGS.ApiService.Repositories.Interfaces;

namespace ProjetoGS.ApiService.Controllers;

[ApiController]
[Route("api/categorias")]
public class CategoriasController : ControllerBase
{
    private const int NomeMaxLength = 100;
    private const int DescricaoMaxLength = 255;
    private const int IconeMaxLength = 50;

    private readonly ICategoriaRepository _categoriaRepository;

    public CategoriasController(ICategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categorias = await _categoriaRepository.GetAllAsync();
        return Ok(categorias);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var categoria = await _categoriaRepository.GetByIdAsync(id);
        if (categoria is null)
        {
            return NotFound(new { mensagem = "Categoria não encontrada." });
        }

        return Ok(categoria);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CategoriaInputDto dto)
    {
        var erro = Validar(dto);
        if (erro is not null)
        {
            return BadRequest(new { mensagem = erro });
        }

        var categoria = new CategoriaImpacto
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            Icone = dto.Icone
        };

        await _categoriaRepository.AddAsync(categoria);

        return Created($"/api/categorias/{categoria.Id}", categoria);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CategoriaInputDto dto)
    {
        var categoria = await _categoriaRepository.GetByIdAsync(id);
        if (categoria is null)
        {
            return NotFound(new { mensagem = "Categoria não encontrada." });
        }

        var erro = Validar(dto);
        if (erro is not null)
        {
            return BadRequest(new { mensagem = erro });
        }

        categoria.Nome = dto.Nome;
        categoria.Descricao = dto.Descricao;
        categoria.Icone = dto.Icone;

        var atualizada = await _categoriaRepository.UpdateAsync(categoria);
        return Ok(atualizada);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var categoria = await _categoriaRepository.GetByIdAsync(id);
        if (categoria is null)
        {
            return NotFound(new { mensagem = "Categoria não encontrada." });
        }

        if (await _categoriaRepository.IsInUseAsync(id))
        {
            return Conflict(new { mensagem = "A Categoria está associada a uma ou mais tecnologias e não pode ser removida." });
        }

        await _categoriaRepository.DeleteAsync(id);
        return NoContent();
    }

    private static string? Validar(CategoriaInputDto dto)
    {
        if (dto is null)
        {
            return "Dados da categoria ausentes.";
        }

        if (string.IsNullOrWhiteSpace(dto.Nome))
        {
            return "O campo Nome é obrigatório.";
        }

        if (dto.Nome.Length > NomeMaxLength)
        {
            return $"O campo Nome deve ter no máximo {NomeMaxLength} caracteres.";
        }

        if (dto.Descricao is not null && dto.Descricao.Length > DescricaoMaxLength)
        {
            return $"O campo Descricao deve ter no máximo {DescricaoMaxLength} caracteres.";
        }

        if (dto.Icone is not null && dto.Icone.Length > IconeMaxLength)
        {
            return $"O campo Icone deve ter no máximo {IconeMaxLength} caracteres.";
        }

        return null;
    }
}
