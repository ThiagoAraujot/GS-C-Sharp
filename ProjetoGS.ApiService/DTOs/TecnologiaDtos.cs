namespace ProjetoGS.ApiService.DTOs;

public record TecnologiaInputDto(
    string Nome,
    string Descricao,
    int? AnoOrigem,
    string? MissaoEspacialRelacionada,
    string? ImagemUrl,
    int CategoriaImpactoId,
    int CriadoPorUsuarioId);
