---
source_type: rule
title: "Repository comes from --repo or the current directory"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["repository", "cli", "arguments"]
---

# Repository comes from --repo or the current directory

**Id**: repo-argument-with-cwd-fallback  
**Type**: rule  
**Source**: decision  
**Status**: active

---

## Rule

Support `--repo <path>` and `--repo=<path>`. When no argument is provided, use the current directory if it is a Git repository; otherwise open the native folder picker when there are no saved tabs. Saved tabs take precedence for restoring a session.
