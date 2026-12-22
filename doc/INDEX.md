# GitSimplifier Docs Index

Catalog of persistent rules, instructions, and knowledge for this repository. Each Markdown file stores exactly one item so it can be recovered without relying on conversation context.

> Last synced: 2026-12-21T00:00:00.0000000+00:00
> Source repo: gitsimplifier

---

## Rules

| File | Topic |
|------|-------|
| [`ask-on-multiple-options.md`](rules/ask-on-multiple-options.md) | Ask the user when there are multiple relevant options |
| [`avoid-unnecessary-third-party-libraries.md`](rules/avoid-unnecessary-third-party-libraries.md) | Avoid unnecessary third-party libraries |
| [`clean-architecture-and-quality.md`](rules/clean-architecture-and-quality.md) | Apply KISS, Clean Code, SOLID, and Clean Architecture |
| [`commits-current-branch-max-200.md`](rules/commits-current-branch-max-200.md) | Commits come from the current branch, capped at 200 |
| [`create-branch-from-current-and-checkout.md`](rules/create-branch-from-current-and-checkout.md) | New branches start from the current branch and check out immediately |
| [`desktop-host-is-wpf-blazor-hybrid.md`](rules/desktop-host-is-wpf-blazor-hybrid.md) | The desktop host is WPF with Blazor Hybrid |
| [`diff-unstaged-only.md`](rules/diff-unstaged-only.md) | Diff shows unstaged working-tree changes only |
| [`fetch-all-with-prune.md`](rules/fetch-all-with-prune.md) | Fetch uses all remotes with prune |
| [`git-cli-integration-only.md`](rules/git-cli-integration-only.md) | Integrate with Git through the installed Git CLI |
| [`no-automatic-git-add.md`](rules/no-automatic-git-add.md) | Commit must not run git add |
| [`persist-minimal-tab-state.md`](rules/persist-minimal-tab-state.md) | Persist only minimal tab state |
| [`pull-fast-forward-only.md`](rules/pull-fast-forward-only.md) | Pull is fast-forward only |
| [`push-never-force.md`](rules/push-never-force.md) | Push must never force |
| [`readme-in-english.md`](rules/readme-in-english.md) | README is written in English |
| [`release-notes-in-english.md`](rules/release-notes-in-english.md) | Release notes are written in English |
| [`releases-are-prerelease-candidates.md`](rules/releases-are-prerelease-candidates.md) | Releases are prerelease candidates with semantic tags |
| [`repo-argument-with-cwd-fallback.md`](rules/repo-argument-with-cwd-fallback.md) | Repository comes from --repo or the current directory |
| [`sample-folder-is-local-only.md`](rules/sample-folder-is-local-only.md) | sample/ is local-only and gitignored |
| [`self-contained-win-x64-release.md`](rules/self-contained-win-x64-release.md) | Release binary is self-contained win-x64 in a folder |
| [`tab-state-is-independent.md`](rules/tab-state-is-independent.md) | Repository tabs keep independent state |

---

## Instructions

| File | Topic |
|------|-------|
| [`add-a-new-doc.md`](instructions/add-a-new-doc.md) | Add a new persistent note |
| [`add-projects-to-slnx.md`](instructions/add-projects-to-slnx.md) | Add projects to the .slnx solution |
| [`create-github-prerelease.md`](instructions/create-github-prerelease.md) | Create a GitHub prerelease |
| [`doc-format-standard.md`](instructions/doc-format-standard.md) | Document format standard |
| [`enable-razor-in-wpf-project.md`](instructions/enable-razor-in-wpf-project.md) | Compile Razor components inside the WPF project |
| [`publish-release-binary.md`](instructions/publish-release-binary.md) | Publish the release binary |
| [`register-blazor-webview-services.md`](instructions/register-blazor-webview-services.md) | Register BlazorWebView services |
| [`run-the-desktop-app.md`](instructions/run-the-desktop-app.md) | Run the desktop app |
| [`set-webview2-target-framework.md`](instructions/set-webview2-target-framework.md) | Target the WebView2-compatible Windows framework |
| [`test-with-temporary-repositories.md`](instructions/test-with-temporary-repositories.md) | Test Git operations with temporary repositories |
| [`verify-release-artifact.md`](instructions/verify-release-artifact.md) | Verify a release artifact |

---

## Knowledge

| File | Topic |
|------|-------|
| [`blazor-wasm-cannot-run-local-git.md`](knowledge/blazor-wasm-cannot-run-local-git.md) | Blazor WebAssembly cannot run the local Git binary |
| [`blazorwebview-requires-autostart.md`](knowledge/blazorwebview-requires-autostart.md) | BlazorWebView requires Blazor autostart |
| [`blazorwebview-needs-addwpfblazorwebview.md`](knowledge/blazorwebview-needs-addwpfblazorwebview.md) | BlazorWebView fails without AddWpfBlazorWebView |
| [`dotnet-sln-add-adds-references.md`](knowledge/dotnet-sln-add-adds-references.md) | dotnet sln add adds project references by default |
| [`gh-token-needs-release-permission.md`](knowledge/gh-token-needs-release-permission.md) | The GitHub token needs release permission |
| [`git-process-output-in-parallel.md`](knowledge/git-process-output-in-parallel.md) | GitProcessRunner reads stdout and stderr concurrently |
| [`maui-workload-not-installed.md`](knowledge/maui-workload-not-installed.md) | The MAUI workload is not installed |
| [`openfolderdialog-available-in-wpf.md`](knowledge/openfolderdialog-available-in-wpf.md) | WPF has a native folder picker without Windows Forms |
| [`sdk11-generates-slnx.md`](knowledge/sdk11-generates-slnx.md) | SDK 11 generates .slnx by default |
| [`ssh-push-with-https-gh-api.md`](knowledge/ssh-push-with-https-gh-api.md) | Git push uses SSH while gh uses HTTPS |
| [`static-web-assets-embedded.md`](knowledge/static-web-assets-embedded.md) | wwwroot files are embedded static web assets |
| [`webview2-requires-sdk-projection.md`](knowledge/webview2-requires-sdk-projection.md) | WebView2 requires the Windows SDK projection assembly |

---

## How to use these docs

- Start here when you need a project rule, workflow, or technical finding.
- Open the linked file for the full note; do not infer a rule from the index title alone.
- Add new notes with `doc/instructions/add-a-new-doc.md`.
- Follow `doc/instructions/doc-format-standard.md` for front matter and section names.

> For local reference material that must remain unversioned, see the ignored `sample/` folder.
