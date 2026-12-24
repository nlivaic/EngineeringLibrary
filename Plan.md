# Working procedure (read first, every session)

Two files drive this project: this Plan and the Decisions file.

- **Plan** (this file): goals, architecture, rules for every phase, and the phase list with "done when" criteria.
- **Decisions**: open points found during a phase, and decisions reached with their reasoning.

**At the start of every session:** read this Plan and the Decisions file before doing anything else.

**When a decision changes a phase, the architecture, or a rule:** update this Plan in the same session, and record the decision in Decisions.

**When a phase ends (or the user says it has):**
1. Read the Decisions file.
2. Fold every entry that affects this Plan, or a later phase, into this Plan.
3. Check the phase's "done when" criteria and mark the phase done.
4. Clear the Decisions file, keeping only open points that are still unresolved.
5. Confirm the change with the user before starting the next phase.

**Code and tests are not documented here.** Interfaces live in the code, and tests live in the test project. Do not copy them into this Plan.

**Only the current phase has steps.** Later phases are a goal and "done when" criteria only, a wishlist until we reach them.

---

# Project: Engineering Library - planning summary

## Context
- Developer: .NET developer. This is a learning project, not a product. Goal:
  real-life exposure to Claude/AI (RAG, embeddings, evaluation, MCP, batch
  processing, agents, sandboxed code execution) and to Azure (ACA first as a
  stepping stone, then AKS).
- What we build: a personal library of software engineering books (PDFs the
  developer owns), grown phase by phase into a platform to search, question,
  query from Claude Code, and experiment with. One dataset feeds every topic.
  The developer is the only user.
- Base: the existing template (API + worker service, MediatR, EF Core with SQL
  Server, Azure Service Bus with MassTransit, Bicep, ADO YAML pipelines,
  OpenTelemetry). Code lives in GitHub, CI runs in Azure DevOps.
- Models via Azure AI Foundry: Claude for generation, text-embedding-3-small
  for embeddings (Claude has no embedding model).
- ClaudeHarness (own agent loop) is retired. It was a learning exercise; we do
  not write our own agent harness.

## Target architecture (grows per phase)
- **API**: upload books, ask questions, read results. Publishes work to
  Service Bus; never does long-running work itself.
- **Ingestion** (console app; ACA Job from Phase 2): PDF -> Document
  Intelligence layout -> chunks -> embeddings -> Azure AI Search index. Every
  stage's output is saved, so any later stage can rerun without repeating paid
  calls.
- **Azure AI Search**: holds chunks and vectors. Hybrid search (keywords +
  vectors). We chunk and embed in our own code; integrated vectorization is not
  used, so the chunking and embedding stay visible.
- **SQL Server**: app data (book catalog, ingestion status, later reading
  progress and quiz results). Not used for vectors.
- **Question answering**: a workflow, not an agent. Our code embeds the
  question, searches, and sends the retrieved passages plus the question to
  the Claude API in one call. Claude never sees embeddings.
- **Later**: MCP server (Phase 3), research agent and code sandbox (Phase 4),
  everything on AKS (Phase 5).
- **Resource groups**: a long-lived "data" group (storage account with PDFs and
  every intermediate result) and a "compute" group (AI Search, Document
  Intelligence, ACA, later AKS) that can be deleted at any time and rebuilt
  from the saved data.

## Rules for every phase
- Configuration goes through IConfiguration and environment variables. No
  ACA-specific code (keeps AKS possible).
- Secrets are never in source: .env file locally, Key Vault / managed identity
  in Azure.
- Every paid step's output (layout JSON, Claude output, chunks, embeddings) is
  saved and reused; the index can always be rebuilt from saved files.
- Long-lived data lives in a separate "data" resource group; the "compute"
  resource group can be deleted at any time.
- Claude-written code only ever runs in the sandbox (Phase 4 onwards), never in
  the API or worker.
- Use an agent loop only where the steps can't be known in advance; otherwise
  call the Claude API directly.
- Keep each phase simple: get it working first, then improve.
- Each phase has a "Learning" line. If a ready-made shortcut (a managed
  feature, a built-in tool) would skip what that line says, do not take it
  without asking the developer.

