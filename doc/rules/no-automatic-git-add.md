---
source_type: rule
title: "Commit must not run git add"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["git", "commit", "staging"]
---

# Commit must not run git add

**Id**: no-automatic-git-add  
**Type**: rule  
**Source**: decision  
**Status**: active

---

## Rule

The Commit action runs only `git commit -m <message>`. The user decides what is staged.
