# Hotel TBO verification — 11 November 2026

**Implementation update:** see `tbo-backend-fixes-20261111.md` for the subsequent fixes and current remaining evidence/clarifications. Findings below describe the earlier audit state.

Result: local Search, Booking and PreBook offline checks pass, but full TBO/portal signoff is not established.

## Fixed during verification

An adults-only Search can legitimately contain `ChildrenAges: null`. Search validation accepted it, but `HotelOfferContext.Remember` dereferenced it when storing returned offers. Null is now stored as an empty age list. An end-to-end fake-supplier Search regression verifies that all 201 offers can be processed with this input.

## Open findings

| Priority | Finding | Source / consequence |
| --- | --- | --- |
| High | Uncertain Book outcome is not automatically reconciled. | `HotelBookingService.cs` sends Book and reads/parses its response without a recovery lookup. Pending audit persistence is present, but the caller does not receive a complete reconciliation workflow. The configured Book timeout is **120 seconds**, confirmed in `Program.cs`; older 65-second draft remarks are stale. |
| High | Duplicate prevention depends on mutable request data. | `HotelBookingService.BuildIdempotencyKey` includes NetAmount and serialized room/passenger details. The DB unique index covers that hash. Changing amount, passenger contact/title/casing or other fields changes the hash; the current mechanism does not establish protection against those variants after an uncertain result. This is a source-code finding, not a replayed supplier booking. |
| High | Uncertain Cancel outcome is not reconciled. | `HotelCancelService.cs` / `HotelCancelController.cs` return transport/time-out failures without BookingDetail recovery. Do not infer cancellation failure or automatically repeat the mutation. |
| Medium | Search and Book child ages disagree. | Search allows 0–17, while Book allows 0–12. A returned Search offer for a 13–17-year-old child cannot complete the current Book flow. Requires confirmed supplier representation; do not silently alter occupancy. |
| Medium | Accepted titles differ from the supplied review. | `HotelPassenger.CanonicalTitle` accepts Miss in addition to Mr/Ms/Mrs, whereas the review lists only Mr/Ms/Mrs. Legacy child Master maps to Mr. Resolve the exact title contract before signoff. |
| Medium | PreBook payment selection remains absent. | Supplier payload in `HotelPreBookService.cs` contains BookingCode only. Confirm supported field/value and account payment mode before changing it. |
| Medium | Hold deadline enforcement is not established. | Voucher service submits directly; no cancellation/last-voucher deadline gate was identified in that service. Hold should not be certified from model/service existence alone. |
| Medium | A 15-day recurring static refresh is not established. | Existing sync worker processes queued jobs; stale-content reporting is not proof of a recurring production refresh schedule. |

## Verified locally

- Search: room/occupancy bounds, age bounds, city batching, result merging/pagination, selling-rate floor, partial failures and validation.
- Original Search context: expiry boundaries, nationality and child-age matching.
- Booking: request serialization, child-title alias, exact NetAmount handling, fresh-PreBook restrictions, credential routing, booking-detail parsing and supplier-response isolation.
- PreBook: supplier payload/auth, currency/price-change checks, amount precision and distinct supplier error handling.

Builds completed with zero errors. Recompiled source still emits existing nullable/platform and other warnings; this is not a warning-free codebase.

Evidence: `tmp/tbo-review-audit-{book,search,prebook}-build.log` and corresponding `-checks.log`. All three suites exited successfully. Search regression output includes `adults-only search with null child ages saves offers without crashing`.

## Verification limits

These checks use local fixtures/fake HTTP handlers. No supplier Book/Cancel, deployment or email was performed. Hotel report checks were inspected but not executed because they enqueue database jobs. Portal display, real nationality collection, INR/RSP consistency, mandatory supplements/currencies, final cancellation policies, price acceptance, business choices and KYC still need their own evidence. A fresh cancellation log pair and representative parallel international Search logs are still required by the supplied review.

Use this audit and `tbo-review-resume-20261111.md` as the next-session checkpoint. Do not mark all workbook rows closed based on successful offline tests.
