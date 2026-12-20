# Flight work handoff - resume here

Last updated: 24 October 2026, Asia/Calcutta.

User instruction: preserve this work log and continue from here when the user references this file. Read the current code and runtime state before making changes; this is a checkpoint, not a guarantee that processes or inventory remain unchanged.

## Workspace and current state

- Backend workspace: `C:\Users\flyal\OneDrive\Desktop\27082026\HotelFlight\HotelFlight`.
- Frontend/gateway project: sibling `ALNASA.PORTAL\ALNASA.PORTAL.UI`. Frontend source was inspected, but not edited during this work. It is outside the writable backend workspace.
- Main backend URL: `http://localhost:5248`; API base: `/api/Flight`.
- Last confirmed supplier environment: **Test**. Live credentials/URLs are held by the user; Live is NOT configured or verified by this session. Never start a real Live booking without explicit authorization.
- Background WebApi PID **39048**, started during PDF verification, caused Visual Studio MSB3021/MSB3027 DLL locks. It was stopped. The subsequent Debug build succeeded with **0 errors / 0 warnings** (`tmp/flight-unlocked-debug-build.log`). Do not restart another background server unnecessarily.
- At this handoff check, port 5248 has a NEW listener, PID **36160**. Treat this as a newly started user server and inspect before any stop/restart. PID files may still contain old IDs; never kill a PID without verifying the executable and current ownership/context.
- Prefer the user's Visual Studio F5 workflow. A second background instance will cause port conflicts and lock `WebApi/bin/Debug/net8.0/*.dll` during builds.
- Repository has MANY pre-existing modified/untracked files, including hotel changes. Do not revert or clean unrelated work. No Git commit/push was performed for this session.

## Verified Test booking outcomes

These were actual supplier Test bookings, followed by booking-detail verification and ticket PDF download. Do not replay the same passenger/itineraries merely to test again.

| Scenario | PNR | BookingId | Ticket number | Durable attempt(s) |
| --- | --- | --- | --- | --- |
| Direct supplier diagnostic, LCC one-way | EQT8SC | 2216885 | EQT8SC | 11 |
| Backend LCC one-way, 6E329 DEL-BOM 23 Dec | W2E1NN | 2216889 | W2E1NN | 15 |
| LCC return onward, DEL-BLR 23 Dec | LVBE8D | 2216893 | LVBE8D | 16 |
| LCC return inbound, BLR-DEL 26 Dec | CTVKHG | 2216894 | CTVKHG | 17 |
| LCC multicity, DEL-BOM-BLR 24/27 Dec | Q3DRWK | 2216895 | Q3DRWK | 18 |
| Non-LCC Air India multicity, AI887 + AI2641 24/27 Dec | 9PLQCD | 2216905 | 4849282429 | 19 Book, 20 Ticket |
| User's browser booking, IX1059 DEL-BBI + IX1025 BBI-BOM 23 Dec | I5GBXD | 2216918 | I5GBXD | 21 |

The Non-LCC case verified **Book/Held -> SyncBooking/Held -> ConfirmTicket -> SyncBooking/Ticketed**, with `IsLCC=false` and actual supplier passenger ticket number. Its first final lookup timed out; preserve that original failed assertion as historical evidence. Separate read-only final verification passed after the lookup fix. Do not claim the first entire run had zero failures.

Limits: separate Non-LCC one-way/roundtrip bookings, international journeys, child/infant scenarios, all airlines/SSR permutations, Live and production deployment have NOT been fully verified. Successful bookings are evidence for the cases above, not a guarantee for every inventory option.

## Implemented booking fixes

