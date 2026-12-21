# Work Log

## 2026-11-30 - B2C flight results styling

- Updated the B2C flight results page styling for the Book Now fare tooltip and pagination so the active states use the site's navy and amber palette instead of teal.
- Aligned the flight details itinerary modal styling, including its active tab, baggage table header, and grand total.
- Applied the changes to both the legacy and net8 portal copies:
  - `ALNASA.PORTAL/ALNASA.PORTAL.UI/Views/B2CFlight/Results.cshtml`
  - `ALNASA.PORTAL/net8/ALNASA.PORTAL.UI/Views/B2CFlight/Results.cshtml`
  - `ALNASA.PORTAL/ALNASA.PORTAL.UI/Content/app/css/flightExperience.css`
  - `ALNASA.PORTAL/net8/ALNASA.PORTAL.UI/Content/app/css/flightExperience.css`
- Bumped the Results page stylesheet cache version to `20261130_results_controls_1`.

### Validation

- `dotnet build ALNASA.PORTAL/net8/ALNASA.PORTAL.UI/ALNASA.PORTAL.UI.csproj --no-restore` - succeeded with 0 warnings and 0 errors.
- Browser visual verification was not performed in this session.
- No deployment was performed.

## 2026-11-30 - B2C flight booking initialization

- Show the centered booking loader immediately while selected-flight data and supplier services load; reveal the flight summary, passenger form, fare summary, and services only after initialization completes.
- Removed the separate "Loading Baggage & Meal Options" placeholder so it cannot remain visible after an API error.
- Added an inline retry state for initialization failures and disabled booking submission until the page can load its required details.
- Applied the same changes to the legacy and net8 `B2CFlight/Booking.cshtml` views.

### Validation

- `dotnet build ALNASA.PORTAL/net8/ALNASA.PORTAL.UI/ALNASA.PORTAL.UI.csproj --no-restore` - succeeded with 0 warnings and 0 errors.
- Browser visual verification was not performed in this session.
- No deployment was performed.

## 2026-11-30 - B2C flight booking Country/City selectors

- Isolated the passenger Country/City searchable dropdown wrappers from the site's generic `.custom-select` styles.
- Standardized the controls to one full-width field border and a single chevron; kept the grid fields within the passenger card.
- Let an open selector render above neighboring content and flip upward when the viewport has more room above it.
- Applied the same changes to legacy and net8 booking views and checkout stylesheets. B2B files were not changed.

### Validation

- `dotnet build ALNASA.PORTAL/net8/ALNASA.PORTAL.UI/ALNASA.PORTAL.UI.csproj --no-restore` - succeeded with 0 warnings and 0 errors.
- Browser visual verification could not be run because the Windows Computer Use runtime failed to initialize.
- No deployment was performed.

## 2026-11-30 - Center B2C flight booking loader

- Moved the booking loading overlay to the document body so transformed or clipped booking containers cannot offset its fixed positioning.
- Anchored the overlay to the viewport using inset positioning and dynamic viewport height, with the loader card centered in the flex overlay.
- Applied the change to legacy and net8 booking views.

### Validation

- `dotnet build ALNASA.PORTAL/net8/ALNASA.PORTAL.UI/ALNASA.PORTAL.UI.csproj --no-restore` - succeeded with 0 warnings and 0 errors.
- No deployment was performed.

## 2026-12-20 - TBO Hotel API v10 Certification Fixes, Fresh Logs, Deployment & GitHub Push

- **Room Data Mismatch & PreBook Disclosures**:
  - Removed static `HMS.HotelRoomsStatic` (`staticRooms`) cards from `B2CHotel/Details.cshtml` and `HotelDetailsView/HotelDetailsView.cshtml` so rooms render strictly from live TBO Search API responses for the selected `HotelCode`.
  - Added `hotelRatePresentation.js` to `B2CHotel/Details.cshtml` and rendered `MealPlan`, `Inclusion`, `RoomPromotion`, local-currency `Supplements`, and UTC `CancelPolicies`.
  - Added `normalizeIsoDate()` in `B2CHotel/Booking.cshtml` so `DD/MM/YYYY` dates from `ShowHotel.cshtml` normalize before `PreBook` (`PaymentMode: "Limit"`).
- **6-Room Cap & Occupancy Rules (UI + Backend)**:
  - Enforced 1–6 rooms (`PaxRooms`), 1–8 adults, 0–4 children, and 0–17 child ages consistently across `HotelSearchValidation.cs`, `HotelBookRequest.cs`, `hotelValidation.js`, `ShowHotel.cshtml`, `Search.cshtml`, `Results.cshtml`, `SearchHotelDetails.cshtml`, `Booking.cshtml`, and `HotelBooking/Index.cshtml`.
  - Restricted guest title dropdowns strictly to `Mr`, `Ms`, `Mrs` (removed `Master`/`Miss`).
  - Set `MaxDegreeOfParallelism = 4` (100-hotel batches) in `HotelSearchService.cs` and dynamic `ResponseTime = TboSearchRequest.ResponseTimeFor(1)` in `HotelAvailabilityService.cs`.
- **Hold Button, Loaders & Cancellation Support**:
  - Fixed `#holdButton` gating in `B2CHotel/Booking.cshtml` using `HotelRatePresentation.holdAvailable(rate)` so refundable rates with a valid future UTC Last Cancellation Date remain enabled even when optional `LastVoucherDate` is absent.
  - Added full-screen `#loadingOverlay`, `setButtonBusy()` inline spinners, and highlighted amber-gold `#holdButton` styling on `HotelBooking/Index.cshtml` and `HotelDetailsView/HotelDetailsView.cshtml`.
  - Added manual cancellation support notice (`ops@tbo.com`) in `B2CHotel/Booking.cshtml`.
  - Synced all UI updates to both `ALNASA.PORTAL/ALNASA.PORTAL.UI` and `ALNASA.PORTAL/net8/ALNASA.PORTAL.UI`.
- **Fresh TBO Certification Logs (`outputs/TBO-Fresh-Logs-20261220.zip`)**:
  - Created `HotelFlight/scripts/New-TboFreshCertificationRun20261220.ps1` and generated fresh `2026-12-20` logs: Domestic Cases 01–04 Confirmed (`BookingId: 2247908–2247911`) + International Cases 05–08 fresh `Search` & `PreBook (Limit)` logs (International `Book` returned `ErrorCode 3` on staging PAN check; whitelisted staging test PAN requested from TBO).
- **Deployment & Git**:
  - Published `ALNASA.PORTAL.UI` + `WebApi` in `Release` mode and deployed `release-20261220-140826` (26 SHA256-verified files) to `https://flight.rstpms.com` (`appsettings.Production.json` and `Web.config` preserved; backup retained at `flight.rstpms.com/deploy-backups/release-20261220-140826`; health check passed HTTP 200).
  - Committed and pushed all frontend and backend code to `https://github.com/ravikhare1996/bookingengine.git` (`main`).

### Validation

- `dotnet build HotelFlight/WebApi/WebApi.csproj -c Release --no-restore` - succeeded with 0 warnings and 0 errors.
- Backend check suites (`HotelSearch.Checks`, `HotelPreBook.Checks`, `HotelBooking.Checks`, `HotelInvoice.Checks`, `HotelReports.Checks`) - all 5 passed.
- Portal Node test suites (`hotelTboChecklist`, `hotelBookingFlow`, `hotelBookingContract`, `hotelDates`, `hotelInvoice`, `hotelMenuDependency`, `hotelReports`, `hotelValidation`, `hotelExplorer`) - 101 / 101 passed.
