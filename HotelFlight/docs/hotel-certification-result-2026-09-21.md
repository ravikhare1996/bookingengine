# Hotel certification preparation — 21 September 2026

Real database sync and test API calls were performed. No booking or payment was submitted.

## Data synced

- Delhi NCR, cityId 418069: hotel master refreshed; 4,917 hotels available in the database. Five selected property details refreshed (1011662, 1011663, 1011664, 1011665, 1011670).
- Dubai, cityId 115936: 4,902 hotel masters inserted/refreshed (previously zero). Five selected property details synced (1002854, 1002877, 1009942, 1009943, 1013577).
- Other cities were not globally resynced. Existing country/city data was sufficient for these two destinations.

## Verified endpoint correction

The configured affiliate Search endpoint returned supplier 401 with the test credential pair. The same pair successfully accessed Search at `https://api.tbotechnology.in/TBOHolidays_HotelAPI/Search`. Local hotel configuration now uses that URL and the corresponding `/PreBook` URL; verified master-data endpoints use HTTPS. Test credentials remain selected. The existing Book endpoint/contract was not verified or switched by this run; verify its compatibility with this TBO Holidays account before attempting reservations.

## Actual results

| Case | Available hotels in the requested 100-code search | Search | PreBook |
|---|---:|---|---|
| 1 | 26 | 200 | 300 — Insufficient Balance |
| 2 | 8 | 200 | 300 — Insufficient Balance |
| 3 | 23 | 200 | 300 — Insufficient Balance |
| 4 | 14 | 200 | 300 — Insufficient Balance |
| 5 | 47 | 200 | 300 — Insufficient Balance |
| 6 | 34 | 200 | 300 — Insufficient Balance |
| 7 | 46 | 200 | 300 — Insufficient Balance |
| 8 | 41 | 200 | 300 — Insufficient Balance |

All searches used Indian nationality, the requested single/multi-room occupancy, child ages 5 and 8 where applicable, and 5–7 October 2026. Each PreBook reused an actual Search BookingCode with the matching physical-room count. A separate PaymentMode=Limit diagnostic also returned Insufficient Balance.

These are **not eight passed booking cases**. Test credit/balance must be enabled by TBO, then repeat fresh Search → PreBook → Book → GetBookingDetail with supplier-approved passenger identity data and confirmed test booking endpoint. Saved BookingCodes are short-lived evidence, not reusable booking inventory.

## Evidence and repeatability

- Initial sync report: `artifacts/hotel-certification/20260921-015257/report.json` (contains the earlier affiliate 401 results).
- Corrected-host report: `artifacts/hotel-certification/20260921-015257/verified-test-host/offer-readiness-report.json`.
- The corrected-host directory includes request/response JSON and session/trace metadata for each case; no authorization headers were saved.
- Run `scripts/Invoke-HotelCertificationSync.ps1` for the bounded repeatable data-sync/readiness workflow. It exits nonzero if any case is not SearchPreBookVerified; even exit zero means readiness only, not bookings completed. See `docs/hotel-certification-sync.md` for the flow and Task Scheduler setup.

Suggested support message (not sent): “Please enable test balance/credit for our TBO Holidays API test account. Search succeeds (200) for all eight required domestic/international occupancy cases, but PreBook returns 300, Insufficient Balance, including PaymentMode=Limit. Please also confirm the Book endpoint and request contract assigned to this test account.” Attach the per-case JSON privately; do not include passwords.
