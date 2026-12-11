---
document_id: DOC-DESIGN-000
title: Application & Database Design Index — Project 3
version: 0.2
status: Under Review
owner_role: Architect
bmad_agent: Winston (System Architect — bmad-agent-architect)
created_date: 2026-12-11
last_updated: 2026-12-11
---

# Application Design (`aidlc-docs/inception/application-design/`)

> **Authoring BMAD Agent:** Winston (System Architect — `bmad-agent-architect`)

This folder holds the architecture and database design artifacts for **Project 3 (Fleet and HR Letters)** ahead of Gate G7:

1. **[System Architecture Diagram](architecture.md)** — C# / .NET Web API, versioned mobile API (`/api/v1/mobile/*`), JWT + `ClientCompanyId` tenant isolation, `Asia/Dhaka` expiry guard, rule priority & cool-down engine, safe text-only template renderer, outbox `BackgroundService` mail retry worker, MSSQL (EF Core, no Docker), and Angular frontend.
2. **[Database ERD](erd.md)** & **[Visual Database Diagram (SVG)](database-diagram.svg)** — MSSQL tables, primary/foreign keys, multi-tenant composite indexes, `UQ_Trips_Idempotency`, `IX_LetterOutbox_Cooldown`, and `NVARCHAR` Unicode support for Bangla/English.
