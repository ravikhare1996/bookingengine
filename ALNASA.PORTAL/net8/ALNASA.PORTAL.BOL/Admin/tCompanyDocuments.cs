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
    public class tCompanyDocuments
    {
        public tCompanyDocuments()
        {
            lang.setCulture();
        }
        public int CDID { get; set; }
        public int CompanyId { get; set; }
        public string DocumentNo { get; set; }
        public string DocumentName { get; set; }
        public string DocumentPath { get; set; }
        public string ExpiryDate { get; set; }
        public int CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
    }
}
