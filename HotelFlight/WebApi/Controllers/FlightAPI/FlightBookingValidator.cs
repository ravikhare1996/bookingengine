using FlightObject;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;

namespace WebApi.Controllers.FlightAPI
{
    /// Validates TBO flight booking rules before Book/Ticket calls.
    public static class FlightBookingValidator
    {
        public enum ValidationStage
        {
            Book,
            Ticket
        }

        private static void ValidateGst(string? number, string? company, string? email,
            string? address, string? phone, string prefix, List<string> errors)
        {
            var values = new[] { number, company, email, address, phone };
            if (values.All(string.IsNullOrWhiteSpace)) return;
            if (values.Any(string.IsNullOrWhiteSpace))
                errors.Add($"{prefix}: Supply Number, Company Name, Email, Address and Phone together, or omit all optional GST fields.");
            if (!string.IsNullOrWhiteSpace(number) && !IsValidGstin(number))
                errors.Add($"{prefix}: GSTNumber format or checksum is invalid. Enter the company's actual GSTIN; do not use sample details.");
        }

        // Structural validation only; this does not verify registration with GSTN.
        private static bool IsValidGstin(string number)
        {
            if (!Regex.IsMatch(number, @"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]$"))
                return false;
            const string alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            var sum = 0;
            var factor = 2;
            for (var i = 13; i >= 0; i--)
            {
                var product = alphabet.IndexOf(number[i]) * factor;
                sum += product / 36 + product % 36;
                factor = factor == 2 ? 1 : 2;
            }
            return number[14] == alphabet[(36 - sum % 36) % 36];
        }

