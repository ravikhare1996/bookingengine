using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL;
using System.Data;

namespace ALNASA.PORTAL.DAL
{
    public class Charts
    {
        DBObject dbObject = null;
        public Charts()
        {
            dbObject = new DBObject();
        }

        public DataTable GetOverallStatus()
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "USP_Chart_OverAll_Status";

            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs.Tables[0];
        }

        public DataTable GetStatusByDocumentType(int documentTypeId, int groupId, int companyId, int siteTypeId)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "USP_Charts_By_DocumentType";
            dbObject.Cmd.Parameters.Add("@DocumentTypeId", SqlDbType.Int).Value = documentTypeId;
            dbObject.Cmd.Parameters.Add("@GroupId", SqlDbType.Int).Value = groupId;
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@SiteTypeId", SqlDbType.Int).Value = siteTypeId;

            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs.Tables[0];
        }

        public DataTable GetStatusByGroup()
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "USP_Chart_OverAll_Group_Status";

            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs.Tables[0];
        }

        public DataTable GetStatusByGroup_DocumentType(int documentTypeId)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "USP_Chart_OverAll_Group_DocumentType_Status";
            dbObject.Cmd.Parameters.Add("@DocumentTypeId", SqlDbType.Int).Value = documentTypeId;
           

            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs.Tables[0];
        }

        public DataTable GetStatusByCompany()
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "USP_Chart_OverAll_Company_Status";

            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs.Tables[0];
        }

        public DataTable GetStatusByCompany_DocumentType(int documentTypeId)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "USP_Chart_OverAll_Company_DocumentType_Status";
            dbObject.Cmd.Parameters.Add("@DocumentTypeId", SqlDbType.Int).Value = documentTypeId;

            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs.Tables[0];
        }

        public DataTable GetStatusBySiteType()
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "USP_Chart_OverAll_SiteType_Status";

            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs.Tables[0];
        }

        public DataTable GetStatusBySiteType_DocumentType(int documentTypeId)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "USP_Chart_OverAll_SiteType_DocumentType_Status";
            dbObject.Cmd.Parameters.Add("@DocumentTypeId", SqlDbType.Int).Value = documentTypeId;

            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs.Tables[0];
        }

        public DataTable GetStatusBy_AllBy(int groupId,int companyId,int siteTypeId)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "USP_Chart_By_Group_Company_SiteType";
            dbObject.Cmd.Parameters.Add("@GroupId", SqlDbType.Int).Value = groupId;
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@SiteTypeId", SqlDbType.Int).Value = siteTypeId;

            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs.Tables[0];
        }

        public DataSet GetDashboardData()
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "USP_Dashboard";

            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }
    }
}
