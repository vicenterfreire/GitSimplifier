---
id: webview2-requires-sdk-projection
kind: knowledge
title: WebView2 requires the Windows SDK projection assembly
status: active
source: finding
created: 2026-12-21
updated: 2026-12-21
---

At runtime, WebView2 requests `Microsoft.Windows.SDK.NET`. Declaring the `10.0.17763.0` Windows target in the TFM makes the SDK generate/copy the required projection.
