<p align="center">
  <img src="https://raw.githubusercontent.com/arcanic-kit/Templates/main/assets/images/logo.png" alt="Arcanic Kit logo" width="140" />
</p>

<h1 align="center">Modular Monolith template</h1>

<p align="center">
  ✨ One deployable ASP.NET Core API made of independent business modules —<br />
  each with its own code and tables, talking only through public contracts, built with every <a href="https://github.com/arcanic-kit">Arcanic Kit</a> library.
</p>

<p align="center">
  <a href="https://dotnet.microsoft.com"><img src="https://img.shields.io/badge/.NET-11-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 11" /></a>
  <a href="https://aspire.dev"><img src="https://img.shields.io/badge/Aspire-17-8258E0?style=for-the-badge&logo=dotnet&logoColor=white" alt="Aspire 17" /></a>
  <a href="https://sqlite.org"><img src="https://img.shields.io/badge/SQLite-no%20Docker-9B45D6?style=for-the-badge&logo=sqlite&logoColor=white" alt="SQLite, no Docker" /></a>
  <a href="https://github.com/arcanic-kit/Templates/blob/main/LICENSE"><img src="https://img.shields.io/badge/License-MIT-B026B5?style=for-the-badge" alt="MIT license" /></a>
</p>

The same online shop as the [Clean Architecture](../clean-architecture) and [Vertical Slice](../vertical-slice) templates, split into three modules:

- 🏷️ **Catalog** owns the products;
- 🛒 **Ordering** owns the orders, and asks Catalog about products through its contract;
- 📧 **Notifications** emails the customer when Ordering announces a placed order.

They run in one process and share one database, but no module can reach another's code or tables. A module can later be moved out to a service of its own, because everything it depends on is already a contract.

## 🌟 What it shows

