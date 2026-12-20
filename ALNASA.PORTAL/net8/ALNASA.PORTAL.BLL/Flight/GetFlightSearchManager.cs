using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Configuration;


namespace ALNASA.PORTAL.BLL.Flight
{
    public class GetFlightSearchManager
    {
        public List<string> GetFlightFromCities(string term)
        {
            List<string> result = new List<string>();
            string connStr = ALNASA.PORTAL.Common.PortalConfiguration.GetConnectionString("DefaultConnection");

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
            return result;
        }
    }
}

    