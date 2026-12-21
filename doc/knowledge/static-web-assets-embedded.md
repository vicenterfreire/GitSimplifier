---
source_type: knowledge
title: "wwwroot files are embedded static web assets"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["blazor", "wwwroot", "static-assets"]
---

# wwwroot files are embedded static web assets

**Id**: static-web-assets-embedded  
**Type**: knowledge  
**Source**: finding  
**Status**: active

---

## Finding

Files under `src/GitSimplifier.Desktop/wwwroot` are served as embedded static web assets by the Razor SDK. They do not need to be copied manually to the output folder.
