using System.Globalization;
using WebApi.Models;

namespace WebApi.Services;

public static class HotelInvoiceNormalizer
{
    // Preserve supplied values, including explicit zero. Only derive values from known inputs.
    public static void Normalize(HotelInvoiceData data)
    {
        var stay = data.BookingDetails;
        if (stay is not null && (!stay.Nights.HasValue || stay.Nights == 0)
            && TryDate(stay.CheckInDate, out var start) && TryDate(stay.CheckOutDate, out var end))
            stay.Nights = end.DayNumber - start.DayNumber;
        if (stay is not null)
        {
            if (TryDate(stay.CheckInDate, out var checkIn)) stay.CheckInDate = checkIn.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            if (TryDate(stay.CheckOutDate, out var checkOut)) stay.CheckOutDate = checkOut.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        var rooms = data.RoomBreakup;
        if (rooms is null || rooms.Count == 0 || rooms.Any(r => r is null)) return;
        foreach (var room in rooms)
        {
            // Missing optional add-ons mean no add-on supplied, not an unknown payment.
            room.ExtraAdult ??= 0;
            room.ExtraChild ??= 0;
            room.ExtraCharges ??= 0;
            room.Discount ??= 0;
            // RoomRate is the room's entire stay subtotal, never a nightly rate.
            room.AmountInclTax ??= room.RoomRate + room.ExtraAdult + room.ExtraChild
                + room.ExtraCharges - room.Discount + room.Tax;
        }
        decimal? Sum(Func<RoomPriceDetail, decimal?> select)
        {
            var values = rooms.Select(select).ToArray();
            return values.All(v => v.HasValue) ? values.Sum(v => v!.Value) : null;
        }
        var totals = data.Totals ??= new InvoiceTotals();
        totals.TotalRoomPriceExclTax ??= Sum(r => r.RoomRate + r.ExtraAdult + r.ExtraChild);
        totals.TotalExtraCharges ??= Sum(r => r.ExtraCharges);
        totals.TotalDiscount ??= Sum(r => r.Discount);
        totals.TotalTax ??= Sum(r => r.Tax);
        totals.TotalAmountInclTax ??= Sum(r => r.AmountInclTax);
        totals.TotalPaidAmount ??= Sum(r => r.Payments);
        totals.Refund ??= Sum(r => r.Refund);
        // PayAtHotel requires an explicit booking/payment instruction. An unpaid balance
        // alone does not establish that it is payable to the hotel.
    }

    private static bool TryDate(string? value, out DateOnly date)
    {
        value = value?.Trim();
        // Legacy booking-detail responses used US month/day timestamps. Match that
        // exact shape separately; date-only slash inputs retain their day/month meaning.
        string[] legacyFormats = ["M/d/yyyy H:mm:ss", "MM/dd/yyyy HH:mm:ss", "M/d/yyyy h:mm:ss tt"];
        if (DateTime.TryParseExact(value, legacyFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var legacy))
        {
            date = DateOnly.FromDateTime(legacy);
            return true;
        }
        string[] formats = ["yyyy-MM-dd", "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy"];
        if (DateOnly.TryParseExact(value, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out date)) return true;
        // ISO timestamps: retain the property's calendar date rather than shifting timezone.
        return value is { Length: >= 11 } && value[10] == 'T'
            && DateOnly.TryParseExact(value[..10], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
    }
}
