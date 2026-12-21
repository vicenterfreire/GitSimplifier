---
source_type: knowledge
title: "dotnet sln add adds project references by default"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["dotnet", "slnx", "project-references"]
---

# dotnet sln add adds project references by default

**Id**: dotnet-sln-add-adds-references  
**Type**: knowledge  
**Source**: finding  
**Status**: active

---

## Finding

Adding an already-referenced project to `.slnx` without `--include-references false` fails with duplicate project reference errors.
