---
id: gh-token-needs-release-permission
kind: knowledge
title: The GitHub token needs release permission
status: active
source: finding
created: 2026-12-21
updated: 2026-12-21
---

A token with push access can still return HTTP 403 from `gh release create`. It must explicitly allow Releases write access.
