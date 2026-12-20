using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Text;
using System.Threading.Tasks;
//using System.Web.Script.Serialization;
using CommonTbo;
using System.Web;
using Newtonsoft.Json;
using static CommonTbo.generaltbo;
namespace FlightWeberviceTbo
{
    public class FlightBookTbo
    {
        generaltbo.ReturnMessageDataset objMsg;
        generaltbo.FlightBookObject FlightBookObject;
        public generaltbo.ReturnMessageDataset FlightBook(string ResultIndex, String[] FlightBook, string TokenId, string TraceId, DataTable dtPassenger, String[] detail, DataTable dtMeal, DataTable dtSeat, DataTable dtPFare)
        {
            #region "Request Data"
            string requestdata = "{" +
              "\"ResultIndex\": \"" + ResultIndex + "\"," +
            #region "Passenger Data"
 "\"Passengers\": [";
            string requestdataloop1 = "";
            for (int j = 0; j < dtPassenger.Rows.Count; j++)
            {
                if (dtPassenger.Rows[j][0].ToString() == "true")
                {
                    requestdataloop1 += "{" +
                        "\"Title\": \"" + dtPassenger.Rows[j]["Title"].ToString() + "\"," +
                            "\"FirstName\": \"" + dtPassenger.Rows[j]["FName"].ToString() + "\"," +
                            "\"Middlename\": \"" + dtPassenger.Rows[j]["MName"].ToString() + "\"," +
                            "\"LastName\": \"" + dtPassenger.Rows[j]["LName"].ToString() + "\"," +
                            "\"PaxType\": " + dtPassenger.Rows[j]["PaxType"].ToString() + "," +
                                "\"DateOfBirth\": \"" + dtPassenger.Rows[j]["DOB"].ToString() + "\"," +
                            "\"ContactNo\":  \"" + detail[1] + "\"," +
                                "\"Email\": \"" + detail[0] + "\"," +
                            "\"Gender\": " + dtPassenger.Rows[j]["Gender"].ToString() + "," +
                                "\"AddressLine1\": \"" + dtPassenger.Rows[j]["Address"].ToString() + "\"," +
                                    "\"AddressLine2\": \"" + "" + "\"," +
                            "\"LeadPassenger\": true,";

                    requestdataloop1 += "\"PassportNo\": \"" + dtPassenger.Rows[j]["PassportNo"].ToString() + "\"," +
                        "\"PassportIssueDate\": \"" + dtPassenger.Rows[j]["IssueDate"].ToString() + "\"," +
                        "\"PassportExpiry\":  \"" + dtPassenger.Rows[j]["ExpiryDate"].ToString() + "\",";

                }
                else
                {
                    requestdataloop1 += "{" +
                                    "\"Title\": \"" + dtPassenger.Rows[j]["Title"].ToString() + "\"," +
                                    "\"FirstName\": \"" + dtPassenger.Rows[j]["FName"].ToString() + "\"," +
                                    "\"Middlename\": \"" + dtPassenger.Rows[j]["MName"].ToString() + "\"," +
                                    "\"LastName\": \"" + dtPassenger.Rows[j]["LName"].ToString() + "\"," +
                                    "\"PaxType\": " + dtPassenger.Rows[j]["PaxType"].ToString() + "," +
                                    "\"DateOfBirth\": \"" + dtPassenger.Rows[j]["DOB"].ToString() + "\"," +
                                    "\"Gender\": " + dtPassenger.Rows[j]["Gender"].ToString() + "," +
                                    "\"AddressLine1\": \"" + dtPassenger.Rows[j]["Address"].ToString() + "\"," +
                                    "\"AddressLine2\": \"" + "" + "\"," +
                                    "\"LeadPassenger\": false,";

                    requestdataloop1 += "\"PassportNo\": \"" + dtPassenger.Rows[j]["PassportNo"].ToString() + "\"," +
                          "\"PassportIssueDate\": \"" + dtPassenger.Rows[j]["IssueDate"].ToString() + "\"," +
                          "\"PassportExpiry\":  \"" + dtPassenger.Rows[j]["ExpiryDate"].ToString() + "\",";


                }
                #region "Fare Data"
                DataView dv1 = dtPFare.DefaultView;
                dv1.RowFilter = " PassengerType = '" + dtPassenger.Rows[j]["PaxType"].ToString() + "' ";
                DataTable dtFare = dv1.ToTable();
                if (dtFare.Rows.Count > 0)
                {
                requestdataloop1 += "\"Fare\": {";
               
                    requestdataloop1 += "\"Currency\": \"" + dtFare.Rows[0]["Currency"].ToString() + "\"," +
                   "\"BaseFare\": " + (double.Parse(dtFare.Rows[0]["BaseFare"].ToString()) / double.Parse(dtFare.Rows[0]["PassengerCount"].ToString())).ToString() + "," +
                   "\"Tax\":  " +(double.Parse(dtFare.Rows[0]["Tax"].ToString()) / double.Parse(dtFare.Rows[0]["PassengerCount"].ToString())).ToString() + "," +
                   "\"YQTax\":" + (double.Parse(dtFare.Rows[0]["YQTax"].ToString()) / double.Parse(dtFare.Rows[0]["PassengerCount"].ToString())).ToString() + "," +
                   "\"AdditionalTxnFeePub\": " + (double.Parse(dtFare.Rows[0]["AdditionalTxnFeePub"].ToString()) / double.Parse(dtFare.Rows[0]["PassengerCount"].ToString())).ToString() + "," +
                   "\"AdditionalTxnFeeOfrd\":" + (double.Parse(dtFare.Rows[0]["AdditionalTxnFeeOfrd"].ToString()) / double.Parse(dtFare.Rows[0]["PassengerCount"].ToString())).ToString() + "" +
                   //"\"OtherCharges\": " + FlightBook[8] + "," +
                   //"\"Discount\": " + FlightBook[9] + "," +
                   //"\"PublishedFare\": " + FlightBook[10] + "," +
                   //"\"OfferedFare\": " + FlightBook[11] + "," +
                   //"\"TdsOnCommission\":" + FlightBook[12] + "," +
                   //"\"TdsOnPLB\": " + FlightBook[13] + "," +
                   //"\"TdsOnIncentive\": " + FlightBook[14] + "," +
                   //"\"ServiceFee\": " + FlightBook[15] + "" +
                    "},";
                }
                #endregion "Fare End"
                #region "Meal Data"
                if (dtMeal.Rows.Count > 0)
                {
                    requestdataloop1 += "\"Meal\": {";
                    requestdataloop1 += "\"Code\": \"" + dtMeal.Rows[0]["Code"].ToString() + "\"," +
                    "\"Description\": \"" + dtMeal.Rows[0]["Description"].ToString() + "\"" +
                    "},";
                }
                #endregion "Meal End"
                #region "Seat Data"
                if (dtPassenger.Rows[j]["PaxType"].ToString() == "1")
                {
                    if (dtSeat.Rows.Count > 0)
                    {
                        requestdataloop1 += "\"Seat\": {";
                        requestdataloop1 += "\"Code\": \"" + dtSeat.Rows[0]["Code"].ToString() + "\"," +
                            "\"Description\": \"" + dtSeat.Rows[0]["Description"].ToString() + "\"" +
                        "},";
                    }
                }
                #endregion "Seat End"
                requestdataloop1 += "\"City\": \"" + dtPassenger.Rows[j]["City"].ToString() + "\"," +
                   "\"CountryCode\": \"" + dtPassenger.Rows[j]["CountryCode"].ToString() + "\"," +
                    "\"CountryName\": \"" + dtPassenger.Rows[j]["CountryName"].ToString() + "\"," +
                     "\"Nationality\": \"" + dtPassenger.Rows[j]["CountryCode"].ToString() + "\"," +
                    "\"IsLeadPax\": \"" + dtPassenger.Rows[j]["isLead"].ToString() + "\"," +
                    "\"FFAirlineCode\": null," +
                    "\"FFNumber\": \"\"," +
                    "\"GSTCompanyAddress\": \"\"," +
                    "\"GSTCompanyContactNumber\": \"\"," +
                    "\"GSTCompanyName\": \"\"," +
                    "\"GSTNumber\": \"\"," +
                    "\"GSTCompanyEmail\": \"\"" +
            "},";



            }
            requestdataloop1 = requestdataloop1.Substring(0, requestdataloop1.Length - 1);
            #endregion "Passenger End"
            requestdata += requestdataloop1 + "],";
            requestdata += "\"EndUserIp\": \"192.168.11.58\"," +
        "\"TokenId\":\"" + TokenId + "\"," +
        "\"TraceId\": \"" + TraceId + "\"" +
    "}";
            #endregion
            //Live URL
        string output = common.GetResponse(requestdata, "https://booking.travelboutiqueonline.com/AirAPI_V10/AirService.svc/rest/Book");
            //Test URL
           //   string output = common.GetResponse(requestdata, "http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest/Book");
            FlightBookObject = JsonConvert.DeserializeObject<generaltbo.FlightBookObject>(output);
            objMsg = new generaltbo.ReturnMessageDataset();
            objMsg.StatusCode = FlightBookObject.Response.ResponseStatus;
            object ErrorCode = FlightBookObject.Response.Error.ErrorCode;

            if (objMsg.StatusCode == 1)
            {
                if (ErrorCode.ToString() == "0")
                {

                    DataTable objResponse = new DataTable("Response");
                    objResponse.Columns.Add("ResponseStatus");
                    objResponse.Columns.Add("ErrorCode");
                    objResponse.Columns.Add("ErrorMessage");
                    objResponse.Columns.Add("TraceId");


                    objResponse.Rows.Add(new object[] { FlightBookObject.Response.ResponseStatus,
                  FlightBookObject.Response.Error.ErrorCode,
                  FlightBookObject.Response.Error.ErrorMessage,
                  FlightBookObject.Response.TraceId,
                  });


                    DataTable objFlightBookResponse = new DataTable("FlightBookResponse");
                    objFlightBookResponse.Columns.Add("PNR");
                    objFlightBookResponse.Columns.Add("BookingId");
                    objFlightBookResponse.Columns.Add("SSRDenied");
                    objFlightBookResponse.Columns.Add("SSRMessage");
                    objFlightBookResponse.Columns.Add("Status");
                    objFlightBookResponse.Columns.Add("IsPriceChanged");
                    objFlightBookResponse.Columns.Add("IsTimeChanged");


                    DataTable objFlightItinerary = new DataTable("FlightItinerary");
                    objFlightItinerary.Columns.Add("IssuancePcc");
                    objFlightItinerary.Columns.Add("TripIndicator");
                    objFlightItinerary.Columns.Add("BookingId");
                    objFlightItinerary.Columns.Add("IsManual");
                    objFlightItinerary.Columns.Add("PNR");
                    objFlightItinerary.Columns.Add("IsDomestic");
                    objFlightItinerary.Columns.Add("Source");  //Start Fare Table
                    objFlightItinerary.Columns.Add("Origin");
                    objFlightItinerary.Columns.Add("Destination");
                    objFlightItinerary.Columns.Add("AirlineCode");
                    objFlightItinerary.Columns.Add("LastTicketDate");
                    objFlightItinerary.Columns.Add("ValidatingAirlineCode");
                    objFlightItinerary.Columns.Add("AirlineRemark");
                    objFlightItinerary.Columns.Add("AirlineTollFreeNo");
                    objFlightItinerary.Columns.Add("IsLCC");
                    objFlightItinerary.Columns.Add("NonRefundable");
                    objFlightItinerary.Columns.Add("FareType");
                    objFlightItinerary.Columns.Add("CreditNoteCreatedOn");
                    objFlightItinerary.Columns.Add("CancellationCharges");
                    objFlightItinerary.Columns.Add("Status");
                    objFlightItinerary.Columns.Add("Currency");
                    objFlightItinerary.Columns.Add("BaseFare");
                    objFlightItinerary.Columns.Add("Tax");
                    objFlightItinerary.Columns.Add("YQTax");
                    objFlightItinerary.Columns.Add("AdditionalTxnFeeOfrd");
                    objFlightItinerary.Columns.Add("AdditionalTxnFeePub");
                    objFlightItinerary.Columns.Add("PGCharge");
                    objFlightItinerary.Columns.Add("OtherCharges");
                    objFlightItinerary.Columns.Add("Discount");
                    objFlightItinerary.Columns.Add("PublishedFare");
                    objFlightItinerary.Columns.Add("CommissionEarned");
                    objFlightItinerary.Columns.Add("PLBEarned");
                    objFlightItinerary.Columns.Add("IncentiveEarned");
                    objFlightItinerary.Columns.Add("OfferedFare");
                    objFlightItinerary.Columns.Add("TdsOnCommission");
                    objFlightItinerary.Columns.Add("TdsOnPLB");
                    objFlightItinerary.Columns.Add("TdsOnIncentive");
                    objFlightItinerary.Columns.Add("ServiceFee");
                    objFlightItinerary.Columns.Add("TotalBaggageCharges");
                    objFlightItinerary.Columns.Add("TotalMealCharges");
                    objFlightItinerary.Columns.Add("TotalSeatCharges");
                    objFlightItinerary.Columns.Add("TotalSpecialServiceCharges");


                    //Start Fare Tax Breakup
                    DataTable objTaxBreakup = new DataTable("TaxBreakup");
                    objTaxBreakup.Columns.Add("BookingId");
                    objTaxBreakup.Columns.Add("key");
                    objTaxBreakup.Columns.Add("value");

                    //Start Fare Change BU
                    DataTable objChangeBU = new DataTable("ChangeBU");
                    objChangeBU.Columns.Add("BookingId");
                    objChangeBU.Columns.Add("key");
                    objChangeBU.Columns.Add("value");


                    //Start Fare Passenger
                    DataTable objPassenger = new DataTable("Passenger");
                    objPassenger.Columns.Add("BookingId");
                    objPassenger.Columns.Add("PaxId");
                    objPassenger.Columns.Add("Title");
                    objPassenger.Columns.Add("FirstName");
                    objPassenger.Columns.Add("LastName");
                    objPassenger.Columns.Add("PaxType");
                    objPassenger.Columns.Add("DateOfBirth");
                    objPassenger.Columns.Add("Gender");
                    objPassenger.Columns.Add("PassportNo");
                    objPassenger.Columns.Add("PassportExpiry");
                    objPassenger.Columns.Add("AddressLine1");
                    objPassenger.Columns.Add("AddressLine2");
                    objPassenger.Columns.Add("City");
                    objPassenger.Columns.Add("CountryCode");
                    objPassenger.Columns.Add("CountryName");
                    objPassenger.Columns.Add("Nationality");
                    objPassenger.Columns.Add("ContactNo");
                    objPassenger.Columns.Add("Email");
                    objPassenger.Columns.Add("IsLeadPax");
                    objPassenger.Columns.Add("FFAirlineCode");
                    objPassenger.Columns.Add("FFNumber");
                    objPassenger.Columns.Add("GSTCompanyAddress");
                    objPassenger.Columns.Add("GSTCompanyContactNumber");
                    objPassenger.Columns.Add("GSTCompanyEmail");
                    objPassenger.Columns.Add("GSTCompanyName");
                    objPassenger.Columns.Add("GSTNumber");
                    objPassenger.Columns.Add("Currency");
                    objPassenger.Columns.Add("BaseFare");
                    objPassenger.Columns.Add("Tax");
                    objPassenger.Columns.Add("YQTax");
                    objPassenger.Columns.Add("AdditionalTxnFeeOfrd");
                    objPassenger.Columns.Add("AdditionalTxnFeePub");
                    objPassenger.Columns.Add("PGCharge");
                    objPassenger.Columns.Add("OtherCharges");
                    objPassenger.Columns.Add("Discount");
                    objPassenger.Columns.Add("PublishedFare");
                    objPassenger.Columns.Add("CommissionEarned");
                    objPassenger.Columns.Add("PLBEarned");
                    objPassenger.Columns.Add("IncentiveEarned");
                    objPassenger.Columns.Add("OfferedFare");
                    objPassenger.Columns.Add("TdsOnCommission");
                    objPassenger.Columns.Add("TdsOnPLB");
                    objPassenger.Columns.Add("TdsOnIncentive");
                    objPassenger.Columns.Add("ServiceFee");
                    objPassenger.Columns.Add("TotalBaggageCharges");
                    objPassenger.Columns.Add("TotalMealCharges");
                    objPassenger.Columns.Add("TotalSeatCharges");
                    objPassenger.Columns.Add("TotalSpecialServiceCharges");


                    //Start Fare Tax Breakup
                    DataTable objTaxBreakup2 = new DataTable("TaxBreakup2");
                    objTaxBreakup2.Columns.Add("BookingId");
                    objTaxBreakup2.Columns.Add("key");
                    objTaxBreakup2.Columns.Add("value");

                    //Start Fare Change BU
                    DataTable objChangeBU2 = new DataTable("ChangeBU2");
                    objChangeBU2.Columns.Add("BookingId");
                    objChangeBU2.Columns.Add("key");
                    objChangeBU2.Columns.Add("value");



                    //Start Fare Breakdown
                    DataTable objFareBreakdown = new DataTable("FareBreakdown");
                    objFareBreakdown.Columns.Add("BookingId");
                    objFareBreakdown.Columns.Add("Currency");
                    objFareBreakdown.Columns.Add("PassengerType");
                    objFareBreakdown.Columns.Add("PassengerCount");
                    objFareBreakdown.Columns.Add("BaseFare");
                    objFareBreakdown.Columns.Add("Tax");
                    objFareBreakdown.Columns.Add("YQTax");
                    objFareBreakdown.Columns.Add("AdditionalTxnFeeOfrd");
                    objFareBreakdown.Columns.Add("PGCharge");

                    //Start Segment
                    DataTable objSegments = new DataTable("Segment");
                    objSegments.Columns.Add("BookingId");
                    objSegments.Columns.Add("Baggage");
                    objSegments.Columns.Add("CabinBaggage");
                    objSegments.Columns.Add("TripIndicator");
                    objSegments.Columns.Add("SegmentIndicator");
                    objSegments.Columns.Add("AirlinePNR");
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



                    //Start Fare Rule
                    DataTable objFareRules = new DataTable("FareRules");
                    objFareRules.Columns.Add("BookingId");
                    objFareRules.Columns.Add("Origin");
                    objFareRules.Columns.Add("Destination");
                    objFareRules.Columns.Add("Airline");
                    objFareRules.Columns.Add("FareBasisCode");
                    objFareRules.Columns.Add("FareRuleDetail");
                    objFareRules.Columns.Add("FareRestriction");

                    if (FlightBookObject.Response.Response != null)
                    {

                        objFlightBookResponse.Rows.Add(new object[] { 
                            FlightBookObject.Response.Response.PNR,
                            FlightBookObject.Response.Response.BookingId,
                            FlightBookObject.Response.Response.SSRDenied,
                            FlightBookObject.Response.Response.SSRMessage,
                            FlightBookObject.Response.Response.Status,
                            FlightBookObject.Response.Response.IsPriceChanged,
                            FlightBookObject.Response.Response.IsTimeChanged,
                             });

                    }
                    if (FlightBookObject.Response.Response.FlightItinerary != null)
                    {

                        objFlightItinerary.Rows.Add(new object[] { 
                               FlightBookObject.Response.Response.FlightItinerary.IssuancePcc,
                            FlightBookObject.Response.Response.FlightItinerary.TripIndicator,
                            FlightBookObject.Response.Response.FlightItinerary.BookingId,
                            FlightBookObject.Response.Response.FlightItinerary.IsManual,
                            FlightBookObject.Response.Response.FlightItinerary.PNR,
                            FlightBookObject.Response.Response.FlightItinerary.IsDomestic,
                            FlightBookObject.Response.Response.FlightItinerary.Source,
                            FlightBookObject.Response.Response.FlightItinerary.Origin,
                            FlightBookObject.Response.Response.FlightItinerary.Destination,

                            FlightBookObject.Response.Response.FlightItinerary.AirlineCode,
                            FlightBookObject.Response.Response.FlightItinerary.LastTicketDate,
                            FlightBookObject.Response.Response.FlightItinerary.ValidatingAirlineCode,
                            FlightBookObject.Response.Response.FlightItinerary.AirlineRemark,
                            FlightBookObject.Response.Response.FlightItinerary.AirlineTollFreeNo,
                            FlightBookObject.Response.Response.FlightItinerary.IsLCC,
                            FlightBookObject.Response.Response.FlightItinerary.NonRefundable,
                            FlightBookObject.Response.Response.FlightItinerary.FareType,
                            FlightBookObject.Response.Response.FlightItinerary.CreditNoteCreatedOn,
                            FlightBookObject.Response.Response.FlightItinerary.CancellationCharges,
                            FlightBookObject.Response.Response.FlightItinerary.Status,
                          //Fare
                            FlightBookObject.Response.Response.FlightItinerary.Fare.Currency,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.BaseFare,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.Tax,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.YQTax,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.AdditionalTxnFeeOfrd,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.AdditionalTxnFeePub,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.PGCharge,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.OtherCharges,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.Discount,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.PublishedFare,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.CommissionEarned,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.PLBEarned,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.IncentiveEarned,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.OfferedFare,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.TdsOnCommission,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.TdsOnPLB,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.TdsOnIncentive,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.ServiceFee,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.TotalBaggageCharges,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.TotalMealCharges,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.TotalSeatCharges,
                            FlightBookObject.Response.Response.FlightItinerary.Fare.TotalSpecialServiceCharges
                            
                            });

                    }

                    //Tax Breakup
                    if (FlightBookObject.Response.Response.FlightItinerary.Fare.TaxBreakup.Count != null)
                    {

                        for (int k = 0; k < FlightBookObject.Response.Response.FlightItinerary.Fare.TaxBreakup.Count; k++)
                        {
                            objTaxBreakup.Rows.Add(new object[] { 
                                FlightBookObject.Response.Response.FlightItinerary.BookingId,
                                FlightBookObject.Response.Response.FlightItinerary.Fare.TaxBreakup[k].key,
                                FlightBookObject.Response.Response.FlightItinerary.Fare.TaxBreakup[k].value
                            });
                        }
                    }
                    //Tax Change BU
                    if (FlightBookObject.Response.Response.FlightItinerary.Fare.ChargeBU.Count != null)
                    {

                        for (int s = 0; s < FlightBookObject.Response.Response.FlightItinerary.Fare.ChargeBU.Count; s++)
                        {
                            objChangeBU.Rows.Add(new object[] { 
                                FlightBookObject.Response.Response.FlightItinerary.BookingId,
                                FlightBookObject.Response.Response.FlightItinerary.Fare.ChargeBU[s].key,
                                FlightBookObject.Response.Response.FlightItinerary.Fare.ChargeBU[s].value
                            });
                        }
                    }

                    //Passenger Details
                    if (FlightBookObject.Response.Response.FlightItinerary.Passenger.Count != null)
                    {

                        for (int s = 0; s < FlightBookObject.Response.Response.FlightItinerary.Passenger.Count; s++)
                        {
                            objPassenger.Rows.Add(new object[] { 
                                FlightBookObject.Response.Response.FlightItinerary.BookingId,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].PaxId,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Title,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].FirstName,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].LastName,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].PaxType,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].DateOfBirth,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Gender,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].PassportNo,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].PassportExpiry,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].AddressLine1,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].AddressLine2,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].City,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].CountryCode,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].CountryName,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Nationality,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].ContactNo,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Email,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].IsLeadPax,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].FFAirlineCode,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].FFNumber,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].GSTCompanyAddress,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].GSTCompanyContactNumber,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].GSTCompanyEmail,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].GSTCompanyName,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].GSTNumber,
                                //Fare
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.Currency,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.BaseFare,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.Tax,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.YQTax,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.AdditionalTxnFeeOfrd,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.AdditionalTxnFeePub,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.PGCharge,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.OtherCharges,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.Discount,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.PublishedFare,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.CommissionEarned,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.PLBEarned,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.IncentiveEarned,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.OfferedFare,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.TdsOnCommission,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.TdsOnPLB,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.TdsOnIncentive,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.ServiceFee,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.TotalBaggageCharges,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.TotalMealCharges,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.TotalSeatCharges,
                                FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Fare.TotalSpecialServiceCharges
                            });
                        }
                    }


                    //Fare Rule
                    if (FlightBookObject.Response.Response.FlightItinerary.FareRules.Count != null)
                    {

                        for (int q = 0; q < FlightBookObject.Response.Response.FlightItinerary.FareRules.Count; q++)
                        {
                            objFareRules.Rows.Add(new object[] { 
                                FlightBookObject.Response.Response.FlightItinerary.BookingId,
                                FlightBookObject.Response.Response.FlightItinerary.FareRules[q].Origin,
                                 FlightBookObject.Response.Response.FlightItinerary.FareRules[q].Destination,
                                FlightBookObject.Response.Response.FlightItinerary.FareRules[q].Airline,
                                FlightBookObject.Response.Response.FlightItinerary.FareRules[q].FareBasisCode,
                                FlightBookObject.Response.Response.FlightItinerary.FareRules[q].FareRuleDetail,
                                FlightBookObject.Response.Response.FlightItinerary.FareRules[q].FareRestriction

                            });
                        }
                    }
                    //Segments
                    if (FlightBookObject.Response.Response.FlightItinerary.Segments.Count != null)
                    {
                        for (int n = 0; n < FlightBookObject.Response.Response.FlightItinerary.Segments.Count; n++)
                        {


                            objSegments.Rows.Add(new object[] { 
                                    FlightBookObject.Response.Response.FlightItinerary.BookingId,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Baggage,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].CabinBaggage,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].TripIndicator,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].SegmentIndicator,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].AirlinePNR,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Duration,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].GroundTime,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Mile,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].StopOver,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].StopPoint,

                                     FlightBookObject.Response.Response.FlightItinerary.Segments[n].StopPointArrivalTime,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].StopPointDepartureTime,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Craft,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Remark,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].IsETicketEligible,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Status,
                                    
                                    //Adding Airline
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Airline.AirlineCode,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Airline.AirlineName,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Airline.FlightNumber,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Airline.FareClass,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Airline.OperatingCarrier,
                                    //Adding Origin
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.AirportCode,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.AirportName,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.Terminal,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.CityCode,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.CityName,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.CountryCode,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.CountryName,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Origin.DepTime,
                                     //Adding Destination
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.AirportCode,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.AirportName,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.Terminal,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.CityCode,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.CityName,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.CountryCode,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.CountryName,
                                    FlightBookObject.Response.Response.FlightItinerary.Segments[n].Destination.ArrTime

                                    });
                        }
                    }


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





                    DataSet ds = new DataSet();
                    ds.Tables.Add(objResponse);
                    ds.Tables.Add(objFlightBookResponse);
                    ds.Tables.Add(objFlightItinerary);
                    ds.Tables.Add(objFareBreakdown);
                    ds.Tables.Add(objTaxBreakup);
                    ds.Tables.Add(objChangeBU);
                    ds.Tables.Add(objSegments);
                    ds.Tables.Add(objFareRules);
                    ds.Tables.Add(objPassenger);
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
