# Hotel frontend contract and implementation status

See [the TBO contract review](hotel-tbo-contract-review.md) for the verified test account/endpoints, frontend payload requirements, documentation inconsistencies and remaining certification gaps. Successful supplier booking has not yet been demonstrated; response-capture coverage does not establish booking certification.

## Original supplier responses

All hotel JSON endpoints now add `tboResponses` with each actual supplier response's method, HTTP status and complete original JSON in `body`, including success/error fields omitted by typed models. Existing object response fields remain available. Scalar/array responses are wrapped under `data`; database/cache-only responses have an empty `tboResponses` array. See [the response contract and endpoint coverage](hotel-supplier-responses.md) for UI examples and status handling.

## PreBook failure diagnosis (2026-09-24)

Fresh supplier Search -> PreBook checks for hotels 1217889 and 5142542 reproduced HTTP 200 with supplier `Status.Code=300`, `Description="Insufficient Balance."` using the configured Test account and `api.tbotechnology.in` endpoints. This is an agency balance/credit blocker; repeatedly searching cannot repair it. Ask the TBO test account administrator/support to enable sufficient balance/credit, then repeat Search -> PreBook. No reservation was created by these checks.

PreBook and the booking endpoint's PreBook stage now expose `errorCode`, `stage`, `supplierStatus`, `supplierHttpStatus`, and `traceId` in their error response. The balance case remains HTTP 502 (supplier failure), with `errorCode="HOTEL_SUPPLIER_INSUFFICIENT_BALANCE"`, `stage="PreBook"`, `supplierStatus=300`, and `supplierHttpStatus=200`. Show an availability/support message to the customer; do not treat it as a customer payment decline or keep retrying an old price. Backend logs include a redacted supplier description and the matching trace ID.

Other diagnostic codes: `HOTEL_PREBOOK_CONFIGURATION`, `HOTEL_PREBOOK_HTTP_ERROR`, `HOTEL_PREBOOK_NETWORK_ERROR`, `HOTEL_PREBOOK_INVALID_RESPONSE`, `HOTEL_PREBOOK_SUPPLIER_REJECTED`, and `HOTEL_PREBOOK_INVALID_OFFER` distinguish configuration, HTTP access, connection, parsing, supplier rejection, and incomplete/mismatched offer failures.

Swagger shows the canonical `/api/hotels/...` route for actions with both singular and plural aliases. Existing `/api/hotel/...` aliases still work. Routes unique to `/api/hotel/`, such as coupon validation, remain documented.

The current supplier PreBook request includes only `BookingCode`; the `PaymentMode` addition was undone at the user's request. Previous support captures with Limit are historical evidence. Booking requires the verified offer's `NetAmount` without a TotalFare fallback and uses supplier guest requirements.

Frontend handoff: [copy-paste implementation prompt](hotel-frontend-implementation-prompt.md). Backend coverage and certification dependencies: [validation audit](hotel-validation-audit.md).

## Search integration

POST `/api/hotels/search` with the existing destination/dates/occupancy plus `filters`, `hotelCodes`, and optional `searchId`.

1. First search: omit searchId. Store response searchId and expiresAt.
2. Filter/sort/page changes: resend the same destination, dates, occupancy and hotelCodes, with the saved searchId. Reset page to 1 when a filter changes. Cancel obsolete requests or discard their responses by request sequence.
3. Render the returned hotels directly. Do not apply an additional loaded-page filter or sort. Use filteredCount for result labels and hasMore for pagination; totalCount is the unfiltered available-property universe.
4. Build controls from facets.starRatings, mealTypes, cancellationTypes, amenities, propertyTypes, locations, brands, promotions and guestRatingCategories. Each entry has value, label, count. Star values are numbers; other values are strings. Send returned values unchanged. Amenity IDs currently use trimmed lowercase facility names, not a supplier taxonomy.
5. Counts exclude their own filter group, hold other filters constant, and count distinct hotels. Values within a group are OR; groups are AND. Room name, price, meal, cancellation and promotion filters must match one offer.
6. HTTP 410 means the 10-minute application snapshot expired. Clear searchId and start a fresh search. This expiry is not a supplier fare guarantee. Changed dates/destination/occupancy with an old searchId return HTTP 400.
7. isPartial and filterScope=partialResults indicate failed supplier batches and incomplete counts. Retry with no searchId to refresh. Recommended uses supplier order within deterministic batches; rankingBasis discloses that it is not a proprietary recommendation score.

Search supports exact star selection, includeUnrated (explicit zero-rated records only), property/address/room text, meal/cancellation, amenities, property type/location/brand/promotion/review-category IDs and currency. Unsupported metadata currently has no facet options. Missing refundability, tax inclusion and ratings remain null. Refundable does not imply free cancellation: FreeCancellation only matches when explicitly supplied; no timezone or cancellation deadline is inferred from ambiguous supplier date text. Price uses total-stay selling price for requested occupancy. Do not add totalTax to it. Currency filtering does not convert fares.

`GET /api/hotels/searchCityCountry` retains legacy results and adds items with type=city, cityId, cityName, countryCode, countryName, displayText and hasMore. Hotel/locality autocomplete is not implemented.

