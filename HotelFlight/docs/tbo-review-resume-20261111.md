# TBO hotel review resume checkpoint — 11 November 2026

**Updated checkpoint:** read `tbo-backend-fixes-20261111.md` first. The follow-up implementation closes several backend gaps listed below; this earlier inventory is retained as historical review context.

Source: `outputs/tbo-review-20261111/SAPCE KNIGHTS TOURS AND TRAVELS - Updated.xlsx` and its saved inspection. All three tabs were inspected: General Queries, Logs Observations and Portal Verification. The Excel is unchanged.

## Recovered saved implementation

- Search room limit: 6 rooms; 1–8 adults and 0–4 children per room; Search child ages 0–17.
- First/last names: 2–25 characters, with special-character restrictions.
- Optional ClientReferenceId: 5–25 characters when provided.
- City Search: batches up to 100 hotel codes, concurrency up to four; adaptive ResponseTime within 5–23 seconds.
- Original Search context: 40-minute expiry, nationality, per-room adults and child ages are matched before Book. Missing context after restart requires a new Search.
- Fresh PreBook validation and exact NetAmount comparison before supplier Book.

These are local implementation findings, not deployment or portal certification claims. Earlier answer drafts in `output/` predate some saved changes and must not be treated as the current implementation inventory.

## Changes in this resumed session

- Revalidate original Search context after fresh PreBook, and immediately before supplier Book submission. A slow PreBook or storage operation must not bypass original-session expiry.
- Regression checks cover immediately before expiry, exactly at 40 minutes and immediately after expiry.

## Verification

- Booking build and offline checks passed: `tmp/tbo-review-resume-book-build.log`, `tmp/tbo-review-resume-book-checks.log`.
- Search build and offline checks passed: `tmp/tbo-review-resume-search-build.log`, `tmp/tbo-review-resume-search-checks.log`.
- Builds have zero errors; existing nullable/platform and other warnings remain.
- Reused isolated output directories with `CopyLocalLockFileAssemblies=false` to avoid the earlier running-server DLL lock and unnecessary large dependency copies. No user server was stopped.
- No supplier booking, cancellation, deployment or email was performed.

## Remaining work, in priority order

1. Durable uncertain Book handling and BookingDetail reconciliation. Current Book timeout/no-response handling is not a completed automatic reconciliation workflow. Do not retry uncertain bookings blindly.
2. Cancel errors/timeouts need BookingDetail reconciliation and operational escalation when unresolved; Cancel request/response evidence is still required.
3. PreBook payment field: obtain the exact supported field/value and account payment mode before adding a supplier payload field.
4. Supplier review explicitly lists titles Mr/Ms/Mrs; current code also accepts Miss. Resolve that discrepancy and the reported mstr payload against the latest submitted logs. Current legacy Master alias maps to Mr for children.
5. Search supports child ages 13–17, while Book currently caps child age at 12. Supplier clarification is required; do not silently convert children to adults. Corporate/guardian PAN allocation also needs clarification.
6. Verify Hold-to-Voucher deadlines if Hold is offered; configure and verify the recurring 15-day static-content refresh.
7. Portal checks: actual nationality, INR/selling-rate display, supplements and currencies, inclusions/promotions/conditions, UTC cancellation policies, price-change acceptance, occupancy and guest-name collection.
8. Produce representative multi-batch international Search logs and at least one explicitly authorized test cancellation pair. Passing offline checks does not replace supplier certification evidence.
9. Business owner inputs remain required: agent/technology status, B2B/B2C credential routing, corporate/Hold scope, mapping-provider confirmation, cancellation buffer and KYC/demo details.

Next session: read this checkpoint and current source first. Preserve all existing modified/untracked flight and hotel work. Do not reset the repository or repeat supplier bookings to regenerate evidence without checking their current state.
