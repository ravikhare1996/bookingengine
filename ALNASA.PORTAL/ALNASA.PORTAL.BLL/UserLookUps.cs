using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL;

namespace ALNASA.PORTAL.BLL
{
    public class UserLookUps
    {
        public QueryResult Save(BOL.UserLookUps userLookUp)
        {
            return new DAL.UserLookUps().Save(userLookUp);
        }

        public QueryResult GetDataById(int Id)
        {
            return new DAL.UserLookUps().GetDataById(Id);
        }
        public QueryResult Delete(int Id)
        {
            return new DAL.UserLookUps().Delete(Id);
        }
    }
}
