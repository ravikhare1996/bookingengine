using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Text;
using System.Threading.Tasks;
//using System.Web.Script.Serialization;
using CommonTbo;
//using static CommonTbo.generaltbo;
using Newtonsoft.Json;
namespace FlightWeberviceTbo
{
    public class FlightBookingCancelTbo
    {
        generaltbo.ReturnMessageDataset objMsg;
        generaltbo.FlightReleasePNRRequestObject FlightReleasePNRRequestObject;
        generaltbo.FlightSendChangeRequestObject FlightSendChangeRequestObject;

       //public void TboAuthenticate()
       // {

       //     objAuth = new Authentication();
       //     if (Response.Cookies["TokenID"].Value == null || Response.Cookies["TokenID"].Value == "")
       //     {

       //         DataTable dt = objApiSetting.viewData(objApiSetting, "show", "");
       //         if (dt.Rows.Count > 0)
       //         {
       //             ClientId = dt.Rows[0][1].ToString();
       //             UserName = dt.Rows[0][2].ToString();
       //             Password = dt.Rows[0][3].ToString();
       //             EndUserIp = dt.Rows[0][4].ToString();
       //         }

       //         objMsg = objAuth.Login(ClientId, UserName, Password, EndUserIp);
       //         if (objMsg.StatusCode == 1)
       //         {
       //             for (int i = 0; i <= objMsg.Data.Rows.Count - 1; i++)
       //             {

       //                 Response.Cookies["MemberId"].Value = objMsg.Data.Rows[i]["MemberId"].ToString();
       //                 Response.Cookies["TokenID"].Value = objMsg.Data.Rows[i]["TokenID"].ToString();
       //                 Response.Cookies["AgencyId"].Value = objMsg.Data.Rows[i]["TokenID"].ToString();
       //                 Session["TokenID"] = objMsg.Data.Rows[i]["TokenID"].ToString();
       //                 Session["MemberId"] = objMsg.Data.Rows[i]["MemberId"].ToString();
       //                 Session["AgencyId"] = objMsg.Data.Rows[i]["AgencyId"].ToString();

       //             }

       //         }
       //     }
       //     else
       //     {
       //         setSessions();
       //     }



