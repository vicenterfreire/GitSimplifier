# GitSimplifier

A simple Git manager built with **WPF + Blazor Hybrid** (native Windows desktop window), following Clean Architecture and using the Git CLI installed on the machine.

## Requirements

- .NET SDK 11.x
- Git available on `PATH`
- WebView2 Runtime (already present on most Windows installations with Edge)

## Run

```bash
dotnet run --project src/GitSimplifier.Desktop -- --repo "C:\path\to\repository"
```

If `--repo` is not provided, the current directory is used when it is a Git repository; otherwise the native folder picker opens at startup. The inline form `--repo=C:\path` also works. Saved tabs are restored before the startup path is used.

To produce a distributable executable:

```bash
dotnet publish src/GitSimplifier.Desktop -c Release -r win-x64 --self-contained true
```

Use `--self-contained false` for a smaller output that requires .NET 11 to be installed.

## Features

- Desktop window with `Branches` / `Commits` / `Diff` sidebar, central list, and action footer.
- Repository tabs: each tab loads branches, commits, diff, and actions for its own repository.
- The `+ Repository` button opens the native Windows folder picker; selecting an already-open repository just activates its existing tab.
- Tab state is independent: the active section, selected branch, messages, and status are not shared between tabs.
- Tabs are saved to `%LOCALAPPDATA%\GitSimplifier\workspaces.json` and restored on the next run.
- Local branch list with the current branch marked.
- List of the last 200 commits on the current branch.
- `Diff` panel showing unstaged working-tree changes.
- Footer actions:
  - `Commit`: runs `git commit -m <message>` (**does not** run `git add`).
  - `Merge`: runs `git merge --no-edit <selected branch>` on the current branch.
  - `Checkout`: runs `git switch <selected branch>`.
  - `Pull`: runs `git pull --ff-only`.
  - `Push`: runs `git push` when an upstream exists; otherwise `git push -u origin <current branch>`. Never forces.
  - `New branch`: runs `git switch -c <name>` (branches from the current one and checks it out).
  - `Fetch`: runs `git fetch --all --prune`.
  - `Diff`: refreshes the unstaged changes panel.
- `Merge` and `Checkout` are disabled when the selected branch is already the current one.
- `Push` is disabled when there is no current branch.

## Structure

```text
src/
  GitSimplifier.Domain/         Entities (Branch, Commit)
  GitSimplifier.Application/    IGitRepository port + use cases
  GitSimplifier.Infrastructure/ GitProcessRunner/GitCliRepository adapter
  GitSimplifier.Desktop/        WPF + BlazorWebView, DI and Razor panel
```

Dependencies point inward: `Desktop -> Application -> Domain` and `Infrastructure -> Application/Domain`. Composition happens in `App.xaml.cs`.

## Documentation

Persistent rules, instructions, and project knowledge live in [`doc/INDEX.md`](doc/INDEX.md). Each note is stored in its own Markdown file under `doc/rules/`, `doc/instructions/`, or `doc/knowledge/`, using the RAG-friendly format defined in [`doc/instructions/doc-format-standard.md`](doc/instructions/doc-format-standard.md). Local reference material under `sample/` is intentionally gitignored.

## Design decisions

- **WPF + Blazor Hybrid**: native Windows desktop app without requiring the MAUI workload. Razor components are hosted in `BlazorWebView` with WebView2.
- **Git CLI via `Process`** with `ArgumentList` (no shell), stdout/stderr read in parallel, and a 60-second timeout.
- **Commits from the current branch only**, capped at 200, to keep the first version predictable.
- **No automatic `git add`**: only files already staged are committed.
- **Fast-forward-only pull**: never creates a merge commit and never rewrites history.
- **No-force push**: uses the upstream when available; otherwise publishes to `origin` with `-u`.
- **Working-tree diff**: the first version shows only `git diff` (unstaged changes).
- **Branch creation from the current branch**, with immediate checkout.
- **Fetch from all remotes with prune**, removing references to deleted remote branches.
- **Native folder picker**: new tabs are created with `Microsoft.Win32.OpenFolderDialog`. With no saved state and no valid current repository, the same picker opens at startup. `--repo` still defines the first tab when it is provided.
- **Per-tab state**: switching tabs does not reload or reset the other tab's work; footer actions always target the active tab.
- **Lightweight persistence**: only paths, active tab, section, and selected branch are saved. Branches, commits, and diff are reloaded from Git at startup.

## Technical notes

- SDK 11 generates `.slnx` by default.
- The Desktop project uses `Microsoft.NET.Sdk.Razor` with `UseWPF=true` to compile `.razor` files inside the WPF app.
- The target framework is `net11.0-windows10.0.17763.0`; declaring this minimum Windows version avoids the WebView2 `Microsoft.Windows.SDK.NET` load error.
- Files in `wwwroot` are served as embedded static web assets; they do not need to be copied manually.
- Startup and WebView2 diagnostics are appended to `%LOCALAPPDATA%\GitSimplifier\logs\gitsimplifier.log`.