## Phase 0 - Decisions (done)
- The project is named EngineeringLibrary and keeps the existing template.
- Vector store: Azure AI Search (learning goal; hybrid search and semantic
  ranker). SQL Server stays for app data, so the template's data layer is
  kept.
- Embeddings: text-embedding-3-small from Foundry. The model is fixed per
  index; changing it means re-embedding.
- PDF extraction: Azure AI Document Intelligence (layout model). It keeps
  results only for about a day, so we save its output ourselves. Real books
  need the Standard (S0) tier: Free (F0) analyses at most 2 pages per request
  and 500 pages per month. F0 is fine for development with small test PDFs.
- AI Search: Free tier (50 MB, one per subscription) to start; see Phase 1
  step 5 for keeping the index small.
- Claude: Phases 1-3 call the Claude API directly from .NET (no agent loop).
  The Phase 4 agent loop is decided in Phase 4 (see Decisions).
- Phase order: Azure early (Phase 2) so infrastructure learning is not left to
  the end; AKS once there are enough services to make the move meaningful.

## Phase 1 - Local RAG over 2-3 books (CURRENT FOCUS)
Goal: ask questions about 2-3 books and get answers with book and page
citations, with a set of test questions that scores every change. Code runs
locally (Docker Compose); AI Search, Document Intelligence and Foundry are
called from the developer's machine.

Learning: RAG basics: extracting text from PDFs, chunking, embeddings, hybrid
search, making Claude answer only from retrieved passages, and evaluating
answers with a fixed set of test questions. Runs locally so changes can be
tried quickly, without deploying anything.

Not in Phase 1: Claude describing diagrams and code listings, the Batches API,
Blob storage, ACA, Bicep for new resources, upload through the API, semantic
ranker tuning.

My calls for Phase 1 (change them here if they turn out wrong):
- Questions come in through an API endpoint (uses the template).
- Ingestion is a separate console project; it becomes the ACA Job in Phase 2.
- Saved intermediate results go to a local folder; they move to Blob storage
  in Phase 2.
- Phase 1 Azure resources (AI Search, Document Intelligence, Foundry
  deployments) are created by hand; Bicep comes in Phase 2.

Done when:
- 2-3 books are ingested (Document Intelligence layout -> chunks -> embeddings
  -> AI Search index), and every intermediate result is saved so the index can
  be rebuilt without paid calls.
- A question sent to the API returns an answer that cites book and page.
- A set of at least 20 test questions with known answers can be run in one go,
  and most answers cite the right passage.
- Rebuilding the index from the saved files works after deleting it.

Steps (guidance, not a contract: reorder or split them in a session and record the change here):
1. **Rename and clean up the template.** The Foo samples are removed. Done check: build and tests pass, Docker Compose starts.
2. **Azure resources and access.** Create AI Search (Free), Document Intelligence (S0) and the Foundry deployments (Claude, text-embedding-3-small) by hand; settings go into configuration and .env. Settle the open point on the Claude API client. Done check: a small call to each service from .NET succeeds.
3. **Layout extraction.** The ingestion console sends a PDF to Document Intelligence and saves the layout result per book. Done check: running it twice calls Document Intelligence only once.
4. **Chunking.** Split the layout into chunks by section headings, drop page headers and footers, keep book, chapter and page on every chunk; save the chunks. Done check: unit tests for the chunker pass, and a manual look at one chapter's chunks looks right.
5. **Embedding and indexing.** Embed the chunks (save the vectors), create the AI Search index (text, vector, book, chapter, page fields) and push the chunks. A rebuild command recreates the index from saved files only. Keep the index under the Free tier's 50 MB: check its size after the first book; if it grows too large, stop storing a retrievable copy of the vectors, compress them, or use fewer embedding dimensions. Done check: delete the index, rebuild it, and no paid call is made.
6. **Question endpoint.** The API embeds the question, runs a hybrid search, and sends the top passages and the question to Claude, which answers with book and page citations. Important: Claude must answer only from the retrieved passages, and say so when they don't cover the question. Done check: a real question returns a cited answer, and the cited page contains the quoted idea.
7. **Test questions.** At least 20 questions with the expected book and page; a runner sends them all and reports how many answers cite the right passage. Keep the questions and expected answers in a plain file, not in code, so later phases can reuse them. Done check: the "done when" criteria above are met.

