<p align="center">
  <img src="https://raw.githubusercontent.com/arcanic-kit/Templates/main/assets/images/logo.png" alt="Arcanic Kit logo" width="140" />
</p>

<h1 align="center">Arcanic Kit Templates</h1>

<p align="center">
  ✨ Complete, runnable .NET solutions built with <a href="https://github.com/arcanic-kit">Arcanic Kit</a> —<br />
  read one to see how the libraries fit together, or copy its folder to start a project.
</p>

<p align="center">
  <a href="https://github.com/arcanic-kit/Templates/actions/workflows/build.yml"><img src="https://img.shields.io/github/actions/workflow/status/arcanic-kit/Templates/build.yml?style=for-the-badge&logo=githubactions&logoColor=white&label=Build" alt="Build" /></a>
  <a href="https://dotnet.microsoft.com"><img src="https://img.shields.io/badge/.NET-11-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 11" /></a>
  <a href="https://aspire.dev"><img src="https://img.shields.io/badge/Aspire-17-8258E0?style=for-the-badge&logo=dotnet&logoColor=white" alt="Aspire 17" /></a>
  <a href="https://github.com/arcanic-kit/Templates/blob/main/LICENSE"><img src="https://img.shields.io/github/license/arcanic-kit/Templates?style=for-the-badge&color=B026B5" alt="MIT license" /></a>
</p>

<p align="center">
  📖 Documentation for each library: <a href="https://arcanic-kit.com">arcanic-kit.com</a>
</p>

## 🌟 Features

- 🏗️ **Real solutions, not snippets**: every template builds, runs, has tests and a `.http` walkthrough of its API
- 🧩 **The whole kit working together**: endpoints, validation, CQRS, the Result pattern and repositories, wired the way a real application would wire them
- 📦 **Self-contained**: each template folder has its own `global.json`, props files and `.editorconfig`. Copy it anywhere and it builds
- ✅ **Always up to date**: CI builds and tests every template on each change and every week, so a library release that breaks one is caught
- 🔭 **Observable from the first run**: OpenTelemetry traces, metrics and logs in the Aspire dashboard
- 🪶 **Nothing to install but the SDK**: SQLite databases, no Docker
- 💻 **Ready for VS Code**: launch configurations, tasks and recommended extensions in every template
- 🤖 **Ready for AI agents**: a machine-readable catalog ([templates.json](templates.json)), an `AGENTS.md` with conventions and recipes in every template, and the [Claude Code plugin](https://arcanic-kit.com/docs/claude-code) offered by each template's `.claude/settings.json`

## 🗂️ Templates

| Template | What it is | Status |
|---|---|---|
| 🏛️ [**Clean Architecture**](templates/clean-architecture) | An ASP.NET Core Web API in four layers (Domain, Application, Infrastructure, WebApi) using every Arcanic library: REPR endpoints, CQRS, the Result pattern, repositories with a unit of work, validation, OpenTelemetry and .NET Aspire. | ✅ Stable |
| 🍰 [**Vertical Slice**](templates/vertical-slice) | The same API in one project, organized by feature: each use case is one file, from its endpoint to its data access. Commands go through the aggregates; queries read the database directly. | ✅ Stable |
| 🧱 [**Modular Monolith**](templates/modular-monolith) | The same API split into business modules (Catalog, Ordering, Notifications) in one app. Modules talk only through contracts: a query sent through the mediator, and an integration event. Architecture tests keep the boundaries. | ✅ Stable |

<a id="which-template"></a>

## ⚖️ Which template?

The three templates implement the same API with the same libraries, so they can be compared file by file. They differ in how the code is organized, and in what keeps it organized.

| | 🏛️ Clean Architecture | 🍰 Vertical Slice | 🧱 Modular Monolith |
|---|---|---|---|
| Organized by | technical layer | feature | business module, then feature |
| A use case is | about seven files in four projects | one file | one file, inside its module |
| Projects for the app | 4 | 1 | 1 per module (+ its contracts), Shared, the host |
| Writes | through the aggregates and the unit of work | the same | the same |
| Reads | read repositories, DTOs mapped to responses | the `DbContext`, projected into the response | the same, from the module's own tables only |
| Boundaries enforced by | project references | conventions and code review | project references, `internal` types, architecture tests |
| ✅ Best at | keeping the business rules independent of the database and the web framework | changing a feature in one place, with little ceremony | keeping business areas apart as the system and the team grow |
| ⚠️ Costs | the most files and mapping per feature | nothing but discipline keeps the code apart | the most wiring; boundaries drawn wrong are costly to move |
| Pick it for | an API with rich business rules, a long life, or frameworks that may change | a small or medium API where features change independently | a larger system, several teams, or modules that may become services |

Each template's README lists its pros and cons in detail: [Clean Architecture](templates/clean-architecture#pros-and-cons), [Vertical Slice](templates/vertical-slice#pros-and-cons), [Modular Monolith](templates/modular-monolith#pros-and-cons).

> 💡 Not sure? Start with **Vertical Slice**: it is the least code to read and to change. Move to **Modular Monolith** when separate business areas or teams appear, and pick **Clean Architecture** when the domain rules are the heart of the application.

## 🚀 Quick start

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download).

