using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Integration.Infrastructure.Persistence;

public sealed class IntegrationDbContextFactory : IDesignTimeDbContextFactory<IntegrationDbContext>
{
    public IntegrationDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<IntegrationDbContext>()
            .UseSqlServer("Server=localhost,14335;Database=IntegrationHub;User Id=sa;Password=Your_password123;TrustServerCertificate=True;Encrypt=True")
            .Options;

        return new IntegrationDbContext(options);
    }
}
