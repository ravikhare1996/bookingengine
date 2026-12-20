# Hotel validation and certification audit

Current scope: review of the supplied Hotel Validation and certification instructions against this backend. Frontend code is not present here; its implementation is unverified. Use [the frontend implementation prompt](hotel-frontend-implementation-prompt.md) in the UI repository.

The user explicitly requested undoing the PaymentMode change: supplier PreBook now sends only BookingCode. Original TBO response capture remains enabled. Removing PaymentMode is not evidence that account balance/access is repaired; old successful/failed support captures are preserved unchanged.

## Backend findings

| Requirement | Status and limits |
|---|---|
| Fresh PreBook before Book | Implemented; errors stop Book. Test account previously returned Insufficient Balance. |
| Exact NetAmount | Fixed: missing NetAmount now blocks Book; no TotalFare fallback. No rounding is introduced. |
| PanMandatory | Implemented as PAN required on each passenger when true. This is conservative and incomplete for guardian-supported cases; do not certify those cases yet. |
| PAN format and unique count | Implemented; format validation does not verify PAN identity/name ownership. |
| CorporateBokingAllowed spelling | Recognized and normalized to CorporateBookingAllowed. Corporate booking requires an explicit true flag. |
| Agency/TBO PAN prohibition | Added server-side `Tbo:Hotel:DisallowedHotelPans` list, applied during Book. Actual agency/TBO PAN values must be supplied by the operator; an empty list does not enforce that identity restriction. Never populate it with invented PAN values. |
| Corporate PAN allocation | Not fully verified. Existing request supports passenger PAN plus IsCorporate; exact corporate allocation requires TBO confirmation. |
| Guardian PAN / own-PAN precedence | Not implemented: exact supplier field schema is missing. Unknown passenger fields are rejected. Do not invent GuardianPAN fields or silently use somebody else's PAN. |
| Duplicate names | Implemented across rooms. Fixed: a different middle name no longer bypasses a duplicate first+last-name check. Case and excess whitespace are normalized for duplicate comparison. |
| Space / special character flags | Implemented for first/last name. |
| CharLimit and min/max | Implemented using literal length semantics from the supplied validation page; name cannot be blank, maximum 0 is not enforced. The +1 explanation in another sample conflicts and needs supplier confirmation. |
| Nationality | Search validates trusted destination-country metadata. Added the same check to hotel details/availability. Book requires a two-letter nationality. A standalone Book does not yet bind nationality/occupancy to a server-held original Search context; supplier re-verification alone is not proof of this binding. |
| PackageFare | Implemented: required package flags must be true. |
| PackageDetailsMandatory | Implemented: package flags plus arrival transport required. |
| DepartureDetailsMandatory | Implemented: departure transport required. Supplied transports validate 0/1 type, identifier and non-default time. |
| GSTAllowed | Implemented: GST fields are accepted only for corporate bookings with GSTAllowed=true; fields are passenger-wise. |
| Multi-room layout | Implemented nested passengers and one adult lead per room; lead email/phone required. Number of passenger groups is checked against verified room names when present. Full original occupancy binding is still pending. |
| Child age | Search permits 0–18 and current Book permits 0–17; Book documentation says <=12. Obtain TBO guidance rather than silently changing adult/child assignments. |
| Original supplier responses | Implemented for hotel JSON endpoints; no fake replies for DB/cache-only calls. |
| Duplicate-booking protection | Current cache is not a durable concurrency/idempotency guarantee. Disable UI duplicate submits and reconcile status after uncertain outcomes; further backend hardening needed before production readiness. |

## Certification tracking

All eight live certification cases are **not completed**. Existing unit tests or successful Search responses do not supply booking confirmation numbers.

| Case | Stay | Room 1 | Room 2 | Status |
|---|---|---|---|---|
| 1 | Domestic | 1 adult | — | Awaiting successful supplier booking |
| 2 | Domestic | 2 adults, 2 children | — | Awaiting successful supplier booking |
| 3 | Domestic | 1 adult | 1 adult | Awaiting successful supplier booking |
| 4 | Domestic | 1 adult, 2 children | 2 adults | Awaiting successful supplier booking |
| 5 | International, IN nationality | 1 adult | — | Awaiting successful supplier booking |
| 6 | International, IN nationality | 2 adults, 2 children | — | Awaiting successful supplier booking |
| 7 | International, IN nationality | 1 adult | 1 adult | Awaiting successful supplier booking |
| 8 | International, IN nationality | 1 adult, 2 children | 2 adults | Awaiting successful supplier booking |

For Step 1 keep each case in a separate folder, with actual Search/PreBook/Book/booking-detail JSON, transport status, timestamps and returned confirmation numbers. Send under `Hotel Certification Cases-<Agency Name>` only when actual evidence exists. No certification email has been sent by this work.

Steps 2/3 require TBO's general-query and portal-verification sheet, a working staging portal/APK, and completed remarks. Steps 4/5 require TBO signoff, live credentials, agency UAT and a deployment static public outbound/gateway IP supplied by the hosting provider. These are external operational steps, not backend booleans that can be marked done. The supplied guidance mentions 3–4 working days for reviews and staging expiry one month after live credentials; confirm dates and any later staging extension with TBO.

## Required follow-up inputs

Obtain transactional test account/credit access, the supported endpoint/booking-mode combination, guardian/corporate PAN request schema, real prohibited agency/TBO PAN values, older-child rules and the name-length interpretation. Do not replace test credentials with live credentials merely to get tests through.

## Verification after these changes

HotelBooking.Checks passed (including the full WebApi build, missing NetAmount rejection, dynamic validation, prohibited PAN, nationality and all 13 controller capture checks). HotelPreBook.Checks passed all 15 checks, including confirmation that the supplier payload contains BookingCode only.

Fresh Search -> PreBook without PaymentMode completed on 2026-09-24 at local 21:49:43. Search returned supplier 200; PreBook still returned supplier 300, `Insufficient Balance.` No booking was submitted. Exact evidence: `artifacts/tbo-hotel-support-20260924-214943/`. Removing PaymentMode did not resolve the observed supplier rejection.
