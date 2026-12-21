---
source_type: rule
title: "Integrate with Git through the installed Git CLI"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["git", "cli", "infrastructure"]
---

# Integrate with Git through the installed Git CLI

**Id**: git-cli-integration-only  
**Type**: rule  
**Source**: decision  
**Status**: active

---

## Rule

Git operations go through `Process` and `ArgumentList` with no shell. Keep the integration in the Infrastructure layer behind `IGitRepository`.
