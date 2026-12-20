# Mumbai hotel availability diagnosis — 11 October 2026

Read-only supplier and database checks; no bookings, payments, credential changes, or database sync writes.

## Verified findings

- Supplier CityList identifies Mumbai/Bombay as city ID 144306; Navi Mumbai is a separate city, 128734.
- Fresh supplier Mumbai master returned status 200 and 2,323 hotels.
- The database contains all 2,323 fresh Mumbai codes, plus one code absent from the current supplier master (2,324 total). Latest master update is 19 September 2026. No fresh codes are missing.
- Every fresh Mumbai code was searched on the configured affiliate Search endpoint for 20–21 October 2026, Indian nationality, one room, one adult, no children. All 24 batches (23 × 100, 1 × 23) returned supplier status 201, `No Available rooms for given criteria`, with zero available hotels. There were no supplier status failures.
- First 100 codes and a separate 100 four/five-star codes returned the same empty status for 12–13 and 20–21 October.
- The four/five-star sample also returned 201 on the configured endpoint for 20–21 October and 20–21 November with two adults and ResponseTime 60.
- The same agency credentials on the alternate TBO Holidays Search endpoint returned status 401, `Access Credentials is incorrect`. Changing to that endpoint is not a verified fix.
- Local CredentialMode is Test, but current ApiConfig treats it as a label; it does not select alternate credentials. Search uses AgencyCredentials; masters use StaticCredentials.
- The user's original 100-code batch contains no codes in the fresh Mumbai master. This does not establish that their original destination was Mumbai.

## Conclusion and limits

The verified failure boundary is supplier Search: it returns empty availability before application room validation, filters, pagination, or frontend rendering. Missing Mumbai master data is ruled out. Repeating master sync cannot introduce any currently missing Mumbai codes and cannot populate live room rates.

The supplier's 201 response does not identify whether empty inventory results from account access, environment mapping, supplier distribution, or actual lack of offers. Account/endpoint inventory access is a hypothesis, not a confirmed supplier-side root cause. Historical 10–11 October success has not been reproduced or compared with its original request, endpoint, and account.

Next action: ask TBO to verify that the configured agency account and affiliate Search endpoint have the intended test/live Mumbai inventory enabled, supplying the current request and 201 response. Do not include passwords or Authorization headers. Do not switch to the alternate endpoint without assigned compatible credentials.

## Reproduction

`tmp/check-mumbai-root-cause.ps1` fetches current masters, compares database codes read-only, and runs sampled date checks. `-SearchOnly` uses the saved Mumbai master, compares endpoints, and scans all current Mumbai codes. Credentials are loaded locally and passed to curl through stdin; no credentials are written into evidence files.
