---
source_type: instruction
title: "Create a GitHub prerelease"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["github", "release", "gh"]
---

# Create a GitHub prerelease

**Id**: create-github-prerelease  
**Type**: instruction  
**Source**: workflow  
**Status**: active

---

## Instruction

Commit and push first, create and push the tag, then run `gh release create <tag> <zip> --title "<title>" --notes-file <english-notes> --prerelease --verify-tag`.
