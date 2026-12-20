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
    public class FlightGetBookingDetailsTbo
    {
         generaltbo.ReturnMessageDataset objMsg;
         generaltbo.BookingDetailsObject BookingDetailsObject;

         public generaltbo.ReturnMessageDataset FlightBookDetails(string TokenId, string Pnr, string BookingId, string TraceId)
        {
            string requestdata = "{" +
                                    "\"EndUserIp\": \"192.168.11.58\"," +
                                    "\"TokenId\": \"" + TokenId + "\"," +
                                     "\"TraceId\": \"" + TraceId + "\"," +
                                    "\"PNR\": \"" + Pnr + "\"," +
                                    "\"BookingId\": \"" + BookingId + "\"" +
                                "}";

            //Live URL
            string output = common.GetResponse(requestdata, "https://booking.travelboutiqueonline.com/AirAPI_V10/AirService.svc/rest/GetBookingDetails");

            //Test URL
          //  string output = common.GetResponse(requestdata, "http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest/GetBookingDetails");


            BookingDetailsObject = JsonConvert.DeserializeObject<generaltbo.BookingDetailsObject>(output);
            objMsg = new generaltbo.ReturnMessageDataset();
            objMsg.StatusCode = BookingDetailsObject.Response.ResponseStatus;

            if (objMsg.StatusCode == 1)
            {
                DataTable objResponse = new DataTable("Response");
                objResponse.Columns.Add("ResponseStatus");
                objResponse.Columns.Add("ErrorCode");
                objResponse.Columns.Add("ErrorMessage");
                objResponse.Columns.Add("TraceId");


                objResponse.Rows.Add(new object[] { BookingDetailsObject.Response.ResponseStatus,
                  BookingDetailsObject.Response.Error.ErrorCode,
                  BookingDetailsObject.Response.Error.ErrorMessage,
                  BookingDetailsObject.Response.TraceId,
                  });


                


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

                //Start Fare Rule
                DataTable objFareRules = new DataTable("FareRules");
                objFareRules.Columns.Add("BookingId");
                objFareRules.Columns.Add("Origin");
                objFareRules.Columns.Add("Destination");
                objFareRules.Columns.Add("Airline");
                objFareRules.Columns.Add("FareBasisCode");
                objFareRules.Columns.Add("FareRuleDetail");
                objFareRules.Columns.Add("FareRestriction");

                
                if (BookingDetailsObject.Response.FlightItinerary != null)
                {

                    objFlightItinerary.Rows.Add(new object[] { 
                               BookingDetailsObject.Response.FlightItinerary.IssuancePcc,
                            BookingDetailsObject.Response.FlightItinerary.TripIndicator,
                            BookingDetailsObject.Response.FlightItinerary.BookingId,
                            BookingDetailsObject.Response.FlightItinerary.IsManual,
                            BookingDetailsObject.Response.FlightItinerary.PNR,
                            BookingDetailsObject.Response.FlightItinerary.IsDomestic,
                            BookingDetailsObject.Response.FlightItinerary.Source,
                            BookingDetailsObject.Response.FlightItinerary.Origin,
                            BookingDetailsObject.Response.FlightItinerary.Destination,

                            BookingDetailsObject.Response.FlightItinerary.AirlineCode,
                            BookingDetailsObject.Response.FlightItinerary.LastTicketDate,
                            BookingDetailsObject.Response.FlightItinerary.ValidatingAirlineCode,
                            BookingDetailsObject.Response.FlightItinerary.AirlineRemark,
                            BookingDetailsObject.Response.FlightItinerary.AirlineTollFreeNo,
                            BookingDetailsObject.Response.FlightItinerary.IsLCC,
                            BookingDetailsObject.Response.FlightItinerary.NonRefundable,
                            BookingDetailsObject.Response.FlightItinerary.FareType,
                            BookingDetailsObject.Response.FlightItinerary.CreditNoteCreatedOn,
                            BookingDetailsObject.Response.FlightItinerary.CancellationCharges,
                            BookingDetailsObject.Response.FlightItinerary.Status,
                          //Fare
                            BookingDetailsObject.Response.FlightItinerary.Fare.Currency,
                            BookingDetailsObject.Response.FlightItinerary.Fare.BaseFare,
                            BookingDetailsObject.Response.FlightItinerary.Fare.Tax,
                            BookingDetailsObject.Response.FlightItinerary.Fare.YQTax,
                            BookingDetailsObject.Response.FlightItinerary.Fare.AdditionalTxnFeeOfrd,
                            BookingDetailsObject.Response.FlightItinerary.Fare.AdditionalTxnFeePub,
                            BookingDetailsObject.Response.FlightItinerary.Fare.PGCharge,
                            BookingDetailsObject.Response.FlightItinerary.Fare.OtherCharges,
                            BookingDetailsObject.Response.FlightItinerary.Fare.Discount,
                            BookingDetailsObject.Response.FlightItinerary.Fare.PublishedFare,
                            BookingDetailsObject.Response.FlightItinerary.Fare.CommissionEarned,
                            BookingDetailsObject.Response.FlightItinerary.Fare.PLBEarned,
                            BookingDetailsObject.Response.FlightItinerary.Fare.IncentiveEarned,
                            BookingDetailsObject.Response.FlightItinerary.Fare.OfferedFare,
                            BookingDetailsObject.Response.FlightItinerary.Fare.TdsOnCommission,
                            BookingDetailsObject.Response.FlightItinerary.Fare.TdsOnPLB,
                            BookingDetailsObject.Response.FlightItinerary.Fare.TdsOnIncentive,
                            BookingDetailsObject.Response.FlightItinerary.Fare.ServiceFee,
                            BookingDetailsObject.Response.FlightItinerary.Fare.TotalBaggageCharges,
                            BookingDetailsObject.Response.FlightItinerary.Fare.TotalMealCharges,
                            BookingDetailsObject.Response.FlightItinerary.Fare.TotalSeatCharges,
                            BookingDetailsObject.Response.FlightItinerary.Fare.TotalSpecialServiceCharges
                            
                            });

                }

                //Tax Breakup
                if (BookingDetailsObject.Response.FlightItinerary.Fare.TaxBreakup.Count != null)
                {

                    for (int k = 0; k < BookingDetailsObject.Response.FlightItinerary.Fare.TaxBreakup.Count; k++)
                    {
                        objTaxBreakup.Rows.Add(new object[] { 
                                BookingDetailsObject.Response.FlightItinerary.BookingId,
                                BookingDetailsObject.Response.FlightItinerary.Fare.TaxBreakup[k].key,
                                BookingDetailsObject.Response.FlightItinerary.Fare.TaxBreakup[k].value
                            });
                    }
                }
                //Tax Change BU
                if (BookingDetailsObject.Response.FlightItinerary.Fare.ChargeBU.Count != null)
                {

                    for (int s = 0; s < BookingDetailsObject.Response.FlightItinerary.Fare.ChargeBU.Count; s++)
                    {
                        objChangeBU.Rows.Add(new object[] { 
                                BookingDetailsObject.Response.FlightItinerary.BookingId,
                                BookingDetailsObject.Response.FlightItinerary.Fare.ChargeBU[s].key,
                                BookingDetailsObject.Response.FlightItinerary.Fare.ChargeBU[s].value
                            });
                    }
                }

                //Passenger Details
                if (BookingDetailsObject.Response.FlightItinerary.Passenger.Count != null)
                {

                    for (int s = 0; s < BookingDetailsObject.Response.FlightItinerary.Passenger.Count; s++)
                    {
                        objPassenger.Rows.Add(new object[] { 
                                BookingDetailsObject.Response.FlightItinerary.BookingId,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].PaxId,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Title,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].FirstName,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].LastName,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].PaxType,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].DateOfBirth,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Gender,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].PassportNo,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].PassportExpiry,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].AddressLine1,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].AddressLine2,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].City,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].CountryCode,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].CountryName,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Nationality,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].ContactNo,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Email,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].IsLeadPax,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].FFAirlineCode,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].FFNumber,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].GSTCompanyAddress,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].GSTCompanyContactNumber,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].GSTCompanyEmail,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].GSTCompanyName,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].GSTNumber,
                                //Fare
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.Currency,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.BaseFare,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.Tax,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.YQTax,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.AdditionalTxnFeeOfrd,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.AdditionalTxnFeePub,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.PGCharge,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.OtherCharges,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.Discount,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.PublishedFare,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.CommissionEarned,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.PLBEarned,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.IncentiveEarned,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.OfferedFare,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.TdsOnCommission,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.TdsOnPLB,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.TdsOnIncentive,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.ServiceFee,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.TotalBaggageCharges,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.TotalMealCharges,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.TotalSeatCharges,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.TotalSpecialServiceCharges,

                                 //ticket
                                 //BookingDetailsObject.Response.Response.FlightItinerary.Passenger[s].Ticket.TicketId,
                                 // FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Ticket.TicketNumber,
                                 //  FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Ticket.IssueDate,
                                 //   FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Ticket.ValidatingAirline,
                                 //    FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Ticket.Remarks,
                                 //      FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Ticket.ServiceFeeDisplayType,
                                 //        FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Ticket.Status,
                                 //         FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Ticket. ConjunctionNumber,
                                 //          FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Ticket.TicketType,

                                 //          //fare ssr
                                 //          FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Ssr[s].Detail,
                                 //           FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Ssr[s].SsrCode,
                                 //            FlightBookObject.Response.Response.FlightItinerary.Passenger[s].Ssr[s].SsrStatus,

                                 //            //fare SegmentAdditionalInfo
                                 //             FlightBookObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[s].FareBasis,
                                 //           FlightBookObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[s].NVA,
                                 //            FlightBookObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[s].NVB,
                                 //             FlightBookObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[s].Baggage,
                                 //           FlightBookObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[s].Meal,
                                 //            FlightBookObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[s].Seat,
                                 //             FlightBookObject.Response.Response.FlightItinerary.Passenger[s].SegmentAdditionalInfo[s].SpecialService,
                            });

                        //if (BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.TaxBreakup.Count != null || BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.TaxBreakup.Count != 0)
                        //{

                        //    for (int r = 0; r < BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.TaxBreakup.Count; r++)
                        //    {
                        //        objTaxBreakup2.Rows.Add(new object[] { 
                        //        BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.TaxBreakup
                        //         });
                        //    }
                        //}
                        
                        if (BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.ChargeBU.Count != null)
                        {

                            for (int r = 0; r < BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.ChargeBU.Count; r++)
                            {
                                objChangeBU2.Rows.Add(new object[] { 
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.ChargeBU[r].key,
                                BookingDetailsObject.Response.FlightItinerary.Passenger[s].Fare.ChargeBU[r].value
                                 });
                            }
                        }
                    }
                }


                //Fare Rule
                if (BookingDetailsObject.Response.FlightItinerary.FareRules.Count != null)
                {

                    for (int q = 0; q < BookingDetailsObject.Response.FlightItinerary.FareRules.Count; q++)
                    {
                        objFareRules.Rows.Add(new object[] { 
                                BookingDetailsObject.Response.FlightItinerary.BookingId,
                                BookingDetailsObject.Response.FlightItinerary.FareRules[q].Origin,
                                 BookingDetailsObject.Response.FlightItinerary.FareRules[q].Destination,
                                BookingDetailsObject.Response.FlightItinerary.FareRules[q].Airline,
                                BookingDetailsObject.Response.FlightItinerary.FareRules[q].FareBasisCode,
                                BookingDetailsObject.Response.FlightItinerary.FareRules[q].FareRuleDetail,
                                BookingDetailsObject.Response.FlightItinerary.FareRules[q].FareRestriction

                            });
                    }
                }
                //Segments
                if (BookingDetailsObject.Response.FlightItinerary.Segments.Count != null)
                {
                    for (int n = 0; n < BookingDetailsObject.Response.FlightItinerary.Segments.Count; n++)
                    {


                        objSegments.Rows.Add(new object[] { 
                                    BookingDetailsObject.Response.FlightItinerary.BookingId,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Baggage,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].CabinBaggage,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].TripIndicator,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].SegmentIndicator,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].AirlinePNR,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Duration,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].GroundTime,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Mile,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].StopOver,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].StopPoint,

                                     BookingDetailsObject.Response.FlightItinerary.Segments[n].StopPointArrivalTime,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].StopPointDepartureTime,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Craft,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Remark,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].IsETicketEligible,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Status,
                                    
                                    //Adding Airline
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Airline.AirlineCode,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Airline.AirlineName,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Airline.FlightNumber,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Airline.FareClass,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Airline.OperatingCarrier,
                                    //Adding Origin
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Origin.Airport.AirportCode,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Origin.Airport.AirportName,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Origin.Airport.Terminal,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Origin.Airport.CityCode,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Origin.Airport.CityName,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Origin.Airport.CountryCode,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Origin.Airport.CountryName,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Origin.DepTime,
                                     //Adding Destination
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Destination.Airport.AirportCode,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Destination.Airport.AirportName,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Destination.Airport.Terminal,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Destination.Airport.CityCode,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Destination.Airport.CityName,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Destination.Airport.CountryCode,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Destination.Airport.CountryName,
                                    BookingDetailsObject.Response.FlightItinerary.Segments[n].Destination.ArrTime

                                    });
                    }
                }


              





                DataSet ds = new DataSet();
                ds.Tables.Add(objResponse);
                ds.Tables.Add(objFlightItinerary);
                ds.Tables.Add(objFareBreakdown);
                ds.Tables.Add(objTaxBreakup);
                ds.Tables.Add(objChangeBU);
                ds.Tables.Add(objSegments);
                ds.Tables.Add(objFareRules);
                ds.Tables.Add(objPassenger);
                ds.Tables.Add(objChangeBU2);
                ds.Tables.Add(objTaxBreakup2);
               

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
