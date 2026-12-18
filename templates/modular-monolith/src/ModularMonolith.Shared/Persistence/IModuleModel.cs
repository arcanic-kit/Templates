using Microsoft.EntityFrameworkCore;

namespace ModularMonolith.Shared.Persistence;

/// <summary>
/// A module's part of the database model: its entities, mapped to its own tables. Each module registers one (in its
/// <c>Add&lt;Module&gt;Module</c> method), and <see cref="AppDbContext"/> applies them all, so the context knows every
/// module's tables without referencing any module.
/// </summary>
public interface IModuleModel
{
    void Configure(ModelBuilder modelBuilder);
}
