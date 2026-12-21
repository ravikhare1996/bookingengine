using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using WebApi.Models.HotelAPi;

namespace WebApi.Services;

public static class HotelBookingValidator
{
    public static void Validate(HotelBookRequest request, PreBookValidationInfo? rules, IEnumerable<string>? disallowedPans = null)
    {
        var passengers = request.GetPassengers().ToArray();
        if (!request.IsCorporate && rules?.PanMandatory != true && !(rules?.PanCountRequired > 0))
            foreach (var passenger in passengers) passenger.PAN = null;
        var pans = passengers.Where(p => !string.IsNullOrWhiteSpace(p.PAN)).Select(p => p.PAN!).ToArray();
        if (pans.Any(p => !Regex.IsMatch(p, "^[A-Z]{3}[PCHABGJLFT][A-Z][0-9]{4}[A-Z]$", RegexOptions.CultureInvariant)))
            Fail("PAN must be a valid 10-character Indian PAN (e.g., ABCDE1234F; 4th character must be P, C, H, A, B, G, J, L, F, or T).");
        var prohibited = (disallowedPans ?? Array.Empty<string>()).Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (pans.Any(prohibited.Contains))
            Fail("Agency/TBO PAN is not allowed. Provide the eligible guest or corporate customer's PAN.");
        if (request.IsCorporate)
        {
            if (rules?.CorporateBookingAllowed != true)
                Fail("Corporate booking is not allowed for this offer.");
            if (pans.Length != 1)
                Fail("Corporate booking requires one corporate customer PAN.");
            if (pans.Any(p => p.Length >= 4 && p[3] == 'P'))
                Fail("Corporate PAN must belong to the corporate entity (4th character C, H, A, B, G, J, L, F, or T), not an individual (P).");
        }
        else
        {
            if (pans.Any(p => p.Length >= 4 && p[3] != 'P'))
                Fail(rules?.CorporateBookingAllowed == true
                    ? "Corporate PAN requires IsCorporate=true."
                    : "Corporate PAN is not allowed for this offer. Please enter a valid Personal PAN (4th character P).");
            // TBO permits deferring PAN until GenerateVoucher for a booking on hold.
            if (request.IsVoucherBooking && rules?.PanMandatory == true && passengers.Any(p => string.IsNullOrWhiteSpace(p.PAN)))
                Fail("PAN is mandatory for every passenger on this offer.");
            if (request.IsVoucherBooking && rules?.PanCountRequired is > 0 && pans.Distinct(StringComparer.OrdinalIgnoreCase).Count() < rules.PanCountRequired)
                Fail($"This offer requires at least {rules.PanCountRequired} unique PAN numbers.");
        }
        var hasGst = passengers.Any(p => new[] { p.GSTCompanyAddress, p.GSTCompanyContactNumber, p.GSTCompanyName, p.GSTNumber, p.GSTCompanyEmail }.Any(v => !string.IsNullOrWhiteSpace(v)));
        if (hasGst && (!request.IsCorporate || rules?.GSTAllowed != true))
            Fail("GST details require a corporate booking and GSTAllowed from PreBook.");
        if (rules?.SamePaxNameAllowed == false && passengers.GroupBy(p => string.Join('|', Normalize(p.FirstName), Normalize(p.LastName)), StringComparer.OrdinalIgnoreCase).Any(g => g.Count() > 1))
            Fail("Duplicate passenger names are not allowed for this offer.");
        foreach (var passenger in passengers)
        {
            foreach (var name in new[] { passenger.FirstName, passenger.LastName })
            {
                if (string.IsNullOrWhiteSpace(name) || name.Length < 2 || name.Length > 25)
                    Fail("Passenger first and last names must contain 2 to 25 characters.");
                if (rules?.SpaceAllowed == false && name.Any(char.IsWhiteSpace)) Fail("Spaces are not allowed in passenger first or last names.");
                if (name.Any(c => !char.IsLetter(c) && !char.IsWhiteSpace(c) && char.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)) Fail("Special characters are not allowed in passenger first or last names.");
                if (rules?.CharLimit == true)
                {
                    var minimum = Math.Max(1, rules.PaxNameMinLength ?? 1);
                    if (name.Length < minimum || (rules.PaxNameMaxLength is > 0 && name.Length > rules.PaxNameMaxLength))
                        Fail("Passenger first or last name does not meet the PreBook length limits.");
                }
            }
        }
        if (rules?.PassportMandatory == true && passengers.Any(p => string.IsNullOrWhiteSpace(p.PassportNo) || !p.PassportExpDate.HasValue || p.PassportExpDate.Value.Date <= DateTime.UtcNow.Date))
            Fail("A valid passport is mandatory for every passenger on this offer.");
        if ((rules?.PackageFare == true || rules?.PackageDetailsMandatory == true) && request.IsPackageFare != true)
            Fail("IsPackageFare must be true for this package offer.");
        if (rules?.PackageDetailsMandatory == true && (request.IsPackageDetailsMandatory != true || request.ArrivalTransport == null))
            Fail("This package offer requires IsPackageDetailsMandatory and arrival transport details.");
        if (rules?.DepartureDetailsMandatory == true && request.DepartureTransport == null)
            Fail("Departure transport details are mandatory for this offer.");
        if (request.ArrivalTransport is { } arrival)
            ValidateTransport(arrival.ArrivalTransportType, arrival.TransportInfoId, arrival.Time, "Arrival");
        if (request.DepartureTransport is { } departure)
            ValidateTransport(departure.DepartureTransportType, departure.TransportInfoId, departure.Time, "Departure");
    }

    private static string Normalize(string? name) => Regex.Replace(name?.Trim() ?? "", @"\s+", " ");
    private static void ValidateTransport(int type, string id, DateTime time, string direction)
    {
        if (type is not (0 or 1) || string.IsNullOrWhiteSpace(id) || time == default)
            Fail($"{direction} transport requires type 0 or 1, a transport identifier and a valid time.");
    }
    private static void Fail(string message) => throw new ValidationException(message);
}
