---
source_type: knowledge
title: "Blazor WebAssembly cannot run the local Git binary"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["blazor", "wasm", "git"]
---

# Blazor WebAssembly cannot run the local Git binary

**Id**: blazor-wasm-cannot-run-local-git  
**Type**: knowledge  
**Source**: finding  
**Status**: active

---

## Finding

WebAssembly runs in a browser sandbox and cannot execute the machine's `git` binary. That is why the UI moved from Blazor Web App to a WPF Blazor Hybrid host.
