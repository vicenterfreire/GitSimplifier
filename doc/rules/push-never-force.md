---
source_type: rule
title: "Push must never force"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["git", "push", "safety"]
---

# Push must never force

**Id**: push-never-force  
**Type**: rule  
**Source**: decision  
**Status**: active

---

## Rule

Push uses the configured upstream when available; otherwise it runs `git push -u origin <current branch>`. Never use force or force-with-lease.
