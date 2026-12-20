# Hotel API: requested backend contract

This is a proposed extension to the existing hotel API for the supplied search, results, details and booking references. Existing routes below are already called by the UI. New fields and filtering capabilities need backend implementation/confirmation; this document does not claim they already exist.

JSON convention: camelCase. Dates: `yyyy-MM-dd`; timestamps: ISO 8601 with an explicit timezone where the supplier provides one. Unknown values must be `null` or omitted, never invented zero prices, false refundability, ratings or cancellation dates.

## 1. Search autocomplete

Current routes:

- `GET /api/hotels/searchCityCountry?term=del&page=1&pageSize=10`
- `GET /api/Flight/search-country?term=ind`

City records must include `cityId`, `cityName`, `countryCode`, `countryName`, `displayText`. For city/hotel/location suggestions like the references, extend the response with an explicit selection type:

```json
{
  "items": [
    { "type": "city", "cityId": 144306, "cityName": "Delhi", "countryCode": "IN", "countryName": "India", "displayText": "Delhi, India" },
    { "type": "hotel", "cityId": 144306, "hotelCode": "EXAMPLE-101", "hotelName": "Example Hotel", "countryCode": "IN", "displayText": "Example Hotel, Delhi" }
  ],
  "hasMore": false
}
```

An area/location suggestion needs `locationId`, `cityId`, `countryCode` and `displayText`. Country suggestions need `countryCode` and `countryName`. Identifiers here are illustrative, not supplier production values.

## 2. POST /api/hotels/search

Keep the existing request fields and add exact multi-select filters. The legacy `minStarRating/maxStarRating` range cannot represent a selection of only 3 and 5 stars.

```json
{
  "cityId": 144306,
  "hotelCodes": [],
  "checkIn": "2026-10-10",
  "checkOut": "2026-10-12",
  "guestNationality": "IN",
  "noOfRooms": 1,
  "rooms": [{ "adults": 2, "children": 1, "childrenAges": [7] }],
  "minBudget": null,
  "maxBudget": null,
  "minStarRating": null,
  "maxStarRating": null,
  "filters": {
    "propertyName": "",
    "address": "",
    "roomName": "",
    "starRatings": [3, 5],
    "includeUnrated": false,
    "mealTypes": ["Breakfast"],
    "cancellationTypes": ["FreeCancellation"],
    "amenityIds": [],
    "propertyTypeIds": [],
    "locationIds": [],
    "brandIds": [],
    "promotionIds": [],
    "guestRatingCategories": [],
    "currency": "INR"
  },
  "sortBy": "Price",
  "page": 1,
  "pageSize": 20,
  "searchId": null
}
```

Required filter behavior:

- Apply filters and sorting **before pagination**, across the complete search result.
- OR between selected values within a filter; AND between filter groups.
- Room name, meal, cancellation and budget must match **the same room offer**. A hotel with a cheap non-refundable breakfast room and an expensive refundable room-only offer must not match a cheap refundable breakfast request.
- Return matching room offers, and derive the hotel `minPrice` from those matching offers.
- Budget uses total stay/requested occupancy, not per-night price. Specify tax inclusion.
- Support `Price`, `PriceDesc`, `Rating`, `Name`, `Recommended`. If no recommendation ranking exists, expose supplier order instead of inventing one.
- Preserve search identity (`searchId`) across filters and pages, with an expiry timestamp. Report partial supplier failures explicitly.
- Nationality rules must be enforced server-side; identify destination country from the selected destination.

### Search response

