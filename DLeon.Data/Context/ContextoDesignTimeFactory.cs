using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DLeon.Data.Context;

public sealed class ContextoDesignTimeFactory : IDesignTimeDbContextFactory<Contexto>
{
    public Contexto CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__SqlConStr")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=GestorDealerDb;Trusted_Connection=True;TrustServerCertificate=True";

        var options = new DbContextOptionsBuilder<Contexto>()
            .UseSqlServer(connectionString)
            .Options;

        return new Contexto(options);
    }
}
