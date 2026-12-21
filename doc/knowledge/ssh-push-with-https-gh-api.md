---
id: ssh-push-with-https-gh-api
kind: knowledge
title: Git push uses SSH while gh uses HTTPS
status: active
source: finding
created: 2026-12-21
updated: 2026-12-21
---

The `origin` URL is SSH and works for `git push`, while the authenticated `gh` CLI calls the GitHub HTTPS API. Both mechanisms are in use and do not need to be unified.
