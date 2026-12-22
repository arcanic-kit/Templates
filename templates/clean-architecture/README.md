<p align="center">
  <img src="https://raw.githubusercontent.com/arcanic-kit/Templates/main/assets/images/logo.png" alt="Arcanic Kit logo" width="140" />
</p>

<h1 align="center">Clean Architecture template</h1>

<p align="center">
  ✨ A complete ASP.NET Core Web API in the Clean Architecture style —<br />
  built with every <a href="https://github.com/arcanic-kit">Arcanic Kit</a> library, ready to read or to copy.
</p>

<p align="center">
  <a href="https://dotnet.microsoft.com"><img src="https://img.shields.io/badge/.NET-11-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 11" /></a>
  <a href="https://aspire.dev"><img src="https://img.shields.io/badge/Aspire-17-8258E0?style=for-the-badge&logo=dotnet&logoColor=white" alt="Aspire 17" /></a>
  <a href="https://sqlite.org"><img src="https://img.shields.io/badge/SQLite-no%20Docker-9B45D6?style=for-the-badge&logo=sqlite&logoColor=white" alt="SQLite, no Docker" /></a>
  <a href="https://github.com/arcanic-kit/Templates/blob/main/LICENSE"><img src="https://img.shields.io/badge/License-MIT-B026B5?style=for-the-badge" alt="MIT license" /></a>
</p>

A small online shop with two aggregates, **Products** and **Orders**, written as a real application would be: CQRS use cases, REPR endpoints, the Result pattern, repositories with a unit of work, validation, OpenTelemetry and .NET Aspire.

