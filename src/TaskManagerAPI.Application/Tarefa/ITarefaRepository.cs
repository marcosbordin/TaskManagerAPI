using TaskManagerAPI.Domain.Entities;

namespace TaskManagerAPI.Application.Tarefa;

public interface ITarefaRepository
{
    Task<Domain.Entities.Tarefa?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Domain.Entities.Tarefa>> GetByProjetoIdAsync(int projetoId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Domain.Entities.Tarefa>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Domain.Entities.Tarefa> AddAsync(Domain.Entities.Tarefa tarefa, CancellationToken cancellationToken = default);
    Task UpdateAsync(Domain.Entities.Tarefa tarefa, CancellationToken cancellationToken = default);
    Task DeleteAsync(Domain.Entities.Tarefa tarefa, CancellationToken cancellationToken = default);
}
