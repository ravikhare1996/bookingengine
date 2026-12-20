using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Sales;
using ALNASA.PORTAL.DAL;

namespace ALNASA.PORTAL.BLL.Sales
{
    public class Item
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Item()
        {
            tables.Add(new BOL.Admin.Table("Sales", "tItems", "ItemId"));
        }

        public QueryResult Save(tItems item)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, item.ItemId);
            int userId = 0;
            if (item.ItemId <= 0) userId = item.CreatedBy; else userId = item.ModifiedBy.Value;

            queryResult = new DAL.Sales.Item().Save(item);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult SaveImage(int itemId, string itemImage,int userId)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, itemId);
        
            queryResult = new DAL.Sales.Item().SaveImage(itemId, itemImage);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, itemId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Sales.Item().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Sales.Item().Delete(id);
        }

        public QueryResult ChangeStatus(int id,bool status)
        {
            return new DAL.Sales.Item().ChangeStatus(id, status);
        }

        public DataSet GetItems(int companyId, string language)
        {
            return new DAL.Sales.Item().GetItems(companyId, language);
        }

        public DataTable GetItemsAvlQTY(string itemIds)
        {
            return new DAL.Sales.Item().GetItemsAvlQTY(itemIds);
        }
    }
}
