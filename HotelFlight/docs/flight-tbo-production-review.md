# TBO flight production review

Reviewed: 22 October 2026. Scope: current local source and public TBO flight documentation. No supplier booking, database migration, credential validation, or production request was performed. Existing working-tree changes were preserved. This is a source review and implementation specification, not live certification.

## Findings and required corrections

| Priority | Evidence | Gap and correction |
| --- | --- | --- |
| P0 | `TBOFlight/FlightSearchTbo.cs`, `AuthenticateAsync` / `GetTokenAsync`; `FlightController.Supplier.cs` | Each authentication call can create another supplier token. Flight has no shared daily token provider in this path. Introduce a durable token provider keyed by supplier, environment and credential identity, with distributed single-flight locking. Never create a token per customer/search. The hotel `TokenManager` is separate and is not wired into this flight path. |
| P0 | `WebApi/Program.cs:29-33`; `TboFlightOptions.cs`; `FlightSearchTbo.cs:Endpoint` | Flight credentials and endpoint options are bound from configuration, not a database-backed Test/Live profile. Explicit method URLs override BaseUrl, so changing BaseUrl alone can leave methods on the previous environment. Resolve one complete, validated profile per operation; pin it to sessions and bookings. |
| P0 | `FlightController.cs`; `FlightController.Supplier.cs`; `Program.cs` | No controller authorization or application authentication registration was found in the inspected flight path. Authenticate returns the supplier auth object, and Logout accepts caller-supplied token/agency/member IDs. Protect these with application authentication and roles; enforce booking ownership. Customer logout must not invalidate the shared agency token. External gateway controls, if any, were not verified. |
| P0 | `FlightSearchValidator.cs`; `FlightController.Search.cs`; `FlightController.Booking.cs` | Caller supplies TokenId, TraceId and ResultIndex; no owned, expiring server-side search-session binding was found in these paths. Store the identity together with user/tenant, environment, credential version, journey, itinerary and expiry. Resolve supplier token on the server. Reject cross-user, expired and cross-environment selections. |
| P0 | `BookingRepository.cs:132-195` | Duplicate detection uses a 24-hour window and catches DB errors before returning null, allowing callers to proceed as though no duplicate exists. Public FAQ states a five-day duplicate restriction. Confirm applicability with TBO; implement the agreed policy, fail closed before a supplier mutation if deduplication storage is unavailable, and add atomic idempotency reservation. A SELECT alone cannot prevent simultaneous requests. |
| P0 | `FlightController.Management.cs`, `SyncBooking` mapping | `TicketStatus = 1` is assigned whenever booking-details retrieval succeeds; missing ticket numbers become `PENDING`. A successful lookup does not prove ticket issuance. Derive Held/InProgress/Ticketed/Failed from supplier booking and ticket status and actual passenger ticket evidence. Preserve unknown status instead of manufacturing success. |
| P0 | `FlightController.BookingRoundTrip.cs:298-310,366,392-421` | Several partial-success cases exist, but return token failure gives plain Unauthorized after onward succeeds; outer exceptions also lose structured onward state. DB save exceptions are logged and flow continues. Persist an order and leg attempt before supplier calls; retain onward identifiers on every later failure and queue reconciliation for unknown or unsaved outcomes. |
| P1 | `FlightController.Ticket.cs:144,232-237`; `FlightController.Management.cs` | Timeout responses tell the caller to check booking details, and SyncBooking exists. Add durable scheduled reconciliation so recovery does not depend on the browser. Never blindly retry Book/Ticket after timeout, disconnect or unknown result. |
| P1 | `FlightController.Booking.cs`; `FlightController.BookingRoundTrip.cs` | LCC goes to Ticket; non-LCC goes to Book. The round-trip endpoint's final success message can therefore mean held PNRs rather than issued tickets. Expose order status and each leg's Held/Ticketed state; complete non-LCC Ticket separately before showing an issued-ticket confirmation. Track LastTicketDate. |
| P1 | `FlightSearchValidator.cs`; `FlightController.BookingRules.cs`; booking endpoints | Multicity search validation exists, but a dedicated end-to-end multicity booking guarantee is not established by this review. Support booking the supplier-selected result containing all its segments through the generic flow; do not split it arbitrarily into independent one-way bookings. Verify segment/SSR/passenger mapping and supplier-supported routes using contract fixtures. |

## Three separate session lifetimes

1. **Agency token:** TBO FAQ describes one daily token valid from 00:00:00 through 23:59:59, reused for all transactions and servers. This is a calendar-day window, not 24 hours from login. The FAQ does not explicitly state the timezone: confirm the supplier cutoff before making IST a contractual assumption. Persist expiry and credential version; refresh under a distributed lock on expiry or confirmed invalidation. Do not automatically replay a mutation after authentication failure without resolving whether it was accepted.
2. **Customer login:** application authentication and idle timeout are your own security policy, independent of TBO authentication. Customer logout ends only that customer's application session.
3. **Search/checkout:** recommend an initial 15-minute application expiry, configurable and displayed to the user. This is a proposed UX policy, not a documented TBO TraceId validity guarantee. Check supplier validity, reprice before mutation, and request fresh search when selection is rejected. An unexpired local session never guarantees fare or inventory.

