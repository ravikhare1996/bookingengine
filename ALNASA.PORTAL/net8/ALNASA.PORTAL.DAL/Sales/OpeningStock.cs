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
    public class OpeningStock
    {
        
        DBObject dbObject = null;
        public OpeningStock()
        { dbObject = new DBObject(); }

        public QueryResult GetItemOpeningStock(int companyId,string language)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_ItemsOpeningStock_Get";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                List<tItemsOpeningStock> item = oDs.Tables[0].ToList<tItemsOpeningStock>();
                queryResult.OtherData = item;
                queryResult.OtherData1 = oDs;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.Item.GetItemOpeningStock";
            }
            return queryResult;
        }

        public QueryResult SaveItemOpeningStock(List<tItemsOpeningStock> openingStocks)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;

                dbObject.beginTrans();

                foreach (tItemsOpeningStock openingStock in openingStocks)
                {
                    dbObject.Cmd.CommandText = "Sales.USP_ItemsOpeningStock_Save";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@IOSID", SqlDbType.Int).Value = openingStock.IOSID;
                    dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = openingStock.CompanyId;
                    dbObject.Cmd.Parameters.Add("@ItemId", SqlDbType.NVarChar).Value = openingStock.ItemId;
                    dbObject.Cmd.Parameters.Add("@Quantity", SqlDbType.NVarChar).Value = openingStock.Quantity;
                    dbObject.Cmd.Parameters.Add("@Price", SqlDbType.NVarChar).Value = openingStock.Price;
                    dbObject.Cmd.Parameters.Add("@Total", SqlDbType.NVarChar).Value = openingStock.Total;
                    dbObject.Cmd.Parameters.Add("@Flag", SqlDbType.NVarChar).Value = openingStock.Flag;
                    dbObject.Cmd.ExecuteNonQuery();
                }
                queryResult.ErrorNo = 0;
                
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Sales.DAL.Item.Save";
            }
            return queryResult;
        }
    }
}
