# Flight backend changes and database activation

Implemented against the current local source on 22 October 2026. Existing search and booking route names are retained; `BookFlightMultiCity` is an additional alias for the selected-result booking flow. No production supplier booking or database migration was executed by this change.

## Database scripts to run

Run these against the database configured by `ConnectionStrings:ConnStr`, in order:

1. `WebApi/Database/FlightBookingStageLogs.sql` — existing stage log schema, now with unresolved merge markers removed.
2. `WebApi/Database/FlightProductionWorkflow.sql` — additive profile, token, search-session, protected attempt, event and API-client tables; adds nullable supplier profile/environment/owner columns to existing FlightBookings. Existing booking, passenger and segment tables must already exist. Historical rows are not automatically assigned to an owner/environment.
3. `WebApi/Database/FlightProfileSetup.sql` — fill the TBO-provided values and run once for Test and once for Live. Test and Live are the two supplier environments; Live means production. This replaces the whole endpoint profile so old explicit URLs cannot silently override a new base URL. Do not change profile credentials while held/uncertain bookings need their original profile.

After setup, `WebApi/Database/FlightWorkflowVerify.sql` performs read-only schema checks and lists configured environments and unresolved attempt states without revealing protected credentials.

Both profiles initially remain disabled and incomplete. Live URLs are deliberately blank until supplied by TBO. The runtime validates the environment and approved supplier host, and requires HTTPS for Live. Logout and GetAgencyBalance default to the shared authentication service directory, not the flight booking service directory.

The optional credential-provisioning block in FlightProductionWorkflow.sql creates a random administrator **server** bearer credential and stores only its SHA-256 hash. Run it deliberately, retain the returned value securely, and use a distinct stable OwnerId for every application access boundary. Do not put administrator credentials in public clients. This repository did not contain an application login scheme for flights, so flight endpoints now explicitly require this revocable backend credential. A shared OwnerId represents a shared access boundary; separate end-user isolation requires separate credentials/owners or an authenticated server integration that maps the same boundary. Legacy unowned bookings are denied until an audited ownership import is performed; never infer ownership from a caller-provided PNR.

## Server configuration

Set these server configuration keys (environment-variable form uses double underscores):

```text
Tbo__Flight__Environment=Test
Tbo__Flight__SearchSessionMinutes=15
Tbo__Flight__TokenTimeZone=India Standard Time
Tbo__Flight__DataProtectionKeyPath=<persistent restricted key-ring directory>
```

All application instances that use the same database must share the persistent Data Protection key ring and application identity. Back up the keys and restrict directory access: encrypted passwords, tokens and recovery payloads cannot be recovered without them. Do not use ephemeral keys in deployment. Default ASP.NET key persistence can support a single server, but explicitly provision the persistent/shared directory before deploying multiple instances.

For database-owned encrypted passwords, call `PUT /api/FlightOperations/profile/{id}/credentials` with an administrator bearer credential:

```json
{
  "UserName": "<TBO username>",
  "Password": "<TBO password>",
  "ClientId": "<TBO client id>",
  "EndUserIp": "<whitelisted server IP>"
}
```

This encrypts the password into PasswordProtected in the database. As an alternative bootstrap, the DB profile's PasswordSecretName can reference `Tbo:FlightSecrets:TestPassword` / `Tbo:FlightSecrets:LivePassword` in server secret configuration. No supplier passwords are added to checked-in configuration or SQL. The credential endpoint is administration, not supplier authentication; supplier Authenticate still runs against TBO using the selected DB profile.

## Corrected behavior

