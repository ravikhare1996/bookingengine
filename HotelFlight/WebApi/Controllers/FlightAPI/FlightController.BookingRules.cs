using CommonTbo;
using Microsoft.AspNetCore.Mvc;
using FlightObject;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text.Json;
using WebApi.Models.FlightAPI;

namespace WebApi.Controllers.FlightAPI;

public partial class FlightController
{
        // Keep supplier diagnostics at every pre-book / pre-ticket quote boundary.
        private static ObjectResult? FareQuoteFailure(CommonTbo.generaltbo.FareQuoteResponse? quote)
        {
            var errorCode = quote?.Error?.ErrorCode ?? quote?.ErrorCode ?? 0;
            var timeout = quote?.TimedOut == true;
            var transport = quote == null || !string.IsNullOrWhiteSpace(quote.TransportError) || quote.HttpStatusCode >= 400;
            if (!timeout && !transport && errorCode == 0 && quote?.ResponseStatus == 1 && quote.Results != null)
                return null;
            var statusCode = timeout ? 504 : transport ? 502 : errorCode == 6 ? 401 : errorCode != 0 ? 400 : 502;
            var message = timeout ? "TBO FareQuote timed out. No booking or ticket was submitted by this operation."
                : transport ? quote?.TransportError ?? "TBO FareQuote returned no valid response."
                : quote?.Error?.ErrorMessage ?? "TBO FareQuote returned an unsuccessful or incomplete response.";
            return new ObjectResult(new
            {
                Status = timeout ? "Timeout" : "Failed",
                Category = timeout ? "SupplierFareQuoteTimeout" : transport ? "SupplierTransportError" : errorCode != 0 ? "SupplierRejected" : "MalformedSupplierResponse",
                Message = message,
                ErrorCode = errorCode == 0 ? (int?)null : errorCode,
                SupplierHttpStatusCode = string.IsNullOrWhiteSpace(quote?.RawResponseJson) ? (int?)null : quote.HttpStatusCode,
                SupplierResponse = GetSupplierResponse(quote)
            }) { StatusCode = statusCode };
        }

        private List<FlightObject.FareBreakdown> MapFareBreakdown(
    List<CommonTbo.generaltbo.FareBreakdown> source)
        {
            return source.Select(x => new FlightObject.FareBreakdown
            {
                PassengerType = x.PassengerType,
                PassengerCount = x.PassengerCount,
                BaseFare = (decimal)x.BaseFare,
                Tax = (decimal)x.Tax,
                TransactionFee = x.TransactionFee,
                AirTransFee = x.AirTransFee,
                YQTax = x.YQTax,
                AdditionalTxnFeePub = x.AdditionalTxnFeePub,
                AdditionalTxnFeeOfrd = x.AdditionalTxnFeeOfrd,
                PGCharge = x.PGCharge,
                OtherCharges = x.OtherCharges,
                Discount = x.Discount,
                PublishedFare = x.PublishedFare,
                OfferedFare = x.OfferedFare,
                TdsOnCommission = x.TdsOnCommission,
                TdsOnPLB = x.TdsOnPLB,
                TdsOnIncentive = x.TdsOnIncentive,
                ServiceFee = x.ServiceFee
            }).ToList();
        }