```json
{
  "searchId": "example-search-id",
  "expiresAt": "2026-09-20T14:30:00Z",
  "page": 1,
  "pageSize": 20,
  "totalCount": 1037,
  "filteredCount": 84,
  "hasMore": true,
  "isPartial": false,
  "filterScope": "allResults",
  "hotels": [
    {
      "hotelCode": "EXAMPLE-101",
      "hotelName": "Example Hotel",
      "hotelRating": 5,
      "address": "Example address, Delhi",
      "cityName": "Delhi",
      "countryCode": "IN",
      "countryName": "India",
      "latitude": 28.61,
      "longitude": 77.20,
      "locality": "Example locality",
      "locationId": "locality-1",
      "propertyType": "Hotel",
      "propertyTypeId": "hotel",
      "brandName": "Example brand",
      "brandId": "brand-1",
      "thumbnailImage": "https://images.example.com/hotel.jpg",
      "images": [{ "url": "https://images.example.com/hotel.jpg", "category": "Lobby", "caption": "Lobby" }],
      "facilities": ["Wifi", "Parking"],
      "amenities": [{ "id": "wifi", "name": "Wifi", "category": "Internet" }],
      "guestRatingScore": 9.1,
      "guestRatingScale": 10,
      "guestRatingDescription": "Excellent",
      "reviewCount": 1200,
      "reviewSource": "Supplier",
      "currency": "INR",
      "minPrice": 11314,
      "priceBasis": "TotalStay",
      "taxIncluded": true,
      "totalRoomOffers": 12,
      "rooms": [
        {
          "bookingCode": "supplier-offer-code",
          "roomNames": ["Deluxe Twin Room"],
          "roomDescription": "Room description from supplier",
          "sellingPrice": 11314,
          "totalTax": 500,
          "taxIncluded": true,
          "currency": "INR",
          "mealType": "Breakfast",
          "inclusion": "Breakfast and WiFi",
          "isRefundable": true,
          "cancellationType": "FreeCancellation",
          "freeCancellationUntil": "2026-10-07T23:59:00+05:30",
          "roomSize": "28 m²",
          "bedType": "Twin beds",
          "maxGuests": 3,
          "isPackageFare": false,
          "roomPromotion": ["Supplier promotion text"],
          "cancelPolicies": [
            { "fromDate": "2026-10-08T00:00:00+05:30", "toDate": null, "cancellationCharge": 100, "chargeType": "Percentage", "currency": "INR" }
          ]
        }
      ]
    }
  ],
  "facets": {
    "starRatings": [{ "value": 5, "label": "5 stars", "count": 21 }],
    "mealTypes": [{ "value": "Breakfast", "label": "Breakfast", "count": 38 }],
    "cancellationTypes": [{ "value": "FreeCancellation", "label": "Free cancellation", "count": 44 }],
    "amenities": [{ "value": "wifi", "label": "Wifi", "count": 80 }],
    "propertyTypes": [],
    "locations": [],
    "brands": [],
    "promotions": [],
    "guestRatingCategories": [],
    "priceRange": { "min": 1250, "max": 25000, "currency": "INR", "histogram": [] }
  }
}
```

Counts above are illustrative. Facet counts should describe distinct matching properties over **all** results, holding other filters constant while considering each option. `totalCount` is the search universe; `filteredCount` is the total after current filters, before pagination. If only a subset has been searched, mark `isPartial` and do not claim complete counts.

Do not equate `isRefundable=true` with free cancellation. Supply cancellation type and deadline explicitly. Keep unknown refundability `null`. Supply images as usable URLs when possible, rather than large base64 strings in search responses/local storage.

## 3. POST /api/hotels/{hotelCode}/details

Existing request: `checkIn`, `checkOut`, `noOfRooms`, `rooms`, `guestNationality`.

Keep the current envelope `{ hotel: {...}, availability: {...} }`.

- `hotel`: same identity/address/coordinates/images as search; `description`, `facilities`, categorized `amenities`, `checkInTime`, `checkOutTime`, `phoneNumber`, `hotelNorms`, `policies`, static room descriptions/images/size/bed/occupancy.
- `availability`: `isAvailable`, `availabilityCheckFailed`, `currency`, `rooms`, `totalRoomOffers`.
- Each live room offer: the room fields above, particularly `bookingCode`, `roomNames`, `sellingPrice` or the existing `price`, `currency`, meals, cancellation schedule and supplements.
- If room offers are paginated, provide offer count, page/cursor, and a room-filter endpoint. Otherwise return all available offers for local detail-page filtering.
- Multi-room offers: explicitly return the per-request-room allocation (`roomIndex`, passenger occupancy, names and prices) so one supplier offer is not mistaken for one physical room.
![alt text](image.png)
## 4. POST /api/hotels/prebook

Current request: `bookingCode`, `expectedSellingPrice`, `expectedCurrency`.

Required response:

