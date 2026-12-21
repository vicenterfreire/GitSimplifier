---
source_type: instruction
title: "Compile Razor components inside the WPF project"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["blazor", "wpf", "razor"]
---

# Compile Razor components inside the WPF project

**Id**: enable-razor-in-wpf-project  
**Type**: instruction  
**Source**: finding  
**Status**: active

---

## Instruction

Use `Microsoft.NET.Sdk.Razor` together with `<UseWPF>true</UseWPF>` in `GitSimplifier.Desktop.csproj`. The plain WPF SDK ignores `.razor` files.
