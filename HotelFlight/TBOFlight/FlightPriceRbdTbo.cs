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
   

   public class FlightPriceRbdTbo
    {
        generaltbo.ReturnMessageDataset objMsg;
        generaltbo.FlightSearchObject FlightSearchObject;
        public generaltbo.ReturnMessageDataset FlightPriceRbd(string TokenId, string TraceID, String[] FlightResult, String[] Segment)
        {
            string requestdata = "{" +
            "\"AdultCount\": \"1\"," +
            "\"ChildCount\": \"1\"," +
            "\"InfantCount\": \"1\"," +
            "\"EndUserIp\": \"192.168.10.130\"," +
            "\"TokenId\": \"" + TokenId + "\"," +
            "\"TraceId\": \"" + TraceID + "\"," +
            "\"AirSearchResult\": [" +
            "{" +
            "\"ResultIndex\": \"" + FlightResult[0] + "\"," +
            "\"Source\": " + FlightResult[1] + "," +
            "\"IsLCC\":\"" + FlightResult[2] + "\"," +
            "\"IsRefundable\": \"" + FlightResult[3] + "\"," +
            "\"AirlineRemark\": \"" + FlightResult[5] + "\"," +
            "\"Segments\": [" +
            "[" +
            "{" +
            "\"TripIndicator\":" + Segment[0] + "," +
            "\"SegmentIndicator\": " + Segment[1] + "," +
            "\"Airline\": {" +
            "\"AirlineCode\": \"" + Segment[2] + "\"," +
            "\"AirlineName\": \"" + Segment[3] + "\"," +
            "\"FlightNumber\": \"" + Segment[4] + "\"," +
            "\"FareClass\": \"" + Segment[5] + "\"," +
            "\"OperatingCarrier\": \"" + Segment[6] + "\"" +
            "}" +
            "}" +
            "]" +
            "]" +
            "}" +
            "]" +
            "}";
                
            //    "{" +
            //"\"AdultCount\": \"1\"," +
            //"\"ChildCount\": \"1\"," +
            //"\"InfantCount\": \"1\"," +
            //"\"EndUserIp\": \"192.168.10.130\"," +
            //"\"TokenId\": \"" + TokenId + "\"," +
            //"\"TraceId\": \"" + TraceID + "\"," +
            //"\"AirSearchResult\": [" +
            //"{" +
            //"\"ResultIndex\": \"OB1\"," +
            //"\"Source\":  4," +
            //"\"IsLCC\": \"false\"," +
            //"\"IsRefundable\": \"true\"," +
            //"\"AirlineRemark\": \" \"," +
            //"\"Segments\": [" +
            //"[" +
            //"{" +
            //"\"TripIndicator\": 1," +
            //"\"SegmentIndicator\": 1," +
            //"\"Airline\": {" +
            //"\"AirlineCode\": \"AI\"," +
            //"\"AirlineName\": \"Air India\"," +
            //"\"FlightNumber\": \"349\"," +
            //"\"FareClass\":  \"C\"," +
            //"\"OperatingCarrier\": \"\"" +
            //"}" +
            //"}" +
            //"]" +
            //"]" +
            //"}" +
            //"]" +
            //"}";


            //Live
           string output = common.GetResponse(requestdata, "https://tboapi.travelboutiqueonline.com/AirAPI_V10/AirService.svc/PriceRBD");

            //Test
          //   string output = common.GetResponse(requestdata, "http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest/PriceRBD");
            FlightSearchObject = JsonConvert.DeserializeObject<generaltbo.FlightSearchObject>(output);
            objMsg = new generaltbo.ReturnMessageDataset();
            objMsg.StatusCode = FlightSearchObject.Response.ResponseStatus;
            if (objMsg.StatusCode == 1)
            {
                DataTable objResponse = new DataTable("Response");
                objResponse.Columns.Add("ResponseStatus");
                objResponse.Columns.Add("ErrorCode");
                objResponse.Columns.Add("ErrorMessage");
                objResponse.Columns.Add("TraceId");
                objResponse.Columns.Add("Origin");
                objResponse.Columns.Add("Destination");


                objResponse.Rows.Add(new object[] { FlightSearchObject.Response.ResponseStatus,
                  FlightSearchObject.Response.Error.ErrorCode,
                  FlightSearchObject.Response.Error.ErrorMessage,
                  FlightSearchObject.Response.TraceId,
                  FlightSearchObject.Response.Origin,
                  FlightSearchObject.Response.Destination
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
                objFareBreakdown.Columns.Add("PGCharge");

                //Start Fare Rule
                DataTable objFareRules = new DataTable("FareRules");
                objFareRules.Columns.Add("ResultIndex");
                objFareRules.Columns.Add("Origin");
                objFareRules.Columns.Add("Airline");
                objFareRules.Columns.Add("FareBasisCode");
                objFareRules.Columns.Add("FareRuleDetail");
                objFareRules.Columns.Add("FareRestriction");

                //Start Segment
                DataTable objSegments = new DataTable("Segments");
                objSegments.Columns.Add("ResultIndex");
                objSegments.Columns.Add("Baggage");
                objSegments.Columns.Add("CabinBaggage");
                objSegments.Columns.Add("TripIndicator");
                objSegments.Columns.Add("SegmentIndicator");
                objSegments.Columns.Add("Tax");
                objSegments.Columns.Add("YQTax");
                objSegments.Columns.Add("AdditionalTxnFeeOfrd");
                objSegments.Columns.Add("PGCharge");
                objSegments.Columns.Add("NoOfSeatAvailable");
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





                if (FlightSearchObject.Response.Results.Count != 0)
                {

                    for (int i = 0; i < FlightSearchObject.Response.Results.Count; i++)
                    {
                        for (int j = 0; j < FlightSearchObject.Response.Results[i].Count; j++)
                        {
                            objResults.Rows.Add(new object[] { 
                            FlightSearchObject.Response.Results[i][j].ResultIndex,
                            FlightSearchObject.Response.Results[i][j].Source,
                            FlightSearchObject.Response.Results[i][j].IsLCC,
                            FlightSearchObject.Response.Results[i][j].IsRefundable,
                            FlightSearchObject.Response.Results[i][j].IsGSTMandatory,
                            FlightSearchObject.Response.Results[i][j].AirlineRemark,
                            //Fare
                            FlightSearchObject.Response.Results[i][j].Fare.Currency,
                            FlightSearchObject.Response.Results[i][j].Fare.BaseFare,
                            FlightSearchObject.Response.Results[i][j].Fare.Tax,
                            FlightSearchObject.Response.Results[i][j].Fare.YQTax,
                            FlightSearchObject.Response.Results[i][j].Fare.AdditionalTxnFeeOfrd,
                            FlightSearchObject.Response.Results[i][j].Fare.AdditionalTxnFeePub,
                            FlightSearchObject.Response.Results[i][j].Fare.PGCharge,
                            FlightSearchObject.Response.Results[i][j].Fare.OtherCharges,
                            FlightSearchObject.Response.Results[i][j].Fare.Discount,
                            FlightSearchObject.Response.Results[i][j].Fare.PublishedFare,
                            FlightSearchObject.Response.Results[i][j].Fare.CommissionEarned,
                            FlightSearchObject.Response.Results[i][j].Fare.PLBEarned,
                            FlightSearchObject.Response.Results[i][j].Fare.IncentiveEarned,
                            FlightSearchObject.Response.Results[i][j].Fare.OfferedFare,
                            FlightSearchObject.Response.Results[i][j].Fare.TdsOnCommission,
                            FlightSearchObject.Response.Results[i][j].Fare.TdsOnPLB,
                            FlightSearchObject.Response.Results[i][j].Fare.TdsOnIncentive,
                            FlightSearchObject.Response.Results[i][j].Fare.ServiceFee,
                            FlightSearchObject.Response.Results[i][j].Fare.TotalBaggageCharges,
                            FlightSearchObject.Response.Results[i][j].Fare.TotalMealCharges,
                            FlightSearchObject.Response.Results[i][j].Fare.TotalSeatCharges,
                            FlightSearchObject.Response.Results[i][j].Fare.TotalSpecialServiceCharges,
                            FlightSearchObject.Response.Results[i][j].LastTicketDate,
                            FlightSearchObject.Response.Results[i][j].TicketAdvisory,
                            FlightSearchObject.Response.Results[i][j].AirlineCode,
                            FlightSearchObject.Response.Results[i][j].ValidatingAirline
                          });
                            //Tax Breakup
                            if (FlightSearchObject.Response.Results[i][j].Fare.TaxBreakup.Count != null)
                            {

                                for (int k = 0; k < FlightSearchObject.Response.Results[i][j].Fare.TaxBreakup.Count; k++)
                                {
                                    objTaxBreakup.Rows.Add(new object[] { 
                                FlightSearchObject.Response.Results[i][j].ResultIndex,
                                FlightSearchObject.Response.Results[i][j].Fare.TaxBreakup[k].key,
                                FlightSearchObject.Response.Results[i][j].Fare.TaxBreakup[k].value
                            });
                                }
                            }
                            //Fare Breakup
                            if (FlightSearchObject.Response.Results[i][j].FareBreakdown.Count != null)
                            {

                                for (int k = 0; k < FlightSearchObject.Response.Results[i][j].FareBreakdown.Count; k++)
                                {
                                    objFareBreakdown.Rows.Add(new object[] { 
                                FlightSearchObject.Response.Results[i][j].ResultIndex,
                                FlightSearchObject.Response.Results[i][j].FareBreakdown[k].Currency,
                                FlightSearchObject.Response.Results[i][j].FareBreakdown[k].PassengerType,
                                FlightSearchObject.Response.Results[i][j].FareBreakdown[k].PassengerCount,
                                FlightSearchObject.Response.Results[i][j].FareBreakdown[k].BaseFare,
                                FlightSearchObject.Response.Results[i][j].FareBreakdown[k].Tax,
                                FlightSearchObject.Response.Results[i][j].FareBreakdown[k].YQTax,
                                FlightSearchObject.Response.Results[i][j].FareBreakdown[k].AdditionalTxnFeeOfrd,
                                FlightSearchObject.Response.Results[i][j].FareBreakdown[k].PGCharge

                            });
                                }
                                //Fare Rule
                                if (FlightSearchObject.Response.Results[i][j].FareRules.Count != null)
                                {

                                    for (int q = 0; q < FlightSearchObject.Response.Results[i][j].FareRules.Count; q++)
                                    {
                                        objFareRules.Rows.Add(new object[] { 
                                FlightSearchObject.Response.Results[i][j].ResultIndex,
                                FlightSearchObject.Response.Results[i][j].FareRules[q].Origin,
                                FlightSearchObject.Response.Results[i][j].FareRules[q].Airline,
                                FlightSearchObject.Response.Results[i][j].FareRules[q].FareBasisCode,
                                FlightSearchObject.Response.Results[i][j].FareRules[q].FareRuleDetail,
                                FlightSearchObject.Response.Results[i][j].FareRules[q].FareRestriction

                            });

                                    }
                                }
                                //Segments
                                if (FlightSearchObject.Response.Results[i][j].Segments.Count != null)
                                {
                                    for (int n = 0; n < FlightSearchObject.Response.Results[i][j].Segments.Count; n++)
                                    {
                                        for (int p = 0; p < FlightSearchObject.Response.Results[i][j].Segments[n].Count; p++)
                                        {

                                            objSegments.Rows.Add(new object[] { 
                                    FlightSearchObject.Response.Results[i][j].ResultIndex,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Baggage,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].CabinBaggage,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].TripIndicator,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].SegmentIndicator,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Tax,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].YQTax,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].AdditionalTxnFeeOfrd,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].PGCharge,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].NoOfSeatAvailable,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Duration,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].GroundTime,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Mile,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].StopOver,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].StopPoint,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].StopPointArrivalTime,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].StopPointDepartureTime,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Craft,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Remark,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].IsETicketEligible,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].FlightStatus,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Status,
                                    //Adding Airline
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Airline.AirlineCode,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Airline.AirlineName,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Airline.FlightNumber,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Airline.FareClass,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Airline.OperatingCarrier,
                                    //Adding Origin
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Origin.Airport.AirportCode,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Origin.Airport.AirportName,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Origin.Airport.Terminal,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Origin.Airport.CityCode,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Origin.Airport.CityName,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Origin.Airport.CountryCode,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Origin.Airport.CountryName,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Origin.DepTime,
                                     //Adding Destination
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Destination.Airport.AirportCode,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Destination.Airport.AirportName,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Destination.Airport.Terminal,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Destination.Airport.CityCode,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Destination.Airport.CityName,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Destination.Airport.CountryCode,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Destination.Airport.CountryName,
                                    FlightSearchObject.Response.Results[i][j].Segments[n][p].Destination.ArrTime

                                    });




                                            ////Adding Destination
                                            //objDestination.Rows.Add(new object[] { 
                                            //FlightSearchObject.Response.Results[i][j].ResultIndex,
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
                        }
                    }
                }
                DataSet ds = new DataSet();
                ds.Tables.Add(objResponse);
                ds.Tables.Add(objResults);
                ds.Tables.Add(objFareBreakdown);
                ds.Tables.Add(objTaxBreakup);
                ds.Tables.Add(objSegments);
                ds.Tables.Add(objFareRules);
                //    ds.Tables.Add(objDestination);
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
