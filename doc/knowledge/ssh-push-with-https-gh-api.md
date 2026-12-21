---
source_type: knowledge
title: "Git push uses SSH while gh uses HTTPS"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["git", "ssh", "github"]
---

# Git push uses SSH while gh uses HTTPS

**Id**: ssh-push-with-https-gh-api  
**Type**: knowledge  
**Source**: finding  
**Status**: active

---

## Finding

The `origin` URL is SSH and works for `git push`, while the authenticated `gh` CLI calls the GitHub HTTPS API. Both mechanisms are in use and do not need to be unified.
