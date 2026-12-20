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
    public class ItemCategory
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public ItemCategory()
        {
            tables.Add(new BOL.Admin.Table("Sales", "tItemCategorys", "ItemCategoryId"));
        }

        public QueryResult Save(tItemCategorys itemCategory)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, itemCategory.ItemCategoryId);
            int userId = 0;
            if (itemCategory.ItemCategoryId <= 0) userId = itemCategory.CreatedBy; else userId = itemCategory.ModifiedBy.Value;

            queryResult = new DAL.Sales.ItemCategory().Save(itemCategory);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Sales.ItemCategory().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Sales.ItemCategory().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Sales.ItemCategory().ChangeStatus(id, status);
        }

        public DataSet GetItemCategorys(int companyId, string language)
        {
            return new DAL.Sales.ItemCategory().GetItemCategorys(companyId, language);
        }
    }
}