- Current `bookingCode` / `prebookCode`, `sellingPrice`, `currency`, `priceChanged`, `cancellationPolicyChanged`, `expiresAt`.
- `validationInfo`: preserve every TBO flag, including `PanMandatory`, `CorporateBokingAllowed`, `PanCountRequired`, `SamePaxNameAllowed`, `SpaceAllowed`, `SpecialCharAllowed`, `CharLimit`, `PaxNameMinLength`, `PaxNameMaxLength`, `PackageFare`, `PackageDetailsMandatory`, `DepartureDetailsMandatory`, `GSTAllowed`, and any passport requirement. UI currently accepts PascalCase/camelCase flag names.
- `isPackageFare`, `isPackageDetailsMandatory`, `departureDetailsMandatory` if returned outside `validationInfo`.
- `cancelPolicies`, `noShowCharge`, `hotelNorms`, `lastVoucherDate`, `lastCancellationDate`.
- A non-ambiguous `priceBreakdown`: `baseFare`, `taxes`, `fees`, `discount`, `totalPayable`, `currency`, `taxIncluded`, with per-room/per-night components if supplied. Do not make the frontend add tax to a total that already includes it.
- A token/reference linking booking to the validated offer. Revalidate price, expiry and permissions server-side.

## 5. POST /api/hotels/book — confirm request DTO

The current frontend sends:

`bookingCode`, `guestNationality`, `isVoucherBooking`, `netAmount`, `hotelRoomsDetails`, `hotelPassenger`, `isCorporate`, `isPackageFare`, optional `arrivalTransport` / `departureTransport`.

Passenger fields include `title`, `firstName`, `middleName`, `lastName`, `paxType`, `age`, `leadPassenger`, `email`, `phoneno`, optional passport fields, `pan`, and corporate-only GST fields (`gstCompanyAddress`, `gstCompanyContactNumber`, `gstCompanyName`, `gstNumber`, `gstCompanyEmail`).

**Verified multi-room DTO (2026-09-29):** passengers are nested in each `hotelRoomsDetails[].hotelPassenger`, with one entry per requested room and no root passenger array. One selected BookingCode offer can cover all rooms; its exact verified NetAmount is sent once at the root.

Please provide exact request JSON for:

1. Individual guest PAN.
2. Guest without own PAN using parent/guardian PAN: guardian name, PAN, relationship and any other mandatory supplier fields. We need actual supported field names.
3. Corporate booking and where corporate PAN belongs.
4. Special requests and internal remarks: supported field names, persistence and whether they reach the hotel or remain internal.
5. Multi-room booking with one adult lead/contact per room.

Backend responsibilities: validate PAN/unique count, own-PAN precedence over guardian, reject guardian PAN for corporate bookings, reject agency/TBO PAN using server configuration, validate names/nationality/GST/package rules, and reject stale or altered fares. Do not expose blocked PAN values to the browser. Return actionable validation errors, e.g. `{ code, message, field, roomIndex, passengerIndex }`.

Transport shape already produced by the UI:

```json
{
  "arrivalTransport": { "arrivalTransportType": 0, "transportInfoId": "AB 777", "time": "2026-10-10T12:30:00" },
  "departureTransport": { "departureTransportType": 1, "transportInfoId": "Private car", "time": "2026-10-12T11:00:00" }
}
```

Types: flight `0`, surface `1`. Confirm the supplier's expected local timezone; the UI must not silently UTC-shift these values.

## 6. Other screenshot features requiring a backend/service contract

| Feature | Needed contract |
|---|---|
| Coupon apply / available offers | Eligible coupons endpoint, authenticated validation/apply endpoint tied to prebook reference, authoritative recalculated total |
| Currency conversion | Supported currencies, conversion rates, timestamp and whether display-only or bookable; no client-invented exchange rates |
| Smart natural-language search | Endpoint returning structured destination/dates/occupancy/filter suggestions for user review before search |
| Reviews | Score, scale, count, category and source/license information |
| Promotions / preferred supplier | Actual eligibility/labels from supplier; do not infer from hotel name |
| Multi-hotel map | Coordinates for each hotel; embedded map provider configuration if required |
| Cross-device favorites / recents | Authenticated user-specific storage endpoints, if desired. Current implementation is local to the browser. |