        private static readonly Regex PanFormatRegex = new Regex(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$", RegexOptions.Compiled);

        /// Validates passenger, document, fare and SSR requirements for one
        /// Book or Ticket request.
        public static List<string> ValidateRequest(
            FlightBookRequest request,
            CommonTbo.generaltbo.FareQuoteResponse? fareQuoteResponse,
            ValidationStage? stage = null)
        {
            var effectiveStage = stage ?? (request != null && request.IsLCC
                ? ValidationStage.Ticket
                : ValidationStage.Book);
            var errors = new List<string>();

            if (request == null)
            {
                errors.Add("Request body is missing.");
                return errors;
            }

            if (request.Passengers == null || !request.Passengers.Any())
            {
                errors.Add("At least one passenger is required.");
                return errors;
            }

            var quotedCounts = fareQuoteResponse?.Results?.FareBreakdown;
            if (quotedCounts != null && quotedCounts.Count > 0)
            {
                foreach (var paxType in new[] { 1, 2, 3 })
                {
                    var actual = request.Passengers.Count(p => p != null && p.PaxType == paxType);
                    var expected = quotedCounts.Where(f => f.PassengerType == paxType).Sum(f => f.PassengerCount);
                    if (actual != expected)
                        errors.Add($"Passenger count for PaxType {paxType} does not match the searched/quoted itinerary ({actual} supplied, {expected} quoted). Run a fresh search for the correct passengers.");
                }
            }

            if (request.Passengers.Count > 9)
            {
                errors.Add("Total passenger count cannot exceed 9.");
            }

            var leadPaxCount = request.Passengers.Count(passenger => passenger?.IsLeadPax == true);
            if (leadPaxCount != 1)
                errors.Add("Exactly one passenger must have LeadPax=true.");

            if (request.GST is { } gstDetails)
                ValidateGst(gstDetails.GSTNumber, gstDetails.GSTCompanyName,
                    gstDetails.GSTCompanyEmail ?? gstDetails.GSTCompanyContactEmail,
                    gstDetails.GSTCompanyAddress, gstDetails.GSTCompanyContactNumber, "GST", errors);
            foreach (var passenger in request.Passengers.Where(p => p != null))
                ValidateGst(passenger.GSTNumber, passenger.GSTCompanyName, passenger.GSTCompanyEmail,
                    passenger.GSTCompanyAddress, passenger.GSTCompanyContactNumber, "Passenger GST", errors);

            var fareQuoteToken = fareQuoteResponse == null
                ? null
                : JToken.FromObject(fareQuoteResponse);

            bool isPanReqBook = ReadFlag(fareQuoteToken, "IsPanRequiredAtBook");
            bool isPanReqTicket = ReadFlag(fareQuoteToken, "IsPanRequiredAtTicket");
            bool isPassportReqBook = ReadFlag(fareQuoteToken, "IsPassportRequiredAtBook");
            bool isPassportReqTicket = ReadFlag(fareQuoteToken, "IsPassportRequiredAtTicket");
            bool isPassportFullDetailReq = ReadFlag(fareQuoteToken, "IsPassportFullDetailRequiredAtBook");
            bool isGstMandatory = ReadFlag(fareQuoteToken, "IsGSTMandatory");
            bool isSeatMandatory = ReadFlag(fareQuoteToken, "IsSeatMandatory");
            bool isMealMandatory = ReadFlag(fareQuoteToken, "IsMealMandatory");

            bool panMandatory = effectiveStage == ValidationStage.Ticket
                ? (isPanReqBook || isPanReqTicket)
                : isPanReqBook;

            bool passportMandatory = effectiveStage == ValidationStage.Ticket
                ? (isPassportReqBook || isPassportReqTicket)
                : isPassportReqBook;

            var destinationCodes = GetDestinationCodes(fareQuoteResponse, request);

            if (string.Equals(request.AirlineCode, "SG", StringComparison.OrdinalIgnoreCase))
            {
                var names = request.Passengers
                    .Select(p => $"{p.FirstName?.Trim().ToLower()} {p.LastName?.Trim().ToLower()}")
                    .ToList();
                if (names.Count != names.Distinct().Count())
                {
                    errors.Add("For SpiceJet (SG), passenger full names (First + Last) must be distinct.");
                }
            }

            for (int i = 0; i < request.Passengers.Count; i++)
            {
                var pax = request.Passengers[i];
                string paxPrefix = $"Passenger {i + 1}";

                if (pax == null)
                {
                    errors.Add($"{paxPrefix}: Passenger object cannot be null.");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(pax.Title))
                    errors.Add($"{paxPrefix}: Title is required.");

                if (string.IsNullOrWhiteSpace(pax.FirstName))
                    errors.Add($"{paxPrefix}: First Name is required.");

                if (string.IsNullOrWhiteSpace(pax.LastName))
                    errors.Add($"{paxPrefix}: Last Name is required.");

                if (pax.PaxType < 1 || pax.PaxType > 3)
                    errors.Add($"{paxPrefix}: PaxType must be 1 (Adult), 2 (Child), or 3 (Infant).");

                var namePattern = new Regex(@"[.,/]");
                if ((pax.FirstName != null && namePattern.IsMatch(pax.FirstName)) ||
                    (pax.LastName != null && namePattern.IsMatch(pax.LastName)) ||
                    (pax.Middlename != null && namePattern.IsMatch(pax.Middlename)))
                {
                    errors.Add($"{paxPrefix}: Name cannot contain special characters like '.', ',', or '/'.");
                }

                if (string.Equals(request.Source, "Tru Jet", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(request.Source, "Zoom Air", StringComparison.OrdinalIgnoreCase))
                {
                    if (pax.LastName != null && pax.LastName.Contains(" "))
                    {
                        errors.Add($"{paxPrefix}: Space is not allowed in Last Name for {request.Source}.");
                    }
                }

                if (pax.Gender != 1 && pax.Gender != 2)
                    errors.Add($"{paxPrefix}: Valid Gender (1 for Male, 2 for Female) is mandatory.");

                if (string.IsNullOrWhiteSpace(pax.ContactNo))
                    errors.Add($"{paxPrefix}: Phone number is mandatory.");

                if (string.IsNullOrWhiteSpace(pax.AddressLine1))
                    errors.Add($"{paxPrefix}: AddressLine1 is mandatory.");
                if (string.IsNullOrWhiteSpace(pax.City))
                    errors.Add($"{paxPrefix}: City is mandatory.");
                if (string.IsNullOrWhiteSpace(pax.CountryCode))
                    errors.Add($"{paxPrefix}: CountryCode is mandatory.");
                if (string.IsNullOrWhiteSpace(pax.Nationality))
                    errors.Add($"{paxPrefix}: Nationality is mandatory.");
                if (string.IsNullOrWhiteSpace(pax.CountryName))
                    errors.Add($"{paxPrefix}: CountryName is mandatory.");

                ValidateTitleForPassenger(pax, paxPrefix, errors);

                if (string.Equals(request.AirlineCode, "SG", StringComparison.OrdinalIgnoreCase))
                {
                    string[] validTitles = pax.PaxType switch
                    {
                        1 => pax.Gender == 1 ? new[] { "MR" } : new[] { "MRS", "MS" },
                        2 => new[] { "MR", "MS" },
                        3 => new[] { "MSTR", "MR", "MS" },
                        _ => Array.Empty<string>()
                    };

                    if (validTitles.Length > 0 && !validTitles.Contains(pax.Title?.Trim().ToUpperInvariant()))
                    {
                        errors.Add($"{paxPrefix}: Title '{pax.Title}' is invalid for SpiceJet (SG). Allowed: {string.Join("/", validTitles)}.");
                    }
                }

                bool hasDob = pax.DateOfBirth.HasValue;
                int age = CalculateAge(pax.DateOfBirth);

                if (hasDob && pax.DateOfBirth!.Value.Date > DateTime.Today)
                    errors.Add($"{paxPrefix}: Date of birth cannot be in the future.");

                if (pax.PaxType == 2 || pax.PaxType == 3)
                {
                    if (!hasDob)
                        errors.Add($"{paxPrefix}: DOB is mandatory for Child and Infant.");
                }

                if (request.IsInternational && !hasDob)
                    errors.Add($"{paxPrefix}: DOB is mandatory for International LCC/Non-LCC bookings.");

                bool isAirAsia = string.Equals(request.AirlineCode, "I5", StringComparison.OrdinalIgnoreCase) ||
                                 string.Equals(request.AirlineCode, "AK", StringComparison.OrdinalIgnoreCase) ||
                                 string.Equals(request.AirlineCode, "FD", StringComparison.OrdinalIgnoreCase) ||
                                 string.Equals(request.Source, "AirAsia", StringComparison.OrdinalIgnoreCase);

                if (isAirAsia && pax.PaxType == 1 && !hasDob)
                {
                    errors.Add($"{paxPrefix}: DOB is mandatory for Adults on AirAsia flights.");
                }

                if (!string.IsNullOrWhiteSpace(pax.PAN) &&
                    !PanFormatRegex.IsMatch(pax.PAN.Trim().ToUpperInvariant()))
                {
                    errors.Add($"{paxPrefix}: PAN format is invalid (expected format: ABCDE1234F).");
                }

                if (pax.GuardianDetails != null &&
                    !string.IsNullOrWhiteSpace(pax.GuardianDetails.PAN) &&
                    !PanFormatRegex.IsMatch(pax.GuardianDetails.PAN.Trim().ToUpperInvariant()))
                {
                    errors.Add($"{paxPrefix}: Guardian PAN format is invalid (expected format: ABCDE1234F).");
                }

                if (pax.PaxType == 1)
                {
                    if (!hasDob || age >= 18)
                    {
                        if (panMandatory && string.IsNullOrWhiteSpace(pax.PAN))
                        {
                            errors.Add($"{paxPrefix}: Adult (18+) must provide their own PAN.");
                        }
                    }
                    else if (age >= 12 && age < 18)
                    {
                        if (panMandatory)
                        {
                            bool hasOwnPan = !string.IsNullOrWhiteSpace(pax.PAN);

                            bool hasCompleteGuardianDetails = pax.GuardianDetails != null
                                && !string.IsNullOrWhiteSpace(pax.GuardianDetails.PAN)
                                && !string.IsNullOrWhiteSpace(pax.GuardianDetails.Title)
                                && !string.IsNullOrWhiteSpace(pax.GuardianDetails.FirstName)
                                && !string.IsNullOrWhiteSpace(pax.GuardianDetails.LastName);

                            if (!hasOwnPan && !hasCompleteGuardianDetails)
                            {
                                errors.Add($"{paxPrefix}: Passenger aged 12-18 must provide their own PAN, or complete Parent/Guardian details (Title, FirstName, LastName, PAN) if their own is unavailable.");
                            }
                        }
                    }
                }
                else
                {
                    if (panMandatory)
                    {
                        bool guardianPanIncomplete = pax.GuardianDetails == null
                            || string.IsNullOrWhiteSpace(pax.GuardianDetails.PAN)
                            || string.IsNullOrWhiteSpace(pax.GuardianDetails.Title)
                            || string.IsNullOrWhiteSpace(pax.GuardianDetails.FirstName)
                            || string.IsNullOrWhiteSpace(pax.GuardianDetails.LastName);

                        if (guardianPanIncomplete)
                        {
                            errors.Add($"{paxPrefix}: Child/Infant must provide complete Parent/Guardian PAN details (Title, FirstName, LastName, PAN).");
                        }
                    }

                }

                bool passportRequiredForThisPax = passportMandatory;

                if (request.IsInternational && request.IsLCC)
                    passportRequiredForThisPax = true;

                if (string.Equals(request.AirlineCode, "AI", StringComparison.OrdinalIgnoreCase) && request.IsInternational)
                    passportRequiredForThisPax = true;

                if (string.Equals(request.AirlineCode, "FZ", StringComparison.OrdinalIgnoreCase) && request.IsInternational)
                    passportRequiredForThisPax = true;

                if (string.Equals(request.AirlineCode, "SG", StringComparison.OrdinalIgnoreCase) &&
                    destinationCodes.Overlaps(new[] { "DXB", "RUH", "SHJ" }))
                {
                    passportRequiredForThisPax = true;
                }

                bool isNepalRestrictedCarrier =
                    string.Equals(request.AirlineCode, "SG", StringComparison.OrdinalIgnoreCase) ||
                    (string.Equals(request.AirlineCode, "6E", StringComparison.OrdinalIgnoreCase)
                        && !string.Equals(request.Source, "Bhutan Airlines", StringComparison.OrdinalIgnoreCase));

                var isNepalDestination = destinationCodes.Contains("KTM") ||
                    HasDestinationCountry(fareQuoteResponse, "NP");

                if (isNepalRestrictedCarrier && isNepalDestination)
                {
                    if (pax.PaxType == 1 || pax.PaxType == 2)
                        passportRequiredForThisPax = true;
                }

                if (!request.IsLCC && request.IsInternational &&
                    (pax.PaxType == 1 || pax.PaxType == 2) &&
                    !destinationCodes.Contains("KTM"))
                {
                    passportRequiredForThisPax = true;
                }

                if (passportRequiredForThisPax)
                {
                    bool isMinor = pax.PaxType == 2 || pax.PaxType == 3;
                    bool isTeenAdult = pax.PaxType == 1 && hasDob && age >= 12 && age < 18;
                    bool useGuardianPassport = isMinor ||
                        (isTeenAdult && string.IsNullOrWhiteSpace(pax.PassportNo));
                    var passportOwner = useGuardianPassport ? pax.GuardianDetails : null;
                    string? passportNo = useGuardianPassport ? passportOwner?.PassportNo : pax.PassportNo;

                    if (useGuardianPassport && passportOwner == null)
                    {
                        errors.Add($"{paxPrefix}: Parent/Guardian details are mandatory when guardian passport is required.");
                    }

                    if (string.IsNullOrWhiteSpace(passportNo))
                    {
                        errors.Add(useGuardianPassport
                            ? $"{paxPrefix}: Guardian's Passport Number is mandatory (Child/Infant)."
                            : $"{paxPrefix}: Passport Number is mandatory.");
                    }

                    var expiry = useGuardianPassport ? passportOwner?.PassportExpiry : pax.PassportExpiry;
                    if (useGuardianPassport &&
                        (string.IsNullOrWhiteSpace(passportOwner?.Title) ||
                         string.IsNullOrWhiteSpace(passportOwner?.FirstName) ||
                         string.IsNullOrWhiteSpace(passportOwner?.LastName)))
                    {
                        errors.Add($"{paxPrefix}: Guardian Title, FirstName and LastName are mandatory with a guardian passport.");
                    }
                    if (!expiry.HasValue || expiry.Value <= DateTime.Today)
                        errors.Add($"{paxPrefix}: Valid Passport Expiry Date is mandatory.");

                    if (isPassportFullDetailReq)
                    {
                        var issueDate = useGuardianPassport ? passportOwner?.PassportIssueDate : pax.PassportIssueDate;
                        var issueCountry = useGuardianPassport ? passportOwner?.PassportIssueCountryCode : pax.PassportIssueCountryCode;

                        if (!issueDate.HasValue)
                            errors.Add($"{paxPrefix}: Passport Issue Date is required.");
                        if (string.IsNullOrWhiteSpace(issueCountry))
                            errors.Add($"{paxPrefix}: Passport Issue Country Code is required.");
                    }
                }

                ValidateSuppliedPassport(pax, paxPrefix, errors);

                if (i == 0 || pax.IsLeadPax)
                {
                    if (request.IsLCC)
                    {
                        if (string.IsNullOrWhiteSpace(pax.AddressLine1))
                            errors.Add($"{paxPrefix} (Lead): Address line 1 is mandatory for LCC flights.");

                        if (string.IsNullOrWhiteSpace(pax.Email))
                            errors.Add($"{paxPrefix} (Lead): Email is mandatory for LCC flights.");
                    }

                    if (isAirAsia)
                    {
                        if (string.IsNullOrWhiteSpace(pax.CountryCode) || string.IsNullOrWhiteSpace(pax.CountryName))
                        {
                            errors.Add($"{paxPrefix} (Lead): CountryCode and CountryName are mandatory for AirAsia.");
                        }
                    }
                }

                if (isGstMandatory && pax.IsLeadPax)
                {
                    var gst = request.GST;
                    bool passengerGstComplete =
                        !string.IsNullOrWhiteSpace(pax.GSTNumber) &&
                        !string.IsNullOrWhiteSpace(pax.GSTCompanyName) &&
                        !string.IsNullOrWhiteSpace(pax.GSTCompanyEmail) &&
                        !string.IsNullOrWhiteSpace(pax.GSTCompanyAddress) &&
                        !string.IsNullOrWhiteSpace(pax.GSTCompanyContactNumber);
                    bool requestGstComplete =
                        gst != null &&
                        !string.IsNullOrWhiteSpace(gst.GSTNumber) &&
                        !string.IsNullOrWhiteSpace(gst.GSTCompanyName) &&
                        !string.IsNullOrWhiteSpace(gst.GSTCompanyEmail ?? gst.GSTCompanyContactEmail) &&
                        !string.IsNullOrWhiteSpace(gst.GSTCompanyAddress) &&
                        !string.IsNullOrWhiteSpace(gst.GSTCompanyContactNumber);

                    if (!passengerGstComplete && !requestGstComplete)
                    {
                        errors.Add("GST Details (Number, Company Name, Email, Address, Phone) are mandatory for this booking.");
                    }
                }

                ValidateSsrShape(pax.Baggage, "Baggage", request.IsLCC, paxPrefix, errors);
                ValidateSsrShape(pax.MealDynamic, "MealDynamic", request.IsLCC, paxPrefix, errors);
                ValidateSsrShape(pax.SeatDynamic, "SeatDynamic", request.IsLCC, paxPrefix, errors);
                if (!request.IsLCC)
                {
                    ValidateSsrShape(pax.Meal, "Meal", false, paxPrefix, errors);
                    ValidateSsrShape(pax.Seat, "Seat", false, paxPrefix, errors);
                }

                if (pax.PaxType == 3 && pax.Baggage != null)
                    errors.Add($"{paxPrefix}: Infant baggage must not be sent; only MealDynamic is allowed for an infant.");
                if (pax.PaxType == 3 && (pax.SeatDynamic != null || pax.Seat != null))
                    errors.Add($"{paxPrefix}: Infant seat must not be sent; only MealDynamic is allowed for an infant.");

                var selectedSeat = pax.Seat ?? pax.SeatDynamic;
                var selectedMeal = pax.Meal ?? pax.MealDynamic;

                if (isSeatMandatory && pax.PaxType != 3)
                {
                    if (selectedSeat == null)
                    {
                        errors.Add($"{paxPrefix}: Seat selection is mandatory for this fare type (must be a free seat from the SSR response).");
                    }
                    else if (TryGetSelectionIsFree(selectedSeat) != true)
                    {
                        errors.Add($"{paxPrefix}: Selected seat is not free — this fare type requires selecting the free (Price = 0) seat option from the SSR response.");
                    }
                }

                if (isMealMandatory)
                {
                    if (selectedMeal == null)
                    {
                        errors.Add($"{paxPrefix}: Meal selection is mandatory for this fare type (must be a free meal from the SSR response).");
                    }
                    else if (TryGetSelectionIsFree(selectedMeal) != true)
                    {
                        errors.Add($"{paxPrefix}: Selected meal is not free — this fare type requires selecting the free (Price = 0) meal option from the SSR response.");
                    }
                }

                bool internationalLcc = request.IsLCC && request.IsInternational;
                bool domesticI5 = string.Equals(request.AirlineCode, "I5", StringComparison.OrdinalIgnoreCase)
                    && !request.IsInternational;

                if (internationalLcc || domesticI5)
                {
                    if (pax.PaxType != 3 && (pax.Baggage == null || TryGetSelectionIsFree(pax.Baggage) != true))
                        errors.Add($"{paxPrefix}: Free baggage from the SSR response (Price = 0) is mandatory for this flight.");
                }

                if (domesticI5 && (selectedMeal == null || TryGetSelectionIsFree(selectedMeal) != true))
                    errors.Add($"{paxPrefix}: Free meal from the SSR response (Price = 0) is mandatory for I5 domestic flights.");
            }

            return errors;
        }

        /// Returns true only when every selected SSR item has Price = 0.
        private static void ValidateSsrShape(
            object? selection,
            string fieldName,
            bool isLcc,
            string paxPrefix,
            List<string> errors)
        {
            if (selection == null)
                return;

            var token = ToSelectionToken(selection);
            var hasValues = token != null && (token.Type switch
            {
                JTokenType.Array => token.HasValues,
                JTokenType.Object => token.HasValues,
                _ => false
            });

            if (!hasValues)
            {
                errors.Add($"{paxPrefix}: {fieldName} cannot be a blank SSR node.");
                return;
            }

            if (isLcc && token!.Type != JTokenType.Array)
            {
                errors.Add($"{paxPrefix}: {fieldName} must be an array for LCC bookings.");
            }
            else if (!isLcc && token!.Type != JTokenType.Object)
            {
                errors.Add($"{paxPrefix}: {fieldName} must be a JSON object for Non-LCC bookings.");
            }
        }

        private static JToken? ToSelectionToken(object? selection)
        {
            if (selection == null)
                return null;

            try
            {
                if (selection is string text)
                    return string.IsNullOrWhiteSpace(text) ? null : JToken.Parse(text);

                if (selection is JsonElement element)
                    return JToken.Parse(element.GetRawText());

                return JToken.FromObject(selection);
            }
            catch
            {
                return null;
            }
        }

        private static bool? TryGetSelectionIsFree(object selection)
        {
            if (selection == null) return null;

            try
            {
                var token = ToSelectionToken(selection);
                if (token == null)
                    return null;
                return EvaluateIsFree(token);
            }
            catch
            {
                return null;
            }
        }

        private static bool ReadFlag(JToken? root, string name)
        {
            if (root == null)
                return false;

            var candidates = new[]
            {
                root,
                root["Results"],
                root["FareQuoteResults"]
            };

            return candidates.Any(candidate => candidate?[name]?.Type != JTokenType.Null &&
                bool.TryParse(candidate?[name]?.ToString(), out var value) && value);
        }

        private static HashSet<string> GetDestinationCodes(
            CommonTbo.generaltbo.FareQuoteResponse? fareQuoteResponse,
            FlightBookRequest request)
        {
            var destinations = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (!string.IsNullOrWhiteSpace(request.DestinationAirportCode))
                destinations.Add(request.DestinationAirportCode.Trim());

            var segments = fareQuoteResponse?.Results?.Segments?
                .Where(group => group != null)
                .SelectMany(group => group)
                .Where(segment => segment?.Destination?.Airport != null);

            if (segments == null)
                return destinations;

            foreach (var segment in segments)
            {
                var airportCode = segment.Destination?.Airport?.AirportCode;
                if (!string.IsNullOrWhiteSpace(airportCode))
                    destinations.Add(airportCode.Trim());
            }

            return destinations;
        }

        private static bool HasDestinationCountry(
            CommonTbo.generaltbo.FareQuoteResponse? fareQuoteResponse,
            string countryCode)
        {
            return fareQuoteResponse?.Results?.Segments?
                .Where(group => group != null)
                .SelectMany(group => group)
                .Where(segment => segment?.Destination?.Airport != null)
                .Any(segment => string.Equals(
                    segment!.Destination!.Airport!.CountryCode,
                    countryCode,
                    StringComparison.OrdinalIgnoreCase)) == true;
        }

        private static void ValidateTitleForPassenger(
            Passenger pax,
            string paxPrefix,
            List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(pax.Title) || (pax.Gender != 1 && pax.Gender != 2))
                return;

            var title = pax.Title.Trim().ToUpperInvariant();
            var validTitles = pax.PaxType switch
            {
                1 when pax.Gender == 1 => new[] { "MR" },
                1 => new[] { "MRS", "MS" },
                2 when pax.Gender == 1 => new[] { "MR" },
                2 => new[] { "MS" },
                3 when pax.Gender == 1 => new[] { "MSTR" },
                3 => new[] { "MS", "MRS" },
                _ => Array.Empty<string>()
            };

            if (validTitles.Length > 0 && !validTitles.Contains(title, StringComparer.OrdinalIgnoreCase))
            {
                errors.Add($"{paxPrefix}: Title '{pax.Title}' does not match Gender/PaxType. Allowed: {string.Join("/", validTitles)}.");
            }
        }

        private static void ValidateSuppliedPassport(Passenger pax, string paxPrefix, List<string> errors)
        {
            ValidatePassportDocument(
                pax.PassportNo,
                pax.PassportExpiry,
                pax.PassportIssueDate,
                pax.PassportIssueCountryCode,
                paxPrefix,
                errors);

            if (pax.GuardianDetails != null)
            {
                ValidatePassportDocument(
                    pax.GuardianDetails.PassportNo,
                    pax.GuardianDetails.PassportExpiry,
                    pax.GuardianDetails.PassportIssueDate,
                    pax.GuardianDetails.PassportIssueCountryCode,
                    $"{paxPrefix} Guardian",
                    errors);
            }
        }

        private static void ValidatePassportDocument(
            string? passportNo,
            DateTime? expiry,
            DateTime? issueDate,
            string? issueCountry,
            string prefix,
            List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(passportNo))
            {
                if (expiry.HasValue || issueDate.HasValue || !string.IsNullOrWhiteSpace(issueCountry))
                    errors.Add($"{prefix}: Passport Number is required when passport details are supplied.");
                return;
            }

            if (!Regex.IsMatch(passportNo.Trim(), "^[A-Za-z0-9]{3,20}$"))
                errors.Add($"{prefix}: Passport Number contains invalid characters or length.");

            if (expiry.HasValue && expiry.Value <= DateTime.Today)
                errors.Add($"{prefix}: Passport Expiry Date must be in the future.");

            if (issueDate.HasValue && issueDate.Value.Date > DateTime.Today)
                errors.Add($"{prefix}: Passport Issue Date cannot be in the future.");

            if (issueDate.HasValue && expiry.HasValue && issueDate.Value >= expiry.Value)
                errors.Add($"{prefix}: Passport Issue Date must be earlier than Passport Expiry Date.");

            if (!string.IsNullOrWhiteSpace(issueCountry) &&
                !Regex.IsMatch(issueCountry.Trim(), "^[A-Za-z]{2}$"))
            {
                errors.Add($"{prefix}: Passport Issue Country Code must be a two-letter country code.");
            }
        }

        private static bool? EvaluateIsFree(JToken token)
        {
            if (token == null) return null;

            if (token.Type == JTokenType.Array)
            {
                bool foundAny = false;
                foreach (var item in token)
                {
                    var result = EvaluateIsFree(item);
                    if (result == null) continue;
                    foundAny = true;
                    if (result == false) return false;
                }
                return foundAny ? true : (bool?)null;
            }

            if (token.Type == JTokenType.Object)
            {
                var priceToken = token["Price"];
                if (priceToken != null && priceToken.Type != JTokenType.Null)
                {
                    if (double.TryParse(priceToken.ToString(), out double price))
                        return price == 0;
                    return null;
                }

                bool foundAny = false;
                foreach (var property in token.Children<JProperty>())
                {
                    var result = EvaluateIsFree(property.Value);
                    if (result == null) continue;
                    foundAny = true;
                    if (result == false) return false;
                }

                return foundAny ? true : (bool?)null;
            }

            return null;
        }

        private static int CalculateAge(DateTime? dob)
        {
            if (!dob.HasValue) return 0;
            var today = DateTime.Today;
            var age = today.Year - dob.Value.Year;
            if (dob.Value.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}
