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
    public class FlightFareRuleTbo
    {
        generaltbo.ReturnMessageDataset objMsg;
        generaltbo.FareRulesObject FareRulesObject;

        public generaltbo.ReturnMessageDataset FlightFareRule(string TokenId, string TraceId, string ResultIndex)
        {
            string requestdata = "{" +
            "\"EndUserIp\": \"192.168.10.36\"," +
            "\"TokenId\":\"" + TokenId + "\"," +
            "\"TraceId\":\"" + TraceId + "\"," +
            "\"ResultIndex\":\"" + ResultIndex + "\"" +         
            "}";

            //LIVE URL
           string output = common.GetResponse(requestdata, "https://tboapi.travelboutiqueonline.com/AirAPI_V10/AirService.svc/rest/FareRule");

            //TEST URL
          //   string output = common.GetResponse(requestdata, "http://api.tektravels.com/BookingEngineService_Air/AirService.svc/rest/FareRule");
            FareRulesObject = JsonConvert.DeserializeObject<generaltbo.FareRulesObject>(output);
            objMsg = new generaltbo.ReturnMessageDataset();
            objMsg.StatusCode = FareRulesObject.Response.ResponseStatus;

            if (objMsg.StatusCode == 1)
            {
                DataTable objResponse = new DataTable("Response");
                objResponse.Columns.Add("ResponseStatus");
                objResponse.Columns.Add("ErrorCode");
                objResponse.Columns.Add("ErrorMessage");
                objResponse.Columns.Add("TraceId");
                objResponse.Columns.Add("Origin");
                objResponse.Columns.Add("Destination");

                objResponse.Rows.Add(new object[] { FareRulesObject.Response.ResponseStatus,
                  FareRulesObject.Response.Error.ErrorCode,
                  FareRulesObject.Response.Error.ErrorMessage,
                  FareRulesObject.Response.TraceId,
                  FareRulesObject.Response.Origin,
                  FareRulesObject.Response.Destination
                  });

                DataTable objFareRule = new DataTable("FareRule");
                objFareRule.Columns.Add("Airline");
                objFareRule.Columns.Add("Destination");
                objFareRule.Columns.Add("FareBasisCode");
                objFareRule.Columns.Add("FareRestriction");
                objFareRule.Columns.Add("FareRuleDetail");
                objFareRule.Columns.Add("Origin");

                if (FareRulesObject.Response.FareRules.Count != null)
                {
                    for (int i = 0; i < FareRulesObject.Response.FareRules.Count; i++)
                    {
                       
                        objFareRule.Rows.Add(new object[] { 
                          
                          FareRulesObject.Response.FareRules[i].Airline,
                          FareRulesObject.Response.FareRules[i].Destination,
                          FareRulesObject.Response.FareRules[i].FareBasisCode,
                          FareRulesObject.Response.FareRules[i].FareRestriction,
                          FareRulesObject.Response.FareRules[i].FareRuleDetail,
                          FareRulesObject.Response.FareRules[i].Origin
                  });
                    }
                }

                DataSet ds = new DataSet();
                ds.Tables.Add(objResponse);
                ds.Tables.Add(objFareRule);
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

