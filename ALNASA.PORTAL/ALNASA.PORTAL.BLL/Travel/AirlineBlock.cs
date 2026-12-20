using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Travel;
using ALNASA.PORTAL.DAL;

namespace ALNASA.PORTAL.BLL.Travel
{
    public class AirlineBlock
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public AirlineBlock()
        {
            tables.Add(new BOL.Admin.Table("Travel", "tAirlineBlocks", "ABID"));
        }

        public QueryResult Save(tAirlineBlocks AirlineBlock)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, AirlineBlock.ABID);
            int userId = 0;
            userId = AirlineBlock.CreatedBy;

            queryResult = new DAL.Travel.AirlineBlock().Save(AirlineBlock);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Travel.AirlineBlock().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Travel.AirlineBlock().Delete(id);
        }

        public DataSet GetAirlineBlocks(int companyId, string language)
        {
            return new DAL.Travel.AirlineBlock().GetAirlineBlocks(companyId, language);
        }
    }
}
