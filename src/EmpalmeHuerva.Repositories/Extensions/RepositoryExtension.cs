using EmpalmeHuerva.Repositories.Data;
using EmpalmeHuerva.Repositories.PositionRepository;

namespace Microsoft.Extensions.DependencyInjection;

public static class RepositoryExtension
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
        services.AddScoped<IPositionRepository, PositionRepository>();

        return services;
    }
}