using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Finance;
using ALNASA.PORTAL.BOL.Resources;


namespace ALNASA.PORTAL.BLL.Finance
{
    public class Reports
    {

        private List<tChartBalances> ledgersList = new List<tChartBalances>();
        private List<tChartBalances> referencelist = new List<tChartBalances>();
        private List<tChartBalances> deletionlist = new List<tChartBalances>();
        private List<tChartBalances> additionlist = new List<tChartBalances>();
        private int OrderId = 0;
        public List<tChartBalances> getTrailBalanceByCharts(int companyId, int finYearId, int level, int maxLevel, string lang, string fromDate, string toDate)
        {
            DataTable oDtChart = new DataTable();
            DataTable oDtLedgers = new DataTable();
            tChartBalances totalChart = new tChartBalances();
            try
            {
                DataSet oDs = new DAL.Finance.Reports().getTrailBalanceByCharts(companyId, finYearId, 0, lang, fromDate, toDate);
                oDtChart = oDs.Tables[0];
                oDtLedgers = new DAL.Finance.Reports().getTrailBalanceByLedgers(companyId, finYearId, fromDate, toDate).Tables[0];
                UpdateChartBalances(ref oDtChart, ref oDtLedgers, maxLevel);
                totalChart.OrderId = 999999996;
                totalChart.Id = -1;
                totalChart.Name = Labels_Finance.Total;
                DataRow oDrTotal = oDs.Tables[1].Rows[0];
                totalChart.OBDebit = Convert.ToDecimal(oDrTotal["OBDebit"]);
                totalChart.OBCredit = Convert.ToDecimal(oDrTotal["OBCredit"]);
                totalChart.Debit = Convert.ToDecimal(oDrTotal["Debit"]);
                totalChart.Credit = Convert.ToDecimal(oDrTotal["Credit"]);
                decimal sumDebit = 0;
                decimal sumCredit = 0;
                foreach (DataRow oDr in oDtChart.Select("ChartLevel=1"))
                {
                    sumDebit += Convert.ToDecimal(oDr["CBDebit"]);
                    sumCredit += Convert.ToDecimal(oDr["CBCredit"]);
                }
                totalChart.CBDebit = sumDebit;
                totalChart.CBCredit = sumCredit;
            }
            catch (Exception ex)
            {
                string error = ex.Message;
            }
            List<tChartBalances> chartlist = oDtChart.ToList<tChartBalances>();
            List<tChartBalances> newChartlist = new List<tChartBalances>();
            ledgersList = oDtLedgers.ToList<tChartBalances>();
            OrderId = 0;
            AddDataToDataSet(chartlist, 0, ref newChartlist);
            //if (level == 0)
            //{
            //    AddDataToDataSet(chartlist, 0, ref newChartlist);
            //}
            //else
            //{
            //    newChartlist = chartlist;
            //    foreach (tChartBalances lst in ledgersList.Where(p => p.ChartLevel == level))
            //    {
            //        if (!newChartlist.Contains(lst))
            //        {
            //            lst.Id = lst.Id + ALNASA.PORTAL.Common.Settings.contantNumber;
            //            newChartlist.Add(lst);
            //        }
            //    }
            //}
            newChartlist.Add(totalChart);
            //if (companyId >= 10)
            //{
            //    newChartlist.Where(w => w.Name == "Income").FirstOrDefault().Code = "5";
            //    newChartlist.Where(w => w.Name == "Expenses").FirstOrDefault().Code = "3";
            //    newChartlist.Where(w => w.Name == "Equity").FirstOrDefault().Code = "4";
            //}
            if (level == 0) return newChartlist;
            else return newChartlist.Where(w => w.ChartLevel <= level).OrderBy(o => o.OrderId).ToList();
        }

        public void RemoveChildItems(int id)
        {
            var childItems = referencelist.Where(w => w.ParentId == id);
            foreach (tChartBalances item in childItems)
            {
                RemoveChildItems(item.Id);
                deletionlist.Add(item);
            }
        }

        public void AddChildItems(int id)
        {
            var childItems = referencelist.Where(w => w.ParentId == id);
            foreach (tChartBalances item in childItems)
            {
                additionlist.Add(item);
                AddChildItems(item.Id);
                
            }
        }

