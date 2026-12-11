# AI-DLC Audit Log — Project 3 (Fleet and HR Letters)

BMAD agent: Sofia (Product Owner)

| Date | Stage | Event / Decision | Author / Approver |
|---|---|---|---|
| 2026-12-09 | Init | Initialized repository and AI-DLC workflow structure. | Product Owner |
| 2026-12-11 | Framing | Aligned repository to **Project 3: Fleet and HR letters (Acme Logistics)**, `aidlc-docs/` structure, and `.gitignore` hygiene. | Product Owner & Mary (Analyst) |
| 2026-12-11 | Decisions (`Q-001`–`Q-005`) | Confirmed MSSQL + EF Core (no Docker), `Asia/Dhaka` end-of-day expiry (`ExpiryDate < todayDhaka`), structured rules with priority ordering, 7-day default cool-down by `(ClientCompanyId, DriverId, RuleId, DocumentType)`, and global JWT (`Role`, `ClientCompanyId`) isolation. | Product Owner |
| 2026-12-11 | Decisions (`Q-006`–`Q-008`) | Confirmed `/api/v1/mobile/...` + `Idempotency-Key` header, DB outbox + `BackgroundService` 3-attempt retry + SMTP/dev sink, and Angular sidebar (`Employees`, `Attendance`, `Payroll` disabled; `Fleet & HR Letters` active). | Product Owner |
| 2026-12-11 | Inception Docs | Created `SRS.md`, `architecture.md`, `erd.md`, `database-diagram.svg`, `brd.md`, `prd.md`, `personas.md`, `epics.md`, `user-stories.md`, `qa-checkpoints.md`, and corresponding `.xlsx` workbooks in `aidlc-docs/`. | Mary (Analyst), John (PM), Sofia (PO), Winston (Architect) |
