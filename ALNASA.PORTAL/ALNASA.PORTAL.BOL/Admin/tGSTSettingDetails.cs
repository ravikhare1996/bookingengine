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
    public class tGSTSettingDetails
    {

        public tGSTSettingDetails()
        {
            lang.setCulture();
        }
        public int GSTDID { get; set; }
        public int CompanyId { get; set; }
        public int ItemId { get; set; }
        public int TypeId { get; set; }
        public decimal SGST { get; set; }
        public decimal CGST { get; set; }
        public decimal IGST { get; set; }
        public int Flag { get; set; }

        public string ItemName { get; set; }
        public string TypeName { get; set; }
    }
}
