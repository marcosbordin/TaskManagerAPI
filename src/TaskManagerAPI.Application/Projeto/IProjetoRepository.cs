using TaskManagerAPI.Domain.Entities;

namespace TaskManagerAPI.Application.Projeto;

public interface IProjetoRepository
{
    Task<Domain.Entities.Projeto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Domain.Entities.Projeto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Domain.Entities.Projeto> AddAsync(Domain.Entities.Projeto projeto, CancellationToken cancellationToken = default);
    Task UpdateAsync(Domain.Entities.Projeto projeto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Domain.Entities.Projeto projeto, CancellationToken cancellationToken = default);
}
