---
source_type: knowledge
title: "GitProcessRunner reads stdout and stderr concurrently"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["git", "process", "concurrency"]
---

# GitProcessRunner reads stdout and stderr concurrently

**Id**: git-process-output-in-parallel  
**Type**: knowledge  
**Source**: finding  
**Status**: active

---

## Finding

`GitProcessRunner` uses `ArgumentList`, redirects both streams, reads them in parallel, and applies a 60-second timeout. This avoids shell injection and pipe deadlocks.
