---
source_type: instruction
title: "Test Git operations with temporary repositories"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["testing", "git", "safety"]
---

# Test Git operations with temporary repositories

**Id**: test-with-temporary-repositories  
**Type**: instruction  
**Source**: workflow  
**Status**: active

---

## Instruction

Use disposable repositories under `%LOCALAPPDATA%\Temp\opencode` for end-to-end checks. Do not run mutating Git tests against the user's own repositories.
