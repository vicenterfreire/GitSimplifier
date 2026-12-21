---
id: enable-razor-in-wpf-project
kind: instruction
title: Compile Razor components inside the WPF project
status: active
source: finding
created: 2026-12-21
updated: 2026-12-21
---

Use `Microsoft.NET.Sdk.Razor` together with `<UseWPF>true</UseWPF>` in `GitSimplifier.Desktop.csproj`. The plain WPF SDK ignores `.razor` files.
