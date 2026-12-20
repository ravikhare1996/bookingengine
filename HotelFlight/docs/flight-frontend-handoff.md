# Frontend handoff for the updated flight backend

Based on the current backend source. Base routes below are the actual flight API routes; a browser should access them through the application's authenticated server/proxy. This document specifies integration changes; it does not claim that the proxy or existing application login integration has already been implemented.

## 1. Mandatory authentication integration

The updated flight API requires:

```http
Authorization: Bearer <flight-api-client-credential>
Content-Type: application/json
```

This Bearer credential is NOT the TBO TokenId, NOT a JWT issued by Authenticate, and NOT the existing application's login token unless an explicit server integration maps that login to the flight API credential.

Recommended request path:

```text
Browser -> application server/proxy (existing user login) -> flight API -> TBO
```

The application server authenticates the customer, checks booking ownership, and attaches the flight API credential server-side. Do not expose the server/admin credential in JavaScript bundles, browser storage or public build environment variables.

Important current boundary: FlightApiClients authenticates an API client and assigns its OwnerId. It is not an end-user login implementation. If all users share one service credential, all their flight records have the same API OwnerId. The server integration must enforce individual customer access, or use separately provisioned owners/credentials. Merely hiding a shared key in a proxy does not provide end-user booking isolation. Search, quote, booking, status and downloads for the same booking must retain the correct owner mapping.

Even GET /api/Flight/Authenticate now requires the backend credential. It cannot bootstrap the new Bearer credential. Once the server integration is configured, the browser does not need to call supplier Authenticate before each search: supplier authentication is automatic.

Authenticate currently returns a compatibility value `tokenId: "server-managed"`. Search returns `response.tokenId: "session:<TraceId>"`. These are placeholders, not supplier tokens or authentication credentials. The backend replaces incoming TokenId with its real supplier token before validation. New JSON requests may omit TokenId, TokenAgencyId, TokenMemberId and EndUserIp. Never send supplier username/password/ClientId from the browser.

## 2. Preserve the existing search UI and store the correct selection

The search route remains POST /api/Flight/SearchFlightsAsync. Existing search fields remain supported. Ensure the JSON content type is present so the backend can inject its supplier session fields.

Save these in checkout state:

- TraceId from the successful search.
- Journey type and the selected supplier ResultIndex or outward/return indexes.
- Entire selected itinerary, including every nested segment group.
- Passenger counts/types used in the search.
- Latest FareQuote fare/currency and the updated ResultIndex.
- Selected supplier SSR objects with their original codes, segment identities and prices.
- A client booking-intent UUID and, once available, PNR, supplier BookingId and attempt IDs.

Do not change passenger count/types after search and reuse the old selection. Run a fresh search when those change. Do not reconstruct ResultIndex from flight numbers, array positions or airport codes.

Default application checkout expiry is 15 minutes. The current search response does not expose an exact ExpiresUtc value; any frontend timer is informational and must match deployment configuration. A backend expiry rejection is authoritative. An existing held/issued booking remains accessible after checkout expiry.

## 3. Route by the actual selected result shape

| Selected itinerary | Booking route and selection fields |
| --- | --- |
| One-way, domestic or international | POST /api/Flight/BookFlight with TraceId and ResultIndex. |
| Return with separate outward and inward results | POST /api/Flight/BookFlightRoundTrip with TraceId, OnwardResultIndex and ReturnResultIndex; omit ResultIndex. |
| Combined international return | POST /api/Flight/BookFlightRoundTrip with TraceId and one ResultIndex; omit OnwardResultIndex/ReturnResultIndex. BookFlight also supports this single selected itinerary. |
| Multicity combined result | POST /api/Flight/BookFlightMultiCity with TraceId and one supplier ResultIndex. BookFlight is the same underlying flow. Preserve all segments; do not create independent one-way bookings. |
| Supplier special return | Retain the supplier's combined ResultIndex and IsSpecialReturn flag. Do not concatenate indexes as a general return-booking strategy. |

Search result shape remains compatible with the existing backend DTO:

- One-way/multicity: `response.results` is a list.
- Separate return: `response.results.onward` and `response.results.return` contain options.
- Combined international return: a combined itinerary can appear in `response.results.onward`, with `response.results.return` empty. This is not a missing return flight: inspect all segments of the combined option. The option's flightType can be InternationalReturn.

Do not force two selections just because the user chose Round Trip. Use the returned grouping.

## 4. Quote, passenger form and price consent

After selection, keep the existing POST /api/Flight/GetFareQuote and POST /api/Flight/GetSSR integration where used. FareRule is available at POST /api/Flight/GetFareRule. The backend also verifies/reprices before a new booking mutation.

