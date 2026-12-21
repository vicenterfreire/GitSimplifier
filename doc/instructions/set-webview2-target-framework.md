---
source_type: instruction
title: "Target the WebView2-compatible Windows framework"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["webview2", "wpf", "target-framework"]
---

# Target the WebView2-compatible Windows framework

**Id**: set-webview2-target-framework  
**Type**: instruction  
**Source**: finding  
**Status**: active

---

## Instruction

Use `net11.0-windows10.0.17763.0` as the Desktop target framework. Plain `net11.0-windows` fails at runtime with a missing `Microsoft.Windows.SDK.NET` assembly.