## Details and PreBook mapping

Details keeps `{hotel, availability}`. Existing images (URL strings) remain compatible; hotel.gallery supplies `{url,category,caption}` with unknown categories/captions null. Amenities use `{id,name,category}`. Stored facilities, coordinates, city/country and hotel policies are loaded. Check-in/out times, telephone, room bed type/occupancy, brand/locality/property type and reviews have no verified storage/provider mapping and remain null or absent.

Availability returns all offers, currency and totalRoomOffers. Each offer has bookingCode, roomNames, price/sellingPrice, totalTax, mealType/mealPlan, inclusion, promotions, cancellation policies, supplements and nullable refundability. allocations uses **zero-based** roomIndex and requested occupancy; room names are mapped in supplier order. Per-room prices are null because the supplier gives a combined offer total.

PreBook retains its HotelResult structure and adds single-offer aliases bookingCode, sellingPrice, currency, cancelPolicies and priceBreakdown. Unknown ValidationInfo flags are preserved, including their values. totalPayable comes from supplier NetAmount; taxes from NetTax and fees from ServiceFee. These components are not declared additive; baseFare and discount remain null. Supplier expiry/deadline/policy-change fields are nullable and not generated. Booking re-runs PreBook using the same BookingCode; a separate signed validation token is not implemented.

## Booking JSON

Use the nested room form. A flat hotelPassenger list is supported only for a single room. Never infer multi-room assignment from passenger ordering.

Illustrative **request shape only**, not a live booking or real PAN:

```json
{
  "bookingCode": "<fresh supplier combined offer>",
  "guestNationality": "IN",
  "endUserIp": "127.0.0.1",
  "isVoucherBooking": true,
  "netAmount": 19944.15216771,
  "requestedBookingMode": 5,
  "clientReferenceId": "<unique client reference>",
  "isCorporate": false,
  "hotelRoomsDetails": [
    { "hotelPassenger": [
      { "title": "Mr", "firstName": "Test", "middleName": "", "lastName": "One", "paxType": 1, "leadPassenger": true, "email": "one@example.test", "phoneno": "9999999999", "pan": "ABCDE1234F" }
    ] },
    { "hotelPassenger": [
      { "title": "Ms", "firstName": "Test", "middleName": "", "lastName": "Two", "paxType": 1, "leadPassenger": true, "email": "two@example.test", "phoneno": "9999999998", "pan": "ABCDE5678G" }
    ] }
  ]
}
```

Individual PAN belongs at hotelRoomsDetails[i].hotelPassenger[j].pan. For corporate booking set isCorporate=true only when allowed; the current supported PAN field is still passenger.pan, with passenger-wise gstCompanyAddress, gstCompanyContactNumber, gstCompanyName, gstNumber, gstCompanyEmail. Supplier confirmation of corporate PAN allocation and guardian schema remains necessary. No separate invented corporatePan/guardian fields are supported.

Guardian PAN, special requests and internal remarks are **not supported** pending exact supplier fields and persistence requirements. Unknown booking/room/passenger JSON properties now return HTTP 400 instead of being silently dropped. Do not offer those controls as functional. Agency/TBO PAN exclusion needs trusted configuration; PAN format checks are not identity verification. Validation responses currently use the existing HTTP 400 envelope; per-passenger indexed error codes are not implemented.

Transport remains arrivalTransport {arrivalTransportType,transportInfoId,time} and departureTransport {departureTransportType,transportInfoId,time}. Preserve user-entered local time; no timezone is fabricated.

## Extra services

| Route | Current behavior |
|---|---|
| GET /api/hotels/capabilities | Feature availability and metadata gaps |
| GET /api/hotels/currencies | Configured HMS.CurrencyRates, fetchedAt, unknown rateAsOf, displayOnly=true |
| GET /api/hotels/currency/convert?from=INR&to=USD&amount=100 | Cross-rate conversion through RateToINR; display only, never changes booking currency or fare |
| GET /api/hotels/coupons | HTTP 501 CouponsNotConfigured |
| POST /api/hotels/coupons/apply | HTTP 501; no total mutation |
| POST /api/hotels/smart-search | HTTP 501 SmartSearchNotConfigured |

Coupon eligibility/discount rules and a smart-search provider must be supplied to implement those services. Currency data has no source timestamp in the current queried schema, so rateAsOf is null rather than falsely reporting fetch time as rate freshness.

## Verification limits

Mock regression cases cover global ordering, pagination, partial failures, same-offer filtering, disjunctive facet counts, cached search identity and nullable refundability. They are not supplier certification evidence. The frontend source was not found in this workspace, so this is the mapping specification; no UI colors or components were changed and no browser verification was performed. On 21 September, the corrected TBO Holidays test Search endpoint returned 200 for all eight required occupancy cases. PreBook returned 300, Insufficient Balance; no Book/GetBookingDetail verification was possible. Real Search and rejected PreBook JSON is available under artifacts/hotel-certification/20260921-015257/verified-test-host. See hotel-certification-result-2026-09-21.md for results and remaining account/booking-contract requirements.
