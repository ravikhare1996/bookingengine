# Flight Test verification — 24 October 2026

Actual TBO Test bookings, ticket issuance and final booking details succeeded through the backend using a Postman v2.1 collection executed with Newman 6.2.3. Postman Desktop was unavailable. No Live booking was submitted.

| Journey | Route / departure | PNR / Test ticket number | BookingId | Attempt | State |
| --- | --- | --- | --- | --- | --- |
| One-way | DEL–BOM, 23 Dec, 6E329 | W2E1NN | 2216889 | 15 | Ticketed |
| Return onward | DEL–BLR, 23 Dec, 6E6515 | LVBE8D | 2216893 | 16 | Ticketed |
| Return inbound | BLR–DEL, 26 Dec, 6E2328 | CTVKHG | 2216894 | 17 | Ticketed |
| Multicity | DEL–BOM, 24 Dec, 6E6051; BOM–BLR, 27 Dec, 6E6335 | Q3DRWK | 2216895 | 18 | Ticketed |

Each final SyncBooking response contained actual passenger ticket numbers. All four PDFs downloaded from the restarted main backend with HTTP 200/application/pdf. The supplier Test ticket numbers equal the PNRs in these responses. The three Postman success reports have zero failed assertions; return verifies both PNRs separately.

A direct supplier Postman diagnostic also succeeded: PNR/ticket EQT8SC, BookingId 2216885, attempt 11. It used the managed Test session and the same durable duplicate guard. This supersedes the earlier hypothesis of a general account enablement failure.

## Root cause and corrections

The local GST failure came from rejecting lowercase GSTIN. Both supported GST locations now trim and uppercase before format/checksum validation. The supplied lowercase identifier passes structural/checksum validation after normalization; this does not verify registration or ownership. GST is required when the quote requires it; optional company information must be complete and valid when supplied.

Supplier Ticket error 2 was reproduced with unnecessarily supplied PAN. After request-contract corrections, a no-PAN API booking succeeded. The backend now forwards PAN only when either IsPanRequiredAtBook or IsPanRequiredAtTicket is true on the actual leg quote. Required PAN is preserved. The successful return and multicity API requests deliberately supplied PAN, verifying the backend policy. Different flights were selected to avoid replaying uncertain attempts. The supplier did not disclose its internal exception; this is an observed request-dependent failure, not a claim about PAN registration validity.

Other request corrections: canonical title casing; documented passenger Fare fields only; no double addition of YQTax to Tax; exact quoted single-passenger totals internally; optional GST string representation; actual offered zero-price NoMeal/NoBaggage/NoSeat defaults when no add-on is selected; distinct AgentReferenceNo for return legs. No SSR identity or price is fabricated. Final supplier request audit is redacted.

Search error 25 is separate from Ticket error 2. DEL–BLR return on 23/26 Dec returned no results with Sources=["6E"], but Sources=null returned 171 results across two groups and both selected legs ticketed. DEL–BOM return on 24/27 and 25/28 Dec still returned supplier error 25 with Sources=null. Multicity 24/27 Dec with Sources=["6E"] returned a combined index and ticketed. Results cannot be guaranteed for every route/date/source; do not fabricate results or silently substitute dates.

An initial unfiltered multicity selection changed fare/class at FareQuote; the runner stopped before booking. Earlier GDS quotes returned corporate-code/error 23. A later reviewed Non-LCC multicity selection successfully completed Book→ConfirmTicket→final booking details; see the Non-LCC update below.

## Validation and deployment

The final build passed 110 offline workflow checks, including PAN policy, GST conditions, Fare mapping, SSR filtering, request redaction, per-leg references, duplicate protection and booking-details lookup modes/deadlines. Build succeeded. The verified build runs on the portal backend at http://localhost:5248; the active supplier profile was confirmed as Test. Use a fresh portal search.

Old uncertain attempts remain recorded and were not replayed. Reconcile/review them before any new mutation of the same itinerary. The old failure-only support archive is historical evidence, not the current verification outcome.

Reports: output/Postman-OneWay-Success.redacted.json, output/Postman-RoundTrip-Success.redacted.json and output/Postman-MultiCity-Success.redacted.json. Frontend requirements: flight-checkout-frontend-final.md. Collection usage: ../output/Flight-Postman-README.md.

Official references: [Flight FAQ](https://apidoc.tektravels.com/flight/FlightFAQ.aspx), [Search](https://apidoc.tektravels.com/flight/Search.aspx), [Ticket example](https://apidoc.tektravels.com/flight/Ticket_Jason.aspx).

## Non-LCC verification update

Non-LCC Air India multicity also passed Book/Held → ConfirmTicket → final SyncBooking/Ticketed: PNR 9PLQCD, BookingId 2216905, passenger ticket 4849282429. The backend status-lookup fix passed 110 workflow checks and is deployed on port 5248. See flight-nonlcc-verification-2026-10-24.md for the preserved initial timeout and final successful verification. Separate Non-LCC one-way/return bookings remain unissued.
