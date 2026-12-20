using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Sales
{
    public class tUnits
    {
        public int UnitId { get; set; }

        public int CompanyId { get; set; }
        public string UnitName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "UnitCode", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("Number")]
        [MaxLength(5)]
        public string UnitCode { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "UnitNameEn", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("String")]
        [MaxLength(200)]
        public string UnitNameEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "UnitNameAr", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("String")]
        [MaxLength(200)]
        public string UnitNameAR { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("TextArea")]
        [MaxLength(500)]
        public string Description { get; set; }

        public int CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public bool IsActive { get; set; }
    }
}
