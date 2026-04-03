using Microsoft.Extensions.DependencyInjection;

namespace Acho.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Registrar services da camada de aplicação aqui
        // Ex: services.AddScoped<ILojaService, LojaService>();

        return services;
    }
}
