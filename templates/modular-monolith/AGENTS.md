# Modular Monolith template: conventions and recipes

This file is for AI agents (and developers) that generate or change code from this template. It states the rules the code follows and, for each common change, which files to create and which existing file to copy. The code is the source of truth: when this file and the code disagree, the code wins, and this file should be fixed.

## Stack

- .NET 11 SDK (`global.json`), ASP.NET Core minimal APIs, C# latest, nullable enabled, warnings as errors.
- Arcanic.Endpoints (REPR endpoints), Arcanic.FluentValidation (request validation), Arcanic.Mediator (commands, queries, events, and the calls between modules), Arcanic.Result (Result/Error), Arcanic.Repository on EF Core (repositories, unit of work).
- EF Core on SQLite, with migrations.
- .NET Aspire (AppHost, ServiceDefaults) and OpenTelemetry.
- xunit.v3 on Microsoft Testing Platform, NSubstitute, Arcanic.FluentValidation.Testing.
- Package versions: `Directory.Packages.props`. Shared build settings: `Directory.Build.props`.

## Commands

| Task | Command |
|---|---|
| Build | `dotnet build` |
| Test | `dotnet test` |
| Run with the Aspire dashboard | `dotnet run --project aspire/ModularMonolith.AppHost` |
| Run the API alone | `dotnet run --project src/ModularMonolith.WebApi` (http://localhost:5200, Scalar at `/scalar`) |
| Restore `dotnet ef` | `dotnet tool restore` |
| Add a migration | `dotnet ef migrations add <Name> --project src/ModularMonolith.Shared --startup-project src/ModularMonolith.WebApi --output-dir Persistence/Migrations` |
| Check the model matches the migrations | `dotnet ef migrations has-pending-model-changes --project src/ModularMonolith.Shared --startup-project src/ModularMonolith.WebApi` |

VS Code (with this folder as the workspace): `.vscode/launch.json` has an **AppHost (Aspire dashboard)** configuration (C# Dev Kit) and a **WebApi** one (C#); `.vscode/tasks.json` has `build`, `test`, `watch WebApi` and `ef: add migration`. When renaming the template, update the project paths and the `program` DLL path in these files too.

## Structure

One process, several **modules**. A module owns a business capability, from its endpoints to its tables, and talks to the others only through their **contracts**.

```
src/
  ModularMonolith.Shared/                 building blocks only: ApiV1Group, LoggingBehavior, AppDbContext and its migrations, IModuleModel
  ModularMonolith.WebApi/                 the host: adds the modules, registers what they share
  Modules/
    Catalog/
      ModularMonolith.Catalog/            the module: Domain/, Features/, Infrastructure/, CatalogModule.cs
      ModularMonolith.Catalog.Contracts/  what other modules may use: GetProductSummariesQuery, ProductSummary
    Ordering/
      ModularMonolith.Ordering/           the module, which knows the products only through Catalog.Contracts
      ModularMonolith.Ordering.Contracts/ OrderPlacedIntegrationEvent
    Notifications/
      ModularMonolith.Notifications/      reacts to OrderPlacedIntegrationEvent; no endpoint, no table
tests/
  ModularMonolith.<Module>.UnitTests/     one test project per module
  ModularMonolith.ArchitectureTests/      the module boundaries

ModularMonolith.AppHost                   starts the host by path (orchestration only, no references)
```

### Dependencies

```
WebApi (host) ──> every module, Shared, ServiceDefaults
<Module>      ──> Shared, its own Contracts, other modules' Contracts
<Module>.Contracts ──> Arcanic abstractions and Arcanic.Result only
Shared        ──> no project
```

**A module never references another module's project**, only its `.Contracts`. Contracts reference no project of the solution. Shared references no module. [ModuleBoundaryTests](tests/ModularMonolith.ArchitectureTests/ModuleBoundaryTests.cs) fails `dotnet test` (and CI) when one of these rules is broken.

| Project | Contains | Never contains |
|---|---|---|
| Host (`WebApi`) | `Program.cs`, `appsettings.json`, the `.http` walkthrough | Business code, endpoints, entities |
| `Shared` | Technical building blocks every module uses; `AppDbContext` and the migrations of every module's tables | Anything about a business capability; references to modules |
| `<Module>` | Its domain, slices, entity configurations, repositories, external services, `<Module>Module.cs` | Another module's types; public types other than `<Module>Module` |
| `<Module>.Contracts` | Public queries, commands and integration events, and the records they carry | Logic, entities, EF Core |

## Conventions

### General
- File-scoped namespaces; the namespace is the project name plus the folder path (`ModularMonolith.Ordering.Features.Orders`).
- Primary constructors for dependency injection (`class Handler(IUnitOfWork unitOfWork)`).
- Every async method ends in `Async` and takes a `CancellationToken`.
- `sealed` classes and records unless they're meant to be inherited.
- Package versions only in `Directory.Packages.props`; reference packages without a version. Don't redeclare `TargetFramework`, `Nullable` or `ImplicitUsings` in a `.csproj`. Modules reference Arcanic's `*.Abstractions` packages; only the host references the implementations.
- Comments explain why, not what.

### Modules
- **Everything in a module is `internal`** except its entry point, `public static class <Module>Module` ([CatalogModule.cs](src/Modules/Catalog/ModularMonolith.Catalog/CatalogModule.cs)), which has:
  - `Assembly`, the module's assembly, which the host scans;
  - `Add<Module>Module(this IHostApplicationBuilder)`, which registers the module's own services: its `IModuleModel` (its tables) and its external services.
- The module's project grants `InternalsVisibleTo` to its test project and to `DynamicProxyGenAssembly2` (NSubstitute's proxies).
- Inside, a module is organized in **vertical slices**: `Domain/<Aggregate>/`, `Features/<Area>/<Slice>.cs`, `Infrastructure/Persistence/{Configurations,Repositories}/`. A slice file holds, in order: the command or query (also the HTTP request), its companion records, the response, the validator, the handler and the endpoint ([CreateProduct.cs](src/Modules/Catalog/ModularMonolith.Catalog/Features/Products/CreateProduct.cs)).
- **Every handler returns a `Result`.** Expected failures are `Error`s from `<Aggregate>Errors`, never exceptions.
- **A command handler changes data through the aggregates**: it injects `IUnitOfWork`, gets repositories from it into variables ending in `Repository` (`var orderRepository = unitOfWork.GetRepository<IOrderRepository>();`, never a call chained on `GetRepository<...>()`), and calls `unitOfWork.SaveChangesAsync` exactly once, at the end.
- **A query handler reads `AppDbContext.Set<TEntity>()` directly**, untracked, and never saves ([GetProduct.cs](src/Modules/Catalog/ModularMonolith.Catalog/Features/Products/GetProduct.cs)). It reads only its own module's entities: it can't name the others'.
- An endpoint only sends its command or query: `mediator.SendAsync(command, cancellationToken)`. Each module has its own endpoint group nested in `ApiV1Group` ([ProductsGroup.cs](src/Modules/Catalog/ModularMonolith.Catalog/Features/Products/ProductsGroup.cs)).
- Binding: GET and DELETE requests are read from the route and query string; POST, PUT and PATCH from the JSON body, unless a member says otherwise (`[FromRoute]`, `[FromBody]`).
- Handlers read the time from the injected `TimeProvider`.

### Communication between modules
- **A synchronous question** (Ordering needs product details): the answering module declares a query and its result in its `.Contracts` ([GetProductSummariesQuery.cs](src/Modules/Catalog/ModularMonolith.Catalog.Contracts/GetProductSummariesQuery.cs)) and handles it in an internal slice without an endpoint ([GetProductSummaries.cs](src/Modules/Catalog/ModularMonolith.Catalog/Features/Products/GetProductSummaries.cs)). The asking module sends it with `IMediator.SendAsync` and turns the answer into its own types ([PlaceOrder.cs](src/Modules/Ordering/ModularMonolith.Ordering/Features/Orders/PlaceOrder.cs) builds `OrderedProduct`s from `ProductSummary`s).
- **A fact other modules may react to** (an order was placed): the publishing module declares an integration event in its `.Contracts` ([OrderPlacedIntegrationEvent.cs](src/Modules/Ordering/ModularMonolith.Ordering.Contracts/OrderPlacedIntegrationEvent.cs)) and publishes it with `IPublisher.PublishAsync` **after** `SaveChangesAsync`. Any module handles it with an internal `IEventHandler<TEvent>` ([SendOrderConfirmation.cs](src/Modules/Notifications/ModularMonolith.Notifications/Features/Orders/SendOrderConfirmation.cs)). The publisher doesn't know who listens.
- Contracts carry ids and values, never entities. Changing a contract changes every module that uses it: add members rather than change them.
- A module never copies another module's entity. It keeps its own view of what it needs (`OrderedProduct` in Ordering), and snapshots values it must keep (`OrderLine` stores the product's name and price).
- Event handlers run in the request, one after another, after the save. A handler whose reaction isn't critical catches and logs its own failures. Reactions that must never be lost need an outbox, which this template doesn't include.

