# TBO hotel documentation comparison - 4 November 2026

Compared actual latest Book requests for cases 6-8 with official hotelnew Book method, Book JSON sample, PreBook, Booking Validation and Getbookingdetail pages. No new API calls or reservations were made during this review. Historical supplier evidence was not edited.

Confirmed request mismatch:
- Cases 6 and 8 send child Title=Master. The Book method table lists Mr/Mrs/Miss/Ms. Changed the runner's future male child title to Mr, retaining PaxType=2 and actual requested ages 5 and 8. Added pre-submission title and child-age guards in the three pending-case runners.
- Case 7 contains adults only and sends Mr already. Therefore the title mismatch cannot explain all three XML errors. Correcting it is not evidence of resolving the supplier XML failure.

Checks that match the published contract:
- Book endpoint, mode 5 (official JSON sample), root BookingCode and exact PreBook NetAmount.
- HotelRoomsDetails/HotelPassenger grouping matches searched room count and occupancy.
- One adult LeadPassenger=true with Email/Phoneno in each room in the latest attempts.
- Mandatory MiddleName node present. Children use PaxType=2 and ages 5/8 (within Book <=12).
- GuestNationality=IN for international destinations.
- Current ValidationInfo allows repeated passenger names, requires PAN and one unique PAN; PAN is present on all passengers in the latest international attempts. Passport, arrival/departure and package-detail flags are false. This does not establish that a supplier accepts every repeated test identity or guardian-PAN interpretation.
- TraceId-based Getbookingdetail is supported when BookingId is not available; ClientReferenceNo is documented as currently unused.

Unresolved:
- Book returns ResponseStatus 2 / ErrorCode 2 / BookingId 0 and Error in Supplier Response: There is an error in XML document (1, 1697).
- This message does not expose the inner exception, raw supplier XML or the failing field. It is insufficient to assign the exact root cause to a request field, hotel inventory, supplier adapter or staging environment.
- Five successful bookings show this is not a universal credential failure. The XML-error pattern is on international multi-passenger/multi-room attempts, but correlation does not identify the cause.
- Need a controlled corrected-title test or TBO's raw supplier XML/inner exception to establish the remaining root cause. Existing unresolved attempts are not proof that no reservation/debit exists.

Sources:
https://apidoc.tektravels.com/hotelnew/HotelBook.aspx
https://apidoc.tektravels.com/hotelnew/HotelBook_Json.aspx
https://apidoc.tektravels.com/hotelnew/HotelPreBook.aspx
https://apidoc.tektravels.com/hotelnew/apivalidation.aspx
https://apidoc.tektravels.com/hotelnew/HotelGetbookingdetail.aspx

## Corrected-title live test result

User-authorized fresh attempts were run for cases 6, 7 and 8 with documented titles. Case 8 completed Book and GetBookingDetails: BookingId 2223802, confirmation ELB00054353, Kingsgate Hotel Clock Tower. Cases 6 and 7 still returned the same supplier XML error (1,1697); their status lookups could not retrieve booking. All submitted titles in these attempts were Mr. Therefore the title mismatch has been corrected, but this does not establish that it caused the prior XML error or that the remaining supplier issue is resolved. Search selected fresh offers; case 8's successful hotel differs from earlier failed offers, so this was not an isolated title-only experiment. Total confirmed cases: 6 of 8. Current clean ZIP has only latest case-wise request/response pairs.

## Deeper cases 6/7 review against downloaded official multi-room ZIP

Read official MultipleRooms.zip / Multiple Rooms Booking/Book.json, Book method/JSON, booking validations, FAQ and certification pages. Generated tbo-cases-6-7-contract-check.json with field-level checks against latest cases 6/7 and successful case 8. No network booking requests were made in this review.

No further mandatory-field or occupancy mismatch was identified in the checked fields. Both failed offers in the latest run are FIVE Jumeirah Village Dubai; successful case 8 is Kingsgate Hotel Clock Tower. This supports investigating hotel/offer/supplier-specific handling but does not establish causation.

