using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace HotelObject
{
    public class SearchRequest
    {
        public string? CheckIn { get; set; }
        public string? CheckOut { get; set; }
        public string? HotelCodes { get; set; }
        public string? GuestNationality { get; set; }
        public List<PaxRoom>? PaxRooms { get; set; }
        public double? ResponseTime { get; set; }
        public bool? IsDetailedResponse { get; set; }
        public Filters? Filters { get; set; }
    }
    public class PaxRoom
    {
        public int Adults { get; set; }
        public int Children { get; set; }
        public List<int>? ChildrenAges { get; set; }
    }
    public class Filters
    {
        public bool Refundable { get; set; }
        public int NoOfRooms { get; set; }
        public int MealType { get; set; }
        public int OrderBy { get; set; }
        public int StarRating { get; set; }
        public string? HotelName { get; set; }
    }
}

