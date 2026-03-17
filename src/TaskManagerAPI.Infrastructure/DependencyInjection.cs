using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManagerAPI.Application.Projeto;
using TaskManagerAPI.Application.Tarefa;
using TaskManagerAPI.Infrastructure.Data;
using TaskManagerAPI.Infrastructure.Repositories;

namespace TaskManagerAPI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(connectionString));
        services.AddScoped<IProjetoRepository, ProjetoRepository>();
        services.AddScoped<ITarefaRepository, TarefaRepository>();
        return services;
    }
}