### Data
- **One database, one `AppDbContext`, one unit of work** for every module: Arcanic.Repository has one database session per application. Ownership is by convention, kept by the compiler:
  - each module maps its entities in its own `IEntityTypeConfiguration`s, to tables prefixed with the module's name (`catalog_products`, `ordering_orders`);
  - each module registers an `IModuleModel` that applies its configurations ([CatalogModule.cs](src/Modules/Catalog/ModularMonolith.Catalog/CatalogModule.cs)); [AppDbContext](src/ModularMonolith.Shared/Persistence/AppDbContext.cs) applies them all;
  - a module can't read another module's tables, because it can't reference their entity types.
- No foreign key crosses modules: an order line points at a product by id only.
- Repositories are `internal sealed`, extend `EfCoreRepository<AppDbContext, T, Guid>`, and never call `SaveChangesAsync`.
- **The migrations are next to `AppDbContext`** (`src/ModularMonolith.Shared/Persistence/Migrations/`), the database's one history for every module's tables. Generate them with the host as the startup project (see Commands): only the host adds every module, so only it sees the whole model. The migration files are generated code, so Shared still references no module. Never edit a migration that has been applied elsewhere.

### Host
- [Program.cs](src/ModularMonolith.WebApi/Program.cs) calls each `Add<Module>Module()`, lists the module assemblies once, and registers from that list: the repositories, the mediator's handlers, the endpoints and the validators (`IncludeInternalTypes = true`, since they're internal).
- One mediator carries the HTTP use cases, the queries between modules and the integration events, with the pipeline behaviors and telemetry around all of them.