        private static void ApplyFareQuoteContext(
            FlightBookRequest request,
            CommonTbo.generaltbo.FareQuoteResponse quote)
        {
            var result = quote?.Results;
            if (result == null)
                return;

            request.AirlineCode = string.IsNullOrWhiteSpace(result.AirlineCode)
                ? request.AirlineCode
                : result.AirlineCode;
            request.IsLCC = result.IsLCC;

            var segments = result.Segments?
                .Where(group => group != null)
                .SelectMany(group => group)
                .Where(segment => segment != null)
                .ToList() ?? new List<CommonTbo.generaltbo.Segments>();

            var lastDestination = segments.LastOrDefault()?.Destination?.Airport;
            request.DestinationAirportCode = lastDestination?.AirportCode ?? request.DestinationAirportCode;

            request.IsInternational = segments.Any(segment =>
                (!string.IsNullOrWhiteSpace(segment.Origin?.Airport?.CountryCode) &&
                 !string.Equals(segment.Origin.Airport.CountryCode, "IN", StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(segment.Destination?.Airport?.CountryCode) &&
                 !string.Equals(segment.Destination.Airport.CountryCode, "IN", StringComparison.OrdinalIgnoreCase)));
        }

        private static FlightDuplicateBookingCriteria BuildDuplicateCriteria(
            CommonTbo.generaltbo.FareQuoteResponse quote,
            List<FlightObject.Passenger> passengers)
        {
            var criteria = new FlightDuplicateBookingCriteria
            {
                Passengers = (passengers ?? new List<FlightObject.Passenger>())
                    .Select(pax => new FlightDuplicatePassenger
                    {
                        FirstName = pax.FirstName,
                        LastName = pax.LastName
                    })
                    .ToList()
            };

            criteria.Segments = quote?.Results?.Segments?
                .Where(group => group != null)
                .SelectMany(group => group)
                .Where(segment => segment != null)
                .Select(segment => new FlightDuplicateSegment
                {
                    AirlineCode = segment.Airline?.AirlineCode,
                    FlightNumber = segment.Airline?.FlightNumber,
                    OriginAirport = segment.Origin?.Airport?.AirportCode,
                    DestinationAirport = segment.Destination?.Airport?.AirportCode,
                    DepartureTime = ParseSupplierDate(segment.Origin?.DepTime)
                })
                .ToList() ?? new List<FlightDuplicateSegment>();

            return criteria;
        }

        private static DateTime? ParseSupplierDate(string? value)
        {
            return DateTime.TryParse(value, out var parsed) ? parsed : null;
        }

        private static bool HasFareQuoteFlag(CommonTbo.generaltbo.FareQuoteResponse? quote, string name)
        {
            var token = quote == null ? null : JToken.FromObject(quote);
            var candidates = new[] { token, token?["Results"], token?["FareQuoteResults"] };

            foreach (var candidate in candidates)
            {
                if (candidate is JObject objectCandidate && ReadBooleanToken(objectCandidate[name]))
                    return true;
            }

            return false;
        }

        private static bool ReadBooleanToken(JToken? value)
        {
            if (value == null || value.Type == JTokenType.Null)
                return false;

            if (value.Type == JTokenType.Boolean)
                return value.Value<bool>();

            return bool.TryParse(value.ToString(), out var parsed) && parsed;
        }

        private static int? ReadIntToken(JToken? value)
        {
            if (value == null || value.Type == JTokenType.Null)
                return null;

            return int.TryParse(value.ToString(), out var parsed) ? parsed : null;
        }

        private static string ReadFareQuoteText(CommonTbo.generaltbo.FareQuoteResponse? quote, string name)
        {
            var token = quote == null ? null : JToken.FromObject(quote);
            return token?[name]?.ToString() ?? token?["Results"]?[name]?.ToString() ?? string.Empty;
        }

        private static object? ParseSupplierResponse(string? rawResponseJson)
        {
            if (string.IsNullOrWhiteSpace(rawResponseJson))
                return null;

            try
            {
                // System.Text.Json is the Web API serializer. Returning a
                // JsonElement keeps the supplier object shape intact; a
                // Newtonsoft JToken is treated as an enumerable by it.
                using var document = JsonDocument.Parse(rawResponseJson);
                return document.RootElement.Clone();
            }
            catch (System.Text.Json.JsonException)
            {
                return rawResponseJson;
            }
        }

        private static object? GetSupplierResponse(object? response)
        {
            if (response == null)
                return null;

            var rawResponseJson = response switch
            {
                TBOFlight.TboResponseBase tboResponse => tboResponse.RawResponseJson,
                _ => response.GetType().GetProperty("RawResponseJson")?.GetValue(response) as string
            };

            return ParseSupplierResponse(rawResponseJson);
        }

        private static List<string> ValidateFareQuoteIdentity(
            CommonTbo.generaltbo.FareQuoteResponse quote,
            string requestedTraceId,
            string requestedResultIndex,
            bool allowFareQuoteResultIndexChange = true)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(quote.TraceId))
            {
                errors.Add("FareQuote response did not contain TraceId; booking cannot continue safely.");
            }
            else if (!string.Equals(quote.TraceId.Trim(), requestedTraceId.Trim(), StringComparison.Ordinal))
            {
                errors.Add("FareQuote TraceId does not match the Search/booking TraceId.");
            }

            var returnedResultIndex = quote.Results?.ResultIndex;
            if (string.IsNullOrWhiteSpace(returnedResultIndex))
            {
                errors.Add("FareQuote response did not contain ResultIndex; booking cannot continue safely.");
            }
            else if (!allowFareQuoteResultIndexChange &&
                     !string.Equals(returnedResultIndex.Trim(), requestedResultIndex.Trim(), StringComparison.Ordinal))
            {
                errors.Add("FareQuote ResultIndex does not match the requested Search ResultIndex.");
            }

