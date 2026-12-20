# Hotel reports: backend delivery contract

Status checked against the configured local API on 2026-09-27. This document distinguishes available endpoints from requested additions. The reports render inside the portal's Search menu. It does not claim that the requested backend features exist.

## 1. Available today and used by the UI

All paths below are relative to `HotelApiBaseUrl` (`/api/`).

| Method | Route | Purpose |
|---|---|---|
| POST | `admin/master-sync/report` | Read city coverage; body `{ "cityIds": [418069,144306] }` |
| POST | `admin/master-sync/SyncHotelsForCity?City_Id=418069` | Refresh a city's hotel master |
| POST | `admin/master-sync/SyncHotelDetailsForCity?cityId=418069&take=25` | Process a details batch |
| POST | `admin/master-sync/SyncHotelsDetailsAsync?HotelCode=123456` | Refresh one known hotel's details |

The three mutation routes are present in local Swagger. Their mutations were NOT executed during UI verification. Supplier success, batch limits and details/image selection semantics require backend confirmation. The read report was checked live.

Current report fields: `generatedAtUtc`, `cities[]` with `cityId`, `cityName`, `countryCode`, `hotelCount`, `detailsSynced`, `detailsPending`, `hotelsWithImages`, `hotelsWithoutImages`, `lastHotelMasterUpdatedUtc`. An optional outer `data` envelope is supported. Unknown counts must be null, not invented zeros. Return timestamps with explicit UTC offsets.

The UI offers batch sizes 10/25/50 and sequential processing with a limit of 5/10/25/100 batches per selected city. Confirm the supported server batch-size range; reject invalid values. The UI stops on errors, unknown counts or no reduction in pending count; it never retries a timed-out mutation automatically. A stop/navigation prevents further requests but cannot cancel an in-flight server operation. This is a foreground queue, not a durable job. Summary cards cover loaded cities; filters and CSV cover visible cities.

## 2. Priority: secure access and reliable batch results

Enforce authenticated report-read and sync-write permissions on EVERY API route, with company/tenant scope. Portal menu visibility and the portal's account grant do not authenticate direct API requests. Define the supported session/token flow for cross-origin API calls and allowed CORS origins. Do not ship an unrestricted admin API. Persist per-user grants separately from shared agent roles if backend-managed grants are required.

Return an explicit batch result, for example:

```json
{
  "success": true,
  "cityId": 418069,
  "requested": 25,
  "processed": 25,
  "succeeded": 22,
  "failed": 2,
  "skipped": 1,
  "detailsPending": 4818,
  "imagesRecovered": 19,
  "failureCode": null,
  "retryAfterSeconds": null,
  "requestId": "opaque-id"
}
```

These fields are proposed. Confirm exact accounting: processed = succeeded + failed + skipped; distinguish zero supplier images from transport failures. A supplier HTTP 200 alone must not mean success. Validate supplier error envelopes before counting success. Persist failures with retry eligibility. Bound retries, respect rate limits, deduplicate hotel work and prevent concurrent workers claiming the same hotel. A refreshed report must expose committed results so the client can verify progress.

## 3. Priority: pending hotel drill-down and image recovery

Requested routes, NOT currently called by the UI:

- `GET admin/master-sync/hotels?cityId=...&status=detailsPending|imagesMissing|failed|stale&page=1&pageSize=50&search=...`
- `POST admin/master-sync/jobs` (see below), with explicit `mode=missingImages` or `failedDetails`.

Return paginated hotel records: hotelCode, hotelName, cityId, detailStatus, imageStatus, imageCount, lastAttemptUtc, lastSuccessUtc, attemptCount, lastErrorCode, sanitized lastErrorMessage, nextRetryUtc and retryEligible. Return totalCount and page metadata. Allow sorting/filtering before pagination.

Missing images must be independently retryable even when details are already synced. Distinguish `notRequested`, `pending`, `available`, `supplierHasNoImages`, and `failed`. Do not endlessly retry hotels whose supplier has no images. Expose a selected-hotel retry and per-city image retry. Preserve valid existing data on transient supplier errors. The current UI shows image gaps and allows known hotel-code refresh; the dedicated image-retry button remains disabled until this contract is implemented.

