# Adding a template

Every template follows the same contract, so readers and AI agents find the same things in the same places, and CI can check all of them the same way.

## The contract

1. **A folder `templates/<id>/`**, where `<id>` is kebab-case (`modular-monolith`).
2. **Self-contained**: the folder builds and runs when copied anywhere on its own. It has its own:
   - `global.json` (the SDK version, and `"test": { "runner": "Microsoft.Testing.Platform" }`);
   - `Directory.Build.props` (target framework, `Nullable`, `ImplicitUsings`, `TreatWarningsAsErrors`, `EnforceCodeStyleInBuild`);
   - `Directory.Packages.props` (central package management; published NuGet packages only, never a `ProjectReference` to a library's source);
   - `.editorconfig`;
   - `dotnet-tools.json` if it needs a tool (`dotnet-ef`, ...);
   - one solution file (`.slnx`) at the root of the folder;
   - `.claude/settings.json`, which offers the Arcanic Kit Claude Code plugins (copy it from another template);
   - `.vscode/` with `launch.json` (a configuration per runnable entry point), `tasks.json` (`build`, `test`), `extensions.json` and `settings.json` (`dotnet.defaultSolution`), working when the template's folder is opened as the workspace.
3. **Layout**: `src/` for the application, `tests/` for the tests, `aspire/` for the AppHost and ServiceDefaults if it uses Aspire.
4. **Builds with no warnings and passes its tests**: `dotnet build` and `dotnet test` from the template's folder.
5. **Runs without setup beyond the .NET SDK** where possible. If it needs Docker or a service, the README says so and `requiresDocker` is `true` in the catalog.
6. **A `README.md`** for people, styled like the library READMEs. It starts with the header of the Clean Architecture README:
   - the centered logo;
   - the template's name;
   - a one-sentence tagline;
   - the badges (.NET, Aspire if used, the database, the license).

   Then these sections, in this order, with emoji headings:
   - *🌟 What it shows*: a table of concerns, how they're handled, and which library handles them;
   - *🚀 Run it*;
   - *🔄 How a request flows* (or the template's equivalent);
   - *📂 Project layout*;
   - *⚖️ Pros and cons*: what the architecture is good at and what it costs, under an `<a id="pros-and-cons"></a>` anchor (an emoji heading has no stable anchor), linking to the other templates;
   - *📋 Start your own project from it*;
   - *🧭 Next steps*: what was left out on purpose.

   The logo uses its absolute `raw.githubusercontent.com` URL, so a copied folder still shows it.
7. **An `AGENTS.md`** for agents, with: the stack, the commands, the layers and their dependencies, the conventions per layer, **recipes** (each naming the files to create and the existing file to copy), and the things to avoid. A `CLAUDE.md` containing `@AGENTS.md` sits next to it.
8. **Comments explain why** a piece of code is the way it is, as a reader learning the pattern needs.
9. **An entry in [templates.json](../templates.json)** with every field the Clean Architecture entry has. Change `status` from `planned` to `preview` or `stable` when the folder exists.
10. **An entry in [.github/dependabot.yml](../.github/dependabot.yml)** for the template's folder.
11. **A row in the root [README.md](../README.md)** tables (templates, libraries used), and a column in its *⚖️ Which template?* comparison.

## Checklist

- [ ] `templates/<id>/` builds and tests with no warnings: `dotnet build && dotnet test`
- [ ] The folder copied to a directory outside the repository still builds and tests
- [ ] The app runs and its sample requests work (a `.http` file for an API)
- [ ] `README.md`, `AGENTS.md` and `CLAUDE.md`
- [ ] `.claude/settings.json`, the same as the other templates'
- [ ] `templates.json` entry, with `status` `preview` or `stable`
- [ ] `dependabot.yml` entry
- [ ] Root README rows

CI builds every template listed in `templates.json` whose status isn't `planned`, and fails when the catalog and the `templates/` folders disagree.
