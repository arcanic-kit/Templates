<p align="center">
  <img src="https://raw.githubusercontent.com/arcanic-kit/Templates/main/assets/images/logo.png" alt="Arcanic Kit logo" width="140" />
</p>

<h1 align="center">Vertical Slice template</h1>

<p align="center">
  ✨ A complete ASP.NET Core Web API organized by feature, one file per use case —<br />
  built with every <a href="https://github.com/arcanic-kit">Arcanic Kit</a> library, ready to read or to copy.
</p>

<p align="center">
  <a href="https://dotnet.microsoft.com"><img src="https://img.shields.io/badge/.NET-11-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 11" /></a>
  <a href="https://aspire.dev"><img src="https://img.shields.io/badge/Aspire-17-8258E0?style=for-the-badge&logo=dotnet&logoColor=white" alt="Aspire 17" /></a>
  <a href="https://sqlite.org"><img src="https://img.shields.io/badge/SQLite-no%20Docker-9B45D6?style=for-the-badge&logo=sqlite&logoColor=white" alt="SQLite, no Docker" /></a>
  <a href="https://github.com/arcanic-kit/Templates/blob/main/LICENSE"><img src="https://img.shields.io/badge/License-MIT-B026B5?style=for-the-badge" alt="MIT license" /></a>
</p>

The same small online shop as the [Clean Architecture template](../clean-architecture), **Products** and **Orders**, built the other way round: instead of spreading a use case over four projects, each one is a **slice**, a single file that holds everything it needs, from its HTTP endpoint to its data access. Changing a feature means changing one file.

## 🌟 What it shows

