# Hotel frontend implementation prompt

Copy the instructions below into the frontend workspace. This backend workspace does not contain the frontend application; its UI implementation has not been verified.

---

Implement and test the hotel Search -> Details -> PreBook -> guest form -> Book -> booking-status flow against the existing backend. Inspect the current UI first, preserve working features, implement missing validation, and report remaining backend/TBO dependencies. Do not call this certification complete based on mocked results.

## API and supplier responses

- Canonical routes: POST /api/hotels/search, /api/hotels/{hotelCode}/details, /api/hotels/prebook, /api/hotels/book, /api/hotels/booking-detail, /api/hotels/generate-voucher, /api/hotels/cancel, /api/hotels/cancel/status.
- Keep existing response mappings. Hotel object responses also include tboResponses[] entries with method, httpStatus, contentType, body and rawBody. The body preserves original TBO casing and wrappers. Find entries by method case-insensitively; Book can contain PreBook first and no Book entry if verification failed. Empty tboResponses means no supplier response was received in this request, not success.
- Never call TBO directly or place agency credentials in browser code. PaymentMode has been intentionally removed from the backend PreBook payload; do not add it to the UI payload. Backend sends only BookingCode to TBO.
- Show customer-friendly errors and a copyable backend traceId; do not show guest identity data in public notifications or analytics. Render supplier policy text safely.

## Search, currency and offer selection

1. Domestic means hotel destination IN. Permit foreign nationalities for Indian destinations; for international destinations permit IN only. Derive destination from known location/hotel metadata, not the selected display currency. Missing country metadata must be resolved rather than guessed.
2. Keep searched room occupancy, guest nationality, dates and each child's age attached to the selected offer. Changed criteria require fresh Search and PreBook. One bookable offer can cover multiple rooms; do not split its combined price or mix BookingCodes from different offers.
3. Keep supplier currency and amounts separately from converted display values. PreBook comparison uses original supplier sellingPrice/currency, never a converted INR display amount. Do not add totalTax to totalFare blindly.
4. POST /api/hotels/prebook with bookingCode and, optionally, expectedSellingPrice plus expectedCurrency together. On failure disable Book/Pay; a HotelResult in a failed supplier response is not a verified quote.
5. On success use hotelResult[0].rooms[0].netAmount as the booking amount and the returned bookingCode. Missing/non-positive NetAmount blocks booking. Preserve its precision; formatting to two decimals is display-only. Do not substitute sellingPrice or totalFare. A currency change requires a fresh comparison/acceptance.

## Dynamic guest form from validationInfo

Treat missing flags as unknown, not false. The backend exposes corporateBookingAllowed; original TBO JSON may spell it CorporateBokingAllowed. Use the normalized backend object for form rules.

| Rule | Frontend behavior |
|---|---|
| panMandatory | Collect PAN required by the offer. Current backend requires passenger PAN on every passenger when true; guardian alternative is not yet supported. Do not silently fabricate a PAN for children. |
| panCountRequired | Require at least this many distinct supplied PAN values across the booking. |
| PAN supplied | Validate five uppercase letters, four digits, one uppercase letter. This checks format only; names/identity must be correct and supplier acceptance remains required. |
| corporateBookingAllowed | Enable corporate option only when true; send isCorporate accordingly. |
| Agency/TBO PAN | Do not offer the agency's or TBO's PAN as a default. Server blocklist requires operator configuration; do not claim identity verification. |
| samePaxNameAllowed=false | Reject duplicate first+last name combinations, comparing case-insensitively after trimming/collapsing whitespace. Different middle names do not bypass this rule. |
| spaceAllowed=false | Reject spaces/whitespace in first/last names. |
| specialCharAllowed=false | Permit letters and only permitted whitespace in first/last names. |
| charLimit=true | Enforce literal paxNameMinLength/paxNameMaxLength bounds used by the backend. Names remain non-empty when minimum is 0; maximum 0 means no supplier maximum enforced. Do not apply a +1 offset from a conflicting sample comment. |
| passportMandatory=true | Require passport number and valid expiry; collect actual dates. |
| packageFare=true | Send isPackageFare=true. |
| packageDetailsMandatory=true | Send isPackageFare=true, isPackageDetailsMandatory=true and arrivalTransport. |
| departureDetailsMandatory=true | Require departureTransport. |
| gstAllowed=true | Allow GST fields only for a corporate customer. When disabled/non-corporate, clear previously entered GST fields from payload. |

