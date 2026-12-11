# Personas — Project 3: Fleet and HR Letters

BMAD agent: Mary (Business Analyst)

## 1. Fleet Manager (`FleetManager`)
- **Name:** Tariq Hasan (Synthetic)
- **Role:** Fleet Manager at a client company (Acme Logistics depot)
- **Goals:** Assign compliant drivers and trucks quickly; get immediate, clear feedback when a licence, registration, or insurance is expired.
- **Pain Points:** Discovering expired documents only after a truck is stopped by police.

## 2. HR Officer (`HrOfficer`)
- **Name:** Nusrat Jahan (Synthetic)
- **Role:** HR Officer
- **Goals:** Configure warning letter rules and bilingual (English/Bangla) templates without waiting for a software release; preview rule impact via dry run; avoid duplicate warning letters.
- **Pain Points:** Handwritten, late, English-only, or duplicated warning letters.

## 3. Driver (`Driver`)
- **Name:** Rafiqul Islam (Synthetic)
- **Role:** Truck Driver (consumes `/api/v1/mobile/*` via mobile client)
- **Goals:** See active assignment in one screen call, start/complete trips reliably even when mobile signal drops, and receive HR letters in Bangla (or English).
- **Pain Points:** App retries creating duplicate trips on weak networks; receiving warning letters in a language they cannot read.