## Phase 2 - On Azure (ACA)
Goal: the library runs in Azure. Upload a PDF through the API; it is stored in
Blob storage, a Service Bus message starts the ingestion ACA Job (KEDA queue
scaling), and the API and worker run on ACA. Claude describes diagrams and
code listings through the Batches API, and those descriptions are searchable.
Managed identity and Key Vault replace keys; Bicep defines the data and
compute resource groups; ADO pipelines deploy.

Learning: ACA Jobs and long-running ACA apps, KEDA scaling from a queue, Blob
storage, managed identity, Key Vault, Bicep, deploying from ADO; Claude vision
and the Batches API. Azure comes this early so infrastructure learning is not
left to the end.

Done when:
- Uploading a PDF in Azure ends with the book searchable, with no manual step.
- Diagrams and code listings described by Claude show up in search results.
- The compute resource group can be deleted and recreated from Bicep, and the
  index rebuilt from saved data, with no repeated Document Intelligence,
  Claude or embedding calls.
- No keys in configuration in Azure; services use managed identity.

## Phase 3 - MCP server
Goal: a remote MCP server exposes the library (for example `search_library`
and `get_passage`) so Claude Code can use the books while the developer works.
Runs on ACA behind Entra authentication (OAuth).

Learning: the MCP protocol, designing tools for an agent to use, and OAuth on a
remote server. It also makes the library useful day to day, from inside
Claude Code.

Done when:
- Claude Code, connected to the deployed MCP server, answers questions from
  the books with citations.
- Unauthenticated calls are rejected.

## Phase 4 - Agents and sandbox
Goal: a research agent produces long, cited reports across the books and runs
code (book listings, experiments) in ACA dynamic sessions; it uses the Phase 3
MCP server as its library tool. A tutor generates quizzes from chapters and
grades answers against the source passages. This is the first phase with an
agent loop. The loop is Anthropic's (headless Claude Code, or the Claude Agent
SDK), never our own. Our code configures it: instructions, allowed tools (the
MCP server and the sandbox only), and limits on turns, time and cost. Which
one is decided at the start of this phase (see Decisions). Optional: rerun the
Phase 1 test questions through the agent and compare with the single-call
answers.

Learning: running a real agent: long runs, limits on turns, time and cost,
prompt injection from untrusted content, and running untrusted code safely.
The sandbox is part of the lesson, so Anthropic's server-side code execution
tool is not used. A managed sandbox (ACA dynamic sessions) comes first; our own
sandbox is built in Phase 5.

Done when:
- A research request produces a cited report end to end, including at least
  one code example run in the sandbox.
- Agent runs are limited by turns, time and cost.
- Sandboxed code has no network access and no secrets.
- The tutor produces a quiz and grades free-text answers with references to
  the source passages.

## Phase 5 - AKS
Goal: everything from Phases 2-4 runs on AKS. The sandbox becomes short-lived
isolated pods (Pod Sandboxing, network policies, resource limits); services
use workload identity; KEDA scales workers; ingress fronts the API and MCP
server; at least one stateful workload (a database) runs in the cluster.

Learning: Kubernetes on Azure: stateful workloads (persistent volumes,
backups), isolating untrusted code (Pod Sandboxing, network policies),
workload identity, KEDA, ingress. AKS is not here for load (there is one user);
it is here for state and isolation, which ACA hides. Do not drop this phase
because ACA would be enough to run the app.

Done when:
- All Phase 2-4 functions work on AKS.
- A sandbox pod cannot reach the network or the Kubernetes API.
- The cluster can be deleted and recreated from code, with data restored from
  the data resource group.

## Phase 6 - Expansion (wishlist)
Ideas to pick from once Phase 5 is done; goals and "done when" are set then.
- Text-to-SQL: an agent answers questions over the library's own data
  (catalog, reading progress, quiz scores, test results, token cost) through a
  read-only database user.
- Ops and cost investigator: a scheduled job with read-only Azure tools
  (Resource Graph, Cost Management, Log Analytics) that reports on the
  platform.
- Multi-agent: an orchestrator delegating to librarian, coder and critic
  agents running as separate services.