1. GST normalization in both supported request locations: trim and uppercase before structural/checksum validation. GST is mandatory only when the selected quote requires it; optional supplied company data must be complete and valid. This does NOT verify government registration/ownership.
2. PAN is forwarded only when `IsPanRequiredAtBook` or `IsPanRequiredAtTicket` requires it for the actual quoted leg. Optional passenger/guardian PAN is removed from the cloned outbound payload; required PAN remains. Ticket error 2 was observed with optional PAN, and no-PAN/policy-corrected requests succeeded. Different flights were used to avoid duplicate replays; supplier internal exception was not disclosed.
3. Fare mapping: YQTax is already included in Tax; do not add it twice. Preserve exact single-passenger quoted totals internally. Outbound passenger Fare uses documented request fields rather than response-only commission/PublishedFare/OfferedFare fields.
4. Supplier title casing, optional GST string representation, per-leg AgentReferenceNo and redacted final request auditing were corrected.
5. When no LCC add-on is selected, use only actual offered zero-price decline SSR entries. Do not invent NoMeal/NoSeat/NoBaggage objects or prices. Selected SSR identity/route/price validation remains enabled.
6. Booking details now has a separate configurable `BookingDetailsTimeoutSeconds` (default 120, bounded 1-180). Timeout returns HTTP 202/PendingVerification and instructs repeating only SyncBooking; transport errors remain distinguishable with HTTP 502/PendingVerification. Audit records timeout accurately.
7. Supplier GetBookingDetails uses one documented lookup mode: BookingId with optional PNR; otherwise PNR with supplied names; otherwise TraceId only. It no longer mixes all modes or fabricates BookingId=0.
8. Duplicate conflicts now return `existingAttempt` with attemptId, conflictType, state, original traceId, pnr/bookingId when available, stage and statusUrl, plus Retryable=false and Action=RetrieveExistingAttempt. These fields identify the old attempt across fresh searches. Roundtrip partial results remain preserved.

Main code locations: `WebApi/Services/FlightRuntime.cs`, `FlightWorkflowFilter.cs`, `WebApi/Controllers/FlightAPI/FlightController.Booking*.cs`, `FlightController.Ticket.cs`, `FlightController.Management.cs`, `FlightController.SsrValidation.cs`, `FlightController.Audit.cs`, `FlightBookingValidator.cs`, `TBOFlight/FlightSearchTbo.cs`, `FlightObject/FlightBookRequest.cs`.

## Repeated Blocked requests: proven context

- IX1465 DEL-BOM, 23 Dec 2026 18:10: old attempt **1**, original trace `11653f52-86a0-43bb-95db-1d7fde6098aa`, state **NeedsReview**, no verified PNR/ticket.
- IX1081 DEL-IXB + IX1547 IXB-BOM, 23 Dec: old attempt **2**, original trace `2f3f2ae3-9204-4e2b-b55a-cf71f664a9ce`, state **NeedsReview**, no verified PNR/ticket.
- User's fresh traces `8cd8cafb-7bb0-480c-b634-1f358706dd09` and `e6eb316c-d716-4560-b4ca-df9cc1a3ad31` hit duplicate protection before a new attempt was persisted. Searching attempts only by the NEW trace can therefore return nothing.
- Stable duplicate identity intentionally ignores refreshed tokens/TraceId, name casing, DOB, fare-consent and SSR changes. Do not advise changing passenger identity, generating a new key or deleting old rows to bypass unresolved attempts.
- A no-result lookup/expired trace is NOT definitive proof of no supplier booking. Keep old NeedsReview/Unknown attempts for supplier review; no uncertain attempts were erased or blindly replayed.
- Frontend gateway must preserve customer ownership checks before showing/following an old attempt reference. A returned backend reference does not grant the current customer ownership of an old trace.
- User eventually selected a fresh itinerary and completed browser booking I5GBXD successfully.

## Search behavior

- Supplier error 25 is a genuine no-result outcome for some route/date/source combinations, not necessarily an auth failure.
- DEL-BLR return 23/26 Dec returned no result with Sources=["6E"], but Sources=null returned 171 results and both legs ticketed.
- Use Sources=null for unrestricted search unless an explicit source selection is intended. Do not silently alter route/date/cabin or fabricate results.
- Some Non-LCC GDS private AND published quotes failed with error 23 / Corporate Code. Alternate quotes succeeded; the reviewed Non-LCC multicity fare ticketed. Never claim every GDS fare is authorized merely because it is labeled RegularFare/Publish.

## Dynamic PDF redesign: completed and running build verified