### 1️⃣ Clone the repository

```bash
git clone https://github.com/arcanic-kit/Templates.git
cd Templates/templates/clean-architecture     # or templates/vertical-slice, templates/modular-monolith
```

### 2️⃣ Run a template

```bash
dotnet run --project aspire/CleanArchitecture.AppHost   # or aspire/VerticalSlice.AppHost, aspire/ModularMonolith.AppHost: the API and the Aspire dashboard
dotnet test                                             # the tests
```

### 3️⃣ Call the API

Open the Scalar UI (http://localhost:5180/scalar for Clean Architecture, :5190 for Vertical Slice, :5200 for Modular Monolith), or send the requests of the template's `.http` file from your editor.

> 💡 Each template's README has the details: what it shows, how a request flows through it, and its project layout.

## 📋 Start your own project

1. 📁 Copy a template's folder. Nothing outside it is needed.
2. ✏️ Rename the projects (for example `CleanArchitecture` to your project's name) in folder names, file names and file contents.
3. 🔁 Replace the sample domain with your own, following the recipes in the template's `AGENTS.md`.

> ℹ️ These are reference solutions you read and copy, not `dotnet new` or Visual Studio templates.

## 🧰 Libraries used

| | [Mediator](https://github.com/arcanic-kit/Mediator) | [Result](https://github.com/arcanic-kit/Result) | [FluentValidation](https://github.com/arcanic-kit/FluentValidation) | [Endpoints](https://github.com/arcanic-kit/Endpoints) | [Repository](https://github.com/arcanic-kit/Repository) |
|---|:-:|:-:|:-:|:-:|:-:|
| Clean Architecture | ✅ | ✅ | ✅ | ✅ | ✅ |
| Vertical Slice | ✅ | ✅ | ✅ | ✅ | ✅ |
| Modular Monolith | ✅ | ✅ | ✅ | ✅ | ✅ |

## 🤖 For AI agents

Start with [AGENTS.md](AGENTS.md). It explains how to pick a template from [templates.json](templates.json) (what each template is, when to use it, its entry points, packages and features), and then how to follow that template's own `AGENTS.md`.

With [Claude Code](https://code.claude.com), install the Arcanic Kit plugin. It starts a project from a template and adds features following the template's conventions:

```
/plugin marketplace add arcanic-kit/arcanic-claude-plugins
/plugin install arcanic@arcanic-kit
```

The repository and every template have a `.claude/settings.json` that offers the plugins (`arcanic` and one per library) when you open the folder in Claude Code. See [arcanic-kit.com/docs/claude-code](https://arcanic-kit.com/docs/claude-code).

## 📂 Repository layout

```
templates/<id>/          one folder per template, self-contained
templates.json           the catalog: what each template is, where it lives, which packages and features it uses
docs/                    how to add a template
assets/                  the logo used by the READMEs
AGENTS.md                how AI agents should use this repository
.claude/settings.json    offers the Arcanic Kit plugins to Claude Code
```

## 🤝 Contributing

To add a template, follow [docs/adding-a-template.md](docs/adding-a-template.md). See also the organization's [contributing guide](https://github.com/arcanic-kit/.github/blob/main/CONTRIBUTING.md).

## 💬 Support

- 🐛 [Report an issue](https://github.com/arcanic-kit/Templates/issues)
- 📖 [Library documentation](https://arcanic-kit.com)

## 📄 License

MIT — see [LICENSE](https://github.com/arcanic-kit/Templates/blob/main/LICENSE).
