# TBO Hotel API Certification Retest

**Retest date:** 28 November 2026  
**Scope:** B2B hotel Search, PreBook, Book/Hold, GenerateVoucher and BookingDetail. The latest TBO remarks and supplied email/screenshots are the certification requirements.

## Executive result

- All 19 reported points were checked individually against source, automated checks, and the available TBO Test responses.
- The TBO Test search/PreBook checks passed for two mixed rooms, seven rooms, refundable filtering, RoomOnly filtering, and sample hotel 1012683. Seven-room Search returned 88 offers, each with occupancy for all seven rooms.
- The 25-room request was accepted as a valid request but TBO returned `201 No Available rooms for given criteria` for the sampled hotel codes. This proves no six-room client cap, but it does not prove 25-room inventory availability. The 500-room shape is covered locally only.
- One synthetic Test booking was created: Hold succeeded without PAN, BookingDetail verified the hold, GenerateVoucher succeeded with a synthetic guest PAN mapped to the supplier PaxId, and final BookingDetail confirmed voucher issuance. No live customer booking was made.
- Local B2B Node checks pass 112/112. The HotelFlight Release build succeeds with 0 errors and 31 existing warnings; the portal Release build succeeds with 0 warnings and 0 errors. All six HotelFlight check executables pass.
- This is not TBO certification sign-off. The TBO portal screenshots/logs still need to be matched for the unavailable 1088049 sample and exact cancellation/fare fields. Corporate booking is intentionally disabled for the Agent/Buyer launch.

## Point-by-point evidence

| Point | TBO requirement | Retest evidence | Status |
|---:|---|---|---|
| 1 | Search more than six rooms; TBO says unlimited. | Live Test Search for 7 rooms: HTTP 200, supplier 200, 34 hotels / 88 offers; all 88 matched all 7 requested rooms. Local checks accept and forward 25/500 room occupancies. Live 25-room sample-code search returned supplier 201, no inventory. | Request cap fixed and 7 rooms supplier-verified. 25-room inventory remains unproven. |
| 9 | Search filters and `NoOfRooms` request shape. | Live refundable filter returned 131/131 refundable offers; RoomOnly returned 105/105 Room_Only offers. Request contains `Filters.NoOfRooms=0` only. Local tests cover price, stars, room-name and combined filters. | Verified for tested filters; staging UI comparison remains. |
| 15 | Search cancellation policy must show effective dates, amounts and UTC. | Supplier Search/PreBook responses include policy dates. Portal tests check same-room effective ranges, charge types, unknown amounts and UTC text. | Code/tests verified; exact staging display still needs TBO portal comparison. |
| 16 | PreBook must show published `TotalFare`, not `NetAmount`. | Live PreBook for 1012683 returned both fields with distinct values. B2B presentation tests require `TotalFare` and prohibit substituting `NetAmount` or B2C selling floor. | Live response and local presentation verified. |
| 18 | Show RoomPromotion from PreBook. | Current live selected offers had no promotion. B2B fixture tests verify nested room promotions render safely when supplied. | Code verified; supplier portal example with a promotion still needed. |
| 19 | Show supplements from PreBook. | Current live selected offers had no supplements. Local tests verify nested supplement amounts, currencies and descriptions render without inventing missing values. | Code verified; supplier portal example with a supplement still needed. |
| 20 | Show inclusions from PreBook. | Live PreBook returned inclusion data. B2B overview tests verify inclusion display from the selected room. | Verified in supplier response and local rendering tests. |
| 21 | Show meal type from PreBook. | Live PreBook returned `Room_Only`. Tests verify the selected meal is shown and missing meal data remains “Not supplied.” | Verified in supplier response and local rendering tests. |
| 22 | PreBook cancellation schedule and UTC handling. | Live refundable PreBook returned three policies and a future cancellation deadline. Local tests verify per-room effective periods, UTC labels, changed Book terms and no fabricated charges. | Code and supplier response verified; exact staging policy parity remains. |
| 23 | Show applicable RateConditions. | Live PreBook returned RateConditions; B2B presentation tests cover supplier text at supported response levels. | Verified in response and local rendering tests. |
| 24 | Show applicable amenities. | Live PreBook returned amenities. Local tests cover categorized facilities and duplicate-free merging. | Verified in response and local mapping tests; compare final list on portal. |
| 30 | Exact customer fare, including sample hotel codes 1088049 and 1012683. | 1012683 returned offers and a distinct PreBook `TotalFare`/`NetAmount`. Code 1088049 returned no hotel/offer for the tested dates (supplier 201), so its fare cannot be checked. | 1012683 verified; 1088049 is inventory-blocked and remains open. |
| 32 | Correct booking type: Hold or immediate voucher. | One Test Book used `IsVoucherBooking=false`; TBO returned HTTP 200 / `ResponseStatus=1` / `Status=1`. BookingDetail verified confirmed status with `VoucherStatus=false`. | Supplier Hold flow verified. |
| 33 | Personal PAN rules; do not send PAN when the offer does not require it. | A live Test Hold succeeded without PAN even though the selected PreBook indicated PAN mandatory; a synthetic PAN was then accepted at voucher time. Local tests cover mandatory immediate PAN, Hold deferral, PAN format, prohibited PAN and omission when not required. | Hold/voucher deferral verified. Domestic non-mandatory PAN omission is covered locally; separate live domestic Book evidence remains. |
| 34 | Corporate booking must use one company PAN, not multiple pax PANs. | Agent/Buyer launch scope explicitly keeps corporate bookings disabled. Local checks preserve the single-company-PAN path and keep the launch control off. | Intentionally unavailable for launch; no corporate supplier booking sent. |
| 35 | Hold button availability for refundable rates. | Test PreBook returned a future supplier cancellation deadline and the Hold succeeded. Both B2B view copies have tests for enabling Hold with a future deadline and disabling it for missing/expired deadlines. | Supplier Hold and local UI condition verified; actual TBO portal button still needs visual retest. |
| 36 | GenerateVoucher must be available for Hold. | Test GenerateVoucher returned HTTP 200 / `ResponseStatus=1` / `Status=1` / `VoucherStatus=true` using the booked passenger's supplier PaxId and a synthetic PAN. Final BookingDetail confirmed voucher issuance. | End-to-end TBO Test voucher flow verified. |
| 37 | Hold LCD must match supplier policy/logs and use UTC. | PreBook and BookingDetail each returned a future deadline and Hold succeeded. Local tests verify UTC conversion, deadline gating and saved-policy handling. | Future LCD behavior verified; exact PreBook-to-BookingDetail timestamp parity was not retained in the sanitized evidence and remains open. |
| 39 | Voucher/BookingDetail must show TotalFare, dates, room and guests consistently. | Final Test BookingDetail confirmed the booking and voucher and returned a supplier confirmation. Local tests verify supplier-first fare, stay, room and guest mapping. The sanitized live report stores status only, not a field-by-field amount/date comparison. | Booking/voucher status verified; exact live field comparison remains open. |

