using Integration.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Integration.IntegrationTests;

public sealed class IntegrationApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"IntegrationHubTests-{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll(typeof(IDbContextOptionsConfiguration<IntegrationDbContext>));
            services.RemoveAll<DbContextOptions<IntegrationDbContext>>();
            services.RemoveAll<IntegrationDbContext>();

            services.AddDbContext<IntegrationDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));
        });
    }
}
