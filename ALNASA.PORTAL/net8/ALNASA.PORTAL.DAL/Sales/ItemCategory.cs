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
    public class ItemCategory
    {
        
        DBObject dbObject = null;
        public ItemCategory()
        { dbObject = new DBObject(); }

        public QueryResult Save(tItemCategorys itemCategory)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_ItemCategory_Save";
                dbObject.Cmd.Parameters.Add("@ItemCategoryId", SqlDbType.Int).Value = itemCategory.ItemCategoryId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = itemCategory.CompanyId;
                dbObject.Cmd.Parameters.Add("@ItemCategoryCode", SqlDbType.NVarChar).Value = itemCategory.ItemCategoryCode;
                dbObject.Cmd.Parameters.Add("@ItemCategoryNameEn", SqlDbType.NVarChar).Value = itemCategory.ItemCategoryNameEn;
                dbObject.Cmd.Parameters.Add("@ItemCategoryNameAR", SqlDbType.NVarChar).Value = itemCategory.ItemCategoryNameAR;
                dbObject.Cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = itemCategory.Description;
                if (itemCategory.ItemCategoryId == 0)
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = itemCategory.CreatedBy;
                else
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = itemCategory.ModifiedBy;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.ItemCategoryAlreadyExists;
                    queryResult.ErrorFunction = " Sales.DAL.ItemCategory.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.ItemCategory.Save";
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
                dbObject.Cmd.CommandText = "Sales.USP_ItemCategory_SelById";
                dbObject.Cmd.Parameters.Add("@ItemCategoryId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tItemCategorys itemCategory = new tItemCategorys();
                itemCategory = oDs.Tables[0].ToList<tItemCategorys>()[0];
                queryResult.OtherData = itemCategory;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.ItemCategory.GetDataById";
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
                dbObject.Cmd.CommandText = "Sales.USP_ItemCategory_Del";
                dbObject.Cmd.Parameters.Add("@ItemCategoryId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.ItemCategoryHasData;
                    queryResult.ErrorFunction = " Sales.DAL.ItemCategory.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages.ItemCategoryHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Sales.DAL.ItemCategory.Delete";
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
                dbObject.Cmd.CommandText = "Sales.USP_ItemCategory_Status";
                dbObject.Cmd.Parameters.Add("@ItemCategoryId", SqlDbType.Int).Value = id;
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
        public DataSet GetItemCategorys(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_ItemCategory_SellAll";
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

