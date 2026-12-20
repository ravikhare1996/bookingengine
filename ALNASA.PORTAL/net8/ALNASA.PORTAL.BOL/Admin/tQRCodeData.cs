using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class tQRCodeData
    {
        public int ID { get; set; }
        public string TextForQRCode { get; set; }
        public DateTime QRExpiryDate { get; set; }
        public int BookingID { get; set; }
        public string QRCodeData { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