       // }
        public generaltbo.ReturnMessageDataset FlightReleasePnr(string TokenId, string BookingId, string Source)
        {
            string requestdata = "{" +
            "\"EndUserIp\": \"192.168.10.36\"," +
            "\"TokenId\":\"" + TokenId + "\"," +
            "\"BookingId\":\"" + BookingId + "\"," +
            "\"Source\": \"" + Source + "\"," +

            "}";

            //Live URL
           string output = common.GetResponse(requestdata, "https://booking.travelboutiqueonline.com/AirAPI_V10/AirService.svc/rest/ReleasePNRRequest");

            //Test URL
           //  string output = common.GetResponse(requestdata, "http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest/ReleasePNRRequest");



          
            FlightReleasePNRRequestObject = JsonConvert.DeserializeObject <generaltbo.FlightReleasePNRRequestObject>(output);
            objMsg = new generaltbo.ReturnMessageDataset();
            objMsg.StatusCode = FlightReleasePNRRequestObject.Response.ResponseStatus;
            if (objMsg.StatusCode == 1)
            {
                DataTable objResponse = new DataTable("Response");
                objResponse.Columns.Add("ResponseStatus");
                objResponse.Columns.Add("ErrorCode");
                objResponse.Columns.Add("ErrorMessage");
                objResponse.Columns.Add("TraceId");

                objResponse.Rows.Add(new object[] { FlightReleasePNRRequestObject.Response.ResponseStatus,
                  FlightReleasePNRRequestObject.Response.Error.ErrorCode,
                  FlightReleasePNRRequestObject.Response.Error.ErrorMessage,
                  FlightReleasePNRRequestObject.Response.TraceId,
                 
                  });

                DataSet ds = new DataSet();
                ds.Tables.Add(objResponse);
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

        public generaltbo.ReturnMessageDataset SendChangeRequest(string TokenId, string BookingId, string TicketId, string RequestType, string CancellationType, string remaks, DataTable dtsec)
        {

            string requestdata = "{" +
                                "\"BookingId\": \"" + BookingId + "\"," +
                                "\"RequestType\":\"" + RequestType + "\"," +
                                "\"CancellationType\": \"" + CancellationType + "\",";
            string requestdataloop2 = "";
            if (RequestType != "1")
            {
                requestdataloop2 += "\"Sectors\": " +
                       "[";
                #region "Sector Data"
                if (dtsec.Rows.Count > 0)
                {


                    for (int k = 0; k < dtsec.Rows.Count; k++)
                    {
                        requestdataloop2 += "{" +
                        "\"Origin\": \"" + dtsec.Rows[k]["Origin"].ToString() + "\"," +
                         "\"Destination\":\"" + dtsec.Rows[k]["Destination"].ToString() + "\"" +
                        "},";
                    }
                    requestdataloop2 = requestdataloop2.Substring(0, requestdataloop2.Length - 1);

                }
                requestdata += requestdataloop2 + "],";
                #endregion

                requestdata += "\"TicketId\" : " + "[" + TicketId + "], ";
            }
            requestdata += "\"Remarks\": \"" + remaks + "\"," +
            "\"EndUserIp\": \"192.168.11.23\", " +
            "\"TokenId\": \"" + TokenId + "\"" +
            "}";

            //Live URL
        //   string output = common.GetResponse(requestdata, "https://booking.travelboutiqueonline.com/AirAPI_V10/AirService.svc/rest/SendChangeRequest");

            //Test URL
             string output = common.GetResponse(requestdata, "http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest/SendChangeRequest");


            FlightSendChangeRequestObject = JsonConvert.DeserializeObject<generaltbo.FlightSendChangeRequestObject>(output);
            objMsg = new generaltbo.ReturnMessageDataset();
            objMsg.StatusCode = FlightSendChangeRequestObject.Response.ResponseStatus;
            if (objMsg.StatusCode == 1)
            {
                DataTable objResponse = new DataTable("Response");
                objResponse.Columns.Add("ResponseStatus");
                objResponse.Columns.Add("B2B2BStatus");
                objResponse.Columns.Add("TraceId");

                DataTable objTicketCRInfo = new DataTable("TicketCRInfo");
                objTicketCRInfo.Columns.Add("ResponseStatus");
                objTicketCRInfo.Columns.Add("B2B2BStatus");
                objTicketCRInfo.Columns.Add("TraceId");
                objTicketCRInfo.Columns.Add("ChangeRequestId");
                objTicketCRInfo.Columns.Add("TicketId");
                objTicketCRInfo.Columns.Add("Status");
                objTicketCRInfo.Columns.Add("Remarks");
                objTicketCRInfo.Columns.Add("ChangeRequestStatus");

                if (FlightSendChangeRequestObject.Response != null)
                {


                    objResponse.Rows.Add(new object[] { FlightSendChangeRequestObject.Response.ResponseStatus,
                        FlightSendChangeRequestObject.Response.B2B2BStatus,
                        FlightSendChangeRequestObject.Response.TraceId
                 
                        });

                }

                if (FlightSendChangeRequestObject.Response.TicketCRInfo != null)
                {

                    for (int q = 0; q < FlightSendChangeRequestObject.Response.TicketCRInfo.Count; q++)
                    {
                        objTicketCRInfo.Rows.Add(new object[] { 
                        FlightSendChangeRequestObject.Response.ResponseStatus,
                        FlightSendChangeRequestObject.Response.B2B2BStatus,
                        FlightSendChangeRequestObject.Response.TraceId,
                        FlightSendChangeRequestObject.Response.TicketCRInfo[q].ChangeRequestId,
                        FlightSendChangeRequestObject.Response.TicketCRInfo[q].TicketId,
                        FlightSendChangeRequestObject.Response.TicketCRInfo[q].Status,
                        FlightSendChangeRequestObject.Response.TicketCRInfo[q].Remarks,
                        FlightSendChangeRequestObject.Response.TicketCRInfo[q].ChangeRequestStatus
                        });

                    }
                }
                DataSet ds = new DataSet();
                ds.Tables.Add(objResponse);
                ds.Tables.Add(objTicketCRInfo);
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

        public generaltbo.ReturnMessageDataset GetChangeRequestStatus(string TokenId, string ChangeRequestId)
        {
            string requestdata = "{" +
            "\"ChangeRequestId\":\"" + ChangeRequestId + "\"," +
            "\"EndUserIp\": \"192.168.10.36\"," +
            "\"TokenId\":\"" + TokenId + "\"" +
            "}";

            //Live URL
           string output = common.GetResponse(requestdata, "https://booking.travelboutiqueonline.com/AirAPI_V10/AirService.svc/rest/GetChangeRequestStatus");

            //Test URL
         //    string output = common.GetResponse(requestdata, "http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest/GetChangeRequestStatus");



            generaltbo.GetFlightChangeRequestStatusObject GetFlightChangeRequestStatusObject;
            GetFlightChangeRequestStatusObject = JsonConvert.DeserializeObject<generaltbo.GetFlightChangeRequestStatusObject>(output);
            objMsg = new generaltbo.ReturnMessageDataset();
            objMsg.StatusCode = GetFlightChangeRequestStatusObject.Response.ResponseStatus;
            if (objMsg.StatusCode == 1)
            {
                DataTable FlightRefundResponse = new DataTable("FlightRefundResponse");
                FlightRefundResponse.Columns.Add("ResponseStatus");
                FlightRefundResponse.Columns.Add("TraceId");
                FlightRefundResponse.Columns.Add("ChangeRequestId");
                FlightRefundResponse.Columns.Add("RefundedAmount");
                FlightRefundResponse.Columns.Add("CancellationCharge");
                FlightRefundResponse.Columns.Add("ServiceTaxOnRAF");
                FlightRefundResponse.Columns.Add("ChangeRequestStatus");




                if (GetFlightChangeRequestStatusObject.Response != null)
                {

                    FlightRefundResponse.Rows.Add(new object[] { 
                                GetFlightChangeRequestStatusObject.Response.ResponseStatus,
                                GetFlightChangeRequestStatusObject.Response.TraceId,
                                GetFlightChangeRequestStatusObject.Response.ChangeRequestId,
                                GetFlightChangeRequestStatusObject.Response.RefundedAmount,
                                GetFlightChangeRequestStatusObject.Response.CancellationCharge,
                                GetFlightChangeRequestStatusObject.Response.ServiceTaxOnRAF,
                                GetFlightChangeRequestStatusObject.Response.ChangeRequestStatus
                             });

                    DataSet ds = new DataSet();
                    ds.Tables.Add(FlightRefundResponse);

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
