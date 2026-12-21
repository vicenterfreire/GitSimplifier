---
source_type: rule
title: "Avoid unnecessary third-party libraries"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["dependencies", "simplicity", "dotnet"]
---

# Avoid unnecessary third-party libraries

**Id**: avoid-unnecessary-third-party-libraries  
**Type**: rule  
**Source**: decision  
**Status**: active

---

## Rule

Do not add MediatR, AutoMapper, LibGit2Sharp, or similar packages unless the user asks. Prefer the BCL and the existing four-project structure.
