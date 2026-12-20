using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL.HR;
using ALNASA.PORTAL.BOL;
using System.Data;


namespace ALNASA.PORTAL.DAL.HR
{
    public class Employee
    {
        
        DBObject dbObject = null;
        public Employee()
        { dbObject = new DBObject(); }

        public QueryResult Save(tEmployees employee)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_Employee_Save";
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employee.EmployeeId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = employee.CompanyId;
                dbObject.Cmd.Parameters.Add("@EmployeeCode", SqlDbType.NVarChar).Value = employee.EmployeeCode;
                dbObject.Cmd.Parameters.Add("@CardNumber", SqlDbType.NVarChar).Value = employee.CardNumber;
                dbObject.Cmd.Parameters.Add("@FirstNameEn", SqlDbType.NVarChar).Value = employee.FirstNameEn;
                dbObject.Cmd.Parameters.Add("@FirstNameAr", SqlDbType.NVarChar).Value = employee.FirstNameAr;
                dbObject.Cmd.Parameters.Add("@LastNameEn", SqlDbType.NVarChar).Value = employee.LastNameEn;
                dbObject.Cmd.Parameters.Add("@LastNameAr", SqlDbType.NVarChar).Value = employee.LastNameAr;
                dbObject.Cmd.Parameters.Add("@FatherName", SqlDbType.NVarChar).Value = employee.FatherName;
                dbObject.Cmd.Parameters.Add("@MotherName", SqlDbType.NVarChar).Value = employee.MotherName;
                dbObject.Cmd.Parameters.Add("@MaritalStatus", SqlDbType.Int).Value = employee.MaritalStatus;
                dbObject.Cmd.Parameters.Add("@SpouseName", SqlDbType.NVarChar).Value = employee.SpouseName;
                dbObject.Cmd.Parameters.Add("@Religion", SqlDbType.NVarChar).Value = employee.Religion;
                dbObject.Cmd.Parameters.Add("@DateOfBirth", SqlDbType.NVarChar).Value = employee.DateOfBirth;
                dbObject.Cmd.Parameters.Add("@GenderId", SqlDbType.Int).Value = employee.GenderId;
                dbObject.Cmd.Parameters.Add("@BloodGroupId", SqlDbType.Int).Value = employee.BloodGroupId;
                dbObject.Cmd.Parameters.Add("@NationalityId", SqlDbType.Int).Value = employee.NationalityId;
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = employee.UserId;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId <0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorFunction = " HR.DAL.Employee.Save";
                    if (queryResult.RecordId == -1)
                        queryResult.ErrorDesc = BOL.Resources.Messages_HR.EmployeeAlreadyExists1;
                    else if (queryResult.RecordId == -2)
                        queryResult.ErrorDesc = BOL.Resources.Messages_HR.EmployeeAlreadyExists2;
                    else if (queryResult.RecordId == -3)
                        queryResult.ErrorDesc = BOL.Resources.Messages_HR.EmployeeAlreadyExists3;

                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " HR.DAL.Employee.Save";
            }
            return queryResult;
        }

        public QueryResult SaveImage(int employeeId,string employeeImage)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_Employee_SaveImage";
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employeeId;
                dbObject.Cmd.Parameters.Add("@EmployeeImage", SqlDbType.NVarChar).Value = employeeImage;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId < 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorFunction = " HR.DAL.Employee.SaveImage";
                    queryResult.ErrorDesc ="Error while saving image to database";

                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " HR.DAL.Employee.Save";
            }
            return queryResult;
        }

        public DataSet GetEmployees(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_Employee_SellAll";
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

        public QueryResult GetEmployeeTitleInfo(int Id, string language)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_Employee_TitleInfo";
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = Id;
                dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
                queryResult.OtherData = oDs.Tables[0].ToList<tEmployeeTitleInfo>()[0];
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "HR.DAL.Employee.GetEmployeeTitleInfo";
            }
            return queryResult;
        }

        public QueryResult GetBasicInformation(int id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_Employee_SelById";
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tEmployees employee = new tEmployees();
                employee = oDs.Tables[0].ToList<tEmployees>()[0];
                queryResult.OtherData = employee;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " HR.DAL.Employee.GetDataById";
            }
            return queryResult;
        }

        public QueryResult GetAddressInformation(int id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_EmployeeAddress_SelById";
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tEmployeeAddress employee = new tEmployeeAddress();
                if (oDs.Tables[0].ToList<tEmployeeAddress>().Count > 0)
                    employee = oDs.Tables[0].ToList<tEmployeeAddress>()[0];
                else
                    employee = new tEmployeeAddress() { EmployeeId=id};
                queryResult.OtherData = employee;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " HR.DAL.Employee.GetDataById";
            }
            return queryResult;
        }

        public QueryResult SaveAddressInformation(tEmployeeAddress address)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_EmployeeAddress_Save";
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = address.EmployeeId;
                dbObject.Cmd.Parameters.Add("@AddressT", SqlDbType.NVarChar).Value = address.AddressT;
                dbObject.Cmd.Parameters.Add("@CountryIdT", SqlDbType.Int).Value = address.CountryIdT;
                dbObject.Cmd.Parameters.Add("@StateNameT", SqlDbType.NVarChar).Value = address.StateNameT;
                dbObject.Cmd.Parameters.Add("@CityIdT", SqlDbType.Int).Value = address.CityIdT;
                dbObject.Cmd.Parameters.Add("@PinCodeT", SqlDbType.Int).Value = address.PinCodeT;
                dbObject.Cmd.Parameters.Add("@PhoneT", SqlDbType.NVarChar).Value = address.PhoneT;
                dbObject.Cmd.Parameters.Add("@EmailT", SqlDbType.NVarChar).Value = address.EmailT;
                dbObject.Cmd.Parameters.Add("@LongitudeT", SqlDbType.NVarChar).Value = address.LongitudeT;
                dbObject.Cmd.Parameters.Add("@LatitudeT", SqlDbType.NVarChar).Value = address.LatitudeT;
                dbObject.Cmd.Parameters.Add("@AddressP", SqlDbType.NVarChar).Value = address.AddressP;
                dbObject.Cmd.Parameters.Add("@CountryIdP", SqlDbType.Int).Value = address.CountryIdP;
                dbObject.Cmd.Parameters.Add("@StateNameP", SqlDbType.NVarChar).Value = address.StateNameP;
                dbObject.Cmd.Parameters.Add("@CityIdP", SqlDbType.Int).Value = address.CityIdP;
                dbObject.Cmd.Parameters.Add("@PinCodeP", SqlDbType.Int).Value = address.PinCodeP;
                dbObject.Cmd.Parameters.Add("@PhoneP", SqlDbType.NVarChar).Value = address.PhoneP;
                dbObject.Cmd.Parameters.Add("@EmailP", SqlDbType.NVarChar).Value = address.EmailP;
                dbObject.Cmd.Parameters.Add("@LongitudeP", SqlDbType.NVarChar).Value = address.LongitudeP;
                dbObject.Cmd.Parameters.Add("@LatitudeP", SqlDbType.NVarChar).Value = address.LatitudeP;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "HR.DAL.EmployeeAddress.Save";
            }
            return queryResult;
        }

        public QueryResult GetPassportDetails(int id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_EmployeePassportDetail_SelById";
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tEmployeePassportDetails employee = new tEmployeePassportDetails();
                if (oDs.Tables[0].ToList<tEmployeePassportDetails>().Count > 0)
                    employee = oDs.Tables[0].ToList<tEmployeePassportDetails>()[0];
                else
                    employee = new tEmployeePassportDetails() { EmployeeId = id };
                queryResult.OtherData = employee;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " HR.DAL.Employee.GetPassportDetais";
            }
            return queryResult;
        }

        public QueryResult SavePassportDetails(tEmployeePassportDetails employeePassportDetail)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_EmployeePassportDetails_Save";
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employeePassportDetail.EmployeeId;
                dbObject.Cmd.Parameters.Add("@PassportNo", SqlDbType.NVarChar).Value = employeePassportDetail.PassportNo;
                dbObject.Cmd.Parameters.Add("@PlaceOfIssue", SqlDbType.NVarChar).Value = employeePassportDetail.PlaceOfIssue;
                dbObject.Cmd.Parameters.Add("@IssuedDate", SqlDbType.NVarChar).Value = employeePassportDetail.IssuedDate;
                dbObject.Cmd.Parameters.Add("@ExpiryDate", SqlDbType.NVarChar).Value = employeePassportDetail.ExpiryDate;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "HR.DAL.Employee.SavePassportDetails";
            }
            return queryResult;
        }

        public QueryResult GetIqamaDetails(int id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_EmployeeIqamaDetail_SelById";
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tEmployeeIqamaDetails employee = new tEmployeeIqamaDetails();
                if (oDs.Tables[0].ToList<tEmployeeIqamaDetails>().Count > 0)
                    employee = oDs.Tables[0].ToList<tEmployeeIqamaDetails>()[0];
                else
                    employee = new tEmployeeIqamaDetails() { EmployeeId = id, IDType=1 };
                queryResult.OtherData = employee;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " HR.DAL.Employee.GetPassportDetais";
            }
            return queryResult;
        }

        public QueryResult SaveIqamaDetails(tEmployeeIqamaDetails employeeIqamaDetail)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_EmployeeIqamaDetail_Save";
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employeeIqamaDetail.EmployeeId;
                dbObject.Cmd.Parameters.Add("@IDType", SqlDbType.Int).Value = employeeIqamaDetail.IDType;
                dbObject.Cmd.Parameters.Add("@SponsorName", SqlDbType.NVarChar).Value = employeeIqamaDetail.SponsorName;
                dbObject.Cmd.Parameters.Add("@IDNumber", SqlDbType.NVarChar).Value = employeeIqamaDetail.IDNumber;
                dbObject.Cmd.Parameters.Add("@IDPosition", SqlDbType.NVarChar).Value = employeeIqamaDetail.IDPosition;
                dbObject.Cmd.Parameters.Add("@IDExpiryDate", SqlDbType.NVarChar).Value = employeeIqamaDetail.IDExpiryDate;
                dbObject.Cmd.Parameters.Add("@IDIssuingCity", SqlDbType.NVarChar).Value = employeeIqamaDetail.IDIssuingCity;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "HR.DAL.Employee.SaveIqamaDetails";
            }
            return queryResult;
        }

        public QueryResult GetEmergencyDetails(int id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_EmployeeEmergencyDetail_SelById";
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tEmployeeEmergencyDetails employee = new tEmployeeEmergencyDetails();
                if (oDs.Tables[0].ToList<tEmployeeEmergencyDetails>().Count > 0)
                    employee = oDs.Tables[0].ToList<tEmployeeEmergencyDetails>()[0];
                else
                    employee = new tEmployeeEmergencyDetails() { EmployeeId = id };
                queryResult.OtherData = employee;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " HR.DAL.Employee.GetPassportDetais";
            }
            return queryResult;
        }

        public QueryResult SaveEmergencyDetails(tEmployeeEmergencyDetails employeeEmergencyDetail)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_EmployeeEmergencyDetail_Save";
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employeeEmergencyDetail.EmployeeId;
                dbObject.Cmd.Parameters.Add("@Name", SqlDbType.NVarChar).Value = employeeEmergencyDetail.Name;
                dbObject.Cmd.Parameters.Add("@Phone", SqlDbType.NVarChar).Value = employeeEmergencyDetail.Phone;
                dbObject.Cmd.Parameters.Add("@Relation", SqlDbType.NVarChar).Value = employeeEmergencyDetail.Relation;
                dbObject.Cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = employeeEmergencyDetail.Email;
                dbObject.Cmd.Parameters.Add("@MobileNo", SqlDbType.NVarChar).Value = employeeEmergencyDetail.MobileNo;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "HR.DAL.Employee.SaveEmergencyDetails";
            }
            return queryResult;
        }

        public QueryResult GetBankDetails(int id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_EmployeeBankDetail_SelById";
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tEmployeeBankDetails employee = new tEmployeeBankDetails();
                if (oDs.Tables[0].ToList<tEmployeeBankDetails>().Count > 0)
                    employee = oDs.Tables[0].ToList<tEmployeeBankDetails>()[0];
                else
                    employee = new tEmployeeBankDetails() { EmployeeId = id };
                queryResult.OtherData = employee;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " HR.DAL.Employee.GetPassportDetais";
            }
            return queryResult;
        }

        public QueryResult SaveBankDetails(tEmployeeBankDetails employeeBankDetail)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_EmployeeBankDetail_Save";
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employeeBankDetail.EmployeeId;
                dbObject.Cmd.Parameters.Add("@BankName", SqlDbType.NVarChar).Value = employeeBankDetail.BankName;
                dbObject.Cmd.Parameters.Add("@IFSCCode", SqlDbType.NVarChar).Value = employeeBankDetail.IFSCCode;
                dbObject.Cmd.Parameters.Add("@Branch", SqlDbType.NVarChar).Value = employeeBankDetail.Branch;
                dbObject.Cmd.Parameters.Add("@AccountHolderName", SqlDbType.NVarChar).Value = employeeBankDetail.AccountHolderName;
                dbObject.Cmd.Parameters.Add("@AccountNo", SqlDbType.NVarChar).Value = employeeBankDetail.AccountNo;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "HR.DAL.Employee.SaveBankDetails";
            }
            return queryResult;
        }

        public QueryResult GetEmploymentDetails(int id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_EmployeeEmploymentDetail_SelById";
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tEmployeeEmploymentDetails employee = new tEmployeeEmploymentDetails();
                if (oDs.Tables[0].ToList<tEmployeeEmploymentDetails>().Count > 0)
                    employee = oDs.Tables[0].ToList<tEmployeeEmploymentDetails>()[0];
                else
                    employee = new tEmployeeEmploymentDetails() { EmployeeId = id };
                queryResult.OtherData = employee;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " HR.DAL.Employee.GetPassportDetails";
            }
            return queryResult;
        }

        public QueryResult SaveEmploymentDetails(tEmployeeEmploymentDetails employeeEmployeeDetail)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_EmployeeEmploymentDetail_Save";
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employeeEmployeeDetail.EmployeeId;
                dbObject.Cmd.Parameters.Add("@JoiningDate", SqlDbType.NVarChar).Value = employeeEmployeeDetail.JoiningDate;
                dbObject.Cmd.Parameters.Add("@ConfirmationDate", SqlDbType.NVarChar).Value = employeeEmployeeDetail.ConfirmationDate;
                dbObject.Cmd.Parameters.Add("@ProbationMonths", SqlDbType.Int).Value = employeeEmployeeDetail.ProbationMonths;
                dbObject.Cmd.Parameters.Add("@NoticeDays", SqlDbType.Int).Value = employeeEmployeeDetail.NoticeDays;
                dbObject.Cmd.Parameters.Add("@JobTitleId", SqlDbType.Int).Value = employeeEmployeeDetail.JobTitleId;
                dbObject.Cmd.Parameters.Add("@ReportingToId", SqlDbType.Int).Value = employeeEmployeeDetail.ReportingToId;
                dbObject.Cmd.Parameters.Add("@GradeId", SqlDbType.Int).Value = employeeEmployeeDetail.GradeId;
                dbObject.Cmd.Parameters.Add("@ManagementLevelId", SqlDbType.Int).Value = employeeEmployeeDetail.ManagementLevelId;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "HR.DAL.Employee.SaveEmploymentDetails";
            }
            return queryResult;
        }

        public QueryResult SaveEmployeeDocuments(List<BOL.HR.tEmployeeDocuments> employeeDocuments, int employeeId, int userId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.beginTrans();

                foreach (BOL.HR.tEmployeeDocuments employeeDocument in employeeDocuments.Where(q => q.New && q.Deleted == false))
                {
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.CommandText = "HR.USP_EmployeeDocument_Save";
                    dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employeeId;
                    dbObject.Cmd.Parameters.Add("@DocumentTypeId", SqlDbType.NVarChar).Value = employeeDocument.DocumentTypeId;
                    dbObject.Cmd.Parameters.Add("@ExpiryDate", SqlDbType.NVarChar).Value = employeeDocument.ExpiryDate;
                    dbObject.Cmd.Parameters.Add("@DocumentPath", SqlDbType.NVarChar).Value = employeeDocument.DocumentPath;
                    int edid=Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                    employeeDocument.EDID = edid;
                }

                foreach (BOL.HR.tEmployeeDocuments employeeDocument in employeeDocuments.Where(q => q.Deleted == true))
                {
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.CommandText = "[HR].[USP_EmployeeDocument_Del]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@EDId", SqlDbType.Int).Value = employeeDocument.EDID;
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    dbObject.Cmd.ExecuteNonQuery();
                }
                queryResult.OtherData1 = employeeDocuments;
                dbObject.commitTrans();
                queryResult.ErrorNo = 0;
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.SaveEmployeeDocuments.Save";
            }
            return queryResult;
        }

        public QueryResult SaveEmployeeDocumentPath(List<BOL.HR.tEmployeeDocuments> employeeDocuments)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.beginTrans();

                foreach (BOL.HR.tEmployeeDocuments employeeDocument in employeeDocuments.Where(q => q.New && q.Deleted == false))
                {
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.CommandText = "HR.USP_EmployeeDocument_SavePath";
                    dbObject.Cmd.Parameters.Add("@EDID", SqlDbType.Int).Value = employeeDocument.EDID;
                    dbObject.Cmd.Parameters.Add("@DocumentPath", SqlDbType.NVarChar).Value = employeeDocument.DocumentPath;
                    dbObject.Cmd.ExecuteNonQuery();
                }

                dbObject.commitTrans();
                queryResult.ErrorNo = 0;
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.SaveEmployeeDocumentPath.Save";
            }
            return queryResult;
        }

        public QueryResult GetEmployeeDocuments(int id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_EmployeeDocument_SelById";
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                List<tEmployeeDocuments> employeeDocuments = new List<tEmployeeDocuments>();
                employeeDocuments = oDs.Tables[0].ToList<tEmployeeDocuments>();
                queryResult.OtherData = employeeDocuments;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " HR.DAL.Employee.GetEmployeeDocuments";
            }
            return queryResult;
        }

        public QueryResult SaveSalaryDetails(List<BOL.HR.tEmployeeSalaryDetails> employeeSalaryDetails, int employeeId,int userId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.beginTrans();

                foreach (BOL.HR.tEmployeeSalaryDetails employeeSalaryDetail in employeeSalaryDetails.Where(q => q.Deleted == false))
                {
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.CommandText = "HR.USP_EmployeeSalaryDetail_Save";
                    dbObject.Cmd.Parameters.Add("@ESDID", SqlDbType.Int).Value = employeeSalaryDetail.ESDID;
                    dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employeeId;
                    dbObject.Cmd.Parameters.Add("@SalaryTypeId", SqlDbType.NVarChar).Value = employeeSalaryDetail.SalaryTypeId;
                    dbObject.Cmd.Parameters.Add("@Amount", SqlDbType.NVarChar).Value = employeeSalaryDetail.Amount;
                    dbObject.Cmd.ExecuteNonQuery();
                }

                foreach (BOL.HR.tEmployeeSalaryDetails employeeSalaryDetail in employeeSalaryDetails.Where(q => q.Deleted == true))
                {
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.CommandText = "[HR].[USP_EmployeeSalaryDetail_Del]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@ESDID", SqlDbType.Int).Value = employeeSalaryDetail.ESDID;
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    dbObject.Cmd.ExecuteNonQuery();
                }

                dbObject.commitTrans();
                queryResult.ErrorNo = 0;
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.SaveEmployeeDocuments.Save";
            }
            return queryResult;
        }

        public QueryResult GetSalaryDetails(int id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_EmployeeSalaryDetail_SelById";
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                List<tEmployeeSalaryDetails> employeeSalaryDetails = new List<tEmployeeSalaryDetails>();
                employeeSalaryDetails = oDs.Tables[0].ToList<tEmployeeSalaryDetails>();
                queryResult.OtherData = employeeSalaryDetails;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " HR.DAL.Employee.GetSalaryDetails";
            }
            return queryResult;
        }

        public QueryResult SaveLeaveDetails(List<BOL.HR.tEmployeeLeaveDetails> employeeLeaveDetails, int employeeId, int userId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.beginTrans();

                foreach (BOL.HR.tEmployeeLeaveDetails employeeLeaveDetail in employeeLeaveDetails.Where(q => q.Deleted == false))
                {
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.CommandText = "HR.USP_EmployeeLeaveDetail_Save";
                    dbObject.Cmd.Parameters.Add("@ESDID", SqlDbType.Int).Value = employeeLeaveDetail.ESDID;
                    dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employeeId;
                    dbObject.Cmd.Parameters.Add("@LeaveTypeId", SqlDbType.NVarChar).Value = employeeLeaveDetail.LeaveTypeId;
                    dbObject.Cmd.Parameters.Add("@Days", SqlDbType.NVarChar).Value = employeeLeaveDetail.Days;
                    dbObject.Cmd.ExecuteNonQuery();
                }

                foreach (BOL.HR.tEmployeeLeaveDetails employeeLeaveDetail in employeeLeaveDetails.Where(q => q.Deleted == true))
                {
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.CommandText = "[HR].[USP_EmployeeLeaveDetail_Del]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@ESDID", SqlDbType.Int).Value = employeeLeaveDetail.ESDID;
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    dbObject.Cmd.ExecuteNonQuery();
                }

                dbObject.commitTrans();
                queryResult.ErrorNo = 0;
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.SaveEmployeeDocuments.Save";
            }
            return queryResult;
        }

        public QueryResult GetLeaveDetails(int id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_EmployeeLeaveDetail_SelById";
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                List<tEmployeeLeaveDetails> employeeLeaveDetails = new List<tEmployeeLeaveDetails>();
                employeeLeaveDetails = oDs.Tables[0].ToList<tEmployeeLeaveDetails>();
                queryResult.OtherData = employeeLeaveDetails;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " HR.DAL.Employee.GetLeaveDetails";
            }
            return queryResult;
        }
    }
}

