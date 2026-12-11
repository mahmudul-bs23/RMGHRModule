---
document_id: DOC-INC-000
title: Intent and Vision Framing Pack — Project 3 (Fleet and HR Letters)
version: 0.2
status: Under Review
owner_role: Product Owner
bmad_agent: Mary (Business Analyst — bmad-agent-analyst) & John (Product Manager — bmad-agent-pm)
created_date: 2026-12-09
last_updated: 2026-12-11
related_documents:
  - PROJECT_CONTEXT.md
  - aidlc-docs/inception/04-requirement-analysis/open-questions.md
---

# Intent and Vision Framing — Project 3: Fleet and HR Letters

> **Authoring BMAD Agent:** Mary (Business Analyst — `bmad-agent-analyst`) and John (Product Manager — `bmad-agent-pm`)

## 1. Working Product Intent

Build a reliable, multi-tenant **Fleet Compliance & HR Letters** module (`project-3`) for **Acme Logistics** (80 trucks, 110 drivers, 3 client companies, 1 depot) as a **C# / .NET** REST API (including a versioned mobile API for drivers) paired with an **Angular** web frontend.

The system prevents unsafe dispatches, guarantees reliable trip recording over unstable mobile networks, isolates every client company's data, and lets HR configure and dry-run bilingual (English and Bangla) warning letters without code releases.

## 2. Problem Statement

Acme Logistics currently faces four operational failures:
1. **Unsafe trips:** Trucks have left the depot with expired licences or expired insurance, leading to police stops and client retention risk.
2. **Duplicate trips on weak signal:** Drivers' phone clients retry on signal drops and create duplicate trip records.
3. **Manual, error-prone HR letters:** Warning letters are handwritten, late, sometimes duplicated, and English-only even though half of the 110 drivers read Bangla.
4. **Cross-client risk:** Records across 3 client companies must never leak across company boundaries.

## 3. Core Outcomes & Requirements Mapping

| ID | Brief Requirement | Target Outcome |
|---|---|---|
| `OBJ-001` | `01` Expiry blocking (Dhaka time) | Expired driver licence, vehicle registration, or insurance blocks assignment and trip start in `Asia/Dhaka` time. |
| `OBJ-002` | `02` Versioned mobile API & idempotency | Versioned driver trip endpoints ensure network retries never create a second trip. |
| `OBJ-003` | `03` Client company isolation | Every record belongs to one client company; no company can view or mutate another's data. |
| `OBJ-004` | `04` Data-driven HR letter rules | Rules stored as data trigger letters once per cool-down in the driver's language (English/Bangla) with mail failure retries. |
| `OBJ-005` | `05` Dry run | HR can dry-run any rule and inspect readable results without sending any email/letter. |
| `OBJ-006` | `06` Safe text-only templates | Letter templates are plain text with safe placeholder substitution and never execute as code. |

## 4. Technical & UI Constraints

- **CON-001 (Backend):** C# / .NET REST API + relational database + versioned mobile API + Swagger with examples + phone-friendly error payloads (one call per screen).
- **CON-002 (Frontend):** Angular web application showing the broader HR navigation menu where non-assigned modules are visible but non-clickable, and only **Project 3 (Fleet & HR Letters)** is clickable and functional.
- **CON-003 (Out of Scope):** No mobile app, no GPS tracking, no fuel management, no maintenance tracking, no bulk downloads.
- **CON-004 (Testing & Quality):** Every business rule and edge case has a named automated test; linters report zero issues.
