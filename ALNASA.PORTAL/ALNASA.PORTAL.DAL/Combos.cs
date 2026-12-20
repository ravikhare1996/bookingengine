using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL; 

namespace ALNASA.PORTAL.DAL
{
    public class Combos
    {
        DBObject dbObject = null;
        public Combos()
        {
            dbObject = new DBObject();
        }

        public DataSet GetNationalities()
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "USP_Nationality_Combo";
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetCompanies(int? GroupId)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "USP_Companies_Get";
            dbObject.Cmd.Parameters.Add("@GroupId", SqlDbType.VarChar).Value = GroupId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);

            return oDs;
        }
        public DataSet GetCompanyBanks(int companyId)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Admin.USP_CompanyBank_Combo";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.VarChar).Value = companyId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);

            return oDs;
        }

        public DataSet GetStates(int companyId, int countryId, string langauge)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.Parameters.Clear();
            dbObject.Cmd.CommandText = "Admin.USP_State_Combo";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.VarChar).Value = companyId;
            dbObject.Cmd.Parameters.Add("@CountryId", SqlDbType.VarChar).Value = countryId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = langauge;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetCountries(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Admin.USP_Country_Combo";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetCities(int countryId,int companyId, string language)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Admin.USP_City_Combo";
            dbObject.Cmd.Parameters.Add("@CountryId", SqlDbType.Int).Value = countryId;
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetUserRoles(int companyId,string module)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Admin.USP_UserRole_Combo";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Module", SqlDbType.VarChar).Value = module;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetBranches(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Finance.USP_Branch_Combo";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);

            return oDs;
        }
        public DataSet GetDivisions(int companyId)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Finance.USP_Division_Combo";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);

            return oDs;
        }

        public DataSet GetLedgersAll(int companyId, int finYearId)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Finance.USP_Ledger_GetAll";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@FinYearId", SqlDbType.Int).Value = finYearId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetLedgersAllByChartId(int companyId, int chartId)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Finance.USP_Ledger_GetAll_By_ChartId";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@ParentChartId", SqlDbType.Int).Value = chartId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetCompleteChart(int companyId)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Finance.USP_Chart_Complete";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetLastLevelChart(int companyId, string chartCode)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.Text;
            dbObject.Cmd.CommandText = "select convert(varchar,Id) as id, Name as [text] from [Finance].[FnGetLastLevelGroups]('" + chartCode + "','" + companyId + "')";
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetLedgersByChartCode(int companyId, string chartCode)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Finance.USP_Ledger_GetByChart";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@ChartCode", SqlDbType.Int).Value = chartCode;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetGroupByChartCode(int companyId, string chartCode)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Finance.USP_ChartOfAccount_GetChartByCode";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@ChartCode", SqlDbType.Int).Value = chartCode;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetBankLedgers(int companyId, int finYearId)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Finance.USP_Ledger_GetBankLedgers";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@FinYearId", SqlDbType.Int).Value = finYearId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetCashLedgers(int companyId, int finYearId)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Finance.USP_Ledger_GetCashLedgers";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@FinYearId", SqlDbType.Int).Value = finYearId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetFinancialYears(int companyId)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Finance.USP_FinancialYears_Combo";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }


        public DataSet GetEmployees(int companyId, string language, int DepartmentId = 0)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "HR.USP_Employee_Combo";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Cmd.Parameters.Add("@DepartmentId", SqlDbType.Int).Value = DepartmentId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);

            return oDs;
        }

        public DataSet GetVehicles(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            //dbObject.Cmd.CommandText = "Finance.USP_Driver_Combo";
            dbObject.Cmd.CommandText = "Finance.USP_Vehicle_Combo";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);

            return oDs;
        }

        public DataSet GetParentUserLookup()
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "USP_UserLookUps_Parent";
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);

            return oDs;
        }

        public DataSet GetUserLookup(string lookUpType)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "USP_UserLookUps_Combo";
            dbObject.Cmd.Parameters.Add("@LookUpType", SqlDbType.VarChar).Value = lookUpType;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);

            return oDs;
        }

        public DataSet GetUserRoles()
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "USP_UserRole_Combo";
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetCountries(string lang, int companyId)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Admin.USP_Countries_Combo";
            dbObject.Cmd.Parameters.Add("@lang", SqlDbType.NVarChar).Value = lang;
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAreas(string lang, int countryid = 0, int cityId = 0)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Admin.USP_Areas_Combo";
            dbObject.Cmd.Parameters.Add("@cityId", SqlDbType.Int).Value = cityId;
            dbObject.Cmd.Parameters.Add("@lang", SqlDbType.NVarChar).Value = lang;
            dbObject.Cmd.Parameters.Add("@CountryId", SqlDbType.Int).Value = countryid;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetCities(string lang, int CountryId)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Admin.USP_Cities_Combo";
            dbObject.Cmd.Parameters.Add("@lang", SqlDbType.NVarChar).Value = lang;
            dbObject.Cmd.Parameters.Add("@CountryId", SqlDbType.Int).Value = CountryId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetEquityLedgers(int companyId)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Finance.USP_GetEquityLedgers";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetUsersAll(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Admin].[USP_User_Combo_All]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetUserLookUp(int companyId, string parent, string language)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Admin.USP_UserLookUp_Combo";
            dbObject.Cmd.Parameters.Add("@Parent", SqlDbType.VarChar).Value = parent;
            dbObject.Cmd.Parameters.Add("@CompanyID", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetUserLookUp(int parentId, string language)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Admin.USP_UserLookUp_Combo_ByParentId";
            dbObject.Cmd.Parameters.Add("@ParentId", SqlDbType.VarChar).Value = parentId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllUnits(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Sales].[USP_Unit_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllItemCategorys(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Sales].[USP_ItemCategory_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllItems(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Sales].[USP_Item_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllSuppliers(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Sales].[USP_Supplier_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllCustomers(int companyId, string language,int countryId)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Sales].[USP_Customer_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Cmd.Parameters.Add("@CountryId", SqlDbType.VarChar).Value = countryId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetCustomerBySupplier(int suppplierId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_Customer_Supplier_Combo]";
            dbObject.Cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = suppplierId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllHotels(int cityId,int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_Hotel_Combo]";
            dbObject.Cmd.Parameters.Add("@CityId", SqlDbType.Int).Value = cityId;
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetHotelsByAllotmentType(int allotmentTypeId, int companyId, string language,int countryId,int cityId)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_Hotel_Combo_ByAllotmentType]";
            dbObject.Cmd.Parameters.Add("@AllotmentTypeId", SqlDbType.Int).Value = allotmentTypeId;
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Cmd.Parameters.Add("@CountryId", SqlDbType.VarChar).Value = countryId;
            dbObject.Cmd.Parameters.Add("@CityId", SqlDbType.VarChar).Value = cityId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetHotelsByCityAndAllotmentType(int cityId, int allotmentTypeId, int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_Hotel_Combo_ByCityAndAllotmentType]";
            dbObject.Cmd.Parameters.Add("@CityId", SqlDbType.Int).Value = cityId;
            dbObject.Cmd.Parameters.Add("@AllotmentTypeId", SqlDbType.Int).Value = allotmentTypeId;
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllUmrahHotels(int locationId, int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_UmrahHotel_Combo]";
            dbObject.Cmd.Parameters.Add("@LocationId", SqlDbType.Int).Value = locationId;
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllAgentHotels(int locationId,int agentId, int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_HotelLink_Combo]";
            dbObject.Cmd.Parameters.Add("@LocationId", SqlDbType.Int).Value = locationId;
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.Int).Value = agentId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        
        public DataSet GetAllRoutes(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_Route_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllTransportCompanys(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_TransportCompany_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllGrades(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[HR].[USP_Grade_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllJobTitles(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[HR].[USP_JobTitle_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllEmployees(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[HR].[USP_Employee_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllDocumentTypes(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[HR].[USP_DocumentType_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllSalaryTypes(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[HR].[USP_SalaryType_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllLeaveTypes(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[HR].[USP_LeaveType_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllRoomTypes(int companyId, string language,int hotelId)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_RoomType_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Cmd.Parameters.Add("@HotelId", SqlDbType.VarChar).Value = hotelId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllRoomTypesWithAvailability(int companyId, string language,string fromDate,string toDate,int gcid)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Hotel].[USP_RoomType_Combo_Available]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
            dbObject.Cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
            dbObject.Cmd.Parameters.Add("@GCID", SqlDbType.VarChar).Value = gcid;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllPaymentTypes(int companyId, string language,bool all)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_PaymentType_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Cmd.Parameters.Add("@All", SqlDbType.VarChar).Value = all;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllMealTypes(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Hotel].[USP_MealType_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllRoomViews(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Hotel].[USP_RoomView_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllFloors(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Hotel].[USP_Floor_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllHotelFloors(int companyId,int hotelId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_Floor_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@HotelId", SqlDbType.Int).Value = hotelId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllBookingSites(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Hotel].[USP_bookingSite_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllRooms(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Hotel].[USP_RoomTariff_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllRooms(int companyId, string language,int roomTypeId)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Hotel].[USP_RoomTariff_Combo_RoomType]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Cmd.Parameters.Add("@RoomTypeId", SqlDbType.VarChar).Value = roomTypeId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllRooms(int companyId, string language,int hotelId, int roomTypeId)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_RoomTariff_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Cmd.Parameters.Add("@HotelId", SqlDbType.VarChar).Value = hotelId;
            dbObject.Cmd.Parameters.Add("@RoomTypeId", SqlDbType.VarChar).Value = roomTypeId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllHousekeepers(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Hotel].[USP_Housekeeper_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllCategories(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Hotel].[USP_Category_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllRoomCharges(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Hotel].[USP_RoomCharge_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllDiscountTypes(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Hotel].[USP_DiscountType_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllLocations(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Travel].[USP_Location_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllSubLocations(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_SubLocation_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllAirLines(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Travel].[USP_AirLine_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllUmrahLocations(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_Location_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllMandoobs(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_Mandoob_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllVehicles(int companyId,int transportCompanyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_Vehicle_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@TransportCompanyId", SqlDbType.Int).Value = transportCompanyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllDrivers(int companyId, int transportCompanyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_Driver_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@TransportCompanyId", SqlDbType.Int).Value = transportCompanyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllTransportTypes(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_TransportType_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllSectors(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_Sector_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllSubAgents(int companyId, string language, int agentId)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_SubAgent_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.Int).Value = agentId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllCycles(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_Cycle_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllGroupLeaders(int agentId,int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_GroupLeader_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.Int).Value = agentId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllCarriers(int agentId,int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_Carrier_Combo]";
            dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.Int).Value = agentId;
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllMovementTypes(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_MovementType_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllTerminals(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_Terminal_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllCurrencys(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Admin].[USP_Currency_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllotmentTypes( string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Umrah].[USP_AllotmentType_Combo]";
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetStaffs(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Travel].[USP_Staff_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllAgents(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Portal].[USP_Agent_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Cmd.Parameters.Add("@CountryId", SqlDbType.Int).Value = 0;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllBanks(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Admin].[USP_Bank_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllHotelTypes(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Portal].[USP_HotelType_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllRoomTypes(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Portal].[USP_RoomType_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllHotels(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Portal].[USP_Hotel_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllRoomAmentiy(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Portal].[USP_RoomAmenity_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllHotelAmentiy(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Portal].[USP_HotelAmenity_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetAllRoomAvailabilityTypes(int companyId, string language)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Portal].[USP_RoomAvailabilityType_Combo]";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }
    }
}
