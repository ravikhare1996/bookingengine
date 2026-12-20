using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.DAL;
using System.Data;

namespace ALNASA.PORTAL.BLL
{
    public class Combos
    {

        public List<ComboData> GetNationalities()
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetNationalities().Tables[0];
            }
            catch(Exception ex)
            {

            }
            List<ComboData> companies = oDt.ToList<ComboData>();
            return companies;
        }

        public List<ComboData> GetCompanies(int? GroupId)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetCompanies(GroupId).Tables[0];
            }
            catch (Exception ex)
            {

            }
            List<ComboData> companies = oDt.ToList<ComboData>();
            companies.Insert(0, new ComboData() { id = "0", text = "All Companies" });
            return companies;
        }

        public List<ComboData> GetCompanyBanks(int companyId)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetCompanyBanks(companyId).Tables[0];
            }
            catch (Exception ex)
            {

            }
            List<ComboData> companies = oDt.ToList<ComboData>();
            return companies;
        }

        public List<ComboData> GetStates(int companyId, int countryId, string langauge)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetStates(companyId, countryId, langauge).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetCountries(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetCountries(companyId, language).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetCities(int countryId, int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetCities(countryId,companyId, language).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetUserRoles(int companyId, string module)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetUserRoles(companyId, module).Tables[0];
            }
            catch(Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetBranches(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetBranches(companyId, language).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetDivisions(int companyId)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetDivisions(companyId).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetLedgersAll(int companyId, int finYearId)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetLedgersAll(companyId, finYearId).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetLedgersAllByChartId(int companyId, int chartId)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetLedgersAllByChartId(companyId, chartId).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetCompleteChart(int companyId)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetCompleteChart(companyId).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetLastLevelChart(int companyId, string chartCode)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetLastLevelChart(companyId, chartCode).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetLedgersByChartCode(int companyId, string chartCode)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetLedgersByChartCode(companyId, chartCode).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetGroupByChartCode(int companyId, string chartCode)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetGroupByChartCode(companyId, chartCode).Tables[0];
            }
            catch(Exception ex)
            {
                string error = ex.Message;

            }
            return oDt.ToList<ComboData>();
        }

        public DataTable GetLedgersByChartCodeI(int companyId, string chartCode)
        {
            return new DAL.Combos().GetLedgersByChartCode(companyId, chartCode).Tables[0];
        }

        public List<ComboData> GetBankLedgers(int companyId, int finYearId)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetBankLedgers(companyId, finYearId).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetCashLedgers(int companyId, int finYearId)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetCashLedgers(companyId, finYearId).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetFinancialYears(int companyId)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetFinancialYears(companyId).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetEmployees(int companyId, string language, int DepartmentId = 0)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetEmployees(companyId, language, DepartmentId).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetVehicles(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetVehicles(companyId, language).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetParentUserLookup()
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetParentUserLookup().Tables[0];
            }
            catch (Exception ex)
            {

            }
            List<ComboData> sites = oDt.ToList<ComboData>();
            //sites.Insert(0, new ComboData() { id = "0", text = "All CDA" });
            return sites;
        }

        public List<ComboData> GetUserLookup(string lookUpType)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetUserLookup(lookUpType).Tables[0];
            }
            catch (Exception ex)
            {

            }
            List<ComboData> sites = oDt.ToList<ComboData>();
            //sites.Insert(0, new ComboData() { id = "0", text = "All CDA" });
            return sites;
        }

        public List<ComboData> GetUserRoles()
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetUserRoles().Tables[0];

            }
            catch (Exception ex)
            {

            }
            List<ComboData> userRoles = oDt.ToList<ComboData>();
            return userRoles;
        }

        public List<ComboData> GetCountries(string lang, int companyId)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetCountries(lang, companyId).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetCities(string lang, int countryid)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetCities(lang, countryid).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAreas(string lang, int countryId, int cityId = 0)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAreas(lang, countryId, cityId).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetEquityLedgers(int companyId)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetEquityLedgers(companyId).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetUsersAll(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetUsersAll(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetUserLookUp(int companyId, string parent, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetUserLookUp(companyId, parent, language).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetUserLookUp(int parentId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetUserLookUp(parentId, language).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllUnits(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllUnits(companyId, language).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllItemCategorys(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllItemCategorys(companyId, language).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllItems(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllItems(companyId, language).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllSuppliers(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllSuppliers(companyId, language).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllCustomers(int companyId, string language,int countryId=0)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllCustomers(companyId, language,countryId).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetCustomerBySupplier(int supplierId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetCustomerBySupplier(supplierId, language).Tables[0];
            }
            catch(Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllHotels(int cityId,int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllHotels(cityId,companyId, language).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetHotelsByAllotmentType(int allotmentTypeId, int companyId, string language, int countryId, int cityId)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetHotelsByAllotmentType(allotmentTypeId, companyId, language, countryId, cityId).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }
        public List<ComboData> GetHotelsByCityAndAllotmentType(int cityId, int allotmentTypeId, int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetHotelsByCityAndAllotmentType(cityId,allotmentTypeId, companyId, language).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllUmrahHotels(int locationId, int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllUmrahHotels(locationId, companyId, language).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllAgentHotels(int locationId, int agentId, int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllAgentHotels(locationId, agentId, companyId, language).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllRoutes(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllRoutes(companyId, language).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllTransportCompanys(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllTransportCompanys(companyId, language).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllGrades(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllGrades(companyId, language).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllJobTitles(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllJobTitles(companyId, language).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllEmployees(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllEmployees(companyId, language).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllDocumentTypes(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllDocumentTypes(companyId, language).Tables[0];
            }
            catch(Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllSalaryTypes(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllSalaryTypes(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllLeaveTypes(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllLeaveTypes(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllRoomTypes(int companyId, string language,int hotelId=0)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllRoomTypes(companyId, language, hotelId).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }
        public List<ComboData> GetAllRoomTypesWithAvailability(int companyId, string language, string fromDate, string toDate, int gcid)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllRoomTypesWithAvailability(companyId, language, fromDate, toDate, gcid).Tables[0];

                foreach (DataRow oDr in oDt.Rows)
                {
                    oDr["text"]= oDr["text"].ToString() +" ("+ oDr["val1"].ToString() + ")";
                }
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }
        public List<ComboData> GetAllPaymentTypes(int companyId, string language,bool all)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllPaymentTypes(companyId, language, all).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllMealTypes(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllMealTypes(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllRoomViews(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllRoomViews(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllFloors(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllFloors(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllHotelFloors(int companyId,int hotelId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllHotelFloors(companyId, hotelId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllBookingSites(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllBookingSites(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllRooms(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllRooms(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllRooms(int companyId, string language,int roomTypeId)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllRooms(companyId, language, roomTypeId).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllRooms(int companyId, string language,int hotelId, int roomTypeId)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllRooms(companyId, language, hotelId, roomTypeId).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllHousekeepers(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllHousekeepers(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetTimeComboData()
        {
            List<ComboData> timeComboData = new List<ComboData>();
            for (int h = 0; h < 24; h++)
            {
                int minutes = 0;
                for (int t = 0; t <= 11; t++)
                {
                    timeComboData.Add(new ComboData() { id = ("0" + h).Right(2) + ":" + ("0" + (minutes)).Right(2), text = ("0" + h).Right(2) + ":" + ("0" + (minutes)).Right(2) });
                    minutes += 5;
                }
            }
            return timeComboData;
        }

        public List<ComboData> GetAllCategories(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllCategories(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllRoomCharges(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllRoomCharges(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllDiscountTypes(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllDiscountTypes(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllLocations(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllLocations(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllSubLocations(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllSubLocations(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllAirLines(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllAirLines(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllUmrahLocations(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllUmrahLocations(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllMandoobs(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllMandoobs(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllVehicles(int companyId, int transportCompanyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllVehicles(companyId, transportCompanyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllDrivers(int companyId, int transportCompanyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllDrivers(companyId, transportCompanyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllTransportTypes(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllTransportTypes(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllTimes()
        {
            List<ComboData> comboData = new List<ComboData>();
            comboData.Add(new ComboData() { id = "01:00 AM", text = "01:00 AM" });
            comboData.Add(new ComboData() { id = "01:30 AM", text = "01:30 AM" });
            comboData.Add(new ComboData() { id = "02:00 AM", text = "02:00 AM" });
            comboData.Add(new ComboData() { id = "02:30 AM", text = "02:30 AM" });
            comboData.Add(new ComboData() { id = "03:00 AM", text = "03:00 AM" });
            comboData.Add(new ComboData() { id = "03:30 AM", text = "03:30 AM" });
            comboData.Add(new ComboData() { id = "04:00 AM", text = "04:00 AM" });
            comboData.Add(new ComboData() { id = "04:30 AM", text = "04:30 AM" });
            comboData.Add(new ComboData() { id = "05:00 AM", text = "05:00 AM" });
            comboData.Add(new ComboData() { id = "05:30 AM", text = "05:30 AM" });
            comboData.Add(new ComboData() { id = "06:00 AM", text = "06:00 AM" });
            comboData.Add(new ComboData() { id = "06:30 AM", text = "06:30 AM" });
            comboData.Add(new ComboData() { id = "07:00 AM", text = "07:00 AM" });
            comboData.Add(new ComboData() { id = "07:30 AM", text = "07:30 AM" });
            comboData.Add(new ComboData() { id = "08:00 AM", text = "08:00 AM" });
            comboData.Add(new ComboData() { id = "08:30 AM", text = "08:30 AM" });
            comboData.Add(new ComboData() { id = "09:00 AM", text = "09:00 AM" });
            comboData.Add(new ComboData() { id = "09:30 AM", text = "09:30 AM" });
            comboData.Add(new ComboData() { id = "10:00 AM", text = "10:00 AM" });
            comboData.Add(new ComboData() { id = "10:30 AM", text = "10:30 AM" });
            comboData.Add(new ComboData() { id = "11:00 AM", text = "11:00 AM" });
            comboData.Add(new ComboData() { id = "11:30 AM", text = "11:30 AM" });
            comboData.Add(new ComboData() { id = "12:00 PM", text = "12:00 PM" });
            comboData.Add(new ComboData() { id = "12:30 PM", text = "12:30 PM" });

            comboData.Add(new ComboData() { id = "01:00 PM", text = "01:00 PM" });
            comboData.Add(new ComboData() { id = "01:30 PM", text = "01:30 PM" });
            comboData.Add(new ComboData() { id = "02:00 PM", text = "02:00 PM" });
            comboData.Add(new ComboData() { id = "02:30 PM", text = "02:30 PM" });
            comboData.Add(new ComboData() { id = "03:00 PM", text = "03:00 PM" });
            comboData.Add(new ComboData() { id = "03:30 PM", text = "03:30 PM" });
            comboData.Add(new ComboData() { id = "04:00 PM", text = "04:00 PM" });
            comboData.Add(new ComboData() { id = "04:30 PM", text = "04:30 PM" });
            comboData.Add(new ComboData() { id = "05:00 PM", text = "05:00 PM" });
            comboData.Add(new ComboData() { id = "05:30 PM", text = "05:30 PM" });
            comboData.Add(new ComboData() { id = "06:00 PM", text = "06:00 PM" });
            comboData.Add(new ComboData() { id = "06:30 PM", text = "06:30 PM" });
            comboData.Add(new ComboData() { id = "07:00 PM", text = "07:00 PM" });
            comboData.Add(new ComboData() { id = "07:30 PM", text = "07:30 PM" });
            comboData.Add(new ComboData() { id = "08:00 PM", text = "08:00 PM" });
            comboData.Add(new ComboData() { id = "08:30 PM", text = "08:30 PM" });
            comboData.Add(new ComboData() { id = "09:00 PM", text = "09:00 PM" });
            comboData.Add(new ComboData() { id = "09:30 PM", text = "09:30 PM" });
            comboData.Add(new ComboData() { id = "10:00 PM", text = "10:00 PM" });
            comboData.Add(new ComboData() { id = "10:30 PM", text = "10:30 PM" });
            comboData.Add(new ComboData() { id = "11:00 PM", text = "11:00 PM" });
            comboData.Add(new ComboData() { id = "11:30 PM", text = "11:30 PM" });
            comboData.Add(new ComboData() { id = "12:00 AM", text = "12:00 AM" });
            comboData.Add(new ComboData() { id = "12:30 AM", text = "12:30 AM" });

            return comboData;
        }

        public List<ComboData> GetAllSectors(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllSectors(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllSubAgents(int companyId, string language,int agentId)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllSubAgents(companyId, language, agentId).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllCycles(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllCycles(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllGroupLeaders(int agentId,int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllGroupLeaders(agentId,companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllCarriers(int agentId,int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllCarriers(agentId,companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllMovementTypes(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllMovementTypes(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllTerminals(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllTerminals(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllCurrencys(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllCurrencys(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllotmentTypes(string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllotmentTypes(language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetStaffs(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetStaffs(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllAgents(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllAgents(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllBanks(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllBanks(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllHotelTypes(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllHotelTypes(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllRoomTypes(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllRoomTypes(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllHotels(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllHotels(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllRoomAmentiy(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllRoomAmentiy(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllHotelAmentiy(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllHotelAmentiy(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }

        public List<ComboData> GetAllRoomAvailabilityTypes(int companyId, string language)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Combos().GetAllRoomAvailabilityTypes(companyId, language).Tables[0];
            }
            catch (Exception ex)
            {

            }
            return oDt.ToList<ComboData>();
        }
    }
}
namespace ALNASA.PORTAL
{
    public static class Extension
    {
        public static string Right(this string value, int length)
        {
            return value.Substring(value.Length - length);
        }
    }
}
