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

> **Current Phase:** Inception (`G5` / `G7` under review). Application folders (`api/`, `web/`, `e2e/`) will be scaffolded once Gate G7 is approved.
