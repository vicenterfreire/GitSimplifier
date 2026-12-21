---
source_type: rule
title: "Persist only minimal tab state"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["tabs", "persistence", "state"]
---

# Persist only minimal tab state

**Id**: persist-minimal-tab-state  
**Type**: rule  
**Source**: decision  
**Status**: active

---

## Rule

Persistence stores only repository paths, active tab id, active section, and selected branch. Branches, commits, and diff are reloaded from Git at startup.
