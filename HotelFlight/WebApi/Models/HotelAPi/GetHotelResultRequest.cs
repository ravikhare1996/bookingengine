using System;
using System.Collections.Generic;

namespace WebApi.Models.HotelAPi
{
    public class GetHotelResultRequest
    {
        public string CheckIn { get; set; }
        public string CheckOut { get; set; }
        public string HotelCodes { get; set; }
        public string GuestNationality { get; set; }
        public List<PaxRoom> PaxRooms { get; set; }
        public int ResponseTime { get; set; }
        public bool IsDetailedResponse { get; set; }
        public Filters Filters { get; set; }
        public string? TokenId { get; internal set; }
    }
    public class PaxRoom
    {
        public int Adults { get; set; }
        public int Children { get; set; }
        public List<int> ChildrenAges { get; set; }
    }
    public class Filters
    {
        public bool Refundable { get; set; }
        public int NoOfRooms { get; set; }
        public string MealType { get; set; }
        public string StarRating { get; set; }
    }
    
}
