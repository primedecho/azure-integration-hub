using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Integration.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static async Task InitialiseAsync(
        IServiceProvider services,
        IHostEnvironment environment,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        if (!environment.IsDevelopment() && !environment.IsEnvironment("Testing"))
        {
            return;
        }

        const int maxAttempts = 5;
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                await using var scope = services.CreateAsyncScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<IntegrationDbContext>();

                if (environment.IsEnvironment("Testing"))
                {
                    await dbContext.Database.EnsureCreatedAsync(cancellationToken);
                }
                else
                {
                    await dbContext.Database.MigrateAsync(cancellationToken);
                }

                return;
            }
            catch (Exception exception) when (attempt < maxAttempts)
            {
                logger.LogWarning(
                    exception,
                    "Database initialisation attempt {Attempt} did not complete. Retrying shortly.",
                    attempt);
                await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);
            }
            catch (Exception exception)
            {
                logger.LogWarning(
                    exception,
                    "Database initialisation did not complete. Start SQL Server before using persistence features.");
            }
        }
    }
}
