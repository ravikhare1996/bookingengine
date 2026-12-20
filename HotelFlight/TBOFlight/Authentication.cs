using Newtonsoft.Json;
using System;
using System.Text;
//using System.Web.Script.Serialization;
//using logging;
namespace CommonTbo
{
    public class Authentication
    {
        public async Task<generaltbo.AuthObject?> LoginAsync(
            HttpClient client,
            string clientId,
            string userName,
            string password,
            string endUserIp,
            string authenticateUrl,
            CancellationToken cancellationToken = default)
        {
            if (client == null || string.IsNullOrWhiteSpace(authenticateUrl))
                return null;

            var payload = new
            {
                ClientId = clientId,
                UserName = userName,
                Password = password,
                EndUserIp = endUserIp
            };

            try
            {
                using var content = new StringContent(
                    JsonConvert.SerializeObject(payload),
                    Encoding.UTF8,
                    "application/json");
                using var response = await client.PostAsync(authenticateUrl, content, cancellationToken);
                var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
                generaltbo.AuthObject? result;

                try
                {
                    result = JsonConvert.DeserializeObject<generaltbo.AuthObject>(responseJson)
                        ?? new generaltbo.AuthObject();
                }
                catch (JsonException ex)
                {
                    result = new generaltbo.AuthObject
                    {
                        TransportError = ex.Message
                    };
                }

                result.RawResponseJson = responseJson;
                result.HttpStatusCode = (int)response.StatusCode;
                return result;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return new generaltbo.AuthObject
                {
                    TimedOut = true,
                    HttpStatusCode = 504,
                    TransportError = "TBO authentication request timed out."
                };
            }
            catch (HttpRequestException ex)
            {
                return new generaltbo.AuthObject
                {
                    HttpStatusCode = 502,
                    TransportError = ex.Message
                };
            }
            catch (Exception ex)
            {
                return new generaltbo.AuthObject
                {
                    HttpStatusCode = 502,
                    TransportError = ex.Message
                };
            }
        }
        //public generaltbo.ReturnMessage Login(string ClientId, string UserName, string Password, string EndUserIp)
        //{
        //    string requestdata = "{" +
        //        "\"ClientId\": \"" + ClientId + "\"," +
        //        "\"UserName\": \"" + UserName + "\"," +
        //        "\"Password\": \"" + Password + "\"," +
        //        "\"EndUserIp\": \"" + EndUserIp + "\"" +
        //        "}";

        //    //Test Url
        // //  objAuth = GetResponse(requestdata, "http://api.tektravels.com/SharedServices/SharedData.svc/rest/Authenticate");
        //  //  //Live Url
        //     objAuth = GetResponse(requestdata, "https://api.travelboutiqueonline.com/SharedAPI/SharedData.svc/rest/Authenticate");
        //    objMsg = new generaltbo.ReturnMessage();
        //    objMsg.StatusCode = objAuth.Status;
        //    DataTable objData = new DataTable();
        //    objData.Columns.Add("TokenID");
        //    objData.Columns.Add("MemberId");
        //    objData.Columns.Add("AgencyId");
        //    objData.Columns.Add("LoginName");
        //    objData.Columns.Add("LoginDetails");
        //    objData.Rows.Add(new object[] { objAuth.TokenId, objAuth.Member.MemberId, objAuth.Member.AgencyId, objAuth.Member.LoginName, objAuth.Member.LoginDetails });
        //    //DataSet ds = new DataSet();
        //    //ds.Tables.Add(objData);
        //    objMsg.Data = objData;
        //    return objMsg;

        //}
        //private static generaltbo.AuthObject GetResponse(string requestData, string url)
        //{
        //    generaltbo.AuthObject responseXML = null;
        //    string responseXML1 = string.Empty;

        //    try
        //    {
        //        System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        //        byte[] data = Encoding.UTF8.GetBytes(requestData);
        //        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
        //        request.Method = "POST";

        //        request.ContentType = "application/json";
        //       // request.Headers.Add("Accept-Encoding", "gzip");
        //        Stream dataStream = request.GetRequestStream();
        //        dataStream.Write(data, 0, data.Length);
        //        dataStream.Close();
        //        WebResponse webResponse = request.GetResponse();

