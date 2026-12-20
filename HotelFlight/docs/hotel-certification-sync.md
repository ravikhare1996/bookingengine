# Eight hotel cases: data sync and readiness

Run from this backend workspace:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Invoke-HotelCertificationSync.ps1
```

After the first build, `-SkipBuild` reuses the compiled runner. It always forces TestUsername/TestPassword, never retries with live credentials, and upgrades the configured master-data URLs to HTTPS on the same host for this run. It does not create bookings.

## Sync flow

1. Read trusted city/hotel master coverage for Delhi/Mumbai (India) and Dubai (UAE). Pick the existing city with greatest hotel coverage in each country. If a destination is missing, sync countries and only that country's cities, then check again.
2. Fetch hotel codes/details through TBOHotelCodeList for the selected cities. Merge into HMS.Hotels using the existing connection-local staging transaction. This refreshes existing entries and inserts new ones; it does not clear the hotel database.
3. Refresh details for five selected properties per city using the existing transactional detail service. It updates descriptions, policies, facilities, images, attractions and static rooms. This is deliberately bounded rather than a worldwide sync.
4. Check Search with up to 100 existing hotel codes per city, Indian nationality, a two-night stay starting 14 days from the execution date, and the room patterns below. Child ages are test assumptions of 5 and 8; confirm these against your supplier case sheet.
5. If Search returns an offer, call PreBook with exactly its BookingCode. Write per-case JSON and a continuously updated report to artifacts/hotel-certification/YYYYMMDD-HHMMSS/.
6. If access is rejected, mark affected cases Blocked. A successful static sync is not a successful booking. SearchPreBookVerified is readiness only; it is not a certification pass.

| Case | Destination | Room 1 | Room 2 |
|---|---|---|---|
| 1 | Domestic | 1 adult | — |
| 2 | Domestic | 2 adults, 2 children | — |
| 3 | Domestic | 1 adult | 1 adult |
| 4 | Domestic | 1 adult, 2 children | 2 adults |
| 5 | International | 1 adult | — |
| 6 | International | 2 adults, 2 children | — |
| 7 | International | 1 adult | 1 adult |
| 8 | International | 1 adult, 2 children | 2 adults |

To certify: use supplier-approved test account/endpoints and passenger/PAN/passport data, accept current PreBook prices/policies, submit nested passengers per room to Book, then call GetBookingDetail and capture its confirmed status and booking ID. These booking steps are not automated by this data-sync runner. Expired BookingCodes from yesterday must not be reused.

## Automation and sleep

The wrapper prevents overlapping runs with a file lock. A hidden helper requests temporary Windows automatic-sleep prevention and releases it in finally; it also expires after two hours. No permanent power-plan settings are changed. It cannot override manual sleep, closing the lid, shutdown or battery exhaustion.

For Windows Task Scheduler tomorrow, use powershell.exe with arguments `-NoProfile -ExecutionPolicy Bypass -File "FULL_PATH\scripts\Invoke-HotelCertificationSync.ps1" -SkipBuild`, set Start in to the backend folder, use the Windows account that can access the configured database/local secrets, and select “Do not start a new instance” on overlap. Choose the schedule and power/AC conditions explicitly. No scheduled task has been installed by this change.

Reports contain supplier offer references; keep them out of public repositories. No passwords or Authorization headers are intentionally written to reports. The standard master report query also now counts each hotel once even when it has multiple images.
