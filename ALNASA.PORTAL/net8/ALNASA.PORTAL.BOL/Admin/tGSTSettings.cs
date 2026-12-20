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
    public class tGSTSettings
    {

        public tGSTSettings()
        {
            lang.setCulture();
            JSONGSTSettingDetails = "[]";
            JSONGSTRoomCharges = "[]";
        }
        public int GSTID { get; set; }
        public int CompanyId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Ticketing", ResourceType = typeof(Resources.Labels_Admin))]
        [UIHint("Decimal")]
        public decimal Ticketing_SGST { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Ticketing", ResourceType = typeof(Resources.Labels_Admin))]
        [UIHint("Decimal")]
        public decimal Ticketing_CGST { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Ticketing", ResourceType = typeof(Resources.Labels_Admin))]
        [UIHint("Decimal")]
        public decimal Ticketing_IGST { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Mofa", ResourceType = typeof(Resources.Labels_Admin))]
        [UIHint("Decimal")]
        public decimal Mofa_SGST { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Ticketing", ResourceType = typeof(Resources.Labels_Admin))]
        [UIHint("Decimal")]
        public decimal Mofa_CGST { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Ticketing", ResourceType = typeof(Resources.Labels_Admin))]
        [UIHint("Decimal")]
        public decimal Mofa_IGST { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Hotel", ResourceType = typeof(Resources.Labels_Admin))]
        [UIHint("Decimal")]
        public decimal HotelRoomChargesLimit { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Hotel", ResourceType = typeof(Resources.Labels_Admin))]
        [UIHint("Decimal")]
        public decimal Hotel1_SGST { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Hotel", ResourceType = typeof(Resources.Labels_Admin))]
        [UIHint("Decimal")]
        public decimal Hotel1_CGST { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Hotel", ResourceType = typeof(Resources.Labels_Admin))]
        [UIHint("Decimal")]
        public decimal Hotel1_IGST { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Hotel", ResourceType = typeof(Resources.Labels_Admin))]
        [UIHint("Decimal")]
        public decimal Hotel2_SGST { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Hotel", ResourceType = typeof(Resources.Labels_Admin))]
        [UIHint("Decimal")]
        public decimal Hotel2_CGST { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Hotel", ResourceType = typeof(Resources.Labels_Admin))]
        [UIHint("Decimal")]
        public decimal Hotel2_IGST { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Services", ResourceType = typeof(Resources.Labels_Admin))]
        [UIHint("Decimal")]
        public decimal Service_GST { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "TDS", ResourceType = typeof(Resources.Labels_Admin))]
        [UIHint("Decimal")]
        public decimal TDS { get; set; }

        public string JSONGSTSettingDetails { get; set; }
        public List<tGSTSettingDetails> GSTSettingDetails { get; set; }

        public string JSONGSTRoomCharges { get; set; }
        public List<tGSTRoomCharges> GSTRoomCharges { get; set; }

        
    }
}
