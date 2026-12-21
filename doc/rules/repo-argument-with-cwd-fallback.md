---
id: repo-argument-with-cwd-fallback
kind: rule
title: Repository comes from --repo or the current directory
status: active
source: decision
created: 2026-12-21
updated: 2026-12-21
---

Support `--repo <path>` and `--repo=<path>`. When no argument is provided, use the current directory. Saved tabs take precedence for restoring a session.
