using WebApi.Models.HotelSearch;

namespace WebApi.Models.HotelDetail
{
    public class HotelDetailsRequest : System.ComponentModel.DataAnnotations.IValidatableObject
    {
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }

        public int NoOfRooms { get; set; }

        public List<TboPaxRoom> Rooms { get; set; } = new();

        public string GuestNationality { get; set; } = "IN";
        public IEnumerable<System.ComponentModel.DataAnnotations.ValidationResult> Validate(System.ComponentModel.DataAnnotations.ValidationContext context)
        {
            var search = new HotelSearchRequest
            {
                CityId = 1, CheckIn = CheckIn, CheckOut = CheckOut, NoOfRooms = NoOfRooms,
                GuestNationality = GuestNationality,
                Rooms = Rooms?.Select(r => r == null ? null! : new PaxRoomRequest
                { Adults = r.Adults, Children = r.Children, ChildrenAges = r.ChildrenAges }).ToList()!
            };
            foreach (var error in HotelSearchValidation.Errors(search))
                yield return new System.ComponentModel.DataAnnotations.ValidationResult(error);
        }
    }
    public class LocationSearchResultDto
    {
        public int CityId { get; set; }
        public string CityName { get; set; } = "";
        public string CountryName { get; set; } = "";
        public string CountryCode { get; set; } = "";
        public string DisplayText { get; set; } = "";
        public int HotelCount { get; set; }
    }
    public class LocationSearchRequest
    {
        public string SearchText { get; set; } = "";
        public string? CountryCode { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
