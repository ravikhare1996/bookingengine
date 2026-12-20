using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Finance;
using ALNASA.PORTAL.DAL; 


namespace ALNASA.PORTAL.BLL.Finance
{
    public class CostCenterGroup
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public CostCenterGroup()
        {
            tables.Add(new BOL.Admin.Table("FINANCE", "tCostCenterGroups", "CCGroupId"));
        }

        public QueryResult SaveGroup(tCostCenterGroups ccGroup)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, ccGroup.CCGroupId);
            int userId = 0;
            if (ccGroup.CCGroupId <= 0) userId = ccGroup.CreatedBy; else userId = ccGroup.ModifiedBy.Value;

            queryResult = new DAL.Finance.CostCenterGroup().SaveGroup(ccGroup);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult Delete(int Id)
        {
            return new DAL.Finance.CostCenterGroup().Delete(Id);
        }

        public QueryResult GetDataById(int Id)
        {
            return new DAL.Finance.CostCenterGroup().GetDataById(Id);
        }

        private List<CostCenterTree> costCenterList = new List<CostCenterTree>();
        int level = 1;
        public List<CostCenterTree> GetCostCenters(int companyId)
        {
            DataTable oDtGroup = new DataTable();
            DataTable oDtCostCenters = new DataTable();
            try
            {
                oDtGroup = new DAL.Finance.CostCenterGroup().GetCostCenterGroupList(companyId);
                oDtCostCenters = new DAL.Finance.CostCenterGroup().GetCostCenterList(companyId);
            }
            catch { }
            List<CostCenterTree> list = oDtGroup.ToList<CostCenterTree>();
            List<CostCenterTree> newlist = new List<CostCenterTree>();
            costCenterList = oDtCostCenters.ToList<CostCenterTree>();
            level = 1;
            AddDataToDataSet(list, 0, ref newlist);
            AddLedgerToDataSet(0, ref newlist);
            return newlist;
        }



        private void AddDataToDataSet(List<CostCenterTree> list, int parentId, ref List<CostCenterTree> newlist)
        {
            foreach (CostCenterTree lst in list.Where(p => p.ParentId == parentId))
            {
                if (!newlist.Contains(lst))
                {
                    newlist.Add(lst);
                    AddDataToDataSet(list, lst.Id, ref newlist);
                    AddLedgerToDataSet(lst.Id, ref newlist);
                }
            }

        }

        private void AddLedgerToDataSet(int parentId, ref List<CostCenterTree> newlist)
        {
            foreach (CostCenterTree lst in costCenterList.Where(p => p.ParentId == parentId))
            {
                if (!newlist.Contains(lst))
                {
                    lst.Id = lst.Id + ALNASA.PORTAL.Common.Settings.contantNumber;
                    newlist.Add(lst);
                }
            }
        }

    }
}
