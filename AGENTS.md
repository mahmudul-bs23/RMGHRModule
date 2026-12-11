---
document_id: DOC-AGENTS-001
title: Persistent AI Agent Instructions
version: 0.2
status: Draft
owner_role: Product Owner
created_date: 2026-12-09
last_updated: 2026-12-11
reviewers: []
approved_by: []
approval_date:
related_documents:
  - PROJECT_CONTEXT.md
  - README.md
  - aidlc-docs/workflow/lifecycle-plan.md
---

# AGENTS.md — Persistent Operating Rules for AI Agents

All AI agents working in this repository must follow these persistent operating rules and the ERP domain project assessment standards.

## 1. Assessment & Operating Rules

1. **Plan before code (no premature coding):** Write the plan, requirements, architecture, and ERD before writing application code, database schemas, or Docker/infrastructure files. Wait for Gate G7 approval before Construction.
2. **Documentation home (`aidlc-docs/`):** All requirements, design documents, stories, and Q&A go in `aidlc-docs/`. Architecture diagrams and the database ERD go in `aidlc-docs/inception/application-design/`.
3. **No blank answers:** Every question in `aidlc-docs/` must have an explicit answer. A blank answer counts as missing.
4. **BMAD agent attribution:** Every business document in `aidlc-docs/` must explicitly name the BMAD agent that authored it (e.g., Mary — Business Analyst, John — Product Manager, Sofia — Product Owner, Winston — Architect).
5. **Document open brief decisions in SRS:** Anything the project brief leaves open ("You decide") must be decided explicitly, with both the choice and the rationale recorded in the SRS.
6. **Do not invent business facts:** Clearly label facts, assumptions (`ASM-###`), and open questions (`Q-###`).
7. **Multi-tenant client isolation:** Never allow data to cross between client companies. Every tenant-scoped record belongs to one client company and must be isolated in queries, APIs, and tests.
8. **Observable, testable rules & edge cases:** Every business rule and edge case gets an automated test named after the case. Linters must report zero warnings/errors.
9. **Git & commit hygiene:**
   - Start every commit message with a Conventional Commit type: `feat`, `fix`, `refactor`, `docs`, `test`, or `chore`.
   - **Never** add an AI tool as co-author in commits.
   - **Never** commit passwords, API keys, tokens, or AI tool folders/skills/settings (`.agents/`, `.agent/`, `_bmad/`, `skills-lock.json`, etc.).
   - Place a `.dockerignore` beside every `Dockerfile` so images never hold `.git` history or secrets.
10. **Scope discipline:** Keep only Project 3 (Fleet and HR letters) functional; in the Angular UI, show other HR navigation menu items as visible but non-clickable/disabled. Exclude out-of-scope features (mobile app, GPS tracking, fuel, maintenance, bulk downloads).
11. **Data privacy:** Never use real employee/driver personal data in prompts, sample datasets, tests, or prototypes. Use synthetic data only.

## 2. Identifier Conventions

| Artifact | Pattern | Example |
|---|---|---|
| Business Requirement | `BR-###` | `BR-001` |
| Stakeholder Requirement | `STK-###` | `STK-001` |
| Product Requirement | `PR-###` | `PR-001` |
| Functional Requirement | `FR-[AREA]-###` | `FR-FLT-001` |
| Non-Functional Requirement | `NFR-[AREA]-###` | `NFR-SEC-001` |
| Business Rule | `BRL-[AREA]-###` | `BRL-EXP-001` |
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
