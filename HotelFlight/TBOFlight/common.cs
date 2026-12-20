using System;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Text;
//using System.Web.Script.Serialization;
//using logging;
namespace CommonTbo
{
    public class common
    {
        //public static string GetResponse(string requestData, string url)
        //{
        //    string responseXML = string.Empty;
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
        //            responseXML = readStream.ReadToEnd().ToString();
        //        }

        //    }
        //    catch (WebException webEx)
        //    {
        //        //get the response stream
        //        WebResponse response = webEx.Response;
        //        Stream stream = response.GetResponseStream();
        //        String responseMessage = new StreamReader(stream).ReadToEnd();

        //    }
        //    logs objLogging = new logs();
        //    objLogging.insertlog("1", url, requestData, responseXML);
        //    return responseXML;
        //}





        public static string GetResponse(string requestData, string url)
        {
            string responseXML = string.Empty;
            try
            {
                System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                byte[] data = Encoding.UTF8.GetBytes(requestData);
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";

                using (Stream dataStream = request.GetRequestStream())
                {
                    dataStream.Write(data, 0, data.Length);
                }

                using (WebResponse webResponse = request.GetResponse())
                {
                    using (Stream responseStream = webResponse.GetResponseStream())
                    {
                        responseXML = new StreamReader(responseStream).ReadToEnd();
                    }
                }
            }
            catch (WebException webEx)
            {
                using (Stream responseStream = webEx.Response?.GetResponseStream())
                {
                    if (responseStream != null)
                    {
                        responseXML = new StreamReader(responseStream).ReadToEnd();
                    }
                }
            }
            return responseXML;
        }

    }
}
