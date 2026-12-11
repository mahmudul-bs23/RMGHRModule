# QA Checkpoints — Project 3: Fleet and HR Letters

BMAD agent: Quinn (QA) & Sofia (Product Owner)

Every business rule, acceptance criterion, and edge case maps to a named automated test in `tests/unit`, `tests/api`, or `e2e/`:

| Checkpoint ID | Layer | Named Test Case | Expected Outcome |
|---|---|---|---|
| `QA-001` | Unit | `Assignment_Blocked_When_Document_Expired_Yesterday_DhakaTime` | Returns failure naming expired document |
| `QA-002` | Unit | `Assignment_Allowed_When_Document_Expires_Today_DhakaTime` | Succeeds through `23:59:59 Asia/Dhaka` |
| `QA-003` | Unit | `ExpiryCheck_Uses_Dhaka_Timezone_Across_Midnight_Boundary` | Evaluates `18:30 UTC` as next day `00:30 Asia/Dhaka` |
| `QA-004` | API | `TripStart_Blocked_When_Document_Expired_After_Assignment` | `POST /api/v1/mobile/trips` returns `422` |
| `QA-005` | API | `MobileTrip_Retry_With_Same_IdempotencyKey_Does_Not_Create_Second_Trip` | Retry returns original trip; DB count remains 1 |
| `QA-006` | API | `MobileTrip_Missing_IdempotencyKey_Returns_400_PhoneFriendlyError` | Returns `400` with `code`, `message`, `details` |
| `QA-007` | API | `TenantIsolation_CompanyA_Cannot_Access_CompanyB_Records` | Company A gets `404` on Company B resource IDs |
| `QA-008` | Unit | `LetterRule_HighestPriority_Wins_When_Multiple_Rules_Match` | Highest `Priority` rule selected deterministically |
| `QA-009` | Unit | `LetterDispatch_Suppressed_Within_Cooldown_For_Same_Key` | Suppressed within 7-day cool-down |
| `QA-010` | Unit | `LetterDispatch_Allowed_For_Different_DocumentType_During_Cooldown` | Different `DocumentType` sends normally |
| `QA-011` | Unit | `LetterRender_Uses_Driver_PreferredLanguage_Bangla_Or_English` | Bangla Unicode rendered accurately for `bn` |
| `QA-012` | Unit | `OutboxWorker_Retries_Failed_Mail_Up_To_MaxAttempts` | Retries 3 times then marks `Failed` |
| `QA-013` | API | `RuleDryRun_Returns_Preview_Without_Sending_Or_Persisting_Outbox` | Returns preview; `LetterOutbox` count unchanged |
| `QA-014` | Unit | `TemplateRenderer_Treats_CodeLike_Input_As_PlainText_Never_Executes` | Literal text output, zero code execution |
| `QA-015` | E2E | `Angular_Sidebar_Disables_Other_HR_Menus_And_Opens_Fleet_And_Letters` | `Employees`/`Attendance`/`Payroll` disabled; Fleet & HR Letters works |
