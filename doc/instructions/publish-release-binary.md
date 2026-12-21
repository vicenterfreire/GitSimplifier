---
id: publish-release-binary
kind: instruction
title: Publish the release binary
status: active
source: workflow
created: 2026-12-21
updated: 2026-12-21
---

Run `dotnet publish src/GitSimplifier.Desktop/GitSimplifier.Desktop.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false -o <dir>`, copy the English README into the output, then zip the folder contents.
