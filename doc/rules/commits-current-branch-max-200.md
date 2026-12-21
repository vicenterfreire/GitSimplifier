---
source_type: rule
title: "Commits come from the current branch, capped at 200"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["git", "commits", "limits"]
---

# Commits come from the current branch, capped at 200

**Id**: commits-current-branch-max-200  
**Type**: rule  
**Source**: decision  
**Status**: active

---

## Rule

The commit list shows only the current branch and uses `--max-count=200` to keep the first version predictable.
