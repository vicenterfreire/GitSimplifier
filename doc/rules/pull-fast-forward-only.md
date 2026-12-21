---
source_type: rule
title: "Pull is fast-forward only"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["git", "pull", "fast-forward"]
---

# Pull is fast-forward only

**Id**: pull-fast-forward-only  
**Type**: rule  
**Source**: decision  
**Status**: active

---

## Rule

Pull must run `git pull --ff-only`. Never create a merge commit or rewrite history during pull.
