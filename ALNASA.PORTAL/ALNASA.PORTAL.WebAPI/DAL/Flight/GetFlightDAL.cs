using ALNASA.PORTAL.WebAPI.Models.Flight;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
namespace ALNASA.PORTAL.WebAPI.DAL.Flight
{
    public class GetFlightDAL
    {
        private readonly string _connectionString;
        public GetFlightDAL(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConnStr");
        }
        public List<GetFlightSearchEntity> GetFlightFromCities(string term)
        {
            var result = new List<GetFlightSearchEntity>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("GetFlightFromCities", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SearchTerm", term);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var entity = new GetFlightSearchEntity
                    {
                        FlightFrom = reader["DisplayText"].ToString(),
                        //FlightTo = reader["FlightTo"].ToString(),
                        //DepartureFrom = Convert.ToDateTime(reader["DepartureFrom"]),
                        //ReturnDate = reader["ReturnDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["ReturnDate"]),
                        //TotalInfants = Convert.ToInt32(reader["TotalInfants"]),
                        //TotalChildren = Convert.ToInt32(reader["TotalChildren"]),
                        //TotalAdults = Convert.ToInt32(reader["TotalAdults"]),
                        //Class = reader["Class"].ToString(),
                        //FlightType = reader["FlightType"].ToString()
                    };

                    result.Add(entity);
                }
            }

            return result;
        }
        public List<GetFlightSearchEntity> GetFlightToCities(string term)
        {
            var result = new List<GetFlightSearchEntity>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("GetFlightFromCities", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SearchTerm", term);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var entity = new GetFlightSearchEntity
                    {
                        //FlightFrom = reader["CityName"].ToString(),
                        FlightTo = reader["DisplayText"].ToString(),
                        //DepartureFrom = Convert.ToDateTime(reader["DepartureFrom"]),
                        //ReturnDate = reader["ReturnDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["ReturnDate"]),
                        //TotalInfants = Convert.ToInt32(reader["TotalInfants"]),
                        //TotalChildren = Convert.ToInt32(reader["TotalChildren"]),
                        //TotalAdults = Convert.ToInt32(reader["TotalAdults"]),
                        //Class = reader["Class"].ToString(),
                        //FlightType = reader["FlightType"].ToString()
                    };

                    result.Add(entity);
                }
            }

            return result;
        }
    }
}
