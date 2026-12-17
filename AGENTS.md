# Arcanic Kit Templates: guide for AI agents

This repository holds reference solutions built with Arcanic Kit (Arcanic.Mediator, Arcanic.Result, Arcanic.FluentValidation, Arcanic.Endpoints, Arcanic.Repository). Use it to scaffold a new project, or to answer how something is done with these libraries.

## How to use this repository

1. **Read [templates.json](templates.json) first.** It lists each template's `id`, `status`, `path`, `description`, `useWhen`, `features`, `packages`, entry points and docs. Only templates whose `status` is `stable` or `preview` exist; `planned` ones don't yet.
2. **Pick a template** by matching the user's need against `description`, `useWhen` and `features`. If none fits, say so rather than bending one.
3. **Read the template's conventions file** (`docs.conventions` in the catalog, its `AGENTS.md`) before writing any code. It states the layering rules, naming, and step-by-step recipes that name the file to copy for each kind of change.
4. **Copy from the code, not from memory.** The templates use the current APIs of the libraries; find the closest existing file and follow it. Package versions are in the template's `Directory.Packages.props` (`packagesFile` in the catalog).

## Rules

- **The code is the source of truth.** If a README or AGENTS.md disagrees with the code, follow the code.
- **Each template is self-contained.** To scaffold a project, copy the whole template folder (it has its own `global.json`, `Directory.Build.props`, `Directory.Packages.props`, `.editorconfig` and tool manifest), then rename the `CleanArchitecture`-style prefix in folder names, file names and file contents.
- Keep the template's conventions in generated code: layering, one folder per use case and per endpoint, `Result` for expected failures, the unit of work for saving, central package versions.
- Never reference a library's source: templates use the published NuGet packages.

## Working on this repository

- Build and test a template from its folder: `dotnet build` then `dotnet test`. Warnings are errors.
- A new template follows [docs/adding-a-template.md](docs/adding-a-template.md), including its entry in `templates.json`; CI (`.github/workflows/build.yml`) builds every template the catalog lists and fails when the catalog and `templates/` disagree.
- Don't add a `Directory.Build.props` or `Directory.Packages.props` at the repository root: MSBuild would apply it to every template, which breaks self-containment.
