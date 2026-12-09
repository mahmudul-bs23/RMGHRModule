---
document_id: DOC-CTX-001
title: Project Context and Constraints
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
  - aidlc/inception/00-intent-and-vision.md
---

# PROJECT_CONTEXT.md

## 1. Confirmed Context & Constraints

| Dimension | Current Status | Notes |
|---|---|---|
| **Industry / Domain** | Bangladesh Ready-Made Garments (RMG) | Subject to Bangladesh Labour Act, Rules, and applicable wage orders (requires legal verification at G2). |
| **Product Type** | HRMS (Human Resource Management System) | Deep domain discovery; intentionally basic, focused first release (MVP). |
| **Methodology** | AWS AI-DLC | Human-led, AI-executed with explicit approval gates (`G0`–`G9`). |
| **Primary Artifact Language** | English | — |
| **Target Backend Stack (PO Direction)** | **ASP.NET Core** | Stated by Product Owner on 2026-12-09. Recorded as a **Provisional Technology Constraint**; requirements during Inception remain technology-neutral until formal architecture sign-off at **G7**. |
| **Target Database (PO Direction)** | **Microsoft SQL Server (MSSQL)** | Stated by Product Owner on 2026-12-09. Recorded as a **Provisional Technology Constraint**; conceptual data model remains technology-neutral until **G7**. |

## 2. Knowns vs. Unknowns (As of Iteration 1 — Post-G0 Clarification)

### Known
- **Domain:** Bangladesh RMG factory HRMS.
- **Methodology:** AWS AI-DLC (human-led, AI-executed with gates `G0`–`G9`).
- **Target Stack (PO Constraint):** **ASP.NET Core** (`CON-001`) and **MSSQL** (`CON-002`), remaining technology-neutral in Inception requirements until Gate G7.
- **Tenancy & Scope (`Q-001`):** **Single factory (internal deployment)**.
- **MVP Boundary (`Q-002`):** **Option A — Foundation-First MVP**: Employee/Worker Master Records, Factory & Organization Structure, RBAC, and Basic Headcount Reports (Attendance, Leave, OT, Payroll deferred to Release 2+).
- **Target Factory Profile (`Q-003`):** **Medium factory (500–2,000 workers)** currently migrating from **Excel / manual registers**.
- **Hosting & Environment (`Q-004`):** **On-premises factory server** (Windows/Linux + local MSSQL + LAN biometric devices for future Release 2 integration).

### Unknown / Undecided (To Be Clarified via Grill-Me / Iteration 2)
- **SME & Legal Reviewer (`Q-005`):** Who will validate RMG domain rules (G1) and Bangladesh Labour Law / DIFE compliance (G2)?
- **UI Language:** English only, or Bangla + English (especially for worker-facing printouts/ID cards or floor supervisors)?
- **Organization Hierarchy:** Which exact levels does this factory use (Building, Floor, Department, Section, Production Line, Cost Center)?
- **Workforce Categories & IDs:** Worker vs. Staff categories, employee ID format/uniqueness, and rehire policy.
- **Excel Migration Scope:** How clean is the current Excel data (NID/Birth Cert duplicates, missing photos, historical job changes)?

## 3. Active Constraints for AI Agents

1. Keep all Inception requirements (`BR`, `PR`, `FR`, `DR`, `NFR`) **technology-neutral** (no ASP.NET Core or MSSQL-specific APIs/schemas in SRS or Conceptual Data Model).
2. Capture ASP.NET Core + MSSQL as **Constraint `CON-001` / `CON-002`** for downstream Architecture Decisions (`ADR` at Gate G7).
3. Do not proceed past **G0** until the Product Owner confirms the framing and answers the initial discovery questions.
