# User Stories & Acceptance Criteria — Project 3: Fleet and HR Letters

BMAD agent: Sofia (Product Owner)

## `US-001` Block Assignment When Any Document Is Expired (Dhaka Time)
**As a** Fleet Manager, **I want** assignments blocked if a driver's licence or truck's registration/insurance is expired in Dhaka time, **so that** no unsafe truck leaves the depot.
- **AC-US-001-01:** Given a driver whose `LicenceExpiryDate` is yesterday in `Asia/Dhaka`, when I assign the driver to a valid truck, then the API returns `422` naming `LicenceExpiryDate` and blocks the assignment.
- **AC-US-001-02:** Given a document with `ExpiryDate == today (Asia/Dhaka)`, when I create an assignment before `23:59:59 Asia/Dhaka`, then the assignment succeeds (`201`).

## `US-002` Re-Verify Expiry at Trip Start
**As a** Fleet Manager, **I want** trip start to re-check licence, registration, and insurance in Dhaka time, **so that** an assignment created before expiry cannot start a trip after expiry.
- **AC-US-002-01:** Given an active assignment where the truck's insurance expired after assignment, when the driver calls `POST /api/v1/mobile/trips`, then the API returns `422` with a phone-friendly error and does not start the trip.

## `US-003` Idempotent Mobile Trip Creation on Bad Network
**As a** Driver, **I want** mobile trip retries with the same `Idempotency-Key` to return the original trip, **so that** signal drops never create duplicate trips.
- **AC-US-003-01:** Given a valid `POST /api/v1/mobile/trips` with `Idempotency-Key: k1`, when the same request is retried with `Idempotency-Key: k1`, then the API returns the original trip without inserting a second row.
- **AC-US-003-02:** Given a `POST /api/v1/mobile/trips` without `Idempotency-Key`, when submitted, then the API returns `400` naming `Idempotency-Key`.

## `US-004` Strict Client Company Isolation
**As an** Operations Director, **I want** all records scoped to one client company, **so that** no company can view or modify another company's data.
- **AC-US-004-01:** Given a JWT for Company A and a truck/driver/trip/rule belonging to Company B, when Company A requests that resource by ID or list, then the resource is excluded from lists and direct ID access returns `404`.

## `US-005` Data-Driven Bilingual HR Letter Rules with Priority & Cool-Down
**As an** HR Officer, **I want** configurable letter rules with priority ordering and a cool-down window, **so that** drivers receive timely warnings in English or Bangla without duplicates.
- **AC-US-005-01:** Given two active matching rules (Priority 10 and Priority 100), when evaluated, then the Priority 100 rule wins.
- **AC-US-005-02:** Given a driver with `PreferredLanguage = "bn"`, when a rule triggers a letter, then `LetterOutbox` stores the rendered Bangla (`NVARCHAR`) subject and body and suppresses repeats for `(ClientCompanyId, DriverId, RuleId, DocumentType)` within `CooldownDays` (default 7).

## `US-006` Dry Run of Any HR Letter Rule
**As an** HR Officer, **I want** to dry-run any rule before live dispatch, **so that** I can see who would receive a letter without sending anything.
- **AC-US-006-01:** Given an active rule, when I call `POST /api/hr/rules/{id}/dry-run`, then the API returns matched drivers, language, rendered preview, and cool-down status with zero rows written to `LetterOutbox` and zero emails sent.

## `US-007` Safe Text-Only Templates & Mail Retry
**As an** HR Officer, **I want** templates to be plain text only and failed emails retried automatically, **so that** templates cannot execute code and temporary mail outages do not drop letters.
- **AC-US-007-01:** Given template text containing code/script syntax, when rendered, then it is output as literal plain text without execution.
- **AC-US-007-02:** Given a transient SMTP failure, when the `BackgroundService` processes `LetterOutbox`, then it retries up to 3 attempts with backoff before marking `Failed`.

## `US-008` Scoped Angular HR Navigation
**As a** Fleet Manager or HR Officer, **I want** the Angular sidebar to show `Employees`, `Attendance`, and `Payroll` as non-clickable and `Fleet & HR Letters` as active, **so that** only Project 3 is operable.
- **AC-US-008-01:** Given the Angular app is loaded, when inspecting the sidebar, then `Employees`, `Attendance`, and `Payroll` are visible and disabled/non-clickable, while `Fleet & HR Letters` routes to the working module.
