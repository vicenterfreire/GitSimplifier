---
source_type: knowledge
title: "The GitHub token needs release permission"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["github", "gh", "permissions"]
---

# The GitHub token needs release permission

**Id**: gh-token-needs-release-permission  
**Type**: knowledge  
**Source**: finding  
**Status**: active

---

## Finding

A token with push access can still return HTTP 403 from `gh release create`. It must explicitly allow Releases write access.
