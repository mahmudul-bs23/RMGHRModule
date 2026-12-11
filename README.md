---
document_id: DOC-README-001
title: HR Module (Project 3 — Fleet and HR Letters) — Project README
version: 0.2
status: Draft
owner_role: Product Owner
created_date: 2026-12-09
last_updated: 2026-12-11
reviewers: []
approved_by: []
approval_date:
related_documents:
  - AGENTS.md
  - PROJECT_CONTEXT.md
---

# HR Module — Project 3: Fleet and HR Letters (Acme Logistics)

Backend REST API (including a versioned mobile API for drivers) and Angular web interface for **Acme Logistics** (80 trucks, 110 drivers, 3 client companies, 1 depot), built with **C# / .NET** and **Angular** following the **AI-DLC** + **BMAD** workflow.

## Current Project Phase

- **Phase:** Phase A — Inception (Project Framing & Domain Alignment)
- **Current Gate:** **G0 — Project Framing** (Pending review)
- **Implementation Status:** Not started. Plan, requirements, architecture, and ERD in `aidlc-docs/` will be completed before code.

## Scope Summary

- **In Scope (Project 3):**
  - Expiry enforcement (licence, registration, insurance) blocking assignment and trip start in Dhaka time (`Asia/Dhaka`).
  - Versioned, idempotent mobile REST API for driver trips (safe against network retries).
  - Strict multi-tenant isolation across client companies.
  - Data-driven HR warning/notification letter rules with cool-down, English/Bangla support, mail failure retries, dry-run mode, and safe text-only templates.
  - Swagger/OpenAPI documentation with phone-friendly error responses and examples.
  - Angular frontend where other HR navigation menu items are visible but non-clickable, and only **Fleet & HR Letters** is functional.
- **Out of Scope:** Mobile app, GPS tracking, fuel, maintenance, bulk downloads.

## Repository Structure

```text
RMGHRModule/
├── README.md
├── AGENTS.md                        # Persistent AI agent & assessment rules
├── PROJECT_CONTEXT.md               # Project 3 scope, stack, and constraints
├── aidlc-docs/
│   ├── workflow/                    # Lifecycle plan & approval gates
│   └── inception/
│       ├── application-design/      # Architecture diagram & database ERD
│       └── ...                      # Requirements, BRD/PRD/SRS, stories, Q&A
└── templates/                       # Standard markdown templates for artifacts
```

## Setup, Run, and Test

> **Note:** Application projects (C# / .NET API and Angular frontend) will be scaffolded after Inception & Architecture approval (Gate G7). Exact setup, run, and lint/test commands will be documented here once those projects are initialized.
