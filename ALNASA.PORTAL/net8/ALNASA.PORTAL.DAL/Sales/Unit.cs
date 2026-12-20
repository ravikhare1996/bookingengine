using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL.Sales;
using ALNASA.PORTAL.BOL;
using System.Data;


namespace ALNASA.PORTAL.DAL.Sales
{
    public class Unit
    {
        
        DBObject dbObject = null;
        public Unit()
        { dbObject = new DBObject(); }

        public QueryResult Save(tUnits unit)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_Unit_Save";
                dbObject.Cmd.Parameters.Add("@UnitId", SqlDbType.Int).Value = unit.UnitId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = unit.CompanyId;
                dbObject.Cmd.Parameters.Add("@UnitCode", SqlDbType.NVarChar).Value = unit.UnitCode;
                dbObject.Cmd.Parameters.Add("@UnitNameEn", SqlDbType.NVarChar).Value = unit.UnitNameEn;
                dbObject.Cmd.Parameters.Add("@UnitNameAR", SqlDbType.NVarChar).Value = unit.UnitNameAR;
                dbObject.Cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = unit.Description;
                if (unit.UnitId == 0)
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = unit.CreatedBy;
                else
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = unit.ModifiedBy;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.UnitAlreadyExists;
                    queryResult.ErrorFunction = " Sales.DAL.Unit.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.Unit.Save";
            }
            return queryResult;
        }

        public QueryResult GetDataById(int Id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_Unit_SelById";
                dbObject.Cmd.Parameters.Add("@UnitId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tUnits unit = new tUnits();
                unit = oDs.Tables[0].ToList<tUnits>()[0];
                queryResult.OtherData = unit;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.Unit.GetDataById";
            }
            return queryResult;
        }


        public QueryResult Delete(int Id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_Unit_Del";
                dbObject.Cmd.Parameters.Add("@UnitId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.UnitHasData;
                    queryResult.ErrorFunction = " Sales.DAL.Unit.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages.UnitHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Sales.DAL.Unit.Delete";
            }
            return queryResult;
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_Unit_Status";
                dbObject.Cmd.Parameters.Add("@UnitId", SqlDbType.Int).Value = id;
                dbObject.Cmd.Parameters.Add("@Status", SqlDbType.Bit).Value = status;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = "";
                    queryResult.ErrorFunction = "Sales.DAL.Item.ChangeStatus";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = "";
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Sales.DAL.Item.ChangeStatus";
            }
            return queryResult;
        }
        public DataSet GetUnits(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_Unit_SellAll";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.Cmd.Parameters.Add("@Language", SqlDbType.NVarChar).Value = language;

                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
            }
            catch (Exception ex)
            {
            }
            return oDs;
        }
    }
}