From FareQuote, display and enforce the applicable passport, DOB, PAN, GST, seat and meal requirements. Keep the complete selected SSR objects. Do not replace actual SSR prices with zero or manually invent Code/Origin/Destination/WayType values. For return selections, retain enough supplier metadata to identify each direction.

FareQuote can return a refreshed ResultIndex. Use that returned index in the next booking request. Display updated fare/currency and itinerary changes before asking for confirmation. Only after the customer explicitly accepts the current change send:

```json
{
  "IsPriceChangedAccepted": true,
  "IsTimeChangedAccepted": true
}
```

These are independent flags: set only the flag actually accepted. Do not default them to true, and reset acceptance when a new change is presented. IsPriceChangeAccepted remains an accepted price-flag alias.

Keep the existing valid passenger payload. Example selection envelope, where Passengers is the existing complete passenger array:

```javascript
const payload = {
  TraceId: checkout.traceId,
  ResultIndex: checkout.latestResultIndex,
  Passengers: checkout.passengers,
  GST: checkout.gst,
  IsPriceChangedAccepted: checkout.priceChangeAccepted === true,
  IsTimeChangedAccepted: checkout.timeChangeAccepted === true
};
```

For separate return booking, replace ResultIndex with OnwardResultIndex and ReturnResultIndex. Do not send conflicting selection forms together.

## 5. Submit once and preserve the idempotency key

Create one UUID when a booking intent is prepared. Disable the submit button while a mutation is pending. Send a stable Idempotency-Key header through the application proxy; the proxy must forward it.

```text
Initial BookFlight / BookFlightRoundTrip: <intent-uuid>:book
ConfirmTicket for a specific held PNR:   <intent-uuid>:ticket:<supplier-booking-id>
```

Retries of the same operation use the same key. Each held PNR's ConfirmTicket needs its own key: do not reuse the same Ticket key for both domestic-return PNRs. Keys must be at most 100 characters.

Persist non-sensitive intent/trace/recovery references across a page refresh. Do not generate a new intent/key just because the browser timed out. Never configure Axios/fetch middleware to automatically retry booking, ticketing or cancellation mutations on a timeout/5xx response.

## 6. Booking accepted does not mean ticket issued

The normal BookFlight response exposes bookingState, nextAction, pnr, bookingId, traceId and isLCC. Follow the actual response instead of using HTTP 200 or success=true as a ticket-confirmation signal.

| State | Customer UI and next action |
| --- | --- |
| Held | Reservation held; ticket not issued. For a non-LCC Book result, offer/continue the deliberate ConfirmTicket step. |
| InProgress / PendingVerification / Unknown | Show processing/verification. Retrieve attempt status; do not submit the mutation again. |
| Ticketed | Issued ticket verified. Display actual passenger ticket numbers and enable ticket download. |
| NeedsReview | Show that the booking needs support verification. Preserve references; do not present a fresh Book button for the same uncertain attempt. |
| Rejected | This attempt was explicitly rejected before a confirmed booking identity, such as a fare/time rejection. Show the relevant correction/consent flow; retain the same operation identity. |

Non-LCC flow:

```text
BookFlight -> Held PNR -> ConfirmTicket -> PendingVerification -> Ticketed
```

Example held-booking confirmation:

```json
{
  "TraceId": "<original-trace-id>",
  "PNR": "<held-pnr>",
  "BookingId": "<supplier-booking-id>",
  "IsPriceChangedAccepted": false,
  "IsTimeChangedAccepted": false
}
```

Send it to POST /api/Flight/ConfirmTicket, with any required Passport details. Passport.PaxId must be the actual ID from the booked passenger list, not the array index plus one. The backend also supports deriving international document details from actual booked passengers and supplied passenger documents.

For LCC, BookFlight already calls Ticket internally. Its initial success is PendingVerification. Do not call ConfirmTicket again just because the response was successful. ConfirmTicket acceptance itself returns HTTP 202 / PendingVerification; it still is not final issuance.

## 7. Return booking must show each leg separately

A separate return can have different airline types and separate PNRs. One leg can be held, another ticketed, and another uncertain. Confirm only non-LCC held legs, individually, with their own supplier BookingIds and Ticket idempotency keys.

The return endpoint currently returns `data: [{type:"Onward", data:...}, {type:"Return", data:...}]` on complete operations. It does not provide one universal bookingState field. Use the attempt/status API for authoritative per-leg state.

HTTP 207 / PartialSuccess is a real partial outcome. Preserve whichever references appear in onwardBooking, completedLegs, data or other leg-specific response fields, and retrieve attempts for the original TraceId. Display the successful/reserved leg and the pending/failed leg separately. Do not treat 207 as a fully issued return ticket and do not resubmit the whole return request blindly. Axios/fetch consider 207 a successful HTTP response, so branch on it before generic success handling.

## 8. Status and recovery API sequence

Retrieve current attempts through the same authenticated owner mapping:

```http
GET /api/FlightOperations/attempts?traceId=<url-encoded-original-trace>
GET /api/FlightOperations/attempts/<attempt-id>
```

The list endpoint returns a direct array. Its dictionary keys retain SQL names: Id, JourneyType, Stage, Leg, TraceId, PNR, SupplierBookingId, State, LastTicketDate, CreatedUtc and UpdatedUtc. Detail returns an object with attemptId, state and supplierResponse using the normal web serializer's camelCase. The embedded supplierResponse keeps the supplier's own JSON casing. Do not assume one casing convention for all three structures.

Book and Ticket can be two records for the same PNR. Group them by supplier BookingId/PNR for display; do not count them as two journey legs. Retain the Onward/Return association from the Book attempt when the Ticket attempt's Leg is null.

When a PNR/booking reference is known, details can also be refreshed with:

```http
POST /api/Flight/SyncBooking
Content-Type: application/json
```

```json
{
  "TraceId": "<original-trace>",
  "PNR": "<pnr>",
  "BookingId": "<supplier-booking-id-as-string>"
}
```

Use a string for BookingId in SyncBooking. With only an uncertain TraceId, supply the lead passenger FirstName/LastName when available; prefer attempts for per-leg recovery when a return shares one TraceId.

Poll the DB-backed attempt API at a reasonable interval such as 10 seconds. After roughly two minutes of active polling, offer manual refresh/support and keep the pending state; do not convert elapsed UI time into booking failure. The backend worker continues verification independently and never blindly repeats Book/Ticket. Avoid repeatedly calling the supplier-backed SyncBooking at high frequency.

## 9. Error handling before the generic error/success toast

| HTTP/body | Handling |
| --- | --- |
| 200 + Held / PendingVerification | Show that actual state, not Ticket Confirmed. |
| 202 | Processing; start status retrieval. |
| 207 | Partial result; retain every completed leg/reference. |
| 400 or 409 + isPriceChanged / isTimeChanged | Show updated fare/itinerary and collect consent. These flags are not limited to HTTP 409. |
| 409 + expired session / wrong selection / profile changed | Fresh search when explicitly required. Do not discard any existing booking attempts. |
| 409 + existing attempt/idempotency reference | Retrieve current status; do not generate a new key and retry. |
| 401 | Distinguish flight API credential failure from supplier errorCode=6. Supplier token rejection does not automatically mean the customer logged out. No automatic mutation replay. |
| 403 | Operation is restricted; do not solve this by exposing an admin credential to the browser. |
| 404 on an owned reference | Show unavailable/not found and retain diagnostic references; do not switch owners or environments to bypass the check. |
| Timeout / 502 / 503 / 504 after submission | Outcome can be uncertain. Keep intent/key/TraceId and retrieve attempts. |

Some existing error routes return plain text rather than an object. The API client should tolerate both. Include correlationId and booking references in support diagnostics, without logging documents, credentials or the full passenger form to the browser console.

## 10. Actual e-ticket download

When an owned attempt is Ticketed:

```http
GET /api/ETicket/eticket?attemptId=<verified-attempt-id>
```

Download through the authenticated server/proxy using a blob/stream response. The browser should save the returned PDF. A plain anchor to the protected flight API does not attach the server Bearer credential.

The old parameterless sample ticket request is no longer a real ticket flow. Without a valid attemptId the route rejects the request; an unverified/non-owned attempt is not downloadable. The legacy static invoice sample endpoint returns 410. The existing owned `/api/Flight/download/<pnr>` route is a proforma download and does not prove ticket issuance.

Ordinary customer UI must not call supplier Logout, GetAgencyBalance, CheckCancellationStatus or SearchTickets directly: those existing routes are administrator restricted. Use the owner-scoped attempt endpoints for the booking list/status in the current contract. Customer logout ends the application's login session, not the shared TBO agency session.

## Acceptance checks for the frontend integration

- Search/quote/book/status/download all pass through the intended authenticated owner mapping.
- No server/admin/TBO credential is present in the browser bundle or browser storage.
- One-way, separate return, combined international return and multicity selections send the correct index form.
- Passenger changes trigger a fresh search; new quotes update both visible price and selected ResultIndex.
- Changed fare/time requires explicit acceptance; SSR prices and currency remain supplier-derived.
- Double-click, page refresh and network timeout retain one booking intent and its references.
- 200 Held, 202 PendingVerification and 207 PartialSuccess never display a fully issued ticket automatically.
- Both domestic-return held PNRs can be confirmed separately with different Ticket keys.
- Processing, partial issuance and NeedsReview remain visible after navigating away and returning.
- Only an owned, verified Ticketed attempt enables actual PDF download.

These are contract/integration checks. The frontend application itself was not inspected or edited as part of this handoff.