        public void UpdateChartBalances(ref DataTable oDtChart, ref DataTable oDtLedgers, int level)
        {
            decimal OBDebit = 0;
            decimal OBCredit = 0;
            decimal Debit = 0;
            decimal Credit = 0;
            decimal CBDebit = 0;
            decimal CBCredit = 0;
            //set the level for groups
            int cntLevel = 0;
            foreach (DataRow oDr in oDtChart.Select("ParentId=0"))
            {
                oDr["ChartLevel"] = "1";
            }
            for (int lvl = 1; lvl < 10; lvl++)
            {
                foreach (DataRow oDr in oDtChart.Select("ChartLevel=" + lvl.ToString()))
                {
                    foreach (DataRow oDrL in oDtLedgers.Select("ParentId=" + oDr["Id"].ToString()))
                    {
                        oDrL["ChartLevel"] = (lvl + 1);
                    }
                }
            }
            //calculate sum
            for (int i = level - 1; i > 0; i--)
            {
                DataRow[] lstRow = oDtChart.Select("ChartLevel=" + (i));
                if (i == level - 1)
                {
                    foreach (DataRow oDr in lstRow)
                    {
                        OBDebit = 0;
                        OBCredit = 0;
                        Debit = 0;
                        Credit = 0;
                        CBDebit = 0;
                        CBCredit = 0;
                        DataRow[] lstLedRow = oDtLedgers.Select("ParentID=" + oDr["ChartId"].ToString());
                        foreach (DataRow oDrL in lstLedRow)
                        {
                            OBDebit += Convert.ToDecimal(oDrL["OBDebit"]);
                            OBCredit += Convert.ToDecimal(oDrL["OBCredit"]);
                            Debit += Convert.ToDecimal(oDrL["Debit"]);
                            Credit += Convert.ToDecimal(oDrL["Credit"]);
                            CBDebit += Convert.ToDecimal(oDrL["CBDebit"]);
                            CBCredit += Convert.ToDecimal(oDrL["CBCredit"]);
                        }
                        oDr["OBDebit"] = OBDebit;
                        oDr["OBCredit"] = OBCredit;
                        oDr["Debit"] = Debit;
                        oDr["Credit"] = Credit;
                        oDr["CBDebit"] = CBDebit - CBCredit > 0 ? CBDebit - CBCredit : 0;
                        oDr["CBCredit"] = CBDebit - CBCredit < 0 ? Math.Abs(CBDebit - CBCredit) : 0;
                    }
                }
                else
                {
                    foreach (DataRow oDr in lstRow)
                    {
                        OBDebit = 0;
                        OBCredit = 0;
                        Debit = 0;
                        Credit = 0;
                        CBDebit = 0;
                        CBCredit = 0;
                        DataRow[] lstNxtRow = oDtChart.Select("ParentID=" + oDr["ChartId"].ToString());
                        foreach (DataRow oDrL in lstNxtRow)
                        {
                            OBDebit += Convert.ToDecimal(oDrL["OBDebit"]);
                            OBCredit += Convert.ToDecimal(oDrL["OBCredit"]);
                            Debit += Convert.ToDecimal(oDrL["Debit"]);
                            Credit += Convert.ToDecimal(oDrL["Credit"]);
                            CBDebit += Convert.ToDecimal(oDrL["CBDebit"]);
                            CBCredit += Convert.ToDecimal(oDrL["CBCredit"]);
                        }
                        //if any ledgers created at odd levels
                        DataRow[] lstLedRow = oDtLedgers.Select("ParentID=" + oDr["ChartId"].ToString());
                        foreach (DataRow oDrL in lstLedRow)
                        {
                            OBDebit += Convert.ToDecimal(oDrL["OBDebit"]);
                            OBCredit += Convert.ToDecimal(oDrL["OBCredit"]);
                            Debit += Convert.ToDecimal(oDrL["Debit"]);
                            Credit += Convert.ToDecimal(oDrL["Credit"]);
                            CBDebit += Convert.ToDecimal(oDrL["CBDebit"]);
                            CBCredit += Convert.ToDecimal(oDrL["CBCredit"]);
                        }
                        oDr["OBDebit"] = OBDebit;
                        oDr["OBCredit"] = OBCredit;
                        oDr["Debit"] = Debit;
                        oDr["Credit"] = Credit;
                        oDr["CBDebit"] = CBDebit - CBCredit > 0 ? CBDebit - CBCredit : 0;
                        oDr["CBCredit"] = CBDebit - CBCredit < 0 ? Math.Abs(CBDebit - CBCredit) : 0;
                    }
                }
            }
        }
        public List<tCostCenterBalances> GetCostCenterBalances(int companyId, int finYearId, int level, int userId)
        {
            DataTable oDtChart = new DataTable();
            DataTable oDtLedgers = new DataTable();
            tCostCenterBalances totalBalances = new tCostCenterBalances();
            DataTable oDt = new DAL.Finance.Reports().GetCostCenterBalances(companyId, finYearId, level, userId);
            List<tCostCenterBalances> ccBalances = oDt.ToList<tCostCenterBalances>();
            decimal totalDebit = 0;
            decimal totalCredit = 0;
            foreach (tCostCenterBalances ccBalance in ccBalances)
            {
                if (ccBalance.Level == level)
                {
                    totalDebit += totalDebit + ccBalance.Debit;
                    totalCredit += totalCredit + ccBalance.Credit;
                }
                if (ccBalance.Type == 2)
                {
                    ccBalance.ID = ccBalance.ID + ALNASA.PORTAL.Common.Settings.contantNumber;
                }
            }

            List<tCostCenterBalances> newChartlist = new List<tCostCenterBalances>();
            if (level == 0)
            {
                AddCostCenterGroupToDataSet(ccBalances, 0, ref newChartlist);
            }
            else
            {
                newChartlist = ccBalances;
            }

            totalBalances.ID = -1;
            totalBalances.Level = 0;
            totalBalances.Debit = totalDebit;
            totalBalances.Credit = totalCredit;
            totalBalances.Balance = Math.Abs(totalDebit - totalCredit);
            totalBalances.BalanceType = "Dr";
            if ((totalDebit - totalCredit) < 0) totalBalances.BalanceType = "Cr";
            newChartlist.Add(totalBalances);
            return newChartlist;
        }