### Tests
- One project per module, `tests/ModularMonolith.<Module>.UnitTests`, laid out like the module (`Domain/`, `Features/<Area>/`). It references its module only; other modules appear through their contracts, substituted.
- A handler that asks another module is tested with a substitute `IMediator` that returns the contract's answer ([PlaceOrderHandlerTests.cs](tests/ModularMonolith.Ordering.UnitTests/Features/Orders/PlaceOrderHandlerTests.cs)); one that publishes an integration event, with a substitute `IPublisher`.
- Test names describe the scenario: `<Scenario>_<ExpectedOutcome>`. Every test has `// Arrange`, `// Act`, `// Assert` comments (Arrange may be omitted when empty), and a one-line `<summary>`.
- NSubstitute only. Command handlers: substitute the repositories and serve them with the module's `Support/UnitOfWorkFactory`; assert `SaveChangesAsync` was received once on success and not at all on failure. Validators: `TestValidate`.
- Each test project has its own `Support/` helpers: modules share no test code either.
- [ModuleBoundaryTests](tests/ModularMonolith.ArchitectureTests/ModuleBoundaryTests.cs) lists every module and contract: add new ones to it.

## Recipes

Each recipe names the files to create and the existing file to copy.

### Add a slice to a module
Exactly as in a single application: copy the closest slice of the module ([CreateProduct.cs](src/Modules/Catalog/ModularMonolith.Catalog/Features/Products/CreateProduct.cs), [CancelOrder.cs](src/Modules/Ordering/ModularMonolith.Ordering/Features/Orders/CancelOrder.cs), [GetOrder.cs](src/Modules/Ordering/ModularMonolith.Ordering/Features/Orders/GetOrder.cs), [SearchProducts.cs](src/Modules/Catalog/ModularMonolith.Catalog/Features/Products/SearchProducts.cs)), keep every type `internal`, and add its tests to the module's test project and a request to [ModularMonolith.WebApi.http](src/ModularMonolith.WebApi/ModularMonolith.WebApi.http). Nothing to register: the host scans the module.

