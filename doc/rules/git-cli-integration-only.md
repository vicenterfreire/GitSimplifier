---
id: git-cli-integration-only
kind: rule
title: Integrate with Git through the installed Git CLI
status: active
source: decision
created: 2026-12-21
updated: 2026-12-21
---

Git operations go through `Process` and `ArgumentList` with no shell. Keep the integration in the Infrastructure layer behind `IGitRepository`.
