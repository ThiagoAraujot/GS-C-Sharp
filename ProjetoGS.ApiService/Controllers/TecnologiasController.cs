using Microsoft.AspNetCore.Mvc;
using ProjetoGS.ApiService.DTOs;
using ProjetoGS.ApiService.Models;
using ProjetoGS.ApiService.Repositories.Interfaces;

namespace ProjetoGS.ApiService.Controllers;

[ApiController]
[Route("api/tecnologias")]
public class TecnologiasController : ControllerBase
{
    private const int NomeMaxLength = 150;

    private readonly ITecnologiaRepository _tecnologiaRepository;
    private readonly ICategoriaRepository _categoriaRepository;

    public TecnologiasController(
        ITecnologiaRepository tecnologiaRepository,
        ICategoriaRepository categoriaRepository)
    {
        _tecnologiaRepository = tecnologiaRepository;
        _categoriaRepository = categoriaRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tecnologias = await _tecnologiaRepository.GetAllWithRelationsAsync();
        return Ok(tecnologias);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var tecnologia = await _tecnologiaRepository.GetByIdAsync(id);
        if (tecnologia is null)
        {
            return NotFound(new { mensagem = "Tecnologia não encontrada." });
        }

        return Ok(tecnologia);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TecnologiaInputDto dto)
    {
        var erro = await ValidarAsync(dto);
        if (erro is not null)
        {
            return BadRequest(new { mensagem = erro });
        }

        var tecnologia = new Tecnologia
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            AnoOrigem = dto.AnoOrigem,
            MissaoEspacialRelacionada = dto.MissaoEspacialRelacionada,
            ImagemUrl = dto.ImagemUrl,
            CategoriaImpactoId = dto.CategoriaImpactoId,
            CriadoPorUsuarioId = dto.CriadoPorUsuarioId,
            CriadoEm = DateTime.UtcNow
        };

        await _tecnologiaRepository.AddAsync(tecnologia);

        return Created($"/api/tecnologias/{tecnologia.Id}", tecnologia);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] TecnologiaInputDto dto)
    {
        var tecnologia = await _tecnologiaRepository.GetByIdAsync(id);
        if (tecnologia is null)
        {
            return NotFound(new { mensagem = "Tecnologia não encontrada." });
        }

        var erro = await ValidarAsync(dto);
        if (erro is not null)
        {
            return BadRequest(new { mensagem = erro });
        }

        tecnologia.Nome = dto.Nome;
        tecnologia.Descricao = dto.Descricao;
        tecnologia.AnoOrigem = dto.AnoOrigem;
        tecnologia.MissaoEspacialRelacionada = dto.MissaoEspacialRelacionada;
        tecnologia.ImagemUrl = dto.ImagemUrl;
        tecnologia.CategoriaImpactoId = dto.CategoriaImpactoId;
        tecnologia.CriadoPorUsuarioId = dto.CriadoPorUsuarioId;

        var atualizada = await _tecnologiaRepository.UpdateAsync(tecnologia);
        return Ok(atualizada);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var tecnologia = await _tecnologiaRepository.GetByIdAsync(id);
        if (tecnologia is null)
        {
            return NotFound(new { mensagem = "Tecnologia não encontrada." });
        }

        await _tecnologiaRepository.DeleteAsync(id);
        return NoContent();
    }

    private async Task<string?> ValidarAsync(TecnologiaInputDto dto)
    {
        if (dto is null)
        {
            return "Dados da tecnologia ausentes.";
        }

        if (string.IsNullOrWhiteSpace(dto.Nome))
        {
            return "O campo Nome é obrigatório.";
        }

        if (dto.Nome.Length > NomeMaxLength)
        {
            return $"O campo Nome deve ter no máximo {NomeMaxLength} caracteres.";
        }

        if (string.IsNullOrWhiteSpace(dto.Descricao))
        {
            return "O campo Descricao é obrigatório.";
        }

        var categoria = await _categoriaRepository.GetByIdAsync(dto.CategoriaImpactoId);
        if (categoria is null)
        {
            return "O campo CategoriaImpactoId deve referenciar uma categoria existente.";
        }

        return null;
    }
}
