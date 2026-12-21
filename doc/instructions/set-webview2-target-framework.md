---
id: set-webview2-target-framework
kind: instruction
title: Target the WebView2-compatible Windows framework
status: active
source: finding
created: 2026-12-21
updated: 2026-12-21
---

Use `net11.0-windows10.0.17763.0` as the Desktop target framework. Plain `net11.0-windows` fails at runtime with a missing `Microsoft.Windows.SDK.NET` assembly.
