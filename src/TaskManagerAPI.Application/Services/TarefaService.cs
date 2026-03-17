using TaskManagerAPI.Application.DTOs;
using TaskManagerAPI.Application.Interfaces;
using TaskManagerAPI.Domain.Entities;

namespace TaskManagerAPI.Application.Services;

public class TarefaService : ITarefaService
{
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 100;

    private readonly ITarefaRepository _tarefaRepository;
    private readonly IProjetoRepository _projetoRepository;

    public TarefaService(ITarefaRepository tarefaRepository, IProjetoRepository projetoRepository)
    {
        _tarefaRepository = tarefaRepository;
        _projetoRepository = projetoRepository;
    }

    public async Task<TarefaResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var tarefa = await _tarefaRepository.GetByIdAsync(id, cancellationToken);
        return tarefa is null ? null : ToResponse(tarefa);
    }

    public async Task<IReadOnlyList<TarefaResponse>> GetByProjetoIdAsync(int projetoId, CancellationToken cancellationToken = default)
    {
        var tarefas = await _tarefaRepository.GetByProjetoIdAsync(projetoId, cancellationToken);
        return tarefas.Select(ToResponse).ToList();
    }

    public async Task<PagedResult<TarefaResponse>> GetAllPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);
        var all = await _tarefaRepository.GetAllAsync(cancellationToken);
        var total = all.Count;
        var items = all
            .OrderBy(t => t.DataCriacao)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(ToResponse)
            .ToList();
        return new PagedResult<TarefaResponse>(items, total, page, pageSize);
    }

    public async Task<TarefaResponse> CreateAsync(TarefaCreateRequest request, CancellationToken cancellationToken = default)
    {
        var projeto = await _projetoRepository.GetByIdAsync(request.ProjetoId, cancellationToken);
        if (projeto is null)
            throw new InvalidOperationException($"Projeto com Id {request.ProjetoId} não encontrado.");

        var tarefa = new Tarefa
        {
            Titulo = request.Titulo,
            Descricao = request.Descricao,
            ProjetoId = request.ProjetoId,
            DataCriacao = DateTime.UtcNow
        };
        var created = await _tarefaRepository.AddAsync(tarefa, cancellationToken);
        return ToResponse(created);
    }

    public async Task<TarefaResponse?> UpdateAsync(int id, TarefaUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var tarefa = await _tarefaRepository.GetByIdAsync(id, cancellationToken);
        if (tarefa is null) return null;

        tarefa.Titulo = request.Titulo;
        tarefa.Descricao = request.Descricao;
        tarefa.Concluida = request.Concluida;
        await _tarefaRepository.UpdateAsync(tarefa, cancellationToken);
        return ToResponse(tarefa);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var tarefa = await _tarefaRepository.GetByIdAsync(id, cancellationToken);
        if (tarefa is null) return false;
        await _tarefaRepository.DeleteAsync(tarefa, cancellationToken);
        return true;
    }

    private static TarefaResponse ToResponse(Tarefa tarefa) =>
        new(tarefa.Id, tarefa.Titulo, tarefa.Descricao, tarefa.Concluida, tarefa.DataCriacao, tarefa.ProjetoId);
}
