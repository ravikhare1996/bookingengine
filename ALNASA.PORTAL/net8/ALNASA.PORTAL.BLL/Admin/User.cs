using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Admin;

namespace ALNASA.PORTAL.BLL.Admin
{
    public class User
    {
        public QueryResult Save(tUsers user)
        {
            return new DAL.Admin.User().Save(user);
        }

        public DataSet GetDataForGrid(GridParram gridParram)
        {
            return new DAL.Admin.User().GetDataForGrid(gridParram);
        }

        public QueryResult GetDataById(int Id)
        {
            return new DAL.Admin.User().GetDataById(Id);
        }

        public QueryResult SetUserStatus(int userId,bool status)
        {
            return new DAL.Admin.User().SetUserStatus(userId, status);
        }

        public QueryResult ResetPassword(int userId, string password)
        {
            return new DAL.Admin.User().ResetPassword(userId, password);
        }

        public QueryResult SetBusinessGroupUserStatus(int userId, int companyId)
        {
            return new DAL.Admin.User().SetBusinessGroupUserStatus(userId, companyId);
        }

        public QueryResult SetBusinessGroupUserRole(int userId, int companyId, int userRoleId)
        {
            return new DAL.Admin.User().SetBusinessGroupUserRole(userId, companyId, userRoleId);
        }

        public QueryResult ValidateCompanyAccess(int userId, int companyId)
        {
            return new DAL.Admin.User().ValidateCompanyAccess(userId, companyId);
        }

        public QueryResult ChangeTheme(int userId, string userTheme)
        {
            return new DAL.Admin.User().ChangeTheme(userId, userTheme);
        }
    }
}
