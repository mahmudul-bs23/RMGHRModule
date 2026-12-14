# HR Module — Project 3: Fleet and HR Letters (Acme Logistics)

Backend REST API (including a versioned mobile API for drivers) and Angular web interface for **Acme Logistics** (80 trucks, 110 drivers, 3 client companies, 1 depot), built with **C# / .NET**, **Microsoft SQL Server (MSSQL + EF Core, no Docker)**, and **Angular** following the **AI-DLC** + **BMAD** workflow.

## Scope & Architecture

- **Compliance Blocking (`Asia/Dhaka`):** Expired driver licence, truck registration, or truck insurance (`ExpiryDate < todayDhaka`) blocks assignment and trip start.
- **Versioned Mobile API (`/api/v1/mobile/*`):** Requires `Idempotency-Key` on trip creation so network retries never create duplicate trips.
- **Client Company Isolation:** JWT Bearer auth (`Role`, `ClientCompanyId`) and EF Core global query filters isolate all 3 client companies.
- **Bilingual HR Letter Rules:** Structured data-driven rules with priority ordering, 7-day default cool-down, English/Bangla safe text-only templates, dry-run previews, and a `BackgroundService` mail retry outbox.
- **Angular Web UI:** Displays `Employees`, `Attendance`, and `Payroll` as visible but non-clickable sidebar items, with `Fleet & HR Letters` active.
- **Design Artifacts:** Planning, SRS, architecture, ERD, and QA checkpoints live under `aidlc-docs/`.

## Setup

Prerequisites: **.NET 10 SDK (LTS)**, **Node.js (LTS) + npm**, **Angular CLI**, **Microsoft SQL Server (MSSQL)**, and **Playwright** (for E2E tests).

1. Copy `.env.example` to `.env` in `api/` and set your local MSSQL connection string, JWT signing key, and SMTP/dev-sink settings.
2. Restore and apply EF Core migrations + seed data:

```bash
cd api
dotnet restore
dotnet ef database update --project src/FleetHr.Api/FleetHr.Api.csproj
```

3. Install Angular and E2E dependencies:

```bash
cd ../web
npm install
cd ../e2e
npm install
```

## Run

Start the C# / .NET backend API:

```bash
cd api
dotnet run --project src/FleetHr.Api/FleetHr.Api.csproj
```

