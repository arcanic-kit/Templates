# Vertical Slice template: conventions and recipes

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
| Run with the Aspire dashboard | `dotnet run --project aspire/VerticalSlice.AppHost` |
| Run the API alone | `dotnet run --project src/VerticalSlice.WebApi` (http://localhost:5190, Scalar at `/scalar`) |
| Restore `dotnet ef` | `dotnet tool restore` |
| Add a migration | `dotnet ef migrations add <Name> --project src/VerticalSlice.WebApi --output-dir Infrastructure/Persistence/Migrations` |
| Check the model matches the migrations | `dotnet ef migrations has-pending-model-changes --project src/VerticalSlice.WebApi` |

VS Code (with this folder as the workspace): `.vscode/launch.json` has an **AppHost (Aspire dashboard)** configuration (C# Dev Kit) and a **WebApi** one (C#); `.vscode/tasks.json` has `build`, `test`, `watch WebApi` and `ef: add migration`. When renaming the template, update the project paths and the `program` DLL path in these files too.

## Structure

The whole application is **one project**, organized by feature instead of by layer:

```
src/VerticalSlice.WebApi/
  Features/<Area>/<Slice>.cs     one use case per file, from its endpoint to its data access
  Features/<Area>/<Area>Group.cs the area's endpoint group (/v1/<area>)
  Domain/<Aggregate>/            the aggregates, their rules, errors, events and repository interfaces, shared by the slices
  Infrastructure/                AppDbContext, entity configurations, repositories, migrations, external services
  Common/                        what every slice shares: ApiV1Group, pipeline behaviors, external service interfaces
  Program.cs                     the composition root

VerticalSlice.AppHost            starts WebApi by path (orchestration only, no references)
```

| Folder | Contains | Never contains |
|---|---|---|
| `Features/` | Slices: commands, queries, their validators, handlers, responses and endpoints; event handlers | Code shared by several slices (it goes to `Domain/` or `Common/`) |
| `Domain/` | Aggregate roots, entities, enums, `<Aggregate>Errors`, domain events, repository interfaces | EF Core, ASP.NET Core, handlers or `IMediator` (only events implement `IEvent`), `using VerticalSlice.WebApi.Features...` |
| `Infrastructure/` | `AppDbContext`, configurations, repository implementations, migrations, external service implementations | Business rules, HTTP types |
| `Common/` | The version group, pipeline behaviors, interfaces of external services | Anything only one slice uses |

**Slices don't reference each other.** A slice may use `Domain/`, `Common/` and `Infrastructure/Persistence/AppDbContext`, never another slice's types. Two slices that need the same thing either duplicate it (when it's small, like a response record) or move it to `Domain/` or `Common/`. Events are shared this way too: they live in `Domain/`, so the slice that publishes one and the slices that react to it never reference each other.

## Conventions

### General
- File-scoped namespaces; the namespace is the project name plus the folder path (`VerticalSlice.WebApi.Features.Orders`).
- Primary constructors for dependency injection (`class Handler(IUnitOfWork unitOfWork)`).
- Every async method ends in `Async` and takes a `CancellationToken`.
- `sealed` classes and records unless they're meant to be inherited.
- Package versions only in `Directory.Packages.props`; reference packages without a version. Don't redeclare `TargetFramework`, `Nullable` or `ImplicitUsings` in a `.csproj`.
- Comments explain why, not what.

### Slices
- **One file per slice**: `Features/<Area>/<Verb><Noun>.cs` (`PlaceOrder.cs`, `SearchProducts.cs`), holding in this order:
  1. the command or query, a `public sealed record`, **which is also the HTTP request**: `<Slice>Command : ICommand<Result>` / `ICommand<Result<<Slice>Response>>`, or `<Slice>Query : IQuery<Result<<Slice>Response>>`. Its small companion records follow it (`PlaceOrderLine`);
  2. the response, `<Slice>Response`, a record of primitives (enums sent as their names), when it returns data;
  3. the validator, `<Slice>Validator : AbstractValidator<<Slice>Command>`, when there's input to check;
  4. the handler, `internal sealed class <Slice>Handler`: only the mediator calls it;
  5. the endpoint, `public sealed class <Slice>Endpoint(IMediator mediator) : IEndpoint<<Slice>Command, Result<...>>`, which only sends the command: `mediator.SendAsync(command, cancellationToken)`.
- **Every handler returns a `Result`.** Expected failures are `Error`s from `<Aggregate>Errors`, never exceptions.
- **A command handler changes data through the aggregates**: it injects `IUnitOfWork`, gets repositories from it, each into a variable named after its interface, ending in `Repository` (`var orderRepository = unitOfWork.GetRepository<IOrderRepository>();`, never a call chained on `GetRepository<...>()`), changes the aggregate through its methods, returns their failure as is, and calls `unitOfWork.SaveChangesAsync` **exactly once**, at the end ([CancelOrder.cs](src/VerticalSlice.WebApi/Features/Orders/CancelOrder.cs)). It never injects `AppDbContext`.
- **A query handler reads `AppDbContext` directly** and never saves. It projects straight into its response with `Select` when the response's values are stored columns ([GetProduct.cs](src/VerticalSlice.WebApi/Features/Products/GetProduct.cs)); when they're computed by the domain, it loads the aggregate with `AsNoTracking()` and maps it in memory ([GetOrder.cs](src/VerticalSlice.WebApi/Features/Orders/GetOrder.cs)). It never uses a repository or the unit of work.
- Handlers read the time from the injected `TimeProvider`.
- `Configure` sets the verb and route, the group (`.InGroup<OrdersGroup>()`), `.Name(...)` (the slice's name), `.Summary(...)`, and `.ProducesProblem(...)` for each failure status it can return.
- Binding: GET and DELETE requests are read from the route and query string; POST, PUT and PATCH from the JSON body, **unless a member says otherwise**. A POST with only a route value needs `[FromRoute]`; a route value plus a body is `([FromRoute] Guid Id, [FromBody] XBody Body)` ([ChangeProductPrice.cs](src/VerticalSlice.WebApi/Features/Products/ChangeProductPrice.cs)).
- Validators check the request's shape (required, lengths, ranges, formats). Business rules stay in the domain, even when a validator repeats one.
- Routes: plural nouns, ids as `{id:guid}`, actions that aren't CRUD as sub-resources (`POST /v1/orders/{id}/cancel`).
- Handlers, endpoints and validators are found by assembly scanning: no registration needed.

### Events
- An event is a domain event: a record implementing `IEvent`, carrying ids and values, never entities, in its aggregate's folder: `Domain/<Aggregate>/<Event>Event.cs` ([OrderPlacedEvent.cs](src/VerticalSlice.WebApi/Domain/Orders/OrderPlacedEvent.cs)). It's named in the past tense, after what happened to the aggregate.
- It's published with `IPublisher.PublishAsync` **after** `SaveChangesAsync` ([PlaceOrder.cs](src/VerticalSlice.WebApi/Features/Orders/PlaceOrder.cs)), so no handler reacts to a change that wasn't stored.
- **Each reaction is a slice of its own**, without an endpoint: `Features/<Area>/<Reaction>.cs` with an `internal sealed class <Reaction>Handler : IEventHandler<TEvent>`, named after what it does ([SendOrderConfirmation.cs](src/VerticalSlice.WebApi/Features/Orders/SendOrderConfirmation.cs)). Adding a reaction is adding a file; the publishing slice doesn't change.
- An event's handlers run **one after another**, in an order not to rely on. An exception in one skips the handlers after it and fails the request, although the change is already saved: a reaction that isn't critical (email, notification) catches and logs its own failures. A reaction that must never be lost needs an outbox, which this template doesn't include.

### Domain
- **One folder per aggregate root** (`Domain/Orders/`), holding the root, its child entities, enums, `<Aggregate>Errors`, its events and its repository interface.
- A root extends `AggregateRoot<Guid>`; a child entity extends `Entity<Guid>` and has an `internal static Create` factory, so only its root creates it ([Order.cs](src/VerticalSlice.WebApi/Domain/Orders/Order.cs), [OrderLine.cs](src/VerticalSlice.WebApi/Domain/Orders/OrderLine.cs)).
- Properties have `private set`. Entities have a private parameterless constructor for EF Core and a private constructor for real creation.
- **State changes go through methods that return `Result` or `Result<T>`** (`Product.Create`, `Order.Place`, `Order.Cancel`). A broken rule returns an `Error`, never throws.
- Errors are defined once in `<Aggregate>Errors` ([OrderErrors.cs](src/VerticalSlice.WebApi/Domain/Orders/OrderErrors.cs)): `Error.Validation` (400), `Error.NotFound` (404), `Error.Conflict` (409), `Error.Failure` (500). Codes are `<Aggregate>.<Reason>`.
- **Aggregates point at each other by id**, never by navigation property (`OrderLine.ProductId`).
- The time comes in as a parameter (`DateTime placedAtUtc`); the domain never reads the clock.
- **One repository interface per root**, for the command slices: `I<Aggregate>Repository : IRepository<T, Guid>` (tracked). Declare only the queries commands need; `GetByIdAsync`, `AddAsync`, `Update` and `Remove` are inherited. There are no read repositories: query slices read `AppDbContext`.

### Infrastructure
- `AppDbContext` exposes a `DbSet` per aggregate root and applies every `IEntityTypeConfiguration` of the assembly.
- One configuration per entity in `Infrastructure/Persistence/Configurations/`, with **explicit table and column names** (snake_case), `ValueGeneratedNever()` on ids, computed properties `Ignore`d, and children mapped with a shadow foreign key and field access ([OrderConfiguration.cs](src/VerticalSlice.WebApi/Infrastructure/Persistence/Configurations/OrderConfiguration.cs)).
- Repositories live in `Infrastructure/Persistence/Repositories/`, are `internal sealed`, extend `EfCoreRepository<AppDbContext, T, Guid>` (use `Set`), and never call `SaveChangesAsync`. `AddRepositoriesFromAssemblyContaining<AppDbContext>()` registers them all as their interfaces.
- Services are registered in [InfrastructureExtensions.cs](src/VerticalSlice.WebApi/Infrastructure/InfrastructureExtensions.cs); the mediator, endpoints and validators in [Program.cs](src/VerticalSlice.WebApi/Program.cs).
- After a model change, add a migration (see Commands). Never edit a migration that has been applied elsewhere.

### Tests
- One project, `tests/VerticalSlice.UnitTests`, laid out like the app: `Domain/<Aggregate>/<Aggregate>Tests.cs` and `Features/<Area>/<Slice>HandlerTests.cs`, `<Slice>ValidatorTests.cs`.
- Test names describe the scenario: `<Scenario>_<ExpectedOutcome>` (`ProductInactive_ReturnsProductUnavailable`), with no library or framework names.
- Every test has `// Arrange`, `// Act`, `// Assert` comments (Arrange may be omitted when empty), and a one-line `<summary>`.
- NSubstitute only. Build domain fixtures through their real factories (`Product.Create(...)`, `Order.Place(...)`).
- **Domain**: each rule's success and failure.
- **Command handlers**: one test per outcome. Substitute the repositories and hand them out with [UnitOfWorkFactory](tests/VerticalSlice.UnitTests/Support/UnitOfWorkFactory.cs); assert `SaveChangesAsync` was received once on success and not at all on failure. Use [Clock](tests/VerticalSlice.UnitTests/Support/Clock.cs) for the time. The handlers are internal; the Web API grants the test project access (`InternalsVisibleTo`).
- **Validators**: `TestValidate` from `Arcanic.FluentValidation.Testing`.
- **Query handlers** read the database, so they're for integration tests, which this template doesn't include. Endpoints only forward to the mediator and aren't unit tested.

## Recipes

Each recipe names the files to create and the existing file to copy.

### Add a command slice (a use case that changes state)
1. `src/VerticalSlice.WebApi/Features/<Area>/<Verb><Noun>.cs`: copy the closest example:
   - JSON body, returns an id: [CreateProduct.cs](src/VerticalSlice.WebApi/Features/Products/CreateProduct.cs)
   - POST action on a resource, returns nothing: [CancelOrder.cs](src/VerticalSlice.WebApi/Features/Orders/CancelOrder.cs)
   - Route value plus body: [ChangeProductPrice.cs](src/VerticalSlice.WebApi/Features/Products/ChangeProductPrice.cs)
   - Nested collection with per-item validation, publishes an event: [PlaceOrder.cs](src/VerticalSlice.WebApi/Features/Orders/PlaceOrder.cs)
2. If the rule is new, add the method to the aggregate (returning `Result`) and its error to `<Aggregate>Errors`. If the handler needs a new lookup, declare it on `I<Aggregate>Repository` and implement it in `<Aggregate>Repository`.
3. Add a request to [VerticalSlice.WebApi.http](src/VerticalSlice.WebApi/VerticalSlice.WebApi.http) and the tests: [CancelOrderHandlerTests.cs](tests/VerticalSlice.UnitTests/Features/Orders/CancelOrderHandlerTests.cs), and [PlaceOrderValidatorTests.cs](tests/VerticalSlice.UnitTests/Features/Orders/PlaceOrderValidatorTests.cs) if it has a validator.

### Add a query slice
1. `src/VerticalSlice.WebApi/Features/<Area>/<Verb><Noun>.cs`: copy [GetProduct.cs](src/VerticalSlice.WebApi/Features/Products/GetProduct.cs) (route value, projected in SQL), [SearchProducts.cs](src/VerticalSlice.WebApi/Features/Products/SearchProducts.cs) (query string, a page, with a validator) or [GetOrder.cs](src/VerticalSlice.WebApi/Features/Orders/GetOrder.cs) (an aggregate with children and computed values).
2. Read `AppDbContext` in the handler. Nothing else to add: no repository method, no DTO elsewhere.
3. Add a request to the `.http` file.

### Add an event and its reactions
1. `Domain/<Aggregate>/<Event>Event.cs`, next to its aggregate: copy [OrderPlacedEvent.cs](src/VerticalSlice.WebApi/Domain/Orders/OrderPlacedEvent.cs).
2. Publish it from the command handler with an injected `IPublisher`, after `SaveChangesAsync`, and assert it in the handler's tests ([PlaceOrderHandlerTests.cs](tests/VerticalSlice.UnitTests/Features/Orders/PlaceOrderHandlerTests.cs)).
3. Each reaction: `Features/<Area>/<Reaction>.cs`, copying [SendOrderConfirmation.cs](src/VerticalSlice.WebApi/Features/Orders/SendOrderConfirmation.cs), with its tests: copy [SendOrderConfirmationHandlerTests.cs](tests/VerticalSlice.UnitTests/Features/Orders/SendOrderConfirmationHandlerTests.cs).

### Add a feature area (a new aggregate)
1. **Domain**: `Domain/<Aggregates>/` with the root (copy [Product.cs](src/VerticalSlice.WebApi/Domain/Products/Product.cs), or [Order.cs](src/VerticalSlice.WebApi/Domain/Orders/Order.cs) for one with children), `<Aggregate>Errors.cs` and `I<Aggregate>Repository.cs`.
2. **Infrastructure**: a `DbSet` in [AppDbContext.cs](src/VerticalSlice.WebApi/Infrastructure/Persistence/AppDbContext.cs); `Infrastructure/Persistence/Configurations/<Entity>Configuration.cs` per entity; `Infrastructure/Persistence/Repositories/<Aggregate>Repository.cs`; then add a migration.
3. **Features**: `Features/<Aggregates>/<Aggregates>Group.cs` (copy [ProductsGroup.cs](src/VerticalSlice.WebApi/Features/Products/ProductsGroup.cs)) and the slices (recipes above).
4. **Tests**: `tests/VerticalSlice.UnitTests/Domain/<Aggregates>/<Aggregate>Tests.cs` and the slices' tests.

### Add a pipeline behavior
1. `Common/Behaviors/<Name>Behavior.cs`: copy [LoggingBehavior.cs](src/VerticalSlice.WebApi/Common/Behaviors/LoggingBehavior.cs). Use `IPipelineBehavior<TMessage, TResponse>` for every message, or `ICommandPipelineBehavior` / `IQueryPipelineBehavior` to target one kind.
2. Register it in [Program.cs](src/VerticalSlice.WebApi/Program.cs) (`AddPipelineBehavior`, `AddCommandPipelineBehavior`, ...). Behaviors run in registration order.

### Add an external service (email, storage, HTTP API)
1. The interface in `Common/<Concern>/I<Service>.cs`: copy [IEmailSender.cs](src/VerticalSlice.WebApi/Common/Email/IEmailSender.cs).
2. The implementation in `Infrastructure/<Concern>/<Service>.cs`, `internal sealed`, registered in [InfrastructureExtensions.cs](src/VerticalSlice.WebApi/Infrastructure/InfrastructureExtensions.cs): copy [LoggingEmailSender.cs](src/VerticalSlice.WebApi/Infrastructure/Email/LoggingEmailSender.cs).
3. Handlers inject the interface; tests substitute it.

## Things to avoid

- A slice using another slice's types, or a "shared" folder of DTOs between slices.
- Throwing exceptions for expected failures (not found, conflict, invalid state): return an `Error`.
- Changing data in a query handler, or reading `AppDbContext` to change data in a command handler: commands go through the aggregates.
- Returning entities from handlers or endpoints.
- Calling `SaveChangesAsync` from a repository, or more than once in a handler.
- Logic in endpoints: they only send the command or query.
- Business rules in validators, endpoints or repositories.
- Navigation properties between aggregates.
- `DateTime.UtcNow` in the domain or handlers: inject `TimeProvider` and pass the time to the domain.
- Registering handlers, endpoints, validators or repositories one by one: they're scanned.
