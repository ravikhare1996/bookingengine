using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WebApi.Models.HotelAPi;
namespace WebApi.Controllers.HotelAPi
{
    [ApiController]
    [Route("api/[controller]")]
    public class CountryController : Controller
    {
        private readonly IConfiguration _configuration;
        public CountryController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        // GET: api/Country
        [HttpGet]
        public IActionResult GetAllCountries()
        {
            List<HotelCountryMaster> countries = new List<HotelCountryMaster>();

            string connectionString = _configuration.GetConnectionString("ConnStr");
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT Id, CountryCode, CountryName FROM HotelCountryMaster ORDER BY CountryName", con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    countries.Add(new HotelCountryMaster
                    {
                        Id = (int)rdr["Id"],
                        CountryCode = rdr["CountryCode"].ToString(),
                        CountryName = rdr["CountryName"].ToString()
                    });
                }
            }

            return Ok(new
            {
                Status = 200,
                Message = "Country list fetched successfully",
                Data = countries
            });
        }

        // GET: api/Country/search-country?term=...
        [HttpGet("search-country")]
        public IActionResult SearchCountryQuery([FromQuery] string? term)
        {
            var searchText = (term ?? string.Empty).Trim();
            List<HotelCountryMaster> countries = new List<HotelCountryMaster>();
            string connectionString = _configuration.GetConnectionString("ConnStr");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(@"
            SELECT Id, CountryCode, CountryName 
            FROM HotelCountryMaster 
            WHERE (@Search = '' OR CountryName LIKE '%' + @Search + '%' OR CountryCode LIKE '%' + @Search + '%')
            ORDER BY CountryName", con);

                cmd.Parameters.AddWithValue("@Search", searchText);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    countries.Add(new HotelCountryMaster
                    {
                        Id = (int)rdr["Id"],
                        CountryCode = rdr["CountryCode"].ToString(),
                        CountryName = rdr["CountryName"].ToString()
                    });
                }
            }

            return Ok(countries);
        }

        // GET: api/Country/{code}
        [HttpGet("search/{searchText}")]
        public IActionResult SearchCountry(string searchText)
        {
            List<HotelCountryMaster> countries = new List<HotelCountryMaster>();
            string connectionString = _configuration.GetConnectionString("ConnStr");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(@"
            SELECT Id, CountryCode, CountryName 
            FROM HotelCountryMaster 
            WHERE CountryName LIKE '%' + @Search + '%' 
               OR CountryCode LIKE '%' + @Search + '%'
            ORDER BY CountryName", con);

                cmd.Parameters.AddWithValue("@Search", searchText);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    countries.Add(new HotelCountryMaster
                    {
                        Id = (int)rdr["Id"],
                        CountryCode = rdr["CountryCode"].ToString(),
                        CountryName = rdr["CountryName"].ToString()
                    });
                }
            }

            if (countries.Count == 0)
                return NotFound(new { Status = 404, Message = "No matching countries found" });

            return Ok(new
            {
                Status = 200,
                Message = "Countries fetched successfully",
                Data = countries
            });
        }


    }
}
