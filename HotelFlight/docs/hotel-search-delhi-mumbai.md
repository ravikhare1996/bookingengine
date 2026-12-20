# Delhi and Mumbai live hotel search

Implemented backend flow:
City selection -> local hotel master -> TBO Search (100 codes per batch, four concurrent batches) -> merge static content -> live price filter/sort -> pagination.

Country/city master and hotel content remain in SQL. Live search does not read HotelPriceHints or persist a sampled price as the guest's price. No mandatory schema migration is required. `WebApi/Database/HotelSearchDelhiMumbai.sql` contains verification queries and optional indexes.

## Cities

- Delhi, India: `130443`
- Mumbai/Bombay, India: `144306`
- Do not select the Canadian city named Delhi. Filter autocomplete with `countryCode=IN`.

## Run

From repository root:

```powershell
dotnet run --project WebApi/WebApi.csproj --launch-profile http
```

Use the URL printed by the application (normally `http://localhost:5248`). Agency credentials are read from `Tbo:Credentials`, with optional hotel-specific overrides under `Tbo:Hotel`. Keep secrets in local configuration or environment variables. Static APIs use the configured static credentials. The host must have outbound access to the configured TBO endpoints.

## Master data

The configured database already has Indian country/city records. These endpoints sync hotel content only, without making bookings:

```http
POST /api/admin/master-sync/SyncHotelsForCity?City_Id=130443
POST /api/admin/master-sync/SyncHotelsForCity?City_Id=144306
```

City sync now sends a string CityCode, accepts the supplier's unrated `All` enum, validates business status, and uses a transaction with connection-local temporary staging. It no longer merges unrelated cities from shared staging. A failed sync is not reported as success.

For photos/full details of a hotel returned by search:

```http
POST /api/admin/master-sync/SyncHotelsDetailsAsync?HotelCode=1217889
```

City master sync does not include every photograph. Display a placeholder for a null thumbnail; sync static details for hotels as needed. Never interpret a missing photo as unavailable inventory. Static room entries without a positive supplier RoomId are omitted from the keyed room table; hotel-level photos/content still sync.

## Autocomplete

```http
GET /api/hotels/searchCityCountry?term=Delhi&countryCode=IN
GET /api/hotels/searchCityCountry?term=Mumbai&countryCode=IN
```

## Search

```http
POST /api/hotels/search
Content-Type: application/json

{
  "cityId": 130443,
  "checkIn": "2026-09-13",
  "checkOut": "2026-09-14",
  "guestNationality": "IN",
  "noOfRooms": 1,
  "rooms": [{"adults": 2, "children": 0, "childrenAges": []}],
  "sortBy": "Price",
  "page": 1,
  "pageSize": 20
}
```

Replace cityId with 144306 for Mumbai. Always choose current/future dates. `NoOfRooms` must equal occupancy array length. Child ages must match the children count. Supported sorting: Price, PriceDesc, Rating. Optional filters: MinBudget, MaxBudget, MinStarRating, MaxStarRating. Budget values are in the supplier account's returned currency, for the entire requested stay/occupancy, not a per-night price.

Response fields preserve CityId, Page, PageSize, Count, Hotels and add TotalCount, HasMore, SearchedHotelCount, SearchId, SearchedAtUtc, FailedBatchCount and IsPartial. Property names on the wire are camelCase.

- `hotels`: available offers enriched with static name/address/rating/image.
- `minPrice`: minimum selling price, respecting RecommendedSellingRate if supplied.
- `rooms`: BookingCode, all room names, TotalFare, TotalTax, meal/refundability, cancellation policies and supplements. TotalTax is reported separately; do not blindly add it to TotalFare again.
- `priceValidTill`: null; the supplier has not provided a guaranteed validity deadline.
- `isPartial=true`: some batches failed; the visible count/total is incomplete. Display a retry message.
- HTTP 502: supplier failure, not sold out.
- HTTP 400: invalid dates/occupancy/filter/pagination.
- No static candidates: an explicit master-sync/filter message, no supplier call.

Each request is a fresh search. Page changes currently perform a new supplier search and can reflect changed inventory. A stable search-session cache can be added later using city, dates, full occupancy, nationality and filters as the key; never cache only by hotel code.

## Empty search results and hotel-master sync

`searchedHotelCount: 0` means there are no local `HMS.Hotels` rows for the selected city, so live availability was not queried. Populate that city's hotel master with `POST /api/admin/master-sync/SyncHotelsForCity?City_Id={cityId}`. The sync skips supplier records missing a positive hotel code, hotel name, or country name/code; skipped record counts are logged. On failure, inspect `failureCode` and the safe `failureMessage` in the response; the API log records the city, request ID, failure category and exception without logging supplier credentials or raw response bodies.

## Hotel detail

```http
POST /api/hotels/1217889/details
Content-Type: application/json

{
  "checkIn":"2026-09-13",
  "checkOut":"2026-09-14",
  "guestNationality":"IN",
  "noOfRooms":1,
  "rooms":[{"adults":2,"children":0,"childrenAges":[]}]
}
```

Details include database content and freshly checked availability. If `availabilityCheckFailed=true`, show an availability-check error rather than sold out. RoomNames preserves multi-room names.

## Checks

```powershell
dotnet run --project tests/HotelSearch.Checks/HotelSearch.Checks.csproj
```

Checks cover 100-code batching, price sorting before pagination, occupancy propagation, budget filtering, partial/total failures, genuine empty inventory, request validation and nested TBO supplements/promotions.

Search and hotel details are implemented. The next PreBook verification stage is documented in hotel-prebook.md. Actual booking still requires guest validation, server-side quote validation and persistence. No booking was submitted by this work.

## Supplier references

- https://apidoc.tektravels.com/hotelnew/HotelSearch.aspx
- https://apidoc.tektravels.com/hotelnew/HotelSearch_json.aspx
- https://apidoc.tektravels.com/hotelnew/tbohotelcodelist_json.aspx
- https://apidoc.tektravels.com/hotelnew/Authorization.aspx
- https://apidoc.tektravels.com/hotelnew/HotelPreBook.aspx

## Reproducible live smoke test

```powershell
./scripts/Test-HotelSearch.ps1 -BaseUrl http://localhost:5248
# Also populate photos/static details for every hotel on the first returned page:
./scripts/Test-HotelSearch.ps1 -BaseUrl http://localhost:5248 -SyncPageDetails
```

The script uses dates seven days ahead by default, calls both cities, checks partial failures, and opens the first hotel's details. `-SyncMasters` optionally refreshes both city masters first. Photo sync is a one-time/static content operation and may take longer than search.

Verified on 2026-09-06 with stay 2026-09-13 to 2026-09-14, 1 room / 2 adults / nationality IN:

| City | Stored codes searched | Available hotels | Failed batches |
|---|---:|---:|---:|
| Delhi | 3545 | 8 | 0 |
| Mumbai | 2324 | 11 | 0 |

These are actual supplier responses for the configured account and selected stay, not guaranteed future inventory. Invalid stay and room-count requests returned HTTP 400. All 15 automated checks passed. Prices/availability can change on subsequent searches.

Final repeat check (same stay and occupancy): Delhi returned 7 hotels, Mumbai 11, both with zero failed batches. The changing Delhi count illustrates why inventory is queried live. First-hotel details returned 26 photos in Delhi and 11 in Mumbai. The first-page detail sync completed after the RoomId=0 fix.
