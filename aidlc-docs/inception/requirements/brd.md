# Business Requirements Document (BRD) — Project 3: Fleet and HR Letters

BMAD agent: Mary (Business Analyst)

## 1. Business Context
**Acme Logistics** operates 80 trucks and 110 drivers across 3 client companies from 1 depot. Recently, a truck departed with an expired licence and expired insurance, resulting in a police stop and client churn risk. Meanwhile, HR warning letters are handwritten, late, occasionally duplicated, and English-only even though half the drivers read Bangla. Drivers' mobile clients also create duplicate trip records when cellular signal drops.

## 2. Business Objectives
- **`BR-001` Zero Unsafe Trips:** Prevent any truck or driver with an expired licence, registration, or insurance (in `Asia/Dhaka` time) from being assigned or starting a trip.
- **`BR-002` Reliable Mobile Trip Recording:** Ensure network retries from drivers' mobile clients never create duplicate trips.
- **`BR-003` Strict Client Company Isolation:** Guarantee zero cross-company visibility or mutation across the 3 client companies.
- **`BR-004` Automated Bilingual HR Letters:** Enable HR officers to configure letter rules as data, send letters once per cool-down in English or Bangla, retry failed email deliveries, and dry-run any rule safely.
- **`BR-005` Template Safety:** Ensure letter templates are plain text with placeholder substitution and never execute code.

## 3. Stakeholders
- **Operations Director (Sponsor):** Needs compliant dispatch, reliable mobile trips, agile HR rules, and strict tenant isolation.
- **Fleet Managers (`FleetManager`):** Manage trucks, drivers, and assignments within their client company.
- **HR Officers (`HrOfficer`):** Maintain bilingual templates and data-driven rules, run dry runs, and review dispatch logs.
- **Drivers (`Driver`):** View assignments and start/complete trips via the versioned mobile API.

## 4. Scope Boundaries
- **In Scope:** C# / .NET REST API + versioned mobile API + Swagger + MSSQL (EF Core) + Angular web UI (non-assigned HR nav items visible but disabled).
- **Out of Scope:** Native mobile app, GPS tracking, fuel management, vehicle maintenance, bulk downloads.
