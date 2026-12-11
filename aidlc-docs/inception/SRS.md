---
document_id: DOC-SRS-001
title: Software Requirements Specification (SRS) — Project 3 (Fleet and HR Letters)
version: 0.1
status: Under Review
owner_role: Product Owner
bmad_agent: Mary (Business Analyst — bmad-agent-analyst) & John (Product Manager — bmad-agent-pm)
created_date: 2026-12-11
last_updated: 2026-12-11
related_documents:
  - PROJECT_CONTEXT.md
  - aidlc-docs/inception/00-intent-and-vision.md
  - aidlc-docs/inception/04-requirement-analysis/open-questions.md
  - aidlc-docs/inception/application-design/architecture.md
  - aidlc-docs/inception/application-design/erd.md
---

# Software Requirements Specification (SRS) — Project 3: Fleet and HR Letters

> **Authoring BMAD Agents:** Mary (Business Analyst — `bmad-agent-analyst`) & John (Product Manager — `bmad-agent-pm`)

## 1. Introduction

### 1.1 Purpose
This SRS defines the functional, business-rule, data, security, interface, and non-functional requirements for **Acme Logistics — Project 3: Fleet and HR Letters**, along with explicit choices and rationales for every open decision ("You decide") in the project brief.

### 1.2 System Context & Scale
- **Organization:** Acme Logistics (1 depot, 80 trucks, 110 drivers, 3 client companies).
- **Actors:**
  - `FleetManager`: Manages trucks, drivers, assignments, and compliance status for their client company.
  - `HrOfficer`: Authors bilingual letter templates and data-driven HR letter rules, runs dry runs, and monitors letter dispatch logs for their client company.
  - `Driver`: Authenticates via the versioned mobile REST API (`/api/v1/mobile/...`) to view their active assignment and start/complete trips.
- **Stack:** C# / .NET REST API + MSSQL (EF Core, no Docker) + Angular web UI.
- **Time Zone:** `Asia/Dhaka` (UTC+06:00) for all compliance expiry evaluations.
- **Languages:** English (`en`) and Bangla (`bn`).

### 1.3 Out of Scope
- Native mobile application (only the versioned mobile backend API is built)
- GPS tracking
- Fuel management
- Vehicle maintenance
- Bulk downloads

---

## 2. "You Decide" Design Choices & Rationales

