using TaskManagerAPI.Application.Common;

namespace TaskManagerAPI.Application.Tarefa;

public interface ITarefaService
{
    Task<TarefaResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TarefaResponse>> GetByProjetoIdAsync(int projetoId, CancellationToken cancellationToken = default);
    Task<PagedResult<TarefaResponse>> GetAllPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<TarefaResponse> CreateAsync(TarefaCreateRequest request, CancellationToken cancellationToken = default);
    Task<TarefaResponse?> UpdateAsync(int id, TarefaUpdateRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