- **Swagger Docs (Local):** [Swagger UI](https://localhost:7167/swagger/index.html) when running with `--launch-profile https` (or `http://localhost:5255/swagger/index.html` with the default `http` profile; OpenAPI JSON at `/swagger/v1/swagger.json`). Angular (`http://localhost:4200`) connects to `http://localhost:5255` automatically.
- **Swagger Docs (Prod):** `<your-production-url>/swagger/index.html` (enabled in all environments by default so API consumers can inspect endpoints; can be gated behind `ASPNETCORE_ENVIRONMENT=Development` or a `Swagger:Enabled` config flag if needed).

Start the Angular web frontend in a second terminal:

```bash
cd web
npm start
```

### Demo Accounts (Synthetic Seed Data — Development)

In `Development`, the API seeds 3 client companies (`ALPHA`, `BETA`, `GAMMA`) and synthetic accounts with default password `ChangeMe123!` (configurable via `Seed__DemoPassword` in `api/.env.example`):

| Email | Role | Client Company | Notes |
|---|---|---|---|
| `fleet.alpha@acmelogistics.local` | `FleetManager` | Acme Client Alpha Ltd. | Trucks, drivers, assignments, trips |
| `hr.alpha@acmelogistics.local` | `HrOfficer` | Acme Client Alpha Ltd. | Templates, rules, dry run, dispatch, outbox |
| `driver1.alpha@acmelogistics.local` | `Driver` | Acme Client Alpha Ltd. | Mobile API (`/api/v1/mobile/*`), language `bn` |
| `fleet.beta@acmelogistics.local` | `FleetManager` | Acme Client Beta Ltd. | Multi-tenant isolation test account |
| `hr.beta@acmelogistics.local` | `HrOfficer` | Acme Client Beta Ltd. | Multi-tenant isolation test account |
| `fleet.gamma@acmelogistics.local` | `FleetManager` | Acme Client Gamma Ltd. | Trucks, drivers, assignments, trips |
| `hr.gamma@acmelogistics.local` | `HrOfficer` | Acme Client Gamma Ltd. | Templates, rules, dry run, dispatch, outbox |

## What This Module Does

1. **Dhaka-Time Compliance Blocking (`Asia/Dhaka`):**
   - Evaluates driver licence, truck registration, and truck insurance expiry dates in `Asia/Dhaka` (UTC+06:00).
   - Documents expiring **today** remain valid through `23:59:59 Asia/Dhaka` and are blocked once `ExpiryDate < todayDhaka`.
   - Blocks both **assignment creation** (`POST /api/fleet/assignments`) and **trip start** (`POST /api/v1/mobile/trips`) with HTTP `422` and a clear list of expired fields.
2. **Versioned, Idempotent Mobile API (`/api/v1/mobile/*`):**
   - `GET /api/v1/mobile/assignment` returns the driver's active assignment, truck, and compliance status in one call per screen.
   - `POST /api/v1/mobile/trips` requires an `Idempotency-Key` header; network retries with the same key return the original trip without creating a duplicate.
3. **Multi-Tenant Client Company Isolation:**
   - Every record belongs to one client company (`ALPHA`, `BETA`, or `GAMMA`).
   - `ClientCompanyId` is read strictly from the JWT `client_company_id` claim and enforced globally via EF Core query filters; cross-company lookups return `404`.
4. **Data-Driven Bilingual HR Letter Rules & Outbox:**
   - HR officers manage English (`en`) and Bangla (`bn`) text-only templates using allowlisted `{{placeholder}}` tokens (no code execution).
   - Rules use structured fields (`TriggerType`, `DocumentType`, `DaysThreshold`, `Priority`, `CooldownDays`), with highest `Priority` winning deterministically and a default 7-day cool-down keyed by `(ClientCompanyId, DriverId, RuleId, DocumentType)`.
   - **Dry Run** (`POST /api/hr/rules/{id}/dry-run`) previews matched drivers, rendered subjects/bodies, and cool-down status without saving or sending email.
   - **Live Dispatch** queues letters into `LetterOutbox`, where a `.NET BackgroundService` delivers via SMTP (or local dev sink) and retries failures up to 3 times with exponential backoff.
5. **Scoped Angular Web UI:**
   - Displays `Employees`, `Attendance`, and `Payroll` as visible but disabled sidebar items, with `Fleet & HR Letters` active.

## How to Perform Common Tasks

### 1. Sign In (Angular UI or Swagger)
- **Angular UI (`http://localhost:4200`):** Enter any demo email (e.g., `fleet.alpha@acmelogistics.local` or `hr.alpha@acmelogistics.local`) and password `ChangeMe123!`, then click **Sign in**.
- **Swagger UI (`https://localhost:7167/swagger/index.html` or `http://localhost:5255/swagger/index.html`):** Execute `POST /api/auth/login`, copy `accessToken`, click **Authorize**, and enter `Bearer <accessToken>`.

### 2. Assign a Truck & Verify Expiry Blocking
1. Sign in as `fleet.alpha@acmelogistics.local`.
2. In **Create Assignment**, select a compliant truck and driver and click **Assign** (succeeds with `201`).
3. Select a truck with expired insurance (e.g., `DHAKA-METRO-TA-11-1002`) or a driver with an expired licence and click **Assign** — the API blocks it (`422`) and displays the expired document details.

### 3. Start & Complete a Driver Trip (Mobile API)
1. Sign in via `POST /api/auth/login` as `driver1.alpha@acmelogistics.local`.
2. Call `GET /api/v1/mobile/assignment` to fetch the active assignment and compliance status.
3. Call `POST /api/v1/mobile/trips` with header `Idempotency-Key: trip-001` and body `{ "destination": "Chittagong Port" }` (returns `201`).
4. Retry the exact same request with `Idempotency-Key: trip-001` — it returns `200` with the original trip and creates no duplicate.

### 4. Create, Dry-Run, and Dispatch an HR Letter Rule
1. Sign in as `hr.alpha@acmelogistics.local`.
2. Under **Create HR Letter Rule**, enter a rule name, trigger (`ExpiringSoon` or `Expired`), document type, priority, and cool-down days, then click **Save Rule**.
3. Click **Dry Run** on any rule to preview matched drivers in English/Bangla (`en`/`bn`) without sending emails.
4. Click **Dispatch** to queue letters into **Letter Outbox**, then check the outbox table for delivery status.

## Test

Run backend unit and API tests with coverage and analyzer checks:

```bash
cd api
dotnet test --collect:"XPlat Code Coverage"
```

Run Angular lint and unit tests, then Playwright E2E tests:

```bash
cd web
npm run lint
npm test -- --watch=false --code-coverage
cd ../e2e
npx playwright test
```
