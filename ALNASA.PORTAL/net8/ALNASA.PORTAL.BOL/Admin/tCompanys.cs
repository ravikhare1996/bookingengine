using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;


namespace ALNASA.PORTAL.BOL.Admin
{
    public class tCompanys
    {
        public tCompanys()
        {
            lang.setCulture();
            CompanyID = 0;
            NoOfChartLevels = 4;
            ChartLastLevelLength = 3;
            Finance = true;
            Operations = true;
            Inventory = true;
            VehicleTracking = true;
        }

        public int CompanyID { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CompanyName", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(50)]
        public string CMPCompanyName { get; set; }

        [Display(Name = "CompanyNameAr", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(100)]
        public string CompanyNameAr { get; set; }

        [Display(Name = "CompanyShortName", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(20)]
        public string CMPShortName { get; set; }

        

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CompanyNo", ResourceType = typeof(Resources.Labels))]
        [UIHint("Number")]
        [MaxLength(3)]
        public string CompanyNo { get; set; }

        [Display(Name = "Address", ResourceType = typeof(Resources.Labels))]
        [UIHint("TextArea")]
        [MaxLength(250)]
        public string CMPAddress { get; set; }

        [Display(Name = "Email", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(50)]
        public string CMPEmail { get; set; }

        [Display(Name = "ContactPerson", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(50)]
        public string CMPContactPerson { get; set; }

        [Display(Name = "ContactPersonMobile", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(14)]
        public string CMPPhone { get; set; }

        [Display(Name = "Fax", ResourceType = typeof(Resources.Labels))]
        [UIHint("Number")]
        [MaxLength(14)]
        public string CMPFax { get; set; }
        
        [Display(Name = "AccountingMonth", ResourceType = typeof(Resources.Labels))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select2")]
        public int CMPAccountingMonth { get; set; }

        [Display(Name = "NoOfLevels", ResourceType = typeof(Resources.Labels))]
        [UIHint("Number")]
        public int NoOfChartLevels { get; set; }
        public int NoOfChartLevelsFinal { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "UserName", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(30)]
        public string AdminUserName { get; set; }

        public string DefaultPassword { get; set; }

        [DisplayName("Finance")]
        [UIHint("checkbox")]
        public Boolean Finance { get; set; }

        [DisplayName("Operations")]
        [UIHint("checkbox")]
        public Boolean Operations { get; set; }

        [DisplayName("Inventory")]
        [UIHint("checkbox")]
        public Boolean Inventory { get; set; }

        [DisplayName("VehicleTracking")]
        [UIHint("checkbox")]
        public Boolean VehicleTracking { get; set; }

        public int ChartLastLevelLength { get; set; }

        public int CreatedBy { get; set; }

        public System.DateTime CreatedDate { get; set; }

        public Nullable<int> ModifiedBy { get; set; }

        public Nullable<System.DateTime> ModifiedDate { get; set; }

        public Nullable<bool> IsActive { get; set; }

        public string LogoFile { get; set; }

        [Display(Name = "VATorGST", ResourceType = typeof(Resources.Labels))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select2")]
        public string VATorGST { get; set; }

        [Display(Name = "Country", ResourceType = typeof(Resources.Labels))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int CountryId { get; set; }

        [Display(Name = "State", ResourceType = typeof(Resources.Labels))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int StateId { get; set; }

        [Display(Name = "Address1", ResourceType = typeof(Resources.Labels))]
        [UIHint("string")]
        [MaxLength(200)]
        public string Address1 { get; set; }

        [Display(Name = "Address2", ResourceType = typeof(Resources.Labels))]
        [UIHint("string")]
        [MaxLength(200)]
        public string Address2 { get; set; }

        [Display(Name = "Website", ResourceType = typeof(Resources.Labels))]
        [UIHint("string")]
        [MaxLength(200)]
        public string Website { get; set; }

        [Display(Name = "VatOrGstNo", ResourceType = typeof(Resources.Labels))]
        [UIHint("string")]
        [MaxLength(30)]
        public string VatGSTNo { get; set; }
    }
}
  