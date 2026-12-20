# Flight search verification — 24 October 2026

Read-only checks against the existing backend at `http://localhost:5248/api/Flight/` with its configured server credential. No Book, Ticket, cancellation, credential update, or profile change was performed.

## Verified current configuration

Authenticate reports `Test`. Read-only SQL inspection confirms enabled profile 1, version 2, with Search at `http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest/Search`. The Live profile is disabled and has no configured service URLs. Credentials and supplier tokens are omitted from evidence.

## Successful supplier searches

| Journey | Route | Dates | Supplier results | TraceId |
| --- | --- | --- | --- | --- |
| One-way (1) | DEL → BOM | 23 December 2026 | 60 | 506ef540-4b9f-4259-b765-c2908efdcd9b |
| Normal return (2) | DEL → BLR → DEL | 23–26 December 2026 | 60 onward, 111 return | e5d95055-03d5-4058-bf35-09f7886d0f9c |
| Normal return (2) | DEL → BLR → DEL | 24–27 December 2026 | 60 onward, 111 return | 6f70a0e0-8a04-4394-8ce3-d52d274e8ba6 |
| Multicity (3) | DEL → BOM → BLR | 22/25 December 2026 | 30 combined itineraries | 0378348e-93d6-487d-a753-3694c8e0e05b |
| Multicity (3) | DEL → BOM → BLR | 23/26 December 2026 | 30 combined itineraries | 34c24f11-7f67-4faf-b702-1f4c3feeaaf8 |

All returned HTTP 200 and supplier ErrorCode 0. These observations verify search availability only; they do not certify ticket issuance or guarantee continued availability.

The existing isolated read-only flow checker also verified the successful DEL–BLR return: Search returned 171 options, and FareQuote, FareRule and SSR each returned HTTP 200 / ErrorCode 0 for both selected direction groups. Its temporary backend was stopped afterwards; the running backend at port 5248 was left unchanged.

The same checker verified DEL–BOM one-way Search (60 results), FareQuote, FareRule and SSR with HTTP 200 / ErrorCode 0. For DEL–BOM–BLR multicity it verified Search (30 results), FareQuote and FareRule with HTTP 200 / ErrorCode 0. The selected multicity result's SSR request returned supplier error 27, `No SSR details found`; no optional add-ons should be fabricated. This is separate from search error 25 and does not invalidate the observed multicity search results. No booking was attempted, so bookability and any mandatory SSR requirements still require validation.

## Reproduced empty searches

DEL → BOM one-way on 22 December returned supplier ErrorCode 25 (TraceId `45cb2df8-2799-4ccd-9c28-4d6cbe2c6f7c`). DEL → BOM → DEL normal returns on 22–25 and 23–26 December also returned error 25. Explicit sources `6E,IX,SG,GDS` with cabin All did not resolve the 23–26 December return (TraceId `438477d2-f2d5-4d7f-bb73-f94ab5b8ecf2`).

Additional DEL–BOM one-way and normal return checks on 27 October, 3 November and 24 December also returned supplier error 25. Changing to a nearer date is therefore not a verified general fix.

The same backend, authentication/profile and mapping return offers on other searches. This rules out a total search/token failure. The supplier response does not identify the reason for missing inventory on a particular query; Test inventory limitations remain a hypothesis for TBO to confirm. Do not change a requested date, route, cabin or journey type silently, fabricate offers, or reuse indices across search sessions.

## Reproduce

`scripts/Test-FlightSearchMatrix.ps1` calls only Authenticate and SearchFlightsAsync and saves summaries without credentials. Default checks reproduce DEL–BOM one-way, normal return and DEL–BOM–BLR multicity for 22/23 December. For the successful return:

```powershell
./scripts/Test-FlightSearchMatrix.ps1 -DepartureDates @('2026-12-23') -JourneyTypes @(2) -Destination BLR -EvidencePath tmp/flight-search-return-blr.json
```

Use one adult, Economy cabin (`2`), no direct/one-stop restriction and no source filter. Frontend TokenId may be null; the resource filter injects the server-managed token. Use the fresh returned TraceId and ResultIndex for FareQuote/SSR and later booking; these recorded trace IDs are diagnostic evidence, not reusable checkout sessions.

Supplier references: [Search contract](https://apidoc.tektravels.com/flight/Search.aspx), [Search FAQ](https://apidoc.tektravels.com/flight/FAQSearch.aspx). TBO documents that results may be empty; the documentation does not guarantee availability for every valid query.

Raw summary artifacts: `tmp/flight-search-matrix.json`, `tmp/flight-search-return-blr.json`, `tmp/flight-search-return-sources.json`.
