# Decisions

Open points and decisions found during the current phase. Read this file at the start of every session. At the end of a phase, follow the procedure at the top of the Plan: fold entries that affect the Plan into it, then clear this file of settled entries.

Format per entry:
- **Date - short title** (open / decided)
- What we ran into, and what we thought at the time.
- Decision and reasoning, once made.

## Open

- **2026-12-20 - Starter books** (open)
- Pick 2-3 books the developer owns, ideally with different layouts: one code-heavy, one diagram-heavy, one mostly plain text. Needed before Phase 1 step 3.

- **2026-12-20 - Claude API client for .NET** (open)
- Phases 1-3 call the Claude API directly from .NET. Options: Anthropic's official C# SDK (if one exists and works with Foundry as the endpoint) or plain HTTP to the Foundry endpoint. Check during Phase 1 step 2.

- **2026-12-20 - Agent loop technology (Phase 4)** (open, decide at the start of Phase 4)
- Leaning: .NET drives headless Claude (`claude -p`, reading its JSON output), since there is no .NET Agent SDK as far as we know. Alternative: a small TypeScript or Python service using the Claude Agent SDK, driven from .NET over Service Bus.
- Check then: whether a .NET option exists by then; that headless Claude / the Agent SDK works with Microsoft Foundry as the model provider; how to turn off built-in tools (Bash, file writes) so code only runs in the sandbox.
- Does not affect Phases 1-3.

## Decided

- **2026-12-20 - Service tiers for Phase 1** (decided)
- AI Search Free tier: 50 MB storage, confirmed by the developer. Rough estimate: 2-3 books are a few thousand chunks; at 1536 dimensions each vector is about 6 KB, so the vectors alone are in the tens of MB. Likely tight but workable.
- Document Intelligence Free (F0): 2 pages per analysis, 500 pages per month, 4 MB per document (from the developer's research). Useless for whole books.
- Decision: AI Search Free tier, keeping the index small (see Phase 1 step 5). Document Intelligence S0 for ingesting real books; F0 only for development with small test PDFs. Ingestion is paid once per book, because the output is saved.
