# TBO hotel backend fixes — 11 November 2026

This supersedes the implementation findings in `tbo-review-audit-20261111.md`. It does not certify the deployed portal or replace historical supplier logs.

## Implemented

- **PreBook payment mode:** supplier requests now explicitly send `PaymentMode: "Limit"`, preserving the account mode that omission previously selected. UI comparison prices stay out of the supplier payload. Official sample: https://apidoc.tektravels.com/hotelnew/HotelPreBook_json.aspx
- **Duplicate Book prevention:** identity uses hotel, stay dates and normalized per-room guest names/types. Price, refreshed BookingCode, titles, contact data and age changes do not create a new reservation. A database transaction/application lock checks both this identity and the original offer hash. Existing audit rows created with the former hash are additionally matched by hotel, stay and guest names/counts. Conflicts return HTTP 409 with the existing attempt/reference and `retryable=false`.
- **Uncertain Book:** timeout, disconnect, HTTP failure, malformed response or supplier rejection triggers a bounded BookingDetail lookup using the original Search trace when available. A matching confirmed booking is returned and persisted. Unresolved outcomes return HTTP 202/PendingVerification with identifiers, status URL and `retryable=false`. A no-result lookup does not unlock a retry. The configured supplier Book cutoff remains 120 seconds.
- **Uncertain Cancel:** the original cancellation is durably reserved before submission, preventing repeated mutations. Backend authentication replaces browser tokens. Errors/timeouts/rejections trigger BookingDetail by BookingId. Only verified cancellation is reported as cancelled; unresolved cases return HTTP 202 and the manual escalation address. Untracked bookings are not cancelled blindly through this endpoint.
- **Hold/Voucher:** Hold requires parseable, future supplier voucher and cancellation deadlines, rechecked immediately before submission. Voucher first retrieves the existing booking, refuses an invalid/expired deadline, uses backend authentication and reserves the mutation durably. Already-vouchered bookings are returned from verified details. Wrapped `GenerateVoucherResult` responses are parsed correctly. Lost/uncertain voucher responses trigger status lookup rather than another voucher submission.
- **Status persistence:** subsequent BookingDetail lookups reconcile known audit rows by verified BookingId/TraceId. Cancelled bookings become Cancelled locally. A positively identified, explicitly verified BookFailed result can be released; absent/ambiguous results remain guarded. Supplier VerifyPrice with explicit change flags and no BookingId is recorded as OfferChanged so accepted price/policy changes can proceed through fresh PreBook without being mistaken for an uncertain booking.
- **Titles:** outbound values are Mr, Mrs and Ms as requested by the review. Legacy Miss maps to Ms; child Master/Mstr map to Mr. Master/Mstr remain invalid for adults.
- **Search/session:** saved fixes enforce room/occupancy limits, adaptive 5–23-second response time and the original 40-minute session. Adults-only null child-age arrays no longer crash offer storage. Stay metadata now survives for the same original 40-minute interval. Fresh PreBook does not extend the Search session.
- **Reference generation:** eight diagnostic certification scripts and backend test helpers now generate references within 25 characters. The scripts also explicitly select Limit in PreBook. Script syntax was validated; the supplier-booking scripts were not executed.
- **Recurring static refresh:** an opt-in scheduler queues city master refresh every 15-day period and daily pending/stale detail work, through the existing durable job/worker system. It requires configured city scope; it has not been activated against production inventory.

## Frontend contract after restart

Use a fresh Search after restarting the backend; cached offers are intentionally invalid across restarts. Normal immediate booking sends `IsVoucherBooking: true`. False requests Hold and requires verified deadlines.

For HTTP 202 preserve all identifiers, show PendingVerification, and follow `action`/`statusUrl` after the indicated 120 seconds. Do not resubmit Book, Cancel or Voucher. The status endpoint is POST `/api/hotel/booking-detail`, with EndUserIp and BookingId, or the original TraceId when BookingId is unavailable. If `action=ContactSupport`, no supported automatic lookup identifier was available; preserve attemptId and escalate. Do not replace an unknown result with a failed booking.

HTTP 409 duplicate conflicts identify an existing attempt. HTTP 422/BookFailed is a verified failure and asks for a fresh Search; it is not an automatic mutation retry. Price/policy change conflicts require user acceptance and a freshly verified offer.

## Static refresh deployment configuration

Set `HotelReports:WorkerEnabled=true`, `HotelReports:StaticRefreshEnabled=true` and `HotelReports:StaticRefreshCityIds` to the approved city IDs. Optional `StaticRefreshMaxItemsPerCity` is bounded 1–100000, default 10000. Monitor durable job completion and backlog; a scheduler being present is not proof that production content has refreshed. No supplier-wide background job was enabled by this change.

## Verification evidence

- `tmp/tbo-harden-build.log`: current backend and Booking checks build.
- `tmp/tbo-harden-checks.log`: offline Book/Cancel/Voucher timeout, disconnect, wrong-reference, deadline, title, API 202/409 and no-replay scenarios, plus existing booking/validation/detail checks.
- `tmp/tbo-harden-db-checks.log`: actual SQL repository test with synthetic records, including changed-token/price/contact legacy duplicate protection, cancellation/voucher reservations and encrypted passenger persistence. Synthetic rows are removed afterwards. No supplier reservation is made.
- `tmp/tbo-harden-search-checks.log`: Search and linked PreBook checks using the current backend assembly.
- `tmp/tbo-prebook-harden-checks.log`: standalone PreBook checks, including explicit Limit mode.

## Items requiring evidence or supplier clarification

1. **Child ages 13–17:** the review allows Search ages 0–17, but the public Book method explicitly restricts child age to 12. Book has not been silently widened and occupancy has not been converted. TBO must confirm the supported representation: https://apidoc.tektravels.com/hotelnew/HotelBook.aspx
2. **Historical certification logs:** all eight inspected `tbohoteltestcases` Book requests contain 50-character ClientReferenceId values. They correctly fail the new 5–25 validation. Historical requests/responses were not rewritten. Obtain fresh compliant backend logs and the requested Cancel pair through an explicitly reviewed Test itinerary/booking.
3. **Lookup support:** public BookingDetail docs describe ClientReferenceNo as currently not in use, so recovery does not depend on it: https://apidoc.tektravels.com/hotelnew/HotelGetbookingdetail.aspx
4. **Operations/portal:** configure and verify the static refresh scope, align frontend pending/duplicate handling, verify displayed prices/supplements/policies/nationality, supply actual prohibited agency/TBO PAN values, and confirm corporate/guardian PAN rules and business/KYC inputs.

No deployment, real supplier Book/Cancel/Voucher, or outbound message was performed. Local database schema setup was idempotently checked; only synthetic verification rows were created and removed. Existing nullable/platform warnings remain. A running user server was not stopped; restart/rebuild it to load these source changes.
