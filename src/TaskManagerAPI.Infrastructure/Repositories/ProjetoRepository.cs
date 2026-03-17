using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Application.Interfaces;
using TaskManagerAPI.Domain.Entities;
using TaskManagerAPI.Infrastructure.Data;

namespace TaskManagerAPI.Infrastructure.Repositories;

public class ProjetoRepository : IProjetoRepository
{
    private readonly AppDbContext _context;

    public ProjetoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Projeto?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await _context.Projetos.FindAsync([id], cancellationToken);

    public async Task<IReadOnlyList<Projeto>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _context.Projetos.OrderBy(p => p.Nome).ToListAsync(cancellationToken);

    public async Task<Projeto> AddAsync(Projeto projeto, CancellationToken cancellationToken = default)
    {
        _context.Projetos.Add(projeto);
        await _context.SaveChangesAsync(cancellationToken);
        return projeto;
    }

    public async Task UpdateAsync(Projeto projeto, CancellationToken cancellationToken = default)
    {
        _context.Projetos.Update(projeto);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Projeto projeto, CancellationToken cancellationToken = default)
    {
        _context.Projetos.Remove(projeto);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
