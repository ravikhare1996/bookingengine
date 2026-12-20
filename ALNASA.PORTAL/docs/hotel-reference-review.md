# Hotel reference review — all 18 images

The screenshots are functional/design references. Their sample prices, hotel policies, supplier branding, promotions and contact instructions are not application configuration. Existing page colors are retained: yellow search controls, purple gradient result/detail headers, orange room actions and the booking page's blue theme.

| Image | Observed behavior | Implementation / dependency |
|---|---|---|
| 1 — `2.png` | Search summary, sort, property name, exact stars, address, room offer, map, compare | Dynamic property/address/star filters, price/rating/name/supplier-order sorting, offer booking, favorites, comparison and coordinate-based map links |
| 2 — `185147` | Room name, meals, cancellation, searchable amenities | Data-derived facets; room-name/meal/cancellation/price criteria match the same room offer; unknown cancellation is not labelled non-refundable |
| 3 — `185231` | Expanded amenities, price controls, property type | Searchable facets with counts and view-more; numeric min/max and separate minimum/maximum sliders; property types come from returned data. Histogram requires backend bins. |
| 4 — `185258` | Promotions, locations, guest ratings, brands | Facets shown only when source metadata exists. No invented neighborhoods, ratings, promotions or preferred-supplier status. |
| 5 — `185333` | Expanded locations, brand search, guest rating labels | Actual location/brand/rating labels, facet search, view-more/less, combined filtering |
| 6 — `185415` | Expanded brands and room inclusions | Dynamic brands; room descriptions, meals, inclusions and supplier promotion text |
| 7 — `185443` | More brands, missing-image handling, package badges | Dynamic brands; result image errors have an accessible fallback; package fields remain available in booking validation. Dedicated badges require explicit offer metadata. |
| 8 — `185521` | End of brand list, view-less, discounts | Collapsible option lists; display supplied promotions without calculating imaginary discounts |
| 9 — `185609` | Hotel summary, stay/occupancy, section navigation, rate filters | Stay summary, section links, room name/meal/cancellation/price filters and map link |
| 10 — `185637` | Matching-rate count, booking action, categorized gallery | Matching/total room count, correct filtered-offer booking identity, existing gallery; category controls appear when image categories are returned |
| 11 — `185703` | Hotel map, description, amenities | Valid coordinate map links, hotel description and actual amenity list; missing fields have explicit empty states |
| 12 — `185726` | Categorized amenity groups | Category-wise amenity rendering from `amenities`; deduplicated fallback facilities appear under Other amenities. Supplier categories are preserved. |
| 13 — `185923` | Recent searches, rooms/guests, nationality, offers, smart search | Six recent searches saved locally; deduplicate, restore occupancy/child ages/dates/nationality, remove/clear. Past dates must be reviewed. Smart search and coupon eligibility need service contracts. |
| 14 — `190019` | Hotel/stay, room details, sale summary, deadlines | Booking hotel/stay/occupancy, authoritative `priceBreakdown.totalPayable`, itemized fare/tax/fee/discount details and tax-inclusion status. Deadlines display only when returned. |
| 15 — `190046` | Per-room guests/contact, trip details, coupon | Existing dynamic traveller validation preserved; arrival/departure details follow prebook requirements. Coupon needs backend apply/reprice endpoint. |
| 16 — `190111` | Trip transport, special request, internal remarks | Required transport is collected. Special-request/remark persistence and supplier mapping need confirmed booking DTO fields; reference email addresses are not copied into the product. |
| 17 — `190134` | Cancellation table, no-show and norms | Supplier cancellation schedule and norms in booking review. No-show/early-departure rules must be returned, not assumed from the sample. |
| 18 — `190153` | Long hotel-specific policies | Returned norms displayed as escaped readable text; screenshot-specific policies are not hardcoded. |

## Scope and verification

- Result facets use full-search filtering when the API returns `filterScope: "allResults"` and `facets`; otherwise they explicitly operate over loaded results. Load more reapplies selections; matching counts are not misrepresented as full-search counts.
- Saved properties/history are local to the current browser. Compare shows up to three properties without exchange-rate assumptions.
- No coupon, smart-search, currency-conversion, guardian-PAN or remarks API contract was supplied. See [backend contract](hotel-backend-api-contract.md).
- Mobile results filters are collapsible; adding rooms and changing child counts preserve existing guest values. Separate price sliders are available for single-currency results.
- 29 automated tests pass and cover same-offer filtering, exact multi-star selection, price/null handling, facets, room selection indices, history, script syntax and booking validation.
- Live visual/API verification is pending: the in-app browser tool failed to connect with an environment sandbox metadata error. No paid booking was submitted.

## Booking verification follow-up

- Revised fares and cancellation-only changes require explicit review; a second Continue cannot bypass acceptance.
- Failed/cancelled bookings stop polling; unconfirmed is not misread as confirmed. Pending checks are bounded.
- Booking reference and booking ID are sent in their respective fields.
- Checkout minimum uses local dates; expired-selection errors remain visible; Back returns to results when available.
- These are automated/code checks. Four live page screenshots and a live API workflow are still not verified because the browser connection fails.

## Server-search integration update

- Frontend now consumes all-results facets/counts and sends server filters automatically when the API advertises that capability. Legacy loaded-results mode remains supported.
- City/hotel/location suggestions retain typed destination identifiers in requests and recent searches.
- Backend support and live verification are still required; these changes do not implement the external backend.
