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
    public class FlightTicketTbo
    {
        generaltbo.ReturnMessageDataset objMsg;
        generaltbo.FlightTicketObject FlightTicketObject;
        public generaltbo.ReturnMessageDataset FlightTicket(string TokenId, string ResultIndex, string TraceId, string IsLCC, string bookingId, string pnrNo, String[] FlightBook, DataTable dtPassenger, string[] GetCustomerDetails, String[] flightmeal, String[] flightseatpreference, DataTable dtBaggage, DataTable dtmeal, DataTable dtPFare)
        {
            #region "For LCC"
            if (IsLCC == "True")
            {

                string requestdata = "{" +
                              "\"PreferredCurrency\": null," +
                              "\"ResultIndex\":\"" + ResultIndex + "\"," +
                              "\"Passengers\": [";
                string requestdataloop1 = "";

                #region "Passenger Data"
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
                                   "\"ContactNo\":  \"" + GetCustomerDetails[1] + "\"," +
                                     "\"Email\": \"" + GetCustomerDetails[0] + "\"," +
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
                   "\"Tax\":  " + (double.Parse(dtFare.Rows[0]["Tax"].ToString()) / double.Parse(dtFare.Rows[0]["PassengerCount"].ToString())).ToString() + "," +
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
                    #endregion
                    #region "Baggage Data"

                    if (dtPassenger.Rows[j]["PaxType"].ToString() != "3")
                    {
                        requestdataloop1 += "\"Baggage\": [";
                        string requestdataloop2 = "";

                        if (dtBaggage.Rows.Count > 0)
                        {
                            DataView dv4 = dtBaggage.DefaultView;

                            dv4.RowFilter = " Pax = '" + dtPassenger.Rows[j]["CustType"].ToString() + "' ";
                            DataTable dtBag = dv4.ToTable();


                            for (int k = 0; k < dtBag.Rows.Count; k++)
                            {



                                if (dtPassenger.Rows[j]["CustType"].ToString() == dtBag.Rows[k]["Pax"].ToString())
                                {
                                    requestdataloop2 += "{" +
                                                   "\"WayType\": " + dtBag.Rows[k]["WayType"].ToString() + "," +
                                                   "\"Code\": \"" + dtBag.Rows[k]["Code"].ToString() + "\"," +
                                                   "\"Description\":" + dtBag.Rows[k]["Description"].ToString() + "," +
                                                   "\"Weight\": " + dtBag.Rows[k]["Weight"].ToString() + "," +
                                                   "\"BaseCurrencyPrice\":" + dtBag.Rows[k]["Price"].ToString() + "," +
                                                   "\"BaseCurrency\":\"" + dtBag.Rows[k]["Currency"].ToString() + "\"," +
                                                   "\"Currency\":\"" + dtBag.Rows[k]["Currency"].ToString() + "\"," +
                                                   "\"Price\":" + dtBag.Rows[k]["Price"].ToString() + "," +
                                                   "\"Origin\": \"" + dtBag.Rows[k]["Origin"].ToString() + "\"," +
                                                   "\"Destination\":\"" + dtBag.Rows[k]["Destination"].ToString() + "\"" +
                                               "},";
                                }


                            }
                            requestdataloop2 = requestdataloop2.Substring(0, requestdataloop2.Length - 1);
                        }

                        requestdataloop1 += requestdataloop2 + "],";
                    }
                    #endregion
                    #region "Meal Data"
                    requestdataloop1 += "\"MealDynamic\": [";
                    string requestdataloop3 = "";
                    if (dtmeal.Rows.Count > 0)
                    {
                        DataView dvMeal = dtmeal.DefaultView;
                        dvMeal.RowFilter = " Pax = '" + dtPassenger.Rows[j]["CustType"].ToString() + "' ";
                        DataTable dtMealF = dvMeal.ToTable();
                        for (int m = 0; m < dtMealF.Rows.Count; m++)
                        {


                            if (dtPassenger.Rows[j]["CustType"].ToString() == dtMealF.Rows[m]["Pax"].ToString())
                            {
                                requestdataloop3 = "{";
                                requestdataloop3 += "\"WayType\":" + dtMealF.Rows[m]["WayType"].ToString() + "," +
                                "\"Code\": \"" + dtMealF.Rows[m]["Code"].ToString() + "\"," +
                                "\"Description\":" + dtMealF.Rows[m]["Description"].ToString() + "," +
                                "\"AirlineDescription\":\"" + dtMealF.Rows[m]["AirlineDescription"].ToString() + "\"," +
                                "\"Quantity\":" + dtMealF.Rows[m]["Quantity"].ToString() + "," +
                                "\"BaseCurrency\": \"" + dtMealF.Rows[m]["Currency"].ToString() + "\"," +
                                "\"BaseCurrencyPrice\":" + dtMealF.Rows[m]["Price"].ToString() + "," +
                                "\"Currency\":\"" + dtMealF.Rows[m]["Currency"].ToString() + "\"," +
                                "\"Price\": " + dtMealF.Rows[m]["Price"].ToString() + "," +
                                "\"Origin\": \"" + dtMealF.Rows[m]["Origin"].ToString() + "\"," +
                                "\"Destination\":\"" + dtMealF.Rows[m]["Destination"].ToString() + "\"" +
                                 "},";

                            }
                        }

                        requestdataloop3 = requestdataloop3.Substring(0, requestdataloop3.Length - 1);
                    }
                    requestdataloop1 += requestdataloop3 + "],";
                    #endregion
                    if (dtPassenger.Rows[j]["PaxType"].ToString() == "1")
                    {
                        requestdataloop1 += "\"SeatDynamic\": [],";
                    }
                    requestdataloop1 += "\"City\": \"" + dtPassenger.Rows[j]["City"].ToString() + "\"," +
                    "\"CountryCode\": \"" + dtPassenger.Rows[j]["CountryCode"].ToString() + "\"," +
                    "\"CountryName\": \"" + dtPassenger.Rows[j]["CountryName"].ToString() + "\"," +
                    "\"Nationality\": \"" + dtPassenger.Rows[j]["CountryCode"].ToString() + "\"," +
                    "\"IsLeadPax\": \"" + dtPassenger.Rows[j]["isLead"].ToString() + "\"," +
                    "\"FFAirlineCode\": \"\"," +
                    "\"FFNumber\": \"\"," +
                    "\"GSTCompanyAddress\": \"\"," +
                    "\"GSTCompanyContactNumber\": \"\"," +
                    "\"GSTCompanyName\": \"\"," +
                    "\"GSTNumber\": \"\"," +
                    "\"GSTCompanyEmail\": \"\"" +
                "},";

                }
                requestdataloop1 = requestdataloop1.Substring(0, requestdataloop1.Length - 1);
                #endregion
                requestdata += requestdataloop1 + "],";
                requestdata += "\"EndUserIp\": \"192.168.11.58\"," +
                           "\"TokenId\": \"" + TokenId + "\"," +
                           "\"TraceId\":\"" + TraceId + "\"" +
                       "}";

                //Live URL
                string output = common.GetResponse(requestdata, "https://booking.travelboutiqueonline.com/AirAPI_V10/AirService.svc/rest/Ticket");

                //Test URL
              //  string output = common.GetResponse(requestdata, "http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest/Ticket");
                FlightTicketObject = JsonConvert.DeserializeObject<generaltbo.FlightTicketObject>(output);
                objMsg = new generaltbo.ReturnMessageDataset();
                objMsg.StatusCode = FlightTicketObject.Response.ResponseStatus;
                object ErrorCode = FlightTicketObject.Response.Error.ErrorCode;


                if (objMsg.StatusCode == 1)
                {
                    if (ErrorCode.ToString() == "0")
                    {

                        DataTable objResponse = new DataTable("Response");
                        objResponse.Columns.Add("ResponseStatus");
                        objResponse.Columns.Add("ErrorCode");
                        objResponse.Columns.Add("ErrorMessage");
                        objResponse.Columns.Add("TraceId");


                        objResponse.Rows.Add(new object[] { FlightTicketObject.Response.ResponseStatus,
                  FlightTicketObject.Response.Error.ErrorCode,
                  FlightTicketObject.Response.Error.ErrorMessage,
                  FlightTicketObject.Response.TraceId,
                  });


                        DataTable objFlightBookResponse = new DataTable("FlightBookResponse");
                        objFlightBookResponse.Columns.Add("PNR");
                        objFlightBookResponse.Columns.Add("BookingId");
                        objFlightBookResponse.Columns.Add("SSRDenied");
                        objFlightBookResponse.Columns.Add("SSRMessage");
                        objFlightBookResponse.Columns.Add("Status");
                        objFlightBookResponse.Columns.Add("IsPriceChanged");
                        objFlightBookResponse.Columns.Add("IsTimeChanged");
                        objFlightBookResponse.Columns.Add("TicketStatus");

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
                        objPassenger.Columns.Add("TicketId");
                        objPassenger.Columns.Add("TicketNumber");
                        objPassenger.Columns.Add("IssueDate");
                        objPassenger.Columns.Add("ValidatingAirline");
                        objPassenger.Columns.Add("Remarks");
                        objPassenger.Columns.Add("ServiceFeeDisplayType");
                        objPassenger.Columns.Add("Status");
                        objPassenger.Columns.Add("ConjunctionNumber");
                        objPassenger.Columns.Add("TicketType");
                        //objPassenger.Columns.Add("Detail");
                        //objPassenger.Columns.Add("SsrCode");
                        //objPassenger.Columns.Add("SsrStatus");

                        //Start Baggage
                        DataTable objBaggage = new DataTable("Baggage");
                        objBaggage.Columns.Add("BookingId");
                        objBaggage.Columns.Add("PaxId");
                        objBaggage.Columns.Add("AirlineCode");
                        objBaggage.Columns.Add("FlightNumber");
                        objBaggage.Columns.Add("WayType");
                        objBaggage.Columns.Add("Code");
                        objBaggage.Columns.Add("Description");
                        objBaggage.Columns.Add("Weight");
                        objBaggage.Columns.Add("Currency");
                        objBaggage.Columns.Add("Price");
                        objBaggage.Columns.Add("Origin");
                        objBaggage.Columns.Add("Destination");

                        //Start MealDynamic
                        DataTable objMealDynamic = new DataTable("MealDynamic");
                        objMealDynamic.Columns.Add("BookingId");
                        objMealDynamic.Columns.Add("PaxId");
                        objMealDynamic.Columns.Add("AirlineCode");
                        objMealDynamic.Columns.Add("FlightNumber");
                        objMealDynamic.Columns.Add("WayType");
                        objMealDynamic.Columns.Add("Code");
                        objMealDynamic.Columns.Add("Description");
                        objMealDynamic.Columns.Add("AirlineDescription");
                        objMealDynamic.Columns.Add("Quantity");
                        objMealDynamic.Columns.Add("Currency");
                        objMealDynamic.Columns.Add("Price");
                        objMealDynamic.Columns.Add("Origin");
                        objMealDynamic.Columns.Add("Destination");

                        //Start Fare ssr
                        DataTable objssr = new DataTable("Ssr");
                        objssr.Columns.Add("BookingId");
                        objssr.Columns.Add("PaxId");
                        objssr.Columns.Add("Detail");
                        objssr.Columns.Add("SsrCode");
                        objssr.Columns.Add("SsrStatus");
                        objssr.Columns.Add("Status");

                        //Start Fare SegmentAdditionalInfo
                        DataTable objSegmentAdditionalInfo = new DataTable("SegmentAdditionalInfo");
                        objSegmentAdditionalInfo.Columns.Add("BookingId");
                        objSegmentAdditionalInfo.Columns.Add("PaxId");
                        objSegmentAdditionalInfo.Columns.Add("FareBasis");
                        objSegmentAdditionalInfo.Columns.Add("NVA");
                        objSegmentAdditionalInfo.Columns.Add("NVB");
                        objSegmentAdditionalInfo.Columns.Add("Baggage");
                        objSegmentAdditionalInfo.Columns.Add("Meal");
                        objSegmentAdditionalInfo.Columns.Add("Seat");
                        objSegmentAdditionalInfo.Columns.Add("SpecialService");

                        //Start Fare Tax Breakup
                        DataTable objTaxBreakup2 = new DataTable("TaxBreakup2");
                        objTaxBreakup2.Columns.Add("BookingId");
                        objTaxBreakup2.Columns.Add("key");
                        objTaxBreakup2.Columns.Add("value");



                        //Start Fare ticket
                        DataTable objTicket = new DataTable("Ticket");
                        objTicket.Columns.Add("TicketId");
                        objTicket.Columns.Add("TicketNumber");
                        objTicket.Columns.Add("IssueDate");
                        objTicket.Columns.Add("ValidatingAirline");
                        objTicket.Columns.Add("Remarks");
                        objTicket.Columns.Add("ServiceFeeDisplayType");
                        objTicket.Columns.Add("Status");
                        objTicket.Columns.Add("ConjunctionNumber");
                        objTicket.Columns.Add("TicketType");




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



                        if (FlightTicketObject.Response.Response != null)
                        {

                            objFlightBookResponse.Rows.Add(new object[] { 
                            FlightTicketObject.Response.Response.PNR,
                            FlightTicketObject.Response.Response.BookingId,
                            FlightTicketObject.Response.Response.SSRDenied,
                            FlightTicketObject.Response.Response.SSRMessage,
                            FlightTicketObject.Response.Response.Status,
                            FlightTicketObject.Response.Response.IsPriceChanged,
                            FlightTicketObject.Response.Response.IsTimeChanged,
                             FlightTicketObject.Response.Response.TicketStatus
                             });

                        }
                        if (FlightTicketObject.Response.Response.FlightItinerary != null)
                        {

                            objFlightItinerary.Rows.Add(new object[] { 
                               FlightTicketObject.Response.Response.FlightItinerary.IssuancePcc,
                            FlightTicketObject.Response.Response.FlightItinerary.TripIndicator,
                            FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                            FlightTicketObject.Response.Response.FlightItinerary.IsManual,
                            FlightTicketObject.Response.Response.FlightItinerary.PNR,
                            FlightTicketObject.Response.Response.FlightItinerary.IsDomestic,
                            FlightTicketObject.Response.Response.FlightItinerary.Source,
                            FlightTicketObject.Response.Response.FlightItinerary.Origin,
                            FlightTicketObject.Response.Response.FlightItinerary.Destination,

                            FlightTicketObject.Response.Response.FlightItinerary.AirlineCode,
                            FlightTicketObject.Response.Response.FlightItinerary.LastTicketDate,
                            FlightTicketObject.Response.Response.FlightItinerary.ValidatingAirlineCode,
                            FlightTicketObject.Response.Response.FlightItinerary.AirlineRemark,
                            FlightTicketObject.Response.Response.FlightItinerary.AirlineTollFreeNo,
                            FlightTicketObject.Response.Response.FlightItinerary.IsLCC,
                            FlightTicketObject.Response.Response.FlightItinerary.NonRefundable,
                            FlightTicketObject.Response.Response.FlightItinerary.FareType,
                            FlightTicketObject.Response.Response.FlightItinerary.CreditNoteCreatedOn,
                            FlightTicketObject.Response.Response.FlightItinerary.CancellationCharges,
                            FlightTicketObject.Response.Response.FlightItinerary.Status,
                          //Fare
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.Currency,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.BaseFare,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.Tax,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.YQTax,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.AdditionalTxnFeeOfrd,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.AdditionalTxnFeePub,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.PGCharge,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.OtherCharges,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.Discount,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.PublishedFare,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.CommissionEarned,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.PLBEarned,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.IncentiveEarned,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.OfferedFare,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TdsOnCommission,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TdsOnPLB,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TdsOnIncentive,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.ServiceFee,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TotalBaggageCharges,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TotalMealCharges,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TotalSeatCharges,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TotalSpecialServiceCharges
                            
                            });

                        }

                        //Tax Breakup
                        if (FlightTicketObject.Response.Response.FlightItinerary.Fare.TaxBreakup.Count != null)
                        {

                            for (int k = 0; k < FlightTicketObject.Response.Response.FlightItinerary.Fare.TaxBreakup.Count; k++)
                            {
                                objTaxBreakup.Rows.Add(new object[] { 
                                FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                FlightTicketObject.Response.Response.FlightItinerary.Fare.TaxBreakup[k].key,
                                FlightTicketObject.Response.Response.FlightItinerary.Fare.TaxBreakup[k].value
                            });
                            }
                        }



                        //Tax Change BU
                        if (FlightTicketObject.Response.Response.FlightItinerary.Fare.ChargeBU.Count != null)
                        {

                            for (int s = 0; s < FlightTicketObject.Response.Response.FlightItinerary.Fare.ChargeBU.Count; s++)
                            {
                                objChangeBU.Rows.Add(new object[] { 
                                FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                FlightTicketObject.Response.Response.FlightItinerary.Fare.ChargeBU[s].key,
                                FlightTicketObject.Response.Response.FlightItinerary.Fare.ChargeBU[s].value
                            });
                            }
                        }

                        //Passenger Details
                        if (FlightTicketObject.Response.Response.FlightItinerary.Passenger.Count != null)
                        {

                            for (int s = 0; s < FlightTicketObject.Response.Response.FlightItinerary.Passenger.Count; s++)
                            {
                                objPassenger.Rows.Add(new object[] { 
                                FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].PaxId,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Title,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].FirstName,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].LastName,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].PaxType,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].DateOfBirth,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Gender,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].PassportNo,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].PassportExpiry,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].AddressLine1,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].AddressLine2,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].City,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].CountryCode,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].CountryName,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Nationality,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].ContactNo,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Email,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].IsLeadPax,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].FFAirlineCode,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].FFNumber,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].GSTCompanyAddress,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].GSTCompanyContactNumber,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].GSTCompanyEmail,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].GSTCompanyName,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].GSTNumber,
                                //Fare
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.Currency,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.BaseFare,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.Tax,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.YQTax,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.AdditionalTxnFeeOfrd,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.AdditionalTxnFeePub,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.PGCharge,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.OtherCharges,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.Discount,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.PublishedFare,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.CommissionEarned,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.PLBEarned,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.IncentiveEarned,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.OfferedFare,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TdsOnCommission,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TdsOnPLB,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TdsOnIncentive,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.ServiceFee,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TotalBaggageCharges,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TotalMealCharges,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TotalSeatCharges,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TotalSpecialServiceCharges,

                                //ticket
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.TicketId,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.TicketNumber,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.IssueDate,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.ValidatingAirline,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.Remarks,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.ServiceFeeDisplayType,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.Status,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket. ConjunctionNumber,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.TicketType
                                //FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr[s].Detail,
                                //FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr[s].SsrCode,
                                //FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr[s].SsrStatus
                                            

                            });

                                //Baggage Details
                                if (FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Baggage != null)
                                {

                                    if (FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Baggage.Count != null)
                                    {

                                        for (int v = 0; v < FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Baggage.Count; v++)
                                        {
                                            objBaggage.Rows.Add(new object[] { 
                                        FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].PaxId,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Baggage[v].AirlineCode,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Baggage[v].FlightNumber,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Baggage[v].WayType,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Baggage[v].Code,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Baggage[v].Description,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Baggage[v].Weight,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Baggage[v].Currency,
                                         FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Baggage[v].Price,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Baggage[v].Origin,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Baggage[v].Destination
                                       
                                     });
                                        }
                                    }
                                }
                                //Meal Dynamic Details
                                if (FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].MealDynamic != null)
                                {
                                    if (FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].MealDynamic.Count != null)
                                    {

                                        for (int v = 0; v < FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].MealDynamic.Count; v++)
                                        {
                                            objMealDynamic.Rows.Add(new object[] { 
                                        FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].PaxId,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].MealDynamic[v].AirlineCode,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].MealDynamic[v].FlightNumber,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].MealDynamic[v].WayType,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].MealDynamic[v].Code,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].MealDynamic[v].Description,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].MealDynamic[v].AirlineDescription,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].MealDynamic[v].Quantity,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].MealDynamic[v].Currency,
                                         FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].MealDynamic[v].Price,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].MealDynamic[v].Origin,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].MealDynamic[v].Destination
                                       
                                     });
                                        }
                                    }
                                }
                                ////Segment Aditional Info
                                if (FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo != null)
                                {

                                    if (FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo.Count != null)
                                    {

                                        for (int v = 0; v < FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo.Count; v++)
                                        {
                                            objSegmentAdditionalInfo.Rows.Add(new object[] { 
                                        FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].PaxId,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[v].FareBasis,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[v].NVA,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[v].NVB,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[v].Baggage,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[v].Meal,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[v].Seat,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[v].SpecialService
                                     });
                                        }
                                    }
                                }

                                ////SSR
                                if (FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr != null)
                                {
                                    if (FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr.Count != null)
                                    {

                                        for (int v = 0; v < FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr.Count; v++)
                                        {
                                            objssr.Rows.Add(new object[] { 
                                        FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].PaxId,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr[v].Detail,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr[v].SsrCode,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr[v].SsrStatus,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr[v].Status
                                     });
                                        }
                                    }
                                }


                            }
                        }



                        //Fare Rule
                        if (FlightTicketObject.Response.Response.FlightItinerary.FareRules != null)
                        {

                            if (FlightTicketObject.Response.Response.FlightItinerary.FareRules.Count != null)
                            {

                                for (int q = 0; q < FlightTicketObject.Response.Response.FlightItinerary.FareRules.Count; q++)
                                {
                                    objFareRules.Rows.Add(new object[] { 
                                FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                FlightTicketObject.Response.Response.FlightItinerary.FareRules[q].Origin,
                                 FlightTicketObject.Response.Response.FlightItinerary.FareRules[q].Destination,
                                FlightTicketObject.Response.Response.FlightItinerary.FareRules[q].Airline,
                                FlightTicketObject.Response.Response.FlightItinerary.FareRules[q].FareBasisCode,
                                FlightTicketObject.Response.Response.FlightItinerary.FareRules[q].FareRuleDetail,
                                FlightTicketObject.Response.Response.FlightItinerary.FareRules[q].FareRestriction

                            });
                                }
                            }
                        }
                        //Segments
                        if (FlightTicketObject.Response.Response.FlightItinerary.Segments.Count != null)
                        {
                            for (int n = 0; n < FlightTicketObject.Response.Response.FlightItinerary.Segments.Count; n++)
                            {


                                objSegments.Rows.Add(new object[] { 
                                    FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Baggage,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].CabinBaggage,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].TripIndicator,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].SegmentIndicator,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].AirlinePNR,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Duration,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].GroundTime,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Mile,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].StopOver,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].StopPoint,

                                     FlightTicketObject.Response.Response.FlightItinerary.Segments[n].StopPointArrivalTime,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].StopPointDepartureTime,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Craft,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Remark,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].IsETicketEligible,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].FlightStatus,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Status,
                                    
                                    //Adding Airline
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Airline.AirlineCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Airline.AirlineName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Airline.FlightNumber,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Airline.FareClass,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Airline.OperatingCarrier,
                                    //Adding Origin
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.AirportCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.AirportName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.Terminal,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.CityCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.CityName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.CountryCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.CountryName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.DepTime,
                                     //Adding Destination
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.AirportCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.AirportName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.Terminal,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.CityCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.CityName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.CountryCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.CountryName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.ArrTime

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
                        ds.Tables.Add(objTicket);
                        ds.Tables.Add(objPassenger);
                        ds.Tables.Add(objBaggage);
                        ds.Tables.Add(objMealDynamic);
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
            #endregion
            #region "Non Lcc Data"
            else   //Non Lcc Data
            {


                string requestdata = "{" +
                                           "\"EndUserIp\": \"192.168.11.58\"," +
                                           "\"TokenId\":\"" + TokenId + "\"," +
                                           "\"TraceId\": \"" + TraceId + "\"," +
                                           "\"PNR\": \"" + pnrNo + "\"," +
                                           "\"BookingId\": " + bookingId + "" +
                                       "}";

                //Live URL
               string output = common.GetResponse(requestdata, "https://booking.travelboutiqueonline.com/AirAPI_V10/AirService.svc/rest/Ticket");

                //Test URL
             //    string output = common.GetResponse(requestdata, "http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest/Ticket");


                FlightTicketObject = JsonConvert.DeserializeObject<generaltbo.FlightTicketObject>(output);
                objMsg = new generaltbo.ReturnMessageDataset();
                objMsg.StatusCode = FlightTicketObject.Response.ResponseStatus;
                object ErrorCode = FlightTicketObject.Response.Error.ErrorCode;


                if (objMsg.StatusCode == 1)
                {
                    if (ErrorCode.ToString() == "0")
                    {

                        DataTable objResponse = new DataTable("Response");
                        objResponse.Columns.Add("ResponseStatus");
                        objResponse.Columns.Add("ErrorCode");
                        objResponse.Columns.Add("ErrorMessage");
                        objResponse.Columns.Add("TraceId");


                        objResponse.Rows.Add(new object[] { FlightTicketObject.Response.ResponseStatus,
                  FlightTicketObject.Response.Error.ErrorCode,
                  FlightTicketObject.Response.Error.ErrorMessage,
                  FlightTicketObject.Response.TraceId,
                  });


                        DataTable objFlightBookResponse = new DataTable("FlightBookResponse");
                        objFlightBookResponse.Columns.Add("PNR");
                        objFlightBookResponse.Columns.Add("BookingId");
                        objFlightBookResponse.Columns.Add("SSRDenied");
                        objFlightBookResponse.Columns.Add("SSRMessage");
                        objFlightBookResponse.Columns.Add("Status");
                        objFlightBookResponse.Columns.Add("IsPriceChanged");
                        objFlightBookResponse.Columns.Add("IsTimeChanged");
                        objFlightBookResponse.Columns.Add("TicketStatus");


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
                        objPassenger.Columns.Add("TicketId");
                        objPassenger.Columns.Add("TicketNumber");
                        objPassenger.Columns.Add("IssueDate");
                        objPassenger.Columns.Add("ValidatingAirline");
                        objPassenger.Columns.Add("Remarks");
                        objPassenger.Columns.Add("ServiceFeeDisplayType");
                        objPassenger.Columns.Add("Status");
                        objPassenger.Columns.Add("ConjunctionNumber");
                        objPassenger.Columns.Add("TicketType");
                        objPassenger.Columns.Add("Detail");
                        objPassenger.Columns.Add("SsrCode");
                        objPassenger.Columns.Add("SsrStatus");
                        objPassenger.Columns.Add("FareBasis");
                        objPassenger.Columns.Add("NVA");
                        objPassenger.Columns.Add("NVB");
                        objPassenger.Columns.Add("Baggage");
                        objPassenger.Columns.Add("Meal");
                        objPassenger.Columns.Add("Seat");
                        objPassenger.Columns.Add("SpecialService");



                        //Start Fare Tax Breakup
                        DataTable objTaxBreakup2 = new DataTable("TaxBreakup2");
                        objTaxBreakup2.Columns.Add("BookingId");
                        objTaxBreakup2.Columns.Add("key");
                        objTaxBreakup2.Columns.Add("value");

                        //Start Fare ssr
                        DataTable objssrFare = new DataTable("Ssr");
                        objssrFare.Columns.Add("Detail");
                        objssrFare.Columns.Add("SsrCode");
                        objssrFare.Columns.Add("SsrStatus");
                        objssrFare.Columns.Add("Status");

                        //Start Fare ticket
                        DataTable objTicket = new DataTable("Ticket");
                        objTicket.Columns.Add("TicketId");
                        objTicket.Columns.Add("TicketNumber");
                        objTicket.Columns.Add("IssueDate");
                        objTicket.Columns.Add("ValidatingAirline");
                        objTicket.Columns.Add("Remarks");
                        objTicket.Columns.Add("ServiceFeeDisplayType");
                        objTicket.Columns.Add("Status");
                        objTicket.Columns.Add("ConjunctionNumber");
                        objTicket.Columns.Add("TicketType");

                        //Start Fare ssr
                        DataTable objfaressr = new DataTable("Ssr");
                        objfaressr.Columns.Add("Detail");
                        objfaressr.Columns.Add("SsrCode");
                        objfaressr.Columns.Add("SsrStatus");
                        objfaressr.Columns.Add("Status");


                        //Start Fare SegmentAdditionalInfo
                        DataTable objSegmentAdditionalInfo = new DataTable("SegmentAdditionalInfo");
                        objSegmentAdditionalInfo.Columns.Add("FareBasis");
                        objSegmentAdditionalInfo.Columns.Add("NVA");
                        objSegmentAdditionalInfo.Columns.Add("NVB");
                        objSegmentAdditionalInfo.Columns.Add("Baggage");
                        objSegmentAdditionalInfo.Columns.Add("Meal");
                        objSegmentAdditionalInfo.Columns.Add("Seat");
                        objSegmentAdditionalInfo.Columns.Add("SpecialService");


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

                        if (FlightTicketObject.Response.Response != null)
                        {

                            objFlightBookResponse.Rows.Add(new object[] { 
                            FlightTicketObject.Response.Response.PNR,
                            FlightTicketObject.Response.Response.BookingId,
                            FlightTicketObject.Response.Response.SSRDenied,
                            FlightTicketObject.Response.Response.SSRMessage,
                            FlightTicketObject.Response.Response.Status,
                            FlightTicketObject.Response.Response.IsPriceChanged,
                            FlightTicketObject.Response.Response.IsTimeChanged,
                            FlightTicketObject.Response.Response.TicketStatus
                             });

                        }
                        if (FlightTicketObject.Response.Response.FlightItinerary != null)
                        {

                            objFlightItinerary.Rows.Add(new object[] { 
                               FlightTicketObject.Response.Response.FlightItinerary.IssuancePcc,
                            FlightTicketObject.Response.Response.FlightItinerary.TripIndicator,
                            FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                            FlightTicketObject.Response.Response.FlightItinerary.IsManual,
                            FlightTicketObject.Response.Response.FlightItinerary.PNR,
                            FlightTicketObject.Response.Response.FlightItinerary.IsDomestic,
                            FlightTicketObject.Response.Response.FlightItinerary.Source,
                            FlightTicketObject.Response.Response.FlightItinerary.Origin,
                            FlightTicketObject.Response.Response.FlightItinerary.Destination,

                            FlightTicketObject.Response.Response.FlightItinerary.AirlineCode,
                            FlightTicketObject.Response.Response.FlightItinerary.LastTicketDate,
                            FlightTicketObject.Response.Response.FlightItinerary.ValidatingAirlineCode,
                            FlightTicketObject.Response.Response.FlightItinerary.AirlineRemark,
                            FlightTicketObject.Response.Response.FlightItinerary.AirlineTollFreeNo,
                            FlightTicketObject.Response.Response.FlightItinerary.IsLCC,
                            FlightTicketObject.Response.Response.FlightItinerary.NonRefundable,
                            FlightTicketObject.Response.Response.FlightItinerary.FareType,
                            FlightTicketObject.Response.Response.FlightItinerary.CreditNoteCreatedOn,
                            FlightTicketObject.Response.Response.FlightItinerary.CancellationCharges,
                            FlightTicketObject.Response.Response.FlightItinerary.Status,
                          //Fare
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.Currency,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.BaseFare,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.Tax,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.YQTax,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.AdditionalTxnFeeOfrd,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.AdditionalTxnFeePub,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.PGCharge,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.OtherCharges,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.Discount,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.PublishedFare,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.CommissionEarned,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.PLBEarned,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.IncentiveEarned,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.OfferedFare,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TdsOnCommission,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TdsOnPLB,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TdsOnIncentive,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.ServiceFee,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TotalBaggageCharges,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TotalMealCharges,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TotalSeatCharges,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TotalSpecialServiceCharges
                            
                            });

                        }

                        //Tax Breakup
                        if (FlightTicketObject.Response.Response.FlightItinerary.Fare.TaxBreakup.Count != null)
                        {

                            for (int k = 0; k < FlightTicketObject.Response.Response.FlightItinerary.Fare.TaxBreakup.Count; k++)
                            {
                                objTaxBreakup.Rows.Add(new object[] { 
                                FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                FlightTicketObject.Response.Response.FlightItinerary.Fare.TaxBreakup[k].key,
                                FlightTicketObject.Response.Response.FlightItinerary.Fare.TaxBreakup[k].value
                            });
                            }
                        }



                        //Tax Change BU
                        if (FlightTicketObject.Response.Response.FlightItinerary.Fare.ChargeBU.Count != null)
                        {

                            for (int s = 0; s < FlightTicketObject.Response.Response.FlightItinerary.Fare.ChargeBU.Count; s++)
                            {
                                objChangeBU.Rows.Add(new object[] { 
                                FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                FlightTicketObject.Response.Response.FlightItinerary.Fare.ChargeBU[s].key,
                                FlightTicketObject.Response.Response.FlightItinerary.Fare.ChargeBU[s].value
                            });
                            }
                        }

                        //Passenger Details
                        if (FlightTicketObject.Response.Response.FlightItinerary.Passenger.Count != null)
                        {

                            for (int s = 0; s < FlightTicketObject.Response.Response.FlightItinerary.Passenger.Count; s++)
                            {
                                objPassenger.Rows.Add(new object[] { 
                                FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].PaxId,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Title,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].FirstName,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].LastName,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].PaxType,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].DateOfBirth,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Gender,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].PassportNo,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].PassportExpiry,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].AddressLine1,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].AddressLine2,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].City,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].CountryCode,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].CountryName,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Nationality,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].ContactNo,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Email,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].IsLeadPax,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].FFAirlineCode,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].FFNumber,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].GSTCompanyAddress,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].GSTCompanyContactNumber,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].GSTCompanyEmail,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].GSTCompanyName,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].GSTNumber,
                                //Fare
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.Currency,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.BaseFare,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.Tax,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.YQTax,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.AdditionalTxnFeeOfrd,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.AdditionalTxnFeePub,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.PGCharge,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.OtherCharges,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.Discount,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.PublishedFare,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.CommissionEarned,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.PLBEarned,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.IncentiveEarned,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.OfferedFare,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TdsOnCommission,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TdsOnPLB,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TdsOnIncentive,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.ServiceFee,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TotalBaggageCharges,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TotalMealCharges,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TotalSeatCharges,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TotalSpecialServiceCharges,

                                //ticket
                                 FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.TicketId,
                                  FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.TicketNumber,
                                   FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.IssueDate,
                                    FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.ValidatingAirline,
                                     FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.Remarks,
                                       FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.ServiceFeeDisplayType,
                                         FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.Status,
                                          FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket. ConjunctionNumber,
                                           FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.TicketType,

                                           //fare ssr
                                           FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr[s].Detail,
                                            FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr[s].SsrCode,
                                             FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr[s].SsrStatus,

                                             //fare SegmentAdditionalInfo
                                              FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[s].FareBasis,
                                            FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[s].NVA,
                                             FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[s].NVB,
                                              FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[s].Baggage,
                                            FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[s].Meal,
                                             FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[s].Seat,
                                              FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[s].SpecialService,
                                             
                            });



                                //  //ssr
                                //  if (FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo.Count != null)
                                //  {

                                //      for (int v = 0; v < FlightTicketObject.Response.Response.FlightItinerary.Fare.ChargeBU.Count; v++)
                                //      {
                                //          objChangeBU.Rows.Add(new object[] { 
                                //    FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                //    FlightTicketObject.Response.Response.FlightItinerary.Fare.ChargeBU[s].key,
                                //    FlightTicketObject.Response.Response.FlightItinerary.Fare.ChargeBU[s].value
                                //});
                                //      }
                                //  }


                            }
                        }

                        ////fare ssr
                        //if (FlightTicketObject.Response.Response.FlightItinerary.Passenger.s.Count != null)
                        //{

                        //    for (int s = 0; s < FlightTicketObject.Response.Response.FlightItinerary.Passenger.Count; s++)
                        //    {
                        //        objPassenger.Rows.Add(new object[] { 
                        //          FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                        //          FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].PaxId,
                        //          FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Title,
                        //          FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].FirstName,
                        //          FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].LastName,
                        //           });
                        //    }
                        //}
                        //Fare Rule
                        if (FlightTicketObject.Response.Response.FlightItinerary.FareRules.Count != null)
                        {

                            for (int q = 0; q < FlightTicketObject.Response.Response.FlightItinerary.FareRules.Count; q++)
                            {
                                objFareRules.Rows.Add(new object[] { 
                                FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                FlightTicketObject.Response.Response.FlightItinerary.FareRules[q].Origin,
                                 FlightTicketObject.Response.Response.FlightItinerary.FareRules[q].Destination,
                                FlightTicketObject.Response.Response.FlightItinerary.FareRules[q].Airline,
                                FlightTicketObject.Response.Response.FlightItinerary.FareRules[q].FareBasisCode,
                                FlightTicketObject.Response.Response.FlightItinerary.FareRules[q].FareRuleDetail,
                                FlightTicketObject.Response.Response.FlightItinerary.FareRules[q].FareRestriction

                            });
                            }
                        }
                        //Segments
                        if (FlightTicketObject.Response.Response.FlightItinerary.Segments.Count != null)
                        {
                            for (int n = 0; n < FlightTicketObject.Response.Response.FlightItinerary.Segments.Count; n++)
                            {


                                objSegments.Rows.Add(new object[] { 
                                    FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Baggage,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].CabinBaggage,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].TripIndicator,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].SegmentIndicator,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].AirlinePNR,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Duration,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].GroundTime,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Mile,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].StopOver,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].StopPoint,

                                     FlightTicketObject.Response.Response.FlightItinerary.Segments[n].StopPointArrivalTime,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].StopPointDepartureTime,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Craft,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Remark,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].IsETicketEligible,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].FlightStatus,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Status,
                                    
                                    //Adding Airline
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Airline.AirlineCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Airline.AirlineName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Airline.FlightNumber,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Airline.FareClass,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Airline.OperatingCarrier,
                                    //Adding Origin
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.AirportCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.AirportName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.Terminal,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.CityCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.CityName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.CountryCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.CountryName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.DepTime,
                                     //Adding Destination
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.AirportCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.AirportName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.Terminal,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.CityCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.CityName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.CountryCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.CountryName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.ArrTime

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
            #endregion


        }
        public generaltbo.ReturnMessageDataset FlightTicketNonLCC(string TokenId, string ResultIndex, string TraceId, string IsLCC, string bookingId, string pnrNo, String[] FlightBook, DataTable dtPassenger)
        {

            try
            {
                #region "Non Lcc Data"
                string requestdata = "";
                if (dtPassenger.Rows.Count > 0)
                {
                    if (dtPassenger.Rows[0]["PassportNo"].ToString() == "")
                    {
                        requestdata = "{" +
                                          "\"EndUserIp\": \"192.168.11.58\"," +
                                          "\"TokenId\":\"" + TokenId + "\"," +
                                          "\"TraceId\": \"" + TraceId + "\"," +
                                          "\"PNR\": \"" + pnrNo + "\"," +
                                          "\"BookingId\": " + bookingId + "" +
                                      "}";
                    }
                    else
                    {
                        requestdata = "{" +
                                          "\"EndUserIp\": \"192.168.11.58\"," +
                                          "\"TokenId\":\"" + TokenId + "\"," +
                                          "\"TraceId\": \"" + TraceId + "\"," +
                                          "\"PNR\": \"" + pnrNo + "\"," +
                                          "\"BookingId\": " + bookingId + ",";
                        requestdata += "\"Passport\": [";
                        string requestdataloop1 = "";
                        for (int j = 0; j < dtPassenger.Rows.Count; j++)
                        {


                            requestdataloop1 += "{" +
                                                "\"PaxId\": \"" + dtPassenger.Rows[j]["PaxId"].ToString() + "\"," +
                                                "\"PassportNo\": \"" + dtPassenger.Rows[j]["PassportNo"].ToString() + "\"," +
                                                "\"PassportExpiry\": \"" + dtPassenger.Rows[j]["PassportExpiry"].ToString() + "\"," +
                                                "\"DateOfBirth\":  \"" + dtPassenger.Rows[j]["DateOfBirth"].ToString() + "\"";
                            requestdataloop1 += "},";

                        }
                        requestdataloop1 = requestdataloop1.Substring(0, requestdataloop1.Length - 1);
                        requestdata += requestdataloop1 + "]";

                        requestdata += "}";
                    }
                }



                //Live URL
                  string output = common.GetResponse(requestdata, "https://booking.travelboutiqueonline.com/AirAPI_V10/AirService.svc/rest/Ticket");

                //Test URL
            //    string output = common.GetResponse(requestdata, "http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest/Ticket");


                FlightTicketObject = JsonConvert.DeserializeObject<generaltbo.FlightTicketObject>(output);
                objMsg = new generaltbo.ReturnMessageDataset();
                objMsg.StatusCode = FlightTicketObject.Response.ResponseStatus;
                object ErrorCode = FlightTicketObject.Response.Error.ErrorCode;


                if (objMsg.StatusCode == 1)
                {
                    if (ErrorCode.ToString() == "0")
                    {

                        DataTable objResponse = new DataTable("Response");
                        objResponse.Columns.Add("ResponseStatus");
                        objResponse.Columns.Add("ErrorCode");
                        objResponse.Columns.Add("ErrorMessage");
                        objResponse.Columns.Add("TraceId");


                        objResponse.Rows.Add(new object[] { FlightTicketObject.Response.ResponseStatus,
                  FlightTicketObject.Response.Error.ErrorCode,
                  FlightTicketObject.Response.Error.ErrorMessage,
                  FlightTicketObject.Response.TraceId,
                  });


                        DataTable objFlightBookResponse = new DataTable("FlightBookResponse");
                        objFlightBookResponse.Columns.Add("PNR");
                        objFlightBookResponse.Columns.Add("BookingId");
                        objFlightBookResponse.Columns.Add("SSRDenied");
                        objFlightBookResponse.Columns.Add("SSRMessage");
                        objFlightBookResponse.Columns.Add("Status");
                        objFlightBookResponse.Columns.Add("IsPriceChanged");
                        objFlightBookResponse.Columns.Add("IsTimeChanged");
                        objFlightBookResponse.Columns.Add("TicketStatus");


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
                        objPassenger.Columns.Add("TicketId");
                        objPassenger.Columns.Add("TicketNumber");
                        objPassenger.Columns.Add("IssueDate");
                        objPassenger.Columns.Add("ValidatingAirline");
                        objPassenger.Columns.Add("Remarks");
                        objPassenger.Columns.Add("ServiceFeeDisplayType");
                        objPassenger.Columns.Add("Status");
                        objPassenger.Columns.Add("ConjunctionNumber");
                        objPassenger.Columns.Add("TicketType");
                        //objPassenger.Columns.Add("Detail");
                        //objPassenger.Columns.Add("SsrCode");
                        //objPassenger.Columns.Add("SsrStatus");
                        //objPassenger.Columns.Add("FareBasis");
                        //objPassenger.Columns.Add("NVA");
                        //objPassenger.Columns.Add("NVB");
                        //objPassenger.Columns.Add("Baggage");
                        //objPassenger.Columns.Add("Meal");
                        //objPassenger.Columns.Add("Seat");
                        //objPassenger.Columns.Add("SpecialService");



                        //Start Fare Tax Breakup
                        DataTable objTaxBreakup2 = new DataTable("TaxBreakup2");
                        objTaxBreakup2.Columns.Add("BookingId");
                        objTaxBreakup2.Columns.Add("key");
                        objTaxBreakup2.Columns.Add("value");

                        //Start Fare ssr
                        DataTable objssr = new DataTable("Ssr");
                        objssr.Columns.Add("BookingId");
                        objssr.Columns.Add("PaxId");
                        objssr.Columns.Add("Detail");
                        objssr.Columns.Add("SsrCode");
                        objssr.Columns.Add("SsrStatus");
                        objssr.Columns.Add("Status");


                        //Start Fare SegmentAdditionalInfo
                        DataTable objSegmentAdditionalInfo = new DataTable("SegmentAdditionalInfo");
                        objSegmentAdditionalInfo.Columns.Add("BookingId");
                        objSegmentAdditionalInfo.Columns.Add("PaxId");
                        objSegmentAdditionalInfo.Columns.Add("FareBasis");
                        objSegmentAdditionalInfo.Columns.Add("NVA");
                        objSegmentAdditionalInfo.Columns.Add("NVB");
                        objSegmentAdditionalInfo.Columns.Add("Baggage");
                        objSegmentAdditionalInfo.Columns.Add("Meal");
                        objSegmentAdditionalInfo.Columns.Add("Seat");
                        objSegmentAdditionalInfo.Columns.Add("SpecialService");

                        //Start Fare ticket
                        DataTable objTicket = new DataTable("Ticket");
                        objTicket.Columns.Add("TicketId");
                        objTicket.Columns.Add("TicketNumber");
                        objTicket.Columns.Add("IssueDate");
                        objTicket.Columns.Add("ValidatingAirline");
                        objTicket.Columns.Add("Remarks");
                        objTicket.Columns.Add("ServiceFeeDisplayType");
                        objTicket.Columns.Add("Status");
                        objTicket.Columns.Add("ConjunctionNumber");
                        objTicket.Columns.Add("TicketType");

                        //Start Fare ssr
                        DataTable objfaressr = new DataTable("FareSsr");
                        objfaressr.Columns.Add("Detail");
                        objfaressr.Columns.Add("SsrCode");
                        objfaressr.Columns.Add("SsrStatus");
                        objfaressr.Columns.Add("Status");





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

                        if (FlightTicketObject.Response.Response != null)
                        {

                            objFlightBookResponse.Rows.Add(new object[] {
                            FlightTicketObject.Response.Response.PNR,
                            FlightTicketObject.Response.Response.BookingId,
                            FlightTicketObject.Response.Response.SSRDenied,
                            FlightTicketObject.Response.Response.SSRMessage,
                            FlightTicketObject.Response.Response.Status,
                            FlightTicketObject.Response.Response.IsPriceChanged,
                            FlightTicketObject.Response.Response.IsTimeChanged,
                             FlightTicketObject.Response.Response.TicketStatus
                             });

                        }
                        if (FlightTicketObject.Response.Response.FlightItinerary != null)
                        {

                            objFlightItinerary.Rows.Add(new object[] {
                               FlightTicketObject.Response.Response.FlightItinerary.IssuancePcc,
                            FlightTicketObject.Response.Response.FlightItinerary.TripIndicator,
                            FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                            FlightTicketObject.Response.Response.FlightItinerary.IsManual,
                            FlightTicketObject.Response.Response.FlightItinerary.PNR,
                            FlightTicketObject.Response.Response.FlightItinerary.IsDomestic,
                            FlightTicketObject.Response.Response.FlightItinerary.Source,
                            FlightTicketObject.Response.Response.FlightItinerary.Origin,
                            FlightTicketObject.Response.Response.FlightItinerary.Destination,

                            FlightTicketObject.Response.Response.FlightItinerary.AirlineCode,
                            FlightTicketObject.Response.Response.FlightItinerary.LastTicketDate,
                            FlightTicketObject.Response.Response.FlightItinerary.ValidatingAirlineCode,
                            FlightTicketObject.Response.Response.FlightItinerary.AirlineRemark,
                            FlightTicketObject.Response.Response.FlightItinerary.AirlineTollFreeNo,
                            FlightTicketObject.Response.Response.FlightItinerary.IsLCC,
                            FlightTicketObject.Response.Response.FlightItinerary.NonRefundable,
                            FlightTicketObject.Response.Response.FlightItinerary.FareType,
                            FlightTicketObject.Response.Response.FlightItinerary.CreditNoteCreatedOn,
                            FlightTicketObject.Response.Response.FlightItinerary.CancellationCharges,
                            FlightTicketObject.Response.Response.FlightItinerary.Status,
                          //Fare
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.Currency,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.BaseFare,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.Tax,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.YQTax,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.AdditionalTxnFeeOfrd,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.AdditionalTxnFeePub,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.PGCharge,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.OtherCharges,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.Discount,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.PublishedFare,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.CommissionEarned,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.PLBEarned,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.IncentiveEarned,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.OfferedFare,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TdsOnCommission,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TdsOnPLB,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TdsOnIncentive,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.ServiceFee,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TotalBaggageCharges,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TotalMealCharges,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TotalSeatCharges,
                            FlightTicketObject.Response.Response.FlightItinerary.Fare.TotalSpecialServiceCharges

                            });

                        }

                        //Tax Breakup
                        if (FlightTicketObject.Response.Response.FlightItinerary.Fare.TaxBreakup.Count != null)
                        {

                            for (int k = 0; k < FlightTicketObject.Response.Response.FlightItinerary.Fare.TaxBreakup.Count; k++)
                            {
                                objTaxBreakup.Rows.Add(new object[] {
                                FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                FlightTicketObject.Response.Response.FlightItinerary.Fare.TaxBreakup[k].key,
                                FlightTicketObject.Response.Response.FlightItinerary.Fare.TaxBreakup[k].value
                            });
                            }
                        }



                        //Tax Change BU
                        if (FlightTicketObject.Response.Response.FlightItinerary.Fare.ChargeBU.Count != null)
                        {

                            for (int s = 0; s < FlightTicketObject.Response.Response.FlightItinerary.Fare.ChargeBU.Count; s++)
                            {
                                objChangeBU.Rows.Add(new object[] {
                                FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                FlightTicketObject.Response.Response.FlightItinerary.Fare.ChargeBU[s].key,
                                FlightTicketObject.Response.Response.FlightItinerary.Fare.ChargeBU[s].value
                            });
                            }
                        }

                        //Passenger Details
                        if (FlightTicketObject.Response.Response.FlightItinerary.Passenger.Count != null)
                        {
                           
                           for (int s = 0; s < FlightTicketObject.Response.Response.FlightItinerary.Passenger.Count; s++)
                           {                     
                                    objPassenger.Rows.Add(new object[] {
                                FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].PaxId,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Title,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].FirstName,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].LastName,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].PaxType,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].DateOfBirth,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Gender,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].PassportNo,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].PassportExpiry,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].AddressLine1,
                                //FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].AddressLine2,
                                "",  //Address 2 send Empty
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].City,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].CountryCode,
                                //FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].CountryName,
                                "", //Country Name send Empty
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Nationality,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].ContactNo,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Email,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].IsLeadPax,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].FFAirlineCode,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].FFNumber,
                                //FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].GSTCompanyAddress,
                                "",
                                //FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].GSTCompanyContactNumber,
                                "",
                                //FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].GSTCompanyEmail,
                                "",
                                //FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].GSTCompanyName,
                                "",
                                //FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].GSTNumber,
                                "",
                                //Fare
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.Currency,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.BaseFare,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.Tax,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.YQTax,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.AdditionalTxnFeeOfrd,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.AdditionalTxnFeePub,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.PGCharge,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.OtherCharges,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.Discount,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.PublishedFare,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.CommissionEarned,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.PLBEarned,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.IncentiveEarned,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.OfferedFare,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TdsOnCommission,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TdsOnPLB,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TdsOnIncentive,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.ServiceFee,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TotalBaggageCharges,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TotalMealCharges,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TotalSeatCharges,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Fare.TotalSpecialServiceCharges,

                                //ticket
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.TicketId,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.TicketNumber,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.IssueDate,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.ValidatingAirline,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.Remarks,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.ServiceFeeDisplayType,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.Status,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket. ConjunctionNumber,
                                FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ticket.TicketType

                                //fare ssr
                                //FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr[s].Detail,
                                //FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr[s].SsrCode,
                                //FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr[s].SsrStatus,

                                           
                                            
                            });


                                    ////Segment Aditional Info
                                    if (FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo.Count != null)
                                {

                                    for (int v = 0; v < FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo.Count; v++)
                                    {
                                        objSegmentAdditionalInfo.Rows.Add(new object[] {
                                        FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                       FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].PaxId,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[v].FareBasis,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[v].NVA,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[v].NVB,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[v].Baggage,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[v].Meal,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[v].Seat,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[v].SpecialService
                                     });
                                    }
                                }

                                ////SSR
                                if (FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr.Count != null)
                                {

                                    for (int v = 0; v < FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr.Count; v++)
                                    {
                                        objssr.Rows.Add(new object[] {
                                        FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].PaxId,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr[v].Detail,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr[v].SsrCode,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr[v].SsrStatus,
                                        FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Ssr[v].Status
                                     });
                                    }
                                }

                            }
                        }

                        ////fare ssr
                        //if (FlightTicketObject.Response.Response.FlightItinerary.Passenger.s.Count != null)
                        //{

                        //    for (int s = 0; s < FlightTicketObject.Response.Response.FlightItinerary.Passenger.Count; s++)
                        //    {
                        //        objPassenger.Rows.Add(new object[] { 
                        //          FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                        //          FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].PaxId,
                        //          FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].Title,
                        //          FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].FirstName,
                        //          FlightTicketObject.Response.Response.FlightItinerary.Passenger[s].LastName,
                        //           });
                        //    }
                        //}
                        //Fare Rule
                        if (FlightTicketObject.Response.Response.FlightItinerary.FareRules.Count != null)
                        {

                            for (int q = 0; q < FlightTicketObject.Response.Response.FlightItinerary.FareRules.Count; q++)
                            {
                                objFareRules.Rows.Add(new object[] {
                                FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                FlightTicketObject.Response.Response.FlightItinerary.FareRules[q].Origin,
                                 FlightTicketObject.Response.Response.FlightItinerary.FareRules[q].Destination,
                                FlightTicketObject.Response.Response.FlightItinerary.FareRules[q].Airline,
                                FlightTicketObject.Response.Response.FlightItinerary.FareRules[q].FareBasisCode,
                                FlightTicketObject.Response.Response.FlightItinerary.FareRules[q].FareRuleDetail,
                                FlightTicketObject.Response.Response.FlightItinerary.FareRules[q].FareRestriction

                            });
                            }
                        }
                        //Segments
                        if (FlightTicketObject.Response.Response.FlightItinerary.Segments.Count != null)
                        {
                            for (int n = 0; n < FlightTicketObject.Response.Response.FlightItinerary.Segments.Count; n++)
                            {


                                objSegments.Rows.Add(new object[] {
                                    FlightTicketObject.Response.Response.FlightItinerary.BookingId,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Baggage,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].CabinBaggage,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].TripIndicator,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].SegmentIndicator,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].AirlinePNR,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Duration,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].GroundTime,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Mile,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].StopOver,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].StopPoint,

                                     FlightTicketObject.Response.Response.FlightItinerary.Segments[n].StopPointArrivalTime,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].StopPointDepartureTime,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Craft,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Remark,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].IsETicketEligible,
                                     FlightTicketObject.Response.Response.FlightItinerary.Segments[n].FlightStatus,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Status,
                                    
                                    //Adding Airline
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Airline.AirlineCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Airline.AirlineName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Airline.FlightNumber,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Airline.FareClass,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Airline.OperatingCarrier,
                                    //Adding Origin
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.AirportCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.AirportName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.Terminal,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.CityCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.CityName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.CountryCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.Airport.CountryName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Origin.DepTime,
                                     //Adding Destination
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.AirportCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.AirportName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.Terminal,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.CityCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.CityName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.CountryCode,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.Airport.CountryName,
                                    FlightTicketObject.Response.Response.FlightItinerary.Segments[n].Destination.ArrTime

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
                #endregion
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return objMsg;
        }




    }
}