        private void AddDataToDataSet(List<tChartBalances> chartlist, int parentId, ref List<tChartBalances> newChartlist)
        {
            foreach (tChartBalances lst in chartlist.Where(p => p.ParentId == parentId))
            {
                if (!newChartlist.Contains(lst))
                {
                    OrderId += 1;
                    lst.OrderId = OrderId;
                    newChartlist.Add(lst);
                    AddLedgerToDataSet(lst.Id, ref newChartlist);
                    AddDataToDataSet(chartlist, lst.Id, ref newChartlist);
                }
            }
        }

        private void AddLedgerToDataSet(int parentId, ref List<tChartBalances> newChartlist)
        {
            foreach (tChartBalances lst in ledgersList.Where(p => p.ParentId == parentId))
            {
                if (!newChartlist.Contains(lst))
                {
                    OrderId += 1;
                    lst.OrderId = OrderId;
                    lst.Id = lst.Id + ALNASA.PORTAL.Common.Settings.contantNumber;
                    newChartlist.Add(lst);
                }
            }
        }

        private void AddCostCenterGroupToDataSet(List<tCostCenterBalances> chartlist, int parentId, ref List<tCostCenterBalances> newChartlist)
        {
            foreach (tCostCenterBalances lst in chartlist.Where(p => p.ParentId == parentId))
            {
                if (!newChartlist.Contains(lst))
                {
                    newChartlist.Add(lst);
                    AddCostCenterToDataSet(chartlist, lst.ID, ref newChartlist);
                    AddCostCenterGroupToDataSet(chartlist, lst.ID, ref newChartlist);
                }
            }
        }

        private void AddCostCenterToDataSet(List<tCostCenterBalances> chartlist, int parentId, ref List<tCostCenterBalances> newChartlist)
        {
            foreach (tCostCenterBalances lst in chartlist.Where(p => p.ParentId == parentId && p.Type == 2))
            {
                if (!newChartlist.Contains(lst))
                {
                    newChartlist.Add(lst);
                }
            }
        }

        public List<tChartBalances> getTrailBalanceByLedgers(int companyId, int finYearId, string fromDate, string toDate)
        {
            DataTable oDtLedgers = new DataTable();
            tChartBalances totalChart = new tChartBalances();
            List<tChartBalances> ledgersList = new List<tChartBalances>();
            try
            {
                DataSet oDs = new DAL.Finance.Reports().getTrailBalanceByLedgers(companyId, finYearId, fromDate, toDate);
                oDtLedgers = oDs.Tables[0];
                totalChart.Id = -1;
                totalChart.Name = Labels_Finance.Total;
                DataRow oDrTotal = oDs.Tables[1].Rows[0];
                totalChart.OBDebit = Convert.ToDecimal(oDrTotal["OBDebit"]);
                totalChart.OBCredit = Convert.ToDecimal(oDrTotal["OBCredit"]);
                totalChart.Debit = Convert.ToDecimal(oDrTotal["Debit"]);
                totalChart.Credit = Convert.ToDecimal(oDrTotal["Credit"]);
                totalChart.CBDebit = Convert.ToDecimal(oDrTotal["CBDebit"]);
                totalChart.CBCredit = Convert.ToDecimal(oDrTotal["CBCredit"]);
                ledgersList = oDtLedgers.ToList<tChartBalances>();
                ledgersList.Add(totalChart);
            }
            catch { }

            return ledgersList;
        }

        public DataSet LedgerRPT(int userId, int finYearId, int LedgerId, int branchId, int divisionId, string fromDate, string toDate, int withPreviousBalance, int employeeId, int vehicleId)
        {
            return new DAL.Finance.Reports().LedgerRPT(userId, finYearId, LedgerId, branchId, divisionId, fromDate, toDate, withPreviousBalance, employeeId, vehicleId);
        }

        public DataSet LedgerBranchRPT(int finYearId, int LedgerId, int BranchId, string fromDate, string toDate)
        {
            return new DAL.Finance.Reports().LedgerBranchRPT(finYearId, LedgerId, BranchId, fromDate, toDate);
        }

        public DataSet LedgerCompleteRPT(int userId, int finYearId, int ChartId, int BranchId, int DivisionId, string fromDate, string toDate)
        {
            return new DAL.Finance.Reports().LedgerCompleteRPT(userId, finYearId, ChartId, BranchId, DivisionId, fromDate, toDate);
        }

        public DataSet LedgerBalanceRPT(int finYearId, string fromDate, string toDate)
        {
            return new DAL.Finance.Reports().LedgerBalanceRPT(finYearId, fromDate, toDate);
        }

        public DataSet BalanceSheetRPT(int userId, int companyId, int finYearId, int level, string lang)
        {
            return new DAL.Finance.Reports().BalanceSheetRPT(userId, companyId, finYearId, level, lang);
        }

