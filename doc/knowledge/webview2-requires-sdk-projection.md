---
source_type: knowledge
title: "WebView2 requires the Windows SDK projection assembly"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["webview2", "windows-sdk", "wpf"]
---

# WebView2 requires the Windows SDK projection assembly

**Id**: webview2-requires-sdk-projection  
**Type**: knowledge  
**Source**: finding  
**Status**: active

---

## Finding

At runtime, WebView2 requests `Microsoft.Windows.SDK.NET`. Declaring the `10.0.17763.0` Windows target in the TFM makes the SDK generate/copy the required projection.