| Previous gap | Implemented behavior |
| --- | --- |
| Repeated flight authentication | Durable per-profile/version daily token cache, protected storage and cross-process SQL application lock. Supplier error 6 invalidates cached authentication; no blind Book/Ticket replay. |
| Mixed Test/Live method URLs | Complete DB profile resolution with URL/environment validation. Searches, attempts, lookups and legacy booking projections are profile and owner scoped. |
| Frontend-supplied supplier token | Backend injects the real token, agency/member identifiers and configured egress IP before model binding. Compatibility token fields are opaque placeholders, not TBO tokens. |
| Unbound TraceId/ResultIndex | Owned DB search session with expiry and allowed result-index membership. Expired search blocks new booking; owned booking lookup continues independently of checkout expiry. |
| FareQuote updates a ResultIndex | Valid returned indexes are registered in the owned session, and booking uses the refreshed supplier index while retaining the itinerary identity. FareRule is verified and retained before a new supplier mutation. |
| Passenger counts and direct LCC confirmation | Passenger type/count must match the quoted itinerary. Direct LCC confirmation maps server-quoted fares and checks price/time change consent before Ticket. Non-India journeys use international document validation even when both airports are in the same foreign country. |
| Duplicate requests | Atomic SQL attempt reservation with unique itinerary/owner/profile/stage identity. Optional Idempotency-Key is also constrained per stage/leg. A fresh TraceId or price-consent flag cannot create a duplicate itinerary booking. Unknown attempts stay blocked. Completed mutation results can be replayed without contacting Book/Ticket again. |
| Duplicate DB check fails open | Repository duplicate check now fails closed and checks five days, consistent with the public FAQ. Existing booking projections are scoped and repeat saves are idempotent under SQL locks. |
| Held lookup incorrectly ticketed | Ticket state requires actual per-passenger ticket evidence and successful supplier status. Missing tickets, in-progress and failed status do not become Ticketed. No fabricated ticket numbers or issue dates are introduced by SyncBooking. |
| Non-LCC confirmation uses caller context | Held PNR is looked up before Ticket; airline type and actual PaxIds come from the booking. International passport array uses booked passenger IDs rather than passenger list positions. Ticket acceptance is reported as PendingVerification. |
| Domestic return partial failure | Completed onward details survive return auth failure and later exceptions. Per-leg attempts remain durable. Saved successful results are eligible for replay; unknown supplier outcomes are reconciled rather than resubmitted. |
| Combined international return | Single ResultIndex return is routed through the generic selected-itinerary booking flow. Separate domestic results retain onward/return operations; special-return handling is retained. |
| Multicity booking | Selected combined itinerary goes through the same fare/passenger/book/ticket rules and preserves all supplier segments. No arbitrary conversion to independent one-way PNRs. Supplier support remains itinerary/product dependent. |
| SSR trust and leg mixing | Selected SSR is rechecked against the current supplier response, including supplied prices; selections belonging to the other return direction are removed from that leg's payload. Mandatory selection validation runs again after filtering. |
| Timeout or DB save failure | Attempt is persisted before mutation, with protected request and supplier result. Background worker only calls GetBookingDetails; it verifies expected itinerary and booking identity before associating a PNR, repairs legacy booking projections, and escalates unresolved cases to NeedsReview. |
| Logs lost or sensitive raw request logged | Durable workflow events include owner/profile/journey, correlation, operation and attempt ID. Existing detailed stage logs remain. Request logs redact tokens, passwords and traveller identifiers; recovery payloads are protected separately. |
| Sample PDFs exposed as real tickets | E-ticket route now requires an owned, verified Ticketed attempt and generates a PDF from actual passenger ticket numbers and itinerary. Legacy static invoice sample returns 410; owned proforma download remains available. |

Daily token cutoff is configurable through TokenTimeZone. Public TBO FAQ describes midnight-to-midnight daily validity but does not explicitly define the timezone; IST is the initial deployment assumption and should be confirmed with TBO. Fifteen-minute search expiry is application policy, not a supplier guarantee. FareQuote still runs before booking. Non-LCC Book creates a held PNR; ConfirmTicket remains the deliberate issuance operation. No payment is automatically captured or refunded by these changes.

## Operational lookup and logs

- `GET /api/FlightOperations/attempts?traceId=...`: current owner's attempts and per-leg state, PNR, supplier booking reference and ticket deadline.
- `GET /api/FlightOperations/attempts/{id}`: owned attempt and its latest supplier booking details, including itinerary, passengers and tickets when available.
- `POST /api/Flight/SyncBooking`: owned booking refresh and projection repair.
- `GET /api/ETicket/eticket?attemptId=...`: verified issued-ticket PDF for the current owner, with every passenger and itinerary segment.
- SQL diagnostic queries are included at the end of FlightProductionWorkflow.sql. Prefer attempt/event IDs and correlation IDs over raw payloads when investigating incidents.

The recovery worker leases work across instances, never resends a supplier mutation, and moves repeatedly unresolved outcomes to NeedsReview. A no-result lookup is not treated as proof that no booking exists. Review with TBO before authorizing any replacement booking. Cancellation/amendment legacy routes are authenticated and owner checked; cancellation-status access is administrator-only because the existing route does not maintain a durable change-request ownership map. SearchTickets is administrator-only and scoped to its credential owner/profile. Existing proforma download remains a proforma, not evidence of issuance.

## Validation

Focused checks are in `tests/FlightWorkflow.Checks`. They exercise environment URL validation, log redaction, held/in-progress/partial ticket state, projection status, owner/environment and itinerary idempotency identity, nested supplier response parsing, combined itinerary preservation and unauthenticated request rejection without supplier or database access.

Workspace results: backend build succeeded with 0 errors and 341 existing-project warnings; focused check project built with 0 warnings/errors; all 40 focused checks passed. Changed tracked source passed `git diff --check`. The local NuGet user configuration was inaccessible, so the check project was compiled using the already-restored assets from the existing HotelBooking.Checks project and the freshly built backend; no additional package dependency was introduced.

SQL locking/concurrency, migration execution, real account authentication and live domestic/international journey certification require running against the deployed SQL Server and the TBO-authorized environment. These were not executed here; no claim of live certification is made. Payment settlement behavior is outside this repository change.

Official references: https://apidoc.tektravels.com/flight/FAQAuthenticate.aspx , https://apidoc.tektravels.com/flight/Pathway.aspx , https://apidoc.tektravels.com/flight/FAQFareQuote.aspx , https://apidoc.tektravels.com/flight/FAQBook.aspx , https://apidoc.tektravels.com/flight/Ticket.aspx .
