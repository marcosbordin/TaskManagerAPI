using Microsoft.Extensions.DependencyInjection;
using TaskManagerAPI.Application.Services;

namespace TaskManagerAPI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProjetoService, ProjetoService>();
        services.AddScoped<ITarefaService, TarefaService>();
        return services;
    }
}
