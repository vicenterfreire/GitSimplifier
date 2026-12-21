---
source_type: instruction
title: "Document format standard"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["documentation", "rag", "format"]
---

# Document format standard

**Id**: doc-format-standard  
**Type**: instruction  
**Source**: workflow  
**Status**: active

---

## Instruction

Use this format for every file under `doc/rules/`, `doc/instructions/`, and `doc/knowledge/`.

## Template

```markdown
---
source_type: rule
title: "Short, searchable title"
repo: gitsimplifier
synced_at: 2026-12-21T00:00:00.0000000+00:00
tags: ["kebab-case-tag", "another-tag"]
---

# Short, searchable title

**Id**: stable-kebab-case-id  
**Type**: rule  
**Source**: user  
**Status**: active

---

## Rule

One direct statement of the rule.
```

## Field rules

- `source_type`: exactly `rule`, `instruction`, or `knowledge`.
- `title`: quoted, in English, and identical to the H1.
- `repo`: always `gitsimplifier`.
- `synced_at`: ISO-like timestamp with timezone offset.
- `tags`: inline JSON array of lowercase kebab-case strings; prefer two to four tags.
- `Id`: stable kebab-case identifier, normally derived from the filename.
- `Type`: same value as `source_type`.
- `Source`: `user`, `decision`, `workflow`, or `finding`.
- `Status`: `active` while the note applies.

## Section rules

- `doc/rules/` files use `## Rule`.
- `doc/instructions/` files use `## Instruction`.
- `doc/knowledge/` files use `## Finding`.
- Keep one item per file. If a second rule is needed, create a second file.
- Use English, short sentences, and code-formatted commands, paths, and identifiers.
- Add the new file to `doc/INDEX.md`.

## Index format

`doc/INDEX.md` follows the `sample/rag/ops/INDEX.md` style: H1, source blockquote, `---`, grouped H2 sections, two-column tables, and a `## How to use these docs` section.
