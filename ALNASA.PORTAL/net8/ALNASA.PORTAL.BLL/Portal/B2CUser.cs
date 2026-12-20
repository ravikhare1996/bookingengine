using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Portal;
using ALNASA.PORTAL.DAL;

namespace ALNASA.PORTAL.BLL.Portal
{
    public class B2CUser
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public B2CUser()
        {
            //tables.Add(new BOL.Admin.Table("Portal", "tFlightMarkUps", "FMID"));
        }

        public QueryResult Save(tB2CUsers user  )
        {
            QueryResult queryResult = new DAL.Portal.B2CUser().Save(user);
            return queryResult;
        }

        public QueryResult IsValidUser(string userName, string password)
        {
            return new DAL.Portal.B2CUser().IsValidUser(userName, password);
        }

        public QueryResult ChangePassword(int userId, string oldPassword, string newPassword)
        {
            return new DAL.Admin.Account().ChangePassword(userId, oldPassword, newPassword);
        }
    }
}
