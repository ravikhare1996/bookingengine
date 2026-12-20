# Frontend prompt: hotel invoice PDF download

Connect the existing Hotel invoice "Print PDF" button to the backend PDF endpoint. The backend creates the entire PDF. Use the existing frontend framework, API client, authentication, environment configuration, and toast patterns.

- POST `${API_BASE_URL}/api/HotelInvoice/generate`; development base URL: http://localhost:5248. This is POST, not a URL to open with window.open or an anchor GET.
- Send Content-Type: application/json and Accept: application/pdf. Use the JSON contract below, mapping real booking/invoice fields. Required: reservationNo, hotel with name, primaryGuest with name, bookingDetails with positive nights OR valid check-in/check-out dates, nonempty roomBreakup (max 200, no null entries). Totals may be omitted. Do not fabricate missing prices or booking data. Monetary fields are numbers (or null), INR. Backend derives missing totals from known room values and nights from dates. It does not verify values against the database. roomRate must be the complete stay subtotal, not a nightly rate. Omitted extraAdult/extraChild/extraCharges/discount default to zero; missing tax, payments, refund and payAtHotel remain unknown and display Not provided. Supplied values, including zero, are preserved.
- Read success as Blob (Axios responseType: 'blob', or fetch response.blob()). Check HTTP status and application/pdf Content-Type before downloading.
- Use Content-Disposition filename (prefer filename*, decode UTF-8, fall back to filename), or Hotel_Invoice_<safe-reservationNo>.pdf. Backend exposes Content-Disposition through CORS. Create an object URL, click a temporary download anchor, remove the anchor, and revoke the object URL after a short delay. Do not revoke it before the browser starts downloading.
- Disable the button and show "Downloading..." while pending; prevent duplicate requests; restore state in finally. Keep the existing button placement and style.
- For non-2xx responses, parse ProblemDetails / ValidationProblemDetails. Axios may return errors as Blob: await blob.text(), then JSON.parse safely. Display errors/title/detail; otherwise show a friendly network/download error. Never save an error response as a PDF.
- Remove client-side PDF generation/printing from this button (window.print, html2canvas, jsPDF). Do not replace other print flows unrelated to hotel invoices.
- Configure API base URL through existing environment settings. The actual frontend origin must be in backend Cors:AllowedOrigins. Production frontend and backend should use compatible HTTPS URLs.
- Verify successful download, readable PDF, filename, missing required fields, server/network failure, and double-click prevention.

Example request (replace with real data):

```json
{
  "invoiceTitle": "PROFORMA INVOICE",
  "invoiceNumber": "INV-123",
  "reservationNo": "RES-123",
  "bookingDate": "2026-10-03",
  "hotel": { "name": "Sample Hotel", "address": "123 Example Road, New Delhi", "phone": "", "email": "hotel@example.com", "website": "" },
  "primaryGuest": { "name": "Sample Guest", "phone": "", "email": "guest@example.com", "address": "", "guestNote": "", "companyName": "", "gstin": "" },
  "bookingDetails": { "checkInDate": "2026-10-10", "checkInTime": "14:00", "checkOutDate": "2026-10-12", "checkOutTime": "11:00", "nights": 2, "roomSummary": "Deluxe x 1", "paxSummary": "2 adults" },
  "roomBreakup": [{ "roomType": "Deluxe", "roomName": "Room 1", "roomRate": 4000, "extraAdult": 0, "extraChild": 0, "extraCharges": 0, "discount": 0, "tax": 720, "payments": 4720, "refund": 0, "amountInclTax": 4720 }],
  "totals": { "totalRoomPriceExclTax": 4000, "totalDiscount": 0, "refund": 0, "totalExtraCharges": 0, "totalTax": 720, "totalAmountInclTax": 4720, "totalPaidAmount": 4720, "payAtHotel": 0 },
  "footerText": "Thank you for your booking.",
  "cancellationPolicy": "Free cancellation until 2026-10-08. Later charges apply."
}
```

Backend verification: `dotnet run --project tests/HotelInvoice.Checks`. Restart the backend after rebuilding to load the changes. Sample PDFs and JSON are generated under tmp/pdfs by the checks.


## Fix the "Invoice data is incomplete" frontend blocker

Remove optional/derived fields from the frontend missing-fields guard: bookingDetails.nights (when valid stay dates exist), all room add-ons, discount, payments, refund, amountInclTax, and the entire totals object. Do not require these fields before POST. Send available real booking values and omit unknown fields (or send null). Do not use `if (!value)` to validate numeric fields: zero is valid. Do not replace unknown tax/payment/refund/payAtHotel values with zero and do not infer payment success from booking confirmation. Use the exact key `payAtHotel` with no spaces. Keep required reservationNo, hotel.name, primaryGuest.name, bookingDetails and a nonempty roomBreakup. Send date strings as yyyy-MM-dd. If only nightly rate is available, map the complete stay subtotal using authoritative booking details; do not double-multiply an existing stay subtotal. Do not copy an aggregate booking amount into every room.

After validation, actually POST the payload to /api/HotelInvoice/generate and download the application/pdf Blob. Show backend validation errors only when the backend rejects the request. Confirm in DevTools Network that clicking the button sends the POST instead of stopping at the local missing-fields guard. Test with nights, optional room fields and totals omitted: valid dates and known roomRate/tax should still download a PDF.

## Confirmed date-format fix (booking-detail response)

The supplied booking-detail response has root checkInDate = "10/20/2026 00:00:00" and checkOutDate = "10/21/2026 00:00:00". These are US month/day timestamps, representing 2026-10-20 to 2026-10-21 (one night). They are not absent. The backend now preserves the supplier's ISO date strings in booking-detail responses and accepts these legacy timestamps in invoice requests.

Frontend: map response.checkInDate and response.checkOutDate into payload.bookingDetails.checkInDate/checkOutDate. Do not look for response.bookingDetails: the booking-detail response has these fields at its root. Do not reject legacy timestamps using an ISO-only guard before POST. Either pass root dates through unchanged to the updated backend or explicitly parse this legacy timestamp shape as MM/dd/yyyy HH:mm:ss into yyyy-MM-dd. Do not use browser-dependent new Date(string) parsing. For current ISO strings, preserve the first ten characters (calendar date). Re-fetch booking details after the backend restart to replace cached legacy responses. Verify that POST /api/HotelInvoice/generate is actually sent and returns an application/pdf Blob.
