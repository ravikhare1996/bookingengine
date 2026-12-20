# Checkout contract and GST correction

## GST

Use the latest FareQuote requirements for the actual selected itinerary. For separate domestic return results, evaluate both leg quotes.

| FareQuote | UI and payload |
| --- | --- |
| `IsGSTMandatory: true` | Require complete company GST information on the lead passenger. |
| `IsGSTMandatory: false`, `GSTAllowed: true` | Offer an optional GST checkbox. When unchecked, omit every company GST field. |
| Both false | Hide GST entry and omit company GST fields. |

Complete GST information means GSTNumber, GSTCompanyName, GSTCompanyAddress, GSTCompanyContactNumber and GSTCompanyEmail. Do not populate sample/default company identifiers. Preserve the user's company information when they choose to supply GST. Put it on the lead passenger or use the supported top-level GST object; avoid conflicting copies.

Normalize the identifier before submission:

```javascript
const gstNumber = inputGST.trim().toUpperCase();
```

The backend now applies the same normalization for both supported locations. The reported `36ACCFA5916B1zu` becomes `36ACCFA5916B1ZU`, which passes the structural/checksum validator. Structural validation does not establish registration status or ownership.

Do not make PAN, passport or GST universally required because an example request contains those fields. Use the quoted flags and the applicable passenger/airline requirements. Do not silently discard invalid company information just to submit a booking.

## Journey mapping

| Search selection | Booking request |
| --- | --- |
| One-way | `BookFlight`: fresh TraceId and ResultIndex. |
| Domestic normal return with separate groups | `BookFlightRoundTrip`: fresh TraceId, OnwardResultIndex and ReturnResultIndex; omit ResultIndex. |
| Combined return | `BookFlightRoundTrip`: one combined ResultIndex and TraceId. |
| Multicity | `BookFlightMultiCity`: one supplier ResultIndex covering all selected segments and its TraceId. |

Keep all original supplier SSR identity/route/price fields. Selected SeatDynamic and MealDynamic must correspond to the correct segment. Do not force WayType to 1 or 2; preserve the offered value. Do not invent NoMeal, NoSeat or zero prices. An optional SSR error 27 with no selection is not evidence that Search failed.

The backend fetches a fresh quote and maps passenger fares. Do not manually add YQTax to Tax: YQTax is already part of Tax. Frontend fare values cannot override the backend's quote mapping.

## Booking and ticket state

Disable repeated submissions while a booking is pending. Preserve one booking intent / idempotency key across retries. A supplier technical error or transport timeout is an uncertain outcome: retrieve attempts and SyncBooking before any new mutation.

On HTTP 409, read `existingAttempt` if present: `attemptId`, `conflictType`, `state`, original `traceId`, `pnr`, `bookingId`, `stage`, and `statusUrl`. `SamePassengerItinerary` means the passenger/flight/date already has an attempt across searches; `IdempotencyKeyReused` means an existing key was used for a different attempt. The root `traceId` is the current request and can have no attempts. Look up the referenced existing attempt through the authenticated gateway, preserving customer ownership checks; never grant ownership of an old trace solely because the backend returns it. If the portal cannot establish customer ownership, show a review/support reference rather than exposing protected booking data. Keep retries disabled until the earlier outcome is resolved. A new search/key, name casing, DOB, price, or SSR change does not clear an unresolved itinerary attempt. Do not delete attempts or reset NeedsReview to enable another booking.

During the browser test, IX1465 on 23 Dec 2026 conflicted with old attempt 1 (NeedsReview), while IX1081+IX1547 conflicted with old attempt 2 (NeedsReview). These were different flights, both already represented by unresolved attempts. A fresh 23 Dec DEL–BOM search returned other direct IndiGo options including 6E6022 at 14:10 and 6E675 at 08:45; these were not in the recorded attempt itineraries at the time of the check. They still require fresh quote/availability validation. Do not reuse diagnostic traces/indices.

For LCC, BookFlight invokes Ticket directly. For Non-LCC, BookFlight creates a held PNR and ConfirmTicket issues it using that PNR, BookingId and actual supplier passenger IDs. ConfirmTicket must not be called again for an already ticketed LCC result. Separate domestic-return legs can have different states and separate PNRs.

Show Ticketed only after SyncBooking/GetBookingDetails verifies actual passenger ticket numbers. HTTP 200 from Search/Book is not ticket evidence. Treat HTTP 207 as partial success and retain completed legs.

Non-LCC is now verified with Air India Test PNR 9PLQCD: Book → Held → ConfirmTicket → final SyncBooking/Ticketed. HTTP 202 from SyncBooking means the status lookup is pending; keep the existing PNR/BookingId and retry only SyncBooking. Do not repeat Book or ConfirmTicket. A status transport error (HTTP 502/PendingVerification) also requires lookup/review rather than a new mutation. The backend now uses an independent booking-details timeout and the documented lookup mode.

## PAN, sources and response casing

Use `IsPanRequiredAtBook` / `IsPanRequiredAtTicket` from each selected quote. Do not prefill PAN for every booking. The backend now omits passenger/guardian PAN when neither flag requires it; required PAN is retained. Return and multicity ticketing passed with PAN supplied at the frontend boundary and omitted by this policy.

Use `Sources: null` for an unrestricted search unless the user explicitly selects a source. A source filter can remove all results: DEL–BLR return returned error 25 with `["6E"]` and 171 results with `null`. Do not silently change route, dates or cabin to produce results. A genuine supplier no-result response needs an empty-state message and editable search.

Typed backend `data` uses camelCase; raw `supplierResponse` retains supplier PascalCase. Keep those contracts distinct when reading flags, indices, booking state and ticket numbers. Show changed fare/time for acceptance before passing `IsPriceChangedAccepted` / `IsTimeChangedAccepted`.

## Applied backend changes

The verified build has been restarted on the portal backend at port 5248. One-way, both return legs and multicity issued Test tickets and passed final booking-detail verification. Run a fresh search; old TraceIds and ResultIndexes are diagnostic evidence only. The portal UI source was not modified; apply the UI requirements above in its project.

References: [TBO Flight FAQ, GST and booking flow](https://apidoc.tektravels.com/flight/FlightFAQ.aspx), [API guide](https://apidoc.tektravels.com/flight/APIGuide.aspx), [Search fare fields](https://apidoc.tektravels.com/flight/Search.aspx), [Ticket](https://apidoc.tektravels.com/flight/Ticket.aspx).