        public QueryResult BalanceSheetRPT(int userId, int companyId, int finYearId, int level, int maxLevel, string lang, string fromDate, string toDate)
        {
            var chartList = getTrailBalanceByCharts(companyId, finYearId, 0, maxLevel, lang, fromDate, toDate);

            var assetItem = chartList.Where(w => w.ChartLevel == 1 && w.Code == "1").Single();
            var liabilitiesItem = chartList.Where(w => w.ChartLevel == 1 && w.Code == "2").Single();
            var equityItem = chartList.Where(w => w.ChartLevel == 1 && w.Code == "5").Single();
            var incomeItem = chartList.Where(w => w.ChartLevel == 1 && w.Code == "3").Single();
            var expenseItem = chartList.Where(w => w.ChartLevel == 1 && w.Code == "4").Single();
            var totalItem = chartList.Where(w => w.Id == -1).Single();

            if (companyId >= 10)
            {
                equityItem = chartList.Where(w => w.ChartLevel == 1 && w.Code == "3").Single();
                incomeItem = chartList.Where(w => w.ChartLevel == 1 && w.Code == "4").Single();
                expenseItem = chartList.Where(w => w.ChartLevel == 1 && w.Code == "5").Single();
            }


            //DataSet oDs = new DAL.Sales.Item().GetOpenCloseStocks(companyId, lang);
            //referencelist = chartList;
            ////Assets
            //additionlist.Clear();
            //additionlist.Add(assetItem);
            //AddChildItems(assetItem.Id);
            //int counter = -999900000;
            List<tChartBalances> assetsList = additionlist.ToList<tChartBalances>();
            //tChartBalances newItem = new tChartBalances();
            //newItem.OrderId = counter;
            //newItem.Id = counter;
            //newItem.ParentId = assetItem.Id;
            //newItem.isLedger = false;
            //newItem.Code = "";
            //newItem.Name = "Closing Stock";
            //newItem.ChartLevel = 2;
            //decimal totalClosingStock = 0;
            //foreach (DataRow oDr in oDs.Tables[1].Rows)
            //{
            //    totalClosingStock += Convert.ToDecimal(oDr["Total"].ToString());
            //}
            //newItem.CBDebit = totalClosingStock;
            //assetsList.Add(newItem);
            //assetsList.Where(w => w.Id == assetItem.Id).FirstOrDefault().CBDebit += totalClosingStock;

            //Liabilities
            additionlist.Clear();
            additionlist.Add(liabilitiesItem);
            AddChildItems(liabilitiesItem.Id);
            List<tChartBalances> liabilitiesList = additionlist.ToList<tChartBalances>();


            ////fix the cb 
            //foreach (tChartBalances item in assetsList)
            //{
            //    item.CBDebit = item.CBDebit - item.CBCredit;
            //}
            foreach (tChartBalances item in liabilitiesList)
            {
                item.CBCredit = item.CBCredit - item.CBDebit;
            }

            QueryResult queryResult = new QueryResult();
            if (level == 0)
            {
                queryResult.OtherData1 = liabilitiesList;
                queryResult.OtherData2 = assetsList;
            }
            else
            {
                queryResult.OtherData1 = liabilitiesList.Where(w => w.ChartLevel <= level).ToList();
                queryResult.OtherData2 = assetsList.Where(w => w.ChartLevel <= level).ToList();
            }
            return queryResult;
        }

        public DataSet IncomeSheetRPT(int userId, int companyId, int finYearId, int level, string lang, bool hasZeroTrans)
        {
            return new DAL.Finance.Reports().IncomeSheetRPT(userId, companyId, finYearId, level, lang, hasZeroTrans);
        }

