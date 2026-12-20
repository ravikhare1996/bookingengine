# Hotel room selection -> PreBook

2026-09-24 update: see [the current failure diagnosis](hotel-frontend-mapping.md#prebook-failure-diagnosis-2026-09-24). Fresh offers on the configured Test account fail with supplier status 300 (`Insufficient Balance.`). The API now reports `HOTEL_SUPPLIER_INSUFFICIENT_BALANCE` with supplier status and a trace ID, instead of only a generic retry message. Restore TBO account credit/balance before retrying. The historical build blocker and September 6 live results below describe an earlier environment; the current full WebApi builds and booking checks pass.

Frontend integration endpoint: `POST /api/hotels/prebook`.
The existing `/api/hotel/prebook` route remains supported.

```json
{
  "bookingCode": "use the selected live room's bookingCode",
  "expectedSellingPrice": 2622.40,
  "expectedCurrency": "INR"
}
```

Only bookingCode is required. The expected price/currency pair is optional and compares the price currently displayed by the frontend with the verified selling price; it never overrides supplier pricing. If selecting from the hotel-details endpoint, use its `ratePlanCode` as bookingCode and its `price` as expectedSellingPrice.

Response retains `status` and `hotelResult` and adds `validationInfo`, `verifiedAtUtc`, and nullable `priceChanged`.

Use `hotelResult[0].rooms` for verified offers. Preserve the BookingCode returned by PreBook, which may differ from the earlier search code. Rooms include totalFare, totalTax, sellingPrice, recommendedSellingRate, netAmount, netTax (when supplied), cancellation policies, lastCancellationDeadline, amenities, dayRates and supplements. Hotel-level rateConditions are also returned. Display supplier text as text or sanitized HTML.

- `priceChanged=true`: show the revised selling price and obtain customer acceptance before continuing.
- `priceChanged=false`: the supplied prior selling price and currency match; this does not assert that policies are unchanged.
- `priceChanged=null`: no prior price was supplied; no comparison was performed.
- Always display the newly returned policies and conditions. Policy changes are not inferred from the price flag.
- `validationInfo`: use supplier flags for PAN/passport, guest-name restrictions, package/arrival/departure details, and GST. Missing fields are null, not assumed false. Apply TBO's documented name-length semantics, not an arbitrary character count.
- `netAmount` is the supplier booking amount, not a UI input. Do not recompute it by blindly adding totalTax to totalFare.
- Verification timestamp is not a guarantee of inventory or a supplier expiry deadline.

Errors: HTTP 400 for invalid input, 502 when the supplier cannot verify the offer or returns an incomplete/invalid response, 504 on supplier timeout. Do not treat a failure as permission to continue at the old price. Get a fresh search/room selection when needed.

Backend sends agency Basic Auth and only `BookingCode` for PreBook. The added `PaymentMode: Limit` field was removed at the user's explicit request on 2026-09-24. Historical support logs containing it remain unchanged. URL is configurable through `Tbo:Hotel:HotelPreBookUrl`. No database change is needed for this verification stage.

This endpoint verifies a room offer. It does not create a reservation or take payment. Actual booking still needs server-side quote/guest validation and persistence; do not trust a client-supplied NetAmount when implementing Book.

References:
- https://apidoc.tektravels.com/hotelnew/HotelPreBook.aspx
- https://apidoc.tektravels.com/hotelnew/HotelPreBook_json.aspx
- https://apidoc.tektravels.com/hotelnew/apivalidation.aspx

Validation commands:

```powershell
dotnet run --project tests/HotelPreBook.Checks/HotelPreBook.Checks.csproj
# Fresh supplier search followed by PreBook for one Delhi and one Mumbai hotel:
dotnet run --project tests/HotelPreBook.Checks/HotelPreBook.Checks.csproj -- --live "FULL_BACKEND_FOLDER"
```

The isolated project compiles the actual PreBook source/controller/models without depending on unrelated flight code. Its 9 deterministic checks cover authentication, supplier payload, decimal precision, guest requirements, changed/unchanged/unknown price comparison and failed/empty offers. It does not substitute for a full WebApi build.

Current full-app verification blocker: merge-conflict markers were found in Program.cs, appsettings.json and flight files during this work. Resolve the shared merge before rebuilding/running the complete API. An isolated `--live-local` diagnostic mode uses appsettings.Local.json/environment credentials and the documented Search endpoint without loading the conflicted base configuration.

Live verification completed on 2026-09-06 for a 2026-09-13 to 2026-09-14 stay, 2 adults:

| Hotel | Supplier status | Verified TotalFare (INR) | PriceChanged | Policies | Rate conditions |
|---|---:|---:|---|---:|---:|
| Delhi 1217889 | 200 | 2622.48 | true | 2 | 9 |
| Mumbai 5142542 | 200 | 434.24 | false | 2 | 8 |

Both returned NetAmount and ValidationInfo. This was a direct test of the actual PreBook service against TBO using local credentials; HTTP endpoint hosting/full-app integration remains pending resolution of the unrelated shared merge conflicts. No reservation was created.