| Concern | How | Library |
|---|---|---|
| 🍰 Slices | One file per use case: its command or query (also the HTTP request), validator, handler, response and endpoint | All of them |
| 🧱 Endpoints | One class per endpoint (REPR), grouped per feature area and versioned (`/v1`) | [Arcanic.Endpoints](https://github.com/arcanic-kit/Endpoints) |
| 🛡️ Validation | One validator per command or query, run before the endpoint (400 when invalid) | [Arcanic.FluentValidation](https://github.com/arcanic-kit/FluentValidation) |
| 🧭 Use cases | Commands, queries and events with their handlers; a logging pipeline behavior around every slice | [Arcanic.Mediator](https://github.com/arcanic-kit/Mediator) |
| ✅ Errors | Expected failures are `Result` errors, never exceptions; their type sets the HTTP status | [Arcanic.Result](https://github.com/arcanic-kit/Result) |
| ✍️ Writes | Commands change data through the aggregates and their rules, saved by one `SaveChangesAsync` | [Arcanic.Repository](https://github.com/arcanic-kit/Repository) |
| 🔍 Reads | Queries read the `DbContext` directly and project straight into their response | EF Core |
| 🗄️ Database | EF Core on SQLite, with migrations | EF Core |
| 🔭 Observability | Traces, metrics and logs over OTLP, shown in the Aspire dashboard | OpenTelemetry, .NET Aspire |
| 🧪 Tests | Unit tests for the domain, the command handlers, the event handler and the validators | xunit.v3, NSubstitute |

## 🚀 Run it

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download). Docker is **not** needed: the database is a SQLite file.

```bash
# With the Aspire dashboard (traces, metrics, logs):
dotnet run --project aspire/VerticalSlice.AppHost

# Or the Web API alone, at http://localhost:5190 (Scalar UI at /scalar):
dotnet run --project src/VerticalSlice.WebApi

# The tests:
dotnet test
```

### 💻 In VS Code

Open **this folder** (`templates/vertical-slice`) as the workspace; VS Code suggests the extensions to install (C#, C# Dev Kit, REST Client). Then in *Run and Debug* (F5):

| Configuration | Starts | Needs |
|---|---|---|
| **AppHost (Aspire dashboard)** | The Aspire dashboard and the Web API, under the debugger | C# Dev Kit |
| **WebApi** | The Web API alone at http://localhost:5190, opening the Scalar UI | C# |

*Terminal → Run Task* has `build`, `test`, `watch WebApi` (hot reload) and `ef: add migration`.

The database (`app.db`, next to the Web API) is created on the first run by applying the migrations. Then send the requests of [VerticalSlice.WebApi.http](src/VerticalSlice.WebApi/VerticalSlice.WebApi.http) in order: create products, place an order, cancel it, and see each kind of error.

## 🔄 How a request flows

Everything below the validator is in one file, [Features/Orders/PlaceOrder.cs](src/VerticalSlice.WebApi/Features/Orders/PlaceOrder.cs):

```
POST /v1/orders
  │
  ├─ PlaceOrderValidator                  validates PlaceOrderCommand, 400 if it's malformed
  ├─ PlaceOrderEndpoint                   sends the command, as received
  │    └─ IMediator.SendAsync
  │         ├─ LoggingBehavior            Common/Behaviors, around every slice
  │         └─ PlaceOrderHandler          the use case
  │              ├─ IProductRepository.GetByIdsAsync
  │              ├─ Order.Place(...)      Domain: business rules → Result
  │              ├─ IOrderRepository.AddAsync                 (staged)
  │              ├─ IUnitOfWork.SaveChangesAsync              (one transaction)
  │              └─ IPublisher.PublishAsync(OrderPlacedEvent)     Domain: a domain event
  │                   └─ SendOrderConfirmationHandler         a slice of its own: SendOrderConfirmation.cs
  │
  └─ Result<PlaceOrderResponse> → ApiResponse envelope, with the status of the error type if it failed
```

A query is shorter: its handler reads `AppDbContext` and projects into the response, with no aggregate, repository or unit of work ([Features/Products/GetProduct.cs](src/VerticalSlice.WebApi/Features/Products/GetProduct.cs)).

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
src/VerticalSlice.WebApi/              The whole application, organized by feature
  Features/
    Products/                          ProductsGroup, CreateProduct, GetProduct, SearchProducts,
                                       ChangeProductPrice, DeactivateProduct
    Orders/                            OrdersGroup, PlaceOrder, GetOrder, CancelOrder,
                                       SendOrderConfirmation
  Domain/
    Products/                          Product (aggregate root), ProductErrors, IProductRepository
    Orders/                            Order (root), OrderLine (entity), OrderStatus, OrderErrors, OrderPlacedEvent,
                                       IOrderRepository
  Infrastructure/
    Persistence/                       AppDbContext, Configurations/, Repositories/, Migrations/
    Email/                             LoggingEmailSender (writes emails to the log)
  Common/
    Endpoints/                         ApiV1Group (/v1)
    Behaviors/                         Pipeline behaviors
    Email/                             IEmailSender
  Program.cs                           The composition root
.vscode/                               Launch configurations, tasks and recommended extensions for VS Code
aspire/
  VerticalSlice.AppHost/               Starts the Web API with the Aspire dashboard
  VerticalSlice.ServiceDefaults/       OpenTelemetry, health checks, resilient HTTP clients
tests/
  VerticalSlice.UnitTests/             Laid out like the app: Domain/ and Features/<Area>/
```

➡️ Slices never use each other. What several slices share lives in `Domain/` or `Common/`.

> 🤖 The conventions (what goes in a slice, how commands and queries differ, how to add a slice, an event or a feature area) are in [AGENTS.md](AGENTS.md). Opened in Claude Code, the folder offers the [Arcanic Kit plugins](https://arcanic-kit.com/docs/claude-code) (`.claude/settings.json`), which follow these conventions.

<a id="pros-and-cons"></a>

## ⚖️ Pros and cons

✅ **Pros**

- 🎯 **A feature is in one place**: one file from the endpoint to the data access, so a change is one diff to write and to review, and features rarely conflict with each other.
- 🪶 **Little ceremony**: one project, no mapping layers, no repository for reads. Queries project the `DbContext` straight into the response, which is also the fastest way to read.
- 🧩 **Each slice picks what it needs**: a query stays a simple LINQ query; a command with business rules goes through an aggregate.
- 🔍 **Easy to find and to delete**: the folders name the features (`Features/Products/CreateProduct.cs`), and removing a feature means removing a file.
- 🚀 **Quick to start**: the least code to read of the three templates.

⚠️ **Cons**

- 🧱 **Boundaries are conventions only**: everything is in one project, so nothing stops a slice from calling another slice, or the domain from using EF Core. Code review keeps the rules.
- ♻️ **Some duplication**: similar queries or mappings repeat across slices. It is deliberate (slices stay independent), but it needs watching.
- 🧠 **Logic can drift into handlers**: rules belong in the aggregates; with everything in reach, it's easy to write them in the handler instead.
- 🗄️ **Reads are tied to EF Core**: query handlers use the `DbContext` directly, so changing the data access means changing every query slice.
- 📈 **One project at scale**: past a few dozen features or several teams, one project gets hard to navigate and gives no way to keep business areas apart.

➡️ Growing past one team or one business area? The [Modular Monolith template](../modular-monolith) splits the same API into modules, each organized in slices like this one. For a domain kept independent of its frameworks, see [Clean Architecture](../clean-architecture). The three are [compared side by side](../../README.md#which-template).

## 📋 Start your own project from it

1. Copy this folder. It is self-contained: its own `global.json`, `Directory.Build.props`, `Directory.Packages.props` and `.editorconfig`.
2. Rename `VerticalSlice` to your project's name in folder names, file names and file contents.
3. Replace `Products` and `Orders` with your own feature areas, following the recipes in [AGENTS.md](AGENTS.md).
4. Delete `Infrastructure/Persistence/Migrations/` and create your first migration (`dotnet tool restore`, then `dotnet ef migrations add Initial --project src/<Name>.WebApi --output-dir Infrastructure/Persistence/Migrations`).

## 🧭 Next steps

Left out to keep the template focused:

- 🔐 **Authentication and authorization**: add JWT bearer authentication in `Program.cs` and a fallback policy; Arcanic.Endpoints groups and endpoints take `.RequireAuthorization(...)` / `.AllowAnonymous()`, and an endpoint injects `IEndpointContext` to read the current user.
- 🗄️ **Another database**: replace `UseSqlite` in `InfrastructureExtensions` (for example Npgsql for PostgreSQL, with an Aspire resource in the AppHost) and recreate the migrations.
- 🚢 **Migrations in production**: apply them as a deployment step (a migration bundle or a SQL script) rather than at startup.
- 🧪 **Integration tests**: the query slices against a real database (Testcontainers), and the API over HTTP (`WebApplicationFactory`).
- 📧 **A real email provider**: replace `LoggingEmailSender` with an `IEmailSender` on SMTP or your provider's API, registered in `InfrastructureExtensions`.
- 📬 **Reliable events**: event handlers run in the request, after the save. For reactions that must never be lost, store the events in the same transaction (an outbox) and handle them in a background worker.
