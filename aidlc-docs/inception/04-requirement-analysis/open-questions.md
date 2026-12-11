---
document_id: DOC-RA-OQ-001
title: Open Questions Register — Project 3 (Fleet and HR Letters)
version: 0.3
status: Approved
owner_role: Product Owner
bmad_agent: Mary (Business Analyst — bmad-agent-analyst)
created_date: 2026-12-09
last_updated: 2026-12-11
related_documents:
  - PROJECT_CONTEXT.md
  - aidlc-docs/inception/00-intent-and-vision.md
---

# Open Questions Register

> **Authoring BMAD Agent:** Mary (Business Analyst — `bmad-agent-analyst`)  
> **Rule:** Every question in `aidlc-docs/` must have an explicit answer (no blank answers).

## [Q-001] Target Backend, Database, Frontend, and Deployment Setup
- **Question:** Which backend, database, frontend, and local hosting approach will be used for Project 3?
- **Answer:** **C# / .NET** REST API + versioned mobile API + Swagger with examples, **Microsoft SQL Server (MSSQL)** with **Entity Framework Core** (**without Docker**), and **Angular** for the web frontend (with non-assigned HR nav menu items visible but non-clickable).
- **Status:** Resolved (Confirmed by Product Owner on 2026-12-11).

## [Q-002] What does "expires today" mean in Dhaka time? ("You decide")
- **Question:** When a driver's licence, vehicle registration, or insurance has an expiry date equal to today's date in `Asia/Dhaka` (UTC+06:00), is it valid until end of day or already blocked?
- **Answer:** **Valid through end of expiry day (`23:59:59 Asia/Dhaka`)** — a document is blocked only when `ExpiryDate < today (Asia/Dhaka)`. A document expiring today remains valid until `23:59:59` Dhaka time and becomes expired at `00:00:00` the next day.
- **Status:** Resolved (Confirmed by Product Owner on 2026-12-11; rationale to be documented in SRS).

## [Q-003] How is an HR letter rule written, validated, and kept from clashing with another? ("You decide")
- **Question:** How should HR define data-driven letter rules without code deployments or conflicting rules?
- **Answer:** **Structured rule fields with priority ordering** (`TriggerType`, `DaysThreshold`, `DocumentType`, `TemplateId`, `Priority`, `CooldownDays`, `IsActive`). Rules are validated on save (required fields, valid trigger/template references, non-negative cooldown, safe text-only template placeholders), with **no save-time overlap block**; if multiple active rules match, **highest priority wins** deterministically.
- **Status:** Resolved (Confirmed by Product Owner on 2026-12-11; rationale to be documented in SRS).

## [Q-004] How long is the cool-down, and what counts as the same letter? ("You decide")
- **Question:** How does the system prevent duplicate warning letters while still allowing legitimate follow-ups?
- **Answer:** **Default 7-day cool-down** (configurable per rule via `CooldownDays`), deduplicated by the composite key **`(ClientCompanyId, DriverId, RuleId, DocumentType)`**. Within the cool-down window, a repeat trigger for the same client company, driver, rule, and document type is suppressed as the same letter; different rules or different document types remain independent.
- **Status:** Resolved (Confirmed by Product Owner on 2026-12-11; rationale to be documented in SRS).

## [Q-005] Authentication and Client-Company Isolation Mechanism
- **Question:** How should authentication and tenant isolation be enforced across the web API and versioned mobile API?
- **Answer:** **JWT Bearer authentication** carrying `Role` (`FleetManager`, `HrOfficer`, `Driver`) and `ClientCompanyId` claims, enforced globally across all endpoints and database queries (EF Core global query filters + authorization policies) so no client company can access another company's records.
- **Status:** Resolved (Confirmed by Product Owner on 2026-12-11).

## [Q-006] Mobile API Versioning and Trip Idempotency Key
- **Question:** How should the versioned mobile API and trip retry idempotency key be structured?
- **Answer:** **URL path versioning (`/api/v1/mobile/...`)** paired with an **`Idempotency-Key` request header** stored per `(ClientCompanyId, DriverId, IdempotencyKey)` so network retries return the original trip response without creating a duplicate trip.
- **Status:** Resolved (Confirmed by Product Owner on 2026-12-11).

## [Q-007] Email Delivery and Failure Retry Strategy
- **Question:** How should HR letter email sending and failure retries work in .NET without Docker?
- **Answer:** **Database outbox table + .NET `BackgroundService` retry worker** (3 retry attempts with exponential backoff) backed by configurable **SMTP** in production and a **dev sink** for local development/testing.
- **Status:** Resolved (Confirmed by Product Owner on 2026-12-11).

## [Q-008] Angular Navigation Menu Scope
- **Question:** Which non-clickable HR navigation menu items should appear in the Angular sidebar alongside the active Fleet & HR Letters module?
- **Answer:** **Minimal sidebar:** `Employees`, `Attendance`, `Payroll` (visible, disabled/non-clickable) + **`Fleet & HR Letters`** (active/clickable).
- **Status:** Resolved (Confirmed by Product Owner on 2026-12-11).