The multi-room ZIP uses RequestedBookingMode=1 with TokenId/TraceId/AgencyId and omits NetAmount, while the web JSON uses mode 5 and NetAmount. Mode 5 also succeeded for actual international multi-room case 8, so there is no evidence to switch case 7 blindly to mode 1. Never copy the ZIP's example token/agency values.

Optional passport dates and GST fields are null in samples but not mandatory in the method table; current false passport/package/departure flags do not justify inventing passport dates or corporate data. CorporateBookingAllowed=true permits corporate booking; it does not require IsCorporate=true for a personal booking. CrpPANMandatory's personal-booking applicability is not explained on the reviewed public pages; successful case 8 shares this flag configuration.

The Book sample uses Mr. while the method table lists Mr. Current actual requests use the table's Mr and actual cases 5/8 succeeded with it, so this punctuation difference is not an established fix. Repeated names are allowed by current SamePaxNameAllowed=true and PanCountRequired is 1; this still does not certify supplier-specific interpretation of repeated PAN/test identities.

Documentation cannot expose raw internal supplier XML or its inner exception at (1,1697). Those remain necessary for an exact diagnosis if a controlled alternative-offer test does not distinguish the failing path.

Additional sources:
https://apidoc.tektravels.com/Hotelnew/doc/MultipleRoomsBooking/MultipleRooms.zip
https://apidoc.tektravels.com/hotelnew/FAQ.aspx
https://apidoc.tektravels.com/hotelnew/Certification.aspx

## Fresh restricted Kingsgate test

User approved additional INR 10000 and fresh bookings for remaining cases 6/7. Before the run, all unique prior confirmed and unresolved ResponseStatus 1/2 attempts (excluding separately approved case 5) were accounted at INR 61279.3565482110007 against the original INR 69784.30 cap. Available after the additional approval: INR 18504.9434517889993.

Both fresh Search requests were restricted to hotel 5042188, verified Kingsgate Hotel Clock Tower, with original required occupancies. Fresh PreBook, documented titles, exact amounts and room-wise lead guest checks were applied. Case 6 submitted INR 5949.384; case 7 INR 3824.6040000000003. Both again returned ResponseStatus 2 / BookingId 0 / supplier XML error (1,1697); TraceId status lookups could not retrieve booking. New TraceIds: case 6 0a2465d3-d874-11f1-9094-aa6f2979e1b3; case 7 0e2f6dbc-d874-11f1-9094-aa6f2979e1b3.

The same-hotel comparison disproves the idea that simply switching away from FIVE would resolve the issue. Case 8 had already succeeded on Kingsgate, but with a different occupancy and bookable offer. Selected offers also differ: case 6 Room Deluxe Room / Full Breakfast; case 7 Extra adult + Extra adult / Full Board; successful case 8 Room Deluxe Room + Room Deluxe Room / Bed and Breakfast. Inventory/offer mapping remains a hypothesis, not a confirmed cause. No further undocumented field changes were made.

Current outcome remains 6/8 confirmed. Latest clean case-wise ZIP contains only current request/response pairs; historical attempts remain outside delivery. No claim of complete certification or a verified root-cause fix is made.

## Final retry outcome

After explicit user approval for one further attempt and an additional INR 2000, all four previous supplier-error TraceIds for each of cases 6 and 7 were checked; no booking was retrieved. One new fresh Kingsgate test booking per case then completed Book and GetBookingDetails successfully:
- Case 6: BookingId 2223803, confirmation ELB00054354, NetAmount INR 5949.384.
- Case 7: BookingId 2223804, confirmation ELB00054355, NetAmount INR 3824.6040000000003.

All 8 distinct bookings are now confirmed and checked against room counts, submitted occupancy/child ages, PreBook BookingCode/NetAmount, and matching Book/GetBookingDetails confirmation IDs. This success does not identify the prior intermittent supplier XML error's internal cause; no further payload correction was introduced in this final retry. Final clean supplier ZIP excludes historical attempts and contains exactly 8 JSON files per case plus status CSV and a short README. Certification acceptance remains with TBO.