Current booking-detail and voucher routes are `/api/hotels/booking-detail` and `/api/hotel/generate-voucher`. Confirm response fields for pending/confirmed/failed states, booking reference and voucher URL, including supplier retry guidance.

## Frontend integration note

Frontend integration now automatically uses server filtering when the search response declares `filterScope: "allResults"` and supplies `facets`. It sends exact `filters`, `searchId`, sort and budget, preserves filter selections across pagination, and displays `filteredCount` and supplier facet counts. Older responses retain clearly labelled loaded-results filtering. The backend must actually apply filters before pagination; declaring the scope alone is not sufficient.

Search and results autocomplete now accept `items` envelopes and city/hotel/location records, retaining `cityId`, `hotelCodes` and `locationId` in search requests and recent searches. The backend must support those destination fields. Coupons, currency conversion, smart-search endpoints, guardian PAN, multi-room DTO and remarks persistence still need backend implementation/confirmation. Supply the backend project path or Swagger/OpenAPI URL and sanitized live samples to complete those integrations and end-to-end verification.
## Hotel operations reports

See [Hotel report backend contract](hotel-report-backend-contract.md) for verified sync routes, pending-detail and image recovery requirements, background jobs, permissions, and the missing booking report endpoint.

## Eight client occupancy cases (2026-09-28)

Client request tests cover each of these for domestic (IN destination) and international (AE destination), using Indian guest nationality:

| Cases | Room 1 | Room 2 |
|---|---|---|
| 1 / 5 | 1 adult | — |
| 2 / 6 | 2 adults + 2 children | — |
| 3 / 7 | 1 adult | 1 adult |
| 4 / 8 | 1 adult + 2 children | 2 adults |

Each child needs its actual whole-number age (0–17); tests include ages 0 and 8. Each room needs one adult lead with contact details. Passenger counts and child ages must match the searched occupancy. Passport/PAN/package requirements remain driven by prebook validation rules.

Current client sends passengers nested in `hotelRoomsDetails[].hotelPassenger`, in search-room order. Backend verification on 2026-09-29 confirms one selected BookingCode offer can cover multiple requested rooms (`Name` array). The exact matching offer NetAmount is sent unchanged; do not add, split or multiply room amounts. This supersedes the earlier per-room net-amount assumption.

Verification: `node --test tests/hotelOccupancyCases.test.cjs tests/hotelValidation.test.cjs tests/hotelBookingFlow.test.cjs`. These are client request/validation tests using simulated responses, not live supplier booking certification. No paid booking was submitted.


## Booking contract alignment ? 2026-09-29

Canonical plural routes, unchanged opaque BookingCode, verified offer NetAmount, strict success flags, valid IPv4 EndUserIp, room-nested passengers and the booking-detail lookup DTO now match the supplied contract. Transport and GST fields are allowlisted. PassportMandatory and real unexpired passport dates are enforced.

The client locks an attempted offer in sessionStorage before Book. Successful or uncertain attempts cannot be resubmitted in the same tab, including after refresh. HTTP 400 permits correction; 409 requires accepted changes and a fresh PreBook; 502/504/network/unknown outcomes remain locked and trigger detail lookup when an identifier is available. Backend idempotency is still required across tabs/devices.

EndUserIp comes only from the deployment appSetting HotelEndUserIp, populated with the backend-approved public/routing IPv4. There is no Request.UserHostAddress or loopback fallback. Empty, loopback and invalid settings block submission with an actionable error. The deployment owner supplied 103.120.179.213, now configured in the frontend Web.config. The separately managed backend EndUserIp setting should use the same routing IP.

Certification request/response downloads mask contact/PAN/passport values and omit raw tboResponses. They are diagnostic evidence, not raw replayable supplier submissions. Pricing overview uses the verified offer total; demo coupons/tax and hardcoded currency conversions were removed. No paid supplier booking was executed during verification.


Booking-detail recovery uses BookingId first, or ConfirmationNo with both passenger names, or a known supplier TraceId. W3C/ASP.NET diagnostic trace IDs are rejected. For HTTP error bodies, only an explicit supplierTraceId is accepted as a supplier trace; an ambiguous root traceId is retained in the displayed diagnostic message, not sent as a lookup key. PreBook trace IDs are not used to recover Book outcomes. Missing lookup identifiers keep the offer locked and ask the user to contact support.
