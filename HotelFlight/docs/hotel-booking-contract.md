# Hotel booking

POST `/api/hotel/book` (also `/api/hotels/book`). Use a fresh BookingCode from Search and verify it with PreBook. A single offer can cover multiple rooms: its Name array describes those rooms and its amount is the combined total.

Send the accepted PreBook `NetAmount` without rounding. If it is absent or non-positive, booking stops before the supplier Book call. Do not substitute TotalFare, add TotalTax or multiply by the number of rooms. SellingPrice / RecommendedSellingRate is separate from the supplier booking net amount.

```json
{
  "BookingCode": "<fresh combined offer code>",
  "IsVoucherBooking": true,
  "GuestNationality": "IN",
  "EndUserIp": "<client IP>",
  "RequestedBookingMode": 5,
  "ClientReferenceId": "<your reference>",
  "NetAmount": 19944.15216771,
  "HotelRoomsDetails": [
    {
      "HotelPassenger": [
        { "Title": "Mr.", "FirstName": "Test", "LastName": "Guest", "PaxType": 1, "LeadPassenger": true, "Email": "guest@example.test", "Phoneno": "9999999999" }
      ]
    }
  ]
}
```

For a two-room offer, send two HotelRoomsDetails objects, each containing that room's passengers and one lead passenger. Keep the offer BookingCode at the root. Supply passport/PAN and other required details according to PreBook ValidationInfo. Each room must have an adult lead passenger with email and phone. EndUserIp must be IPv4. Legacy root passengers are accepted only for a single room and are normalized before supplier submission.

The supplier's BookResult envelope is unwrapped into the API's existing flat response. BookingId, BookingRefNo (including comma-separated references), TraceId and InvoiceNumber are retained. Supplier failures are rejected. HTTP 409 indicates the accepted amount differs from the refreshed offer; obtain acceptance before resubmitting the changed amount.

The historical examples are contract fixtures, not current bookable offers. Tests use synthetic data and mocked HTTP; they do not place reservations.


## Verified backend behavior

Supplier-bound titles are canonicalized to Mr/Mrs/Miss/Ms, including Mr. and legacy child Master aliases. Unsupported titles are rejected; Book accepts child ages 0-12 and first/last names 2-50 characters. Booking-detail Supplements accepts flat and grouped arrays while retaining IDs.

Apply HotelBookingAudit.sql followed by HotelBookingRequiredColumns.sql before relying on persistence. These additive migrations were applied to the configured test database during verification. If an audit record cannot be created, the backend now stops before submitting Book. Nullable encrypted fields are bound as varbinary explicitly.

See output/hotel-backend-verification/README.md for live read-only API results, all-eight-case Book/SQL recorded-response replay results, and remaining deployment/UI/historical-import limits.
