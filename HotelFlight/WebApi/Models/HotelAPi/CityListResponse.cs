using System.Collections.Generic;
using TboApiIntegration.Models;
namespace WebApi.Models.HotelAPi
{
    //public class City
    //{
    //    public string Code { get; set; } = string.Empty;
    //    public string Name { get; set; } = string.Empty;
    //}

    //public class Status
    //{
    //    public int Code { get; set; }
    //    public string Description { get; set; } = string.Empty;
    //}
    public class CityItem
    {
        public int Code { get; set; } = 0;
        public string Name { get; set; } = string.Empty;
        public string CountryCode { get; set; }
        
    }

    public class CityListResponse
    {
        public Status Status { get; set; } = new Status();
        public List<CityItem> CityList { get; set; } = new List<CityItem>();
    }

}