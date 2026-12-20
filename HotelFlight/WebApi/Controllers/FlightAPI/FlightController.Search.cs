using FlightObject;
using Flightobject;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TBOFlight;
using WebApi.Models.FlightAPI;
using SearchRequest = Flightobject.SearchRequest;

namespace WebApi.Controllers.FlightAPI;

public partial class FlightController
{
    [HttpPost("SearchFlightsAsync")]
    public async Task<ActionResult<SearchResponse>> SearchFlightsAsync([FromBody] SearchRequest searchRequest)
    {
        var requestJson = SerializeRequestJson(searchRequest);
        if (searchRequest?.IsSpecialReturn == true)
            searchRequest.JourneyType = JourneyType.SpecialReturn;

        var searchValidationErrors = FlightSearchValidator.Validate(searchRequest);
        if (searchValidationErrors.Any())
        {
            return BadRequest(new
            {
                Status = "ValidationFailed",
                Message = "Search request failed validation checks.",
                Errors = searchValidationErrors
            });
        }

        try
        {
            var flightResponse = await ExecuteFlightStageAsync(
                "Search",
                searchRequest!.TokenId,
                null,
                null,
                null,
                searchRequest.JourneyType is JourneyType.Return or JourneyType.SpecialReturn,
                () => _tbo.FlightSearchAsync(searchRequest),
                SummarizeSearch,
                operation: "Search",
                requestJson: requestJson);

            if (flightResponse == null || flightResponse.TimedOut || flightResponse.TransportError != null || flightResponse.Response == null)
            {
                var status = flightResponse?.TimedOut == true ? 504 : 502;
                return StatusCode(status, new
                {
                    Status = flightResponse?.TimedOut == true ? "Timeout" : "Failed",
                    Category = flightResponse?.TimedOut == true ? "SupplierSearchTimeout" : "SupplierTransportError",
                    Message = flightResponse?.TransportError ?? "No valid response received from TBO Search service.",
                    SupplierHttpStatusCode = string.IsNullOrWhiteSpace(flightResponse?.RawResponseJson) ? (int?)null : flightResponse.HttpStatusCode,
                    SupplierResponse = GetSupplierResponse(flightResponse)
                });
            }

            if (flightResponse?.Response?.Error?.ErrorCode == 6)
            {
                return Unauthorized(new
                {
                    Status = "Failed",
                    ErrorCode = 6,
                    Message = "Invalid Token. Please re-generate a fresh token.",
                    SupplierResponse = GetSupplierResponse(flightResponse)
                });
            }

            if (flightResponse?.Response?.Error != null &&
                flightResponse.Response.Error.ErrorCode != 0)
            {
                return BadRequest(new
                {
                    Status = "Failed",
                    ErrorCode = flightResponse.Response.Error.ErrorCode,
                    Message = flightResponse.Response.Error.ErrorMessage,
                    SupplierResponse = GetSupplierResponse(flightResponse)
                });
            }

            if (flightResponse?.Response?.Results != null && flightResponse.Response.Results.Any())
            {
                if (string.IsNullOrWhiteSpace(flightResponse.Response.TraceId))
                    return StatusCode(502, new { Message = "Supplier search did not return a TraceId." });
                await _workflow.SaveSearchAsync(_runtime, flightResponse.Response.TraceId,
                    JsonConvert.SerializeObject(flightResponse.Response.Results.SelectMany(group => group)
                        .Select(result => result.ResultIndex).Where(index => !string.IsNullOrWhiteSpace(index)).Distinct()));
                var parsedFlightDetails = ParseFlightDetails(flightResponse, searchRequest!);
                return Ok(new SearchResponse
                {
                    Success = true,
                    Message = "Flight search successful.",
                    Response = parsedFlightDetails,
                    TotalResults = flightResponse.Response.Results.Sum(r => r?.Count ?? 0),
                    SupplierResponse = GetSupplierResponse(flightResponse)
                });
            }

            return NotFound(new
            {
                Success = false,
                Message = "No flights found.",
                TotalResults = 0,
                SupplierResponse = GetSupplierResponse(flightResponse)
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Flight search failed: {ex.Message}");
            return StatusCode(502, new { Status = "Failed", Message = ex.Message });
        }
    }

    [HttpPost("GetFareRule")]
    public async Task<IActionResult> GetFareRule([FromBody] FareRuleRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.TokenId) || string.IsNullOrWhiteSpace(request.TraceId) || string.IsNullOrWhiteSpace(request.ResultIndex))
            return BadRequest(new { Status = "Failed", Message = "TokenId, TraceId and ResultIndex are mandatory." });

        var requestJson = SerializeRequestJson(request);
        FareRuleRoot? result;
        try
        {
            result = await ExecuteFlightStageAsync(
                "FareRule",
                request.TokenId,
                request.TraceId,
                request.ResultIndex,
                null,
                null,
                () => _tbo.GetFareRuleAsync(request),
                SummarizeFareRule,
                operation: "GetFareRule",
                requestJson: requestJson);
        }
        catch (TaskCanceledException ex)
        {
            return StatusCode(504, new { Status = "Timeout", Message = ex.Message, Action = "Retry FareRule with the same TraceId only if the TraceId is still valid." });
        }
        catch (Exception ex)
        {
            return StatusCode(502, new { Status = "Failed", Message = ex.Message, FailureType = "TransportError" });
        }

        if (result == null)
            return StatusCode(502, new { Status = "Failed", Message = "No response received from TBO." });

        if (result.TimedOut || result.TransportError != null || result.Response == null)
            return StatusCode(result.TimedOut ? 504 : 502, new { Status = "Failed", Message = result.TransportError ?? "No valid FareRule response received from TBO.", SupplierResponse = GetSupplierResponse(result) });

        if (result.Response?.Error?.ErrorCode == 6)
            return Unauthorized(new { Status = "Failed", ErrorCode = 6, Message = "Invalid Token. Please re-generate a fresh token.", SupplierResponse = GetSupplierResponse(result) });

        if (result.Response?.Error != null && result.Response.Error.ErrorCode != 0)
            return BadRequest(new { Status = "Failed", ErrorCode = result.Response.Error.ErrorCode, Message = result.Response.Error.ErrorMessage, SupplierResponse = GetSupplierResponse(result) });

        if (string.IsNullOrWhiteSpace(result.Response?.TraceId) ||
            !string.Equals(result.Response.TraceId.Trim(), request.TraceId.Trim(), StringComparison.Ordinal))
            return BadRequest(new
            {
                Status = "ValidationFailed",
                Message = "FareRule response TraceId does not match the booking session."
            });

        return Ok(new { Status = "Success", Data = result, SupplierResponse = GetSupplierResponse(result) });
    }

