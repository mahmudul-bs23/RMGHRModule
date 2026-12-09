---
document_id: DOC-RA-OQ-001
title: Open Questions Register
version: 0.1
status: In Discovery
owner_role: Product Owner
created_date: 2026-12-09
last_updated: 2026-12-09
reviewers: []
approved_by: []
approval_date:
related_documents:
  - aidlc/inception/00-intent-and-vision.md
  - PROJECT_CONTEXT.md
---

# Open Questions Register

## [Q-001] Target Business Model & Tenancy Scope
- **Domain:** Factory & Organization
- **Why it matters:** Multi-company SaaS, single-group multi-factory, and single-factory internal deployments have fundamentally different data isolation, employee transfer, ID uniqueness, and configuration requirements.
- **Current understanding:** **Single factory (internal deployment)**.
- **Options:** (1) Single factory, (2) Multi-factory under one group/company, (3) Multi-tenant SaaS product for multiple RMG companies.
- **Evidence needed:** Product Owner decision.
- **Who can answer:** Product Owner
- **Impact if unresolved:** Cannot design organization hierarchy, employee ID uniqueness rules, or access scope.
- **Blocking?:** No (Resolved)
- **Status:** Resolved
- **Resolution:** Product Owner selected **Single factory (internal deployment)** on 2026-12-09.
- **Related IDs:** `CON-001`, `CON-002`

## [Q-002] Primary Business Pain & MVP Boundary
- **Domain:** Product Scope
- **Why it matters:** Determines whether MVP is strictly Employee Master & Org Structure (Option A) or must include Biometric Attendance & Shifts (Option B) or Leave/Payroll from Day 1.
- **Current understanding:** **Option A: Employee Master + Org Structure + RBAC + Basic Headcount Reports** (Attendance/Leave deferred to Release 2).
- **Options:** Option A (Master + Org + Reports), Option B (Master + Attendance/Shifts), Option C (Custom).
- **Evidence needed:** Product Owner confirmation of target factory's most urgent problem.
- **Who can answer:** Product Owner / HR Head
- **Impact if unresolved:** Risk of building the wrong first release or over-scoping MVP.
- **Blocking?:** No (Resolved)
- **Status:** Resolved
- **Resolution:** Product Owner selected **Option A** on 2026-12-09.
- **Related IDs:** `OBJ-001`, `OBJ-002`, `OBJ-003`

## [Q-003] Target Factory Scale & Current Systems
- **Domain:** Factory Profile & Migration
- **Why it matters:** A 400-worker knit factory using Excel has very different operational, performance, and migration needs than a 5,000-worker woven/denim factory migrating off an existing ERP + ZKTeco/Hikvision fleet.
- **Current understanding:** **Medium factory (500–2,000 workers) migrating from Excel / manual registers**.
- **Options:** Small (<500), Medium (500–2,000), Large (2,000–10,000+); Green-field vs. Excel vs. Legacy ERP migration.
- **Evidence needed:** Target pilot factory profile.
- **Who can answer:** Product Owner
- **Impact if unresolved:** Cannot size data migration, performance NFRs, or operational workflows.
- **Blocking?:** No (Resolved)
- **Status:** Resolved
- **Resolution:** Product Owner selected **Medium (500–2,000 workers) — migrating from Excel/manual registers** on 2026-12-09.
- **Related IDs:** —

## [Q-004] Deployment Environment, Client UX & Connectivity
- **Domain:** Operations & Environment
- **Why it matters:** RMG factories often have unreliable internet on production floors, local-network biometric devices, and shared HR/time-office terminals. Knowing whether ASP.NET Core + MSSQL will run on-prem (Windows/Linux server at the factory) or in the cloud (AWS/Azure) shapes integration and offline constraints.
- **Current understanding:** **On-premises factory server (Windows/Linux + local MSSQL + LAN biometric devices)**; UI language (English vs. Bangla) still open.
- **Options:** On-premises factory server, Cloud (AWS/Azure), Hybrid (local attendance collector + cloud HRMS).
- **Evidence needed:** PO decision on hosting & UI language (English only vs. English + Bangla).
- **Who can answer:** Product Owner / IT Admin
- **Impact if unresolved:** Blocks operational constraints and biometric sync assumptions.
- **Blocking?:** Partially (Hosting resolved; UI language open)
- **Status:** Partially Resolved
- **Resolution:** Hosting resolved as **On-premises factory server** on 2026-12-09. UI language remains open.
- **Related IDs:** `CON-001`, `CON-002`

## [Q-005] SME & Legal/Compliance Reviewer Availability
- **Domain:** Governance & Legal
- **Why it matters:** AI-DLC requires human validation at G1 (Domain) and G2 (Bangladesh Labour Law / Wage Orders / DIFE compliance).
- **Current understanding:** Unknown who will validate domain rules and legal interpretations.
- **Options:** PO acts as SME, external RMG HR consultant, factory HR/Compliance Manager.
- **Evidence needed:** Named role/owner for G1 and G2 sign-offs.
- **Who can answer:** Product Owner
- **Impact if unresolved:** Legal-dependent requirements will remain `Blocked`.
- **Blocking?:** No (for G0), Yes (for G2)
- **Status:** Open
- **Resolution:** Pending
- **Related IDs:** `CON-003`
