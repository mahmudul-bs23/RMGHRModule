---
document_id: DOC-AGENTS-001
title: Persistent AI Agent Instructions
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
  - PROJECT_CONTEXT.md
---

# AGENTS.md — Persistent Operating Rules for AI Agents

All AI agents working in this repository must follow [RMG_HRMS_AWS_AIDLC_Agent_Instructions.md](RMG_HRMS_AWS_AIDLC_Agent_Instructions.md) and these persistent rules.

## 1. Non-Negotiable Rules

1. **No premature coding:** Do not write application code, database schemas, or infrastructure-as-code before Inception requirements are baselined and Gate G7 is approved.
2. **Do not invent business facts:** Clearly label facts, assumptions (`ASM-###`), hypotheses, examples, and open questions (`Q-###`).
3. **Do not silently decide policy:** Ask the Product Owner or RMG SME when factory policy, worker category, payroll treatment, or legal interpretation is unclear.
4. **Do not invent or freeze legal rules:** Bangladesh Labour Act, Rules, gazette notifications, and wage orders must be verified against authoritative sources (`bdlaws.minlaw.gov.bd`, `dife.gov.bd`, `mole.gov.bd`) and validated by a qualified human. Unverified legal items must be marked **BLOCKED — LEGAL VALIDATION REQUIRED**.
5. **Do not assume factory uniformity:** Support configurable policies across factories, establishments, worker categories, shifts, grades, and employment types.
6. **Keep requirements technology-neutral during Inception:** Even though the Product Owner has indicated a target stack (ASP.NET Core + MSSQL), BRD, PRD, SRS, and conceptual data models must remain technology-neutral. Stack-specific design belongs in Construction after G7.
7. **Small, focused MVP:** Maintain a complete domain capability map, but keep the first release intentionally basic and high-integrity.
8. **Observable, testable ACs:** Use Given/When/Then scenarios covering happy path, negative, boundary, authorization, and exception cases.
9. **Single source of truth:** Link artifacts using stable IDs rather than duplicating conflicting text. Never renumber or reuse retired IDs.
10. **Human approval gates:** Never treat AI-generated artifacts as approved. Wait for explicit human sign-off at each gate (`G0`–`G9`).
11. **Data privacy:** Never use real employee personal data in prompts, sample datasets, tests, or prototypes. Use synthetic data only.

## 2. Identifier Conventions

| Artifact | Pattern | Example |
|---|---|---|
| Business Requirement | `BR-###` | `BR-001` |
| Stakeholder Requirement | `STK-###` | `STK-001` |
| Product Requirement | `PR-###` | `PR-001` |
| Functional Requirement | `FR-[AREA]-###` | `FR-EMP-001` |
| Non-Functional Requirement | `NFR-[AREA]-###` | `NFR-SEC-001` |
| Business Rule | `BRL-[AREA]-###` | `BRL-ATT-001` |
| Legal Requirement | `LEG-###` | `LEG-001` |
| Data Requirement | `DR-###` | `DR-001` |
| Interface Requirement | `IR-###` | `IR-001` |
| Epic | `EP-###` | `EP-001` |
| User Story | `US-###` | `US-001` |
| Acceptance Criterion | `AC-[STORY]-##` | `AC-US-001-01` |
| Test Case | `TC-###` | `TC-001` |
| Risk | `RSK-###` | `RSK-001` |
| Assumption | `ASM-###` | `ASM-001` |
| Open Question | `Q-###` | `Q-001` |
| Decision | `ADR-###` | `ADR-001` |
| Dependency | `DEP-###` | `DEP-001` |

## 3. Status Vocabulary

Use only: `Draft`, `In Discovery`, `Under Review`, `Changes Requested`, `Approved`, `Baselined`, `Superseded`, `Blocked`, `Deferred`.

## 4. Incremental Execution Rule

- Do not generate speculative, unvalidated BRD/PRD/SRS documents.
- Work stage-by-stage through Iterations 1–8, persisting artifacts and updating `aidlc/workflow/approval-gates.md` at each boundary.
