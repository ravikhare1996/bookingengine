using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Finance;

namespace ALNASA.PORTAL.DAL.Finance
{
    public class OpeningBalance
    {
        DBObject dbObject = null;
        public OpeningBalance()
        {
            dbObject = new DBObject();
        }

        public QueryResult Save(List<LedOBJson> ledgers, int companyId,int finYearId, int userId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.beginTrans();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.Parameters.Clear();
                dbObject.Cmd.CommandText = "Finance.USP_LedgerOpeningBalance_Del";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                dbObject.Cmd.ExecuteNonQuery();
                DataTable oDt = GetOBTable();
                foreach (LedOBJson ledger in ledgers)
                {
                    ////Save Ledger Opening Balances
                    //dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    //dbObject.Cmd.Parameters.Clear();
                    //dbObject.Cmd.CommandText = "Finance.USP_LedgerOpeningBalance_Save";
                    //dbObject.Cmd.Parameters.Add("@LedgerOBId", SqlDbType.Int).Value = ledger.LedgerOBId;
                    //dbObject.Cmd.Parameters.Add("@LedgerId", SqlDbType.Int).Value = ledger.ledgerId;
                    //dbObject.Cmd.Parameters.Add("@OpeningBalance", SqlDbType.Decimal).Value = ledger.amount;
                    //dbObject.Cmd.Parameters.Add("@OpeningBalanceType", SqlDbType.NVarChar).Value = ledger.accountTypeCode;
                    //dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    //dbObject.Cmd.ExecuteNonQuery();

                    DataRow row = oDt.NewRow();
                    row["ID"] = "1";
                    row["LedgerOBId"] = ledger.LedgerOBId;
                    row["LedgerId"] = ledger.ledgerId;
                    row["OpeningBalance"] = ledger.amount;
                    row["OpeningBalanceType"] = ledger.accountTypeCode;
                    row["UserId"] = userId;
                    oDt.Rows.Add(row);
                }

                new DAL.Admin.Account().BulkInsertToTable(oDt, "Finance.tLedgerOBTemp");

                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.Parameters.Clear();
                dbObject.Cmd.CommandText = "Finance.USP_LedgerOpeningBalance_Update";
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                dbObject.Cmd.ExecuteNonQuery();


                queryResult.RecordId = 0;
                queryResult.ErrorNo = 0;
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.OpeningBalance.Save";
            }
            return queryResult;

        }

        public DataSet getOpeningBalances(int companyId, int finYearId)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Finance.USP_LedgerOpeningBalance_GetAll";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@FinYearId", SqlDbType.Int).Value = finYearId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);

            return oDs;
        }

        public DataTable GetOBTable()
        {
            DataTable oDt = new DataTable();
            DataColumn column = new DataColumn();
            column.DataType = System.Type.GetType("System.Int32");
            column.ColumnName = "ID";
            oDt.Columns.Add(column);
            column = new DataColumn();
            column.DataType = System.Type.GetType("System.Int32");
            column.ColumnName = "LedgerOBId";
            oDt.Columns.Add(column);
            column = new DataColumn();
            column.DataType = System.Type.GetType("System.Int32");
            column.ColumnName = "LedgerId";
            oDt.Columns.Add(column);
            column = new DataColumn();
            column.DataType = System.Type.GetType("System.Decimal");
            column.ColumnName = "OpeningBalance";
            oDt.Columns.Add(column);
            column = new DataColumn();
            column.DataType = System.Type.GetType("System.String");
            column.ColumnName = "OpeningBalanceType";
            oDt.Columns.Add(column);
            column = new DataColumn();
            column.DataType = System.Type.GetType("System.Int32");
            column.ColumnName = "UserId";
            oDt.Columns.Add(column);

           

            return oDt;
        }

        public DataSet GetOpeningBalances(int companyId, int finYearId)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Finance.USP_LedgerOpeningBalance_GetAll";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@FinYearId", SqlDbType.Int).Value = finYearId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);

            return oDs;
        }
    }
}
