namespace WebApi.Models.HotelAPi
{
    public class CountryApiResponse
    {
        public int Status { get; set; }
        public string Message { get; set; }
        public List<HotelCountryMaster> Data { get; set; }
    }
}
