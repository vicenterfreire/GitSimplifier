---
source_type: instruction
title: "Publish the release binary"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["dotnet", "publish", "release"]
---

# Publish the release binary

**Id**: publish-release-binary  
**Type**: instruction  
**Source**: workflow  
**Status**: active

---

## Instruction

Run `dotnet publish src/GitSimplifier.Desktop/GitSimplifier.Desktop.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false -o <dir>`, copy the English README into the output, then zip the folder contents.
