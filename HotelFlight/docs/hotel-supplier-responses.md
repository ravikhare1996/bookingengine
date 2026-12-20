# Original TBO responses in the Network tab

Hotel JSON endpoints retain their existing application fields and add `tboResponses`. This includes successful replies, supplier business failures, HTTP failures, and replies that the application's typed models cannot parse. The response is captured before model deserialization and validation, so original wrappers, property casing, unknown fields, arrays, nulls and decimal values survive.

Example: `POST /api/hotels/prebook` may return HTTP 502 with the application's existing error fields plus:

```json
{
  "errorCode": "HOTEL_SUPPLIER_INSUFFICIENT_BALANCE",
  "stage": "PreBook",
  "supplierStatus": 300,
  "supplierHttpStatus": 200,
  "tboResponses": [
    {
      "method": "PreBook",
      "httpStatus": 200,
      "contentType": "application/json",
      "body": {
        "Status": {
          "Code": 300,
          "Description": "Insufficient Balance."
        }
      },
      "rawBody": null
    }
  ]
}
```

This is an illustrative envelope; `body` is the actual TBO reply, not a reconstructed DTO or a documentation sample. JSON whitespace/escaping can change during transport serialization. If TBO returns non-JSON content, `body` is null and `rawBody` contains the original text. Render raw text as text, never HTML.

| Backend route | Actual supplier response(s) available |
|---|---|
| `POST /api/hotels/search` | Each TBO Search batch that received a response |
| `POST /api/hotels/{hotelCode}/details` | Search response used for availability; static hotel details still come from the database |
| `POST /api/hotels/prebook` | PreBook |
| `POST /api/hotels/book` | PreBook, then Book if verification and validation allowed booking |
| `POST /api/hotels/booking-detail` | Getbookingdetail, including original wrapper and guest/room fields |
| `POST /api/hotels/generate-voucher` | GenerateVoucher, including Pending and supplier errors |
| `POST /api/hotels/cancel` | SendChangeRequest, including HotelChangeRequestResult |
| `POST /api/hotels/cancel/status` | GetChangeRequestStatus |
| `POST /api/hotel/pre-book-validate` | PreBook if invoked |
| `/api/Tbo/*` supplier endpoints | Actual country/city/code/search/balance/authentication replies received during the request |
| `/api/admin/master-sync/*` | Supplier replies received during the synchronous sync request |

The existing singular aliases receive the same response additions. Swagger operation descriptions explain this contract.

## UI integration

1. Keep reading the existing UI fields. For diagnostics inspect `tboResponses[i].body` in DevTools Network. TBO names are case-sensitive (`Status`, `Description`, `BookResult` etc.), unlike the existing application camelCase fields.
2. Inspect every entry: a Book request can fail at PreBook, in which case there is no Book reply. Parallel search entries are ordered by completion, not by input batch order.
3. `httpStatus` is the upstream transport status. TBO can return HTTP 200 with a failure inside `Status` or `Error`. Continue to respect the backend error status, price validation, guest validation, and supplier business status.
4. `tboResponses: []` means this request received no TBO response. This happens with local validation, database-only endpoints, cached search/booking data, and connection errors/timeouts before a response was received. Previous supplier responses are not cached or invented for these requests.
5. Endpoints previously returning a bare array/string now use `{ "data": <previous value>, "tboResponses": [...] }`. Existing object responses retain their fields. Binary/file downloads remain unchanged.
6. If internal response parsing/persistence fails after TBO replied, HTTP 500 includes the supplier response. For a booking/cancellation/voucher, inspect booking status before retrying; a backend failure is not proof the supplier action failed.

Supplier capture contains response bodies and content type only. Request payloads, Basic authentication headers, configured credentials, supplier URLs and request query strings are not added. Bodies are request-local and are not written to logs or a shared diagnostic cache.

## Documentation checked

- [Search](https://apidoc.tektravels.com/hotelnew/HotelSearch.aspx)
- [PreBook](https://apidoc.tektravels.com/hotelnew/HotelPreBook.aspx)
- [Book](https://apidoc.tektravels.com/hotelnew/HotelBook.aspx)
- [Booking detail](https://apidoc.tektravels.com/hotelnew/HotelGetbookingdetail.aspx)
- [Generate voucher](https://apidoc.tektravels.com/hotelnew/HotelGenerateVoucher.aspx)
- [Send change request](https://apidoc.tektravels.com/hotelnew/HotelSendChange.aspx)
- [Change request status](https://apidoc.tektravels.com/hotelnew/HotelGetChangeRequestStatus.aspx)

Verification uses fake supplier replies for booking/cancellation/voucher cases so it creates no reservations or cancellations. Test-account balance remains an external blocker to successful live PreBook/Book.
