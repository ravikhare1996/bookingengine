using CommonTbo;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace WebApi.Controllers.FlightAPI;

public partial class FlightController
{
    private async Task SaveToDbSafeAsync(
        generaltbo.ReturnMessageDataset? result,
        string? tokenId = null,
        string? traceId = null,
        string? resultIndex = null,
        bool? isLcc = null,
        bool? isRoundTrip = null,
        string? leg = null,
        string? requestJson = null)
    {
        try
        {
            if (result?.Response == null)
                return;

            WebApi.Models.TboBookingDetail? bookingDetail = null;

            if (result.Response is JObject jObj)
                bookingDetail = jObj.ToObject<WebApi.Models.TboBookingDetail>();
            else if (result.Response is WebApi.Models.TboBookingDetail directObj)
                bookingDetail = directObj;
            else
                bookingDetail = JsonConvert.DeserializeObject<WebApi.Models.TboBookingDetail>(
                    JsonConvert.SerializeObject(result.Response));

            if (bookingDetail == null)
                return;

            var rootToSave = new WebApi.Models.TboRootObject
            {
                Response = new WebApi.Models.TboMainResponse
                {
                    Response = bookingDetail,
                    ResponseStatus = result.StatusCode
                }
            };

            await _bookingRepository.SaveRoundTripBookingAsync(
                rootToSave,
                JsonConvert.SerializeObject(bookingDetail),
                CancellationToken.None);

            RecordFlightStage(
                "DatabaseSave",
                "Success",
                tokenId,
                traceId,
                resultIndex,
                isLcc,
                isRoundTrip,
                0,
                null,
                "Round-trip booking details saved.",
                result.PNR,
                result.BookingId,
                "SaveRoundTripBooking",
                leg,
                requestJson: requestJson);
        }
        catch (Exception ex)
        {
            RecordFlightStage(
                "DatabaseSave",
                "Failed",
                tokenId,
                traceId,
                resultIndex,
                isLcc,
                isRoundTrip,
                0,
                null,
                ex.Message,
                result?.PNR,
                result?.BookingId > 0 ? result.BookingId : null,
                "SaveRoundTripBooking",
                leg,
                requestJson: requestJson);
            Console.WriteLine($"DB Save Failed for RoundTrip: {ex.Message}");
        }

    }
}
