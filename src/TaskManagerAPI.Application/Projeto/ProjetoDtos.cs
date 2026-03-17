using System.ComponentModel.DataAnnotations;

namespace TaskManagerAPI.Application.Projeto;

public record ProjetoCreateRequest(
    [Required][MinLength(1)][MaxLength(200)] string Nome,
    [MaxLength(1000)] string? Descricao
);

public record ProjetoUpdateRequest(
    [Required][MinLength(1)][MaxLength(200)] string Nome,
    [MaxLength(1000)] string? Descricao
);

public record ProjetoResponse(int Id, string Nome, string? Descricao, DateTime DataCriacao);
