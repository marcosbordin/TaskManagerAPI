using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Application.Interfaces;
using TaskManagerAPI.Domain.Entities;
using TaskManagerAPI.Infrastructure.Data;

namespace TaskManagerAPI.Infrastructure.Repositories;

public class TarefaRepository : ITarefaRepository
{
    private readonly AppDbContext _context;

    public TarefaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Tarefa?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await _context.Tarefas.Include(t => t.Projeto).FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Tarefa>> GetByProjetoIdAsync(int projetoId, CancellationToken cancellationToken = default) =>
        await _context.Tarefas
            .Include(t => t.Projeto)
            .Where(t => t.ProjetoId == projetoId)
            .OrderBy(t => t.DataCriacao)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Tarefa>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _context.Tarefas.Include(t => t.Projeto).OrderBy(t => t.DataCriacao).ToListAsync(cancellationToken);

    public async Task<Tarefa> AddAsync(Tarefa tarefa, CancellationToken cancellationToken = default)
    {
        _context.Tarefas.Add(tarefa);
        await _context.SaveChangesAsync(cancellationToken);
        return tarefa;
    }

    public async Task UpdateAsync(Tarefa tarefa, CancellationToken cancellationToken = default)
    {
        _context.Tarefas.Update(tarefa);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Tarefa tarefa, CancellationToken cancellationToken = default)
    {
        _context.Tarefas.Remove(tarefa);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
