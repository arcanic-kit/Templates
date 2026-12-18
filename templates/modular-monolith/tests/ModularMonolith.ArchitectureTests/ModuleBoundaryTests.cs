using System.Reflection;
using ModularMonolith.Catalog;
using ModularMonolith.Catalog.Contracts;
using ModularMonolith.Notifications;
using ModularMonolith.Ordering;
using ModularMonolith.Ordering.Contracts;
using ModularMonolith.Shared.Persistence;

namespace ModularMonolith.ArchitectureTests;

/// <summary>
/// The rules that keep the modules apart: a module may reference Shared and other modules' contracts, never another
/// module itself, and it shows nothing but its entry point. The compiler keeps only the references an assembly uses,
/// so these tests see what the code really depends on.
/// </summary>
public sealed class ModuleBoundaryTests
{
    private static readonly Dictionary<string, Assembly> Modules = new()
    {
        ["Catalog"] = CatalogModule.Assembly,
        ["Ordering"] = OrderingModule.Assembly,
        ["Notifications"] = NotificationsModule.Assembly,
    };

    private static readonly Dictionary<string, Assembly> Contracts = new()
    {
        ["Catalog"] = typeof(GetProductSummariesQuery).Assembly,
        ["Ordering"] = typeof(OrderPlacedIntegrationEvent).Assembly,
    };

    public static TheoryData<string> ModuleNames => [.. Modules.Keys];

    public static TheoryData<string> ContractNames => [.. Contracts.Keys];

    private static IEnumerable<string> ReferencedSolutionAssemblies(Assembly assembly) =>
        assembly.GetReferencedAssemblies()
            .Select(static reference => reference.Name!)
            .Where(static name => name.StartsWith("ModularMonolith.", StringComparison.Ordinal));

    /// <summary>A module never references another module, only its contracts.</summary>
    [Theory]
    [MemberData(nameof(ModuleNames))]
    public void Module_DoesNotReferenceOtherModules(string module)
    {
        // Arrange
        var otherModules = Modules.Where(other => other.Key != module).Select(static other => other.Value.GetName().Name!);

        // Act
        var references = ReferencedSolutionAssemblies(Modules[module]);

        // Assert
        Assert.Empty(references.Intersect(otherModules));
    }

    /// <summary>A module's only public type is its entry point: everything else is internal.</summary>
    [Theory]
    [MemberData(nameof(ModuleNames))]
    public void Module_ExposesOnlyItsEntryPoint(string module)
    {
        // Act
        var publicTypes = Modules[module].GetExportedTypes().Select(static type => type.Name);

        // Assert
        Assert.Equal([$"{module}Module"], publicTypes);
    }

    /// <summary>Contracts depend on no project of the solution, so referencing one brings nothing else along.</summary>
    [Theory]
    [MemberData(nameof(ContractNames))]
    public void Contracts_DoNotReferenceTheSolution(string module)
    {
        // Act
        var references = ReferencedSolutionAssemblies(Contracts[module]);

        // Assert
        Assert.Empty(references);
    }

    /// <summary>Shared knows no module: modules depend on it, never the other way round.</summary>
    [Fact]
    public void Shared_DoesNotReferenceModules()
    {
        // Act
        var references = ReferencedSolutionAssemblies(typeof(AppDbContext).Assembly);

        // Assert
        Assert.Empty(references);
    }
}