        public List<tChartBalances> IncomeStatementRPT(int userId, int companyId, int finYearId, int level, int maxLevel, string lang, string fromDate, string toDate)
        {
            var chartList = getTrailBalanceByCharts(companyId, finYearId, 0, maxLevel, lang, fromDate, toDate);

            var assetItem = chartList.Where(w => w.ChartLevel == 1 && w.Code == "1").Single();
            var liabilitiesItem = chartList.Where(w => w.ChartLevel == 1 && w.Code == "2").Single();
            var equityItem = chartList.Where(w => w.ChartLevel == 1 && w.Code == "5").Single();
            var incomeItem = chartList.Where(w => w.ChartLevel == 1 && w.Code == "3").Single();
            var expenseItem = chartList.Where(w => w.ChartLevel == 1 && w.Code == "4").Single();
            var totalItem = chartList.Where(w => w.Id == -1).Single();

            if (companyId >= 7)
            {
                equityItem = chartList.Where(w => w.ChartLevel == 1 && w.Code == "3").Single();
                incomeItem = chartList.Where(w => w.ChartLevel == 1 && w.Code == "4").Single();
                expenseItem = chartList.Where(w => w.ChartLevel == 1 && w.Code == "5").Single();
            }

            //remove assets, liabilities & equity children
            referencelist = chartList;
            deletionlist.Clear();
            RemoveChildItems(assetItem.Id);
            RemoveChildItems(liabilitiesItem.Id);
            RemoveChildItems(equityItem.Id);
            foreach (tChartBalances item in deletionlist)
            {
                chartList.Remove(item);
            }

            decimal incomeValue = 0;
            decimal expenseValue = 0;
            tChartBalances diffIncomeExpense = new tChartBalances();
            diffIncomeExpense.OrderId = 999999998;
            diffIncomeExpense.Id = 999999998;
            diffIncomeExpense.isLedger = true;
            diffIncomeExpense.Code = "";
            diffIncomeExpense.Name = "Profit/Loss";
            if (incomeItem.CBDebit > 0) incomeValue += incomeItem.CBDebit;
            if (incomeItem.CBCredit > 0) incomeValue += incomeItem.CBCredit * -1;
            if (expenseItem.CBDebit > 0) expenseValue += expenseItem.CBDebit;
            if (expenseItem.CBCredit > 0) expenseValue += expenseItem.CBCredit * -1;
            //if ((incomeValue - expenseValue) > 0) diffIncomeExpense.CBDebit = (incomeValue - expenseValue);
            //else diffIncomeExpense.CBCredit = Math.Abs(incomeValue - expenseValue);
            diffIncomeExpense.CBCredit = Math.Abs(incomeValue + expenseValue);

            chartList.Add(diffIncomeExpense);

            chartList.Remove(assetItem);
            chartList.Remove(liabilitiesItem);
            chartList.Remove(equityItem);
            chartList.Remove(totalItem);

            if (level == 0) return chartList;
            else return chartList.Where(w => w.ChartLevel <= level).OrderBy(o => o.OrderId).ToList();
        }

