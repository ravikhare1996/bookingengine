//using System.Data.SqlClient;
//using System.Data;
//using WebApi.Models.HotelAPi;
//namespace WebApi.DAL.HotelAPi
//{
//    public class GetHotelDal
//    {
//        private readonly string _connectionString;
//        public GetHotelDal(IConfiguration configuration)
//        {
//            _connectionString = configuration.GetConnectionString("ConnStr");
//        }
//        public List<GetHotelSearchEntity> GetHotelFromCities(string term)
//        {
//            var result = new List<GetHotelSearchEntity>();
//            using (SqlConnection conn = new SqlConnection(_connectionString))
//            {
//                SqlCommand cmd = new SqlCommand("GetFlightFromCities", conn);
//                cmd.CommandType = CommandType.StoredProcedure;
//                cmd.Parameters.AddWithValue("@SearchTerm", term);
//                conn.Open();
//                SqlDataReader reader = cmd.ExecuteReader();
//                while (reader.Read())
//                {
//                    var entity = new GetHotelSearchEntity
//                    {
//                        CityName = reader["DisplayText"].ToString(),

//                    };
//                    result.Add(entity);
//                }
//            }

//            return result;
//        }
//    }
//}
