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
    public class Item
    {
        
        DBObject dbObject = null;
        public Item()
        { dbObject = new DBObject(); }

        public QueryResult Save(tItems item)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_Item_Save";
                dbObject.Cmd.Parameters.Add("@ItemId", SqlDbType.Int).Value = item.ItemId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = item.CompanyId;
                dbObject.Cmd.Parameters.Add("@InventoryTypeId", SqlDbType.NVarChar).Value = item.InventoryTypeId;
                dbObject.Cmd.Parameters.Add("@ItemCategoryId", SqlDbType.NVarChar).Value = item.ItemCategoryId;
                dbObject.Cmd.Parameters.Add("@ItemTypeId", SqlDbType.NVarChar).Value = item.ItemTypeId;
                dbObject.Cmd.Parameters.Add("@ItemCode", SqlDbType.NVarChar).Value = item.ItemCode;
                dbObject.Cmd.Parameters.Add("@ItemNameEn", SqlDbType.NVarChar).Value = item.ItemNameEn;
                dbObject.Cmd.Parameters.Add("@ItemNameAR", SqlDbType.NVarChar).Value = item.ItemNameAR;
                dbObject.Cmd.Parameters.Add("@UnitId", SqlDbType.NVarChar).Value = item.UnitId;
                dbObject.Cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = item.Description;
                dbObject.Cmd.Parameters.Add("@Price", SqlDbType.NVarChar).Value = item.Price;
                dbObject.Cmd.Parameters.Add("@Discount", SqlDbType.NVarChar).Value = item.Discount;
                dbObject.Cmd.Parameters.Add("@ItemImage", SqlDbType.NVarChar).Value = item.ItemImage;
                if (item.ItemId == 0)
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = item.CreatedBy;
                else
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = item.ModifiedBy;
                dbObject.Cmd.Parameters.Add("@HSNSACNo", SqlDbType.Int).Value = item.HSNSACNo;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId <0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorFunction = " Sales.DAL.Item.Save";
                    if (queryResult.RecordId == -1)
                        queryResult.ErrorDesc = BOL.Resources.Messages_Sales.ItemAlreadyExists1;
                    else if (queryResult.RecordId == -2)
                        queryResult.ErrorDesc = BOL.Resources.Messages_Sales.ItemAlreadyExists2;
                    else if (queryResult.RecordId == -3)
                        queryResult.ErrorDesc = BOL.Resources.Messages_Sales.ItemAlreadyExists3;

                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.Item.Save";
            }
            return queryResult;
        }

        public QueryResult SaveImage(int itemId,string itemImage)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_Item_SaveImage";
                dbObject.Cmd.Parameters.Add("@ItemId", SqlDbType.Int).Value = itemId;
                dbObject.Cmd.Parameters.Add("@ItemImage", SqlDbType.NVarChar).Value = itemImage;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId < 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorFunction = " Sales.DAL.Item.SaveImage";
                    queryResult.ErrorDesc ="Error while saving image to database";

                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.Item.Save";
            }
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_Item_SelById";
                dbObject.Cmd.Parameters.Add("@ItemId", SqlDbType.Int).Value = id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tItems item = new tItems();
                item = oDs.Tables[0].ToList<tItems>()[0];
                queryResult.OtherData = item;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.Item.GetDataById";
            }
            return queryResult;
        }

        public QueryResult Delete(int id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_Item_Del";
                dbObject.Cmd.Parameters.Add("@ItemId", SqlDbType.Int).Value = id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.ItemHasData;
                    queryResult.ErrorFunction = " Sales.DAL.Item.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages.ItemHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Sales.DAL.Item.Delete";
            }
            return queryResult;
        }

        public QueryResult ChangeStatus(int id,bool status)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_Item_Status";
                dbObject.Cmd.Parameters.Add("@ItemId", SqlDbType.Int).Value = id;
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
                queryResult.ErrorDesc ="";
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Sales.DAL.Item.ChangeStatus";
            }
            return queryResult;
        }

        public DataSet GetOpenCloseStocks(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Sales.USP_Item_GetOpenCloseStock";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.NVarChar).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.NVarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetItems(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_Item_SellAll";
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

        public DataTable GetItemsAvlQTY(string itemIds)
        {
            DataTable oDt = new DataTable();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_Item_GetAvailable";
                dbObject.Cmd.Parameters.Add("@ItemIds", SqlDbType.NVarChar).Value = itemIds;

                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDt);
            }
            catch (Exception ex)
            {
            }
            return oDt;
        }
    }
}

