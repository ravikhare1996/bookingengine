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
    public class Charts
    {
        public DataTable GetOverallStatus()
        {
            return new DAL.Charts().GetOverallStatus();
        }

        public DataTable GetStatusByDocumentType(int documentTypeId, int groupId, int companyId, int siteTypeId)
        {
            return new DAL.Charts().GetStatusByDocumentType(documentTypeId, groupId, companyId, siteTypeId);
        }

        public DataTable GetStatusByGroup()
        {
            return new DAL.Charts().GetStatusByGroup();
        }

        public DataTable GetStatusByGroup_DocumentType(int documentTypeId)
        {
            return new DAL.Charts().GetStatusByGroup_DocumentType(documentTypeId);
        }

        public DataTable GetStatusByCompany()
        {
            return new DAL.Charts().GetStatusByCompany();
        }

        public DataTable GetStatusByCompany_DocumentType(int documentTypeId)
        {
            return new DAL.Charts().GetStatusByCompany_DocumentType(documentTypeId);
        }

        public DataTable GetStatusBySiteType()
        {
            return new DAL.Charts().GetStatusBySiteType();
        }

        public DataTable GetStatusBySiteType_DocumentType(int documentTypeId)
        {
            return new DAL.Charts().GetStatusBySiteType_DocumentType(documentTypeId);
        }

        public DataTable GetStatusBy_AllBy(int groupId, int companyId, int siteTypeId)
        {
            return new DAL.Charts().GetStatusBy_AllBy(groupId, companyId, siteTypeId);
        }

        public DataSet GetDashboardData()
        {
            return new DAL.Charts().GetDashboardData();
        }
    }
}
