# CLAUDE.md

This repo is the Engineering Library: a personal library of software engineering books, grown phase by phase into a learning platform for Claude/AI and Azure (ACA, then AKS). Planning lives in files, not in chat.

## Start of every session

Read these before doing anything else:

- `Plan.md`: goals, architecture, rules for every phase, and the phase list with "done when" criteria.
- `Decisions.md`: open points and decisions from the current phase.

## Working procedure

- When a decision changes a phase, the architecture, or a rule, update `Plan.md` in the same session and record the decision in `Decisions.md`.
- When a phase ends, or the user says it has:
  1. Read `Decisions.md`.
  2. Fold every entry that affects the Plan, or a later phase, into `Plan.md`.
  3. Check the phase's "done when" criteria and mark the phase done.
  4. Clear `Decisions.md`, keeping only open points that are still unresolved.
  5. Confirm the change with the user before starting the next phase.
- Code and tests are not documented in `Plan.md`. Interfaces live in the code, and tests live in the test project.
- Only the current phase has steps. Later phases are goals and "done when" criteria only.

## Rules for the code we write

The full list is in `Plan.md` under "Rules for every phase". The short version:

- Configuration goes through `IConfiguration` and environment variables. No ACA-specific code.
- Secrets never go in source: `.env` locally, Key Vault / managed identity in Azure.
- Every paid step's output is saved and reused; the search index can always be rebuilt from saved files.
- Claude-written code only ever runs in the sandbox (Phase 4 onwards), never in the API or worker.
- Use an agent loop only where the steps can't be known in advance; otherwise call the Claude API directly.
- Keep each phase simple: get it working first, then improve.

## Current phase

Phase 1: local RAG over 2-3 books. See `Plan.md` for the steps. Step 1 is renaming the template to EngineeringLibrary and removing the Foo samples, so start there unless `Decisions.md` says otherwise.

## Working style in this repo

- Before making a change, say which phase step it belongs to.
- Do not start a new phase without the user's confirmation.
- Run the build and tests after code changes, and report the result.
