---
id: blazor-wasm-cannot-run-local-git
kind: knowledge
title: Blazor WebAssembly cannot run the local Git binary
status: active
source: finding
created: 2026-12-21
updated: 2026-12-21
---

WebAssembly runs in a browser sandbox and cannot execute the machine's `git` binary. That is why the UI moved from Blazor Web App to a WPF Blazor Hybrid host.