    [HttpPost("GetSSR")]
    public async Task<IActionResult> GetSSR([FromBody] SSRRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.TokenId) || string.IsNullOrWhiteSpace(request.TraceId) || string.IsNullOrWhiteSpace(request.ResultIndex))
            return BadRequest(new { Status = "Failed", Message = "TokenId, TraceId and ResultIndex are mandatory." });

        var requestJson = SerializeRequestJson(request);
        string? jsonResult;
        try
        {
            jsonResult = await ExecuteFlightStageAsync(
                "SSR",
                request.TokenId,
                request.TraceId,
                request.ResultIndex,
                null,
                null,
                () => _tbo.GetSSRAsync(request),
                SummarizeSsr,
                operation: "GetSSR",
                requestJson: requestJson);
        }
        catch (TaskCanceledException ex)
        {
            return StatusCode(504, new { Status = "Timeout", Message = ex.Message, Action = "Retry SSR only while the TraceId is valid." });
        }
        catch (Exception ex)
        {
            return StatusCode(502, new { Status = "Failed", Message = ex.Message, FailureType = "TransportError" });
        }
        if (string.IsNullOrWhiteSpace(jsonResult))
            return StatusCode(502, new { Status = "Failed", Message = "No response received from TBO SSR service." });

        try
        {
            var supplierJson = JObject.Parse(jsonResult);
            var error = supplierJson["Response"]?["Error"] ?? supplierJson["Error"];
            var errorCode = error?["ErrorCode"]?.Value<int>() ?? 0;
            if (errorCode == 6)
                return Unauthorized(new { Status = "Failed", ErrorCode = 6, Message = "Invalid Token. Please re-generate a fresh token.", SupplierResponse = ParseSupplierResponse(jsonResult) });

            if (errorCode != 0)
            {
                var errorMessage = error?["ErrorMessage"]?.Value<string>()
                    ?? "SSR request failed at supplier end.";
                var traceExpired = errorMessage.Contains("TraceId", StringComparison.OrdinalIgnoreCase) &&
                    errorMessage.Contains("expired", StringComparison.OrdinalIgnoreCase);

                return BadRequest(new
                {
                    Status = "Failed",
                    ErrorCode = errorCode,
                    Message = errorMessage,
                    Action = traceExpired ? "FreshSearchRequired" : "RetrySSR",
                    Retryable = !traceExpired,
                    SupplierResponse = ParseSupplierResponse(jsonResult)
                });
            }

            var response = supplierJson["Response"];
            var responseTraceId = response?["TraceId"]?.Value<string>();
            if (string.IsNullOrWhiteSpace(responseTraceId) ||
                !string.Equals(responseTraceId.Trim(), request.TraceId.Trim(), StringComparison.Ordinal))
                return BadRequest(new
                {
                    Status = "ValidationFailed",
                    Message = "SSR response TraceId does not match the booking session.",
                    SupplierResponse = ParseSupplierResponse(jsonResult)
                });
        }
        catch (JsonException)
        {
            return StatusCode(502, new { Status = "Failed", Message = "Invalid JSON response from TBO SSR service." });
        }

        return Content(jsonResult, "application/json");
    }

    [HttpPost("GetFareQuote")]
    public async Task<IActionResult> GetFareQuote([FromBody] FareQuoteRequest request)
    {
        if (request == null)
            return BadRequest(new { Status = "Failed", Message = "Request body is missing." });
        if (string.IsNullOrWhiteSpace(request.TokenId))
            return BadRequest(new { Status = "Failed", Message = "TokenId is mandatory." });
        if (string.IsNullOrWhiteSpace(request.TraceId))
            return BadRequest(new { Status = "Failed", Message = "TraceId is mandatory." });
        if (string.IsNullOrWhiteSpace(request.ResultIndex))
            return BadRequest(new { Status = "Failed", Message = "ResultIndex is mandatory." });

        var requestJson = SerializeRequestJson(request);
        try
        {
            var result = await ExecuteFlightStageAsync(
                "FareQuote",
                request.TokenId,
                request.TraceId,
                request.ResultIndex,
                null,
                null,
                () => _tbo.GetFareQuoteAsync(request),
                SummarizeFareQuote,
                operation: "GetFareQuote",
                requestJson: requestJson);
            if (FareQuoteFailure(result) is { } quoteFailure) return quoteFailure;

            int errorCode = result.Error?.ErrorCode ?? result.ErrorCode ?? 0;
            string errorMessage = result.Error?.ErrorMessage ?? string.Empty;

            if (errorCode != 0)
            {
                if (errorCode == 6)
                    return Unauthorized(new
                    {
                        Status = "Failed",
                        ErrorCode = 6,
                        Message = "Invalid Token. Please re-generate a fresh token to proceed further.",
                        SupplierResponse = GetSupplierResponse(result)
                    });

                if (errorMessage.Contains("expired", StringComparison.OrdinalIgnoreCase))
                    return BadRequest(new
                    {
                        Status = "Failed",
                        ErrorCode = errorCode,
                        Message = "Your session (TraceId) has expired. Please initiate a fresh search within 15 minutes.",
                        SupplierResponse = GetSupplierResponse(result)
                    });

                return BadRequest(new
                {
                    Status = "Failed",
                    ErrorCode = errorCode,
                    Message = string.IsNullOrEmpty(errorMessage) ? "Fare quote retrieval failed." : errorMessage,
                    SupplierResponse = GetSupplierResponse(result)
                });
            }

            if (result.Results == null)
                return StatusCode(502, new { Status = "Failed", Message = "Fare quote response is empty or malformed.", SupplierResponse = GetSupplierResponse(result) });

            var identityErrors = ValidateFareQuoteIdentity(
                result,
                request.TraceId,
                request.ResultIndex);
            if (identityErrors.Any())
            {
                return BadRequest(new
                {
                    Status = "ValidationFailed",
                    Message = "FareQuote response identity does not match the booking session.",
                    Errors = identityErrors,
                    SupplierResponse = GetSupplierResponse(result)
                });
            }

            return Ok(new
            {
                Status = "Success",
                Message = "Fare quote retrieved successfully",
                Data = result,
                SupplierResponse = GetSupplierResponse(result)
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Flight fare quote failed: {ex.Message}");
            return StatusCode(502, new { Status = "Failed", Message = ex.Message });
        }
    }
        public static ResponseDto ParseFlightDetails(FlightResponse flightSearchResult, Flightobject.SearchRequest searchRequest)
        {
            // 1. Initialize ResponseDto
            var responseModel = new ResponseDto
            {
                Results = null,
                Error = new ErrorDto { ErrorCode = 0, ErrorMessage = string.Empty },
                TraceId = flightSearchResult.Response?.TraceId ?? string.Empty,
                TokenId = "session:" + flightSearchResult.Response?.TraceId,
                Origin = flightSearchResult.Response?.Origin ?? "Unknown"
            };

            // 2. Check for Null Results
            if (flightSearchResult?.Response?.Results == null || !flightSearchResult.Response.Results.Any())
            {
                responseModel.Results = searchRequest.JourneyType is JourneyType.Return or JourneyType.SpecialReturn
                    ? new ResultsDto { Onward = new List<FlightOptionDto>(), Return = new List<FlightOptionDto>() }
                    : new List<FlightOptionDto>();
                return responseModel;
            }

            // --- Local Function for Conversion Logic ---
            List<FlightOptionDto> ConvertToFlightOptionDtos(List<FlightOption> resultList, string flightType)
            {
                return resultList?.Select(result => new FlightOptionDto
                {
                    FlightType = flightType,
                    IsLCC = result.IsLCC,
                    IsHoldAllowed = result.IsHoldAllowed,
                    AirlineCode = result.AirlineCode,
                    IsRefundable = result.IsRefundable,
                    ResultIndex = result.ResultIndex,
                    FareInclusions = result.FareInclusions,
                    FirstNameFormat = result.FirstNameFormat,
                    IsBookableIfSeatNotAvailable = result.IsBookableIfSeatNotAvailable,
                    IsFreeMealAvailable = result.IsFreeMealAvailable,
                    IsHoldAllowedWithSSR = result.IsHoldAllowedWithSSR,
                    IsHoldMandatoryWithSSR = result.IsHoldMandatoryWithSSR,
                    LastNameFormat = result.LastNameFormat,
                    IsPanRequiredAtBook = result.IsPanRequiredAtBook,
                    IsPanRequiredAtTicket = result.IsPanRequiredAtTicket,
                    IsPassportRequiredAtBook = result.IsPassportRequiredAtBook,
                    IsPassportRequiredAtTicket = result.IsPassportRequiredAtTicket,
                    GSTAllowed = result.GSTAllowed,
                    IsCouponAppilcable = result.IsCouponAppilcable,
                    IsGSTMandatory = result.IsGSTMandatory,
                    AirlineRemark = result.AirlineRemark,
                    IsPassportFullDetailRequiredAtBook = result.IsPassportFullDetailRequiredAtBook,
                    ResultFareType = result.ResultFareType,
                    Source = result.Source,

                    Fare = result.Fare != null ? new FareDto
                    {
                        ServiceFeeDisplayType = result.Fare.ServiceFeeDisplayType,
                        Currency = result.Fare.Currency,
                        BaseFare = result.Fare.BaseFare,
                        Tax = result.Fare.Tax,
                        TaxBreakup = result.Fare.TaxBreakup?.Select(tb => new TaxBreakupItemDto
                        {
                            Key = tb.Key,
                            Value = tb.Value
                        }).ToList() ?? new List<TaxBreakupItemDto>(),
                        YQTax = result.Fare.YQTax,
                        AdditionalTxnFeeOfrd = (int)result.Fare.AdditionalTxnFeeOfrd,
                        AdditionalTxnFeePub = result.Fare.AdditionalTxnFeePub,
                        PGCharge = result.Fare.PGCharge,
                        OtherCharges = result.Fare.OtherCharges,
                        ChargeBU = result.Fare.ChargeBU?.Select(st => new ChargeBUItemDto
                        {
                            Key = st.Key,
                            Value = st.Value
                        }).ToList() ?? new List<ChargeBUItemDto>(),
                        Discount = result.Fare.Discount,
                        PublishedFare = result.Fare.PublishedFare,
                        CommissionEarned = result.Fare.CommissionEarned,
                        PLBEarned = result.Fare.PLBEarned,
                        IncentiveEarned = result.Fare.IncentiveEarned,
                        OfferedFare = result.Fare.OfferedFare,
                        TdsOnCommission = result.Fare.TdsOnCommission,
                        TdsOnPLB = result.Fare.TdsOnPLB,
                        TdsOnIncentive = result.Fare.TdsOnIncentive,
                        ServiceFee = result.Fare.ServiceFee,
                        TotalBaggageCharges = result.Fare.TotalBaggageCharges,
                        TotalMealCharges = result.Fare.TotalMealCharges,
                        TotalSeatCharges = result.Fare.TotalSeatCharges,
                        TotalSpecialServiceCharges = result.Fare.TotalSpecialServiceCharges,
                    } : new FareDto(),

                    FareBreakdown = result.FareBreakdown?.Select(fb => new FareBreakdownItemDto
                    {
                        Currency = fb.Currency,
                        PassengerType = fb.PassengerType,
                        PassengerCount = fb.PassengerCount,
                        BaseFare = fb.BaseFare,
                        Tax = fb.Tax,
                        TaxBreakup = fb.TaxBreakUp?.Select(tb => new TaxBreakupItemDto
                        {
                            Key = tb.Key,
                            Value = tb.Value
                        }).ToList() ?? new List<TaxBreakupItemDto>(),
                        YQTax = fb.YQTax,
                        AdditionalTxnFeeOfrd = (int)fb.AdditionalTxnFeeOfrd,
                        AdditionalTxnFeePub = fb.AdditionalTxnFeePub,
                        PGCharge = fb.PGCharge,
                        SupplierReissueCharges = fb.SupplierReissueCharges
                    }).ToList() ?? new List<FareBreakdownItemDto>(),

                    Segments = result.Segments?.Select(segmentList => segmentList?.Select(segment => new SegmentDto
                    {
                        Baggage = segment.Baggage,
                        CabinBaggage = segment.CabinBaggage,
                        CabinClass = segment.CabinClass,
                        SupplierFareClass = segment.SupplierFareClass,
                        TripIndicator = segment.TripIndicator,
                        SegmentIndicator = segment.SegmentIndicator,
                        Airline = segment.Airline != null ? new AirlineDto
                        {
                            AirlineCode = segment.Airline.AirlineCode,
                            AirlineName = segment.Airline.AirlineName,
                            FlightNumber = segment.Airline.FlightNumber,
                            FareClass = segment.Airline.FareClass,
                            OperatingCarrier = segment.Airline.OperatingCarrier
                        } : new AirlineDto(),
                        NoOfSeatAvailable = segment.NoOfSeatAvailable,
                        Origin = segment.Origin != null ? new FlightPointDto
                        {
                            Airport = segment.Origin.Airport != null ? new AirportDto
                            {
                                AirportCode = segment.Origin.Airport.AirportCode,
                                AirportName = segment.Origin.Airport.AirportName,
                                Terminal = segment.Origin.Airport.Terminal,
                                CityCode = segment.Origin.Airport.CityCode,
                                CityName = segment.Origin.Airport.CityName,
                                CountryCode = segment.Origin.Airport.CountryCode,
                                CountryName = segment.Origin.Airport.CountryName
                            } : new AirportDto(),
                            DepTime = segment.Origin.DepTime
                        } : new FlightPointDto(),
                        Destination = segment.Destination != null ? new FlightPointDto
                        {
                            Airport = segment.Destination.Airport != null ? new AirportDto
                            {
                                AirportCode = segment.Destination.Airport.AirportCode,
                                AirportName = segment.Destination.Airport.AirportName,
                                Terminal = segment.Destination.Airport.Terminal,
                                CityCode = segment.Destination.Airport.CityCode,
                                CityName = segment.Destination.Airport.CityName,
                                CountryCode = segment.Destination.Airport.CountryCode,
                                CountryName = segment.Destination.Airport.CountryName
                            } : new AirportDto(),
                            ArrTime = segment.Destination.ArrTime
                        } : new FlightPointDto(),
                        Duration = segment.Duration,
                        GroundTime = segment.GroundTime,
                        Mile = segment.Mile,
                        StopOver = segment.StopOver,
                        FlightInfoIndex = segment.FlightInfoIndex,
                        StopPoint = segment.StopPoint,
                        StopPointArrivalTime = segment.StopPointArrivalTime,
                        StopPointDepartureTime = segment.StopPointDepartureTime,
                        Craft = segment.Craft,
                        Remark = segment.Remark,
                        IsETicketEligible = segment.IsETicketEligible,
                        FlightStatus = segment.FlightStatus,
                        Status = segment.Status,
                    }).ToList() ?? new List<SegmentDto>()).ToList() ?? new List<List<SegmentDto>>(),

                    LastTicketDate = result.LastTicketDate,
                    TicketAdvisory = result.TicketAdvisory,

                    FareRules = result.FareRules?.Select(fr => new FareRuleDto
                    {
                        Origin = fr.Origin,
                        Destination = fr.Destination,
                        Airline = fr.Airline,
                        FareBasisCode = fr.FareBasisCode,
                        FareRuleDetail = fr.FareRuleDetail,
                        FareRestriction = fr.FareRestriction,
                        FareFamilyCode = fr.FareFamilyCode,
                        FareRuleIndex = fr.FareRuleIndex,
                    }).ToList() ?? new List<FareRuleDto>(),

                    PenaltyCharges = result.PenaltyCharges != null ? new PenaltyChargesDto
                    {
                        ReissueCharge = result.PenaltyCharges.ReissueCharge,
                        CancellationCharge = result.PenaltyCharges.CancellationCharge
                    } : new PenaltyChargesDto(),

                    ValidatingAirline = result.ValidatingAirline,

                    FareClassification = result.FareClassification != null ? new FareClassificationDto
                    {
                        Color = result.FareClassification.Color,
                        Type = result.FareClassification.Type
                    } : new FareClassificationDto()

                }).ToList() ?? new List<FlightOptionDto>();
            }

            // 3. Logic: Handle Journey Type
            if (searchRequest.JourneyType is JourneyType.Return or JourneyType.SpecialReturn)
            {
                var allResults = flightSearchResult.Response.Results;

                int pageNumber = searchRequest.PageNumber > 0 ? searchRequest.PageNumber : 1;
                int pageSize = searchRequest.PageSize > 0 ? searchRequest.PageSize : 10;

                // âœ… CASE 1: DOMESTIC RETURN (TBO 2 lists bhejega)
                // Aapka purana logic exactly waisa hi rakha hai
                if (allResults.Count == 2 && allResults[0] != null && allResults[1] != null)
                {
                    responseModel.Results = new ResultsDto
                    {
                        Onward = ConvertToFlightOptionDtos(allResults[0], "Onward")
                            .Skip((pageNumber - 1) * pageSize)
                            .Take(pageSize)
                            .ToList(),
                        Return = ConvertToFlightOptionDtos(allResults[1], "Return")
                            .Skip((pageNumber - 1) * pageSize)
                            .Take(pageSize)
                            .ToList()
                    };
                }
                // âœ… CASE 2: INTERNATIONAL RETURN (TBO sirf 1 list bhejega)
                // Structure change nahi kiya, pura data Onward me bhej diya
                else if (allResults.Count == 1 && allResults[0] != null)
                {
                    responseModel.Results = new ResultsDto
                    {
                        Onward = ConvertToFlightOptionDtos(allResults[0], "InternationalReturn")
                            .Skip((pageNumber - 1) * pageSize)
                            .Take(pageSize)
                            .ToList(),
                        Return = new List<FlightOptionDto>() // Ise khali chhod diya
                    };
                }
                else
                {
                    // Fail-safe: Agar API ne ajeeb sa null bhej diya
                    responseModel.Results = new ResultsDto { Onward = new List<FlightOptionDto>(), Return = new List<FlightOptionDto>() };
                    return responseModel;
                }

                responseModel.ResponseStatus = flightSearchResult.Response.ResponseStatus;
                responseModel.Error = flightSearchResult.Response.Error != null ? new ErrorDto
                {
                    ErrorCode = flightSearchResult.Response.Error.ErrorCode,
                    ErrorMessage = flightSearchResult.Response.Error.ErrorMessage ?? string.Empty
                } : new ErrorDto();
            }
            else // One-Way or Multi-City
            {
                var resultList = flightSearchResult.Response.Results.FirstOrDefault();
                if (resultList == null)
                {
                    responseModel.Results = new List<FlightOptionDto>();
                    return responseModel;
                }

                int pageNumber = searchRequest.PageNumber > 0 ? searchRequest.PageNumber : 1;
                int pageSize = searchRequest.PageSize > 0 ? searchRequest.PageSize : 30;

                responseModel.Results = ConvertToFlightOptionDtos(resultList, searchRequest.JourneyType == JourneyType.MultiCity ? "MultiCity" : "OneWay")
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                responseModel.ResponseStatus = flightSearchResult.Response.ResponseStatus;
                responseModel.Error = flightSearchResult.Response.Error != null ? new ErrorDto
                {
                    ErrorCode = flightSearchResult.Response.Error.ErrorCode,
                    ErrorMessage = flightSearchResult.Response.Error.ErrorMessage ?? string.Empty
                } : new ErrorDto();
            }

            return responseModel;
        }

}
