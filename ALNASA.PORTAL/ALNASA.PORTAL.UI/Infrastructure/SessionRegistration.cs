using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.SystemWebAdapters.SessionState.Serialization;
using ALNASA.PORTAL.BOL.Admin;
namespace ALNASA.PORTAL.UI.Infrastructure;
public static class SessionRegistration
{
    public static void Configure(JsonSessionSerializerOptions options)
    {
        options.RegisterKey<string>("AdminGroupId");
        options.RegisterKey<int>("AllotmentType");
        options.RegisterKey<string>("AutoLogOutMins");
        options.RegisterKey<int>("B2CUserId");
        options.RegisterKey<string>("BranchId");
        options.RegisterKey<string>("BranchName");
        options.RegisterKey<int>("ChartLevel");
        options.RegisterKey<string>("CompanyAddress");
        options.RegisterKey<int>("CompanyId");
        options.RegisterKey<string>("CompanyName");
        options.RegisterKey<string>("CompanyNo");
        options.RegisterKey<string>("Currency");
        options.RegisterKey<string>("DashboardMenu");
        options.RegisterKey<string>("EmployeeId");
        options.RegisterKey<string>("FinEndDate");
        options.RegisterKey<string>("FinStartDate");
        options.RegisterKey<int>("FinYearId");
        options.RegisterKey<string>("GuestSessionId");
        options.RegisterKey<string>("HotelAddress");
        options.RegisterKey<string>("HotelBankInfo");
        options.RegisterKey<int>("HotelId");
        options.RegisterKey<string>("HotelName");
        options.RegisterKey<string>("HotelRegNo");
        options.RegisterKey<string>("IsClosed");
        options.RegisterKey<string>("IsPriceIncludingVat");
        options.RegisterKey<DateTime>("KeepSessionAlive");
        options.RegisterKey<string>("lang");
        options.RegisterKey<string>("Module");
        options.RegisterKey<int>("NoOfChartLevels");
        options.RegisterKey<string>("ReferenceId");
        options.RegisterKey<Guid>("SessionId");
        options.RegisterKey<int>("StateId");
        options.RegisterKey<string>("Tab1");
        options.RegisterKey<string>("Today");
        options.RegisterKey<string>("uid");
        options.RegisterKey<string>("UserFullName");
        options.RegisterKey<int>("UserId");
        options.RegisterKey<string>("UserName");
        options.RegisterKey<List<UserPrivileges>>("UserPrivileges");
        options.RegisterKey<string>("UserRoleFlag");
        options.RegisterKey<int>("UserRoleId");
        options.RegisterKey<string>("UserType");
        options.RegisterKey<string>("VatNo");
        options.RegisterKey<string>("VATorGST");
        options.RegisterKey<string>("VatPercent");
    }
}
