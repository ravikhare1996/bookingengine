# Local portal flight authorization repair

Investigated the portal request `/FlightGateway/Call/GetFlightFromCities?term=d` on 23 October 2026.

The exact 503 was emitted by `ALNASA.PORTAL.UI/Controllers/FlightGatewayController.cs` before it contacted the flight backend. Its required server settings were absent:

- `FlightApiBearerToken` / optional environment override `FLIGHT_API_BEARER_TOKEN`.
- `FlightApiOwnerScope` / optional environment override `FLIGHT_API_OWNER_SCOPE`.

The configured backend connection successfully accessed RAVI123 and could SELECT dbo.FlightApiClients. An existing active non-admin portal-flight owner record was present, but its token hash cannot recover its raw credential. A new non-admin credential was provisioned for the same owner; existing credentials were retained.

Portal configuration now links `App_Data/FlightGateway.secrets.config` through the Web.config appSettings `file` attribute. The external file contains the server credential and owner scope, is under the protected App_Data directory, and is excluded by the portal repository's .gitignore. The credential was not printed or added to browser code. Effective .NET configuration loading confirmed both settings were available.

The configured backend URL was `http://localhost:5248/api/Flight/`, but the service was not reachable. Local startup exposed an Event Log permission failure and an ephemeral Data Protection key fallback. The ignored backend local configuration now uses a persistent local key directory and disables only the local Windows Event Log logging provider; Console and database logging remain enabled. Encryption key files are excluded from Git. The local backend was started in the background on port 5248.

RAVI123 had zero supplier profile rows. A Test profile was initialized from the existing server configuration with a password secret reference, not a plaintext password in OptionsJson. Live was created disabled with no guessed production endpoints. The Test URL validator was corrected to accept the configured sharedapi/apitest hosts as well as the older api.tektravels.com Test host; Test hosts remain prohibited for Live. Initializer options are restricted to supplier transport properties so unrelated credential fields cannot be copied into OptionsJson. A DB check found zero raw password/secret/token fields in OptionsJson after setup.

The local backend was restarted under the normal user context after a restricted-context supplier HTTP security-package failure. Read-only verification using the actual portal server credential then returned:

- Airport lookup: HTTP 200.
- Supplier session initialization: HTTP 200.
- Active persisted supplier tokens: 1.
- Backend build: 0 errors.
- Focused workflow checks: 42 passed, including the current Test-host validation checks.

No Book, Ticket, cancellation or Live supplier operation was called. The existing authenticated browser gateway request must be retried after reloading/signing in because updating Web.config can recycle portal session state.

Repair helpers:

- `scripts/Repair-FlightPortalAuthorization.ps1 -Apply`: scoped local portal credential/configuration repair; retains existing credential records and never prints the raw credential.
- `scripts/Initialize-FlightTestProfile.ps1 -Apply`: creates missing profiles from existing local Test settings; does not overwrite existing profiles or enable Live.
- `scripts/Start-FlightBackendLocal.ps1`: configures local persistence/logging and starts the built backend hidden when it is not already listening.

These helpers target this local workspace/database setup. They do not provision another server or deployment automatically. Keep the portal secret file and backend encryption keys private and persistent.
