using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL;
using System.Data;
using ALNASA.PORTAL.BOL.Finance;

namespace ALNASA.PORTAL.BLL.Finance
{
    public class OpeningBalance
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public OpeningBalance()
        {
            tables.Add(new BOL.Admin.Table("FINANCE", "tLedgerOpeningBalances", "LedgerOBId"));
        }

        private string errorMessage = "";
        public QueryResult Save(List<LedOBJson> ledgers,int companyId,int finYearId,int userId)
        {
            if (Validate(ledgers))
            {
                QueryResult queryResult = new QueryResult();
                String sqlQuery = "Select A.* from Finance.tLedgerOpeningBalances as A with(nolock)  Inner join Finance.tLedgers as B with(nolock) on A.LedgerId = B.LedgerId where B.CompanyId = " + companyId;
                DataSet oDsOld = new DAL.Admin.Account().ExecuteSql(sqlQuery);

                queryResult =  new DAL.Finance.OpeningBalance().Save(ledgers, companyId, finYearId, userId);

                DataSet oDsNew = new DAL.Admin.Account().ExecuteSql(sqlQuery);
                BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
                return queryResult;
            }
            else
            {
                QueryResult queryResult = new QueryResult();
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "ALNASA.PORTAL.BLL.OpeningBalance.Save";
                queryResult.ErrorDesc = errorMessage;
                return queryResult;
            }
        }

        private bool Validate(List<LedOBJson> ledgers)
        {
            //check sum of debit is equal to sum of credit;
            decimal sumOfDebit = 0;
            decimal sumOfCredit = 0;
            bool isValid = true;
            foreach (LedOBJson ledger in ledgers)
            {
                if (ledger.accountTypeCode.ToLower() == "dr")
                {
                    sumOfDebit += Convert.ToDecimal(ledger.amount);
                }
                else
                {
                    sumOfCredit += Convert.ToDecimal(ledger.amount);
                }
                if (ledger.branches.Count > 0)
                {
                    decimal sumOfbranches = 0;
                    foreach (LedBranchesJSON branch in ledger.branches)
                    {
                        sumOfbranches += Convert.ToDecimal(branch.amount);
                    }
                    if (sumOfbranches != Convert.ToDecimal(ledger.amount))
                    {
                        isValid = false;
                        errorMessage = "Ledger amount is not equal to sum of Branches for leder:" + ledger.ledgerName;
                        break;
                    }
                }
            }
            if (isValid)
            {
                if (sumOfDebit != sumOfCredit)
                {
                    isValid = false;
                    errorMessage = "Sum of debit is not equal to sum of credit";
                }
            }
            return isValid;
        }

        public List<LedOBJson> getOpeningBalances(int companyId, int finYearId)
        {
            DataSet oDs = new DAL.Finance.OpeningBalance().getOpeningBalances(companyId, finYearId);
            List<LedOBJson> list = new List<LedOBJson>();
            LedOBJson ledobJson = null;
            var lastLedgerId = 0;
            foreach (DataRow oDr in oDs.Tables[0].Rows)
            {
                if (lastLedgerId != Convert.ToInt32(oDr["LedgerId"].ToString()))
                {
                    if (ledobJson != null) list.Add(ledobJson);
                    ledobJson = new LedOBJson();
                    ledobJson.LedgerOBId = oDr["LedgerOBId"].ToString();
                    ledobJson.ledgerId = oDr["LedgerId"].ToString();
                    ledobJson.ledgerName = oDr["LedgerName"].ToString();
                    ledobJson.groupName = oDr["ChartName"].ToString();
                    ledobJson.accountTypeCode = oDr["LOBOpeningBalanceType"].ToString();
                    ledobJson.amount = oDr["LOBOpeningBalance"].ToString();
                    ledobJson.branches = new List<LedBranchesJSON>();
                    LedBranchesJSON branch = new LedBranchesJSON();
                    branch.branchId = oDr["BranchId"].ToString();
                    branch.branchName = oDr["BranchName"].ToString();
                    branch.amount = oDr["BOBOpeningBalance"].ToString();
                    if(oDr["BranchId"].ToString() != "")ledobJson.branches.Add(branch);
                    lastLedgerId = Convert.ToInt32(oDr["LedgerId"].ToString());
                }
                else {
                    LedBranchesJSON branch = new LedBranchesJSON();
                    branch.branchId = oDr["BranchId"].ToString();
                    branch.branchName = oDr["BranchName"].ToString();
                    branch.amount = oDr["BOBOpeningBalance"].ToString();
                    if (oDr["BranchId"] != null) ledobJson.branches.Add(branch);
                }

            }
            if (ledobJson != null) list.Add(ledobJson);
            return list;
        }

        public DataSet GetOpeningBalances(int companyId, int finYearId)
        {
            return new DAL.Finance.OpeningBalance().GetOpeningBalances(companyId, finYearId);
        }
    }
}
