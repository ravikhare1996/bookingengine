using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Text;
using System.Threading.Tasks;
//using System.Web.Script.Serialization;
using CommonTbo;
using Newtonsoft.Json;
namespace FlightWeberviceTbo
{
   public class FlightFareQuoteTbo
    {
        generaltbo.ReturnMessageDataset objMsg;
        generaltbo.FareQuoteObject FareQuoteObject;
        public generaltbo.ReturnMessageDataset FlightFareQuote(string TokenId, string TraceId, string ResultIndex, string AirlineCode)
        {
            string requestdata = "{" +
            "\"EndUserIp\": \"192.168.10.10\"," +
            "\"TokenId\": \"" + TokenId + "\"," +
             "\"TraceId\":\"" + TraceId + "\"," +
            "\"ResultIndex\": \"" + ResultIndex + "\"," +
             "\"AirlineCode\": \"" + AirlineCode + "\"" +
            "}";

            //Live URL
            string output = common.GetResponse(requestdata, "https://tboapi.travelboutiqueonline.com/AirAPI_V10/AirService.svc/rest/FareQuote");

            //Test URL
           //  string output = common.GetResponse(requestdata, "http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest/FareQuote");


            FareQuoteObject = JsonConvert.DeserializeObject<generaltbo.FareQuoteObject>(output);
            objMsg = new generaltbo.ReturnMessageDataset();
            objMsg.StatusCode = FareQuoteObject.Response.ResponseStatus;
            if (objMsg.StatusCode == 1)
            {
                DataTable objResponse = new DataTable("Response");
                objResponse.Columns.Add("ResponseStatus");
                objResponse.Columns.Add("ErrorCode");
                objResponse.Columns.Add("ErrorMessage");
                objResponse.Columns.Add("TraceId");


                objResponse.Rows.Add(new object[] { FareQuoteObject.Response.ResponseStatus,
                  FareQuoteObject.Response.Error.ErrorCode,
                  FareQuoteObject.Response.Error.ErrorMessage,
                  FareQuoteObject.Response.TraceId,
                  });


                DataTable objResults = new DataTable("Results");
                objResults.Columns.Add("ResultIndex");
                objResults.Columns.Add("Source");
                objResults.Columns.Add("IsLCC");
                objResults.Columns.Add("IsRefundable");
                objResults.Columns.Add("IsGSTMandatory");
                objResults.Columns.Add("AirlineRemark");
                objResults.Columns.Add("Currency");  //Start Fare Table
                objResults.Columns.Add("BaseFare");
                objResults.Columns.Add("Tax");
                objResults.Columns.Add("YQTax");
                objResults.Columns.Add("AdditionalTxnFeeOfrd");
                objResults.Columns.Add("AdditionalTxnFeePub");
                objResults.Columns.Add("PGCharge");
                objResults.Columns.Add("OtherCharges");
                objResults.Columns.Add("Discount");
                objResults.Columns.Add("PublishedFare");
                objResults.Columns.Add("CommissionEarned");
                objResults.Columns.Add("PLBEarned");
                objResults.Columns.Add("IncentiveEarned");
                objResults.Columns.Add("OfferedFare");
                objResults.Columns.Add("TdsOnCommission");
                objResults.Columns.Add("TdsOnPLB");
                objResults.Columns.Add("TdsOnIncentive");
                objResults.Columns.Add("ServiceFee");
                objResults.Columns.Add("TotalBaggageCharges");
                objResults.Columns.Add("TotalMealCharges");
                objResults.Columns.Add("TotalSeatCharges");
                objResults.Columns.Add("TotalSpecialServiceCharges");
                objResults.Columns.Add("LastTicketDate");
                objResults.Columns.Add("TicketAdvisory");
                objResults.Columns.Add("AirlineCode");
                objResults.Columns.Add("ValidatingAirline");
               

                //Start Fare Tax Breakup
                DataTable objTaxBreakup = new DataTable("TaxBreakup");
                objTaxBreakup.Columns.Add("ResultIndex");
                objTaxBreakup.Columns.Add("key");
                objTaxBreakup.Columns.Add("value");

                //Start Fare Change BU
                DataTable objChangeBU = new DataTable("ChangeBU");
                objChangeBU.Columns.Add("ResultIndex");
                objChangeBU.Columns.Add("key");
                objChangeBU.Columns.Add("value");

                //Start Fare Breakdown
                DataTable objFareBreakdown = new DataTable("FareBreakdown");
                objFareBreakdown.Columns.Add("ResultIndex");
                objFareBreakdown.Columns.Add("Currency");
                objFareBreakdown.Columns.Add("PassengerType");
                objFareBreakdown.Columns.Add("PassengerCount");
                objFareBreakdown.Columns.Add("BaseFare");
                objFareBreakdown.Columns.Add("Tax");
                objFareBreakdown.Columns.Add("YQTax");
                objFareBreakdown.Columns.Add("AdditionalTxnFeeOfrd");
                objFareBreakdown.Columns.Add("AdditionalTxnFeePub");
                objFareBreakdown.Columns.Add("PGCharge");
                objFareBreakdown.Columns.Add("OtherCharges");
                objFareBreakdown.Columns.Add("PublishedFare");
                objFareBreakdown.Columns.Add("OfferedFare");
                objFareBreakdown.Columns.Add("AirlineCode");
                objFareBreakdown.Columns.Add("TaxTot");

                //Start Segment
                DataTable objSegments = new DataTable("Segments");
                objSegments.Columns.Add("ResultIndex");
                objSegments.Columns.Add("JournyStep");
                objSegments.Columns.Add("Baggage");
                objSegments.Columns.Add("CabinBaggage");
                objSegments.Columns.Add("TripIndicator");
                objSegments.Columns.Add("SegmentIndicator");
                objSegments.Columns.Add("Tax");
                objSegments.Columns.Add("YQTax");
                objSegments.Columns.Add("AdditionalTxnFeeOfrd");
                objSegments.Columns.Add("PGCharge");
                //objSegments.Columns.Add("NoOfSeatAvailable"); 
                objSegments.Columns.Add("AccumulatedDuration"); 
                objSegments.Columns.Add("Duration");
                objSegments.Columns.Add("GroundTime");
                objSegments.Columns.Add("Mile");
                objSegments.Columns.Add("StopOver");
                objSegments.Columns.Add("StopPoint");
                objSegments.Columns.Add("StopPointArrivalTime");
                objSegments.Columns.Add("StopPointDepartureTime");
                objSegments.Columns.Add("Craft");
                objSegments.Columns.Add("Remark");
                objSegments.Columns.Add("IsETicketEligible");
                objSegments.Columns.Add("FlightStatus");
                objSegments.Columns.Add("Status");
                objSegments.Columns.Add("TotalBaggageCharges");
                objSegments.Columns.Add("TotalMealCharges");
                //Airline
                objSegments.Columns.Add("AirlineCode");
                objSegments.Columns.Add("AirlineName");
                objSegments.Columns.Add("FlightNumber");
                objSegments.Columns.Add("FareClass");
                objSegments.Columns.Add("OperatingCarrier");
                objSegments.Columns.Add("OriginAirportCode");
                objSegments.Columns.Add("OriginAirportName");
                objSegments.Columns.Add("OriginTerminal");
                objSegments.Columns.Add("OriginCityCode");
                objSegments.Columns.Add("OriginCityName");
                objSegments.Columns.Add("OriginCountryCode");
                objSegments.Columns.Add("OriginCountryName");
                objSegments.Columns.Add("DepTime");
                //Destination
                objSegments.Columns.Add("DestinationAirportCode");
                objSegments.Columns.Add("DestinationAirportName");
                objSegments.Columns.Add("DestinationTerminal");
                objSegments.Columns.Add("DestinationCityCode");
                objSegments.Columns.Add("DestinationCityName");
                objSegments.Columns.Add("DestinationCountryCode");
                objSegments.Columns.Add("DestinationCountryName");
                objSegments.Columns.Add("ArrTime");



                //Start Fare Rule
                DataTable objFareRules = new DataTable("FareRules");
                objFareRules.Columns.Add("ResultIndex");
                objFareRules.Columns.Add("Origin");
                objFareRules.Columns.Add("Destination");
                objFareRules.Columns.Add("Airline");
                objFareRules.Columns.Add("FareBasisCode");
                objFareRules.Columns.Add("FareRuleDetail");
                objFareRules.Columns.Add("FareRestriction");
               
                if(FareQuoteObject.Response.Results!=null)
                {

                   
                            objResults.Rows.Add(new object[] { 
                            FareQuoteObject.Response.Results.ResultIndex,
                            FareQuoteObject.Response.Results.Source,
                            FareQuoteObject.Response.Results.IsLCC,
                            FareQuoteObject.Response.Results.IsRefundable,
                            FareQuoteObject.Response.Results.IsGSTMandatory,
                            FareQuoteObject.Response.Results.AirlineRemark,
                            //Fare
                            FareQuoteObject.Response.Results.Fare.Currency,
                            FareQuoteObject.Response.Results.Fare.BaseFare,
                            FareQuoteObject.Response.Results.Fare.Tax,
                            FareQuoteObject.Response.Results.Fare.YQTax,
                            FareQuoteObject.Response.Results.Fare.AdditionalTxnFeeOfrd,
                            FareQuoteObject.Response.Results.Fare.AdditionalTxnFeePub,
                            FareQuoteObject.Response.Results.Fare.PGCharge,
                            FareQuoteObject.Response.Results.Fare.OtherCharges,
                            FareQuoteObject.Response.Results.Fare.Discount,
                            FareQuoteObject.Response.Results.Fare.PublishedFare,
                            FareQuoteObject.Response.Results.Fare.CommissionEarned,
                            FareQuoteObject.Response.Results.Fare.PLBEarned,
                            FareQuoteObject.Response.Results.Fare.IncentiveEarned,
                            FareQuoteObject.Response.Results.Fare.OfferedFare,
                            FareQuoteObject.Response.Results.Fare.TdsOnCommission,
                            FareQuoteObject.Response.Results.Fare.TdsOnPLB,
                            FareQuoteObject.Response.Results.Fare.TdsOnIncentive,
                            FareQuoteObject.Response.Results.Fare.ServiceFee,
                            FareQuoteObject.Response.Results.Fare.TotalBaggageCharges,
                            FareQuoteObject.Response.Results.Fare.TotalMealCharges,
                            FareQuoteObject.Response.Results.Fare.TotalSeatCharges,
                            FareQuoteObject.Response.Results.Fare.TotalSpecialServiceCharges,
                            FareQuoteObject.Response.Results.LastTicketDate,
                            FareQuoteObject.Response.Results.TicketAdvisory,
                            FareQuoteObject.Response.Results.AirlineCode,
                            FareQuoteObject.Response.Results.ValidatingAirline
                          });
                  
                }
                            //Tax Breakup
                            if (FareQuoteObject.Response.Results.Fare.TaxBreakup.Count != null)
                            {

                                for (int k = 0; k < FareQuoteObject.Response.Results.Fare.TaxBreakup.Count; k++)
                                {
                                    objTaxBreakup.Rows.Add(new object[] { 
                                FareQuoteObject.Response.Results.ResultIndex,
                                FareQuoteObject.Response.Results.Fare.TaxBreakup[k].key,
                                FareQuoteObject.Response.Results.Fare.TaxBreakup[k].value
                            });
                                }
                            }
                            //Tax Change BU
                            if (FareQuoteObject.Response.Results.Fare.ChargeBU.Count != null)
                            {

                                for (int s = 0; s < FareQuoteObject.Response.Results.Fare.ChargeBU.Count; s++)
                                {
                                    objChangeBU.Rows.Add(new object[] { 
                                FareQuoteObject.Response.Results.ResultIndex,
                                FareQuoteObject.Response.Results.Fare.ChargeBU[s].key,
                                FareQuoteObject.Response.Results.Fare.ChargeBU[s].value
                            });
                                }
                            }
                            //Fare Breakup
                            if (FareQuoteObject.Response.Results.FareBreakdown.Count != null)
                            {

                                for (int k = 0; k < FareQuoteObject.Response.Results.FareBreakdown.Count; k++)
                                {
                                    objFareBreakdown.Rows.Add(new object[] { 
                                FareQuoteObject.Response.Results.ResultIndex,
                                FareQuoteObject.Response.Results.FareBreakdown[k].Currency,
                                FareQuoteObject.Response.Results.FareBreakdown[k].PassengerType,
                                FareQuoteObject.Response.Results.FareBreakdown[k].PassengerCount,
                                FareQuoteObject.Response.Results.FareBreakdown[k].BaseFare,
                                FareQuoteObject.Response.Results.FareBreakdown[k].Tax,
                                FareQuoteObject.Response.Results.FareBreakdown[k].YQTax,
                                FareQuoteObject.Response.Results.FareBreakdown[k].AdditionalTxnFeeOfrd,
                                FareQuoteObject.Response.Results.FareBreakdown[k].AdditionalTxnFeePub,
                                FareQuoteObject.Response.Results.FareBreakdown[k].PGCharge,
                                FareQuoteObject.Response.Results.Fare.OtherCharges,
                                FareQuoteObject.Response.Results.Fare.PublishedFare,
                                FareQuoteObject.Response.Results.Fare.OfferedFare,
                                FareQuoteObject.Response.Results.AirlineCode,
                                FareQuoteObject.Response.Results.Fare.Tax   //Total TaX
                            });
                                }
                                //Fare Rule
                                if (FareQuoteObject.Response.Results.FareRules.Count != null)
                                {

                                    for (int q = 0; q < FareQuoteObject.Response.Results.FareRules.Count; q++)
                                    {
                                        objFareRules.Rows.Add(new object[] { 
                                FareQuoteObject.Response.Results.ResultIndex,
                                FareQuoteObject.Response.Results.FareRules[q].Origin,
                                 FareQuoteObject.Response.Results.FareRules[q].Destination,
                                FareQuoteObject.Response.Results.FareRules[q].Airline,
                                FareQuoteObject.Response.Results.FareRules[q].FareBasisCode,
                                FareQuoteObject.Response.Results.FareRules[q].FareRuleDetail,
                                FareQuoteObject.Response.Results.FareRules[q].FareRestriction

                            });
                                    }
                                }
                                //Segments
                                if (FareQuoteObject.Response.Results.Segments.Count != null)
                                {
                                    for (int n = 0; n < FareQuoteObject.Response.Results.Segments.Count; n++)
                                    {
                                        for (int p = 0; p < FareQuoteObject.Response.Results.Segments[n].Count; p++)
                                        {

                                            objSegments.Rows.Add(new object[] { 
                                    FareQuoteObject.Response.Results.ResultIndex,n,
                                    FareQuoteObject.Response.Results.Segments[n][p].Baggage,
                                    FareQuoteObject.Response.Results.Segments[n][p].CabinBaggage,
                                    FareQuoteObject.Response.Results.Segments[n][p].TripIndicator,
                                    FareQuoteObject.Response.Results.Segments[n][p].SegmentIndicator,
                                    FareQuoteObject.Response.Results.Segments[n][p].Tax,
                                    FareQuoteObject.Response.Results.Segments[n][p].YQTax,
                                    FareQuoteObject.Response.Results.Segments[n][p].AdditionalTxnFeeOfrd,
                                    FareQuoteObject.Response.Results.Segments[n][p].PGCharge,
                                //    FareQuoteObject.Response.Results.Segments[n][p].NoOfSeatAvailable,
                                    FareQuoteObject.Response.Results.Segments[n][p].AccumulatedDuration,
                                    FareQuoteObject.Response.Results.Segments[n][p].Duration,
                                    FareQuoteObject.Response.Results.Segments[n][p].GroundTime,
                                    FareQuoteObject.Response.Results.Segments[n][p].Mile,
                                    FareQuoteObject.Response.Results.Segments[n][p].StopOver,
                                    FareQuoteObject.Response.Results.Segments[n][p].StopPoint,
                                    FareQuoteObject.Response.Results.Segments[n][p].StopPointArrivalTime,
                                    FareQuoteObject.Response.Results.Segments[n][p].StopPointDepartureTime,
                                    FareQuoteObject.Response.Results.Segments[n][p].Craft,
                                    FareQuoteObject.Response.Results.Segments[n][p].Remark,
                                    FareQuoteObject.Response.Results.Segments[n][p].IsETicketEligible,
                                    FareQuoteObject.Response.Results.Segments[n][p].FlightStatus,
                                    FareQuoteObject.Response.Results.Segments[n][p].Status,
                                     FareQuoteObject.Response.Results.Fare.TotalBaggageCharges,
                                     FareQuoteObject.Response.Results.Fare.TotalMealCharges,
                                    //Adding Airline
                                    FareQuoteObject.Response.Results.Segments[n][p].Airline.AirlineCode,
                                    FareQuoteObject.Response.Results.Segments[n][p].Airline.AirlineName,
                                    FareQuoteObject.Response.Results.Segments[n][p].Airline.FlightNumber,
                                    FareQuoteObject.Response.Results.Segments[n][p].Airline.FareClass,
                                    FareQuoteObject.Response.Results.Segments[n][p].Airline.OperatingCarrier,
                                    //Adding Origin
                                    FareQuoteObject.Response.Results.Segments[n][p].Origin.Airport.AirportCode,
                                    FareQuoteObject.Response.Results.Segments[n][p].Origin.Airport.AirportName,
                                    FareQuoteObject.Response.Results.Segments[n][p].Origin.Airport.Terminal,
                                    FareQuoteObject.Response.Results.Segments[n][p].Origin.Airport.CityCode,
                                    FareQuoteObject.Response.Results.Segments[n][p].Origin.Airport.CityName,
                                    FareQuoteObject.Response.Results.Segments[n][p].Origin.Airport.CountryCode,
                                    FareQuoteObject.Response.Results.Segments[n][p].Origin.Airport.CountryName,
                                    FareQuoteObject.Response.Results.Segments[n][p].Origin.DepTime,
                                     //Adding Destination
                                    FareQuoteObject.Response.Results.Segments[n][p].Destination.Airport.AirportCode,
                                    FareQuoteObject.Response.Results.Segments[n][p].Destination.Airport.AirportName,
                                    FareQuoteObject.Response.Results.Segments[n][p].Destination.Airport.Terminal,
                                    FareQuoteObject.Response.Results.Segments[n][p].Destination.Airport.CityCode,
                                    FareQuoteObject.Response.Results.Segments[n][p].Destination.Airport.CityName,
                                    FareQuoteObject.Response.Results.Segments[n][p].Destination.Airport.CountryCode,
                                    FareQuoteObject.Response.Results.Segments[n][p].Destination.Airport.CountryName,
                                    FareQuoteObject.Response.Results.Segments[n][p].Destination.ArrTime

                                    });




                                            ////Adding Destination
                                            //objDestination.Rows.Add(new object[] { 
                                            //
                                            //
                                            //
                                            //
                                            //
                                            //
                                            //
                                            //
                                            //Object.Response.Results[i][j].ResultIndex,
                                            //FlightSearchObject.Response.Results[i][j].Segments[n][p].Destination.Airport.AirportCode,
                                            //FlightSearchObject.Response.Results[i][j].Segments[n][p].Destination.Airport.AirportName,
                                            //FlightSearchObject.Response.Results[i][j].Segments[n][p].Destination.Airport.Terminal,
                                            //FlightSearchObject.Response.Results[i][j].Segments[n][p].Destination.Airport.CityCode,
                                            //FlightSearchObject.Response.Results[i][j].Segments[n][p].Destination.Airport.CityName,
                                            //FlightSearchObject.Response.Results[i][j].Segments[n][p].Destination.Airport.CountryCode,
                                            //FlightSearchObject.Response.Results[i][j].Segments[n][p].Destination.Airport.CountryName,
                                            //FlightSearchObject.Response.Results[i][j].Segments[n][p].Destination.ArrTime
                                            //  });

                                      

                                    }
                              


                           
                        }
                    }
                }
                DataSet ds = new DataSet();
                ds.Tables.Add(objResponse);
                ds.Tables.Add(objResults);
                ds.Tables.Add(objFareBreakdown);
                ds.Tables.Add(objTaxBreakup);
                ds.Tables.Add(objChangeBU);
                ds.Tables.Add(objSegments);
                ds.Tables.Add(objFareRules);
               // ds.Tables.Add(objDestination);
                objMsg.Data = ds;
                return objMsg;
            }
            else
            {

                DataSet ds = new DataSet();
                ds.Tables.Add("");
                objMsg.Data = ds;
                return objMsg;
            }
        }
    }
}
