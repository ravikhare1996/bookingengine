# Search timeout and original supplier response

The reported 504 with `The operation was canceled.` came from the search transport's cancellation handling. Search previously shared the 60-second standard-operation deadline; the portal's upstream HTTP client allowed 90 seconds.

Search now has `SearchTimeoutSeconds` (default 180, bounded to 1–180 seconds), independent of FareQuote/authentication and booking timeouts. Missing DB JSON properties automatically receive this default, so existing profiles require no migration. New profile setup scripts include the option. Portal searches use a dedicated 270-second client. Later booking repairs added bounded per-operation gateway deadlines and a 1260-second ASP.NET ceiling to accommodate return booking calls; see `flight-booking-repair.md`. Existing supplier mutation transport deadlines are unchanged.

Browser `TokenId: null` is supported. The gateway removes client credentials; `FlightWorkflowFilter` obtains the server-managed supplier session and injects its token before model binding. The transport now also refuses to send a search with a blank token. No supplier token needs to be exposed to frontend code.

The current frontend response contract is retained. `supplierResponse` contains the original supplier JSON object, including unknown fields, nested results, original field casing, error code/message and TraceId. The portal parses dates as strings to avoid changing supplier date representations. JSON whitespace is not guaranteed, and supplier credentials remain masked. A transport timeout before receiving a body has no supplier JSON to return: the API explicitly returns `status: Timeout`, `category: SupplierSearchTimeout`, `supplierResponse: null`, and no supplier HTTP status. This is not presented as a TBO business error.

Validation: backend and portal builds passed; 51 offline workflow checks passed, including the separate search deadline, rejection of missing server authentication, token forwarding for all three journey types, and original JSON preservation with unknown supplier fields. The exact reported DEL–BOM request (2026-12-23, Economy cabin class 2, browser TokenId null, PageSize 1000) returned HTTP 200 in 58.8 seconds, success true, supplier ErrorCode 0, original supplierResponse present, and 51 results against TBO Test. This used an isolated temporary backend on port 5259, stopped afterward. Authenticated browser-to-portal testing was not performed; no login or CSRF controls were bypassed.

For the local Visual Studio backend, stop and start debugging to load the changed assemblies. No second backend is left running on port 5248 by this repair. Portal application recycling may require fresh login and page reload.

Supplier reference: https://apidoc.tektravels.com/flight/Search_jason.aspx