            return errors;
        }

        private static void ApplyGstToLeadPassenger(
            IEnumerable<FlightObject.Passenger>? passengers,
            GstDetails? gst)
        {
            if (gst == null || passengers == null)
                return;

            var leadPassenger = passengers.FirstOrDefault(passenger => passenger.IsLeadPax)
                ?? passengers.FirstOrDefault();
            if (leadPassenger == null)
                return;

            leadPassenger.GSTCompanyName = gst.GSTCompanyName;
            leadPassenger.GSTCompanyAddress = gst.GSTCompanyAddress;
            leadPassenger.GSTCompanyContactNumber = gst.GSTCompanyContactNumber;
            leadPassenger.GSTCompanyEmail = gst.GSTCompanyEmail ?? gst.GSTCompanyContactEmail;
            leadPassenger.GSTNumber = gst.GSTNumber;
        }

        private static double ToDouble(object? value)
        {
            if (value == null || value == DBNull.Value)
                return 0;

            if (value is JValue jValue)
                value = jValue.Value;

            return double.TryParse(Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out var number) ? number : 0;
        }

        private static void NormalizePassengerDocuments(FlightObject.Passenger passenger)
        {
            if (passenger.PaxType != 1)
                return;

            if (!passenger.DateOfBirth.HasValue)
            {
                // An Adult without DOB cannot be proven to be under 18.
                // TBO will ignore guardian documents for this passenger.
                passenger.GuardianDetails = null;
                return;
            }

            var dateOfBirth = passenger.DateOfBirth.Value;
            var age = DateTime.Today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > DateTime.Today.AddYears(-age))
                age--;

            if (age >= 18 || age >= 12 &&
                (string.IsNullOrWhiteSpace(passenger.PAN) == false ||
                 string.IsNullOrWhiteSpace(passenger.PassportNo) == false))
            {
                // TBO ignores guardian data for adults and for 12-18 pax who
                // provide their own document. Do not send conflicting data.
                passenger.GuardianDetails = null;
            }
        }

        private static void ApplyQuotedPanPolicy(IEnumerable<FlightObject.Passenger> passengers,
            CommonTbo.generaltbo.FareQuoteResponse quote)
        {
            if (HasFareQuoteFlag(quote, "IsPanRequiredAtBook") || HasFareQuoteFlag(quote, "IsPanRequiredAtTicket")) return;
            foreach (var passenger in passengers)
            {
                passenger.PAN = null;
                if (passenger.GuardianDetails != null) passenger.GuardianDetails.PAN = null;
            }
        }


        // ----------------------------------------------------------------------------------
        // ðŸ› ï¸ HELPER 1: Fare Division (The Rejection Fix)
        // ----------------------------------------------------------------------------------
        private List<FlightObject.Passenger> GetUpdatedPaxList(
     List<FlightObject.Passenger> originalPax,
     List<FlightObject.FareBreakdown> breakdown,
     string currency = "INR",
     CommonTbo.generaltbo.Fare? totalFare = null)
        {
            string json = WebApi.Services.FlightSupplierJson.Serialize(originalPax);
            var clonedPax = Newtonsoft.Json.JsonConvert.DeserializeObject<List<FlightObject.Passenger>>(json);
            var totalPassengerCount = Math.Max(1, clonedPax?.Count ?? 0);

            foreach (var pax in clonedPax ?? new List<FlightObject.Passenger>())
            {
                var fareData = breakdown.FirstOrDefault(x => x.PassengerType == pax.PaxType);

                if (fareData == null)
                {
                    // Fail loudly instead of silently sending a stale/zero fare to TBO
                    throw new InvalidOperationException(
                        $"No FareBreakdown entry found for PaxType {pax.PaxType} (Passenger: {pax.FirstName} {pax.LastName}).");
                }

                double count = fareData.PassengerCount > 0 ? (double)fareData.PassengerCount : 1.0;

                double baseFare = ToDouble(fareData.BaseFare) / count;
                double tax = ToDouble(fareData.Tax) / count;
                double yqTax = ToDouble(fareData.YQTax) / count;
                double txnFeePublished = ToDouble(fareData.AdditionalTxnFeePub) / count;
                double txnFeeOffered = ToDouble(fareData.AdditionalTxnFeeOfrd) / count;
                double pgCharge = ToDouble(fareData.PGCharge) / count;
                double otherCharges = ToDouble(fareData.OtherCharges) / count;
                double discount = ToDouble(fareData.Discount) / count;

                // Prefer the supplier's quoted totals. If a provider omits
                // them, use the documented component totals as a fallback.
                double publishedFare = ToDouble(fareData.PublishedFare) / count;
                if (publishedFare <= 0)
                    publishedFare = baseFare + tax + txnFeePublished + pgCharge + otherCharges - discount;

                double offeredFare = ToDouble(fareData.OfferedFare) / count;
                if (offeredFare <= 0)
                    offeredFare = baseFare + tax + txnFeeOffered + pgCharge + otherCharges - discount;

                pax.Fare = new FlightObject.Fare
                {
                    Currency = currency,
                    BaseFare = baseFare,
                    Tax = tax,
                    TransactionFee = ToDouble(fareData.TransactionFee) / count,
                    AirTransFee = ToDouble(fareData.AirTransFee) / count,
                    YQTax = yqTax,
                    AdditionalTxnFeePub = txnFeePublished,
                    AdditionalTxnFeeOfrd = txnFeeOffered,
                    PGCharge = pgCharge,
                    PublishedFare = publishedFare,
                    OfferedFare = offeredFare,
                    ServiceFee = ToDouble(fareData.ServiceFee) / count,
                    Discount = discount,
                    OtherCharges = otherCharges,
                    TdsOnCommission = ToDouble(fareData.TdsOnCommission) / count,
                    TdsOnPLB = ToDouble(fareData.TdsOnPLB) / count,
                    TdsOnIncentive = ToDouble(fareData.TdsOnIncentive) / count
                };

                if (totalFare != null)
                {
                    // YQTax is already included in Tax. For a single passenger,
                    // preserve the exact quoted totals, including supplier discounts.
                    if (totalPassengerCount == 1)
                    {
                        if (totalFare.PublishedFare > 0) pax.Fare.PublishedFare = totalFare.PublishedFare;
                        if (totalFare.OfferedFare > 0) pax.Fare.OfferedFare = totalFare.OfferedFare;
                    }
                    pax.Fare.TransactionFee = totalFare.TransactionFee / totalPassengerCount;
                    pax.Fare.AirTransFee = totalFare.AirTransFee / totalPassengerCount;
                    pax.Fare.ChargeBU = totalFare.ChargeBU
                        .Select(charge => new FlightObject.ChargeBreakdown
                        {
                            Key = charge.key,
                            Value = charge.value / totalPassengerCount
                        })
                        .ToList();
                }

                NormalizePassengerDocuments(pax);
            }
            return clonedPax ?? new List<FlightObject.Passenger>();
        }
        // ----------------------------------------------------------------------------------
        // ðŸ› ï¸ HELPER 2: Normalize TBO Response (Safe for JS)
        // ----------------------------------------------------------------------------------



        private sealed class NormalizedBookingResponse
        {
            public bool Success { get; init; }
            public string? PNR { get; init; }
        public string? BookingId { get; init; }
        public int ResponseStatus { get; init; }
        public int ErrorCode { get; init; }
        public string Message { get; init; } = string.Empty;
            public object? Response { get; init; }
        }

        private static NormalizedBookingResponse NormalizeTboResponse(generaltbo.ReturnMessageDataset? result)
        {
            if (result == null)
            {
                return new NormalizedBookingResponse
                {
                    Success = false,
                    Message = "Null Response from TBO"
                };
            }

            try
            {
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(result);
                var jObj = Newtonsoft.Json.Linq.JObject.Parse(json);

                // TBO returns Response=null as a JValue on supplier failures.
                // Read only JObject nodes before accessing child properties.
                var outerRes = jObj["Response"] as Newtonsoft.Json.Linq.JObject;
                var nestedResponse = outerRes?["Response"] as Newtonsoft.Json.Linq.JObject;
                var data = nestedResponse ?? outerRes ?? jObj;
                var itinerary = data["FlightItinerary"] as Newtonsoft.Json.Linq.JObject;
                var error = outerRes?["Error"] as Newtonsoft.Json.Linq.JObject;

                string? pnr = data["PNR"]?.ToString() ?? itinerary?["PNR"]?.ToString();
                string? bookingId = data["BookingId"]?.ToString() ?? itinerary?["BookingId"]?.ToString();

                int errorCode = ReadIntToken(error?["ErrorCode"])
                    ?? result.ErrorCode;
                string errorMessage = error?["ErrorMessage"]?.ToString()
                    ?? result.ErrorMessage
                    ?? result.Message
                    ?? "Booking failed at supplier end.";

                int status = ReadIntToken(data["Status"])
                    ?? ReadIntToken(outerRes?["ResponseStatus"])
                    ?? 0;

                bool isSuccess = status == 1 && errorCode == 0 && !string.IsNullOrEmpty(pnr) && pnr.Length > 2;

                if (!isSuccess)
                {
                    var errorMsg = outerRes?["Error"]?["ErrorMessage"]?.ToString() ?? "Booking Failed: Structure Mismatch";
                    return new NormalizedBookingResponse
                    {
                        Success = false,
                        ErrorCode = errorCode,
                        ResponseStatus = status,
                        Message = errorMessage
                    };
                }

                return new NormalizedBookingResponse
                {
                    Success = true,
                    PNR = pnr,
                    BookingId = bookingId,
                    ResponseStatus = status,
                    ErrorCode = errorCode,
                    Message = "Success",
                    Response = ParseSupplierResponse(result.RawResponseJson)
                };
            }
            catch (Exception ex)
            {
                return new NormalizedBookingResponse
                {
                    Success = false,
                    ErrorCode = result.ErrorCode,
                    Message = !string.IsNullOrWhiteSpace(result.ErrorMessage)
                        ? result.ErrorMessage
                        : "Unable to parse supplier booking response."
                };
            }
        }




}