| Concern | How | Library |
|---|---|---|
| 🧩 Modules | One project per module, `internal` except its entry point; a `.Contracts` project for what others may use | |
| 🔗 Module to module, synchronous | A query declared in the answering module's contract, sent through the mediator: an in-process call, no HTTP | [Arcanic.Mediator](https://github.com/arcanic-kit/Mediator) |
| 📣 Module to module, events | An integration event in the publisher's contract, handled by any module, after the save | [Arcanic.Mediator](https://github.com/arcanic-kit/Mediator) |
| 🚧 Boundaries | Architecture tests check what each module references and exposes | xunit.v3 |
| 🍰 Inside a module | Vertical slices: one file per use case, from its endpoint to its data access | All of them |
| 🧱 Endpoints | One class per endpoint (REPR), grouped per module and versioned (`/v1`) | [Arcanic.Endpoints](https://github.com/arcanic-kit/Endpoints) |
| 🛡️ Validation | One validator per command or query, run before the endpoint (400 when invalid) | [Arcanic.FluentValidation](https://github.com/arcanic-kit/FluentValidation) |
| ✅ Errors | Expected failures are `Result` errors, never exceptions; their type sets the HTTP status | [Arcanic.Result](https://github.com/arcanic-kit/Result) |
| 🗄️ Data | One database and unit of work; each module adds its own tables (`catalog_*`, `ordering_*`) to the shared `DbContext` | [Arcanic.Repository](https://github.com/arcanic-kit/Repository), EF Core on SQLite |
| 🔭 Observability | Traces, metrics and logs over OTLP, shown in the Aspire dashboard: a request traces across modules | OpenTelemetry, .NET Aspire |
| 🧪 Tests | One unit test project per module, plus the architecture tests | xunit.v3, NSubstitute |

## 🚀 Run it

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download). Docker is **not** needed: the database is a SQLite file.

```bash
# With the Aspire dashboard (traces, metrics, logs):
dotnet run --project aspire/ModularMonolith.AppHost

# Or the Web API alone, at http://localhost:5200 (Scalar UI at /scalar):
dotnet run --project src/ModularMonolith.WebApi

# The tests, the architecture tests included:
dotnet test
```

### 💻 In VS Code

Open **this folder** (`templates/modular-monolith`) as the workspace; VS Code suggests the extensions to install (C#, C# Dev Kit, REST Client). Then in *Run and Debug* (F5):

| Configuration | Starts | Needs |
|---|---|---|
| **AppHost (Aspire dashboard)** | The Aspire dashboard and the Web API, under the debugger | C# Dev Kit |
| **WebApi** | The Web API alone at http://localhost:5200, opening the Scalar UI | C# |

*Terminal → Run Task* has `build`, `test`, `watch WebApi` (hot reload) and `ef: add migration`.

The database (`app.db`, next to the Web API) is created on the first run by applying the migrations. Then send the requests of [ModularMonolith.WebApi.http](src/ModularMonolith.WebApi/ModularMonolith.WebApi.http) in order: create products, place an order, cancel it, and see each kind of error.

## 🔄 How a request flows

Placing an order crosses all three modules, and only through their contracts:

```
POST /v1/orders
  │
  ├─ PlaceOrderValidator                              Ordering   400 if the request is malformed
  ├─ PlaceOrderEndpoint                               Ordering   sends the command
  │    └─ IMediator.SendAsync(PlaceOrderCommand)
  │         ├─ LoggingBehavior                        Shared     around every module's messages
  │         └─ PlaceOrderHandler                      Ordering
  │              ├─ IMediator.SendAsync(GetProductSummariesQuery)        Catalog.Contracts
  │              │    └─ GetProductSummariesHandler   Catalog    reads catalog_products
  │              ├─ Order.Place(...)                  Ordering   business rules → Result
  │              ├─ IOrderRepository.AddAsync + IUnitOfWork.SaveChangesAsync   ordering_* tables
  │              └─ IPublisher.PublishAsync(OrderPlacedIntegrationEvent)        Ordering.Contracts
  │                   └─ SendOrderConfirmationHandler Notifications  → IEmailSender
  │
  └─ Result<PlaceOrderResponse> → ApiResponse envelope, with the status of the error type if it failed
```

Every response uses the same envelope:

```json
{ "isSuccess": true, "message": "Request processed successfully.", "data": { "id": "…" }, "errors": null, "timestamp": "…" }
{ "isSuccess": false, "message": "NotFound", "data": null, "errors": [ "Product … was not found." ], "timestamp": "…" }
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
  ModularMonolith.Shared/                    Building blocks only: ApiV1Group, LoggingBehavior, AppDbContext and its Migrations/, IModuleModel
  ModularMonolith.WebApi/                    The host: Program.cs adds the modules
  Modules/
    Catalog/
      ModularMonolith.Catalog/               CatalogModule (entry point), Domain/, Features/Products/, Infrastructure/
      ModularMonolith.Catalog.Contracts/     GetProductSummariesQuery, ProductSummary
    Ordering/
      ModularMonolith.Ordering/              OrderingModule, Domain/, Features/Orders/, Infrastructure/
      ModularMonolith.Ordering.Contracts/    OrderPlacedIntegrationEvent
    Notifications/
      ModularMonolith.Notifications/         NotificationsModule, Features/Orders/SendOrderConfirmation, Email/
.vscode/                                     Launch configurations, tasks and recommended extensions for VS Code
aspire/
  ModularMonolith.AppHost/                   Starts the Web API with the Aspire dashboard
  ModularMonolith.ServiceDefaults/           OpenTelemetry, health checks, resilient HTTP clients
tests/
  ModularMonolith.<Module>.UnitTests/        One per module
  ModularMonolith.ArchitectureTests/         The module boundaries
```

➡️ A module references Shared and other modules' **contracts**, never another module. Contracts reference nothing of the solution.

> 🤖 The conventions (what a module may reference, how modules talk, how to add a slice, a contract or a module) are in [AGENTS.md](AGENTS.md). Opened in Claude Code, the folder offers the [Arcanic Kit plugin](https://arcanic-kit.com/docs/claude-code) (`.claude/settings.json`), which follows these conventions.

### 🗄️ One database, owned table by table

Arcanic.Repository has one unit of work per application, so the modules share one `AppDbContext`. It has no tables of its own: each module registers an `IModuleModel` that maps its entities to tables carrying its prefix, and reads them with `Set<TEntity>()`. A module can't query another module's tables because it can't name their entity types, and no foreign key crosses modules (an order line keeps the product's id, name and price). The migrations live next to `AppDbContext` in Shared, one history for the whole database; `dotnet ef` builds them through the host, the one project that adds every module.

<a id="pros-and-cons"></a>

## ⚖️ Pros and cons

✅ **Pros**

- 🚧 **Boundaries the build enforces**: a module can't reference another module, its types are `internal`, and the architecture tests fail when a rule is broken.
- 👥 **Independent business areas**: a team can own a module and change its insides freely, as long as its contracts hold.
- 📦 **One deployment, one process**: module-to-module calls are in-process method calls, so there's no network latency, no distributed transaction, and one trace and one debugger session for a whole request. Much cheaper to run than microservices.
- 🚀 **A way out**: everything a module offers is already a contract, so a module can later become a service of its own.
- 🍰 **Simple inside**: each module is organized in vertical slices, with the same low ceremony as the [Vertical Slice template](../vertical-slice).

⚠️ **Cons**

- 🔌 **The most wiring**: a project per module plus its contracts, a registration and an assembly entry in the host, and tests that know every module.
- 🔗 **Crossing a boundary costs more**: data from another module comes through a contract query, never a join, and some of it is copied (an order line keeps the product's name and price).
- ✏️ **Boundaries are hard to draw, and costly to move**: split the domain the wrong way and every feature crosses modules; merging or splitting modules later touches contracts, tables and tests.
- 🗄️ **Isolated in code, not in the database**: the modules share one database, one unit of work and one migration history (a limit of Arcanic.Repository), and they can't be deployed or scaled one by one.
- 📬 **Events in the request**: an integration event is handled in-process after the save, so a failing handler doesn't undo the order, and an event can be lost if the process stops. An outbox fixes that (see Next steps).
- 🐘 **Heavy for a small API**: with one team and one business area, the boundaries cost more than they protect.

➡️ For one team and one business area, see [Vertical Slice](../vertical-slice); for a domain kept independent of its frameworks, [Clean Architecture](../clean-architecture). The three are [compared side by side](../../README.md#which-template).

## 📋 Start your own project from it

1. Copy this folder. It is self-contained: its own `global.json`, `Directory.Build.props`, `Directory.Packages.props` and `.editorconfig`.
2. Rename `ModularMonolith` to your project's name in folder names, file names and file contents.
3. Replace Catalog, Ordering and Notifications with your own modules, following the recipes in [AGENTS.md](AGENTS.md).
4. Delete `src/<Name>.Shared/Persistence/Migrations/` and create your first migration (`dotnet tool restore`, then `dotnet ef migrations add Initial --project src/<Name>.Shared --startup-project src/<Name>.WebApi --output-dir Persistence/Migrations`).

## 🧭 Next steps

Left out to keep the template focused:

- 📬 **Reliable integration events**: handlers run in the request, after the save. For reactions that must never be lost, store the events in the same transaction (an outbox) and dispatch them from a background worker, one inbox per module.
- 🗄️ **Stronger data isolation**: on PostgreSQL or SQL Server, give each module its own schema (`HasDefaultSchema`) instead of a table prefix, and database permissions per schema.
- 🚀 **Extracting a module**: move it to a service of its own, and replace the in-process contract calls with HTTP or messaging behind the same contract types.
- 🔐 **Authentication and authorization**: JWT bearer authentication in the host, and `.RequireAuthorization(...)` on each module's group.
- 🚢 **Migrations in production**: apply them as a deployment step (a migration bundle or a SQL script) rather than at startup.
- 🧪 **Integration tests**: the host over HTTP (`WebApplicationFactory`) against a real database, to test the modules together.
- 📧 **A real email provider**: replace `LoggingEmailSender` in the Notifications module.
