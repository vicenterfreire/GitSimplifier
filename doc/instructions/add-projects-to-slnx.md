---
source_type: instruction
title: "Add projects to the .slnx solution"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["dotnet", "slnx", "solution"]
---

# Add projects to the .slnx solution

**Id**: add-projects-to-slnx  
**Type**: instruction  
**Source**: finding  
**Status**: active

---

## Instruction

Use `dotnet sln GitSimplifier.slnx add <project> --include-references false` so the SDK does not try to add duplicate project references.
