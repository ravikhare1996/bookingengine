using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Travel
{
    public class tAirlineBlocks
    {
        public int ABID { get; set; }

        public int CompanyId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "BookingDate", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("DateG")]
        public string BookingDate { get; set; }

        [Display(Name = "Supplier", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select1")]
        public int SupplierId { get; set; }

        [Display(Name = "Agent", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select1")]
        public int AgentId { get; set; }

        [Display(Name = "Location", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select1")]
        public int LocationId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Sector", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("string")]
        public string Sector { get; set; }

        [Display(Name = "Days", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Number")]
        public int Days { get; set; }

        [Display(Name = "AirLine", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select1")]
        public int AirlineId { get; set; }

        [Display(Name = "AirlineCode", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [Editable(false)]
        public string AirlineCode { get; set; }

        [Display(Name = "Designator", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [Editable(false)]
        public string Designator { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "PNRNo", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("string")]
        public string PNRNo { get; set; }

        [Display(Name = "Seats", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Number")]
        public int Seats { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "GoingDate", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("DateG")]
        public string GoingDate { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ReturnDate", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("DateG")]
        public string ReturnDate { get; set; }

        [Display(Name = "Fare", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Decimal")]
        public decimal Fare { get; set; }

        [Display(Name = "FirstTimeLimit", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("DateG")]
        public string FirstTimeLimit { get; set; }

        [Display(Name = "FirstEMDAmount", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Decimal")]
        public decimal FirstEMDAmount { get; set; }

        [Display(Name = "SecondTimeLimit", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("DateG")]
        public string SecondTimeLimit { get; set; }

        [Display(Name = "SecondEMDAmount", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Decimal")]
        public decimal SecondEMDAmount { get; set; }

        [Display(Name = "ThirdTimeLimit", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("DateG")]
        public string ThirdTimeLimit { get; set; }

        [Display(Name = "TotalPaid", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Decimal")]
        public decimal TotalPaid { get; set; }

        public string  Agent { get; set; }
        public string Supplier { get; set; }
        public string Location { get; set; }
        public string Airline { get; set; }

        public int CreatedBy { get; set;    }
    }
}
