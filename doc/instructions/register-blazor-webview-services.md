---
id: register-blazor-webview-services
kind: instruction
title: Register BlazorWebView services
status: active
source: finding
created: 2026-12-21
updated: 2026-12-21
---

Call `services.AddWpfBlazorWebView()` in `App.xaml.cs`. Without it, `BlazorWebView` throws at startup saying required services are missing.
