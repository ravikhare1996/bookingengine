using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.HR
{
    public class tEmployeeAddress
    {
        public tEmployeeAddress()
        {
            AddressT = "";
            AddressP = "";
            PinCodeT =0;
            PinCodeP = 0;
            StateNameT = "";
            StateNameP = "";
            EmailT = "";
            EmailP = "";
            LatitudeT  = "";
            LongitudeT = "";
            LatitudeP = "";
            LongitudeP = "";
            PhoneP = "";
            PhoneT = "";

            CountryP = "";
            CityP = "";
            CountryT = "";
            CityT = "";
        }
        public int EAID { get; set; }

        public int EmployeeId { get; set; }

        [Display(Name = "Address", ResourceType = typeof(Resources.Labels_Umrah))]
        [UIHint("TextArea")]
        [MaxLength(1000)]
        public string AddressT { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Country", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Select1")]
        public int CountryIdT { get; set; }

        [Display(Name = "State", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(50)]
        public string StateNameT { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "City", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Select1")]
        public int CityIdT { get; set; }

        [Display(Name = "PinCode", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Number")]
        public int PinCodeT { get; set; }

        [Display(Name = "Phone", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Number")]
        [MaxLength(10)]
        public string PhoneT { get; set; }

        [EmailAddress(ErrorMessageResourceName = "PleaseEnterValidEmail", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Email", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("Email")]
        [MaxLength(80)]
        public string EmailT { get; set; }

        [Display(Name = "Longitude", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(20)]
        public string LongitudeT { get; set; }

        [Display(Name = "Latitude", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(20)]
        public string LatitudeT { get; set; }

        [Display(Name = "Address", ResourceType = typeof(Resources.Labels_Umrah))]
        [UIHint("TextArea")]
        [MaxLength(1000)]
        public string AddressP { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Country", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Select1")]
        public int CountryIdP { get; set; }

        [Display(Name = "State", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(50)]
        public string StateNameP { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "City", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Select1")]
        public int CityIdP { get; set; }

        [Display(Name = "PinCode", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Number")]
        public int PinCodeP { get; set; }

        [Display(Name = "Phone", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Number")]
        [MaxLength(10)]
        public string PhoneP { get; set; }

        [EmailAddress(ErrorMessageResourceName = "PleaseEnterValidEmail", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Email", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("Email")]
        [MaxLength(80)]
        public string EmailP { get; set; }

        [Display(Name = "Longitude", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(20)]
        public string LongitudeP { get; set; }

        [Display(Name = "Latitude", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(20)]
        public string LatitudeP { get; set; }

        public int UserId { get; set; }

        public string CountryP { get; set; }
        public string CityP { get; set; }

        public string CountryT { get; set; }
        public string CityT { get; set; }

    }
}
