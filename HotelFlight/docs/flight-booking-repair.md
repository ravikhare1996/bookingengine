# FareQuote, booking and ticket repair

## Confirmed failure

The database Test profile and ignored local overrides mixed two API families: Search used `http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest/Search`, while FareQuote, FareRule, SSR, Book and Ticket used `https://apitest.tektravels.com/Flight/...`. Actual Test verification reproduced a DNS/transport failure for FareQuote at the latter host.

The FareQuote client also discarded diagnostics when its envelope had no inner `Response`. The controller then returned a generic HTTP 500. This hid the underlying endpoint, timeout or parsing failure.

## Changes

- Corrected the RAVI123 Test profile and ignored local flight URL overrides to the documented Test REST service. The Test profile is now version 2; previous search sessions were expired and the old cached supplier token invalidated. There were zero held or uncertain attempts when the correction was applied. Live was not changed.
- Added endpoint validation: flight method overrides must belong to the configured flight BaseUrl service family. Shared authentication/logout/balance services remain separate.
- FareQuote now retains raw JSON, HTTP status, timeout and transport/parsing diagnostics even when its envelope is missing. Public FareQuote and all one-way/multicity, separate-return, special-return and direct-ticket quote call sites use the same failure handling. Timeout returns 504; transport/malformed response returns 502; supplier rejection retains its error and original JSON. Failed quotes cannot authorize mutation or register a new allowed result index.
- Quote logs distinguish Timeout, Failed and Success, including transport metadata. Original SSR error JSON is returned through the correct JSON serializer rather than exposing a Newtonsoft enumerable representation.
- Portal deadlines are bounded by operation: Search 270s; quote/rule/SSR and ordinary reads 180s; BookFlight/BookFlightMultiCity/ConfirmTicket 660s; BookFlightRoundTrip 1200s. These include multiple preflight calls and 300-second supplier mutation calls. ASP.NET execution timeout is 1260s. A gateway timeout still does not prove a booking failed; recover its attempt status.
- Non-LCC held-ticket document preparation now uses actual supplier PaxIds for domestic and international passengers. It merges supplied and stored DOB/documents, rejects duplicate/foreign PaxIds and ambiguous names, and permits domestic DOB-only document entries without requiring an optional passport. Missing required DOB is reported before Ticket is sent. Failed pre-ticket booking lookup preserves the supplier response.

## Flow checked against TBO

LCC uses Ticket with the selected supplier index and passengers. Non-LCC uses Book to hold a PNR, followed by Ticket using that PNR/BookingId and actual passenger identifiers. Uncertain outcomes are recovered using GetBookingDetails, without automatically repeating Book/Ticket. Ticketed status requires actual passenger ticket numbers. Separate domestic return legs remain separate; combined international return and multicity retain their supplier itinerary index.

References: [Pathway](https://apidoc.tektravels.com/flight/Pathway.aspx), [FareQuote](https://apidoc.tektravels.com/flight/FareQuote.aspx), [Book](https://apidoc.tektravels.com/flight/Book.aspx), [Ticket](https://apidoc.tektravels.com/flight/Ticket.aspx), [GetBookingDetails](https://apidoc.tektravels.com/flight/GetBookingDetails.aspx).

## Evidence and limits

- Backend and portal builds passed; 70 offline workflow checks passed. Added cases cover lost FareQuote diagnostics, failed quote blocking, token errors, exact raw response retention, log status, LCC/non-LCC ticket payload forms and domestic/held passenger document validation.
- Actual domestic TBO Test: DEL–BOM, 23 December 2026; return or subsequent BOM–BLR sector on 26 December. All three search, FareQuote and FareRule flows returned HTTP 200. One-way and return SSR returned 200; the selected multicity result returned supplier ErrorCode 27, `No SSR details found`, preserved under the existing HTTP 400 business-error contract.
- Actual international TBO Test on the final build: DEL–DXB one-way and return, and DEL–DXB–BKK multicity on the same dates. Search/FareQuote/FareRule returned HTTP 200 for all three journeys (165/215/106 search results). One-way/return SSR returned 200; multicity SSR returned the original supplier ErrorCode 27, `No SSR details found`. The temporary server stopped afterward.
- The existing 16 portal booking contract tests passed. Database verification confirmed Test version 2 enabled, Live version 1 disabled, and durable workflow events present.
- Read-only verification runs on a temporary port and stops its own process afterward. No second backend is left running on port 5248. No real Book, Ticket, cancellation or Live request was performed. Successful ticket issuance has not been certified by these read-only checks.

## Local use and SQL

Stop and restart the Visual Studio backend, reload/sign in to the portal and run a **fresh search**. The previous profile-version search sessions cannot be reused. Browser supplier-token placeholders are still supported; no raw credential belongs in browser code.

The database correction has already been applied locally. For a separate database, review `WebApi/Database/FlightRepairTestEndpoints.sql`; it changes Test only and refuses to run while held/uncertain attempts exist. No table migration is required for this repair.