Every open design question from the brief is resolved below and linked to [open-questions.md](file:///d:/ClientProject/RMGHRModule/aidlc-docs/inception/04-requirement-analysis/open-questions.md):

### 2.1 What "expires today" means (`Q-002`)
- **Decision:** **Inclusive through end of expiry day (`23:59:59 Asia/Dhaka`).** A document (driver licence, truck registration, or truck insurance) with `ExpiryDate == today (Asia/Dhaka)` remains **valid** on that calendar day and becomes **expired** at `00:00:00 Asia/Dhaka` the following day (`ExpiryDate < todayDhaka`).
- **Rationale:** Legal/regulatory certificates dated through a calendar day (e.g., valid until 11-Dec-2026) are legally valid until midnight of that date. Blocking on the morning of the expiry date would prematurely ground compliant trucks and drivers during active shifts, whereas evaluating `ExpiryDate < todayDhaka` using `TimeZoneInfo` (`Asia/Dhaka`) provides an exact, predictable cutoff that matches real-world certificate validity.

### 2.2 How a rule is written, validated, and kept from clashing (`Q-003`)
- **Decision:** **Structured rule fields with priority ordering.** Each HR letter rule is stored as structured data (`TriggerType`, `DocumentType`, `DaysThreshold`, `TemplateId`, `Priority`, `CooldownDays`, `IsActive`) rather than arbitrary scripts. Rules are validated on save (required fields, valid trigger/template reference within the same client company, `DaysThreshold >= 0`, `CooldownDays >= 1`, `Priority >= 1`, and template placeholder validation). Multiple active rules may exist without a save-time overlap block; when evaluating a driver/document, **highest `Priority` (lowest numeric rank or explicit highest priority integer—defined here as higher integer `Priority` wins, tie-broken by earliest `CreatedAtUtc`) wins deterministically**.
- **Rationale:** Structured fields prevent syntax errors and arbitrary code execution while letting HR configure thresholds without a code release. Priority-based deterministic resolution avoids frustrating HR with save-time overlap rejections when they want layered or fallback rules (e.g., urgent 0-day rule at Priority 100 overriding a 14-day warning rule at Priority 10).

### 2.3 How long the cool-down is, and what counts as the same letter (`Q-004`)
- **Decision:** **Default 7-day cool-down** (configurable per rule via `CooldownDays`, default `7`), deduplicated by the composite key **`(ClientCompanyId, DriverId, RuleId, DocumentType)`**.
- **Rationale:** A 7-day default prevents daily spam to drivers and HR inbox noise while ensuring unresolved expiries receive a weekly follow-up. Keying deduplication on `(ClientCompanyId, DriverId, RuleId, DocumentType)` ensures that two different document types (e.g., an expiring licence vs. expiring insurance) or two different rules do not suppress each other, while repeated evaluations of the same rule for the same driver and document within the cool-down window count as the same letter and are suppressed.

---

## 3. Functional Requirements

### 3.1 Compliance & Expiry Blocking (`FR-FLT`)
- **`FR-FLT-001` (Truck & Driver Management):** Fleet managers can create, view, and update trucks (`RegistrationNumber`, `RegistrationExpiryDate`, `InsuranceExpiryDate`) and drivers (`FullName`, `Email`, `PreferredLanguage`, `LicenceNumber`, `LicenceExpiryDate`) scoped to their client company.
- **`FR-FLT-002` (Assignment Expiry Guard):** Creating or activating a truck-driver assignment must check `Driver.LicenceExpiryDate`, `Truck.RegistrationExpiryDate`, and `Truck.InsuranceExpiryDate` against `today` in `Asia/Dhaka`. If any `ExpiryDate < todayDhaka`, assignment is **blocked** with HTTP `422 Unprocessable Entity` and a clear, actionable error listing every expired document.
- **`FR-FLT-003` (Trip Start Expiry Guard):** Starting a trip (via web or mobile API) must re-verify all three expiry dates in `Asia/Dhaka` at trip-start time (even if the assignment was created earlier when valid). If any document is now expired (`ExpiryDate < todayDhaka`), trip start is **blocked** with HTTP `422` and phone-friendly error details.

### 3.2 Versioned Mobile API & Trip Idempotency (`FR-MOB`)
- **`FR-MOB-001` (Versioned Endpoints):** Driver mobile endpoints are exposed under `/api/v1/mobile/...` (e.g., `GET /api/v1/mobile/assignment`, `POST /api/v1/mobile/trips`, `POST /api/v1/mobile/trips/{id}/complete`).
- **`FR-MOB-002` (One Call Per Screen):** `GET /api/v1/mobile/assignment` returns the driver's active assignment, truck summary, and compliance status in a single response payload.
- **`FR-MOB-003` (Idempotent Trip Creation):** `POST /api/v1/mobile/trips` requires an `Idempotency-Key` header. The key is persisted per `(ClientCompanyId, DriverId, IdempotencyKey)`. If a network retry sends the same `Idempotency-Key`, the API returns the original `201 Created` / `200 OK` trip payload without creating a second trip. Missing `Idempotency-Key` returns HTTP `400 Bad Request`.
- **`FR-MOB-004` (Phone-Friendly Errors):** All API errors use a consistent RFC 7807-compatible JSON envelope with `code`, `message` (user-displayable as-is on a phone screen), `details`, and `traceId`.

### 3.3 Multi-Tenant Client Company Isolation (`FR-TEN`)
- **`FR-TEN-001` (Tenant Ownership):** Every tenant-scoped entity (`Users`, `Trucks`, `Drivers`, `Assignments`, `Trips`, `LetterTemplates`, `LetterRules`, `LetterOutbox`) carries a non-nullable `ClientCompanyId`.
- **`FR-TEN-002` (Global Query & API Isolation):** `ClientCompanyId` is extracted exclusively from the authenticated JWT claim (never trusted from request body/query overrides). EF Core global query filters and service/endpoint checks ensure a user in Company A receives `404 Not Found` / `403 Forbidden` and zero rows when attempting to access Company B's resources.

### 3.4 Data-Driven HR Letter Rules, Dry Run & Safe Templates (`FR-LTR`, `FR-DRY`, `FR-TPL`)
- **`FR-TPL-001` (Bilingual Text-Only Templates):** HR officers can manage letter templates with `SubjectEn`, `BodyEn`, `SubjectBn`, and `BodyBn` stored as UTF-8 (`NVARCHAR`).
- **`FR-TPL-002` (No Code Execution):** Templates support only plain text and an allowlisted set of `{{placeholder}}` tokens (e.g., `{{DriverName}}`, `{{LicenceNumber}}`, `{{TruckRegistration}}`, `{{DocumentType}}`, `{{ExpiryDate}}`, `{{ClientCompanyName}}`). Unknown placeholders are rejected on save or rendered literally as plain text; no script, Razor, or expression evaluation is ever executed.
- **`FR-LTR-001` (Data-Driven Rules):** HR officers can create, update, enable/disable, and prioritize rules (`TriggerType`: `ExpiringSoon` | `Expired`; `DocumentType`: `DriverLicence` | `TruckRegistration` | `TruckInsurance`; `DaysThreshold`; `TemplateId`; `Priority`; `CooldownDays`; `IsActive`).
- **`FR-LTR-002` (Priority & Cool-Down Dispatch):** When rules are evaluated, matching active rules are ordered by `Priority` descending (tie-breaker: `CreatedAtUtc` ascending), and the winning rule for each `(DriverId, DocumentType)` is checked against `LetterOutbox` for any non-dry-run record within `CooldownDays` matching `(ClientCompanyId, DriverId, RuleId, DocumentType)`. If none exists, an outbox entry is created in the driver's `PreferredLanguage` (`en` or `bn`).
- **`FR-LTR-003` (Mail Failure Retry):** A `.NET BackgroundService` processes `Pending` / `RetryScheduled` outbox entries via SMTP (or configured dev sink). On failure, it retries up to **3 attempts** with exponential backoff before marking the entry `Failed` with `LastError`.
- **`FR-DRY-001` (Dry Run):** `POST /api/hr/rules/{id}/dry-run` evaluates the rule against current data in `Asia/Dhaka`, applies priority/cool-down checks, and returns a structured preview (matched drivers, language, rendered subject/body, and whether each would send or be suppressed by cool-down) **without** inserting into `LetterOutbox` or sending any email.

### 3.5 Angular Frontend & Swagger (`FR-UI`, `FR-DOC`)
- **`FR-UI-001` (Scoped HR Navigation):** The Angular sidebar displays `Employees`, `Attendance`, `Payroll` as visible but **disabled / non-clickable**, and **`Fleet & HR Letters`** as active and functional.
- **`FR-UI-002` (Fleet & HR Letters Workflows):** Authenticated `FleetManager` and `HrOfficer` users can manage trucks, drivers, assignments, trips, letter templates, letter rules, dry-run previews, and outbox status.
- **`FR-DOC-001` (Swagger with Examples):** OpenAPI / Swagger UI documents all endpoints with request/response examples and JWT Bearer auth support.

---

## 4. Business Rules & Named Test Cases

Every business rule and edge case below must have a corresponding automated test named after the case:

| Rule ID | Rule / Edge Case | Named Test Case |
|---|---|---|
| `BRL-EXP-001` | Document expiring yesterday (`ExpiryDate < todayDhaka`) blocks assignment | `Assignment_Blocked_When_Document_Expired_Yesterday_DhakaTime` |
| `BRL-EXP-002` | Document expiring today (`ExpiryDate == todayDhaka`) is valid until `23:59:59 Asia/Dhaka` | `Assignment_Allowed_When_Document_Expires_Today_DhakaTime` |
| `BRL-EXP-003` | UTC date vs Dhaka date boundary (`18:30 UTC` = next day `00:30 Asia/Dhaka`) uses Dhaka date | `ExpiryCheck_Uses_Dhaka_Timezone_Across_Midnight_Boundary` |
| `BRL-EXP-004` | Trip start blocks if document expired after assignment was created | `TripStart_Blocked_When_Document_Expired_After_Assignment` |
| `BRL-MOB-001` | Duplicate `POST /api/v1/mobile/trips` with same `Idempotency-Key` returns original trip, no duplicate | `MobileTrip_Retry_With_Same_IdempotencyKey_Does_Not_Create_Second_Trip` |
| `BRL-MOB-002` | Missing `Idempotency-Key` returns `400` with phone-friendly error payload | `MobileTrip_Missing_IdempotencyKey_Returns_400_PhoneFriendlyError` |
| `BRL-TEN-001` | Company A cannot read or mutate Company B's trucks, drivers, trips, rules, or letters | `TenantIsolation_CompanyA_Cannot_Access_CompanyB_Records` |
| `BRL-LTR-001` | Highest priority active rule wins when multiple rules match | `LetterRule_HighestPriority_Wins_When_Multiple_Rules_Match` |
| `BRL-LTR-002` | Same `(ClientCompanyId, DriverId, RuleId, DocumentType)` suppressed within cool-down | `LetterDispatch_Suppressed_Within_Cooldown_For_Same_Key` |
| `BRL-LTR-003` | Different `DocumentType` for same driver is not suppressed by cool-down | `LetterDispatch_Allowed_For_Different_DocumentType_During_Cooldown` |
| `BRL-LTR-004` | Letter renders in driver's `PreferredLanguage` (`bn` vs `en`) | `LetterRender_Uses_Driver_PreferredLanguage_Bangla_Or_English` |
| `BRL-LTR-005` | Failed mail send schedules retry up to 3 attempts with backoff | `OutboxWorker_Retries_Failed_Mail_Up_To_MaxAttempts` |
| `BRL-DRY-001` | Dry run returns rendered preview and sends/writes zero outbox emails | `RuleDryRun_Returns_Preview_Without_Sending_Or_Persisting_Outbox` |
| `BRL-TPL-001` | Template text containing code/script syntax is treated as literal text, never executed | `TemplateRenderer_Treats_CodeLike_Input_As_PlainText_Never_Executes` |

---

## 5. Non-Functional Requirements (`NFR`)

- **`NFR-SEC-001` (Tenant & Auth Security):** All protected endpoints require valid JWT Bearer tokens; `ClientCompanyId` is enforced at query and command layers.
- **`NFR-REL-001` (Idempotency & Outbox Reliability):** Trip creation idempotency and outbox retry state are persisted in MSSQL transactions.
- **`NFR-LOC-001` (Unicode / Bangla Support):** All Bangla text fields use `NVARCHAR` in MSSQL and UTF-8 JSON responses.
- **`NFR-QA-001` (Code Quality):** Zero linter/analyzer warnings and 100% passing automated tests for all rules and edge cases.