## Test/build summary

| Check | Result |
|---|---|
| Portal Node suite | 112 passed, 0 failed. |
| HotelFlight Release solution build | Passed with `--no-restore`; 0 errors, 31 existing warnings. |
| Portal Release solution build | Passed with `--no-restore`; 0 warnings, 0 errors. |
| HotelBooking, HotelPreBook, HotelSearch, HotelInvoice, HotelReports and FlightWorkflow check executables | All six passed. HotelReports now compares reported failure counts with the current database history rather than assuming the test cities have no prior sync attempts. |
| Live TBO Test Search/PreBook | Passed for 2-room mixed occupancy, 7 rooms, refundable filter, RoomOnly filter, and 1012683. 1088049 and the 25-room sampled offer returned no availability. |
| Live TBO Test Hold → BookingDetail → GenerateVoucher → BookingDetail | Passed once with synthetic guest data; hold accepted without PAN; voucher issued with PAN mapped to the supplier PaxId. |

## Evidence files

- `artifacts/tbo-live-retest-readonly-20261128.json` — sanitized search, filter and PreBook response summary.
- `artifacts/tbo-test-hold-voucher-retest-20261128.json` — sanitized one-booking Test Hold/voucher result; no booking ID, token, guest contact or PAN is stored.
- `artifacts/tbo-live-retest-readonly-20261128.mjs` and `artifacts/tbo-test-hold-voucher-retest-20261128.mjs` — repeatable Test-only verification helpers with HTTPS and Test-mode guards.

## Certification and supplier follow-up

The local changes and one supplier Test booking now provide evidence for the Hold-to-voucher path that was previously missing. Do not tell TBO that all 19 items are certified closed: the 1088049 sample had no inventory on the tested dates, the exact LCD equality and live fare/date/room/guest parity were not retained in the sanitized response, and TBO's portal display itself still needs their verification. Corporate bookings remain disabled per the Agent/Buyer launch scope.

Official references: [Hotel Search JSON API](https://apidoc.tektravels.com/hotelnew/HotelSearch_json.aspx), [Hotel PreBook JSON API](https://apidoc.tektravels.com/hotelnew/HotelPreBook_json.aspx), [Hotel Book JSON API](https://apidoc.tektravels.com/hotelnew/HotelBook_Json.aspx), [Hotel Booking Detail](https://apidoc.tektravels.com/hotelnew/HotelGetbookingdetail.aspx), [Hotel GenerateVoucher JSON API](https://apidoc.tektravels.com/hotelnew/HotelGenerateVoucher_Json.aspx).

## Staging deployment

The tested B2B Hold/PAN fix was published and deployed to the previously approved `flight.rstpms.com` staging target as release `flight-20261128113803-e67192`. The deployment installed the updated `hotelValidation.js`, `WebApi.dll` and `ALNASA.PORTAL.UI.dll`; the rollback backup was retained outside the document root. The deployed home page, Agent login and hotel assets returned HTTP 200. The deployed HotelBooking route returned the guest-details, Hold and voucher-dialog markup, and the live JavaScript asset contains the Hold PAN deferral logic. `appsettings.Production.json` and `Web.config` hashes match the prior release; neither was replaced.
