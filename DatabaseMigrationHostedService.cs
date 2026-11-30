using AP1_GestorDealer_ProyectoFinal.Identity;
using DLeon.Data.Context;
using Microsoft.EntityFrameworkCore;

public sealed class DatabaseMigrationHostedService(
    IDbContextFactory<Contexto> contextFactory,
    ILogger<DatabaseMigrationHostedService> logger,
    IServiceProvider services,
    IConfiguration configuration) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            await using var contexto = await contextFactory.CreateDbContextAsync(cancellationToken);
            await contexto.Database.MigrateAsync(cancellationToken);
            await IdentityInicializador.InicializarAsync(services, configuration);
            await services.GetRequiredService<PermisosServices>().InicializarEmpleado();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "No se pudieron aplicar las migraciones de la base de datos.");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