> ⚖️ The [Vertical Slice](../vertical-slice) and [Modular Monolith](../modular-monolith) templates implement the same API: see the [pros and cons](#pros-and-cons) below, and the [comparison of the three](../../README.md#which-template).

## 🌟 What it shows

| Concern | How | Library |
|---|---|---|
| 🧱 Endpoints | One class per endpoint (REPR: Request, Endpoint, Response), grouped and versioned (`/v1`) | [Arcanic.Endpoints](https://github.com/arcanic-kit/Endpoints) |
| 🛡️ Validation | One validator per request, run before the endpoint (400 when invalid) | [Arcanic.FluentValidation](https://github.com/arcanic-kit/FluentValidation) |
| 🧭 Use cases | Commands, queries and events with their handlers; a logging pipeline behavior | [Arcanic.Mediator](https://github.com/arcanic-kit/Mediator) |
| ✅ Errors | Expected failures are `Result` errors, never exceptions; their type sets the HTTP status | [Arcanic.Result](https://github.com/arcanic-kit/Result) |
| 🧾 Persistence | Aggregate roots with a tracked write side and an untracked read side; one `SaveChangesAsync` per command | [Arcanic.Repository](https://github.com/arcanic-kit/Repository) |
| 🗄️ Database | EF Core on SQLite, with migrations | EF Core |
| 🔭 Observability | Traces, metrics and logs over OTLP, shown in the Aspire dashboard | OpenTelemetry, .NET Aspire |
| 🧪 Tests | Unit tests for the domain, the handlers, the endpoints and the validators | xunit.v3, NSubstitute |

## 🚀 Run it

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download). Docker is **not** needed: the database is a SQLite file.

```bash
# With the Aspire dashboard (traces, metrics, logs):
dotnet run --project aspire/CleanArchitecture.AppHost

# Or the Web API alone, at http://localhost:5180 (Scalar UI at /scalar):
dotnet run --project src/CleanArchitecture.WebApi

# The tests:
dotnet test
```

### 💻 In VS Code

Open **this folder** (`templates/clean-architecture`) as the workspace; VS Code suggests the extensions to install (C#, C# Dev Kit, REST Client). Then in *Run and Debug* (F5):

| Configuration | Starts | Needs |
|---|---|---|
| **AppHost (Aspire dashboard)** | The Aspire dashboard and the Web API, under the debugger | C# Dev Kit |
| **WebApi** | The Web API alone at http://localhost:5180, opening the Scalar UI | C# |

*Terminal → Run Task* has `build`, `test`, `watch WebApi` (hot reload) and `ef: add migration`.

The database (`app.db`, next to the Web API) is created on the first run by applying the migrations. Then send the requests of [CleanArchitecture.WebApi.http](src/CleanArchitecture.WebApi/CleanArchitecture.WebApi.http) in order: create products, place an order, cancel it, and see each kind of error.

## 🔄 How a request flows

```
POST /v1/orders
  │
  ├─ PlaceOrderRequestValidator          WebApi          400 if the request is malformed
  ├─ PlaceOrderEndpoint                  WebApi          request → PlaceOrderCommand
  │    └─ IMediator.SendAsync
  │         ├─ LoggingBehavior           Application     cross-cutting concerns
  │         └─ PlaceOrderCommandHandler  Application     the use case
  │              ├─ IProductReadRepository.GetByIdsAsync      (untracked read)
  │              ├─ Order.Place(...)     Domain          business rules → Result
  │              ├─ IOrderRepository.AddAsync                 (staged)
  │              ├─ IUnitOfWork.SaveChangesAsync              (one transaction)
  │              └─ IPublisher.PublishAsync(OrderPlacedEvent)
  │                   ├─ LogOrderPlacedHandler
  │                   └─ SendConfirmationEmailHandler → IEmailSender (Infrastructure)
  │
  └─ Result<PlaceOrderResponse> → ApiResponse envelope, with the status of the error type if it failed
```

Every response uses the same envelope:

```json
{ "isSuccess": true, "message": "Request processed successfully.", "data": { "id": "…" }, "errors": null, "timestamp": "…" }
{ "isSuccess": false, "message": "Conflict", "data": null, "errors": [ "Order … is already cancelled." ], "timestamp": "…" }
```

| `ErrorType` | Status |
|---|---|
| `Validation` | 400 |
| `NotFound` | 404 |
| `Conflict` | 409 |
| `Failure` | 500 |

## 📂 Project layout

```
src/
  CleanArchitecture.Domain/            Entities, rules, repository interfaces. No project references.
    Products/                          Product (aggregate root), ProductErrors, IProductRepository, IProductReadRepository
    Orders/                            Order (root), OrderLine (entity), OrderStatus, OrderErrors, repositories
  CleanArchitecture.Application/       Use cases. References Domain.
    UseCases/<Aggregate>/<Action>/     One folder per command or query, with its handler
    Events/<Aggregate>/<Event>/        An event and every handler that reacts to it
    Common/Email/                      IEmailSender, implemented by Infrastructure
    Common/Behaviors/                  Pipeline behaviors
  CleanArchitecture.Infrastructure/    EF Core, the repositories, migrations. References Application.
    Persistence/Configurations/        One IEntityTypeConfiguration per entity
    Persistence/Repositories/<Aggregate>/
    Persistence/Migrations/
    Email/                             LoggingEmailSender (writes emails to the log)
  CleanArchitecture.WebApi/            Composition root and endpoints. References Application and Infrastructure.
    Endpoints/V1/<Aggregate>/<Action>/ Endpoint, Request, RequestValidator, Response
.vscode/                               Launch configurations, tasks and recommended extensions for VS Code
aspire/
  CleanArchitecture.AppHost/           Starts the Web API with the Aspire dashboard
  CleanArchitecture.ServiceDefaults/   OpenTelemetry, health checks, resilient HTTP clients
tests/
  CleanArchitecture.<Layer>.UnitTests/ One test project per layer, laid out like the layer
```

➡️ Dependencies only point inward: **Domain ← Application ← Infrastructure ← WebApi**.

> 🤖 The conventions (what goes where, naming, how to add an aggregate, a use case or an endpoint) are in [AGENTS.md](AGENTS.md). Opened in Claude Code, the folder offers the [Arcanic Kit plugin](https://arcanic-kit.com/docs/claude-code) (`.claude/settings.json`), which follows these conventions.

<a id="pros-and-cons"></a>

## ⚖️ Pros and cons

✅ **Pros**

- 🛡️ **The business rules depend on nothing technical**: Domain and Application don't reference EF Core or ASP.NET Core, and the compiler refuses a dependency that points the wrong way.
- 🧪 **Easy to test in isolation**: the aggregates are tested without any mock, and the handlers with substituted repositories, without a database or an HTTP server.
- 🔁 **Replaceable infrastructure**: another database, email provider or framework version changes Infrastructure (or WebApi) only.
- 🧭 **A layout most .NET developers know**: newcomers know where an entity, a use case or an endpoint goes.
- 📖 **Explicit intent**: write repositories for the aggregates, read repositories for queries, and one use case per command or query.

⚠️ **Cons**

- 📚 **A use case is spread out**: about seven files in four projects (endpoint, request, validator, response, command, handler, DTO), so a small change touches several places.
- 🔄 **Mapping between layers**: request to command, entity to DTO, DTO to response, much of it boilerplate.
- 🧱 **EF Core behind abstractions**: a new kind of query, or a projection, needs a repository method rather than a LINQ query in the handler.
- 🗂️ **Organized by technical concern**: the code of one feature is far apart, and the folders say little about what the application does.
- 🐘 **Heavy for simple APIs**: when most endpoints are CRUD with few rules, the layers cost more than they protect.

➡️ For less ceremony, see [Vertical Slice](../vertical-slice); for a system split by business area, [Modular Monolith](../modular-monolith).

## 📋 Start your own project from it

1. Copy this folder. It is self-contained: its own `global.json`, `Directory.Build.props`, `Directory.Packages.props` and `.editorconfig`.
2. Rename `CleanArchitecture` to your project's name in folder names, file names and file contents.
3. Replace `Products` and `Orders` with your own aggregates, following the recipes in [AGENTS.md](AGENTS.md).
4. Delete `Persistence/Migrations/` and create your first migration (`dotnet tool restore`, then `dotnet ef migrations add Initial --project src/<Name>.Infrastructure --output-dir Persistence/Migrations`).

## 🧭 Next steps

Left out to keep the template focused:

- 🔐 **Authentication and authorization**: add JWT bearer authentication in `Program.cs` and a fallback policy; Arcanic.Endpoints groups and endpoints take `.RequireAuthorization(...)` / `.AllowAnonymous()`, and an endpoint injects `IEndpointContext` to read the current user.
- 🗄️ **Another database**: replace `UseSqlite` in `InfrastructureExtensions` (for example Npgsql for PostgreSQL, with an Aspire resource in the AppHost) and recreate the migrations.
- 🚢 **Migrations in production**: apply them as a deployment step (a migration bundle or a SQL script) rather than at startup.
- 🧪 **Integration tests**: repositories against a real database (Testcontainers), and the API over HTTP (`WebApplicationFactory`).
- 📧 **A real email provider**: replace `LoggingEmailSender` with an `IEmailSender` on SMTP or your provider's API, registered in `InfrastructureExtensions`.
- 📬 **Reliable events**: event handlers run in the request, after the save. For reactions that must never be lost, store the events in the same transaction (an outbox) and handle them in a background worker.
