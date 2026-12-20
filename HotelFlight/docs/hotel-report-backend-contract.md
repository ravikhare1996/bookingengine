# Hotel reports and durable sync contract

All timestamps are UTC. Booking report `toDate` is inclusive and is implemented as
an exclusive UTC boundary at the start of the following day. Existing response
fields and sync routes remain available.

## Count definitions

- `hotelCount`: one row per hotel in `HMS.Hotels`; child image/room rows cannot duplicate it.
- `detailsSynced`: hotels whose `Detail_Updated` flag is true.
- `detailsPending`: `hotelCount - detailsSynced`. It can overlap with failed/retry categories.
- `detailsFailed`: latest tracked detail attempt failed. Historical failures before this migration are unknown (`null`).
- `staleDetails`: tracked last successful detail sync is over 15 days old. Untracked history is unknown.
- `retryEligibleHotels`: incomplete, failed-image or stale hotels not in backoff and below the bounded retry limit.
- `imagesNotRequested`, `supplierHasNoImages`, `imageFetchFailed`: tracked image outcomes. Old untracked rows are reported by `imageStatusUnknown`; unknowns are never invented as zero success.
- Coverage percentages use distinct hotel rows as the denominator. Empty cities return `null` percentage.

## Endpoints

- `POST /api/admin/master-sync/report`
- `GET /api/admin/master-sync/hotels?cityId=&status=&search=&hotelName=&hotelCode=&page=&pageSize=&sort=`
- Existing sync routes now return counters and accept `Idempotency-Key` for replay safety.
- Detail batch route supports `mode=pendingDetails|missingImages|failedDetails|staleDetails`, `take` 1..100.
- `POST /api/admin/master-sync/jobs`
- `GET /api/admin/master-sync/jobs` and `GET /api/admin/master-sync/jobs/{jobId}`
- `POST /api/admin/master-sync/jobs/{jobId}/pause|resume|cancel`
- `POST /api/admin/hotel-bookings/report`
- `GET /api/admin/hotel-bookings/{supplierBookingId}`

Job creation example:

```json
{
  "mode": "pendingDetails",
  "cityIds": [418069, 115936],
  "hotelCodes": [],
  "batchSize": 25,
  "maxItems": 500,
  "idempotencyKey": "pending-details-2026-09-28"
}
```

Booking report example:

```json
{
  "fromDate": "2026-09-01",
  "toDate": "2026-09-27",
  "bookingStatus": null,
  "cityId": null,
  "search": null,
  "page": 1,
  "pageSize": 50
}
```

The booking summary groups money by currency; currencies are never combined.
Passenger email/phone values are masked. Supplier payloads, authorization and
credentials are not returned.

## Migration and rollback

Run `WebApi/Database/HotelReportEnhancements.sql` before enabling the worker. It
is additive, transactional, and idempotent. Optional booking-table column and
index changes are skipped when the corresponding booking tables are absent.
Rollback: stop the worker, then drop
`HMS.HotelSyncHttpRequests`, `HMS.HotelSyncJobItems`, `HMS.HotelSyncJobs` and
`HMS.HotelSyncState`; optionally drop the added nullable booking columns and the
three named indexes. Dropping these removes tracking/job history, so export it first.

The hotel sync worker claims each hotel independently and supports bounded
concurrency via `HotelReports:WorkerConcurrency` (1-8; default 3). Set this
conservatively according to supplier rate limits and database capacity.

Authentication/company authorization was explicitly excluded from this change.
Before production exposure, apply the host application's report-read/sync-write
policies to every `/api/admin` route.
