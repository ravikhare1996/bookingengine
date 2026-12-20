using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Sales
{
    public class tItemCategorys
    {
        public int ItemCategoryId { get; set; }

        public int CompanyId { get; set; }
        public string ItemCategoryName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ItemCategoryCode", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("Number")]
        [MaxLength(5)]
        public string ItemCategoryCode { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ItemCategoryNameEn", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("String")]
        [MaxLength(200)]
        public string ItemCategoryNameEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ItemCategoryNameAr", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("String")]
        [MaxLength(200)]
        public string ItemCategoryNameAR { get; set; }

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
