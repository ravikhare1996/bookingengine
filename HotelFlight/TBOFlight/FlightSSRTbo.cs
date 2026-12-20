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
    public class FlightSSRTbo
    {
        generaltbo.ReturnMessageDataset objMsg;
        generaltbo.FlightSSRTrueObject FlightSSRTrueObject;
        generaltbo.FlightSSRFalseObject FlightSSRFalseObject;

        public generaltbo.ReturnMessageDataset FlightSSRRule(string TokenId, string TraceId, string ResultIndex, string IsLcc)
        {

            string requestdata = "{" +
            "\"EndUserIp\": \"192.168.10.36\"," +
            "\"TokenId\":\"" + TokenId + "\"," +
            "\"TraceId\":\"" + TraceId + "\"," +
            "\"ResultIndex\":\"" + ResultIndex + "\"" +
            "}";

            //Live
        string output = common.GetResponse(requestdata, "https://tboapi.travelboutiqueonline.com/AirAPI_V10/AirService.svc/rest/SSR");

            //Test
        //     string output = common.GetResponse(requestdata, "http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest/SSR");
            FlightSSRTrueObject = JsonConvert.DeserializeObject<generaltbo.FlightSSRTrueObject>(output);
            objMsg = new generaltbo.ReturnMessageDataset();
            objMsg.StatusCode = FlightSSRTrueObject.Response.ResponseStatus;

            if (IsLcc == "True" || IsLcc == "true")
            {


                if (objMsg.StatusCode == 1)
                {
                    DataTable objResponse = new DataTable("Response");
                    objResponse.Columns.Add("ResponseStatus");
                    objResponse.Columns.Add("ErrorCode");
                    objResponse.Columns.Add("ErrorMessage");
                    objResponse.Columns.Add("TraceId");

                    DataTable objBaggage = new DataTable("Baggage");
                    objBaggage.Columns.Add("ResultIndex");
                    objBaggage.Columns.Add("WayType");
                    objBaggage.Columns.Add("Code");
                    objBaggage.Columns.Add("Description");
                    objBaggage.Columns.Add("Weight");
                    objBaggage.Columns.Add("Currency");
                    objBaggage.Columns.Add("Price");
                    objBaggage.Columns.Add("Origin");
                    objBaggage.Columns.Add("Destination");


                    DataTable objMealDynamic = new DataTable("MealDynamic");
                    objMealDynamic.Columns.Add("ResultIndex");
                    objMealDynamic.Columns.Add("WayType");
                    objMealDynamic.Columns.Add("Code");
                    objMealDynamic.Columns.Add("Description");
                    objMealDynamic.Columns.Add("AirlineDescription");
                    objMealDynamic.Columns.Add("Quantity");
                    objMealDynamic.Columns.Add("Currency");
                    objMealDynamic.Columns.Add("Price");
                    objMealDynamic.Columns.Add("Origin");
                    objMealDynamic.Columns.Add("Destination");

                    DataTable objSeatDynamic = new DataTable("SeatDynamic");
                    objSeatDynamic.Columns.Add("AirlineCode");
                    objSeatDynamic.Columns.Add("FlightNumber");
                    objSeatDynamic.Columns.Add("CraftType");
                    objSeatDynamic.Columns.Add("Origin");
                    objSeatDynamic.Columns.Add("Destination");
                    objSeatDynamic.Columns.Add("AvailablityType");
                    objSeatDynamic.Columns.Add("Description");
                    objSeatDynamic.Columns.Add("Code");
                    objSeatDynamic.Columns.Add("RowNo");
                    objSeatDynamic.Columns.Add("SeatNo");
                    objSeatDynamic.Columns.Add("SeatType");
                    objSeatDynamic.Columns.Add("SeatWayType");
                    objSeatDynamic.Columns.Add("Compartment");
                    objSeatDynamic.Columns.Add("Deck");
                    objSeatDynamic.Columns.Add("Currency");
                    objSeatDynamic.Columns.Add("Price");



                    //DataTable objSSRTrueResponse = new DataTable("SSRTrueResponse");
                    //objSSRTrueResponse.Columns.Add("AirlineCode");
                    //objSSRTrueResponse.Columns.Add("FlightNumber");
                    //objSSRTrueResponse.Columns.Add("CraftType");
                    //objSSRTrueResponse.Columns.Add("Origin");
                    //objSSRTrueResponse.Columns.Add("Destination");
                    //objSSRTrueResponse.Columns.Add("AvailablityType");
                    //objSSRTrueResponse.Columns.Add("Description");
                    //objSSRTrueResponse.Columns.Add("Code");
                    //objSSRTrueResponse.Columns.Add("RowNo");
                    //objSSRTrueResponse.Columns.Add("SeatNo");
                    //objSSRTrueResponse.Columns.Add("SeatType");
                    //objSSRTrueResponse.Columns.Add("SeatWayType");
                    //objSSRTrueResponse.Columns.Add("Compartment");
                    //objSSRTrueResponse.Columns.Add("Deck");
                    //objSSRTrueResponse.Columns.Add("Currency");
                    //objSSRTrueResponse.Columns.Add("Price");


                    if (FlightSSRTrueObject.Response != null)
                    {
                        objResponse.Rows.Add(new object[] { FlightSSRTrueObject.Response.ResponseStatus,
                      FlightSSRTrueObject.Response.Error.ErrorCode,
                      FlightSSRTrueObject.Response.Error.ErrorMessage,
                      FlightSSRTrueObject.Response.TraceId,
                      });
                    }

                    if (FlightSSRTrueObject.Response.Baggage != null)
                    {

                        if (FlightSSRTrueObject.Response.Baggage.Count != 0)
                        {

                            for (int n = 0; n < FlightSSRTrueObject.Response.Baggage.Count; n++)
                            {
                                for (int p = 0; p < FlightSSRTrueObject.Response.Baggage[n].Count; p++)
                                {



                                    objBaggage.Rows.Add(new object[] {
                                 "",
                                FlightSSRTrueObject.Response.Baggage[n][p].WayType,
                              FlightSSRTrueObject.Response.Baggage[n][p].Code,
                               FlightSSRTrueObject.Response.Baggage[n][p].Description,
                                FlightSSRTrueObject.Response.Baggage[n][p].Weight,
                                 FlightSSRTrueObject.Response.Baggage[n][p].Currency,
                                  FlightSSRTrueObject.Response.Baggage[n][p].Price,
                                   FlightSSRTrueObject.Response.Baggage[n][p].Origin,
                                   FlightSSRTrueObject.Response.Baggage[n][p].Destination
                              });

                                }


                            }
                        }
                    }


                    if (FlightSSRTrueObject.Response.MealDynamic != null)
                    {
                        for (int n = 0; n < FlightSSRTrueObject.Response.MealDynamic.Count; n++)
                        {
                            for (int p = 0; p < FlightSSRTrueObject.Response.MealDynamic[n].Count; p++)
                            {

                                objMealDynamic.Rows.Add(new object[] {  
                                    "",
                                    FlightSSRTrueObject.Response.MealDynamic[n][p].WayType,
                                    FlightSSRTrueObject.Response.MealDynamic[n][p].Code,
                                    FlightSSRTrueObject.Response.MealDynamic[n][p].Description,
                                    FlightSSRTrueObject.Response.MealDynamic[n][p].AirlineDescription,
                                    FlightSSRTrueObject.Response.MealDynamic[n][p].Quantity,
                                    FlightSSRTrueObject.Response.MealDynamic[n][p].Currency,
                                    FlightSSRTrueObject.Response.MealDynamic[n][p].Price,
                                    FlightSSRTrueObject.Response.MealDynamic[n][p].Origin,
                                    FlightSSRTrueObject.Response.MealDynamic[n][p].Destination
                              });
                            }
                        }


                    }

                    if (FlightSSRTrueObject.Response.SeatDynamic != null)
                    {
                        for (int i = 0; i < FlightSSRTrueObject.Response.SeatDynamic.Count; i++)
                        {
                            for (int j = 0; j < FlightSSRTrueObject.Response.SeatDynamic[i].SegmentSeat.Count; j++)
                            {
                                for (int k = 0; k < FlightSSRTrueObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats.Count; k++)
                                {
                                    for (int m = 0; m < FlightSSRTrueObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats.Count; m++)
                                    {
                                        objSeatDynamic.Rows.Add(new object[] { FlightSSRTrueObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].AirlineCode,
                                                                        FlightSSRTrueObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].FlightNumber,
                                                                        FlightSSRTrueObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].CraftType,
                                                                        FlightSSRTrueObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].Origin,
                                                                        FlightSSRTrueObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].Destination,
                                                                        FlightSSRTrueObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].AvailablityType,
                                                                        FlightSSRTrueObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].Description,
                                                                        FlightSSRTrueObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].Code,
                                                                        FlightSSRTrueObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].RowNo,
                                                                        FlightSSRTrueObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].SeatNo,
                                                                        FlightSSRTrueObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].SeatType,
                                                                        FlightSSRTrueObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].SeatWayType,
                                                                         FlightSSRTrueObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].Compartment,
                                                                        FlightSSRTrueObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].Deck,
                                                                        FlightSSRTrueObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].Currency,
                                                                        FlightSSRTrueObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].Price
                                                                    });
                                    }
                                }
                            }
                        }
                    }



                    DataSet ds = new DataSet();
                    ds.Tables.Add(objResponse);
                    ds.Tables.Add(objBaggage);
                    ds.Tables.Add(objMealDynamic);
                    ds.Tables.Add(objSeatDynamic);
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
                FlightSSRFalseObject = JsonConvert.DeserializeObject<generaltbo.FlightSSRFalseObject>(output);
                objMsg = new generaltbo.ReturnMessageDataset();
                objMsg.StatusCode = FlightSSRFalseObject.Response.ResponseStatus;
                if (objMsg.StatusCode == 1)
                {
                    DataTable objResponse = new DataTable("Response");
                    objResponse.Columns.Add("ResponseStatus");
                    objResponse.Columns.Add("ErrorCode");
                    objResponse.Columns.Add("ErrorMessage");
                    objResponse.Columns.Add("TraceId");


                    DataTable objMeal = new DataTable("Meal");
                    objMeal.Columns.Add("ResultIndex");
                    objMeal.Columns.Add("Code");
                    objMeal.Columns.Add("Description");

                    DataTable objSeatPreference = new DataTable("SeatPreference");
                    objSeatPreference.Columns.Add("ResultIndex");
                    objSeatPreference.Columns.Add("Code");
                    objSeatPreference.Columns.Add("Description");

                    if (FlightSSRFalseObject.Response.Meal != null)
                    {
                        for (int j = 0; j < FlightSSRFalseObject.Response.Meal.Count; j++)
                        {
                            objMeal.Rows.Add(new object[] { 
                                 FlightSSRFalseObject.Response.Meal[j].ResultIndex,
                                FlightSSRFalseObject.Response.Meal[j].Code,
                              FlightSSRFalseObject.Response.Meal[j].Description
                              });
                        }


                    }
                    if (FlightSSRFalseObject.Response.SeatPreference != null)
                    {
                        for (int k = 0; k < FlightSSRFalseObject.Response.SeatPreference.Count; k++)
                        {
                            objSeatPreference.Rows.Add(new object[] { 
                                 FlightSSRFalseObject.Response.SeatPreference[k].ResultIndex,
                                FlightSSRFalseObject.Response.SeatPreference[k].Code,
                              FlightSSRFalseObject.Response.SeatPreference[k].Description
                              });
                        }


                    }



                    if (FlightSSRFalseObject.Response != null)
                    {
                        objResponse.Rows.Add(new object[] { FlightSSRFalseObject.Response.ResponseStatus,
                      FlightSSRFalseObject.Response.Error.ErrorCode,
                      FlightSSRFalseObject.Response.Error.ErrorMessage,
                      FlightSSRFalseObject.Response.TraceId
                      });
                    }










                    DataSet ds = new DataSet();
                    ds.Tables.Add(objResponse);
                    ds.Tables.Add(objMeal);
                    ds.Tables.Add(objSeatPreference);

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
}