        //        var rsp = webResponse.GetResponseStream();
        //        Stream stream = webResponse.GetResponseStream();
        //        responseXML1 = new StreamReader(stream).ReadToEnd();
        //          responseXML = JsonConvert.DeserializeObject<generaltbo.AuthObject>(responseXML1);


        //        // var h= webResponse.Headers;

        //        if (rsp == null)
        //        {
        //            //throw exception
        //        }

        //        //using (StreamReader readStream = new StreamReader(new GZipStream(rsp, CompressionMode.Decompress)))
        //        //{
        //        //    try
        //        //    {
        //        //        string result = readStream.ReadToEnd().ToString();
        //        //        responseXML1 = result;

        //        //        responseXML = new JavaScriptSerializer().Deserialize<generaltbo.AuthObject>(responseXML1);

        //        //        // responseXML = new JavaScriptSerializer().Deserialize<generaltbo.AuthObject>(readStream.ReadToEnd());
        //        //    }
        //        //    catch (Exception webEx)
        //        //    {
        //        //      //  WebResponse response =WebException.;
        //        //     //   WebResponse response = webEx.Response;
        //        //        Stream stream1 = webResponse.GetResponseStream();
        //        //        String responseMessage1 = new StreamReader(stream1).ReadToEnd();
        //        //        responseXML = new JavaScriptSerializer().Deserialize<generaltbo.AuthObject>(responseMessage1);
        //        //    }
        //        //}

        //    }
        //    catch (WebException webEx)
        //   {
        //        //get the response stream
        //        WebResponse response = webEx.Response;
        //        Stream stream = response.GetResponseStream();
        //        String responseMessage = new StreamReader(stream).ReadToEnd();
        //        responseXML = JsonConvert.DeserializeObject<generaltbo.AuthObject>(responseMessage);

        //    }
        //    //logs objLogging = new logs();
        //   // objLogging.insertlog("1", url, requestData, responseXML1.ToString());
        //    return responseXML;
        //}

        //private static generaltbo.LogoutObject GetLogoutResponse(string requestData, string url)
        //{
        //    generaltbo.LogoutObject responseXML = null;
        //    try
        //    {
        //        byte[] data = Encoding.UTF8.GetBytes(requestData);
        //        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
        //        request.Method = "POST";

        //        request.ContentType = "application/json";
        //        request.Headers.Add("Accept-Encoding", "gzip");
        //        Stream dataStream = request.GetRequestStream();
        //        dataStream.Write(data, 0, data.Length);
        //        dataStream.Close();
        //        WebResponse webResponse = request.GetResponse();
        //        var rsp = webResponse.GetResponseStream();
        //        if (rsp == null)
        //        {
        //            //throw exception
        //        }
        //        using (StreamReader readStream = new StreamReader(new GZipStream(rsp, CompressionMode.Decompress)))
        //        {
        //            responseXML = JsonConvert.DeserializeObject<generaltbo.LogoutObject>(readStream.ReadToEnd());
        //        }

        //    }
        //    catch (WebException webEx)
        //    {
        //        //get the response stream
        //        WebResponse response = webEx.Response;
        //        Stream stream = response.GetResponseStream();
        //        String responseMessage = new StreamReader(stream).ReadToEnd();

        //    }
        //    //logs objLogging = new logs();
        //    //objLogging.insertlog("1", url, requestData, responseXML.ToString());
        //    return responseXML;
        //}
        //private static async Task<generaltbo.AuthObject> GetResponseAsync(string requestData, string url)
        //{
        //    try
        //    {
        //        // Create an instance of HttpClient
        //        using (var client = new HttpClient())
        //        {
        //            // Create the HTTP content with requestData and appropriate encoding
        //            var content = new StringContent(requestData, Encoding.UTF8, "application/json");

        //            // Send a POST request to the specified URL and wait for the response asynchronously
        //            var response = await client.PostAsync(url, content);

        //            // Ensure the response is successful (throws exception otherwise)
        //            response.EnsureSuccessStatusCode();

        //            // Read the response content as a string asynchronously
        //            var responseString = await response.Content.ReadAsStringAsync();

        //            // Deserialize the JSON response into AuthObject
        //            var authObject = JsonConvert.DeserializeObject<generaltbo.AuthObject>(responseString);

        //            return authObject;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception and return null or handle it appropriately
        //        Console.WriteLine($"Error in GetResponseAsync: {ex.Message}");
        //        return null;
        //    }
        //}
    }
}
