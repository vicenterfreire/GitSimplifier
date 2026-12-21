---
source_type: rule
title: "Release binary is self-contained win-x64 in a folder"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["release", "win-x64", "self-contained"]
---

# Release binary is self-contained win-x64 in a folder

**Id**: self-contained-win-x64-release  
**Type**: rule  
**Source**: decision  
**Status**: active

---

## Rule

Release artifacts use a self-contained `win-x64` published folder, zipped for GitHub. The user chose this over single-file and framework-dependent output.
