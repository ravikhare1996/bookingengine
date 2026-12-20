using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.HR
{
    public class tDocumentTypes
    {
        public tDocumentTypes() {
            this.Expiring = true;
        }
        public int DocumentTypeId { get; set; }

        public int CompanyId { get; set; }
        public string DocumentType { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "DocumentTypeEn", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(50)]
        public string DocumentTypeEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "DocumentTypeAr", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(50)]
        public string DocumentTypeAR { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("TextArea")]
        [MaxLength(500)]
        public string Description { get; set; }

        [Display(Name = "Expiring", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("checkbox")]
        public bool Expiring { get; set; }
        public string ExpiringText { get; set; }
        public bool IsActive { get; set; }
        public int UserId { get; set; }
    }
}
