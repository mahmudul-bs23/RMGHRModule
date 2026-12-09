---
document_id: DOC-INC-000
title: Intent and Vision Framing Pack (Gate G0)
version: 0.1
status: Under Review
owner_role: Product Owner
created_date: 2026-12-09
last_updated: 2026-12-09
reviewers: []
approved_by: []
approval_date:
related_documents:
  - PROJECT_CONTEXT.md
  - aidlc/inception/04-requirement-analysis/open-questions.md
---

# Intent and Vision Framing (Iteration 1 / Gate G0)

## 1. Working Product Intent

Build a practical, configurable Human Resource Management System (HRMS) for Bangladesh Ready-Made Garments (RMG) factories that enables authorized HR and factory personnel to maintain accurate employee/worker records and run foundational workforce operations with traceable, auditable processes.

The product strategy is **deep domain understanding, intentionally basic first release**: understand the full RMG HR landscape (factory hierarchy, worker vs. staff distinctions, biometric attendance, shifts, leave, overtime, compliance, payroll dependencies) without turning the first release into an unmanageable ERP.

## 2. Candidate Problem Statement (To Be Validated at G0)

Bangladesh RMG factories often manage thousands of workers across multiple buildings, floors, departments, and production lines using disconnected spreadsheets, legacy desktop tools, or rigid generic HR software. This leads to:
- Duplicate or inconsistent employee master records and identity tracking issues.
- Limited real-time visibility into active manpower by floor, line, or category.
- Manual, error-prone consolidation of attendance exceptions, leave balances, and management reports.
- Weak audit trails for sensitive employee changes and compliance inspections.

## 3. Candidate Product Goals (Unapproved Hypotheses)

| Goal ID | Candidate Goal | Proposed Success Measure (TBD) |
|---|---|---|
| `OBJ-001` | Reduce duplicate and inconsistent employee records | % reduction in duplicate IDs / missing mandatory fields |
| `OBJ-002` | Improve visibility into factory manpower | Time to generate accurate headcount by line/section/shift |
| `OBJ-003` | Make attendance exceptions and leave balances traceable | Time to resolve daily exceptions / 100% auditability |
| `OBJ-004` | Establish auditable HR records for management & compliance | Audit trail coverage for sensitive record changes |
| `OBJ-005` | Provide a clean foundation for future OT, payroll & compliance modules | Modular boundary readiness without rework |

## 4. Known Constraints

- **CON-001 (Technology Direction — Backend):** Product Owner intends to use **ASP.NET Core**. (Recorded as a constraint for G7 Architecture; Inception artifacts remain technology-neutral.)
- **CON-002 (Technology Direction — Database):** Product Owner intends to use **Microsoft SQL Server (MSSQL)**. (Recorded as a constraint for G7 Architecture; conceptual data models remain technology-neutral.)
- **CON-003 (Legal Validation):** No Bangladesh labour law formula or compliance claim may be treated as final without authoritative source citation and qualified human review (Gate G2).
- **CON-004 (Data Privacy):** No real employee personal data may be used in AI prompts, sample datasets, or test environments.

## 5. Candidate Scope Options (To Be Decided at G0/G1)

- **Option A — Foundation-First MVP:** Factory/org setup, Employee/Worker master records, classification & job assignment, employment status/history, basic document metadata, RBAC, search/lists, basic headcount reports, audit trail. (Attendance, Leave, OT, Payroll deferred to Release 2+.)
- **Option B — Foundation + Core Attendance MVP:** Option A plus shift assignment, biometric punch import, daily attendance processing, exception correction, and monthly attendance summary.
- **Option C — Custom MVP:** Defined by Product Owner based on the most urgent factory pain point.

## 6. Gate G0 Approval Checklist

To pass **G0 — Project Framing**, the Product Owner must confirm:
1. Target factory profile and tenancy model (single factory vs. multi-factory vs. SaaS).
2. Primary pain point driving this project and preferred MVP scope option (A, B, or C).
3. Confirmation of `CON-001` / `CON-002` (ASP.NET Core + MSSQL) and hosting/deployment context.
4. Who will act as the RMG Domain SME and Legal/Compliance reviewer.
