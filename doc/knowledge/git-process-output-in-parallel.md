---
id: git-process-output-in-parallel
kind: knowledge
title: GitProcessRunner reads stdout and stderr concurrently
status: active
source: finding
created: 2026-12-21
updated: 2026-12-21
---

`GitProcessRunner` uses `ArgumentList`, redirects both streams, reads them in parallel, and applies a 60-second timeout. This avoids shell injection and pipe deadlocks.
