# Persistent project notes

This directory is the project's long-term memory. Each Markdown file stores exactly one rule, instruction, or piece of knowledge so it can be recovered without relying on conversation context.

Use [`instructions/add-a-new-doc.md`](instructions/add-a-new-doc.md) when adding a new note. Front matter fields: `id`, `kind`, `title`, `status`, `source`, `created`, `updated`.

## Rules

- [README is written in English](rules/readme-in-english.md)
- [Release notes are written in English](rules/release-notes-in-english.md)
- [Apply KISS, Clean Code, SOLID, and Clean Architecture](rules/clean-architecture-and-quality.md)
- [Ask the user when there are multiple relevant options](rules/ask-on-multiple-options.md)
- [Commit must not run git add](rules/no-automatic-git-add.md)
- [Pull is fast-forward only](rules/pull-fast-forward-only.md)
- [Push must never force](rules/push-never-force.md)
- [Fetch uses all remotes with prune](rules/fetch-all-with-prune.md)
- [New branches start from the current branch and check out immediately](rules/create-branch-from-current-and-checkout.md)
- [Commits come from the current branch, capped at 200](rules/commits-current-branch-max-200.md)
- [Diff shows unstaged working-tree changes only](rules/diff-unstaged-only.md)
- [Repository tabs keep independent state](rules/tab-state-is-independent.md)
- [Persist only minimal tab state](rules/persist-minimal-tab-state.md)
- [The desktop host is WPF with Blazor Hybrid](rules/desktop-host-is-wpf-blazor-hybrid.md)
- [Repository comes from --repo or the current directory](rules/repo-argument-with-cwd-fallback.md)
- [Releases are prerelease candidates with semantic tags](rules/releases-are-prerelease-candidates.md)
- [Release binary is self-contained win-x64 in a folder](rules/self-contained-win-x64-release.md)
- [Integrate with Git through the installed Git CLI](rules/git-cli-integration-only.md)
- [Avoid unnecessary third-party libraries](rules/avoid-unnecessary-third-party-libraries.md)

## Instructions

- [Run the desktop app](instructions/run-the-desktop-app.md)
- [Publish the release binary](instructions/publish-release-binary.md)
- [Create a GitHub prerelease](instructions/create-github-prerelease.md)
- [Verify a release artifact](instructions/verify-release-artifact.md)
- [Compile Razor components inside the WPF project](instructions/enable-razor-in-wpf-project.md)
- [Target the WebView2-compatible Windows framework](instructions/set-webview2-target-framework.md)
- [Register BlazorWebView services](instructions/register-blazor-webview-services.md)
- [Add projects to the .slnx solution](instructions/add-projects-to-slnx.md)
- [Add a new persistent note](instructions/add-a-new-doc.md)
- [Test Git operations with temporary repositories](instructions/test-with-temporary-repositories.md)

## Knowledge

- [Blazor WebAssembly cannot run the local Git binary](knowledge/blazor-wasm-cannot-run-local-git.md)
- [The MAUI workload is not installed](knowledge/maui-workload-not-installed.md)
- [WebView2 requires the Windows SDK projection assembly](knowledge/webview2-requires-sdk-projection.md)
- [SDK 11 generates .slnx by default](knowledge/sdk11-generates-slnx.md)
- [dotnet sln add adds project references by default](knowledge/dotnet-sln-add-adds-references.md)
- [BlazorWebView fails without AddWpfBlazorWebView](knowledge/blazorwebview-needs-addwpfblazorwebview.md)
- [The GitHub token needs release permission](knowledge/gh-token-needs-release-permission.md)
- [Git push uses SSH while gh uses HTTPS](knowledge/ssh-push-with-https-gh-api.md)
- [WPF has a native folder picker without Windows Forms](knowledge/openfolderdialog-available-in-wpf.md)
- [wwwroot files are embedded static web assets](knowledge/static-web-assets-embedded.md)
- [GitProcessRunner reads stdout and stderr concurrently](knowledge/git-process-output-in-parallel.md)
