---
id: create-github-prerelease
kind: instruction
title: Create a GitHub prerelease
status: active
source: workflow
created: 2026-12-21
updated: 2026-12-21
---

Commit and push first, create and push the tag, then run `gh release create <tag> <zip> --title "<title>" --notes-file <english-notes> --prerelease --verify-tag`.
