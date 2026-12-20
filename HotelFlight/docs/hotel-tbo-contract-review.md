# TBO hotel contract review — 2026-09-24

The request structure is implemented, but successful end-to-end booking and account/environment compatibility are NOT yet verified. Do not send documentation samples as evidence of a booking performed by this application.

## Effective local test configuration

- Credential mode: Test; selected username: `TBOStaticAPITest`.
- Search: `https://api.tbotechnology.in/TBOHolidays_HotelAPI/Search`
- PreBook: `https://api.tbotechnology.in/TBOHolidays_HotelAPI/PreBook`
- Book: `https://hotelbe.tektravels.com/hotelservice.svc/rest/book/`
- Test mode selects credentials; it does not rewrite supplier endpoints. Ask TBO whether this account and endpoint combination is enabled for transactional hotel certification and which booking mode it requires. The username alone does not establish its entitlements. Password is not included in this document.

Fresh direct supplier diagnostic completed at local time 2026-09-24 21:21:48: Search succeeded (supplier 200), PreBook returned supplier 300, `Insufficient Balance.`. The exact serialized outbound bodies and received response text, URL, HTTP status and UTC timestamp are in `artifacts/tbo-hotel-support-20260924-212148/`. There was no Book call. Files contain no Basic authentication header or password.

## Match against documentation and official multi-room ZIP

| Area | Review |
|---|---|
| PreBook request | Backend now sends only BookingCode: the PaymentMode addition was undone at the user's explicit request. The historical logs below were collected with Limit and remain unchanged. |
| Single/multiple rooms | Backend serializes HotelRoomsDetails[].HotelPassenger[], matching both samples; legacy root passengers are not sent to TBO. |
| Offer identity | Use a fresh selected Search code for PreBook; Book uses the verified code. Sample codes from April 2024 are examples, not usable offers. |
| NetAmount | Backend preserves decimal precision and compares the submitted amount with re-verification. Frontend must use the returned NetAmount, not TotalFare/SellingPrice or a rounded display price. |
| RequestedBookingMode | Web example uses 5. ZIP uses 1 with TokenId, TraceId and AgencyId and omits NetAmount. Do not combine the two examples or copy old token/agency values; obtain the account-specific mode from TBO. |
| Book response | Backend parses BookResult. Complete original wrapper is available in tboResponses entry whose method is book (case-insensitive). Do not assume index zero is Book; it can be PreBook. |
| Example lead guest | Web and ZIP samples have null Email/Phoneno; the method table says both are mandatory for each room's lead guest. Our backend requires them. |
| Example PAN | The repeated-S example is a placeholder, not a valid PAN. Use TBO-approved test guest data; an optional PAN may be omitted when supplier rules permit. |
| Example syntax | The pasted PreBook text has a missing comma before ValidationInfo and explanatory prose inside JSON; the Book response sample has an extra closing brace. Do not POST these text blocks verbatim. |

## Frontend changes/checks

1. Reuse live bookingCode and the exact PreBook room netAmount. Show sellingPrice separately; do not add totalTax again or round netAmount to two decimal places.
2. Submit one hotelRoomsDetails element per searched room and place each guest in that room's hotelPassenger array. Preserve searched adult/child occupancy and ages. Exactly one adult lead guest per room needs email and phone. Use documented titles such as Mr/Mrs/Miss/Ms.
3. Apply the returned ValidationInfo for PAN/passport, distinct names, allowed spaces/characters, corporate/GST and arrival/departure requirements. Never copy guest identity data from supplier samples. Do not invent guardianPAN fields; the current backend rejects unknown fields.
4. Use a distinct clientReferenceId for a logical booking; preserve it while checking the outcome of that booking. Never hard-code the sample IP, code, amount, token or agency ID.
5. Keep booking disabled on failed PreBook. A supplier HTTP 200 can contain a business error. A Pending booking needs a booking-detail check; it is not automatically Confirmed. Show revised price/policies for acceptance when required.
6. For TBO support, send the original supplier response body, not the whole application envelope. Use tboResponses.find(x => x.method.toLowerCase() === 'book')?.body for Book; if absent, Book did not produce a reply in that request.

## Remaining backend/certification questions

- Fixed: booking now rejects missing NetAmount instead of falling back to TotalFare. UI must also stop if NetAmount is absent.
- Our child validation accepts ages up to 17, whereas the Book method page says child age <=12. Search occupancy and actual hotel age policies can differ; confirm the account's required handling with TBO before certifying 13–17-year-old cases.
- Our validator treats PaxNameMinLength as a minimum character count, consistent with the validation page. The supplied PreBook sample describes 0 -> one character and 1 -> two characters. These instructions conflict; ask TBO to confirm the interpretation.
- Guardian/corporate PAN allocation and room occupancy binding to the selected offer need further certification checks. Passing serialization/unit tests is not supplier certification.

## Message ready to send to TBO

> We are testing hotel Search/PreBook using username TBOStaticAPITest. A fresh Search succeeds, but PreBook with that Search BookingCode and PaymentMode=Limit returns Status.Code=300, Description="Insufficient Balance." Attached are the actual Search and PreBook request/response files with endpoint URLs, HTTP status and UTC timestamps. No Book request was submitted. Please confirm whether this credential is enabled for transactional hotel certification, enable the appropriate test balance/credit, and confirm the compatible Search/PreBook/Book endpoints and RequestedBookingMode (web sample 5 versus multi-room ZIP sample 1 with token/agency fields).

## Sources checked

- [Book method](https://apidoc.tektravels.com/hotelnew/HotelBook.aspx)
- [Book JSON sample](https://apidoc.tektravels.com/hotelnew/HotelBook_Json.aspx)
- [Official multi-room ZIP](https://apidoc.tektravels.com/Hotelnew/doc/MultipleRoomsBooking/MultipleRooms.zip), Book.json inspected.
- [Booking validations](https://apidoc.tektravels.com/hotelnew/apivalidation.aspx)
- User-provided PreBook example.
