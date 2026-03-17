using TaskManagerAPI.Application.DTOs;
using TaskManagerAPI.Application.Interfaces;
using TaskManagerAPI.Domain.Entities;

namespace TaskManagerAPI.Application.Services;

public class ProjetoService : IProjetoService
{
    private readonly IProjetoRepository _repository;

    public ProjetoService(IProjetoRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProjetoResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var projeto = await _repository.GetByIdAsync(id, cancellationToken);
        return projeto is null ? null : ToResponse(projeto);
    }

    public async Task<IReadOnlyList<ProjetoResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var projetos = await _repository.GetAllAsync(cancellationToken);
        return projetos.Select(ToResponse).ToList();
    }

    public async Task<ProjetoResponse> CreateAsync(ProjetoCreateRequest request, CancellationToken cancellationToken = default)
    {
        var projeto = new Projeto
        {
            Nome = request.Nome,
            Descricao = request.Descricao,
            DataCriacao = DateTime.UtcNow
        };
        var created = await _repository.AddAsync(projeto, cancellationToken);
        return ToResponse(created);
    }

    public async Task<ProjetoResponse?> UpdateAsync(int id, ProjetoUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var projeto = await _repository.GetByIdAsync(id, cancellationToken);
        if (projeto is null) return null;

        projeto.Nome = request.Nome;
        projeto.Descricao = request.Descricao;
        await _repository.UpdateAsync(projeto, cancellationToken);
        return ToResponse(projeto);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var projeto = await _repository.GetByIdAsync(id, cancellationToken);
        if (projeto is null) return false;
        await _repository.DeleteAsync(projeto, cancellationToken);
        return true;
    }

    private static ProjetoResponse ToResponse(Projeto projeto) =>
        new(projeto.Id, projeto.Nome, projeto.Descricao, projeto.DataCriacao);
}
