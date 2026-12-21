---
id: push-never-force
kind: rule
title: Push must never force
status: active
source: decision
created: 2026-12-21
updated: 2026-12-21
---

Push uses the configured upstream when available; otherwise it runs `git push -u origin <current branch>`. Never use force or force-with-lease.
