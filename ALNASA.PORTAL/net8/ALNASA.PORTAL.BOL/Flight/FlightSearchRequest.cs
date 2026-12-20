using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Flight
{
    public class FlightSearchRequest
    {
            [Display(Name = "FlightFrom", ResourceType = typeof(Resources.Flight))]
            [UIHint("String")]
            [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(Resources.Messages))]
            [MaxLength(50)]
            public string FlightFrom { get; set; }

            [Display(Name = "FlightTo", ResourceType = typeof(Resources.Flight))]
            [UIHint("String")]
            [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(Resources.Messages))]
            [MaxLength(50)]
            public string FlightTo { get; set; }

            [Display(Name = "DepartureFrom", ResourceType = typeof(Resources.Flight))]
            [UIHint("Date")]
            [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(Resources.Messages))]
            public DateTime DepartureFrom { get; set; }

            [Display(Name = "ReturnDate", ResourceType = typeof(Resources.Flight))]
            [UIHint("Date")]
            public DateTime? ReturnDate { get; set; }
            [Display(Name = "TotalInfants", ResourceType = typeof(Resources.Flight))]
            [UIHint("Number")]
            public int TotalInfants { get; set; }
            [Display(Name = "TotalChildren", ResourceType = typeof(Resources.Flight))]
            [UIHint("Number")]
            public int TotalChildren { get; set; }
            [Display(Name = "TotalAdults", ResourceType = typeof(Resources.Flight))]
            [UIHint("Number")]
            [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(Resources.Messages))]
            public int TotalAdults { get; set; }
            [Display(Name = "Class", ResourceType = typeof(Resources.Flight))]
            [UIHint("String")]
            [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(Resources.Messages))]
            [MaxLength(50)]
            public string Class { get; set; }
            [Display(Name = "FlightType", ResourceType = typeof(Resources.Flight))]
            [UIHint("String")]
            [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(Resources.Messages))]
            [MaxLength(50)]
            public string FlightType { get; set; }
        }
    }
    

