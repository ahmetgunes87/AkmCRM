using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AkmCRM.Persistence.Contexts;

/// <summary>dotnet ef araçları için. Bağlantı: AKMCRM_EF_CONNECTION ortam değişkeni.</summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AkmCrmDbContext>
{
    public AkmCrmDbContext CreateDbContext(string[] args)
    {
        string connection =
            Environment.GetEnvironmentVariable("AKMCRM_EF_CONNECTION")
            ?? @"Data Source=.\SQLEXPRESS;Database=AkmCRM_Design;Integrated Security=True;TrustServerCertificate=True";
        return new AkmCrmDbContext(new DbContextOptionsBuilder<AkmCrmDbContext>().UseSqlServer(connection).Options);
    }
}
