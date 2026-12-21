---
id: create-branch-from-current-and-checkout
kind: rule
title: New branches start from the current branch and check out immediately
status: active
source: decision
created: 2026-12-21
updated: 2026-12-21
---

Creating a branch runs `git switch -c <name>` from the current branch and immediately switches to it.