### Let a module ask another one something
1. In the answering module's `.Contracts`: a `public sealed record <Question>Query : IQuery<Result<...>>` and the records it returns. Copy [GetProductSummariesQuery.cs](src/Modules/Catalog/ModularMonolith.Catalog.Contracts/GetProductSummariesQuery.cs).
2. In the answering module: an internal handler slice without an endpoint. Copy [GetProductSummaries.cs](src/Modules/Catalog/ModularMonolith.Catalog/Features/Products/GetProductSummaries.cs).
3. In the asking module: reference the `.Contracts` project, inject `IMediator`, send the query, and map the answer to the module's own types ([PlaceOrder.cs](src/Modules/Ordering/ModularMonolith.Ordering/Features/Orders/PlaceOrder.cs)). Test it with a substitute `IMediator`.

### Publish an integration event and react to it
1. In the publishing module's `.Contracts` (create one if needed): `<Fact>IntegrationEvent : IEvent`. Copy [OrderPlacedIntegrationEvent.cs](src/Modules/Ordering/ModularMonolith.Ordering.Contracts/OrderPlacedIntegrationEvent.cs).
2. Publish it from the command handler, after `SaveChangesAsync`, and assert it in its tests.
3. In each reacting module: reference the `.Contracts` project and add an internal `IEventHandler<TEvent>` slice. Copy [SendOrderConfirmation.cs](src/Modules/Notifications/ModularMonolith.Notifications/Features/Orders/SendOrderConfirmation.cs) and [its tests](tests/ModularMonolith.Notifications.UnitTests/Features/Orders/SendOrderConfirmationHandlerTests.cs).

### Add a module
1. `src/Modules/<Module>/ModularMonolith.<Module>/`: copy [ModularMonolith.Catalog.csproj](src/Modules/Catalog/ModularMonolith.Catalog/ModularMonolith.Catalog.csproj) and [CatalogModule.cs](src/Modules/Catalog/ModularMonolith.Catalog/CatalogModule.cs) (or [Notifications](src/Modules/Notifications/ModularMonolith.Notifications/) for a module without tables). Its tables get the module's prefix.
2. `ModularMonolith.<Module>.Contracts/` when other modules will use it: copy [ModularMonolith.Catalog.Contracts.csproj](src/Modules/Catalog/ModularMonolith.Catalog.Contracts/ModularMonolith.Catalog.Contracts.csproj).
3. The host: a `ProjectReference`, the `Add<Module>Module()` call and the assembly in the `modules` list of [Program.cs](src/ModularMonolith.WebApi/Program.cs).
4. `tests/ModularMonolith.<Module>.UnitTests/`: copy [the Catalog one](tests/ModularMonolith.Catalog.UnitTests/ModularMonolith.Catalog.UnitTests.csproj). Add the module (and its contracts) to [ModuleBoundaryTests](tests/ModularMonolith.ArchitectureTests/ModuleBoundaryTests.cs) and its project reference to the architecture tests.
5. Add every new project to [ModularMonolith.slnx](ModularMonolith.slnx), then add a migration if it has tables.

### Add an aggregate to a module
`Domain/<Aggregates>/` with the root, `<Aggregate>Errors` and `I<Aggregate>Repository`; `Infrastructure/Persistence/Configurations/<Entity>Configuration.cs` (with the module's table prefix) and `Infrastructure/Persistence/Repositories/<Aggregate>Repository.cs`; a group in `Features/<Aggregates>/`; then the slices and a migration. Copy the module's existing aggregate.

### Add a pipeline behavior
`src/ModularMonolith.Shared/Behaviors/<Name>Behavior.cs`: copy [LoggingBehavior.cs](src/ModularMonolith.Shared/Behaviors/LoggingBehavior.cs), and register it in [Program.cs](src/ModularMonolith.WebApi/Program.cs). It runs around every module's messages.

## Things to avoid

- A `ProjectReference` from a module to another module, or from Shared or a contract to a module.
- Public types in a module other than its entry point.
- Reading another module's tables, or a foreign key between modules' tables.
- Sharing entities or DTOs between modules: each keeps its own types, and contracts carry plain records.
- Business code in Shared or in the host.
- Throwing exceptions for expected failures: return an `Error`.
- Calling `SaveChangesAsync` from a repository, or more than once in a handler.
- Logic in endpoints: they only send the command or query.
- `DateTime.UtcNow` in the domain or handlers: inject `TimeProvider`.
- Registering handlers, endpoints, validators or repositories one by one: the host scans the modules.
