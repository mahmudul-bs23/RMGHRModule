---
document_id: DOC-WF-001
title: AI-DLC Lifecycle Plan — Project 3 (Fleet and HR Letters)
version: 0.2
status: Draft
owner_role: Product Owner
bmad_agent: Sofia (Product Owner — bmad-agent-po)
created_date: 2026-12-09
last_updated: 2026-12-11
related_documents:
  - AGENTS.md
  - PROJECT_CONTEXT.md
  - aidlc-docs/workflow/approval-gates.md
---

# AI-DLC Lifecycle Plan

> **Authoring BMAD Agent:** Sofia (Product Owner — `bmad-agent-po`)

## Phase A: Inception (Current Phase)

| Iteration | Focus | Key Deliverables | Gate | Status |
|---|---|---|---|---|
| **Iteration 1** | Frame Project 3 | `README.md`, `AGENTS.md`, `PROJECT_CONTEXT.md`, `aidlc-docs/inception/00-intent-and-vision.md`, `open-questions.md` | **G0** | `In Progress` |
| **Iteration 2** | Domain discovery | `stakeholders.md`, `personas.md`, `domain-glossary.md` | **G1** | `Pending` |
| **Iteration 3** | Requirement analysis & "You decide" choices | `requirements-analysis.md`, `business-rules.md`, answered `open-questions.md` | **G2** | `Pending` |
| **Iteration 4** | Product & software documentation | `BRD.md` (G3), `PRD.md` (G4), `SRS.md` (G5, including all "You decide" choices & rationale), epics/stories/ACs (G6) | **G3–G6** | `Pending` |
| **Iteration 5** | Application & data design | Architecture diagram & Database ERD in `aidlc-docs/inception/application-design/`, test scenario catalogue | **G7** | `Pending` |

## Phase B: Construction (Blocked until Inception + G7)

| Iteration | Focus | Key Deliverables | Gate | Status |
|---|---|---|---|---|
| **Construction Units** | Backend (C# / .NET) & Frontend (Angular) | REST API + versioned mobile API + Swagger, Angular UI (Project 3 active, other HR nav items disabled), unit/integration tests per rule & edge case, zero linter issues, `.dockerignore` beside every `Dockerfile` | **G8** | `Blocked` |

## Phase C: Operations (Blocked until Construction complete)

| Stage | Focus | Key Deliverables | Gate | Status |
|---|---|---|---|---|
| **Release & Ops** | Final verification & handoff | Complete `README.md` setup/run/test instructions, final lint/test pass, public repo check, push before deadline | **G9** | `Blocked` |
