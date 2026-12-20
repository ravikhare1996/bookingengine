using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;



namespace ALNASA.PORTAL.BOL.Finance
{
    public partial class tChartOfAccounts
    {
        public tChartOfAccounts()
        {
            lang.setCulture();
        }
        public int ChartId { get; set; }
        public string COAChartCode { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "COAChartName", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("String")]
        [MaxLength(50)]
        public string COAChartName { get; set; }
        public int CompanyID { get; set; }
        public int ParentChartID { get; set; }
        public int CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public int Level { get; set; }

        public int Read { get; set; }
        public Boolean IsSystem { get; set; }
    }
}
