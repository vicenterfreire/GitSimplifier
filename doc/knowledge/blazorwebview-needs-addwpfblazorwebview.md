---
source_type: knowledge
title: "BlazorWebView fails without AddWpfBlazorWebView"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["blazor", "wpf", "dependency-injection"]
---

# BlazorWebView fails without AddWpfBlazorWebView

**Id**: blazorwebview-needs-addwpfblazorwebview  
**Type**: knowledge  
**Source**: finding  
**Status**: active

---

## Finding

A correctly declared `BlazorWebView` still throws on startup if `AddWpfBlazorWebView()` was not added to the service collection.
