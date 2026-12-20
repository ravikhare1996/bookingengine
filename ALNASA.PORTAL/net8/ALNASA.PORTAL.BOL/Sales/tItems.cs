using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Sales
{
    public class tItems
    {

        public tItems() {
            this.InventoryTypeId = 1;
            this.ItemTypeId = 1;
        }
        public int ItemId { get; set; }

        public int CompanyId { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "InventoryType", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("Select2")]
        public int InventoryTypeId { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ItemCategory", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("Select1")]
        public int ItemCategoryId { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ItemType", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("Select2")]
        public int ItemTypeId { get; set; }

        public string ItemName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ItemCode", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("Number")]
        [MaxLength(5)]
        public string ItemCode { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ItemNameEn", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("String")]
        [MaxLength(200)]
        public string ItemNameEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ItemNameAr", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("String")]
        [MaxLength(200)]
        public string ItemNameAR { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Unit", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("Select2")]
        public int UnitId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "HSNSACNo", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("String")]
        [MaxLength(30)]
        public string HSNSACNo { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("TextArea")]
        [MaxLength(500)]
        public string Description { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Price", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("Decimal")]
        public decimal Price { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Discount", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("Decimal")]
        public decimal Discount { get; set; }

        public string ItemImage { get; set; }

        public string ItemType { get; set; }
        public string ItemCategory { get; set; }
        public string Unit { get; set; }
        public string InventoryType { get; set; }

        public int CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public Boolean IsActive { get; set; }

        public string UploadedImage { get; set; }
        
    }
}
