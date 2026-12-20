# Hotel invoice download

The existing Download / print voucher button first POSTs to `hotels/booking-detail` using the selected booking lookup identifiers, then POSTs to `HotelInvoice/generate` through the booking page's fetch helper. Invoice fields come from the fresh lookup, not stale booking-success/list/search state. Only the reservation identifier may fall back to the selected record. A different returned booking ID is rejected. `HotelApiBaseUrl` in Web.config includes `/api/` (development: `http://localhost:5248/api/`). Existing authentication behavior, timeout and escaped page alerts are retained.

Required frontend data: reservationNo, hotel.name, primaryGuest.name, bookingDetails containing a valid stay date pair or positive nights, and 1-200 non-null roomBreakup objects. Dates are normalized to yyyy-MM-dd. When dates are valid, missing nights are omitted so the backend calculates them.

Amounts are optional. Only supplied finite numbers are sent, including actual zero values. Unknown amounts are omitted, especially payments/refund; no zero defaults or frontend financial calculations are used. The entire totals object is omitted if no actual totals are available; partial totals are allowed. The correct property is payAtHotel. Invalid supplied numeric values still show an error.

The mapper reads the same booking response or its invoice object, supporting PascalCase, supplier room priceBreakUp/baseCurrencyPrice, authoritative lead passenger, GSTIN, invoiceNo, address lines and room occupancy. No currency conversion is performed.

Only a successful application/pdf response with a PDF signature is downloaded as a Blob. Content-Disposition filename* is preferred, with filename and safe reservation fallbacks. Temporary anchors are removed and object URLs revoked after a delay. Pending state prevents duplicate clicks and is restored in finally. ProblemDetails errors are displayed, never saved as PDFs.

Backend CORS must allow the actual frontend origin and expose Content-Disposition. Development config in ../HotelFlight/HotelFlight allows http://localhost:57999, matching the portal IIS project. Use compatible HTTPS URLs in production.

Verification:
- `node --test tests/hotelInvoice.test.cjs tests/hotelBookingFlow.test.cjs tests/hotelBookingContract.test.cjs`: 41 passing tests.
- `node tests/hotelInvoice.live.cjs`: actual view request helper sends live POST requests using a test fixture. Full and sparse payloads (no nights, optional charges or totals) return 200 application/pdf. Filename, validation errors and CORS preflight pass. PDFs are saved under tmp/pdfs.
- Browser/DevTools automation could not initialize because the environment reports missing sandboxPolicy metadata. Real browser button-click Network inspection remains unverified; the button handler and its live HTTP helper were tested separately.

If the fresh lookup has no usable stay dates or positive nights, the error identifies POST /api/hotels/booking-detail and includes the returned response field structure (names and types, not guest/financial values). No invoice request is sent with invented dates or default nights. The pending button covers both requests, preventing duplicate detail lookups as well as duplicate invoice generation.
