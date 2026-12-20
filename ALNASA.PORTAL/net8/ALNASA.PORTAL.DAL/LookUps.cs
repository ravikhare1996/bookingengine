using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace ALNASA.PORTAL.DAL
{
    public class LookUps
    {
        DBObject dbObject = null;
        public LookUps()
        {
            dbObject = new DBObject();
        }

        public DataSet GetSystemLookUp(string parent,string lang)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Admin.USP_GetSystemLookUpData";
            dbObject.Cmd.Parameters.Add("@Parent", SqlDbType.VarChar).Value = parent;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = lang;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);

            return oDs;
        }

        public DataSet GetSystemLookUpWithCodes(string parent, string lang)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Admin.USP_GetSystemLookUpDataWithCodes";
            dbObject.Cmd.Parameters.Add("@Parent", SqlDbType.VarChar).Value = parent;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = lang;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);

            return oDs;
        }
    }
}
