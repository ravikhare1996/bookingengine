using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using System.Web.Script.Serialization;
using CommonTbo;
using static CommonTbo.generaltbo.HotelSearchObject;
using Newtonsoft.Json;
using System.Data;
using TBOFlight;
using static CommonTbo.generaltbo;
using System.Data.SqlClient;
using TBOHotel;

namespace TBOHotel
{
    public class HotelSearchTBO
    {
        private static readonly HttpClient httpClient = new HttpClient();
        generaltbo.ReturnMessageDataset objMsg;
        generaltbo.HotelSearchObject HotelSearchObject;
        generaltbo.HotelResult HotelResult;


        private HotelResponse hotelResponse = new HotelResponse();
        private readonly HttpClient _httpClient;

        internal HotelResponse HotelResponse { get => hotelResponse; set => hotelResponse = value; }
        //ss
        //private string GetTocket(int apiSettingId)
        //{
        //    Authentication objAuth = new Authentication();
        //    string ClientId = string.Empty, UserName = string.Empty, Password = string.Empty, EndUserIp = string.Empty;
        //    string connectionString = "Data Source=103.120.179.213;Initial Catalog=RAVI123;Integrated Security=false;User ID=sa;Password=Khan^1w2123;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True";
        //    try
        //    {
        //        using (SqlConnection connection = new SqlConnection(connectionString))
        //        {
        //            connection.Open();
        //            string query = "SELECT ClientId, UserName, Password, EndUserIp " +
        //                           "FROM ApiCredentials " +
        //                           "WHERE ApiSettingId = @ApiSettingId AND Active = 1";
        //            using (SqlCommand command = new SqlCommand(query, connection))
        //            {
        //                command.Parameters.AddWithValue("@ApiSettingId", apiSettingId);
        //                using (SqlDataReader reader = command.ExecuteReader())
        //                {
        //                    if (reader.Read())
        //                    {
        //                        ClientId = reader["ClientId"].ToString();
        //                        UserName = reader["UserName"].ToString();
        //                        Password = reader["Password"].ToString();
        //                        EndUserIp = reader["EndUserIp"].ToString();
        //                    }
        //                    else
        //                    {
        //                        throw new Exception("No active credentials found for the specified API setting ID.");
        //                    }
        //                }
        //            }
        //        }
        //        return objAuth.Login(ClientId, UserName, Password, EndUserIp);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error fetching credentials from database: " + ex.Message);
        //    }
        //}


        //private string GetTocken(string apiSettingId)
        //{
        //    Authentication objAuth = new Authentication();
        //    string ClientId = "ApiIntegrationNew", 
        //        UserName = "SpaceKnight", 
        //        Password = "Spaceknight@123", 
        //        EndUserIp = "103.120.179.213";
        //    return objAuth.Login(ClientId, UserName, Password, EndUserIp);
        //}


        
    }
}
