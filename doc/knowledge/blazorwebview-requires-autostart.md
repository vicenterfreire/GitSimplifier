---
source_type: knowledge
title: "BlazorWebView requires Blazor autostart"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["blazor", "webview2", "startup"]
---

# BlazorWebView requires Blazor autostart

**Id**: blazorwebview-requires-autostart  
**Type**: knowledge  
**Source**: finding  
**Status**: active

---

## Finding

`wwwroot/index.html` must allow `blazor.webview.js` to start Blazor automatically. With `autostart="false"`, the WPF host must call `Blazor.start()` explicitly; otherwise the static `Carregando...` element stays visible forever.
