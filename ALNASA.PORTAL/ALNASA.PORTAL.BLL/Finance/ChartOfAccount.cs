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
    public class ChartOfAccount
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public ChartOfAccount()
        {
            tables.Add(new BOL.Admin.Table("FINANCE", "tChartOfAccounts", "ChartId"));
        }

        public QueryResult SaveGroup(tChartOfAccounts chart)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, chart.ChartId);
            int userId = 0;
            if (chart.ChartId <= 0) userId = chart.CreatedBy; else userId = chart.ModifiedBy.Value;

            queryResult =  new DAL.Finance.ChartOfAccount().SaveGroup(chart);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult Delete(int Id)
        {
            return new DAL.Finance.ChartOfAccount().Delete(Id);
        }

        public QueryResult GetDataById(int Id)
        {
            return new DAL.Finance.ChartOfAccount().GetDataById(Id);
        }
        public QueryResult getChartByCode(int companyId, string chartCode)
        {
            return new DAL.Finance.ChartOfAccount().getChartByCode(companyId, chartCode);
        }

        private List<ChartTree> ledgersList = new List<ChartTree>();
        public List<ChartTree> getChartListByCode(int companyId, int parentChartId)
        {
            DataTable oDtChart = new DataTable();
            DataTable oDtLedgers = new DataTable();
            try
            {
                oDtChart = new DAL.Finance.ChartOfAccount().getChartListByCode(companyId, parentChartId).Tables[0];
                oDtLedgers = new DAL.Finance.Ledger().getLedgersByParentGroup(companyId, parentChartId).Tables[0];
            }
            catch { }
            List<ChartTree> list = oDtChart.ToList<ChartTree>();
            List<ChartTree> newlist = new List<ChartTree>();
            ledgersList = oDtLedgers.ToList<ChartTree>();
            AddDataToDataSet(list, parentChartId, ref newlist);
            AddLedgerToDataSet(parentChartId, ref newlist);
            if (companyId == 10)
            {
                if(newlist.Where(w => w.Name == "Income").Count()>0)
                    newlist.Where(w => w.Name == "Income").FirstOrDefault().Code = "5";
                if (newlist.Where(w => w.Name == "Expenses").Count() > 0)
                    newlist.Where(w => w.Name == "Expenses").FirstOrDefault().Code = "3";
                if (newlist.Where(w => w.Name == "Equity").Count() > 0)
                    newlist.Where(w => w.Name == "Equity").FirstOrDefault().Code = "4";
            }
            return newlist;
        }

        private void AddDataToDataSet(List<ChartTree> list, int parentId, ref List<ChartTree> newlist)
        {
            foreach (ChartTree lst in list.Where(p => p.ParentId == parentId))
            {
                if (!newlist.Contains(lst))
                {
                    newlist.Add(lst);
                    AddDataToDataSet(list, lst.Id, ref newlist);
                    AddLedgerToDataSet(lst.Id, ref newlist);
                }
            }

        }

        private void AddLedgerToDataSet(int parentId, ref List<ChartTree> newlist)
        {
            foreach (ChartTree lst in ledgersList.Where(p => p.ParentId == parentId))
            {
                if (!newlist.Contains(lst))
                {
                    lst.Id = lst.Id + ALNASA.PORTAL.Common.Settings.contantNumber;
                    newlist.Add(lst);
                }
            }
        }

        public string getLedgersByParentGroup(int companyId, int parentChartId)
        {
            try
            {
                DataSet oDs = new DAL.Finance.Ledger().getLedgersByParentGroup(companyId, parentChartId);
                StringBuilder strJson = new StringBuilder();
                foreach (DataRow oDr in oDs.Tables[0].Rows)
                {
                    string item = "{\"Id\":\"" + oDr["Id"].ToString() + "\",\"Code\":\"" + oDr["Code"].ToString() + "\",\"Name\":\"" + oDr["Name"].ToString() + "\",";
                    item += "\"ParentId\":\"" + oDr["ParentId"].ToString() + "\",\"AliasName\":\"" + oDr["AliasName"].ToString() + "\",\"IsCostCenter\":\"" + oDr["IsCostCenter"].ToString()+"\"}";
                    strJson.Append(item + ",");
                }
                return "[" + strJson.ToString().TrimEnd(',') + "]";
            }
            catch
            { }
            return "[]";
        }

        public string getSubChartById(int companyId, int parentChartId)
        {
            try
            {
                DataSet oDs = new DAL.Finance.ChartOfAccount().getSubChartById(companyId, parentChartId);
                StringBuilder strJson = new StringBuilder();
                foreach (DataRow oDr in oDs.Tables[0].Rows)
                {
                    string item = "{\"Id\":\"" + oDr["ChartId"].ToString() + "\",\"Code\":\"" + oDr["ChartCode"].ToString() + "\",\"Name\":\"" + oDr["ChartName"].ToString() + "\"}";
                    strJson.Append(item + ",");
                }
                return "[" + strJson.ToString().TrimEnd(',') + "]";
            }
            catch
            { }
            return "[]";
        }
    }
}
