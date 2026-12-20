using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class tTableLog
    {
        public tTableLog()
        {
            lang.setCulture();
        }
        public string FieldName { get; set; }
        public string ActionType { get; set; }
        public string DataType { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public string UserName { get; set; }
        public string UpdatedDate { get; set; }
    }
}
