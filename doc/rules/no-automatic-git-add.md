---
id: no-automatic-git-add
kind: rule
title: Commit must not run git add
status: active
source: decision
created: 2026-12-21
updated: 2026-12-21
---

The Commit action runs only `git commit -m <message>`. The user decides what is staged.