        public QueryResult ProfitLossRPT(int userId, int companyId, int finYearId, int level, int maxLevel, string lang, string fromDate, string toDate)
        {
            var chartList = getTrailBalanceByCharts(companyId, finYearId, 0, maxLevel, lang, fromDate, toDate);
            var qryResult = new Admin.Company().GetSettings(companyId);
            BOL.Admin.tCompanySettings companySettings = (BOL.Admin.tCompanySettings)qryResult.OtherData;
            var incomeItem = chartList.Where(w => w.ChartLevel == 1 && w.Code == "3").Single();
            var expenseItem = chartList.Where(w => w.ChartLevel == 1 && w.Code == "4").Single();
            var totalItem = chartList.Where(w => w.Id == -1).Single();

            if (companyId >= 0)
            {
                incomeItem = chartList.Where(w => w.ChartLevel == 1 && w.Code == "4").Single();
                expenseItem = chartList.Where(w => w.ChartLevel == 1 && w.Code == "5").Single();
            }

            //DataSet oDs = new DAL.Sales.Item().GetOpenCloseStocks(companyId, lang);
            referencelist = chartList;
            //Income
            additionlist.Clear();
            additionlist.Add(incomeItem);
            AddChildItems(incomeItem.Id);
            int counter = -999900000;
            List<tChartBalances> incomeList = additionlist.ToList<tChartBalances>();
            tChartBalances newItem = new tChartBalances();
            newItem.OrderId = counter;
            newItem.Id = counter;
            newItem.ParentId = incomeItem.Id;
            newItem.isLedger = false;
            newItem.Code = "";
            newItem.Name = "Closing Stock";
            newItem.ChartLevel = 2;
            incomeList.Add(newItem);
            int closingStockId = counter;
            decimal totalClosingStock = 0;
            //foreach (DataRow oDr in oDs.Tables[1].Rows)
            //{
            //    counter = counter - 1;
            //    newItem = new tChartBalances();
            //    newItem.OrderId = counter;
            //    newItem.Id = counter;
            //    newItem.ParentId = closingStockId;
            //    newItem.isLedger = true;
            //    newItem.Code = "";
            //    newItem.Name = oDr["ItemName"].ToString() + " - " + oDr["ItemCode"].ToString();
            //    newItem.CBCredit = Convert.ToDecimal(oDr["Total"].ToString());
            //    newItem.ChartLevel = 3;
            //    incomeList.Add(newItem);
            //    totalClosingStock += newItem.CBCredit;
            //}
            incomeList.Where(w => w.Id == closingStockId).Single().CBCredit = totalClosingStock;
            incomeList.Where(w => w.Id == incomeItem.Id).Single().CBCredit += totalClosingStock;

            //expenses
            counter = -990000000;
            additionlist.Clear();
            additionlist.Add(expenseItem);
            newItem = new tChartBalances();
            newItem.OrderId = counter;
            newItem.Id = counter;
            newItem.isLedger = false;
            newItem.ParentId = expenseItem.Id;
            newItem.Code = "";
            newItem.Name = "Opening Stock";
            newItem.ChartLevel = 2;
            additionlist.Add(newItem);
            int openingStockId = counter;
            decimal totalOpeningStock = 0;
            //foreach (DataRow oDr in oDs.Tables[0].Rows)
            //{
            //    counter = counter - 1;
            //    newItem = new tChartBalances();
            //    newItem.OrderId = counter;
            //    newItem.Id = counter;
            //    newItem.ParentId = openingStockId;
            //    newItem.isLedger = true;
            //    newItem.Code = "";
            //    newItem.Name = oDr["ItemName"].ToString() + " - " + oDr["ItemCode"].ToString();
            //    newItem.CBDebit = Convert.ToDecimal(oDr["Total"].ToString());
            //    newItem.ChartLevel = 3;
            //    additionlist.Add(newItem);
            //    totalOpeningStock += newItem.CBDebit;
            //}
            AddChildItems(expenseItem.Id);
            List<tChartBalances> expenseList = additionlist.ToList<tChartBalances>();
            expenseList.Where(w => w.Id == openingStockId).FirstOrDefault().CBDebit = totalOpeningStock;
            expenseList.Where(w => w.Id == expenseItem.Id).FirstOrDefault().CBDebit += totalOpeningStock;

            
            decimal incomeValue = 0;
            decimal expenseValue = 0;
            tChartBalances netProfitLoss = new tChartBalances();
            netProfitLoss.OrderId = 999999998;
            netProfitLoss.Id = 999999998;
            netProfitLoss.isLedger = true;
            netProfitLoss.Code = "";
            netProfitLoss.Name = "Profit/Loss";
            tChartBalances grossProfitLossI = new tChartBalances();
            grossProfitLossI.OrderId = 999999997;
            grossProfitLossI.Id = 999999997;
            grossProfitLossI.isLedger = true;
            grossProfitLossI.Code = "";
            tChartBalances grossProfitLossE = new tChartBalances();
            grossProfitLossE.OrderId = 999999996;
            grossProfitLossE.Id = 999999996;
            grossProfitLossE.isLedger = true;
            grossProfitLossE.Code = "";
            if (incomeItem.CBDebit > 0) incomeValue += incomeItem.CBDebit;
            if (incomeItem.CBCredit > 0) incomeValue += incomeItem.CBCredit * -1;
            if (expenseItem.CBDebit > 0) expenseValue += expenseItem.CBDebit;
            if (expenseItem.CBCredit > 0) expenseValue += expenseItem.CBCredit * -1;

            decimal totalProfitLoss = incomeValue + expenseValue;


            //gross profit
            decimal indirectExpenses = expenseList.Where(w => w.Id == companySettings.IndirectExpensesGroupId).Single().CBDebit;
            decimal grossProfit = 0;
            grossProfit = indirectExpenses - Math.Abs(totalProfitLoss);

            if (grossProfit < 0)
            {
                grossProfitLossE.Name = "Gross Loss B/F";
                grossProfitLossE.CBDebit = Math.Abs(grossProfit);
                expenseList.Add(grossProfitLossE);
            }
            else
            {
                grossProfitLossE.Name = "Gross Profit C/O";
                grossProfitLossE.CBDebit = Math.Abs(grossProfit);
                expenseList.Add(grossProfitLossE);
                expenseList.Where(w => w.Id == expenseItem.Id).FirstOrDefault().CBDebit += Math.Abs(grossProfit);

                grossProfitLossI.Name = "Gross Loss C/0";
                grossProfitLossI.CBCredit = Math.Abs(grossProfit);
                incomeList.Add(grossProfitLossI);
                incomeList.Where(w => w.Id == incomeItem.Id).FirstOrDefault().CBCredit += Math.Abs(grossProfit);
            }


            if (grossProfit < 0)
            {
               
            }
            else
            {
                grossProfitLossI.Name = "Gross Profit B/F";
                grossProfitLossI.CBCredit = Math.Abs(grossProfit);
                incomeList.Add(grossProfitLossI);
            }
            

            //if (totalProfitLoss > 0)
            //{
            //    netProfitLoss.CBCredit = Math.Abs(totalProfitLoss);
            //    netProfitLoss.Name = "Nett Loss";

            //    incomeList.Add(netProfitLoss);
            //    //incomeList.Where(w => w.Id == incomeItem.Id).FirstOrDefault().CBCredit += Math.Abs(totalProfitLoss);
            //}
            //else
            //{
            //    netProfitLoss.CBDebit = Math.Abs(totalProfitLoss);
            //    netProfitLoss.Name = "Nett Profit";
            //    grossProfit = indirectExpenses + Math.Abs(totalProfitLoss);

            //    grossProfitLossE.Name = "Gross Profit C/O";
            //    grossProfitLossE.CBDebit = grossProfit;
            //    expenseList.Add(grossProfitLossE);

            //    grossProfitLossI.Name = "Gross Profit B/F";
            //    grossProfitLossI.CBCredit = grossProfit;
            //    incomeList.Add(grossProfitLossI);

            //    expenseList.Add(netProfitLoss);
            //    //expenseList.Where(w => w.Id == expenseItem.Id).FirstOrDefault().CBDebit += Math.Abs(totalProfitLoss);
            //}

            //indirect expenses
            counter = -999900000;
            additionlist.Clear();
            List<tChartBalances> indirectExpenseList = new List<tChartBalances>();
            var indirectExpense = expenseList.Where(w => w.Id == companySettings.IndirectExpensesGroupId).Single();
            if (grossProfit < 0)
            {
                indirectExpenseList.Add(grossProfitLossE);
            }
            if (companySettings.IndirectExpensesGroupId != 0)
            {
                additionlist.Add(indirectExpense);
                AddChildItems(companySettings.IndirectExpensesGroupId);
                indirectExpenseList = additionlist.ToList<tChartBalances>();

                expenseList.Where(w => w.Id == expenseItem.Id).FirstOrDefault().CBDebit -= (Math.Abs(indirectExpense.CBDebit)- Math.Abs(indirectExpense.CBCredit));
            }
            tChartBalances expense2Total = new tChartBalances();
            expense2Total.OrderId = 999999994;
            expense2Total.Id = 999999994;
            expense2Total.isLedger = true;
            expense2Total.Code = "";
            expense2Total.Name = "Total";
            expense2Total.CBDebit = indirectExpense.CBDebit- indirectExpense.CBCredit;
            if (grossProfit < 0)
            {
                expense2Total.CBDebit = indirectExpense.CBDebit - indirectExpense.CBCredit + Math.Abs(grossProfit);
            }
            //remove indirect expenses from expenses list
            foreach (tChartBalances item in indirectExpenseList)
            {
                expenseList.Remove(expenseList.Where(w => w.Id == item.Id).Single());
            }
            indirectExpenseList.Add(expense2Total);

            //income 2
            List<tChartBalances> incomeList2 = new List<tChartBalances>();
            if (grossProfit > 0) {
                incomeList2.Add(grossProfitLossI);
            }
            if (totalProfitLoss > 0)
            {
                netProfitLoss.CBCredit = Math.Abs(totalProfitLoss);
                netProfitLoss.Name = "Nett Loss";

                incomeList2.Add(netProfitLoss);
            }
            tChartBalances income2Total = new tChartBalances();
            income2Total.OrderId = 999999993;
            income2Total.Id = 999999993;
            income2Total.isLedger = true;
            income2Total.Code = "";
            income2Total.Name = "Total";
            if (grossProfit > 0)
            {
                income2Total.CBCredit = Math.Abs(totalProfitLoss) + Math.Abs(grossProfit);
            }
            else {
                income2Total.CBCredit = Math.Abs(totalProfitLoss);
            }
            incomeList2.Add(income2Total);

            //fix the cb 
            foreach (tChartBalances item in expenseList) {
                item.CBDebit = item.CBDebit - item.CBCredit;
            }
            foreach (tChartBalances item in incomeList)
            {
                item.CBCredit = item.CBCredit - item.CBDebit;
            }
            foreach (tChartBalances item in indirectExpenseList)
            {
                item.CBCredit = item.CBDebit - item.CBDebit;
            }
            foreach (tChartBalances item in incomeList2)
            {
                item.CBCredit = item.CBCredit - item.CBDebit;
            }

            QueryResult queryResult = new QueryResult();
            if (level == 0) {
                queryResult.OtherData1 = expenseList;
                queryResult.OtherData2 = incomeList;
                queryResult.OtherData3 = indirectExpenseList;
                queryResult.OtherData4 = incomeList2;
            }
            else {
                queryResult.OtherData1 = expenseList.Where(w => w.ChartLevel <= level).ToList();
                queryResult.OtherData2 = incomeList.Where(w => w.ChartLevel <= level).ToList();
            }
            return queryResult;
        }

