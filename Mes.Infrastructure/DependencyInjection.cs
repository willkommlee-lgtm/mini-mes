using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Mes.Infrastructure;

public static class DependencyInjection
{
    public const string ConnectionStringName = "MesDb";

    /// <summary>
    /// Registers the database context. The connection string comes from configuration
    /// (user secrets in development, the ConnectionStrings__MesDb environment variable elsewhere).
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException(
                $"Connection string '{ConnectionStringName}' is not configured. " +
                $"Set it with 'dotnet user-secrets set ConnectionStrings:{ConnectionStringName} \"...\"' " +
                $"or the ConnectionStrings__{ConnectionStringName} environment variable.");

        services.AddDbContext<MesDbContext>(options => options
            .UseNpgsql(connectionString)
            // WorkOrders.PlannedQty in C# becomes work_orders.planned_qty in the database.
            .UseSnakeCaseNamingConvention());

        return services;
    }
}
