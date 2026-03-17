using TaskManagerAPI.Domain.Entities;

namespace TaskManagerAPI.Application.Interfaces;

public interface ITarefaRepository
{
    Task<Tarefa?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Tarefa>> GetByProjetoIdAsync(int projetoId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Tarefa>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Tarefa> AddAsync(Tarefa tarefa, CancellationToken cancellationToken = default);
    Task UpdateAsync(Tarefa tarefa, CancellationToken cancellationToken = default);
    Task DeleteAsync(Tarefa tarefa, CancellationToken cancellationToken = default);
}
