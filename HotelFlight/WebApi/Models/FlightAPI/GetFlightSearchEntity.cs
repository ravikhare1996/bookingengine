using System.ComponentModel.DataAnnotations;

namespace WebApi.Models.FlightAPI
{
    public class GetFlightSearchEntity
    {
        [Display(Name = "FlightFrom")]
        [UIHint("String")]
        [Required(ErrorMessageResourceName = "FieldRequired")]
        [MaxLength(50)]
        public string? FlightFrom { get; set; }

        [Display(Name = "FlightTo")]
        [UIHint("String")]
        [Required(ErrorMessageResourceName = "FieldRequired")]
        [MaxLength(50)]


        public string? CityCode { get; set; }
        public string? FlightTo { get; set; }

        [Display(Name = "DepartureFrom")]
        [UIHint("Date")]
        [Required(ErrorMessageResourceName = "FieldRequired")]
        public DateTime DepartureFrom { get; set; }

        [Display(Name = "ReturnDate")]
        [UIHint("Date")]
        public DateTime? ReturnDate { get; set; }

        [Display(Name = "TotalInfants")]
        [UIHint("Number")]
        public int TotalInfants { get; set; }

        [Display(Name = "Toren")]
        [UIHint("Number")]
        public int TotalChildren { get; set; }

        [Display(Name = "TotalAdults")]
        [UIHint("Number")]
        [Required(ErrorMessageResourceName = "FieldRequired")]
        public int TotalAdults { get; set; }

        [Display(Name = "Class")]
        [UIHint("String")]
        [Required(ErrorMessageResourceName = "FieldRequired")]
        [MaxLength(50)]
        public string? Class { get; set; }

        [Display(Name = "FlightType")]
        [UIHint("String")]
        [Required(ErrorMessageResourceName = "FieldRequired")]
        [MaxLength(50)]
        public string? FlightType { get; set; }

        [Display(Name = "City_Name")]
        [UIHint("String")]
        [Required(ErrorMessageResourceName = "FieldRequired")]
        [MaxLength(50)]
        public string? City_Name { get; set; }

        public string? CountryCode { get; set; }
        public string? CountryName { get; set; }

        public string? City_Code { get; set; }
        public string? CityName { get; set; }


    }

    public class FlightStops{

        public string? onestop;
        public string?  nonstop;
        public string? onePlusStop;

    }
    
}
