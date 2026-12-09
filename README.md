---
document_id: DOC-README-001
title: Bangladesh RMG HRMS — Project README
version: 0.1
status: Draft
owner_role: Product Owner
created_date: 2026-12-09
last_updated: 2026-12-09
reviewers: []
approved_by: []
approval_date:
related_documents:
  - RMG_HRMS_AWS_AIDLC_Agent_Instructions.md
  - AGENTS.md
  - PROJECT_CONTEXT.md
---

# Bangladesh RMG HRMS

A Human Resource Management System (HRMS) tailored for Bangladesh's Ready-Made Garments (RMG) sector, built using the **AWS AI-Driven Development Life Cycle (AI-DLC)**.

## Current Project Phase

- **Phase:** Phase A — Inception (Iteration 1: Project Framing)
- **Current Gate:** **G0 — Project Framing** (Pending Product Owner review and approval)
- **Implementation Status:** Not started. No production code will be written until Inception requirements are baselined and Gate G7 (Architecture/Technology) is approved.

## Methodology

This repository follows the human-led, AI-executed **AI-DLC** operating model defined in [RMG_HRMS_AWS_AIDLC_Agent_Instructions.md](RMG_HRMS_AWS_AIDLC_Agent_Instructions.md):

1. **Inception:** Domain discovery, legal/compliance research, requirement analysis, BRD, PRD, SRS, Epics/Stories/ACs, conceptual data & process models, and traceability.
2. **Construction:** Technology/architecture approval (G7), small dependency-aware Units of Work, design, implementation, and verification.
3. **Operations:** Release readiness (G9), deployment, monitoring, runbooks, and continuous feedback.

## Repository Structure

```text
RMGHRModule/
├── README.md
├── AGENTS.md                                  # Persistent AI agent operating rules
├── PROJECT_CONTEXT.md                         # Project context, constraints, and knowns/unknowns
├── RMG_HRMS_AWS_AIDLC_Agent_Instructions.md   # Master AI-DLC playbook
├── aidlc/
│   ├── workflow/                              # Lifecycle plan & approval gates
│   ├── inception/                             # Discovery, legal, requirements, BRD/PRD/SRS, backlog
│   ├── construction/                          # Post-G7 design, units of work, code, test evidence
│   └── operations/                            # Release plans, runbooks, monitoring
└── templates/                                 # Standard markdown templates for artifacts
```

> **Note:** Per AI-DLC rules, downstream documents (BRD, PRD, SRS, Epics, etc.) are created incrementally as discovery and validation progress—never as speculative placeholders.