- User supplied design reference: `C:\Users\flyal\Downloads\Itinerary-I5GBXD.pdf` (4-page airline itinerary). Original file was not modified.
- Delivered actual booking PDF: `output/pdf/Itinerary-I5GBXD-redesigned.pdf` (2 pages, 83,658 bytes at final check).
- Existing endpoint remains `/api/ETicket/eticket?attemptId=...`; it generates PDF only from the owned, verified Ticketed snapshot. No new frontend endpoint/payload is needed.
- Renderer: `WebApi/Services/FlightIssuedTicketPdf.cs`. Aqua/coral theme, ALNASA wordmark, airline logo, PNR/BookingId, detailed passenger profile, ticket info, route/terminal/time cards, next-day indicator, connection duration, baggage, supplied add-ons, supplier passenger fare, lead contact, page numbers.
- All booking data is dynamic. Missing data is omitted or labeled Not provided. Supplier SSR codes remain when no human-readable description exists. No invented paid status, policy, contact details or totals; YQ is not double-counted. Full PAN/passport numbers are not printed.
- Test environment PDFs are visibly labeled TEST BOOKING.
- Agency text/contact options are server-side `FlightTicketPdf:AgencyName`, `SupportEmail`, `SupportPhone`; defaults use ALNASA and omit empty contacts.
- Air India Express logo asset `WebApi/FlightLogo/IX-ticket.png` extracted from the user reference. AI/6E PNG counterparts generated from existing packaged assets; other airline resources/fallbacks supported.
- Embedded regular/bold/italic Arial font families added. Both font resolver entry points use the same family mapping; removed noisy enumeration of every assembly resource. Logo scale uses floating-point division (integer division initially made the logo invisible; corrected and visually verified).
- HTTP 200 PDF downloads checked for attempts 21 (IX), 15 (6E) and 20 (AI/Non-LCC). Final PDF pages were rendered and visually inspected. Long-name/long-email/six-segment/two-passenger stress PDF was also rendered and checked.
- Last build succeeded with zero errors; **112 offline flight workflow checks passed** (`tmp/flight-ticket-design-checks.log`). These are offline checks, not 112 supplier bookings.
- Details: `docs/flight-ticket-pdf-design.md`.

## Frontend handoff

Read `docs/flight-checkout-frontend-final.md` for the exact contract. Key points:

- Fresh search/session and original supplier indices; do not reuse expired diagnostic indices.
- PAN/GST/passport/SSR are conditional on actual quote requirements. No sample/default GSTIN.
- One-way -> BookFlight; separate domestic return -> BookFlightRoundTrip with onward/return indices; multicity -> one supplier combined index via BookFlightMultiCity. Do not concatenate arbitrary multicity indices.
- Preserve actual offered SSR objects; obtain acceptance for price/time changes.
- Typed backend data uses camelCase; raw supplierResponse retains PascalCase.
- Non-LCC: Held -> ConfirmTicket -> final SyncBooking. LCC Book already invokes Ticket; do not ticket it again.
- HTTP 202/PendingVerification: preserve references and repeat only status lookup (10-second interval as indicated); HTTP 502/PendingVerification also must not trigger another Book/Ticket.
- Show Ticketed only with final verified passenger ticket numbers. Handle return legs independently and preserve HTTP 207 partial success.
- For HTTP 409, follow the authorized existingAttempt reference, not only the current trace. NeedsReview/Unknown requires review; don't silently retry.
- PDF download button can stay unchanged; re-download to see the backend redesign.

## Live setup: pending, do not silently enable

User says they possess Live credentials and URLs, but has not supplied the endpoint URLs in this chat. Passwords must NOT be requested in chat or placed in browser code/logs.

