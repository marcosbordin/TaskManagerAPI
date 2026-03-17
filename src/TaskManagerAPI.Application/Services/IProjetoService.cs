using TaskManagerAPI.Application.DTOs;

namespace TaskManagerAPI.Application.Services;

public interface IProjetoService
{
    Task<ProjetoResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProjetoResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ProjetoResponse> CreateAsync(ProjetoCreateRequest request, CancellationToken cancellationToken = default);
    Task<ProjetoResponse?> UpdateAsync(int id, ProjetoUpdateRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
