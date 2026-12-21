---
id: tab-state-is-independent
kind: rule
title: Repository tabs keep independent state
status: active
source: decision
created: 2026-12-21
updated: 2026-12-21
---

Each repository tab owns its active section, selected branch, messages, diff, and status. Switching tabs must not reset another tab, and footer actions always target the active tab.
