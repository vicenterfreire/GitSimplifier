---
source_type: rule
title: "Fetch uses all remotes with prune"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["git", "fetch", "prune"]
---

# Fetch uses all remotes with prune

**Id**: fetch-all-with-prune  
**Type**: rule  
**Source**: decision  
**Status**: active

---

## Rule

Fetch must run `git fetch --all --prune` so remote references are updated and deleted branches are removed locally.
