using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace WebApi.Services;

public static class HotelHoldDeadline
{
    // TBO requires a held booking to be vouchered before its last cancellation
    // date. A separate LastVoucherDate is optional in the documented response;
    // when supplied, it is an additional deadline that must also be in the future.
    public static void Validate(IEnumerable<string?> voucherDates, IEnumerable<string?> cancellationDates, DateTimeOffset now)
    {
        static DateTimeOffset[] Parse(IEnumerable<string?> values, bool isRequired, string label)
        {
            var dates = values.Where(v => !string.IsNullOrWhiteSpace(v)).ToArray();
            if (dates.Length == 0)
            {
                if (isRequired) throw new ValidationException("Hold is unavailable without a verified supplier last cancellation date. Choose immediate voucher booking.");
                return Array.Empty<DateTimeOffset>();
            }
            return dates.Select(value => DateTimeOffset.TryParseExact(value, new[] { "dd-MM-yyyy HH:mm:ss", "dd/MM/yyyy HH:mm:ss",
                "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd'T'HH:mm:ssK", "yyyy-MM-dd'T'HH:mm:ss.FFFFFFFK", "dd/MM/yyyy", "dd-MM-yyyy", "yyyy-MM-dd" },
                CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var date)
                ? date : throw new ValidationException($"The supplier {label} could not be verified. Do not hold or voucher this offer.")).ToArray();
        }
        var deadlines = Parse(voucherDates, isRequired: false, label: "voucher deadline")
            .Concat(Parse(cancellationDates, isRequired: true, label: "cancellation deadline")).ToArray();
        if (deadlines.Min() <= now)
            throw new ValidationException("The supplier Hold/voucher deadline has passed. Verify booking status before proceeding.");
    }
}
