using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL
{

    public enum paymentType
    {
        Cash = 1,
        Bank = 2
    };

    public enum bankType
    {
        BankTransfer = 1,
        Cheque = 2
    };

    public enum Applications
    {
        Finance = 1,
        Operations = 2,
        Inventory = 3,
        VehicleTracking = 4
    };
}
