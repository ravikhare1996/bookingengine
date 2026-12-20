# Hotel pathway review

Reviewed the supplier's [Pathway](https://apidoc.tektravels.com/hotelnew/Pathway.aspx), [Book specification](https://apidoc.tektravels.com/hotelnew/HotelBook.aspx), [PreBook specification](https://apidoc.tektravels.com/hotelnew/HotelPreBook.aspx) and [validation document](https://apidoc.tektravels.com/hotelnew/apivalidation.aspx).

## Application flow

Search → select one offer → PreBook with the unchanged BookingCode → collect required passenger information and accept the price/policies → Book → GetBookingDetail. A hold requires GenerateVoucher before its deadline. A pending booking requires a booking-detail lookup after 120 seconds. These follow-up actions must be included in certification cases; the booking endpoint does not automatically run them.

## Implemented checks

PreBook sends only BookingCode and rejects a returned offer with a different code. Success responses retain sessionId from headers and traceId from the body. Booking checks room grouping, adult lead/contact details, IPv4, supplier net price, PAN format/count, corporate eligibility, GST eligibility, duplicate names, space/special-character/length restrictions, package flags, arrival/departure transport and required passports. Policy-only changes return HTTP 409 too.

Authentication defaults a blank ClientId to ApiIntegrationNew and serializes concurrent refreshes. Tokens are reused until midnight India time within one process. Existing nonblank ClientId configuration remains authoritative. Process restarts and multiple instances still require a shared token store to guarantee a single daily token across the deployment. The supplier's quoted daily window does not specify a timezone; India time is an implementation assumption to confirm during certification.

## Open certification items

- Guardian PAN: supplier material permits it but does not specify the request property names or structure. Current validation still requires passenger PAN when mandatory. Obtain the exact guardian schema before enabling that path.
- PAN ownership and name matching: format validation is local; authenticity, guest identity and agency/TBO PAN exclusion require supplier verification or trusted reference data. No tax-identity lookup is implemented.
- Nationality: resolve destination country from trusted city/hotel master data before enforcing Indian-only nationality for international destinations. Current search validates country-code syntax only.
- The older sample accepts null lead contacts, whereas the Book specification requires them. This implementation now requires contacts. The Book page says child age <=12, while existing search/booking models allow older children; confirm age rules with the supplier before changing occupancy behavior. Existing booking child range remains 0–17.
- Name-length documentation differs: the pasted earlier example described an offset minimum, but the validation page describes a literal minimum. The validator follows the latter, with at least one character and a positive maximum when supplied.
- Capture JSON request/response evidence, errors and session/trace identifiers for every certification method. Current audit persistence is not a complete certification-log exporter; failure responses and search headers need additional capture. Do not treat local mock tests as supplier certification evidence.
- Obtain the supplier's mandatory case matrix and sample-verification request reference. Execute the prescribed searches, booking/voucher paths and GetBookingDetail per case before assembling the submission. No live booking, support submission or certification approval was performed during this review.

The pathway page loaded, but its second linked diagram returned HTTP 404 during review. The method pages were used to verify the textual flow above.
