using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class ChangeFinancialYears
    {
        public int CompanyId { get; set; }
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "FinyearId", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select2")]
        public int FinyearId { get; set; }
    }
}
