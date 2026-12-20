# Non-LCC Test booking and ticket verification — 24 October 2026

Actual Air India/GDS (source 4) Non-LCC booking, ticketing and final booking details succeeded through the backend using Postman v2.1 collections and Newman 6.2.3. No Live booking was submitted.

| Field | Verified value |
| --- | --- |
| PNR | 9PLQCD |
| BookingId | 2216905 |
| Passenger ticket number | 4849282429 |
| TicketId / actual supplier PaxId | 2519852 / 3533407 |
| IsLCC / final state | false / Ticketed |
| First segment | AI887, DEL–BOM, 24 Dec 2026 22:00 |
| Second segment | AI2641, BOM–BLR, 27 Dec 2026 18:40 |
| Durable attempts | 19 (Book), 20 (Ticket), both synchronized Ticketed |

The sequence was Search → FareRule → FareQuote → optional SSR unavailable (27) → Book HTTP 200/Held → SyncBooking HTTP 200/Held → ConfirmTicket HTTP 202 with actual ticket number → final SyncBooking HTTP 200/Ticketed. No Book or Ticket call was repeated. The Test quote's class/fare changes were reviewed; the run explicitly accepted changes with a preflight published-fare ceiling of INR 20,000. These acceptance inputs are not defaults for customer bookings.

The initial final lookup timed out after 30 seconds. The first lifecycle report preserves that failed final assertion rather than hiding it. A separate read-only verification after the backend fix passed all assertions, including IsLCC=false and actual passenger ticket numbers. The same read-only verification is also run against the restarted main backend on port 5248. The ticket PDF is generated only from the verified persisted snapshot.

## Backend correction

GetBookingDetails now uses one documented request mode: BookingId with optional PNR; otherwise PNR with supplied names; otherwise TraceId only. It no longer mixes all lookup modes or sends a fabricated BookingId=0. Internal ownership/profile checks still use the caller's original trace and booking identifiers.

Booking details has an independent configurable deadline (`BookingDetailsTimeoutSeconds`, default 120 seconds, bounded to 1–180). A lookup timeout now returns HTTP 202 with PendingVerification and instructions to repeat only SyncBooking. Transport failures return HTTP 502/PendingVerification. These responses must never trigger a new Book or Ticket. Timeout diagnostics are recorded as Timeout rather than generic failure.

110 offline workflow checks passed; build succeeded with zero errors. The updated verified build is deployed on port 5248. Frontend must retain Held/PendingVerification states and handle the separate ConfirmTicket step for Non-LCC.

## Evidence and limits

- `output/Postman-NonLCC-Held-Ticket-Pending.redacted.json`: original actual lifecycle and initial lookup timeout.
- `output/Postman-NonLCC-Final-Verification.redacted.json`: final read-only verification on the temporary verified backend, zero failed assertions.
- `output/Postman-NonLCC-Main-Verification.redacted.json`: read-only verification on the deployed main backend.
- `output/NonLCC-Verify-Existing.postman_collection.json`: safe read-only collection with no Book/Ticket request or embedded credential.
- `output/Flight-Test-9PLQCD-ticket.pdf`: issued Test ticket document containing authorized passenger details.

This successful Non-LCC case is multicity. Earlier one-way GDS private and published selections failed FareQuote with error 23 (Corporate Code); alternate read-only quotes did succeed, but separate Non-LCC one-way and roundtrip bookings were not issued in this verification. Do not claim every route/date/fare is bookable. No uncertain earlier booking was replayed.

Official contracts: [Book](https://apidoc.tektravels.com/flight/Book.aspx), [Non-LCC Ticket](https://apidoc.tektravels.com/flight/Ticket.aspx), [GetBookingDetails request modes](https://apidoc.tektravels.com/flight/GetBookingDetails.aspx).
