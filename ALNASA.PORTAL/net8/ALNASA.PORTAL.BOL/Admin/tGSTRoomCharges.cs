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
    public class tGSTRoomCharges
    {

        public tGSTRoomCharges()
        {
            lang.setCulture();
        }
        public int GSTRID { get; set; }
        public int CompanyId { get; set; }
        public int RoomChargeId { get; set; }
        public decimal SGST { get; set; }
        public decimal CGST { get; set; }
        public decimal IGST { get; set; }
        public int Flag { get; set; }

        public string RoomCharge { get; set; }
    }
}
