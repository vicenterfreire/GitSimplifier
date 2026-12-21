---
source_type: rule
title: "New branches start from the current branch and check out immediately"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["git", "branch", "switch"]
---

# New branches start from the current branch and check out immediately

**Id**: create-branch-from-current-and-checkout  
**Type**: rule  
**Source**: decision  
**Status**: active

---

## Rule

Creating a branch runs `git switch -c <name>` from the current branch and immediately switches to it.
