# Clean Architecture template: conventions and recipes

This file is for AI agents (and developers) that generate or change code from this template. It states the rules the code follows and, for each common change, which files to create and which existing file to copy. The code is the source of truth: when this file and the code disagree, the code wins, and this file should be fixed.

## Stack

- .NET 11 SDK (`global.json`), ASP.NET Core minimal APIs, C# latest, nullable enabled, warnings as errors.
- Arcanic.Endpoints (REPR endpoints), Arcanic.FluentValidation (request validation), Arcanic.Mediator (commands, queries, events), Arcanic.Result (Result/Error), Arcanic.Repository on EF Core (repositories, unit of work).
- EF Core on SQLite, with migrations.
- .NET Aspire (AppHost, ServiceDefaults) and OpenTelemetry.
- xunit.v3 on Microsoft Testing Platform, NSubstitute, Arcanic.FluentValidation.Testing.
- Package versions: `Directory.Packages.props`. Shared build settings: `Directory.Build.props`.

## Commands

| Task | Command |
|---|---|
| Build | `dotnet build` |
| Test | `dotnet test` |
| Run with the Aspire dashboard | `dotnet run --project aspire/CleanArchitecture.AppHost` |
| Run the API alone | `dotnet run --project src/CleanArchitecture.WebApi` (http://localhost:5180, Scalar at `/scalar`) |
| Restore `dotnet ef` | `dotnet tool restore` |
| Add a migration | `dotnet ef migrations add <Name> --project src/CleanArchitecture.Infrastructure --output-dir Persistence/Migrations` |
| Check the model matches the migrations | `dotnet ef migrations has-pending-model-changes --project src/CleanArchitecture.Infrastructure` |

VS Code (with this folder as the workspace): `.vscode/launch.json` has an **AppHost (Aspire dashboard)** configuration (C# Dev Kit) and a **WebApi** one (C#); `.vscode/tasks.json` has `build`, `test`, `watch WebApi` and `ef: add migration`. When renaming the template, update the project paths and the `program` DLL path in these files too.

## Layers and dependencies

```
CleanArchitecture.Domain          (no project references)
        ^
CleanArchitecture.Application     -> Domain
        ^
CleanArchitecture.Infrastructure  -> Application
        ^
CleanArchitecture.WebApi          -> Application, Infrastructure, ServiceDefaults

CleanArchitecture.AppHost         starts WebApi by path (orchestration only, no references)
```

Dependencies only point inward. Never add a `ProjectReference` that points outward (Domain → Application, Application → Infrastructure, ...).

| Layer | Contains | Never contains |
|---|---|---|
| Domain | Aggregate roots, entities, enums, value objects, `<Aggregate>Errors`, repository interfaces | EF Core, ASP.NET Core, the mediator, DTOs |
| Application | Commands, queries, events, their handlers, DTOs, pipeline behaviors, interfaces for external services | EF Core, HTTP types, `DbContext` |
| Infrastructure | `AppDbContext`, entity configurations, repository implementations, migrations, external service clients | Business rules, HTTP types |
| WebApi | `Program.cs`, endpoint groups, endpoints with their requests, validators and responses | Business rules, direct database access, Infrastructure types in endpoints |

## Conventions

### General
- File-scoped namespaces; the namespace is the project name plus the folder path (`CleanArchitecture.Application.UseCases.Orders.Place`).
- One public type per file, named like the file. Small companion records may share the request's or command's file (`PlaceOrderLine` in `PlaceOrderCommand.cs`).
- Primary constructors for dependency injection (`class Handler(IUnitOfWork unitOfWork)`).
- Every async method ends in `Async` and takes a `CancellationToken`.
- `sealed` classes and records unless they're meant to be inherited.
- Package versions only in `Directory.Packages.props`; reference packages without a version. Don't redeclare `TargetFramework`, `Nullable` or `ImplicitUsings` in a `.csproj`.
- Comments explain why, not what.

### Domain
- **One folder per aggregate root** (`Domain/Orders/`), holding the root, its child entities, enums, `<Aggregate>Errors` and its two repository interfaces.
- A root extends `AggregateRoot<Guid>`; a child entity extends `Entity<Guid>` and has an `internal static Create` factory, so only its root creates it ([Order.cs](src/CleanArchitecture.Domain/Orders/Order.cs), [OrderLine.cs](src/CleanArchitecture.Domain/Orders/OrderLine.cs)).
- Properties have `private set`. Entities have a private parameterless constructor for EF Core and a private constructor for real creation.
- **State changes go through methods that return `Result` or `Result<T>`** (`Product.Create`, `Order.Place`, `Order.Cancel`). A broken rule returns an `Error` from `<Aggregate>Errors`, never throws.
- Errors are defined once in `<Aggregate>Errors` ([OrderErrors.cs](src/CleanArchitecture.Domain/Orders/OrderErrors.cs)): `Error.Validation` (400), `Error.NotFound` (404), `Error.Conflict` (409), `Error.Failure` (500). Codes are `<Aggregate>.<Reason>`.
- **Aggregates point at each other by id**, never by navigation property (`OrderLine.ProductId`). An aggregate may receive another as a method argument to read from it (`OrderItem(Product, Quantity)`), but never stores it.
- The time comes in as a parameter (`DateTime placedAtUtc`); the domain never reads the clock.
- **Two repository interfaces per root**: `I<Aggregate>Repository : IRepository<T, Guid>` (write side, tracked, for commands) and `I<Aggregate>ReadRepository : IReadRepository<T, Guid>` (read side, untracked, for queries and for lookups that change nothing). Declare only the aggregate's own queries; `GetByIdAsync`, `AddAsync`, `Update`, `Remove`, `ExistsAsync` and `CountAsync` are inherited.

### Application
- **One folder per use case**: `UseCases/<Aggregate>/<Action>/` with `<Action><Aggregate>Command.cs` (or `Query`) and its handler in `...Handler.cs`. The folder mirrors the endpoint's folder without the version.
- Commands implement `ICommand<Result>` or `ICommand<Result<T>>`; queries implement `IQuery<Result<T>>`. **Every handler returns a `Result`.**
- Handlers inject `IUnitOfWork` and get repositories from it, each into a variable named after its interface, ending in `Repository`: `var orderRepository = unitOfWork.GetRepository<IOrderRepository>();`, `var productReadRepository = unitOfWork.GetRepository<IProductReadRepository>();`. Never chain a call on `GetRepository<...>()`, and never inject a repository or `AppDbContext` directly.
- **A command stages its changes and calls `unitOfWork.SaveChangesAsync` exactly once**, at the end, so everything is saved in one transaction. A tracked entity loaded from the write side needs no `Update` call before saving; a root whose child collection changed is staged with `Update`.
- **A query reads through the read side only** and never saves.
- Handlers return DTOs (`<Aggregate>Dto` in `UseCases/<Aggregate>/`, with a static `From(entity)`), never entities.
- Handlers read the time from the injected `TimeProvider`.
- **One folder per event**: `Events/<Aggregate>/<Event>/` holds the event (`OrderPlacedEvent`, implementing `IEvent`) and every handler that reacts to it ([Events/Orders/OrderPlaced/](src/CleanArchitecture.Application/Events/Orders/OrderPlaced/)). Events are published with `IPublisher.PublishAsync` **after** `SaveChangesAsync`, so no handler reacts to a change that wasn't stored.
- **One handler per reaction**, implementing `IEventHandler<TEvent>`, named after what it does (`LogOrderPlacedHandler`, `SendConfirmationEmailHandler`), with only its own dependencies. Adding a reaction is adding a file; the publishing command handler doesn't change.
- An event's handlers run **one after another**, in an order not to rely on: a handler never depends on another having run. If two steps must happen in order, they are one handler, or the first publishes a follow-up event.
- An exception in a handler skips the handlers after it and fails the request, although the change is already saved. A handler whose reaction isn't critical (email, notification) catches and logs its own failures ([SendConfirmationEmailHandler.cs](src/CleanArchitecture.Application/Events/Orders/OrderPlaced/SendConfirmationEmailHandler.cs)). A reaction that must never be lost needs an outbox, which this template doesn't include.
- Cross-cutting concerns (logging, timing, transactions, caching) are pipeline behaviors in `Common/Behaviors/`, registered in [ApplicationExtensions.cs](src/CleanArchitecture.Application/ApplicationExtensions.cs).
- Handlers, events and their handlers are found by assembly scanning: no registration needed.

### Infrastructure
- `AppDbContext` exposes a `DbSet` per aggregate root and applies every `IEntityTypeConfiguration` of the assembly.
- One configuration per entity in `Persistence/Configurations/`, with **explicit table and column names** (snake_case), `ValueGeneratedNever()` on ids (generated by the domain), computed properties `Ignore`d, and children mapped with a shadow foreign key and `UsePropertyAccessMode(PropertyAccessMode.Field)` ([OrderConfiguration.cs](src/CleanArchitecture.Infrastructure/Persistence/Configurations/OrderConfiguration.cs)).
- Repositories live in `Persistence/Repositories/<Aggregate>/`, are `internal sealed`, and extend `EfCoreRepository<AppDbContext, T, Guid>` (use `Set`, tracked) or `EfCoreReadRepository<AppDbContext, T, Guid>` (use `Query`, untracked). `AddRepositoriesFromAssemblyContaining<AppDbContext>()` registers them all as their interfaces.
- Repositories never call `SaveChangesAsync`: the unit of work does.
- After a model change, add a migration (see Commands). Never edit a migration that has been applied elsewhere.

### WebApi
- **One folder per endpoint**: `Endpoints/V1/<Aggregate>/<Action>/` with `<Action><Aggregate>Endpoint.cs`, `...Request.cs`, `...RequestValidator.cs` (when the request has input to check) and `...Response.cs` (when it returns data).
- An endpoint implements `IEndpoint<TRequest, Result<TResponse>>` or `IEndpoint<TRequest, Result>`, injects only `IMediator` (and `IEndpointContext` when it needs the user), maps the request to a command or query, sends it, and maps the DTO to its response with `result.Map(...)`. No business logic.
- `Configure` sets the verb and route, the group (`.InGroup<OrdersGroup>()`), `.Name(...)`, `.Summary(...)`, and `.ProducesProblem(...)` for each failure status it can return.
- Groups are in [Endpoints/Groups.cs](src/CleanArchitecture.WebApi/Endpoints/Groups.cs): `ApiV1Group` (`/v1`) and one group per aggregate.
- Binding: GET and DELETE requests are read from the route and query string; POST, PUT and PATCH from the JSON body, **unless a member says otherwise**. A POST with only a route value needs `[FromRoute]`; a route value plus a body is `([FromRoute] Guid Id, [FromBody] XBody Body)` ([ChangeProductPriceRequest.cs](src/CleanArchitecture.WebApi/Endpoints/V1/Products/ChangePrice/ChangeProductPriceRequest.cs)).
- Validators extend `AbstractValidator<TRequest>` (`Arcanic.FluentValidation`) and check the request's shape (required, lengths, ranges, formats). Business rules stay in the domain, even when a validator repeats one.
- Responses are records of primitives; enums are sent as their names.
- Routes: plural nouns, ids as `{id:guid}`, actions that aren't CRUD as sub-resources (`POST /v1/orders/{id}/cancel`).

### Tests
- One project per layer: `tests/CleanArchitecture.<Layer>.UnitTests`, laid out like the layer (`UseCases/Orders/Place/PlaceOrderCommandHandlerTests.cs`).
- An outer `<ClassUnderTest>Tests` class, with nested classes per method when a class has several methods worth testing.
- Test names describe the scenario: `<Scenario>_<ExpectedOutcome>` (`ProductInactive_ReturnsProductUnavailable`), with no library or framework names.
- Every test has `// Arrange`, `// Act`, `// Assert` comments (Arrange may be omitted when empty), and a one-line `<summary>`.
- NSubstitute only. Build domain fixtures through their real factories (`Product.Create(...)`, `Order.Place(...)`).
- **Domain**: each rule's success and failure.
- **Application**: one test per outcome of the handler. Substitute the repositories and hand them out with [UnitOfWorkFactory](tests/CleanArchitecture.Application.UnitTests/Support/UnitOfWorkFactory.cs); assert `SaveChangesAsync` was received once on success and not at all on failure. Use [Clock](tests/CleanArchitecture.Application.UnitTests/Support/Clock.cs) for the time.
- **WebApi**: endpoints with a substitute handler behind a real mediator ([MediatorFactory](tests/CleanArchitecture.WebApi.UnitTests/Support/MediatorFactory.cs)), checking the status and body with [EndpointResult](tests/CleanArchitecture.WebApi.UnitTests/Support/EndpointResult.cs) and the exact command sent; validators with `TestValidate` from `Arcanic.FluentValidation.Testing`.

## Recipes

Each recipe names the files to create and the existing file to copy.

### Add a command (a use case that changes state)
1. `src/CleanArchitecture.Application/UseCases/<Aggregate>/<Action>/<Action><Aggregate>Command.cs`: copy [CancelOrderCommand.cs](src/CleanArchitecture.Application/UseCases/Orders/Cancel/CancelOrderCommand.cs) (`Result`) or [CreateProductCommand.cs](src/CleanArchitecture.Application/UseCases/Products/Create/CreateProductCommand.cs) (`Result<Guid>`).
2. `...CommandHandler.cs` next to it: copy [CancelOrderCommandHandler.cs](src/CleanArchitecture.Application/UseCases/Orders/Cancel/CancelOrderCommandHandler.cs). Load through the write repository, change the aggregate through its method, return its failure as is, save once.
3. If the rule is new, add the method to the aggregate (returning `Result`) and its error to `<Aggregate>Errors`.
4. Add the endpoint (below) and the tests: [CancelOrderCommandHandlerTests.cs](tests/CleanArchitecture.Application.UnitTests/UseCases/Orders/Cancel/CancelOrderCommandHandlerTests.cs).

### Add a query
1. `UseCases/<Aggregate>/<Action>/<Action><Aggregate>Query.cs` and `...QueryHandler.cs`: copy [GetOrderByIdQuery.cs](src/CleanArchitecture.Application/UseCases/Orders/GetById/GetOrderByIdQuery.cs) and [its handler](src/CleanArchitecture.Application/UseCases/Orders/GetById/GetOrderByIdQueryHandler.cs). Read through `I<Aggregate>ReadRepository`, return a DTO.
2. If a new read is needed, declare it on `I<Aggregate>ReadRepository` and implement it in `<Aggregate>ReadRepository` with `Query` ([ProductReadRepository.cs](src/CleanArchitecture.Infrastructure/Persistence/Repositories/Products/ProductReadRepository.cs)).
3. Add the endpoint (below).

### Add an endpoint
1. Folder `src/CleanArchitecture.WebApi/Endpoints/V1/<Aggregate>/<Action>/`.
2. Copy the closest example:
   - JSON body, returns an id: [Products/Create](src/CleanArchitecture.WebApi/Endpoints/V1/Products/Create/)
   - Route value, returns data: [Orders/GetById](src/CleanArchitecture.WebApi/Endpoints/V1/Orders/GetById/)
   - Query string, returns a list: [Products/Search](src/CleanArchitecture.WebApi/Endpoints/V1/Products/Search/)
   - Route value plus body, returns nothing: [Products/ChangePrice](src/CleanArchitecture.WebApi/Endpoints/V1/Products/ChangePrice/)
   - POST action on a resource: [Orders/Cancel](src/CleanArchitecture.WebApi/Endpoints/V1/Orders/Cancel/)
   - Nested collection with per-item validation: [Orders/Place](src/CleanArchitecture.WebApi/Endpoints/V1/Orders/Place/)
3. Endpoints and validators are found by assembly scanning: no registration needed.
4. Add a request to [CleanArchitecture.WebApi.http](src/CleanArchitecture.WebApi/CleanArchitecture.WebApi.http) and the tests: [PlaceOrderEndpointTests.cs](tests/CleanArchitecture.WebApi.UnitTests/Endpoints/V1/Orders/Place/PlaceOrderEndpointTests.cs), [PlaceOrderRequestValidatorTests.cs](tests/CleanArchitecture.WebApi.UnitTests/Endpoints/V1/Orders/Place/PlaceOrderRequestValidatorTests.cs).

### Add an aggregate
1. **Domain**: `Domain/<Aggregates>/` with the root (copy [Product.cs](src/CleanArchitecture.Domain/Products/Product.cs), or [Order.cs](src/CleanArchitecture.Domain/Orders/Order.cs) for one with children), `<Aggregate>Errors.cs`, `I<Aggregate>Repository.cs`, `I<Aggregate>ReadRepository.cs`.
2. **Infrastructure**: a `DbSet` in [AppDbContext.cs](src/CleanArchitecture.Infrastructure/Persistence/AppDbContext.cs); `Persistence/Configurations/<Entity>Configuration.cs` per entity; `Persistence/Repositories/<Aggregates>/<Aggregate>Repository.cs` and `<Aggregate>ReadRepository.cs`; then add a migration.
3. **Application**: `UseCases/<Aggregates>/<Aggregate>Dto.cs` and the use cases (recipes above).
4. **WebApi**: a group in [Groups.cs](src/CleanArchitecture.WebApi/Endpoints/Groups.cs) and the endpoints.
5. **Tests**: `tests/CleanArchitecture.Domain.UnitTests/<Aggregates>/<Aggregate>Tests.cs` and the handler and endpoint tests.

### Add an event
1. Folder `Application/Events/<Aggregate>/<Event>/` (for example `Events/Orders/OrderCancelled/`), with `<Event>Event.cs`, a record implementing `IEvent` that carries ids and values, never entities: copy [OrderPlacedEvent.cs](src/CleanArchitecture.Application/Events/Orders/OrderPlaced/OrderPlacedEvent.cs).
2. Publish it from the command handler with an injected `IPublisher`, after `SaveChangesAsync` ([PlaceOrderCommandHandler.cs](src/CleanArchitecture.Application/UseCases/Orders/Place/PlaceOrderCommandHandler.cs)), and assert it in the handler's tests with a substitute `IPublisher` ([PlaceOrderCommandHandlerTests.cs](tests/CleanArchitecture.Application.UnitTests/UseCases/Orders/Place/PlaceOrderCommandHandlerTests.cs)).
3. Add its handlers (below).

### Add an event handler
1. In the event's folder, `<Reaction>Handler.cs` implementing `IEventHandler<TEvent>`, named after what it does: copy [LogOrderPlacedHandler.cs](src/CleanArchitecture.Application/Events/Orders/OrderPlaced/LogOrderPlacedHandler.cs), or [SendConfirmationEmailHandler.cs](src/CleanArchitecture.Application/Events/Orders/OrderPlaced/SendConfirmationEmailHandler.cs) for one that calls an external service and logs its failures.
2. Nothing to register: handlers are found by scanning.
3. Its tests in `tests/CleanArchitecture.Application.UnitTests/Events/<Aggregate>/<Event>/<Reaction>HandlerTests.cs`: copy [SendConfirmationEmailHandlerTests.cs](tests/CleanArchitecture.Application.UnitTests/Events/Orders/OrderPlaced/SendConfirmationEmailHandlerTests.cs).

### Add a pipeline behavior
1. `Application/Common/Behaviors/<Name>Behavior.cs`: copy [LoggingBehavior.cs](src/CleanArchitecture.Application/Common/Behaviors/LoggingBehavior.cs). Use `IPipelineBehavior<TMessage, TResponse>` for every message, or `ICommandPipelineBehavior` / `IQueryPipelineBehavior` to target one kind.
2. Register it in [ApplicationExtensions.cs](src/CleanArchitecture.Application/ApplicationExtensions.cs) (`AddPipelineBehavior`, `AddCommandPipelineBehavior`, ...). Behaviors run in registration order.

### Add an external service (email, storage, HTTP API)
1. The interface in `Application/Common/<Concern>/I<Service>.cs`, written in the application's terms: copy [IEmailSender.cs](src/CleanArchitecture.Application/Common/Email/IEmailSender.cs).
2. The implementation in `Infrastructure/<Concern>/<Service>.cs`, `internal sealed`, registered in [InfrastructureExtensions.cs](src/CleanArchitecture.Infrastructure/InfrastructureExtensions.cs): copy [LoggingEmailSender.cs](src/CleanArchitecture.Infrastructure/Email/LoggingEmailSender.cs). Its settings come from configuration (`appsettings.json`, options classes).
3. Handlers inject the interface; tests substitute it.

## Things to avoid

- Throwing exceptions for expected failures (not found, conflict, invalid state): return an `Error`.
- Returning entities from handlers or endpoints.
- Calling `SaveChangesAsync` from a repository, or more than once in a handler.
- Reading through the write repository in a query, or changing data through the read repository.
- Navigation properties between aggregates.
- Business rules in validators, endpoints or repositories.
- `DateTime.UtcNow` in the domain or handlers: inject `TimeProvider` and pass the time to the domain.
- Registering handlers, endpoints, validators or repositories one by one: they're scanned.
