---
document_id: DOC-ARCH-001
title: System Architecture — Project 3 (Fleet and HR Letters)
version: 0.1
status: Under Review
owner_role: Architect
bmad_agent: Winston (System Architect — bmad-agent-architect)
created_date: 2026-12-11
last_updated: 2026-12-11
related_documents:
  - aidlc-docs/inception/SRS.md
  - aidlc-docs/inception/application-design/erd.md
---

# System Architecture — Project 3: Fleet and HR Letters

> **Authoring BMAD Agent:** Winston (System Architect — `bmad-agent-architect`)

## 1. High-Level Component Architecture

```mermaid
flowchart TD
    subgraph Clients["Client Applications"]
        ANG["Angular Web App (FleetManager & HrOfficer) - Employees/Attendance/Payroll disabled; Fleet & HR Letters active"]
        MOB["External Driver Mobile Client (Out of Scope App) - Calls /api/v1/mobile/* with Idempotency-Key"]
    end

    subgraph ApiHost["C# / .NET 8+ Web API (Local / On-Prem Host, No Docker)"]
        SWG["Swagger / OpenAPI UI (Request & Response Examples)"]
        AUTH["JWT Bearer Auth & Tenant Context Middleware (Role + ClientCompanyId)"]
        ERR["Global Exception & Phone-Friendly Error Middleware"]

        subgraph Endpoints["API Endpoints"]
            FLT["Fleet & Compliance Endpoints (/api/fleet/*)"]
            HR["HR Letter Rules, Templates & Dry-Run (/api/hr/*)"]
            MV1["Versioned Mobile API (/api/v1/mobile/*)"]
        end

        subgraph Services["Application & Domain Services"]
            EXP["Dhaka Expiry Guard (Asia/Dhaka) - Valid through 23:59:59 on ExpiryDate"]
            TRP["Trip & Idempotency Service - Deduplicates by ClientCompanyId + DriverId + IdempotencyKey"]
            RUL["Rule Priority & Cool-Down Engine - Highest Priority wins; 7-day default cool-down"]
            TPL["Safe Text-Only Template Renderer - Allowlisted {{placeholder}} replacement, zero code eval"]
        end

        BG["Outbox Mail BackgroundService (3 retry attempts, exponential backoff)"]
    end

    subgraph DataAndMail["Data & Mail Infrastructure"]
        EF["EF Core DbContext (Global Query Filters on ClientCompanyId)"]
        DB[("Microsoft SQL Server (MSSQL)")]
        SMTP["Configurable SMTP Server / Local Dev Sink"]
    end

    ANG -->|"HTTPS / JSON + JWT"| AUTH
    MOB -->|"HTTPS / JSON + JWT + Idempotency-Key"| AUTH
    SWG -.->|"Documents"| Endpoints

    AUTH --> ERR
    ERR --> FLT
    ERR --> HR
    ERR --> MV1

    FLT --> EXP
    MV1 --> EXP
    MV1 --> TRP
    HR --> RUL
    HR --> TPL
    RUL --> TPL

    EXP --> EF
    TRP --> EF
    RUL --> EF
    BG --> EF
    EF --> DB
    BG -->|"Send Bilingual Email (en/bn)"| SMTP
```

## 2. Key Request & Background Flows

### 2.1 Versioned Mobile Trip Start (Idempotency + Dhaka Expiry Guard)

```mermaid
sequenceDiagram
    participant D as Driver Mobile Client
    participant API as .NET API (/api/v1/mobile/trips)
    participant EXP as Dhaka Expiry Guard
    participant DB as MSSQL (EF Core)

    D->>API: POST /api/v1/mobile/trips (JWT + Idempotency-Key)
    API->>DB: Lookup Trips by (ClientCompanyId, DriverId, IdempotencyKey)
    alt Existing Trip Found (Network Retry)
        DB-->>API: Return stored ResponseSnapshotJson
        API-->>D: 200/201 Original Trip Response (no duplicate created)
    else New Idempotency-Key
        API->>EXP: Check Driver Licence + Truck Reg + Insurance vs Today(Asia/Dhaka)
        alt Any ExpiryDate < todayDhaka
            EXP-->>API: Expired document details
            API-->>D: 422 Unprocessable Entity (Phone-friendly error JSON)
        else All Documents Valid
            API->>DB: Insert Trip + ResponseSnapshotJson in transaction
            DB-->>API: Committed
            API-->>D: 201 Created (Trip payload)
        end
    end
```

### 2.2 HR Letter Rule Evaluation, Dry Run, and Outbox Retry

```mermaid
sequenceDiagram
    participant HR as HR Officer (Angular)
    participant API as .NET API (/api/hr/*)
    participant RUL as Rule Priority & Cool-Down Engine
    participant TPL as Safe Text Renderer
    participant DB as MSSQL (LetterOutbox)
    participant BG as Mail BackgroundService
    participant MAIL as SMTP / Dev Sink

    HR->>API: POST /api/hr/rules/{id}/dry-run (or Run Rules)
    API->>RUL: Evaluate active rules (ordered by Priority DESC)
    RUL->>DB: Check LetterOutbox cool-down (ClientCompanyId, DriverId, RuleId, DocumentType)
    RUL->>TPL: Render Subject/Body in Driver PreferredLanguage (en/bn)
    alt Dry Run
        API-->>HR: 200 OK (Preview list + would-send / suppressed reasons; nothing persisted)
    else Live Dispatch
        API->>DB: Insert LetterOutbox rows (Status = Pending)
        BG->>DB: Poll Pending / RetryScheduled rows
        BG->>MAIL: Send email
        alt Send Fails
            BG->>DB: Increment AttemptCount; schedule NextRetryAtUtc (max 3 attempts)
        else Send Succeeds
            BG->>DB: Mark Status = Sent, SentAtUtc = now
        end
    end
```

## 3. Security & Multi-Tenant Boundaries

1. **Tenant Isolation:** `ClientCompanyId` is read strictly from the validated JWT `client_company_id` claim into a scoped `ITenantContext`. EF Core applies global query filters (`e => e.ClientCompanyId == _tenantContext.ClientCompanyId`) on every tenant-scoped entity, and foreign-key ownership is verified on writes.
2. **Role Authorization:**
   - `FleetManager`: Fleet trucks, drivers, assignments, and trip views for their client company.
   - `HrOfficer`: Letter templates, rules, dry runs, and outbox status for their client company.
   - `Driver`: Versioned mobile API (`/api/v1/mobile/*`) for their own assignments and trips only.
3. **Template Safety:** `SafeTextTemplateRenderer` uses regex/token scanning against an explicit allowlist of placeholders and never invokes Razor, Roslyn, or any script engine.
