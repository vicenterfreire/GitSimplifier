---
source_type: instruction
title: "Run the desktop app"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["dotnet", "desktop", "repository"]
---

# Run the desktop app

**Id**: run-the-desktop-app  
**Type**: instruction  
**Source**: decision  
**Status**: active

---

## Instruction

Use `dotnet run --project src/GitSimplifier.Desktop -- --repo "<path>"`. Without `--repo`, the current directory is the initial repository when it is a Git repository; otherwise the native folder picker opens. Saved tabs are restored before the startup path is used.
