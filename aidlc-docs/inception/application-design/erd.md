---
document_id: DOC-ERD-001
title: Database Entity-Relationship Diagram (ERD) — Project 3 (Fleet and HR Letters)
version: 0.1
status: Under Review
owner_role: Architect
bmad_agent: Winston (System Architect — bmad-agent-architect)
created_date: 2026-12-11
last_updated: 2026-12-11
related_documents:
  - aidlc-docs/inception/SRS.md
  - aidlc-docs/inception/application-design/architecture.md
---

# Database ERD — Project 3: Fleet and HR Letters (MSSQL / EF Core)

> **Authoring BMAD Agent:** Winston (System Architect — `bmad-agent-architect`)

## 1. Entity-Relationship Diagram

- **Visual Database Diagram:** ![MSSQL Database Diagram](database-diagram.svg)

```mermaid
erDiagram
    ClientCompanies ||--o{ Users : "owns"
    ClientCompanies ||--o{ Trucks : "owns"
    ClientCompanies ||--o{ Drivers : "employs"
    ClientCompanies ||--o{ Assignments : "scopes"
    ClientCompanies ||--o{ Trips : "scopes"
    ClientCompanies ||--o{ LetterTemplates : "owns"
    ClientCompanies ||--o{ LetterRules : "owns"
    ClientCompanies ||--o{ LetterOutbox : "scopes"

    Users ||--o| Drivers : "links_to"
    Trucks ||--o{ Assignments : "assigned_in"
    Drivers ||--o{ Assignments : "assigned_to"
    Assignments ||--o{ Trips : "fulfills"
    Trucks ||--o{ Trips : "used_in"
    Drivers ||--o{ Trips : "drives"

    LetterTemplates ||--o{ LetterRules : "rendered_by"
    LetterRules ||--o{ LetterOutbox : "triggers"
    Drivers ||--o{ LetterOutbox : "receives"

    ClientCompanies {
        uniqueidentifier Id PK
        nvarchar Name
        nvarchar Code UK
        bit IsActive
        datetime2 CreatedAtUtc
    }

    Users {
        uniqueidentifier Id PK
        uniqueidentifier ClientCompanyId FK
        nvarchar Email UK
        nvarchar PasswordHash
        nvarchar Role
        nvarchar FullName
        bit IsActive
        datetime2 CreatedAtUtc
    }

    Trucks {
        uniqueidentifier Id PK
        uniqueidentifier ClientCompanyId FK
        nvarchar RegistrationNumber UK
        date RegistrationExpiryDate
        date InsuranceExpiryDate
        nvarchar Status
        datetime2 CreatedAtUtc
    }

    Drivers {
        uniqueidentifier Id PK
        uniqueidentifier ClientCompanyId FK
        uniqueidentifier UserId FK
        nvarchar FullName
        nvarchar Email
        nvarchar PreferredLanguage
        nvarchar LicenceNumber UK
        date LicenceExpiryDate
        bit IsActive
        datetime2 CreatedAtUtc
    }

    Assignments {
        uniqueidentifier Id PK
        uniqueidentifier ClientCompanyId FK
        uniqueidentifier TruckId FK
        uniqueidentifier DriverId FK
        datetime2 AssignedAtUtc
        bit IsActive
    }

    Trips {
        uniqueidentifier Id PK
        uniqueidentifier ClientCompanyId FK
        uniqueidentifier AssignmentId FK
        uniqueidentifier TruckId FK
        uniqueidentifier DriverId FK
        nvarchar IdempotencyKey UK
        nvarchar Status
        nvarchar OriginDepot
        nvarchar Destination
        datetime2 StartedAtUtc
        datetime2 CompletedAtUtc
        nvarchar ResponseSnapshotJson
    }

    LetterTemplates {
        uniqueidentifier Id PK
        uniqueidentifier ClientCompanyId FK
        nvarchar Name UK
        nvarchar SubjectEn
        nvarchar BodyEn
        nvarchar SubjectBn
        nvarchar BodyBn
        bit IsActive
        datetime2 CreatedAtUtc
        datetime2 UpdatedAtUtc
    }

    LetterRules {
        uniqueidentifier Id PK
        uniqueidentifier ClientCompanyId FK
        nvarchar Name
        nvarchar TriggerType
        nvarchar DocumentType
        int DaysThreshold
        uniqueidentifier TemplateId FK
        int Priority
        int CooldownDays
        bit IsActive
        datetime2 CreatedAtUtc
    }

    LetterOutbox {
        uniqueidentifier Id PK
        uniqueidentifier ClientCompanyId FK
        uniqueidentifier DriverId FK
        uniqueidentifier RuleId FK
        nvarchar DocumentType
        nvarchar Language
        nvarchar RecipientEmail
        nvarchar RenderedSubject
        nvarchar RenderedBody
        nvarchar Status
        int AttemptCount
        int MaxAttempts
        datetime2 NextRetryAtUtc
        nvarchar LastError
        datetime2 SentAtUtc
        datetime2 CreatedAtUtc
    }
```

