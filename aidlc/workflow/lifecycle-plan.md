---
document_id: DOC-WF-001
title: AI-DLC Lifecycle Plan
version: 0.1
status: Draft
owner_role: Product Owner
created_date: 2026-12-09
last_updated: 2026-12-09
reviewers: []
approved_by: []
approval_date:
related_documents:
  - RMG_HRMS_AWS_AIDLC_Agent_Instructions.md
  - aidlc/workflow/approval-gates.md
---

# AI-DLC Lifecycle Plan

## Phase A: Inception (Current Phase)

| Iteration | Focus | Key Deliverables | Gate | Status |
|---|---|---|---|---|
| **Iteration 1** | Frame the product | `README.md`, `AGENTS.md`, `PROJECT_CONTEXT.md`, `00-intent-and-vision.md`, initial `open-questions.md` | **G0** | `In Progress` |
| **Iteration 2** | Discover factory context | `01-stakeholder-register.md`, `domain-capability-map.md`, `personas.md`, `domain-glossary.md` | **G1** | `Pending` |
| **Iteration 3** | Discover core HR workflows | `factory-processes.md`, `discovery-evidence.md` | — | `Pending` |
| **Iteration 4** | Legal & compliance evidence | `legal-research-register.md`, `compliance-open-questions.md` | **G2** | `Pending` |
| **Iteration 5** | Requirement analysis | `requirements-analysis.md`, `business-rules.md`, registers (assumptions, decisions, risks, dependencies) | — | `Pending` |
| **Iteration 6** | Product & software documentation | `BRD.md` (G3), `PRD.md` (G4), `SRS.md` (G5), `epics.md`, `user-stories.md`, `acceptance-criteria.md`, `prioritization.md` (G6) | **G3–G6** | `Pending` |
| **Iteration 7** | Validation & traceability | `conceptual-data-model.md`, `data-dictionary.md`, `role-permission-matrix.md`, `requirements-traceability-matrix.md`, `test-scenario-catalogue.md`, Inception Exit Report | — | `Pending` |

## Phase B: Construction (Blocked until Inception + G7)

| Iteration | Focus | Key Deliverables | Gate | Status |
|---|---|---|---|---|
| **Iteration 8** | Technology & architecture | ADRs (ASP.NET Core + MSSQL architecture, hosting, auth, biometric integration) | **G7** | `Blocked` |
| **Construction Units** | Iterative build | Functional design, NFR design, implementation, tests per AI-DLC Unit of Work | **G8** | `Blocked` |

## Phase C: Operations (Blocked until Construction complete)

| Stage | Focus | Key Deliverables | Gate | Status |
|---|---|---|---|---|
| **Release & Ops** | Go-live & support | `release-plan.md`, runbooks, monitoring, training, feedback loop | **G9** | `Blocked` |
