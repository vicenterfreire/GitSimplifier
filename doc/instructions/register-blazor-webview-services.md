---
source_type: instruction
title: "Register BlazorWebView services"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["blazor", "wpf", "dependency-injection"]
---

# Register BlazorWebView services

**Id**: register-blazor-webview-services  
**Type**: instruction  
**Source**: finding  
**Status**: active

---

## Instruction

Call `services.AddWpfBlazorWebView()` in `App.xaml.cs`. Without it, `BlazorWebView` throws at startup saying required services are missing.