## Environment and database design

Test and Live are the two supplier environments. Live and Production normally mean the same environment; staging can be a separate application deployment using Test.

Use `SupplierProfiles`: Supplier, Environment, ClientId, UserName, encrypted Password or secret reference, EndUserIp, FlightBaseUrl, AuthenticateUrl, LogoutUrl, BalanceUrl, explicit exceptions, CredentialVersion, IsEnabled. Enforce a unique supplier/environment identity. Restrict editing to admins and audit changes. Validate all method URLs belong to the chosen approved environment; do not accept arbitrary client-provided URLs.

Use `SupplierTokens`: ProfileId, CredentialVersion, protected TokenId, AgencyId, MemberId, IssuedAtUtc, ExpiresAtUtc, InvalidatedAtUtc, concurrency version. Use a distributed lock or SQL application lock when refreshing. Never put secret values in logs or return the agency token to normal customers.

Use `FlightSearchSessions`: opaque SessionId, OwnerId/TenantId, ProfileId/Version, TraceId, journey type, passenger counts, stored results/selection references, CreatedAtUtc and ExpiresAtUtc. Do not move an existing search or booking to a different environment when the active profile changes.

Use `FlightOrders` and `FlightOrderLegs`: owner, environment/profile, idempotency key and payload hash, attempt state, result index, TraceId, PNR, supplier BookingId, booking/ticket status, LastTicketDate, fare/currency, per-passenger tickets, segment and SSR details, payment reference and reconciliation state. Keep a durable event history. Enforce idempotency per tenant/environment; reject reuse with a different payload. Link domestic outbound and inbound under one customer order even when supplier PNRs differ.

The authoritative Live URLs must come from TBO onboarding/certification for this account. Public sample Test URLs and commented legacy Live URLs are insufficient evidence to switch production. Store both profiles so routine switching never requires source edits. Confirm HTTPS support, whitelisted egress IP, account enablement and balances for the selected profile.

## Journey handling and customer booking details

| Journey | Booking approach |
| --- | --- |
| Domestic/international one-way | Use selected supplier result; FareRule, FareQuote, applicable SSR, then LCC Ticket or non-LCC Book followed by Ticket. |
| Domestic return with separate results | Price and process each selected result; retain both leg states and PNRs under one order. Recover only the failed/unknown leg. |
| International return with combined result | Process the combined result as one itinerary including all returned segments. Do not force two result indexes. |
| Special return | Keep supplier-prescribed combined index and source restrictions; existing special-return branch needs fixture coverage. |
| Domestic/international multicity | Preserve the supplier result grouping and all segments; verify supplier support and per-segment SSRs. Journey label alone must not determine PNR count. |

TBO's return FAQ contains broad wording and a non-LCC exception. Route by actual supplier result shape and confirmed product behavior, not solely by domestic/international labels.

Yes, booking details and ticket artifacts are required product features. Existing lookup, sync, invoice and e-ticket controllers are a starting point. Show order reference, environment internally, every PNR, supplier booking reference, segment times/airports, passenger and ticket numbers, fare/currency, SSR confirmations, baggage, fare/cancellation rules, payment status, booking status and ticketing deadline. A held PNR must display as held. Issue/download the ticket only after ticketing is verified. Preserve traveller documents securely and restrict access by ownership.

## Validation before declaring production ready

Use supplier mocks/fixtures first: domestic and international one-way/return/multicity; LCC/non-LCC/mixed return; combined international return; required passport/PAN/GST/SSR; price/time change consent; daily token rollover; concurrent refresh; app restart; expired and cross-user sessions; wrong environment; duplicate concurrent submission; timeout after supplier acceptance; ticket in progress; held lookup without ticket; DB outage before mutation; supplier success followed by DB failure; partial return success and recovery. Validate payment capture/refund and reconciliation against the actual payment integration, which was outside this source review.

Production changes should proceed in order: ownership/authentication and durable attempt/idempotency storage; profile/token/session providers; correct status mapping and recovery; journey fixtures and booking-detail UI. No runtime code was changed during this review and no automated test result is claimed.

## Official sources

- https://apidoc.tektravels.com/flight/FAQAuthenticate.aspx — daily token reuse and expiry.
- https://apidoc.tektravels.com/flight/Pathway.aspx — LCC/non-LCC workflow and timeout lookup.
- https://apidoc.tektravels.com/flight/FAQFareQuote.aspx — repricing and mandatory requirements.
- https://apidoc.tektravels.com/flight/FAQBook.aspx — hold and last ticket date.
- https://apidoc.tektravels.com/flight/ — Flight FAQ linked from navigation: ticket states, return result grouping, five-day duplicates and multicity.
