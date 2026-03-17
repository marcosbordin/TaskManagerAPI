using TaskManagerAPI.Domain.Entities;

namespace TaskManagerAPI.Application.Interfaces;

public interface IProjetoRepository
{
    Task<Projeto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Projeto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Projeto> AddAsync(Projeto projeto, CancellationToken cancellationToken = default);
    Task UpdateAsync(Projeto projeto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Projeto projeto, CancellationToken cancellationToken = default);
}