- Supplier profiles live in `dbo.FlightSupplierProfiles`; changing only appsettings credential fields does not override DB profile options.
- New searches select `Tbo:Flight:Environment` (environment variable `Tbo__Flight__Environment`) = Test or Live. Only one environment is active for NEW searches in a deployment. Existing bookings pin their original profile/version. Both enabled profiles may coexist.
- User-selectable simultaneous Test/Live search mode needs additional authorized environment-selection/access-control work; it is not currently implemented.
- Preserve the Test profile; create/configure a separate Live profile with exact TBO-provided Authenticate/Search/Quote/SSR/Book/Ticket/Details URLs, Live API credentials and approved outgoing server IP.
- Current Live URL validator permits HTTPS on `api.travelboutiqueonline.com` and enforces the flight BaseUrl service family. The user's exact Live endpoints must be checked before promising compatibility. Official generic docs sometimes show different auth hosts or separate Air/AirBook service directories; verify actual contracted endpoints rather than guessing or broadly disabling validation.
- Admin credential API exists: PUT `/api/FlightOperations/profile/{id}/credentials` (administrator server credential only), encrypting password with persistent Data Protection keys. Never expose admin credentials to frontend/browser.
- Hosting must persist the restricted Data Protection key ring, DB/migrations, HTTPS, CORS, gateway API credential and sufficient proxy/IIS request timeouts. A base-URL swap alone is not full deployment readiness.
- First verify Live Authenticate/Search/Quote without booking mutation. Real Live Book/Ticket needs explicit user authorization and reviewed itinerary/fare.

## Evidence, tools and safe resumption

- `docs/flight-booking-certification-2026-10-24.md`
- `docs/flight-nonlcc-verification-2026-10-24.md`
- `docs/flight-checkout-frontend-final.md`
- `docs/flight-ticket-pdf-design.md`
- `output/Flight-Postman-README.md`
- `output/Postman-OneWay-Success.redacted.json`, `Postman-RoundTrip-Success.redacted.json`, `Postman-MultiCity-Success.redacted.json`
- `output/Postman-NonLCC-Held-Ticket-Pending.redacted.json`, `Postman-NonLCC-Final-Verification.redacted.json`, `Postman-NonLCC-Main-Verification.redacted.json`
- `output/Flight-Test-Lifecycle.postman_collection.json`, `NonLCC-Verify-Existing.postman_collection.json`
- `output/Flight-Postman-Verified-2026-10-24.zip`, `Flight-NonLCC-Verified-2026-10-24.zip` (historical packages; inspect dates/content before assuming every later change is bundled).
- Newman 6.2.3 module: `.tmp/postman-npm-cache/_npx/75b90f33e80c3d7c/node_modules/newman`. Postman Desktop was unavailable; actual runs used importable v2.1 collections with Newman. Don't claim desktop UI testing.
- `scripts/run-flight-postman.cjs` accepts private JSON via stdin; can choose collection/report filenames inside output. Booking defaults disabled and Test auth required. Never rerun an uncertain itinerary. Review explicit acceptance inputs before enabling Test quote changes.
- `scripts/FlightPostmanSession` and `run-direct-flight-postman.cjs` are Test-only diagnostic tools using cached supplier sessions and durable reservation; do not expose their private output/token.
- `scripts/FlightPdfPreview` generates PDFs from a verified snapshot piped via stdin. It does not create supplier bookings.
- `scripts/render-flight-pdf.mjs` uses local `.tmp/pdf-tools` pdfjs-dist/@napi-rs/canvas. Python/Poppler were unavailable. Rendered intermediates are under `tmp/pdfs`; they contain passenger details and must not be published casually.
- Local server API credential is read from the sibling portal's `App_Data/FlightGateway.secrets.config`; do not print/copy it into this log. This file contains no supplier/API passwords or tokens.
- If NuGet restore is required, normal sandbox reads of the user NuGet.Config may fail; a reviewed escalation was used for the preview project restore. Existing projects generally build with `--no-restore`. Do not indiscriminately escalate or dump configuration.
- Before PDF authoring, apply the PDF skill workflow and render/inspect final output. Its artifact-start marker already ran once for this completed redesign; a future distinct artifact task follows its own skill instructions.

## First steps next session

1. Read this file and latest user request; inspect current port 5248 process and Authenticate environment safely.
2. Do not restart/stop a newly running Visual Studio server unless required by the user's task. If rebuilding, identify and stop only the verified workspace process, and make the resulting running/stopped state explicit.
3. For PDF-only checking, re-download existing I5GBXD/attempt 21; a new booking is unnecessary.
4. For booking errors, inspect the owned durable attempt and supplier trace first. No resets or blind mutation retries.
5. For Live setup, obtain only the non-secret exact endpoint URLs in chat; provision credentials through a secure server-side method, then verify endpoint validation and read-only lifecycle stages.
