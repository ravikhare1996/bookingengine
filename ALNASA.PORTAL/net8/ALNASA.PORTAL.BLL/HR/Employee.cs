using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.HR;
using ALNASA.PORTAL.DAL;

namespace ALNASA.PORTAL.BLL.HR
{
    public class Employee
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Employee()
        {
            tables.Add(new BOL.Admin.Table("HR", "tEmployees", "EmployeeId"));
        }

        public QueryResult Save(tEmployees employee)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, employee.EmployeeId);
            int userId = 0;
            userId = employee.UserId; 

            queryResult = new DAL.HR.Employee().Save(employee);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult SaveImage(int employeeId, string employeeImage,int userId)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, employeeId);
        
            queryResult = new DAL.HR.Employee().SaveImage(employeeId, employeeImage);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, employeeId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public DataSet GetEmployees(int companyId, string language)
        {
            return new DAL.HR.Employee().GetEmployees(companyId, language);
        }
        
        public QueryResult GetEmployeeTitleInfo(int id, string language)
        {
            return new DAL.HR.Employee().GetEmployeeTitleInfo(id, language);
        }

        public QueryResult GetBasicInformation(int employeeId)
        {
            return new DAL.HR.Employee().GetBasicInformation(employeeId);
        }
        public QueryResult GetAddressInformation(int employeeId)
        {
            return new DAL.HR.Employee().GetAddressInformation(employeeId);
        }

        public QueryResult SaveAddressInformation(tEmployeeAddress employeeAddress)
        {
            tables = new List<BOL.Admin.Table>();
            tables.Add(new BOL.Admin.Table("HR", "tEmployeeAddress", "EmployeeId"));
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, employeeAddress.EmployeeId);
            int userId = 0;
            userId = employeeAddress.UserId;

            queryResult = new DAL.HR.Employee().SaveAddressInformation(employeeAddress);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetPassportDetails(int employeeId)
        {
            return new DAL.HR.Employee().GetPassportDetails(employeeId);
        }

        public QueryResult SavePassportDetails(tEmployeePassportDetails employeePassportDetails)
        {
            tables = new List<BOL.Admin.Table>();
            tables.Add(new BOL.Admin.Table("HR", "tEmployeePassportDetails", "EmployeeId"));
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, employeePassportDetails.EmployeeId);
            int userId = 0;
            userId = employeePassportDetails.UserId;

            queryResult = new DAL.HR.Employee().SavePassportDetails(employeePassportDetails);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetIqamaDetails(int employeeId)
        {
            return new DAL.HR.Employee().GetIqamaDetails(employeeId);
        }

        public QueryResult SaveIqamaDetails(tEmployeeIqamaDetails employeeIqamaDetails)
        {
            tables = new List<BOL.Admin.Table>();
            tables.Add(new BOL.Admin.Table("HR", "tEmployeeIqamaDetails", "EmployeeId"));
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, employeeIqamaDetails.EmployeeId);
            int userId = 0;
            userId = employeeIqamaDetails.UserId;

            queryResult = new DAL.HR.Employee().SaveIqamaDetails(employeeIqamaDetails);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetEmergencyDetails(int employeeId)
        {
            return new DAL.HR.Employee().GetEmergencyDetails(employeeId);
        }

        public QueryResult SaveEmergencyDetails(tEmployeeEmergencyDetails employeeEmergencyDetails)
        {
            tables = new List<BOL.Admin.Table>();
            tables.Add(new BOL.Admin.Table("HR", "tEmployeeEmergencyDetails", "EmployeeId"));
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, employeeEmergencyDetails.EmployeeId);
            int userId = 0;
            userId = employeeEmergencyDetails.UserId;

            queryResult = new DAL.HR.Employee().SaveEmergencyDetails(employeeEmergencyDetails);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetBankDetails(int employeeId)
        {
            return new DAL.HR.Employee().GetBankDetails(employeeId);
        }

        public QueryResult SaveBankDetails(tEmployeeBankDetails employeeBankDetails)
        {
            tables = new List<BOL.Admin.Table>();
            tables.Add(new BOL.Admin.Table("HR", "tEmployeeBankDetails", "EmployeeId"));
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, employeeBankDetails.EmployeeId);
            int userId = 0;
            userId = employeeBankDetails.UserId;

            queryResult = new DAL.HR.Employee().SaveBankDetails(employeeBankDetails);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetEmploymentDetails(int employeeId)
        {
            return new DAL.HR.Employee().GetEmploymentDetails(employeeId);
        }

        public QueryResult SaveEmploymentDetails(tEmployeeEmploymentDetails employeeEmploymentDetails)
        {
            tables = new List<BOL.Admin.Table>();
            tables.Add(new BOL.Admin.Table("HR", "tEmployeeBankDetails", "EmployeeId"));
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, employeeEmploymentDetails.EmployeeId);
            int userId = 0;
            userId = employeeEmploymentDetails.UserId;

            queryResult = new DAL.HR.Employee().SaveEmploymentDetails(employeeEmploymentDetails);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult SaveEmployeeDocuments(List<tEmployeeDocuments> employeeDocuments,int employeeId,int userId)
        {
            tables = new List<BOL.Admin.Table>();
            tables.Add(new BOL.Admin.Table("HR", "tEmployeeDocuments", "EmployeeId"));
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, employeeId);

            queryResult = new DAL.HR.Employee().SaveEmployeeDocuments(employeeDocuments, employeeId, userId);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult SaveEmployeeDocumentPath(List<tEmployeeDocuments> employeeDocuments, int employeeId, int userId)
        {
            tables = new List<BOL.Admin.Table>();
            tables.Add(new BOL.Admin.Table("HR", "tEmployeeDocuments", "EmployeeId"));
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, employeeId);

            queryResult = new DAL.HR.Employee().SaveEmployeeDocumentPath(employeeDocuments);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetEmployeeDocuments(int employeeId)
        {
            return new DAL.HR.Employee().GetEmployeeDocuments(employeeId);
        }

        public QueryResult SaveSalaryDetails(List<tEmployeeSalaryDetails> employeeSalaryDetails, int employeeId, int userId)
        {
            tables = new List<BOL.Admin.Table>();
            tables.Add(new BOL.Admin.Table("HR", "tEmployeeSalaryDetails", "EmployeeId"));
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, employeeId);

            queryResult = new DAL.HR.Employee().SaveSalaryDetails(employeeSalaryDetails, employeeId,userId);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetSalaryDetails(int employeeId)
        {
            return new DAL.HR.Employee().GetSalaryDetails(employeeId);
        }

        public QueryResult SaveLeaveDetails(List<tEmployeeLeaveDetails> employeeLeaveDetails, int employeeId, int userId)
        {
            tables = new List<BOL.Admin.Table>();
            tables.Add(new BOL.Admin.Table("HR", "tEmployeeLeaveDetails", "EmployeeId"));
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, employeeId);

            queryResult = new DAL.HR.Employee().SaveLeaveDetails(employeeLeaveDetails, employeeId, userId);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetLeaveDetails(int employeeId)
        {
            return new DAL.HR.Employee().GetLeaveDetails(employeeId);
        }
    }
}
