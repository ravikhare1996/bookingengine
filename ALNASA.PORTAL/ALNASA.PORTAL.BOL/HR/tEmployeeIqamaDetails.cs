using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.HR
{
    public class tEmployeeIqamaDetails
    {
        public tEmployeeIqamaDetails()
        {
            SponsorName = "";
            IDPosition  = "";
            IDNumber = "";
            IDPosition = "";
            IDExpiryDate = "";
            IDIssuingCity = "";
        }
        public int EIDID { get; set; }

        public int EmployeeId { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "IDType", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Select1")]
        public int IDType { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "SponsorName", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("string")]
        [MaxLength(40)]
        public string SponsorName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "IDNumber", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Number")]
        public string IDNumber { get; set; }

        [Display(Name = "IDPosition", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("string")]
        [MaxLength(20)]
        public string IDPosition { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "IDExpiryDate", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Date")]
        [MaxLength(20)]
        public string IDExpiryDate { get; set; }

        [Display(Name = "IDIssuingCity", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("string")]
        [MaxLength(20)]
        public string IDIssuingCity { get; set; }

        public int UserId { get; set; }

    }
}
