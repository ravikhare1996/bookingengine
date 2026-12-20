using ALNASA.PORTAL.BOL.Flight;
using ALNASA.PORTAL.DAL.Flight;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
namespace ALNASA.PORTAL.BLL.Flight
{
    public class FlightSearchManager
    {
        public List<string> GetFlightFromCities(string term)
        {
            List<string> result = new List<string>();
            try
            {
                string connStr = ALNASA.PORTAL.Common.PortalConfiguration.GetConnectionString("ConnStr");
                using (SqlConnection con = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("usp_GetFlightFromCities", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SearchTerm", term);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(reader["CityName"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                
                result = new List<string> { "Error: " + ex.Message };
            }
            return result;
        }

        public List<FlightResult> SearchFlights(FlightSearchRequest request)
        {
            List<FlightResult> result = new List<FlightResult>();
            string connStr = ALNASA.PORTAL.Common.PortalConfiguration.GetConnectionString("ConnStr");
            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("usp_GetFlights", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@From", request.FlightFrom);
                cmd.Parameters.AddWithValue("@To", request.FlightTo);
                cmd.Parameters.AddWithValue("@DepartureDate", request.DepartureFrom);
                cmd.Parameters.AddWithValue("@FlightClass", request.Class);
                cmd.Parameters.AddWithValue("@FlightType", request.FlightType);
                cmd.Parameters.AddWithValue("@TotalSeats", request.TotalAdults + request.TotalChildren + request.TotalInfants);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new FlightResult
                        {
                           // FlightName = reader["FlightName"].ToString(),
                           // FlightNumber = reader["FlightNumber"].ToString(),
                           // From = reader["From"].ToString(),
                           // To = reader["To"].ToString(),
                            //Departure = Convert.ToDateTime(reader["DepartureDate"]),
                           // Arrival = Convert.ToDateTime(reader["ArrivalDate"]),
                           // Price = Convert.ToDecimal(reader["Price"]),
                           // Class = reader["Class"].ToString()
                        });
                    }
                }
            }

            return result;
        }
    }
}
