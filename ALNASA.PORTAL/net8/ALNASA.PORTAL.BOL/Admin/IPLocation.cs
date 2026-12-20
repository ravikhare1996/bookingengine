using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class IPLocation
    {
        //{"response":"OK","country_code":"IN","country_name":"India","region_name":"Karnataka","city_name":"Bengaluru","latitude":12.97623,
        //"longitude":77.60329,"credits_consumed":3}
        public string response { get; set; }
        public string ip_address { get; set; }
        public string country_code { get; set; }
        public string country_name { get; set; }
        public string region_name { get; set; }
        public string city_name { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string credits_consumed { get; set; }

        public bool Success { get; set; }
        public string ErrMessage { get; set; }
    }
}
