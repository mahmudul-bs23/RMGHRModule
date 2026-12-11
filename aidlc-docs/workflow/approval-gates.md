---
document_id: DOC-WF-002
title: Human Approval Gates Register — Project 3
version: 0.2
status: Draft
owner_role: Product Owner
bmad_agent: Sofia (Product Owner — bmad-agent-po)
created_date: 2026-12-09
last_updated: 2026-12-11
related_documents:
  - aidlc-docs/workflow/lifecycle-plan.md
---

# Human Approval Gates

> **Authoring BMAD Agent:** Sofia (Product Owner — `bmad-agent-po`)

A gate is **not** passed merely because files exist. Each gate requires completeness/consistency review and explicit human sign-off.

| Gate | Stage / Deliverable | Required Human Decision | Status | Approver | Date |
|---|---|---|---|---|---|
| **G0** | Project framing | Confirm Project 3 scope (Acme Logistics Fleet & HR Letters), C# / .NET + Angular stack, and out-of-scope boundaries | `Under Review` | — | — |
| **G1** | Domain discovery | Confirm Acme Logistics fleet, driver, client company, and HR letter domain model | `Pending` | — | — |
| **G2** | Open decisions | Confirm all "You decide" items (Dhaka expiry boundary, rule syntax/conflict prevention, cool-down & deduplication) | `Pending` | — | — |
| **G3** | BRD baseline | Approve business objectives, scope, stakeholders, business requirements | `Pending` | — | — |
| **G4** | PRD baseline | Approve personas, capabilities, API/UI behavior, priorities | `Pending` | — | — |
| **G5** | SRS baseline | Approve functional, data, interface, security, NFRs, and "You decide" rationales ([SRS.md](../inception/SRS.md)) | `Under Review` | — | — |
| **G6** | Backlog baseline | Approve epics, stories, dependencies, acceptance criteria | `Pending` | — | — |
| **G7** | Architecture & ERD | Approve `aidlc-docs/inception/application-design/` ([architecture.md](../inception/application-design/architecture.md) & [erd.md](../inception/application-design/erd.md)) for C# / .NET + Angular | `Under Review` | — | — |
| **G8** | Construction unit | Approve design, implementation, and named rule/edge-case tests for each Unit of Work | `Pending` | — | — |
| **G9** | Release readiness | Verify zero linter issues, passing tests, README setup/run/test docs, and repo hygiene before push | `Pending` | — | — |