        public DataSet OrderInvoice(int orderid)
        {
            return new DAL.Finance.Reports().OrderInvoice(orderid);
        }

        public DataTable GetDimensionNames(int branchId, int divisionId, int employeeId, int vehicleId)
        {
            return new DAL.Finance.Reports().GetDimensionNames(branchId, divisionId, employeeId, vehicleId);
        }

        public List<tChartBalances> getCostCenterBalanceByCharts(int companyId, int finYearId, int level, int maxLevel, string lang)
        {
            DataTable oDtChart = new DataTable();
            DataTable oDtLedgers = new DataTable();
            tChartBalances totalChart = new tChartBalances();
            try
            {
                DataSet oDs = new DAL.Finance.Reports().getCostCenterBalanceByCharts(companyId, finYearId, lang);
                oDtChart = oDs.Tables[0];
                oDtLedgers = new DAL.Finance.Reports().getCostCenterBalanceByCostCenter(companyId, finYearId, lang).Tables[0];
                UpdateCostCenterChartBalances(ref oDtChart, ref oDtLedgers, maxLevel);
                totalChart.OrderId = 999999996;
                totalChart.Id = -1;
                totalChart.Name = Labels_Finance.Total;
                DataRow oDrTotal = oDs.Tables[1].Rows[0];
                totalChart.Debit = Convert.ToDecimal(oDrTotal["SumOfDebit"]);
                totalChart.Credit = Convert.ToDecimal(oDrTotal["SumOfCredit"]);
                totalChart.CBDebit = Math.Abs(totalChart.Debit - totalChart.Credit);
                totalChart.Code = (totalChart.Debit - totalChart.Credit) > 0 ? "Dr" : "Cr";
            }
            catch (Exception ex) { }
            List<tChartBalances> chartlist = oDtChart.ToList<tChartBalances>();
            List<tChartBalances> newChartlist = new List<tChartBalances>();
            ledgersList = oDtLedgers.ToList<tChartBalances>();
            OrderId = 0;
            AddDataToDataSet(chartlist, 0, ref newChartlist);
            //if (level == 0)
            //{
            //    AddDataToDataSet(chartlist, 0, ref newChartlist);
            //}
            //else
            //{
            //    newChartlist = chartlist;
            //    foreach (tChartBalances lst in ledgersList.Where(p => p.ChartLevel == level))
            //    {
            //        if (!newChartlist.Contains(lst))
            //        {
            //            lst.Id = lst.Id + ALNASA.PORTAL.Common.Settings.contantNumber;
            //            newChartlist.Add(lst);
            //        }
            //    }
            //}
            newChartlist.Add(totalChart);
            if (level == 0) return newChartlist;
            else return newChartlist.Where(w => w.ChartLevel <= level).OrderBy(o => o.OrderId).ToList();
        }

