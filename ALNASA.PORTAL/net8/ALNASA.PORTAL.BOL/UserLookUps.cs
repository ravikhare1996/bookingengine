using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;



namespace ALNASA.PORTAL.BOL
{
    public class UserLookUps
    {
        public Int64? SLNO { get; set; }
        public int ID { get; set; }
        
        public string DisplayNameEn { get; set; }
        public string DisplayNameAr { get; set; }

        public int SequenceNo { get; set; }
        public int ParentId { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }
        public string fCreatedDate { get; set; }

        public int ModifiedBy { get; set; }

        public DateTime ModifiedDate { get; set; }
        public string fModifiedDate { get; set; }

    }
}

