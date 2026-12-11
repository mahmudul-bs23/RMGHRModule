# Product Requirements Document (PRD) — Project 3: Fleet and HR Letters

BMAD agent: John (Product Manager)

## 1. Product Vision
Deliver a clean, API-first **Fleet & HR Letters** module (`project-3`) for Acme Logistics where the REST API (documented via Swagger with examples and phone-friendly error envelopes) is the core product, paired with a focused Angular management UI.

## 2. Core Product Capabilities

| Capability ID | Capability | Key Behavior | Priority |
|---|---|---|---|
| `PR-001` | Dhaka-Time Compliance Guard | Blocks assignment and trip start when `ExpiryDate < today (Asia/Dhaka)` for licence, registration, or insurance. Valid through `23:59:59` on the expiry day. | Must Have |
| `PR-002` | Versioned Idempotent Mobile API | `/api/v1/mobile/assignment` (one call per screen) and `/api/v1/mobile/trips` with `Idempotency-Key` header; retries return the original trip response. | Must Have |
| `PR-003` | Multi-Tenant Isolation | JWT `ClientCompanyId` claim + EF Core global query filters isolate all 3 client companies; cross-tenant access returns `404`. | Must Have |
| `PR-004` | Data-Driven HR Letter Rules | Structured rule fields with deterministic `Priority` ordering and a 7-day default cool-down keyed by `(ClientCompanyId, DriverId, RuleId, DocumentType)`. | Must Have |
| `PR-005` | Bilingual Letters & Retry Outbox | Renders in driver's `PreferredLanguage` (`en` / `bn`); `BackgroundService` retries failed mail up to 3 times with exponential backoff. | Must Have |
| `PR-006` | Rule Dry Run | `POST /api/hr/rules/{id}/dry-run` returns readable, actionable previews without persisting to outbox or sending mail. | Must Have |
| `PR-007` | Safe Text-Only Templates | Allowlisted `{{placeholder}}` substitution; code/script syntax is never executed. | Must Have |
| `PR-008` | Scoped Angular Web UI | Sidebar shows `Employees`, `Attendance`, `Payroll` (disabled/non-clickable) and `Fleet & HR Letters` (active). | Must Have |

## 3. User Experience Expectations
- Errors returned by the API are readable directly on a mobile screen (`code`, `message`, `details`, `traceId`).
- Lists support pagination, sorting, and filtering.
- Bangla and English text work seamlessly from input and DB storage (`NVARCHAR`) to email/preview output.
