namespace WebApi.Models.HotelSearch
{
    public class HotelSearchRequest : System.ComponentModel.DataAnnotations.IValidatableObject
    {
        public int CityId { get; set; }
        public Guid? SearchId { get; set; }
        public List<long> HotelCodes { get; set; } = new();
        public HotelSearchFilters Filters { get; set; } = new();

        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }

        public int NoOfRooms { get; set; }

        public string GuestNationality { get; set; } = "IN";

        public List<PaxRoomRequest> Rooms { get; set; } = new();

        // Optional filters
        public decimal? MinBudget { get; set; }
        public decimal? MaxBudget { get; set; }
        public int? MinStarRating { get; set; }
        public int? MaxStarRating { get; set; }

        public string SortBy { get; set; } = "Price"; // Price | Rating
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 100;

        public IEnumerable<System.ComponentModel.DataAnnotations.ValidationResult> Validate(
            System.ComponentModel.DataAnnotations.ValidationContext validationContext)
        {
            foreach (var error in HotelSearchValidation.Errors(this))
                yield return new System.ComponentModel.DataAnnotations.ValidationResult(error);
        }
    }

    public class PaxRoomRequest
    {
        public int Adults { get; set; }
        public int Children { get; set; }
        public List<int> ChildrenAges { get; set; } = new();
    }

}