Every room must contain its own hotelPassenger array and exactly one adult lead passenger, with name/title, email and phone. Use paxType 1 for adult and 2 for child, with the original child's age. Preserve firstName, middleName (empty string if absent), lastName and documented title values. Do not silently reassign children to adults to work around age limits. Backend accepts children 0–17, while the Book method page says <=12 and Search permits up to 18: obtain TBO confirmation for older-child scenarios before claiming support.

GST fields belong on the relevant passenger: gstCompanyAddress, gstCompanyContactNumber, gstCompanyName, gstNumber, gstCompanyEmail. Do not invent a corporatePan or guardianPAN request field; backend rejects unknown booking/passenger fields. Corporate PAN allocation and the exact guardian schema need TBO confirmation. Surface unsupported guardian-dependent cases as a blocker instead of pretending the form can submit them.

arrivalTransport = { arrivalTransportType: 0 or 1, transportInfoId: actual flight/vehicle reference, time: actual local arrival datetime }.
departureTransport uses departureTransportType, transportInfoId, time. 0 means flight, 1 means surface. Never copy sample flight numbers/dates. Include transport only when applicable and validate all supplied fields.

## Book and follow-up behavior

- Payload uses bookingCode, guestNationality, endUserIp, isVoucherBooking, netAmount, clientReferenceId, hotelRoomsDetails[].hotelPassenger[], and applicable corporate/package/transport fields. UI must not invent its public IP or hard-code a sample IP; coordinate trusted EndUserIp handling with backend deployment.
- requestedBookingMode and any token/agency fields must follow TBO's account-specific confirmation. The website example uses mode 5; the multi-room ZIP uses mode 1. Do not mix examples or use sample tokens.
- Generate a clientReferenceId per logical booking and preserve it while resolving that booking's outcome. Disable double-submit. Do not automatically retry Book after a timeout/server error; check booking-detail first. Current backend idempotency is not a durable guarantee against every duplicate scenario.
- If isVoucherBooking=false, label it as hold and support GenerateVoucher before supplier deadline. Do not invent a deadline when absent.
- Distinguish failed, pending, confirmed, vouchered, price/policy-change and cancelled states. Do not equate HTTP 200 or ResponseStatus=1 alone with confirmed booking. Check original BookResult flags and identifiers where present.
- HTTP 409 / changed price or policies: refresh/re-display supplier terms and obtain user acceptance before retry. Missing updated terms requires another PreBook.
- Pending: show pending and check booking-detail after the documented waiting interval (Book documentation says 120 seconds); do not create another reservation.
- Cancellation accepted is not cancellation completed. Retain ChangeRequestId and query cancel/status. Show final cancellation charges/refund only from actual supplier status.

## Eight certification cases

Use TBO-approved test guests and available test inventory. Prepare UI test coverage for each; never create confirmation numbers or label fixture results as live certification.

| Case | Destination | Room 1 | Room 2 |
|---|---|---|---|
| 1 | India | 1 adult | — |
| 2 | India | 2 adults, 2 children | — |
| 3 | India | 1 adult | 1 adult |
| 4 | India | 1 adult, 2 children | 2 adults |
| 5 | International, nationality IN | 1 adult | — |
| 6 | International, nationality IN | 2 adults, 2 children | — |
| 7 | International, nationality IN | 1 adult | 1 adult |
| 8 | International, nationality IN | 1 adult, 2 children | 2 adults |

For each case keep separate actual Search/PreBook/Book/booking-detail request/response files, timestamps and supplier confirmation number. A failed PreBook case remains blocked, not passed. Existing support logs are Search/PreBook diagnostics only.

Add meaningful UI tests for each dynamic flag, unsupported guardian flow, distinct PAN count, duplicate guests across rooms, stale offers, currency conversion separation, missing NetAmount, double-submit, Pending and timeout recovery. Report which tests are mocked versus live.

## Deliverables

Implement missing UI features, show changed files and test results, and list anything awaiting backend/TBO support. Keep supplier balance/credit errors actionable: booking temporarily unavailable, contact support. Successful production readiness requires TBO log verification, general-query sheet, portal verification, signoff/live credentials, your UAT, and deployment static public egress-IP whitelisting; UI changes alone cannot complete those steps.