## 2. Keys, Constraints & Multi-Tenant Indexes

| Table | Primary Key | Foreign Keys | Unique & Performance Indexes |
|---|---|---|---|
| `ClientCompanies` | `Id` | — | `UQ_ClientCompanies_Code` (`Code`) |
| `Users` | `Id` | `ClientCompanyId -> ClientCompanies.Id` | `UQ_Users_ClientCompany_Email` (`ClientCompanyId`, `Email`) |
| `Trucks` | `Id` | `ClientCompanyId -> ClientCompanies.Id` | `UQ_Trucks_ClientCompany_Reg` (`ClientCompanyId`, `RegistrationNumber`) |
| `Drivers` | `Id` | `ClientCompanyId -> ClientCompanies.Id`, `UserId -> Users.Id` (nullable) | `UQ_Drivers_ClientCompany_Licence` (`ClientCompanyId`, `LicenceNumber`) |
| `Assignments` | `Id` | `ClientCompanyId -> ClientCompanies.Id`, `TruckId -> Trucks.Id`, `DriverId -> Drivers.Id` | `IX_Assignments_Tenant_Active` (`ClientCompanyId`, `DriverId`, `IsActive`) |
| `Trips` | `Id` | `ClientCompanyId -> ClientCompanies.Id`, `AssignmentId -> Assignments.Id`, `TruckId -> Trucks.Id`, `DriverId -> Drivers.Id` | `UQ_Trips_Idempotency` (`ClientCompanyId`, `DriverId`, `IdempotencyKey`) |
| `LetterTemplates` | `Id` | `ClientCompanyId -> ClientCompanies.Id` | `UQ_LetterTemplates_ClientCompany_Name` (`ClientCompanyId`, `Name`) |
| `LetterRules` | `Id` | `ClientCompanyId -> ClientCompanies.Id`, `TemplateId -> LetterTemplates.Id` | `IX_LetterRules_Tenant_Active_Priority` (`ClientCompanyId`, `IsActive`, `Priority` DESC) |
| `LetterOutbox` | `Id` | `ClientCompanyId -> ClientCompanies.Id`, `DriverId -> Drivers.Id`, `RuleId -> LetterRules.Id` | `IX_LetterOutbox_Cooldown` (`ClientCompanyId`, `DriverId`, `RuleId`, `DocumentType`, `CreatedAtUtc` DESC); `IX_LetterOutbox_Worker` (`Status`, `NextRetryAtUtc`) |

## 3. Data Modeling Notes

1. **Unicode Support (`NVARCHAR`):** All Bangla (`bn`) text columns (`SubjectBn`, `BodyBn`, `RenderedSubject`, `RenderedBody`, `FullName`) use `NVARCHAR` so Bangla script is stored without encoding loss.
2. **Dhaka Expiry Dates (`DATE`):** `LicenceExpiryDate`, `RegistrationExpiryDate`, and `InsuranceExpiryDate` are stored as calendar `DATE` values and compared against `TimeZoneInfo` (`Asia/Dhaka`) `today` (`ExpiryDate < todayDhaka`).
3. **Tenant Isolation:** Every tenant-scoped table includes `ClientCompanyId` (indexed as the leading key on composite unique/lookup indexes) and is protected by EF Core global query filters.
4. **Idempotency:** `UQ_Trips_Idempotency` guarantees at the database level that a retried mobile trip request with the same `(ClientCompanyId, DriverId, IdempotencyKey)` cannot insert a second row.
