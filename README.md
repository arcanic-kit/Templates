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
  📖 Documentation for each library: <a href="https://arcanic.io">arcanic.io</a>
</p>

## 🌟 Features

- 🏗️ **Real solutions, not snippets**: every template builds, runs, has tests and a `.http` walkthrough of its API
- 🧩 **The whole kit working together**: endpoints, validation, CQRS, the Result pattern and repositories, wired the way a real application would wire them
- 📦 **Self-contained**: each template folder has its own `global.json`, props files and `.editorconfig`. Copy it anywhere and it builds
- ✅ **Always up to date**: CI builds and tests every template on each change and every week, so a library release that breaks one is caught
- 🔭 **Observable from the first run**: OpenTelemetry traces, metrics and logs in the Aspire dashboard
- 🪶 **Nothing to install but the SDK**: SQLite databases, no Docker
- 💻 **Ready for VS Code**: launch configurations, tasks and recommended extensions in every template
- 🤖 **Ready for AI agents**: a machine-readable catalog ([templates.json](templates.json)) and an `AGENTS.md` with conventions and recipes in every template

## 🗂️ Templates

| Template | What it is | Status |
|---|---|---|
| 🏛️ [**Clean Architecture**](templates/clean-architecture) | An ASP.NET Core Web API in four layers (Domain, Application, Infrastructure, WebApi) using every Arcanic library: REPR endpoints, CQRS, the Result pattern, repositories with a unit of work, validation, OpenTelemetry and .NET Aspire. | ✅ Stable |
| 🍰 [**Vertical Slice**](templates/vertical-slice) | The same API in one project, organized by feature: each use case is one file, from its endpoint to its data access. Commands go through the aggregates; queries read the database directly. | ✅ Stable |
| 🧱 Modular Monolith | Business modules in one app, each with its own layers and data, talking through events. | 🗓️ Planned |

> ⚖️ Not sure which one to pick? Both stable templates implement the same API with the same libraries: the [Vertical Slice README](templates/vertical-slice) compares them side by side.

## 🚀 Quick start

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download).

### 1️⃣ Clone the repository

```bash
git clone https://github.com/arcanic-kit/Templates.git
cd Templates/templates/clean-architecture     # or templates/vertical-slice
```

### 2️⃣ Run a template

```bash
dotnet run --project aspire/CleanArchitecture.AppHost   # or aspire/VerticalSlice.AppHost: the API and the Aspire dashboard
dotnet test                                             # the tests
```

### 3️⃣ Call the API

Open the Scalar UI (http://localhost:5180/scalar for Clean Architecture, :5190 for Vertical Slice), or send the requests of the template's `.http` file from your editor.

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

## 🤖 For AI agents

Start with [AGENTS.md](AGENTS.md). It explains how to pick a template from [templates.json](templates.json) (what each template is, when to use it, its entry points, packages and features), and then how to follow that template's own `AGENTS.md`.

## 📂 Repository layout

```
templates/<id>/          one folder per template, self-contained
templates.json           the catalog: what each template is, where it lives, which packages and features it uses
docs/                    how to add a template
assets/                  the logo used by the READMEs
AGENTS.md                how AI agents should use this repository
```

## 🤝 Contributing

To add a template, follow [docs/adding-a-template.md](docs/adding-a-template.md). See also the organization's [contributing guide](https://github.com/arcanic-kit/.github/blob/main/CONTRIBUTING.md).

## 💬 Support

- 🐛 [Report an issue](https://github.com/arcanic-kit/Templates/issues)
- 📖 [Library documentation](https://arcanic.io)

## 📄 License

MIT — see [LICENSE](https://github.com/arcanic-kit/Templates/blob/main/LICENSE).
