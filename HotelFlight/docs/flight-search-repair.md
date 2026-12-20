# Flight search repair — 23 October 2026

- Airport suggestions now rank an exact case-insensitive IATA code before code prefixes and other matches. Existing response fields are unchanged. Running backend verification: `del` first result DEL/Delhi; `bom` first result BOM/Mumbai.
- Portal `FlightGatewayController.Call` now rewinds the request stream before JSON reading. ASP.NET MVC's JSON value provider can consume it before the action executes. The reader leaves the stream open and uses `DateParseHandling.None`, preserving TBO date strings without timezone or formatting changes. This shared parser handles one-way, return and multicity requests.
- Portal and backend builds succeeded. Existing 42 backend workflow checks passed. The updated backend is running on port 5248.
- Read-only TBO Test search checks: DEL–BOM one-way on 2026-12-23 HTTP 200; DEL–BOM–BLR multicity on 2026-12-23/26 HTTP 200. DEL–BOM return on those dates reached TBO and returned supplier ErrorCode 25, `No result found` (HTTP 400 under the existing supplier-error contract). This is not a gateway parser rejection.
- No SQL migration, browser credential or request-schema change is required. Reload the portal and sign in again if its application recycle expired the session. Authenticated end-to-end portal testing remains to be done with a customer session; no login or CSRF protection was bypassed.
- No booking or ticket issuance was performed.
