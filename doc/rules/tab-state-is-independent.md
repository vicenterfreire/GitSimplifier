---
source_type: rule
title: "Repository tabs keep independent state"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["tabs", "state", "ui"]
---

# Repository tabs keep independent state

**Id**: tab-state-is-independent  
**Type**: rule  
**Source**: decision  
**Status**: active

---

## Rule

Each repository tab owns its active section, selected branch, messages, diff, and status. Switching tabs must not reset another tab, and footer actions always target the active tab.