        public void UpdateCostCenterChartBalances(ref DataTable oDtChart, ref DataTable oDtLedgers, int level)
        {
            //set the level for groups
            int cntLevel = 0;
            foreach (DataRow oDr in oDtChart.Select("ParentId=0"))
            {
                oDr["ChartLevel"] = "1";
            }
            for (int lvl = 1; lvl < 10; lvl++)
            {
                foreach (DataRow oDr in oDtChart.Select("ChartLevel=" + lvl.ToString()))
                {
                    foreach (DataRow oDrL in oDtLedgers.Select("ParentId=" + oDr["Id"].ToString()))
                    {
                        oDrL["ChartLevel"] = (lvl + 1);
                    }
                }
            }
            foreach (DataRow oDr in oDtLedgers.Rows)
            {
                if (oDr["ParentId"].ToString() == "0") oDr["ChartLevel"] = "1";
                else
                {
                    DataRow oDRN = oDtChart.Select("Id=" + oDr["ParentId"])[0];
                    oDr["ChartLevel"] = Convert.ToInt32(oDRN["ChartLevel"]) + 1;
                }
            }

            decimal Debit = 0;
            decimal Credit = 0;
            level = Convert.ToInt32(oDtChart.Compute("Max(ChartLevel)", string.Empty)) + 1;
            for (int i = level - 1; i > 0; i--)
            {
                DataRow[] lstRow = oDtChart.Select("ChartLevel=" + (i));
                if (i == level - 1)
                {
                    foreach (DataRow oDr in lstRow)
                    {
                        Debit = 0;
                        Credit = 0;
                        DataRow[] lstLedRow = oDtLedgers.Select("ParentID=" + oDr["ID"].ToString());
                        foreach (DataRow oDrL in lstLedRow)
                        {
                            Debit += Convert.ToDecimal(oDrL["Debit"]);
                            Credit += Convert.ToDecimal(oDrL["Credit"]);
                        }
                        oDr["Debit"] = Debit;
                        oDr["Credit"] = Credit;
                    }
                }
                else
                {
                    foreach (DataRow oDr in lstRow)
                    {
                        Debit = 0;
                        Credit = 0;
                        DataRow[] lstNxtRow = oDtChart.Select("ParentID=" + oDr["ID"].ToString());
                        foreach (DataRow oDrL in lstNxtRow)
                        {
                            Debit += Convert.ToDecimal(oDrL["Debit"]);
                            Credit += Convert.ToDecimal(oDrL["Credit"]);
                        }
                        //if any ledgers created at odd levels
                        DataRow[] lstLedRow = oDtLedgers.Select("ParentID=" + oDr["ID"].ToString());
                        foreach (DataRow oDrL in lstLedRow)
                        {
                            Debit += Convert.ToDecimal(oDrL["Debit"]);
                            Credit += Convert.ToDecimal(oDrL["Credit"]);
                        }
                        oDr["Debit"] = Debit;
                        oDr["Credit"] = Credit;
                    }
                }

                foreach (DataRow oDr in oDtChart.Rows)
                {
                    oDr["CBDebit"] = Math.Abs(Convert.ToDecimal(oDr["Debit"]) - Convert.ToDecimal(oDr["Credit"]));
                    oDr["Code"] = Convert.ToDecimal(oDr["Debit"]) > Convert.ToDecimal(oDr["Credit"]) ? "Dr" : "Cr";
                }

                foreach (DataRow oDr in oDtLedgers.Rows)
                {
                    oDr["CBDebit"] = oDr["Balance"];
                    oDr["Code"] = oDr["BalanceType"];
                }
            }
        }
        public DataSet LedgerAgentCompleteRPT(int userId, int finYearId, int ChartId, int BranchId, int DivisionId, string fromDate, string toDate, int AgentId)
        {
            return new DAL.Finance.Reports().LedgerAgentCompleteRPT(userId, finYearId, ChartId, BranchId, DivisionId, fromDate, toDate, AgentId);
        }

        public DataSet GetVATReport(int companyId, string language)
        {
            return new DAL.Finance.Reports().GetVATReport(companyId, language);
        }

        public DataSet GetDayBook(int companyId, string language, string voucherDate)
        {
            return new DAL.Finance.Reports().GetDayBook(companyId, language, voucherDate);
        }
    }
}
