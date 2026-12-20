# Flight backend handoff integration

The active ShowFlight, FlightList and BookFlight pages use the customer-authenticated MVC FlightGateway. The legacy booking template delegates to the active template. No browser call needs a supplier Authenticate preflight. Backend Bearer authorization is independent of the compatibility TokenId placeholders.

## Deployment configuration

- Keep ApiBaseUrl set to the backend Flight base URL. The gateway normalizes its trailing slash.
- Configure the raw FLIGHT_API_BEARER_TOKEN in the IIS/IIS Express server process environment. A private FlightApiBearerToken AppSetting is supported as a fallback. Never put this value into a view, public environment variable, browser storage or source control.
- Configure FLIGHT_API_OWNER_SCOPE (or private FlightApiOwnerScope) to the backend API client's assigned OwnerId/environment namespace. Keep it stable across rotations of the same owner's credential; use a separate scope for a different API owner. The gateway fails closed if the scope is absent, rather than reusing another owner's reference ledger.
- FlightEndUserIp remains a server-side routing-IP setting. Browser IP and supplier-session fields are overwritten/removed; the backend injects its actual supplier session before validation.
- FlightOwnershipPath optionally selects a durable, private directory for customer-reference mappings. The default is App_Data/FlightOwnership. Give the application read/write access. A multi-host deployment must use the same protected, durable shared directory with file-lock/atomic-replace support, or replace this store with a transactional shared database. Do not use ephemeral per-instance disks.
- The ledger partitions by configured backend URL/API-owner scope, existing CompanyId and UserId login session. It stores only searched profiles/indices, operation keys and booking/attempt references; it does not store passenger forms, documents or credentials. Deployments must retain this ledger across releases and back it up with booking records. Historical bookings created before this mapping require a trusted customer-to-booking migration, never ownership inferred from a client-supplied PNR or a shared API OwnerId.

The saved-attempts page reads a customer-scoped server History action over this ledger, so recovery does not depend on the original browser's storage. It then refreshes authoritative DB-backed attempt state.

The proxy enforces customer ownership for traces, selected indices, PNR/BookingId pairs, attempts, detail and downloads. Shared service credentials do not grant one customer access to another customer's records. Customer login expiry requires login again; checkout expiry never deletes held/issued references. Supplier Logout and administrator-restricted balance/search/cancellation operations are not exposed by this customer gateway.

## Checkout and issuance

Checkout preserves the exact searched passenger profile, selected segment groups, latest quoted fare/currency and refreshed ResultIndex. The server rejects changed passenger types/counts against that search. Selection shape chooses one-way, separate return, combined return or BookFlightMultiCity, with mutually exclusive index forms. Special returns retain the supplier index and flag.

Supplier SSR selections retain the complete original objects, including code, currency/price, direction and segment identity. Static supplier Meal/Seat objects without a separate price remain unpriced objects in their original DTO fields; no Price=0 is invented. Conflicting static return options that cannot fit the backend's one shared passenger field are blocked rather than silently dropping a direction.

Meal, baggage and seat controls are rendered per segment, for both directions where applicable. Missing mandatory SSR or changed prices/times without explicit acceptance block continuation; SSR prices are not synthesized as zero. PAN/passport/DOB/GST requirements read the latest quote flags. Booked-passenger PaxId values are used for passport confirmation; no positional PaxId is invented.

An intent UUID is prepared with checkout and persisted in customer-scoped local recovery state. Booking uses UUID:book. Each deliberate non-LCC held-ticket operation uses UUID:ticket:SupplierBookingId. Keys are limited to 100 characters and persisted before mutation. Refreshes, timeouts and page reloads retrieve state rather than replaying Book or Ticket. A trace is bound to one booking intent; another purchase uses a fresh search. A before-identity Rejected fare/time change can be reviewed and corrected using the same intent/key, resetting independent consent flags.

The UI recognizes bookingState, SQL list State/Id/SupplierBookingId/Stage/Leg and camelCase detail state/attemptId/supplierResponse. Book and Ticket records group by supplier booking reference; Ticket records without Leg retain the Book direction. HTTP 202 remains pending; HTTP 207 preserves each partial reference, including onwardBooking/completedLegs/data shapes. Actual passenger ticket numbers come from issued attempt detail.

HTTP 409 with status Blocked and an existingAttempt is recovered using its attemptId through the authenticated Attempt gateway, which enforces customer ownership. Do not query the new request TraceId or issue Book again. Show the existing attempt ID, retrieved state and message. Ticketed details/ticket are shown only after the owned attempt detail contains actual passenger ticket numbers. A verified Held Non-LCC attempt can continue through the deliberate ConfirmTicket flow using its original trace, PNR and BookingId; NeedsReview, Unknown and PendingVerification remain read-only and offer status review rather than another booking.

Held non-LCC reservations expose a deliberate Confirm held tickets action. LCC pending results never trigger a second Ticket operation. After ConfirmTicket, SyncBooking runs for that leg's existing PNR and BookingId. HTTP 202, PendingVerification, or HTTP 502 preserves the reservation and schedules SyncBooking-only rechecks every 10 seconds for up to approximately two minutes; it never repeats BookFlight or ConfirmTicket. Separate return legs keep independent sync state, and only pending legs are synced again. After polling ends, the intent and references remain available for manual status recheck/support. Ticketed is displayed only after booking details verify actual passenger ticket numbers. Elapsed UI time is not converted into booking failure.

Ticket download revalidates owned Ticketed detail, then streams /api/ETicket/eticket?attemptId=... through the same authenticated gateway. The old static/proforma PDF routes are not used as proof of issuance. Plain-text errors are tolerated; correlation IDs and references are shown in support diagnostics without logging credentials, documents or the full passenger form.

## Verification

- node --test tests/flight/booking-contract.test.cjs
- After building the MVC application: powershell -File tests/flight/run-ownership-tests.ps1
- Build the UI project using the installed MSBuild and .NET Framework targeting packs.

Tests use mocked flight responses and isolated synthetic ownership ledgers. No supplier booking or ticketing mutation is issued by the test suite. A configured server credential, logged-in test customer and updated backend are still required for end-to-end supplier verification. The pasted backend handoff is the authority for endpoints and response schemas; Swagger may omit response schemas.
