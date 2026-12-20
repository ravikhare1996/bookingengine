using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL;
using System.Data;

namespace ALNASA.PORTAL.BLL
{
    public class LookUps
    {

        public List<ComboData> GetSystemLookUp(string parent, string lang)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.LookUps().GetSystemLookUp(parent, lang).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetSystemLookUpWithCodes(string parent, string lang)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.LookUps().GetSystemLookUpWithCodes(parent, lang).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }
    }
}
