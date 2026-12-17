using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CleanArchitecture.Infrastructure.Persistence;

/// <summary>
/// Builds the context for `dotnet ef` (adding a migration needs no database, only the model), so the tools run on
/// this project alone: <c>dotnet ef migrations add Name --project src/CleanArchitecture.Infrastructure</c>.
/// Never used by the running app.
/// </summary>
internal sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite("Data Source=app.db").Options);
}
