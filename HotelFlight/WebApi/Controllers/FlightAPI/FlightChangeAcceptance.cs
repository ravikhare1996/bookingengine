using FlightObject;

namespace WebApi.Controllers.FlightAPI;

public static class FlightChangeAcceptance
{
    public static bool Price(FlightBookRequest request) =>
        request.IsPriceChangedAccepted || request.IsPriceChangeAccepted;

    public static bool Price(FlightBookRequest request, string leg) =>
        Price(request) || (string.Equals(leg, "Return", StringComparison.OrdinalIgnoreCase)
            ? request.ReturnIsPriceChangedAccepted : request.OnwardIsPriceChangedAccepted);

    public static bool Price(TicketConfirmationRequest request) =>
        request.IsPriceChangedAccepted || request.IsPriceChangeAccepted;

    public static bool Schedule(FlightBookRequest request) => request.IsTimeChangedAccepted;

    public static bool Schedule(FlightBookRequest request, string leg) =>
        Schedule(request) || (string.Equals(leg, "Return", StringComparison.OrdinalIgnoreCase)
            ? request.ReturnIsTimeChangedAccepted : request.OnwardIsTimeChangedAccepted);

    public static bool Schedule(TicketConfirmationRequest request) => request.IsTimeChangedAccepted;

    public static string? SpecialReturnIndex(FlightBookRequest request)
    {
        if (!string.IsNullOrWhiteSpace(request.ResultIndex)) return request.ResultIndex;
        if (!string.IsNullOrWhiteSpace(request.OnwardResultIndex) &&
            !string.IsNullOrWhiteSpace(request.ReturnResultIndex))
            return $"{request.OnwardResultIndex},{request.ReturnResultIndex}";
        return null;
    }
}
