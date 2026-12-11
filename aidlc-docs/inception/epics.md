# Epics — Project 3: Fleet and HR Letters

BMAD agent: Sofia (Product Owner)

| Epic ID | Title | Summary | Linked Requirements |
|---|---|---|---|
| `EP-001` | Tenant Isolation & Auth Foundation | JWT Bearer auth with `Role` and `ClientCompanyId` claims, EF Core global query filters, and `404` cross-tenant isolation. | `FR-TEN-001`, `FR-TEN-002` |
| `EP-002` | Fleet Compliance & Dhaka-Time Expiry Guard | Truck/driver management, assignment creation, and `Asia/Dhaka` end-of-day expiry blocking on assignment and trip start. | `FR-FLT-001`, `FR-FLT-002`, `FR-FLT-003` |
| `EP-003` | Versioned Mobile API & Trip Idempotency | `/api/v1/mobile/*` endpoints, one-call-per-screen assignment view, `Idempotency-Key` deduplication, phone-friendly errors, Swagger examples. | `FR-MOB-001`–`FR-MOB-004`, `FR-DOC-001` |
| `EP-004` | Bilingual Safe Templates & HR Letter Rules | Safe `{{placeholder}}` text templates (`en`/`bn`), data-driven rules with priority ordering, 7-day cool-down, dry run, and `BackgroundService` mail retry. | `FR-TPL-001`–`FR-DRY-001` |
| `EP-005` | Scoped Angular Web UI & E2E Coverage | Angular app with disabled `Employees`/`Attendance`/`Payroll` nav items, active `Fleet & HR Letters` screens, and Playwright E2E flows. | `FR-UI-001`, `FR-UI-002` |
