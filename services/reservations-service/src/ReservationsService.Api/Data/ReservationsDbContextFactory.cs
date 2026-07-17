using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ReservationsService.Api.Data;

// Permite que `dotnet ef` cree el DbContext en tiempo de diseño (fuera del
// pipeline normal de Program.cs), leyendo la misma DATABASE_URL del .env.
public class ReservationsDbContextFactory : IDesignTimeDbContextFactory<ReservationsDbContext>
{
    public ReservationsDbContext CreateDbContext(string[] args)
    {
        Env.TraversePath().Load();

        var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL")
            ?? throw new InvalidOperationException("Falta la variable de entorno DATABASE_URL");

        var optionsBuilder = new DbContextOptionsBuilder<ReservationsDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new ReservationsDbContext(optionsBuilder.Options);
    }
}
