using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace VerticalSlice.WebApi.Infrastructure.Persistence;

/// <summary>
/// Builds the context for `dotnet ef` (adding a migration needs no database, only the model), so the tools run on
/// without starting the app (and its migration at startup):
/// <c>dotnet ef migrations add Name --project src/VerticalSlice.WebApi --output-dir Infrastructure/Persistence/Migrations</c>.
/// Never used by the running app.
/// </summary>
internal sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite("Data Source=app.db").Options);
}
