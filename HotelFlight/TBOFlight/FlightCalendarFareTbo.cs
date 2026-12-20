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
   public class FlightCalendarFareTbo
    {
       generaltbo.ReturnMessageDataset objMsg;
       generaltbo.GetCaledarFareObject GetCaledarFareObject;

       public generaltbo.ReturnMessageDataset FlightCalendarFare(string TokenId, string JournyType, DataTable dtseg)
        {
            string requestdata = "{" +
            "\"JourneyType\":  \"" + JournyType + "\"," +
            "\"EndUserIp\": \"192.168.10.36\"," +
            "\"TokenId\":\"" + TokenId + "\"," +
            "\"PreferredAirlines\": null," +
            "\"Segments\":[";
            string requestdataloop = "";
            for (int i = 0; i < dtseg.Rows.Count; i++)
            {
                requestdataloop += "{" +
                "\"Origin\":\"" + dtseg.Rows[i]["Origin"].ToString() + "\"," +
             "\"Destination\": \"" + dtseg.Rows[i]["Destination"].ToString() + "\"," +
             "\"FlightCabinClass\": \"" + dtseg.Rows[i]["FlightCabinClass"].ToString() + "\"," +
             "\"PreferredDepartureTime\":  \"" + dtseg.Rows[i]["PreferredDepartureTime"].ToString() + "\"," +
              "\"PreferredArrivalTime\": \"" + dtseg.Rows[i]["PreferredArrivalTime"].ToString() + "\"" +
                "},";
            }
            requestdataloop = requestdataloop.Substring(0, requestdataloop.Length - 1);
            requestdata += requestdataloop + "]" +
            
            "\"Sources\": null" +
            "}";
           //Live
            string output = common.GetResponse(requestdata, "https://tboapi.travelboutiqueonline.com/AirAPI_V10/AirService.svc/GetCalendarFare");

            //Test
           //  string output = common.GetResponse(requestdata, "http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest/GetCalendarFare");
            GetCaledarFareObject = JsonConvert.DeserializeObject<generaltbo.GetCaledarFareObject>(output);
            objMsg = new generaltbo.ReturnMessageDataset();
            objMsg.StatusCode = GetCaledarFareObject.Response.ResponseStatus;

            if (objMsg.StatusCode == 1)
            {
                DataTable objCaledarFareResponse = new DataTable("Response");
                objCaledarFareResponse.Columns.Add("ResponseStatus");
                objCaledarFareResponse.Columns.Add("ErrorCode");
                objCaledarFareResponse.Columns.Add("ErrorMessage");
                objCaledarFareResponse.Columns.Add("TraceId");
                objCaledarFareResponse.Columns.Add("Origin");
                objCaledarFareResponse.Columns.Add("Destination");

                objCaledarFareResponse.Rows.Add(new object[] { GetCaledarFareObject.Response.ResponseStatus,
                  GetCaledarFareObject.Response.Error.ErrorCode,
                  GetCaledarFareObject.Response.Error.ErrorMessage,
                  GetCaledarFareObject.Response.TraceId,
                  GetCaledarFareObject.Response.Origin,
                  GetCaledarFareObject.Response.Destination
                  });

                DataTable objCalendarFareSearchResults = new DataTable("CalendarFareSearchResults");
                objCalendarFareSearchResults.Columns.Add("AirlineCode");
                objCalendarFareSearchResults.Columns.Add("AirlineName");
                objCalendarFareSearchResults.Columns.Add("DepartureDate");
                objCalendarFareSearchResults.Columns.Add("IsLowestFareOfMonth");
                objCalendarFareSearchResults.Columns.Add("Fare");
                objCalendarFareSearchResults.Columns.Add("BaseFare");
                objCalendarFareSearchResults.Columns.Add("Tax");
                objCalendarFareSearchResults.Columns.Add("OtherCharges");
                objCalendarFareSearchResults.Columns.Add("FuelSurcharge");

                if (GetCaledarFareObject.Response.SearchResults.Count != null)
                {
                    for (int i = 0; i < GetCaledarFareObject.Response.SearchResults.Count; i++)
                    {
                        objCalendarFareSearchResults.Rows.Add(new object[] { 
                          GetCaledarFareObject.Response.SearchResults[i].AirlineCode,
                          GetCaledarFareObject.Response.SearchResults[i].AirlineName,
                          GetCaledarFareObject.Response.SearchResults[i].DepartureDate,
                          GetCaledarFareObject.Response.SearchResults[i].IsLowestFareOfMonth,
                          GetCaledarFareObject.Response.SearchResults[i].Fare,
                          GetCaledarFareObject.Response.SearchResults[i].BaseFare,
                          GetCaledarFareObject.Response.SearchResults[i].Tax,
                          GetCaledarFareObject.Response.SearchResults[i].OtherCharges,
                          GetCaledarFareObject.Response.SearchResults[i].FuelSurcharge
                  });
                    }
                }

                DataSet ds = new DataSet();
                ds.Tables.Add(objCaledarFareResponse);
                ds.Tables.Add(objCalendarFareSearchResults);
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

        public generaltbo.ReturnMessageDataset FlightCalendarFareUpdate(string TokenId,string JournyType, DataTable dtseg)
        {
            string requestdata = "{" +
            "\"JourneyType\":   \"" + JournyType + "\"," +
            "\"EndUserIp\": \"192.168.10.36\"," +
            "\"TokenId\":\"" + TokenId + "\"," +
            "\"PreferredAirlines\": null," +
            "\"Segments\":[";
            string requestdataloop = "";
            for (int i = 0; i < dtseg.Rows.Count; i++)
            {
                requestdataloop += "{" +
                "\"Origin\":\"" + dtseg.Rows[i]["Origin"].ToString() + "\"," +
             "\"Destination\": \"" + dtseg.Rows[i]["Destination"].ToString() + "\"," +
             "\"FlightCabinClass\": \"" + dtseg.Rows[i]["FlightCabinClass"].ToString() + "\"," +
             "\"PreferredDepartureTime\":  \"" + dtseg.Rows[i]["PreferredDepartureTime"].ToString() + "\"," +
              "\"PreferredArrivalTime\": \"" + dtseg.Rows[i]["PreferredArrivalTime"].ToString() + "\"" +
                "},";
            }
            requestdataloop = requestdataloop.Substring(0, requestdataloop.Length - 1);
            requestdata += requestdataloop + "]" +

            "\"Sources\": null" +
            "}";


            string output = common.GetResponse(requestdata, "http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest/UpdateCalendarFareOfDay");
            GetCaledarFareObject = JsonConvert.DeserializeObject<generaltbo.GetCaledarFareObject>(output);
            objMsg = new generaltbo.ReturnMessageDataset();
            objMsg.StatusCode = GetCaledarFareObject.Response.ResponseStatus;

            if (objMsg.StatusCode == 1)
            {
                DataTable objCaledarFareResponse = new DataTable("Response");
                objCaledarFareResponse.Columns.Add("ResponseStatus");
                objCaledarFareResponse.Columns.Add("ErrorCode");
                objCaledarFareResponse.Columns.Add("ErrorMessage");
                objCaledarFareResponse.Columns.Add("TraceId");
                objCaledarFareResponse.Columns.Add("Origin");
                objCaledarFareResponse.Columns.Add("Destination");

                objCaledarFareResponse.Rows.Add(new object[] { GetCaledarFareObject.Response.ResponseStatus,
                  GetCaledarFareObject.Response.Error.ErrorCode,
                  GetCaledarFareObject.Response.Error.ErrorMessage,
                  GetCaledarFareObject.Response.TraceId,
                  GetCaledarFareObject.Response.Origin,
                  GetCaledarFareObject.Response.Destination
                  });

                DataTable objCalendarFareSearchResults = new DataTable("CalendarFareSearchResults");
                objCalendarFareSearchResults.Columns.Add("AirlineCode");
                objCalendarFareSearchResults.Columns.Add("AirlineName");
                objCalendarFareSearchResults.Columns.Add("DepartureDate");
                objCalendarFareSearchResults.Columns.Add("IsLowestFareOfMonth");
                objCalendarFareSearchResults.Columns.Add("Fare");
                objCalendarFareSearchResults.Columns.Add("BaseFare");
                objCalendarFareSearchResults.Columns.Add("Tax");
                objCalendarFareSearchResults.Columns.Add("OtherCharges");
                objCalendarFareSearchResults.Columns.Add("FuelSurcharge");

                if (GetCaledarFareObject.Response.SearchResults.Count != null)
                {
                    for (int i = 0; i < GetCaledarFareObject.Response.SearchResults.Count; i++)
                    {
                        objCalendarFareSearchResults.Rows.Add(new object[] { 
                          GetCaledarFareObject.Response.SearchResults[i].AirlineCode,
                          GetCaledarFareObject.Response.SearchResults[i].AirlineName,
                          GetCaledarFareObject.Response.SearchResults[i].DepartureDate,
                          GetCaledarFareObject.Response.SearchResults[i].IsLowestFareOfMonth,
                          GetCaledarFareObject.Response.SearchResults[i].Fare,
                          GetCaledarFareObject.Response.SearchResults[i].BaseFare,
                          GetCaledarFareObject.Response.SearchResults[i].Tax,
                          GetCaledarFareObject.Response.SearchResults[i].OtherCharges,
                          GetCaledarFareObject.Response.SearchResults[i].FuelSurcharge
                  });
                    }
                }

                DataSet ds = new DataSet();
                ds.Tables.Add(objCaledarFareResponse);
                ds.Tables.Add(objCalendarFareSearchResults);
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
