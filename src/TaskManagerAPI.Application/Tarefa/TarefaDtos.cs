using System.ComponentModel.DataAnnotations;

namespace TaskManagerAPI.Application.Tarefa;

public record TarefaCreateRequest(
    [Required][MinLength(1)][MaxLength(200)] string Titulo,
    [MaxLength(1000)] string? Descricao,
    [Required] int ProjetoId
);

public record TarefaUpdateRequest(
    [Required][MinLength(1)][MaxLength(200)] string Titulo,
    [MaxLength(1000)] string? Descricao,
    bool Concluida
);

public record TarefaResponse(int Id, string Titulo, string? Descricao, bool Concluida, DateTime DataCriacao, int ProjetoId);