## 4. Durable background sync and operational controls

Proposed endpoints (not implemented in this portal):

| Method | Route | Behavior |
|---|---|---|
| POST | `admin/master-sync/jobs` | Start or resume a bounded, idempotent job |
| GET | `admin/master-sync/jobs/{jobId}` | State, counters, progress, current city, heartbeat and errors |
| POST | `admin/master-sync/jobs/{jobId}/pause` | Pause before next work item |
| POST | `admin/master-sync/jobs/{jobId}/resume` | Resume retained work |
| POST | `admin/master-sync/jobs/{jobId}/cancel` | Cancel pending work; report in-flight work honestly |
| GET | `admin/master-sync/jobs?cityId=...&page=1` | Persistent history and audit |

Job request: cityIds, optional hotelCodes, mode (`hotelMaster`, `pendingDetails`, `missingImages`, `failedDetails`, `staleDetails`), batchSize, maxItems, and idempotencyKey. Return HTTP 202 with jobId. Use explicit capabilities for supported modes, maxBatchSize and concurrency. Store actor, company, scope, timestamps, supplier rate-limit events and sanitized failures. Support process restarts and disconnected browsers. Counts: queued/running/succeeded/failed/skipped/cancelled, with stable definitions and a total. Never claim pause/cancel has stopped an already-running supplier request.

Country/city catalogue refresh and all-country sync exist as broad legacy routes in Swagger, but should be exposed through bounded jobs and a scope preview before adding global controls. Do not wire an unbounded global sync to a normal report button.

## 5. Booking report: missing endpoint (currently HTTP 404)

Implement `POST admin/hotel-bookings/report`:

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

Dates filter booking creation. Define the reporting timezone and inclusive end-date behavior. Apply company/account authorization and filters before pagination. Do not trust a client-supplied company or agent ID to grant access.

Response: `items`, `totalCount`, `page`, `pageSize`, `hasMore`, and `summary` over all matching records. Each item needs createdUtc, bookingRefNo (or bookingReference), confirmationNo, bookingId, correlationId, traceId, hotelCode, hotelName, cityId, leadGuestName, amount, currency, status, voucherStatus. Unknown monetary/status values must remain null. Never total different currencies together.

Provide `GET admin/hotel-bookings/{bookingId}` for complete details: checkIn/checkOut, rooms and occupancy, roomName, mealPlan, isRefundable (nullable), totalFare, totalTax, cancellationPolicy, passengers and auditTimeline. Mask passenger contact information on the SERVER according to caller permissions. Timeline fields: event/status, createdUtc, actor and sanitized error reason. Never return payment secrets, credentials or raw supplier bodies to the report.

The current UI accepts an array or `{ items: [...] }` / `{ bookings: [...] }`, optionally inside `data`. It displays inline details from each returned record (`passengers`, `auditTimeline`, room/cancellation fields). Until the detail endpoint is wired, include those detail fields in the returned record. Cards explicitly describe returned records only. The current UI does not yet consume server pagination, full-result summary, or the proposed separate detail endpoint; these require a follow-up integration once schemas are confirmed.

## 6. Backend acceptance checks

- Read report totals reconcile per city; images and detail states remain independent.
- Pending selection skips successful records; partial failures do not wipe existing detail/image data.
- A city with zero hotels and unknown counts are represented distinctly.
- Duplicate job/batch requests are safe; tenant boundaries and 401/403 are verified on read and write APIs.
- Missing-image retries work for hotels already marked details-complete.
- Job stop/resume, server restart, timeouts, 429 and supplier failures preserve recoverable progress.
- Booking report supports populated/empty/failed responses, timezone boundaries, pagination, null values and scoped access.

## Portal implementation note

`ahmedk` is granted both reports via the environment setting `HotelReportUserGrants=7:19` (CompanyId:UserId). Existing role view permissions are also supported. Shared AgentRole and database user records were not changed. Both menus use the portal AJAX navigation beneath Search Hotel/Search Flight. Backend authorization must mirror the intended permissions independently.
