using WebApi.Models.HotelAPi;

namespace WebApi.Models.Hotel
{
    public class PreBookValidationRequest
    {
        public string BookingCode { get; set; }
        public long HotelCode { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public int NoOfRooms { get; set; }
        public string GuestNationality { get; set; }
        public decimal ExpectedSellingPrice { get; set; }
        public string ExpectedCurrency { get; set; }
        public List<RoomPaxInfo> Rooms { get; set; }
    }

    public class RoomPaxInfo
    {
        public int Adults { get; set; }
        public int Children { get; set; }
        public List<int> ChildrenAges { get; set; }
    }
}
