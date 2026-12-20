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
    public class FlightMultiiSSRTbo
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

            if (IsLcc != "True" || IsLcc != "true")
            {


                if (objMsg.StatusCode == 1)
                {
                    DataTable objResponse = new DataTable("Response");
                    objResponse.Columns.Add("ResponseStatus");
                    objResponse.Columns.Add("ErrorCode");
                    objResponse.Columns.Add("ErrorMessage");
                    objResponse.Columns.Add("TraceId");




                    DataTable objMeal = new DataTable("Meal");
                    objMeal.Columns.Add("Code");
                    objMeal.Columns.Add("Description");

                    DataTable objSeatPreference = new DataTable("SeatPreference");
                    objSeatPreference.Columns.Add("Code");
                    objSeatPreference.Columns.Add("Description");

                    if (FlightSSRTrueObject.Response.Meal != null)
                    {
                        for (int j = 0; j < FlightSSRTrueObject.Response.Meal.Count; j++)
                        {
                            objMeal.Rows.Add(new object[] { FlightSSRTrueObject.Response.Meal[j].Code,
                              FlightSSRTrueObject.Response.Meal[j].Description
                              });
                        }


                    }
                    if (FlightSSRTrueObject.Response.SeatPreference != null)
                    {
                        for (int k = 0; k < FlightSSRTrueObject.Response.SeatPreference.Count; k++)
                        {
                            objSeatPreference.Rows.Add(new object[] { FlightSSRTrueObject.Response.SeatPreference[k].Code,
                              FlightSSRTrueObject.Response.SeatPreference[k].Description
                              });
                        }


                    }



                    if (FlightSSRTrueObject.Response != null)
                    {
                        objResponse.Rows.Add(new object[] { FlightSSRTrueObject.Response.ResponseStatus,
                      FlightSSRTrueObject.Response.Error.ErrorCode,
                      FlightSSRTrueObject.Response.Error.ErrorMessage,
                      FlightSSRTrueObject.Response.TraceId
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


                    DataTable objBaggage = new DataTable("Baggage");
                    objBaggage.Columns.Add("WayType");
                    objBaggage.Columns.Add("Code");
                    objBaggage.Columns.Add("Description");
                    objBaggage.Columns.Add("Weight");
                    objBaggage.Columns.Add("Currency");
                    objBaggage.Columns.Add("Price");
                    objBaggage.Columns.Add("Origin");
                    objBaggage.Columns.Add("Destination");


                    DataTable objMealDynamic = new DataTable("MealDynamic");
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



                    if (FlightSSRFalseObject.Response != null)
                    {
                        objResponse.Rows.Add(new object[] { FlightSSRFalseObject.Response.ResponseStatus,
                      FlightSSRFalseObject.Response.Error.ErrorCode,
                      FlightSSRFalseObject.Response.Error.ErrorMessage,
                      FlightSSRFalseObject.Response.TraceId,
                      });
                    }


                    if (FlightSSRFalseObject.Response.Baggage.Count != 0)
                    {

                        for (int n = 0; n < FlightSSRFalseObject.Response.Baggage.Count; n++)
                        {
                            for (int p = 0; p < FlightSSRFalseObject.Response.Baggage[n].Count; p++)
                            {



                                objBaggage.Rows.Add(new object[] {
                                
                                FlightSSRFalseObject.Response.Baggage[n][p].WayType,
                              FlightSSRFalseObject.Response.Baggage[n][p].Code,
                               FlightSSRFalseObject.Response.Baggage[n][p].Description,
                                FlightSSRFalseObject.Response.Baggage[n][p].Weight,
                                 FlightSSRFalseObject.Response.Baggage[n][p].Currency,
                                  FlightSSRFalseObject.Response.Baggage[n][p].Price,
                                   FlightSSRFalseObject.Response.Baggage[n][p].Origin,
                                   FlightSSRFalseObject.Response.Baggage[n][p].Destination
                              });

                            }


                        }
                    }


                    if (FlightSSRFalseObject.Response.MealDynamic != null)
                    {
                        for (int n = 0; n < FlightSSRFalseObject.Response.MealDynamic.Count; n++)
                        {
                            for (int p = 0; p < FlightSSRFalseObject.Response.MealDynamic[n].Count; p++)
                            {

                                objMealDynamic.Rows.Add(new object[] { FlightSSRFalseObject.Response.MealDynamic[n][p].WayType,
                              FlightSSRFalseObject.Response.MealDynamic[n][p].Code,
                               FlightSSRFalseObject.Response.MealDynamic[n][p].Description,
                                FlightSSRFalseObject.Response.MealDynamic[n][p].AirlineDescription,
                                FlightSSRFalseObject.Response.MealDynamic[n][p].Quantity,
                                 FlightSSRFalseObject.Response.MealDynamic[n][p].Currency,
                                  FlightSSRFalseObject.Response.MealDynamic[n][p].Price,
                                   FlightSSRFalseObject.Response.MealDynamic[n][p].Origin,
                                   FlightSSRFalseObject.Response.MealDynamic[n][p].Destination
                              });
                            }
                        }


                    }

                    if (FlightSSRFalseObject.Response.SeatDynamic != null)
                    {
                        for (int i = 0; i < FlightSSRFalseObject.Response.SeatDynamic.Count; i++)
                        {
                            for (int j = 0; j < FlightSSRFalseObject.Response.SeatDynamic[i].SegmentSeat.Count; j++)
                            {
                                for (int k = 0; k < FlightSSRFalseObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats.Count; k++)
                                {
                                    for (int m = 0; m < FlightSSRFalseObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats.Count; m++)
                                    {
                                        objSeatDynamic.Rows.Add(new object[] { FlightSSRTrueObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].AirlineCode,
                                                                        FlightSSRFalseObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].FlightNumber,
                                                                        FlightSSRFalseObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].CraftType,
                                                                        FlightSSRFalseObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].Origin,
                                                                        FlightSSRFalseObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].Destination,
                                                                        FlightSSRFalseObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].AvailablityType,
                                                                        FlightSSRFalseObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].Description,
                                                                        FlightSSRFalseObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].Code,
                                                                        FlightSSRFalseObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].RowNo,
                                                                        FlightSSRFalseObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].SeatNo,
                                                                        FlightSSRFalseObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].SeatType,
                                                                        FlightSSRFalseObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].SeatWayType,
                                                                         FlightSSRFalseObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].Compartment,
                                                                        FlightSSRFalseObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].Deck,
                                                                        FlightSSRFalseObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].Currency,
                                                                        FlightSSRFalseObject.Response.SeatDynamic[i].SegmentSeat[j].RowSeats[k].Seats[m].Price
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
        }



    }
}
