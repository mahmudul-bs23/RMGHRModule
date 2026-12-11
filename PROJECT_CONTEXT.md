---
document_id: DOC-CTX-001
title: Project Context and Constraints — Project 3 (Fleet and HR Letters)
version: 0.2
status: Draft
owner_role: Product Owner
created_date: 2026-12-09
last_updated: 2026-12-11
reviewers: []
approved_by: []
approval_date:
related_documents:
  - AGENTS.md
  - README.md
  - aidlc-docs/inception/00-intent-and-vision.md
---

# PROJECT_CONTEXT.md

## 1. Assigned Project & Context

| Dimension | Current Status | Notes |
|---|---|---|
| **Assigned Module** | **Project 3 — Fleet and HR letters** (`project-3`) | Part of the HR Module assessment; other HR nav menu items are shown in the UI as visible but non-clickable. |
| **Client / Organization** | **Acme Logistics** | 80 trucks, 110 drivers, 3 client companies, 1 depot. |
| **Target Users** | Fleet managers, HR officers, and drivers (via versioned mobile API) | No native mobile app; drivers consume a versioned mobile REST API. |
| **Time Zone** | `Asia/Dhaka` (Dhaka time) | Expiry checks for licence, registration, and insurance evaluate in Dhaka time. |
| **Languages** | English and Bangla | Half the drivers read Bangla; warning/HR letters must support both languages accurately. |
| **Methodology** | AI-DLC + BMAD | Human-led, AI-executed with explicit gates (`G0`–`G9`). Every business doc names its BMAD agent. |
| **Backend Stack** | **C# / .NET** REST API + **MSSQL (EF Core)** | No Docker; includes versioned mobile API for drivers, JWT Bearer auth (`Role`, `ClientCompanyId`), and Swagger with examples. |
| **Frontend Stack** | **Angular** | Admin/HR/Fleet web UI with non-clickable placeholders for non-assigned HR nav items. |

## 2. Core Functional Requirements (From Project Brief)

1. **Compliance Blocking (`01`):** An expired licence, registration, or insurance blocks assignment and trip start, evaluated in Dhaka time (`Asia/Dhaka`).
2. **Idempotent Versioned Mobile API (`02`):** Trips are submitted through a versioned mobile API; a network retry never creates a second trip.
3. **Client Company Isolation (`03`):** Every record belongs to one client company, and no client company can see another's data.
4. **Data-Driven HR Letter Rules (`04`):** HR rules saved as data send a letter once per cool-down, in the driver's language (English or Bangla), and retry if mail delivery fails.
5. **Rule Dry Run (`05`):** Any HR letter rule can be dry-run, returning readable, actionable output without sending any letter.
6. **Safe Text-Only Templates (`06`):** Letter templates are plain text/placeholders and never execute as code.

## 3. Open Design Decisions ("You Decide" — To Be Recorded with Rationale in SRS)

- **Expiry boundary:** What "expires today" means in Dhaka time (`Asia/Dhaka`).
- **Rule authoring & conflict prevention:** How a rule is written, validated, and kept from clashing with another rule.
- **Cool-down & deduplication:** How long the cool-down period is and what counts as the same letter.

## 4. Explicit Out-of-Scope Items

- Mobile application (only the versioned mobile backend API is built)
- GPS tracking
- Fuel management
- Vehicle maintenance
- Bulk downloads

## 5. Active Constraints for AI Agents

1. Keep all documentation under `aidlc-docs/` (and architecture + ERD under `aidlc-docs/inception/application-design/`).
2. Name the authoring BMAD agent in every business document.
3. Leave no blank answers in `aidlc-docs/`.
4. Do not write application code before Inception requirements, architecture, ERD, and Gate G7 are approved.
