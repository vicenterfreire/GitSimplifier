---
source_type: instruction
title: "Verify a release artifact"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["release", "verification", "sha256"]
---

# Verify a release artifact

**Id**: verify-release-artifact  
**Type**: instruction  
**Source**: workflow  
**Status**: active

---

## Instruction

Before publishing, confirm the executable version matches the tag, launch `GitSimplifier.exe` once with a temporary repository, check it responds, terminate it, and include the ZIP SHA256 in the English release notes.
