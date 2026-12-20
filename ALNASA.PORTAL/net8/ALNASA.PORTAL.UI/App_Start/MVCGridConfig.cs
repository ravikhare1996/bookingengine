using MVCGrid.Models;
using MVCGrid.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ALNASA.PORTAL.UI.Models;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BLL;
using ALNASA.PORTAL.BOL.Admin;
using ALNASA.PORTAL.BLL.Admin;
using ALNASA.PORTAL.BOL.Finance;
using ALNASA.PORTAL.BLL.Finance;
using System.Data;
using System.Globalization;
using System.Threading;
using ALNASA.PORTAL.UI.Controllers;
using ALNASA.PORTAL.Common;
using System.Text;
using Newtonsoft.Json;

namespace ALNASA.PORTAL.UI
{
    public class MVCGridConfig
    {
        public static void RegisterGrids()
        {
            MVCGridDefinitionTable.Clear();

            RegisterAdminGrids();

            RegisterFinanceGrids();

            RegisterHRGrids();

            RegisterSalesGrids();

            RegisterTravelGrids();

            RegisterPortalGrids();

        }

        public static void RegisterAdminGrids() {
            ColumnDefaults colDefauls = new ColumnDefaults()
            {
                EnableSorting = true,
                IsSearchable = true
            };

            #region ============== Company Grid ======================================
            MVCGridDefinitionTable.Add("CompanyGrid", new MVCGridBuilder<tCompanys>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "CMPCompanyName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .AddColumns(cols =>
                {
                    cols.Add("CMPCompanyName").WithHeaderText(BOL.Resources.Labels.CompanyName)
                        .WithValueExpression(p => p.CMPCompanyName.ToString()).WithIsSearchable(true);
                    cols.Add("CMPShortName").WithHeaderText(BOL.Resources.Labels.CompanyShortName)
                        .WithValueExpression(p => p.CMPShortName)
                        .WithVisibility(true, true).WithIsSearchable(true);
                    cols.Add("CompanyNo").WithHeaderText(BOL.Resources.Labels.CompanyNo)
                        .WithValueExpression(p => p.CompanyNo)
                        .WithVisibility(true, true).WithIsSearchable(true);
                    cols.Add("CMPEmail").WithHeaderText(BOL.Resources.Labels.Email)
                        .WithValueExpression(p => p.CMPEmail)
                        .WithVisibility(visible: false, allowChangeVisibility: true)
                        .WithSorting(false).WithIsSearchable(true);
                    cols.Add("CMPPhone").WithHeaderText(BOL.Resources.Labels.Phone)
                        .WithValueExpression(p => p.CMPPhone)
                         .WithVisibility(visible: true, allowChangeVisibility: true)
                         .WithIsSearchable(true);
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "Company", new { id = p.CompanyID }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddCompany\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridNew")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<tCompanys>();
                    var options = context.QueryOptions;

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Admin].[Fn_tCompanys_SellAll]()";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<tCompanys> loc = new List<tCompanys>();
                    result.Items = oDs.Tables[0].ToList<tCompanys>();
                    return new QueryResult<tCompanys>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Company Grid ======================================

            #region ============== User Grid ======================================
            MVCGridDefinitionTable.Add("UserGrid", new MVCGridBuilder<tUsers>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "UserName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("UserId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Module")
                .AddColumns(cols =>
                {
                    cols.Add("UserName").WithHeaderText(BOL.Resources.Labels.UserName)
                        .WithValueExpression(p => p.UserName.ToString()).WithIsSearchable(true);
                    cols.Add("FullName").WithHeaderText(BOL.Resources.Labels.FullName)
                       .WithValueExpression(p => p.FullName.ToString()).WithIsSearchable(true);
                    cols.Add("Email").WithHeaderText(BOL.Resources.Labels.Email)
                       .WithValueExpression(p => p.Email.ToString()).WithIsSearchable(true);
                    cols.Add("UserRole").WithHeaderText(BOL.Resources.Labels.UserRole)
                        .WithValueExpression(p => p.UserRole.ToString()).WithIsSearchable(true);
                    cols.Add("Reset").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.Password)
                        .WithSorting(false)
                        .WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => p.UserId.ToString())
                        .WithValueTemplate("<a dataId='{Model.UserId}' class='btn btn-primary btn-xs passReset' ><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Reset + "</span></a>");
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                        .WithSorting(false)
                        .WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                        .WithValueTemplate("<input type='checkbox' class='minimal chkposting' {Value} dataId='{Model.UserId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "Users", new { id = p.UserId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddUser\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridUsers")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<tUsers>();
                    var options = context.QueryOptions;

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Admin].[Fn_tUsers_SellAll](" + options.GetPageParameterString("CompanyId") + "," + options.GetPageParameterString("UserId") + ",'" + options.GetPageParameterString("Language") + "','" + options.GetPageParameterString("Module") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new Company().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new Company().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<tUsers> loc = new List<tUsers>();
                    result.Items = oDs.Tables[0].ToList<tUsers>();
                    return new QueryResult<tUsers>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion//============== End Division Grid ======================================

            #region ============== User Role Grid ======================================
            MVCGridDefinitionTable.Add("UserRoleGrid", new MVCGridBuilder<tUserRoles>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "UserRoleName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Module")
                .AddColumns(cols =>
                {
                    cols.Add("UserRoleName").WithHeaderText(BOL.Resources.Labels.UserRoleName)
                        .WithValueExpression(p => p.UserRoleName.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels.Description)
                        .WithValueExpression(p => p.Description)
                        .WithVisibility(visible: true, allowChangeVisibility: true)
                        .WithSorting(false).WithIsSearchable(true);
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "UserRole", new { id = p.UserRoleId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddUserRole\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridNew")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<tUserRoles>();
                    var options = context.QueryOptions;

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Admin].[Fn_tUserRoles_SellAll](" + options.GetPageParameterString("CompanyId") + ",'"+ options.GetPageParameterString("Module") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new Company().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new Company().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<tUserRoles> loc = new List<tUserRoles>();
                    result.Items = oDs.Tables[0].ToList<tUserRoles>();
                    return new QueryResult<tUserRoles>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End User Role Grid ======================================

            #region ============== Audit Log Grid ======================================
            MVCGridDefinitionTable.Add("AuditLogGrid", new MVCGridBuilder<tTableLog>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "TableLogId", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search", "fieldName1", "actionType1", "dataType1", "fromDate1", "toDate1")
                .WithPageParameterNames("TableName")
                .WithPageParameterNames("PKValue")
                .WithPageParameterNames("Master")
                .AddColumns(cols =>
                {
                    cols.Add("FieldName").WithHeaderText("Field Name")
                        .WithValueExpression(p => p.FieldName.ToString()).WithSorting(false);
                    cols.Add("ActionType").WithHeaderText("Action Type")
                        .WithValueExpression(p => p.ActionType.ToString()).WithSorting(false);
                    cols.Add("DataType").WithHeaderText("Data Type")
                        .WithValueExpression(p => p.DataType.ToString()).WithSorting(false);
                    cols.Add("OldValue").WithHeaderText("Old Value")
                        .WithValueExpression(p => p.OldValue.ToString()).WithSorting(false);
                    cols.Add("NewValue").WithHeaderText("New Value")
                        .WithValueExpression(p => p.NewValue.ToString()).WithSorting(false);
                    cols.Add("UserName").WithHeaderText("User Name")
                        .WithValueExpression(p => p.UserName.ToString()).WithSorting(false);
                    cols.Add("UpdatedDate").WithHeaderText("UpdatedDate")
                        .WithValueExpression(p => p.UpdatedDate.ToString()).WithSorting(false);
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridNew")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<tTableLog>();
                    var options = context.QueryOptions;

                    string Master = options.GetPageParameterString("Master");
                    string tableName = options.GetPageParameterString("TableName");
                    string pKValue = options.GetPageParameterString("PKValue");
                    string fieldName = "0";
                    string actionType = "0";
                    string dataType = "0";
                    string fromDate = MyDateTime.Now.ToString();
                    string toDate = MyDateTime.Now.ToString();

                    if (Master == "1")
                        options.ColumnVisibility[2].Visible = false;
                    else
                        options.ColumnVisibility[2].Visible = true;

                    if (options.GetAdditionalQueryOptionString("fieldName1") != null)
                        fieldName = options.GetAdditionalQueryOptionString("fieldName1");
                    if (options.GetAdditionalQueryOptionString("actionType1") != null)
                        actionType = options.GetAdditionalQueryOptionString("actionType1");
                    if (options.GetAdditionalQueryOptionString("dataType1") != null)
                        dataType = options.GetAdditionalQueryOptionString("dataType1");
                    if (options.GetAdditionalQueryOptionString("fromDate1") != null)
                        fromDate = options.GetAdditionalQueryOptionString("fromDate1");
                    if (options.GetAdditionalQueryOptionString("toDate1") != null)
                        toDate = options.GetAdditionalQueryOptionString("toDate1");

                    GridParram gridParram = new GridParram();
                    if (Master == "1")
                        gridParram.FunctionDetails = "[Admin].[Fn_TableLog_SellAll]('" + tableName + "','" + pKValue + "','" + fieldName + "','" + actionType + "','" + dataType + "','" + fromDate + "','" + toDate + "')";
                    else
                        gridParram.FunctionDetails = tableName + "('" + tableName + "','" + pKValue + "','" + fieldName + "','" + actionType + "','" + dataType + "','" + fromDate + "','" + toDate + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = "convert(datetime,UpdatedDate)";
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new Company().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new Company().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<tTableLog> loc = new List<tTableLog>();
                    result.Items = oDs.Tables[0].ToList<tTableLog>();
                    return new QueryResult<tTableLog>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion//============== End Division Grid ======================================

            #region ============== Country Grid ======================================
            MVCGridDefinitionTable.Add("CountryGrid", new MVCGridBuilder<BOL.Admin.tCountries>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "CountryName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("CountryName").WithHeaderText(BOL.Resources.Labels.CountryName)
                        .WithValueExpression(p => p.CountryName.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.CountryId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "Country", new { id = p.CountryId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddCountry\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tCountries','{Model.CountryId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Admin.tCountries>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Admin].[Fn_tCountrys_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Admin.tCountries> loc = new List<BOL.Admin.tCountries>();
                    result.Items = oDs.Tables[0].ToList<BOL.Admin.tCountries>();
                    return new QueryResult<BOL.Admin.tCountries>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Country Grid ======================================

            #region ============== Currency Grid ======================================
            MVCGridDefinitionTable.Add("CurrencyGrid", new MVCGridBuilder<BOL.Admin.tCurrencies>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "CurrencyName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("CountryName").WithHeaderText(BOL.Resources.Labels.CountryName)
                        .WithValueExpression(p => p.CurrencyName.ToString()).WithIsSearchable(true);
                    cols.Add("CurrencyName").WithHeaderText(BOL.Resources.Labels.CurrencyName)
                       .WithValueExpression(p => p.CurrencyName.ToString()).WithIsSearchable(true);
                    cols.Add("CurrencyCode").WithHeaderText(BOL.Resources.Labels.CurrencyCode)
                       .WithValueExpression(p => p.CurrencyCode.ToString()).WithIsSearchable(true);
                    cols.Add("CurrencySymbol").WithHeaderText(BOL.Resources.Labels.CurrencySymbol)
                       .WithValueExpression(p => p.CurrencyName.ToString()).WithIsSearchable(true);
                    cols.Add("MinorUnit").WithHeaderText(BOL.Resources.Labels.MinorUnit)
                       .WithValueExpression(p => p.CurrencyName.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.CurrencyId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "Currency", new { id = p.CurrencyId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddCurrency\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tCurrencies','{Model.CurrencyId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Admin.tCurrencies>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Admin].[Fn_tCurrencys_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Admin.tCurrencies> loc = new List<BOL.Admin.tCurrencies>();
                    result.Items = oDs.Tables[0].ToList<BOL.Admin.tCurrencies>();
                    return new QueryResult<BOL.Admin.tCurrencies>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Currency Grid ======================================

            #region ============== City Grid ======================================
            MVCGridDefinitionTable.Add("CityGrid", new MVCGridBuilder<BOL.Admin.tCities>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "CityName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("CityName").WithHeaderText(BOL.Resources.Labels.CityName)
                        .WithValueExpression(p => p.CityName.ToString()).WithIsSearchable(true);
                    cols.Add("CountryName").WithHeaderText(BOL.Resources.Labels.CountryName)
                       .WithValueExpression(p => p.CountryName.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.CityId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "City", new { id = p.CityId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddCity\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tCities','{Model.CityId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Admin.tCities>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Admin].[Fn_tCitys_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Admin.tCities> loc = new List<BOL.Admin.tCities>();
                    result.Items = oDs.Tables[0].ToList<BOL.Admin.tCities>();
                    return new QueryResult<BOL.Admin.tCities>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End City Grid ======================================

            #region ============== User Activity Grid ======================================
            MVCGridDefinitionTable.Add("UserActivityGrid", new MVCGridBuilder<BOL.Admin.tUserActivitys>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "SLNO", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search", "fromDate", "toDate")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("SLNO").WithHeaderText(BOL.Resources.Labels_Umrah.SLNO)
                        .WithValueExpression(p => p.SLNO.ToString()).WithIsSearchable(true);
                    cols.Add("UserName").WithHeaderText(BOL.Resources.Labels.UserName)
                       .WithValueExpression(p => p.UserName.ToString()).WithIsSearchable(true);
                    cols.Add("IPAddress").WithHeaderText("IP Address")
                       .WithValueExpression(p => p.IPAddress.ToString()).WithIsSearchable(true);
                    cols.Add("CountryName").WithHeaderText(BOL.Resources.Labels_Umrah.Country)
                       .WithValueExpression(p => p.CountryName.ToString()).WithIsSearchable(true);
                    cols.Add("RegionName").WithHeaderText("Region")
                       .WithValueExpression(p => p.RegionName.ToString()).WithIsSearchable(true);
                    cols.Add("CityName").WithHeaderText(BOL.Resources.Labels_Umrah.City)
                       .WithValueExpression(p => p.CityName.ToString()).WithIsSearchable(true);
                    cols.Add("LoginDate").WithHeaderText("Login Date")
                       .WithValueExpression(p => p.LoginDate.ToString()).WithIsSearchable(true);
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridNew")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Admin.tUserActivitys>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }
                    string toDate = DateTime.Now.ToString("dd/MM/yyyy");
                    string fromDate = DateTime.Now.ToString("dd/MM/yyyy");

                    if (options.GetAdditionalQueryOptionString("fromDate") != null)
                        fromDate = options.GetAdditionalQueryOptionString("fromDate");
                    if (options.GetAdditionalQueryOptionString("toDate") != null)
                        toDate = options.GetAdditionalQueryOptionString("toDate");

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Admin].[Fn_tUserActivitys_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "','" + fromDate + "','" + toDate + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Admin.tUserActivitys> loc = new List<BOL.Admin.tUserActivitys>();
                    result.Items = oDs.Tables[0].ToList<BOL.Admin.tUserActivitys>();
                    return new QueryResult<BOL.Admin.tUserActivitys>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End City Grid ======================================

            #region ============== TermsAndCondition Grid ======================================
            MVCGridDefinitionTable.Add("TermsAndConditionGrid", new MVCGridBuilder<BOL.Admin.tTermsAndConditions>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "TermsAndCondition", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search", "_forId")
                .WithPageParameterNames("ForId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("TermsAndCondition").WithHeaderText(BOL.Resources.Labels_Admin.TermsAndCondition)
                        .WithValueExpression(p => p.TermsAndCondition.ToString()).WithIsSearchable(true);
                    cols.Add("TextBold").WithHeaderText(BOL.Resources.Labels_Admin.TextBold)
                        .WithValueExpression(p => p.TextBoldText.ToString()).WithIsSearchable(true);
                    cols.Add("SequenceNo").WithHeaderText(BOL.Resources.Labels_Admin.SequenceNo)
                        .WithValueExpression(p => p.SequenceNo.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.TACID}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "TermsAndCondition", new { id = p.TACID }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddTermsAndCondition\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tTermsAndConditions','{Model.TACID}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Admin.tTermsAndConditions>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    string _forId = options.GetPageParameterString("ForId");
                    if (options.GetAdditionalQueryOptionString("_forId") != null)
                        _forId = options.GetAdditionalQueryOptionString("_forId");

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Admin].[Fn_tTermsAndConditions_SellAll](" + _forId + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Admin.tTermsAndConditions> loc = new List<BOL.Admin.tTermsAndConditions>();
                    result.Items = oDs.Tables[0].ToList<BOL.Admin.tTermsAndConditions>();
                    return new QueryResult<BOL.Admin.tTermsAndConditions>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End TermsAndCondition Grid ======================================

            #region ============== CompanyBank Grid ======================================
            MVCGridDefinitionTable.Add("CompanyBankGrid", new MVCGridBuilder<BOL.Admin.tCompanyBanks>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "BankName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("BankName").WithHeaderText(BOL.Resources.Labels.BankName)
                        .WithValueExpression(p => p.BankName.ToString()).WithIsSearchable(true);
                    cols.Add("AccountName").WithHeaderText(BOL.Resources.Labels.AccountName)
                       .WithValueExpression(p => p.AccountName.ToString()).WithIsSearchable(true);
                    cols.Add("AccountNo").WithHeaderText(BOL.Resources.Labels.AccountNo)
                       .WithValueExpression(p => p.AccountNo.ToString()).WithIsSearchable(true);
                    cols.Add("IBAN").WithHeaderText(BOL.Resources.Labels.IBAN)
                       .WithValueExpression(p => p.IBAN.ToString()).WithIsSearchable(true);
                    cols.Add("SwiftCode").WithHeaderText(BOL.Resources.Labels.SwiftCode)
                       .WithValueExpression(p => p.SwiftCode.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.CBId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "CompanyBank", new { id = p.CBId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddCompanyBank\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tCountries','{Model.CBId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Admin.tCompanyBanks>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Admin].[Fn_tCompanyBanks_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Admin.tCompanyBanks> loc = new List<BOL.Admin.tCompanyBanks>();
                    result.Items = oDs.Tables[0].ToList<BOL.Admin.tCompanyBanks>();
                    return new QueryResult<BOL.Admin.tCompanyBanks>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Country Grid ======================================

            #region ============== State Grid ======================================
            MVCGridDefinitionTable.Add("StateGrid", new MVCGridBuilder<BOL.Admin.tStates>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "StateName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("StateName").WithHeaderText(BOL.Resources.Labels.StateName)
                        .WithValueExpression(p => p.StateName.ToString()).WithIsSearchable(true);
                    cols.Add("CountryName").WithHeaderText(BOL.Resources.Labels.CountryName)
                       .WithValueExpression(p => p.CountryName.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.StateId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "State", new { id = p.StateId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddState\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tStates','{Model.StateId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Admin.tStates>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Admin].[Fn_tStates_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Admin.tStates> loc = new List<BOL.Admin.tStates>();
                    result.Items = oDs.Tables[0].ToList<BOL.Admin.tStates>();
                    return new QueryResult<BOL.Admin.tStates>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End State Grid ======================================

            #region ============== Bank Grid ======================================
            MVCGridDefinitionTable.Add("BankGrid", new MVCGridBuilder<BOL.Admin.tBanks>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "BankName", defaultSortDirection: SortDirection.Dsc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("BankName").WithHeaderText(BOL.Resources.Labels.BankName)
                        .WithValueExpression(p => p.BankName.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels.Description)
                        .WithValueExpression(p => p.Description.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.BankId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "Bank", new { id = p.BankId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddBank\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tBanks','{Model.BankId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Admin.tBanks>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Admin].[Fn_tBanks_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Admin.tBanks> loc = new List<BOL.Admin.tBanks>();
                    result.Items = oDs.Tables[0].ToList<BOL.Admin.tBanks>();
                    return new QueryResult<BOL.Admin.tBanks>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End CurrencyExchange Grid ======================================
        }

        public static void RegisterFinanceGrids()
        {
            ColumnDefaults colDefauls = new ColumnDefaults()
            {
                EnableSorting = true,
                IsSearchable = true
            };

            #region ============== Branch Grid ======================================
            MVCGridDefinitionTable.Add("BranchGrid", new MVCGridBuilder<BOL.Finance.tBranches>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "BranchName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("BranchName").WithHeaderText(BOL.Resources.Labels_Finance.BranchName)
                        .WithValueExpression(p => p.BranchName.ToString()).WithIsSearchable(true);
                    cols.Add("Email").WithHeaderText(BOL.Resources.Labels_Finance.Email)
                        .WithValueExpression(p => p.Email)
                        .WithVisibility(visible: false, allowChangeVisibility: true)
                        .WithSorting(false).WithIsSearchable(true);
                    cols.Add("Phone").WithHeaderText(BOL.Resources.Labels_Finance.Phone)
                        .WithValueExpression(p => p.Phone)
                         .WithVisibility(visible: true, allowChangeVisibility: true)
                         .WithIsSearchable(true);
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "Branch", new { id = p.BranchId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddBranch\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tBranches','{Model.BranchId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridNew")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Finance.tBranches>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 6 && arrPermissions[5] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 4 && arrPermissions[3] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Admin].[Fn_tBranches_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Finance.tBranches> loc = new List<BOL.Finance.tBranches>();
                    result.Items = oDs.Tables[0].ToList<BOL.Finance.tBranches>();
                    return new QueryResult<BOL.Finance.tBranches>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Branch Grid ======================================

            #region ============== Voucher Grid ======================================
            MVCGridDefinitionTable.Add("VoucherGrid", new MVCGridBuilder<tVoucherMasters>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "VoucherId", defaultSortDirection: SortDirection.Dsc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search", "voucherInfo", "xtype", "fromDate", "toDate")
                .AddColumns(cols =>
                {
                    cols.Add("Edit").WithHtmlEncoding(false)
                          .WithSorting(false)
                          .WithHeaderText("").WithColumnWidth("60px").WithTextAlignment("center")
                          .WithValueExpression((p, c) => c.UrlHelper.Action("View", "Voucher", new { id = p.VoucherID }))
                          .WithValueTemplate(@"
                            <div class='dropdown'>
                                    <button style='padding:4px;padding-left:10px;padding-right:10px;margin-top:-3px;' class='btn btn-default dropdown-toggle' type='button' id='dropdownMenu1' data-toggle='dropdown' aria-haspopup='true' aria-expanded='true'>
                                        <span class=' glyphicon glyphicon-th-list' aria-hidden='true'></span>
                                    </button>
                                    <ul class='dropdown-menu' aria-labelledby='dropdownMenu1'>
                                    <li><a href='{Value}' role='button'data-ajax='true' data-ajax-begin='OnBegin' data-ajax-complete='OnComplete' data-ajax-failure='OnFailure' data-ajax-method='POST' data-ajax-mode='replace' data-ajax-success='OnSuccessEdit' data-ajax-update='#divAddVoucher'><i class='glyphicon glyphicon-chevron-right'></i><span>&nbsp;" + Resources.Common.Edit + @"</span></a></li>
                                    <li><a href='/Voucher/Copy/{Model.VoucherID}' role='button'data-ajax='true' data-ajax-begin='OnBegin' data-ajax-complete='OnComplete' data-ajax-failure='OnFailure' data-ajax-method='POST' data-ajax-mode='replace' data-ajax-success='OnSuccessEdit' data-ajax-update='#divAddVoucher'><i class='glyphicon glyphicon-chevron-right'></i><span>&nbsp;" + Resources.Common.Copy + @"</span></a></li>
                                    <li><a href='#' onclick='ExportVoucherToPDF({Model.VoucherID})'><i class='glyphicon glyphicon-chevron-right'></i><span>&nbsp;PDF</span></a</li>
                                    <li><a href='#' onclick=fnOpenAuditLog('[Admin].[Fn_tVouchers_Log]','{Model.VoucherID}',0)><i class='glyphicon glyphicon-chevron-right'></i>&nbsp;Audit Log <span></span></a></li>
                                    </ul>
                                </div>                                  
                            ");

                    cols.Add("VOMVoucherNo").WithHeaderText(BOL.Resources.Labels_Finance.VoucherNo)
                        .WithValueExpression(p => p.VOMVoucherNo.ToString()).WithIsSearchable(true)
                        .WithCellCssClassExpression(p => p.PaymentReceiptStatusCSS.ToString());

                    //cols.Add("VOMVoucherDate").WithHeaderText(BOL.Resources.Labels.VoucherDate)
                    //   .WithValueExpression(p => p.VOMVoucherDate.ToString()).WithIsSearchable(true)
                    //   .WithCellCssClassExpression(p => p.PaymentReceiptStatusCSS.ToString());

                    cols.Add("convert(datetime,VOMVoucherDate)").WithHeaderText(BOL.Resources.Labels_Finance.Date)
                       .WithValueExpression(p => p.VOMVoucherDate.ToString()).WithSorting(true)
                       .WithCellCssClassExpression(p => p.PaymentReceiptStatusCSS.ToString());

                    cols.Add("VOMManualVoucherNo").WithHeaderText(BOL.Resources.Labels_Finance.Description)
                        .WithValueExpression(p => p.VOMDescription)
                        .WithVisibility(visible: true, allowChangeVisibility: true)
                        .WithSorting(false).WithIsSearchable(true)
                        .WithCellCssClassExpression(p => p.PaymentReceiptStatusCSS.ToString());
                    cols.Add("DeletedText").WithHeaderText(BOL.Resources.Labels_Finance.Deleted)
                        .WithValueExpression(p => p.DeletedText)
                        .WithVisibility(visible: true, allowChangeVisibility: true)
                        .WithSorting(false).WithIsSearchable(true)
                        .WithCellCssClassExpression(p => p.PaymentReceiptStatusCSS.ToString());

                    cols.Add("PostedText").WithHeaderText(BOL.Resources.Labels_Finance.Posted)
                       .WithValueExpression(p => p.PostedText)
                       .WithVisibility(visible: false, allowChangeVisibility: true)
                       .WithSorting(false).WithIsSearchable(true)
                       .WithCellCssClassExpression(p => p.PaymentReceiptStatusCSS.ToString());

                    cols.Add("Amount").WithHeaderText(BOL.Resources.Labels_Finance.Amount)
                       .WithValueExpression(p => p.Amount)
                       .WithVisibility(visible: true, allowChangeVisibility: true)
                       .WithSorting(false).WithIsSearchable(true).WithTextAlignment("right")
                       .WithCellCssClassExpression(p => p.Amount.ToString());

                    //cols.Add("Type").WithHeaderText(BOL.Resources.Labels.Type)
                    //    .WithValueExpression(p => p.Type)
                    //    .WithVisibility(visible: true, allowChangeVisibility: true)
                    //    .WithSorting(true).WithIsSearchable(true)
                    //    .WithCellCssClassExpression(p => p.PaymentReceiptStatusCSS.ToString());


                    //cols.Add("PDF").WithHtmlEncoding(false)
                    //    .WithSorting(false)
                    //    .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                    //    .WithValueTemplate("<a href='#' class='btn btn-primary btn-xs btnVoucherPDF' data-VoucherId='{Model.VoucherID}'><i class=\"glyphicon glyphicon-edit\"></i> <span>&nbsp;PDF</span></a>");
                    //cols.Add("Copy").WithHtmlEncoding(false)
                    //    .WithSorting(false)
                    //    .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                    //    .WithValueExpression((p, c) => c.UrlHelper.Action("Copy", "Voucher", new { id = p.VoucherID }))
                    //    .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddVoucher\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Copy + "</span></a>");
                    //cols.Add("View").WithHtmlEncoding(false)
                    //    .WithSorting(false)
                    //    .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                    //    .WithValueExpression((p, c) => c.UrlHelper.Action("View", "Voucher", new { id = p.VoucherID }))
                    //    .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddVoucher\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    //cols.Add("Log").WithHtmlEncoding(false)
                    //   .WithSorting(false)
                    //   .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                    //   .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('[Admin].[Fn_tVouchers_Log]','{Model.VoucherID}',0)><i class=\"fa fa-table\"></i> <span></span></a>");

                    cols.Add("PaymentType").WithHeaderText(BOL.Resources.Labels_Finance.PaymentType)
                        .WithValueExpression(p => p.PaymentType.ToString()).WithIsSearchable(true)
                        .WithCellCssClassExpression(p => p.PaymentReceiptStatusCSS.ToString());
                    cols.Add("PayFrom").WithHeaderText(BOL.Resources.Labels_Finance.PayFrom)
                        .WithValueExpression(p => p.PayFrom.ToString()).WithIsSearchable(true)
                        .WithCellCssClassExpression(p => p.PaymentReceiptStatusCSS.ToString());
                    cols.Add("PayTo").WithHeaderText(BOL.Resources.Labels_Finance.PayTo)
                        .WithValueExpression(p => p.PayTo.ToString()).WithIsSearchable(true)
                        .WithCellCssClassExpression(p => p.PaymentReceiptStatusCSS.ToString());
                    cols.Add("Branch").WithHeaderText(BOL.Resources.Labels_Finance.Branch)
                        .WithValueExpression(p => p.Branch.ToString()).WithIsSearchable(true)
                        .WithCellCssClassExpression(p => p.PaymentReceiptStatusCSS.ToString());
                    cols.Add("CostCentre").WithHeaderText(BOL.Resources.Labels_Finance.CostCenter)
                        .WithValueExpression(p => p.CostCentre.ToString()).WithIsSearchable(true)
                        .WithCellCssClassExpression(p => p.PaymentReceiptStatusCSS.ToString());
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridVoucher")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                .WithPageParameterNames("VoucherType")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("FinYearId")
                .WithPageParameterNames("Permissions")
                .WithPageParameterNames("FromDate")
                .WithPageParameterNames("ToDate")
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<tVoucherMasters>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    //if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    //{
                    //    options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    //}

                    //if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    //{
                    //    options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    //}

                    //if (arrPermissions.Length >= 6 && arrPermissions[5] == '0')
                    //{
                    //    options.ColumnVisibility[options.ColumnVisibility.Count - 4].Visible = false;
                    //}

                    string voucherInfo = "";
                    string companyId = options.GetPageParameterString("CompanyId");
                    string finYearId = options.GetPageParameterString("FinYearId");
                    string voucherType = options.GetPageParameterString("VoucherType");
                    string type = "-1";
                    if (voucherType == "J") {
                        options.ColumnVisibility[6].Visible = false;
                        options.ColumnVisibility[7].Visible = false;
                        options.ColumnVisibility[8].Visible = false;
                        options.ColumnVisibility[9].Visible = false;
                        options.ColumnVisibility[10].Visible = false;
                        options.ColumnVisibility[11].Visible = false;
                    }
                    else if (voucherType == "P")
                    {
                        options.ColumnVisibility[9].Visible = false;
                    }
                    else if (voucherType == "R")
                    {
                        options.ColumnVisibility[8].Visible = false;
                    }
                    //string fromDate = "01/" + DateTime.Now.Month + "/" + (DateTime.Now.Year);
                    //string toDate = DateTime.Today.ToString(ALNASA.PORTAL.Common.Settings.dateFormat, new System.Globalization.CultureInfo("en"));
                    string fromDate = options.GetPageParameterString("FromDate");
                    string toDate = options.GetPageParameterString("ToDate");
                    if (options.GetAdditionalQueryOptionString("fromDate") != null)
                        fromDate = options.GetAdditionalQueryOptionString("fromDate");
                    if (options.GetAdditionalQueryOptionString("toDate") != null)
                        toDate = options.GetAdditionalQueryOptionString("toDate");
                    if (options.GetAdditionalQueryOptionString("xtype") != null)
                        type = options.GetAdditionalQueryOptionString("xtype");

                    voucherInfo = companyId + "," + finYearId + ",'" + voucherType + "','" + type + "','" + fromDate + "','" + toDate + "'";
                    if (companyId == null) voucherInfo = "0,0,''";
                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Finance].[Fn_tVoucherMasters_SellAll](" + voucherInfo + ")";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (sortColumn == null) sortColumn = "VoucherId";
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<tVoucherMasters> loc = new List<tVoucherMasters>();
                    result.Items = oDs.Tables[0].ToList<tVoucherMasters>();
                    return new QueryResult<tVoucherMasters>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Division Grid ======================================

            #region ============== Ledger Report Grid ======================================
            MVCGridDefinitionTable.Add("LedgerReportGrid", new MVCGridBuilder<tLedgerReport>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: false, defaultSortColumn: "SLNO", defaultSortDirection: SortDirection.Unspecified)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("UserId")
                .AddColumns(cols =>
                {
                    cols.Add("SLNO").WithHeaderText(BOL.Resources.Labels_Finance.SLNO)
                        .WithValueExpression(p => p.SLNO == 0 || p.SLNO == 99999999 ? "" : p.SLNO.ToString()).WithSorting(false);
                    //cols.Add("VoucherNo").WithHeaderText(BOL.Resources.Labels.VoucherNo)
                    //   .WithValueExpression(p => p.VoucherNo.ToString()).WithSorting(false);
                    cols.Add("VoucherNo").WithHeaderText(BOL.Resources.Labels_Finance.VoucherNo)
                        .WithHtmlEncoding(false).WithIsSearchable(false).WithSorting(false)
                        .WithValueTemplate("<a class='gridAHref' data-Id='{Model.VoucherId}' onclick='fnViewVoucher(this)'>{Model.VoucherNo}</a>");
                    cols.Add("VoucherDate").WithHeaderText(BOL.Resources.Labels_Finance.VoucherDate)
                        .WithValueExpression(p => p.VoucherDate).WithSorting(false);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_Finance.Description)
                        .WithValueExpression(p => p.Description).WithSorting(false);
                    //cols.Add("OB").WithHeaderText("Opening Balance")
                    //    .WithValueExpression(p => p.OB.ToString()).WithSorting(false).WithTextAlignment("right");
                    //cols.Add("OBType").WithHeaderText(BOL.Resources.Labels.Type)
                    //    .WithValueExpression(p => p.OBType.ToString()).WithSorting(false);
                    cols.Add("Debit").WithHeaderText(BOL.Resources.Labels_Finance.Debit)
                       .WithValueExpression(p => Common.Settings.ConvertToCurrency(p.Debit.ToString())).WithSorting(false).WithTextAlignment("right")
                       .WithCellCssClassExpression(p => p.SLNO == 0 || p.SLNO == 99999999 ? "balanceRow" : "");
                    cols.Add("Credit").WithHeaderText(BOL.Resources.Labels_Finance.Credit)
                       .WithValueExpression(p => Common.Settings.ConvertToCurrency(p.Credit.ToString())).WithSorting(false).WithTextAlignment("right")
                       .WithCellCssClassExpression(p => p.SLNO == 0 || p.SLNO == 99999999 ? "balanceRow" : "");
                    cols.Add("CB").WithHeaderText(BOL.Resources.Labels_Finance.ClosingBalance)
                       .WithValueExpression(p => Common.Settings.ConvertToCurrency(p.CB.ToString())).WithSorting(false).WithTextAlignment("right")
                       .WithCellCssClassExpression(p => p.SLNO == 0 || p.SLNO == 99999999 ? "balanceRow" : "");
                    cols.Add("CBType").WithHeaderText(BOL.Resources.Labels_Finance.Type)
                       .WithValueExpression(p => p.CBType.ToString()).WithSorting(false)
                       .WithCellCssClassExpression(p => p.SLNO == 0 || p.SLNO == 99999999 ? "balanceRow" : "");
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridNew")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<tLedgerReport>();
                    var options = context.QueryOptions;

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Finance].[Fn_LedgerReport_SellAll](" + options.GetPageParameterString("UserId") + ")";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else if (options.SortDirection.ToString().ToLower() == "asc") sortColumn += " asc";
                    else sortColumn += "SLNO asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<tLedgerReport> loc = new List<tLedgerReport>();
                    result.Items = oDs.Tables[0].ToList<tLedgerReport>();
                    if (result.Items.Where(w => w.SLNO == 99999999).Count() > 0)
                        result.Items.Where(w => w.SLNO == 99999999).FirstOrDefault().VoucherDate = "";
                    return new QueryResult<tLedgerReport>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Ledger Report Grid ======================================

            #region ============== DayBook Grid ======================================
            MVCGridDefinitionTable.Add("DayBookGrid", new MVCGridBuilder<tDayBook>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: false, defaultSortColumn: "SLNO", defaultSortDirection: SortDirection.Unspecified)
                .WithPaging(paging: true, itemsPerPage: 100, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search", "fromDate")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .AddColumns(cols =>
                {
                    cols.Add("SLNO").WithHeaderText(BOL.Resources.Labels_Finance.SLNO).WithColumnWidth("70px")
                        .WithValueExpression(p => p.SLNO == 0 || p.SLNO == 99999999 ? "" : p.SLNO.ToString()).WithSorting(false);
                    cols.Add("LedgerName").WithHeaderText(BOL.Resources.Labels_Finance.LedgerName)
                        .WithValueExpression(p => p.LedgerName).WithSorting(false);
                    cols.Add("VoucherType").WithHeaderText(BOL.Resources.Labels_Finance.VoucherType).WithColumnWidth("150px")
                        .WithValueExpression(p => p.VoucherType).WithSorting(false).WithTextAlignment("center");
                    cols.Add("VoucherDate").WithHeaderText(BOL.Resources.Labels_Finance.VoucherDate).WithColumnWidth("150px")
                        .WithValueExpression(p => p.VoucherDate).WithSorting(false).WithTextAlignment("center");
                    cols.Add("VoucherNo").WithHeaderText(BOL.Resources.Labels_Finance.VoucherNo).WithColumnWidth("150px")
                        .WithValueExpression(p => p.VoucherNo).WithSorting(false).WithTextAlignment("center");
                    cols.Add("Debit").WithHeaderText(BOL.Resources.Labels_Finance.Debit).WithColumnWidth("150px")
                       .WithValueExpression(p => Common.Settings.ConvertToCurrency(p.Debit.ToString())).WithSorting(false).WithTextAlignment("right");
                    cols.Add("Credit").WithHeaderText(BOL.Resources.Labels_Finance.Credit).WithColumnWidth("150px")
                       .WithValueExpression(p => Common.Settings.ConvertToCurrency(p.Credit.ToString())).WithSorting(false).WithTextAlignment("right");
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridDayBook")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<tDayBook>();
                    var options = context.QueryOptions;

                    DateTime date = DateTime.Now;
                    string fromDate = ('0' + date.Day.ToString()).ToString().Right(2) + "/" + ('0' + date.Month.ToString()).ToString().Right(2) + "/" + date.Year;
                    if (options.GetAdditionalQueryOptionString("fromDate") != null)
                        fromDate = options.GetAdditionalQueryOptionString("fromDate");

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Finance].[Fn_Ledger_DayBook_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "','" + fromDate + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else if (options.SortDirection.ToString().ToLower() == "asc") sortColumn += " asc";
                    else sortColumn += "CreatedDate asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<tDayBook> items = oDs.Tables[0].ToList<tDayBook>();

                    //decimal totalDebit = 0;
                    //decimal totalCredit = 0;
                    //foreach (tDayBook data in items) {
                    //    totalDebit += data.Debit;
                    //    totalCredit += data.Credit;
                    //}
                    //items.Add(new tDayBook() { VoucherNo="Total", Debit = totalDebit, Credit = totalCredit });
                    result.Items = items;


                    return new QueryResult<tDayBook>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Ledger Report Grid ======================================

            #region ============== VAT Grid ======================================
            MVCGridDefinitionTable.Add("VATGrid", new MVCGridBuilder<tVAT>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: false, defaultSortColumn: "SLNO", defaultSortDirection: SortDirection.Unspecified)
                .WithPaging(paging: true, itemsPerPage: 100, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search", "fromDate")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .AddColumns(cols =>
                {
                    cols.Add("SLNO").WithHeaderText(BOL.Resources.Labels_Finance.SLNO).WithColumnWidth("70px")
                        .WithValueExpression(p => p.SLNO == 0 || p.SLNO == 99999999 ? "" : p.SLNO.ToString()).WithSorting(false);
                    cols.Add("LedgerName").WithHeaderText(BOL.Resources.Labels_Finance.LedgerName)
                        .WithValueExpression(p => p.LedgerName).WithSorting(false);
                    cols.Add("VoucherType").WithHeaderText(BOL.Resources.Labels_Finance.VoucherType).WithColumnWidth("150px")
                        .WithValueExpression(p => p.VoucherType).WithSorting(false).WithTextAlignment("center");
                    cols.Add("VoucherDate").WithHeaderText(BOL.Resources.Labels_Finance.VoucherDate).WithColumnWidth("150px")
                        .WithValueExpression(p => p.VoucherDate).WithSorting(false).WithTextAlignment("center");
                    cols.Add("VoucherNo").WithHeaderText(BOL.Resources.Labels_Finance.VoucherNo).WithColumnWidth("150px")
                       .WithValueExpression(p => p.VoucherNo).WithSorting(false).WithTextAlignment("center");
                    cols.Add("Debit").WithHeaderText(BOL.Resources.Labels_Finance.Debit).WithColumnWidth("150px")
                       .WithValueExpression(p => Common.Settings.ConvertToCurrency(p.Debit.ToString())).WithSorting(false).WithTextAlignment("right");
                    cols.Add("Credit").WithHeaderText(BOL.Resources.Labels_Finance.Credit).WithColumnWidth("150px")
                       .WithValueExpression(p => Common.Settings.ConvertToCurrency(p.Credit.ToString())).WithSorting(false).WithTextAlignment("right");
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridVAT")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<tVAT>();
                    var options = context.QueryOptions;

                    DateTime date = DateTime.Now;
                    string fromDate = ('0' + date.Day.ToString()).ToString().Right(2) + "/" + ('0' + date.Month.ToString()).ToString().Right(2) + "/" + date.Year;
                    if (options.GetAdditionalQueryOptionString("fromDate") != null)
                        fromDate = options.GetAdditionalQueryOptionString("fromDate");

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Finance].[Fn_Ledger_VAT_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else if (options.SortDirection.ToString().ToLower() == "asc") sortColumn += " asc";
                    else sortColumn += "CreatedDate asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<tVAT> items = oDs.Tables[0].ToList<tVAT>();

                    //decimal totalDebit = 0;
                    //decimal totalCredit = 0;
                    //foreach (tVAT data in items)
                    //{
                    //    totalDebit += data.Debit;
                    //    totalCredit += data.Credit;
                    //}
                    //items.Add(new tVAT() { VoucherNo = "Total", Debit = totalDebit, Credit = totalCredit });
                    result.Items = items;


                    return new QueryResult<tVAT>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Ledger Report Grid ======================================

            #region ============== Ledger Balance Report Grid ======================================
            MVCGridDefinitionTable.Add("LedgerBalanceReportGrid", new MVCGridBuilder<tLedgerBalanceReport>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: false, defaultSortColumn: "SLNO", defaultSortDirection: SortDirection.Unspecified)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("UserId")
                .AddColumns(cols =>
                {
                    cols.Add("SLNO").WithHeaderText(BOL.Resources.Labels_Finance.SLNO)
                        .WithValueExpression(p => p.SLNO.ToString()).WithSorting(false);
                    cols.Add("LedgerName").WithHeaderText(BOL.Resources.Labels_Finance.LedgerName)
                       .WithValueExpression(p => p.LedgerName.ToString()).WithSorting(false).WithColumnWidth("35%");
                    cols.Add("OBDebit").WithHeaderText(BOL.Resources.Labels_Finance.OBDebit)
                        .WithValueExpression(p => Settings.ConvertToCurrency(p.OBDebit.ToString())).WithSorting(false).WithTextAlignment("right")
                        .WithCellCssClassExpression(p => p.SLNO == 0 ? "balanceRow" : "");
                    cols.Add("OBCredit").WithHeaderText(BOL.Resources.Labels_Finance.OBCredit)
                        .WithValueExpression(p => Settings.ConvertToCurrency(p.OBCredit.ToString())).WithSorting(false)
                        .WithCellCssClassExpression(p => p.SLNO == 0 ? "balanceRow" : "");
                    cols.Add("Debit").WithHeaderText(BOL.Resources.Labels_Finance.Debit)
                       .WithValueExpression(p => Settings.ConvertToCurrency(p.Debit.ToString())).WithSorting(false).WithTextAlignment("right")
                       .WithCellCssClassExpression(p => p.SLNO == 0 ? "balanceRow" : "");
                    cols.Add("Credit").WithHeaderText(BOL.Resources.Labels_Finance.Credit)
                       .WithValueExpression(p => Settings.ConvertToCurrency(p.Credit.ToString())).WithSorting(false).WithTextAlignment("right")
                       .WithCellCssClassExpression(p => p.SLNO == 0 ? "balanceRow" : "");
                    cols.Add("CBDebit").WithHeaderText(BOL.Resources.Labels_Finance.CBDebit)
                       .WithValueExpression(p => Settings.ConvertToCurrency(p.CBDebit.ToString())).WithSorting(false).WithTextAlignment("right")
                       .WithCellCssClassExpression(p => p.SLNO == 0 ? "balanceRow" : "");
                    cols.Add("CBCredit").WithHeaderText(BOL.Resources.Labels_Finance.CBCredit)
                       .WithValueExpression(p => Settings.ConvertToCurrency(p.CBCredit.ToString())).WithSorting(false)
                       .WithCellCssClassExpression(p => p.SLNO == 0 ? "balanceRow" : "");
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridNew")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<tLedgerBalanceReport>();
                    var options = context.QueryOptions;

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Finance].[Fn_LedgerBalanceReport_SellAll](" + options.GetPageParameterString("UserId") + ")";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else if (options.SortDirection.ToString().ToLower() == "asc") sortColumn += " asc";
                    else sortColumn += "SLNO asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<tLedgerBalanceReport> loc = new List<tLedgerBalanceReport>();
                    result.Items = oDs.Tables[0].ToList<tLedgerBalanceReport>();
                    return new QueryResult<tLedgerBalanceReport>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Ledger Balance Report Grid ======================================

            #region ============== Balance Sheet Report Grid ======================================
            MVCGridDefinitionTable.Add("BalanceSheetGrid", new MVCGridBuilder<tLedgerReport>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: false, defaultSortColumn: "VoucherNo", defaultSortDirection: SortDirection.Unspecified)
                .WithPaging(paging: false, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("UserId")
                .AddColumns(cols =>
                {
                    cols.Add("VoucherNo").WithHeaderText(BOL.Resources.Labels_Finance.Code)
                        .WithValueExpression(p => p.VoucherNo.ToString() == "6" || p.VoucherNo.ToString() == "7" ? "" : p.VoucherNo.ToString()).WithSorting(false);
                    cols.Add("LedgerName").WithHeaderText(BOL.Resources.Labels_Finance.Name).WithHtmlEncoding(false)
                       .WithValueExpression(p => p.LedgerName.ToString().Replace(" ", "&nbsp;")).WithSorting(false).WithColumnWidth("60%");
                    cols.Add("Debit").WithHeaderText(BOL.Resources.Labels_Finance.Debit)
                        .WithValueExpression(p => p.Debit.ToString()).WithSorting(false).WithTextAlignment("right");
                    cols.Add("Credit").WithHeaderText(BOL.Resources.Labels_Finance.Credit)
                        .WithValueExpression(p => p.Credit.ToString()).WithSorting(false).WithTextAlignment("right");
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridNew")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<tLedgerReport>();
                    var options = context.QueryOptions;

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Finance].[Fn_LedgerReport_SellAll](" + options.GetPageParameterString("UserId") + ")";
                    gridParram.StartIndex = 0;
                    gridParram.EndIndex = 9999999;
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else if (options.SortDirection.ToString().ToLower() == "asc") sortColumn += " asc";
                    else sortColumn += "VoucherNo asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<tLedgerReport> loc = new List<tLedgerReport>();
                    result.Items = oDs.Tables[0].ToList<tLedgerReport>();
                    return new QueryResult<tLedgerReport>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Balance Sheet Grid ======================================


            #region ============== FinancialYear Grid ======================================
            MVCGridDefinitionTable.Add("FinancialYearGrid", new MVCGridBuilder<BOL.Finance.tFinancialYear>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "StartDate", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .AddColumns(cols =>
                {
                    cols.Add("StartDate").WithHeaderText(BOL.Resources.Labels_Finance.StartDate)
                        .WithValueExpression(p => p.StartDate.ToString()).WithIsSearchable(true);

                    cols.Add("EndDate").WithHeaderText(BOL.Resources.Labels_Finance.EndDate)
                        .WithValueExpression(p => p.EndDate.ToString()).WithIsSearchable(true);
                    cols.Add("IsClosed").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueTemplate("<button {Model.CurrentFinDisabled} type=\'button\' onclick='fnChangeFinancialYear({Model.FinYearID})' type=\"button\"  class=\"btn btn-primary btn-xs\" style =\"margin-@Common.Right:5px\" ><i class=\"{Model.icon}\"></i> <i>{Model.IsCloseTxt}</i> <span></span></button>");

                })

                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridNew")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Finance.tFinancialYear>();

                    var options = context.QueryOptions;
                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Finance].[Fn_FinancialYear_SellAll](" + options.GetPageParameterString("CompanyId") + ")";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new Company().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Finance.tFinancialYear> loc = new List<BOL.Finance.tFinancialYear>();
                    result.Items = oDs.Tables[0].ToList<BOL.Finance.tFinancialYear>();
                    return new QueryResult<BOL.Finance.tFinancialYear>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion//==============FinancialYear Grid ======================================
        }

        public static void RegisterHRGrids()
        {
            ColumnDefaults colDefauls = new ColumnDefaults()
            {
                EnableSorting = true,
                IsSearchable = true
            };

            #region ============== Employee Grid ======================================
            MVCGridDefinitionTable.Add("EmployeeGrid", new MVCGridBuilder<BOL.HR.tEmployees>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "EmployeeName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("Edit").WithHtmlEncoding(false)
                           .WithSorting(false)
                           .WithHeaderText("").WithColumnWidth("60px").WithTextAlignment("center")
                           .WithValueExpression((p, c) => c.UrlHelper.Action("EmployeeDetails", "Employee", new { id = p.EmployeeId }))
                           .WithValueTemplate(@"
                                        <div class='dropdown'>
                                              <button style='padding:4px;padding-left:10px;padding-right:10px;margin-top:-3px;' class='btn btn-default dropdown-toggle' type='button' id='dropdownMenu1' data-toggle='dropdown' aria-haspopup='true' aria-expanded='true'>
                                                 <span class=' glyphicon glyphicon-th-list' aria-hidden='true'></span>
                                              </button>
                                              <ul class='dropdown-menu' aria-labelledby='dropdownMenu1'>
                                                <li><a href='{Value}/1' role='button'data-ajax='true' data-ajax-begin='OnBegin' data-ajax-complete='OnComplete' data-ajax-failure='OnFailure' data-ajax-method='POST' data-ajax-mode='replace' data-ajax-success='OnSuccessMenu' data-ajax-update='#divPartialContainer'><i class='glyphicon glyphicon-chevron-right'></i> <span style='font-weight:600;'>" + BOL.Resources.Labels_HR.BasicInformaiton + @"</span></a></li>
                                                <li><a href='{Value}/2' role='button'data-ajax='true' data-ajax-begin='OnBegin' data-ajax-complete='OnComplete' data-ajax-failure='OnFailure' data-ajax-method='POST' data-ajax-mode='replace' data-ajax-success='OnSuccessMenu' data-ajax-update='#divPartialContainer'><i class='glyphicon glyphicon-chevron-right'></i> <span style='font-weight:600;'>" + BOL.Resources.Labels_HR.AddressInformation + @"</span></a></li>
                                                <li><a href='{Value}/3' role='button' data-ajax='true' data-ajax-begin='OnBegin' data-ajax-complete='OnComplete' data-ajax-failure='OnFailure' data-ajax-method='POST' data-ajax-mode='replace' data-ajax-success='OnSuccessMenu' data-ajax-update='#divPartialContainer'><i class='glyphicon glyphicon-chevron-right'></i> <span style='font-weight:600;'>" + BOL.Resources.Labels_HR.EmergencyInformation + @"</span></a></li>
                                                <li role='separator' class='divider'></li>
                                                <li><a href='{Value}/4' role='button'data-ajax='true' data-ajax-begin='OnBegin' data-ajax-complete='OnComplete' data-ajax-failure='OnFailure' data-ajax-method='POST' data-ajax-mode='replace' data-ajax-success='OnSuccessMenu' data-ajax-update='#divPartialContainer'><i class='glyphicon glyphicon-chevron-right'></i> <span style='font-weight:600;'>" + BOL.Resources.Labels_HR.OfficialInformation + @"</span></a></li>
                                                <li><a href='{Value}/5' role='button'data-ajax='true' data-ajax-begin='OnBegin' data-ajax-complete='OnComplete' data-ajax-failure='OnFailure' data-ajax-method='POST' data-ajax-mode='replace' data-ajax-success='OnSuccessMenu' data-ajax-update='#divPartialContainer'><i class='glyphicon glyphicon-chevron-right'></i> <span style='font-weight:600;'>" + BOL.Resources.Labels_HR.SalaryStructure + @"</span></a></li>
                                                <li><a href='{Value}/6' role='button'data-ajax='true' data-ajax-begin='OnBegin' data-ajax-complete='OnComplete' data-ajax-failure='OnFailure' data-ajax-method='POST' data-ajax-mode='replace' data-ajax-success='OnSuccessMenu' data-ajax-update='#divPartialContainer'><i class='glyphicon glyphicon-chevron-right'></i> <span style='font-weight:600;'>" + BOL.Resources.Labels_HR.LeavePolicy + @"</span></a></li>
                                                <li><a href='{Value}/7' role='button'data-ajax='true' data-ajax-begin='OnBegin' data-ajax-complete='OnComplete' data-ajax-failure='OnFailure' data-ajax-method='POST' data-ajax-mode='replace' data-ajax-success='OnSuccessMenu' data-ajax-update='#divPartialContainer'><i class='glyphicon glyphicon-chevron-right'></i> <span style='font-weight:600;'>" + BOL.Resources.Labels_HR.BankDetails + @"</span></a></li>
                                                <li role='separator' class='divider'></li>
                                                <li><a href='{Value}/8' role='button'data-ajax='true' data-ajax-begin='OnBegin' data-ajax-complete='OnComplete' data-ajax-failure='OnFailure' data-ajax-method='POST' data-ajax-mode='replace' data-ajax-success='OnSuccessMenu' data-ajax-update='#divPartialContainer'><i class='glyphicon glyphicon-chevron-right'></i> <span style='font-weight:600;'>" + BOL.Resources.Labels_HR.IqamaDetails + @"</span></a></li>
                                                <li><a href='{Value}/9' role='button'data-ajax='true' data-ajax-begin='OnBegin' data-ajax-complete='OnComplete' data-ajax-failure='OnFailure' data-ajax-method='POST' data-ajax-mode='replace' data-ajax-success='OnSuccessMenu' data-ajax-update='#divPartialContainer'><i class='glyphicon glyphicon-chevron-right'></i> <span style='font-weight:600;'>" + BOL.Resources.Labels_HR.PassportDetails + @"</span></a></li>
                                                <li><a href='{Value}/10' role='button'data-ajax='true' data-ajax-begin='OnBegin' data-ajax-complete='OnComplete' data-ajax-failure='OnFailure' data-ajax-method='POST' data-ajax-mode='replace' data-ajax-success='OnSuccessMenu' data-ajax-update='#divPartialContainer'><i class='glyphicon glyphicon-chevron-right'></i> <span style='font-weight:600;'>" + BOL.Resources.Labels_HR.Documents + @"</span></a></li>
                                              </ul>
                                            </div>                                  
                                        ");
                    //<li><a href='{Value}/4' role='button'data-ajax='true' data-ajax-begin='OnBegin' data-ajax-complete='OnComplete' data-ajax-failure='OnFailure' data-ajax-method='POST' data-ajax-mode='replace' data-ajax-success='OnSuccessMenu' data-ajax-update='#divPartialContainer'><i class='glyphicon glyphicon glyphicon-usd'></i> <span style='font-weight:600;'>" + BOL.Resources.Labels.AllowanceDetails + @"</span></a></li>
                    //<li><a href='{Value}/5' role='button'data-ajax='true' data-ajax-begin='OnBegin' data-ajax-complete='OnComplete' data-ajax-failure='OnFailure' data-ajax-method='POST' data-ajax-mode='replace' data-ajax-success='OnSuccessMenu' data-ajax-update='#divPartialContainer'><i class='glyphicon glyphicon glyphicon-usd'></i> <span style='font-weight:600;'>" + BOL.Resources.Labels.DeductionDetails + @"</span></a></li>
                    cols.Add("EmployeeCode").WithHeaderText(BOL.Resources.Labels_HR.EmployeeCode)
                        .WithValueExpression(p => p.EmployeeCode)
                        .WithVisibility(true, true).WithIsSearchable(true);
                    cols.Add("EmployeeName").WithHeaderText(BOL.Resources.Labels_HR.EmployeeName)
                        .WithValueExpression(p => p.EmployeeName)
                        .WithVisibility(true, true).WithIsSearchable(true);
                    cols.Add("DateOfBirth").WithHeaderText(BOL.Resources.Labels_HR.DateOfBirth)
                        .WithValueExpression(p => p.DateOfBirth)
                        .WithVisibility(true, true).WithIsSearchable(true);
                    cols.Add("Nationality").WithHeaderText(BOL.Resources.Labels_HR.NationalityId)
                        .WithValueExpression(p => p.Nationality)
                        .WithVisibility(true, true).WithIsSearchable(true);
                    cols.Add("BloodGroup").WithHeaderText(BOL.Resources.Labels_HR.BloodGroupId)
                        .WithValueExpression(p => p.BloodGroup)
                        .WithVisibility(true, true).WithIsSearchable(true);
                    cols.Add("Gender").WithHeaderText(BOL.Resources.Labels_HR.GenderId)
                        .WithValueExpression(p => p.Gender)
                        .WithVisibility(true, true).WithIsSearchable(true);
                    cols.Add("Religion").WithHeaderText(BOL.Resources.Labels_HR.Religion)
                        .WithValueExpression(p => p.Religion)
                        .WithVisibility(true, true).WithIsSearchable(true);
                    cols.Add("MaritalStatusText").WithHeaderText(BOL.Resources.Labels_HR.MaritalStatus)
                        .WithValueExpression(p => p.MaritalStatusText)
                        .WithVisibility(true, true).WithIsSearchable(true);
                    cols.Add("PDF").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueTemplate("<a href='#' class='btn btn-primary btn-xs' onclick=\"ExportEmployeesToPDF('{Model.EmployeeId}')\"><i class=\"glyphicon glyphicon-edit\"></i> <span>&nbsp;PDF</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tEmployees','{Model.EmployeeId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridNew")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.HR.tEmployees>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length < 4 || arrPermissions[3] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[HR].[Fn_tEmployees_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new Company().GetDataForGrid(gridParram);
                    gridParram.Flag = 2;

                    int totalRows = Convert.ToInt32(new Company().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());
                    List<BOL.HR.tEmployees> loc = new List<BOL.HR.tEmployees>();
                    result.Items = oDs.Tables[0].ToList<BOL.HR.tEmployees>();
                    return new QueryResult<BOL.HR.tEmployees>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion

            #region ============== JobTitle Grid ======================================
            MVCGridDefinitionTable.Add("JobTitleGrid", new MVCGridBuilder<BOL.HR.tJobTitles>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "JobTitle", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("JobTitle").WithHeaderText(BOL.Resources.Labels_HR.JobTitle)
                        .WithValueExpression(p => p.JobTitle.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_HR.Description)
                        .WithValueExpression(p => p.JobDescription)
                        .WithVisibility(visible: false, allowChangeVisibility: true)
                        .WithSorting(false).WithIsSearchable(true);
                    cols.Add("EssentialDuties").WithHeaderText(BOL.Resources.Labels_HR.EssentialDuties)
                        .WithValueExpression(p => p.EssentialDuties)
                        .WithVisibility(visible: false, allowChangeVisibility: true)
                        .WithSorting(false).WithIsSearchable(true);
                    cols.Add("EducationRequirements").WithHeaderText(BOL.Resources.Labels_HR.EducationRequirements)
                        .WithValueExpression(p => p.EducationRequirements)
                        .WithVisibility(visible: false, allowChangeVisibility: true)
                        .WithSorting(false).WithIsSearchable(true);
                    cols.Add("WorkExperience").WithHeaderText(BOL.Resources.Labels_HR.WorkExperience)
                        .WithValueExpression(p => p.WorkExperience)
                        .WithVisibility(visible: false, allowChangeVisibility: true)
                        .WithSorting(false).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.JobTitleId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "JobTitle", new { id = p.JobTitleId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddJobTitle\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tJobTitles','{Model.JobTitleId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.HR.tJobTitles>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[HR].[Fn_tJobTitles_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.HR.tJobTitles> loc = new List<BOL.HR.tJobTitles>();
                    result.Items = oDs.Tables[0].ToList<BOL.HR.tJobTitles>();
                    return new QueryResult<BOL.HR.tJobTitles>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End JobTitle Grid ======================================

            #region ============== Grade Grid ======================================
            MVCGridDefinitionTable.Add("GradeGrid", new MVCGridBuilder<BOL.HR.tGrades>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "Grade", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("Grade").WithHeaderText(BOL.Resources.Labels_HR.Grade)
                        .WithValueExpression(p => p.Grade.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_HR.Description)
                        .WithValueExpression(p => p.Description)
                        .WithVisibility(visible: false, allowChangeVisibility: true)
                        .WithSorting(false).WithIsSearchable(true);
                    cols.Add("MinimumSalary").WithHeaderText(BOL.Resources.Labels_HR.EssentialDuties)
                        .WithValueExpression(p => p.MinimumSalary.ToString())
                        .WithVisibility(visible: false, allowChangeVisibility: true)
                        .WithSorting(false).WithIsSearchable(true);
                    cols.Add("MaximumSalary").WithHeaderText(BOL.Resources.Labels_HR.EducationRequirements)
                        .WithValueExpression(p => p.MaximumSalary.ToString())
                        .WithVisibility(visible: false, allowChangeVisibility: true)
                        .WithSorting(false).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.GradeId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "Grade", new { id = p.GradeId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddGrade\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tGrades','{Model.GradeId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.HR.tGrades>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[HR].[Fn_tGrades_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.HR.tGrades> loc = new List<BOL.HR.tGrades>();
                    result.Items = oDs.Tables[0].ToList<BOL.HR.tGrades>();
                    return new QueryResult<BOL.HR.tGrades>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Grade Grid ======================================

            #region ============== LeaveType Grid ======================================
            MVCGridDefinitionTable.Add("LeaveTypeGrid", new MVCGridBuilder<BOL.HR.tLeaveTypes>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "LeaveType", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("LeaveType").WithHeaderText(BOL.Resources.Labels_HR.LeaveType)
                        .WithValueExpression(p => p.LeaveType.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_HR.Description)
                        .WithValueExpression(p => p.Description)
                        .WithVisibility(visible: false, allowChangeVisibility: true)
                        .WithSorting(false).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.LeaveTypeId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "LeaveType", new { id = p.LeaveTypeId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddLeaveType\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tLeaveTypes','{Model.LeaveTypeId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.HR.tLeaveTypes>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[HR].[Fn_tLeaveTypes_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.HR.tLeaveTypes> loc = new List<BOL.HR.tLeaveTypes>();
                    result.Items = oDs.Tables[0].ToList<BOL.HR.tLeaveTypes>();
                    return new QueryResult<BOL.HR.tLeaveTypes>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End LeaveType Grid ======================================

            #region ============== SalaryType Grid ======================================
            MVCGridDefinitionTable.Add("SalaryTypeGrid", new MVCGridBuilder<BOL.HR.tSalaryTypes>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "SalaryType", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("SalaryType").WithHeaderText(BOL.Resources.Labels_HR.SalaryType)
                        .WithValueExpression(p => p.SalaryType.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_HR.Description)
                        .WithValueExpression(p => p.Description)
                        .WithVisibility(visible: false, allowChangeVisibility: true)
                        .WithSorting(false).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.SalaryTypeId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "SalaryType", new { id = p.SalaryTypeId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddSalaryType\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tSalaryTypes','{Model.SalaryTypeId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.HR.tSalaryTypes>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[HR].[Fn_tSalaryTypes_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.HR.tSalaryTypes> loc = new List<BOL.HR.tSalaryTypes>();
                    result.Items = oDs.Tables[0].ToList<BOL.HR.tSalaryTypes>();
                    return new QueryResult<BOL.HR.tSalaryTypes>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End SalaryType Grid ======================================

            #region ============== DocumentType Grid ======================================
            MVCGridDefinitionTable.Add("DocumentTypeGrid", new MVCGridBuilder<BOL.HR.tDocumentTypes>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "DocumentType", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("DocumentType").WithHeaderText(BOL.Resources.Labels_HR.DocumentType)
                        .WithValueExpression(p => p.DocumentType.ToString()).WithIsSearchable(true);
                    cols.Add("Expiring").WithHeaderText(BOL.Resources.Labels_HR.Expiring)
                       .WithValueExpression(p => p.ExpiringText.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_HR.Description)
                        .WithValueExpression(p => p.Description)
                        .WithVisibility(visible: false, allowChangeVisibility: true)
                        .WithSorting(false).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.DocumentTypeId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "DocumentType", new { id = p.DocumentTypeId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddDocumentType\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tDocumentTypes','{Model.DocumentTypeId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.HR.tDocumentTypes>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[HR].[Fn_tDocumentTypes_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.HR.tDocumentTypes> loc = new List<BOL.HR.tDocumentTypes>();
                    result.Items = oDs.Tables[0].ToList<BOL.HR.tDocumentTypes>();
                    return new QueryResult<BOL.HR.tDocumentTypes>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End DocumentType Grid ======================================
        }

        public static void RegisterSalesGrids()
        {
            ColumnDefaults colDefauls = new ColumnDefaults()
            {
                EnableSorting = true,
                IsSearchable = true
            };

            #region ============== Customer Grid ======================================
            MVCGridDefinitionTable.Add("CustomerGrid", new MVCGridBuilder<BOL.Sales.tCustomers>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "CustomerName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("CustomerName").WithHeaderText(BOL.Resources.Labels_Sales.CustomerName)
                        .WithValueExpression(p => p.CustomerName.ToString()).WithIsSearchable(true);
                    cols.Add("CRNumber").WithHeaderText(BOL.Resources.Labels_Sales.CRNumber)
                        .WithValueExpression(p => p.CRNumber).WithColumnWidth("120px")
                         .WithVisibility(visible: true, allowChangeVisibility: true)
                         .WithIsSearchable(true);
                    cols.Add("CRExpiryDateF").WithHeaderText(BOL.Resources.Labels_Sales.CRExpiryDate)
                        .WithValueExpression(p => p.CRExpiryDateF).WithColumnWidth("125px")
                         .WithVisibility(visible: true, allowChangeVisibility: true)
                         .WithIsSearchable(true);
                    cols.Add("Mobile").WithHeaderText(BOL.Resources.Labels_Sales.Mobile)
                        .WithValueExpression(p => p.Mobile).WithColumnWidth("120px")
                         .WithVisibility(visible: true, allowChangeVisibility: true)
                         .WithIsSearchable(true);
                    cols.Add("Phone").WithHeaderText(BOL.Resources.Labels_Sales.Phone)
                        .WithValueExpression(p => p.Phone).WithColumnWidth("120px")
                         .WithVisibility(visible: true, allowChangeVisibility: true)
                         .WithIsSearchable(true);
                    cols.Add("Email").WithHeaderText(BOL.Resources.Labels_Sales.Email)
                        .WithValueExpression(p => p.Email)
                        .WithVisibility(visible: true, allowChangeVisibility: true)
                        .WithSorting(false).WithIsSearchable(true);
                    cols.Add("CreditLimit").WithHeaderText(BOL.Resources.Labels_Sales.CreditLimit)
                       .WithValueExpression(p => p.CreditLimit.ToString()).WithColumnWidth("100px")
                       .WithVisibility(visible: true, allowChangeVisibility: true)
                       .WithSorting(false).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.CustomerId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "Customer", new { id = p.CustomerId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddCustomer\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tCustomers','{Model.CustomerId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Sales.tCustomers>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Sales].[Fn_tCustomers_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Sales.tCustomers> loc = new List<BOL.Sales.tCustomers>();
                    result.Items = oDs.Tables[0].ToList<BOL.Sales.tCustomers>();
                    return new QueryResult<BOL.Sales.tCustomers>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Customer Grid ======================================

            #region ============== Supplier Grid ======================================
            MVCGridDefinitionTable.Add("SupplierGrid", new MVCGridBuilder<BOL.Sales.tSuppliers>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "SupplierName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("SupplierName").WithHeaderText(BOL.Resources.Labels_Sales.SupplierName)
                        .WithValueExpression(p => p.SupplierName.ToString()).WithIsSearchable(true);
                    cols.Add("CRNumber").WithHeaderText(BOL.Resources.Labels_Sales.CRNumber)
                        .WithValueExpression(p => p.CRNumber).WithColumnWidth("120px")
                         .WithVisibility(visible: true, allowChangeVisibility: true)
                         .WithIsSearchable(true);
                    cols.Add("CRExpiryDateF").WithHeaderText(BOL.Resources.Labels_Sales.CRExpiryDate)
                        .WithValueExpression(p => p.CRExpiryDateF).WithColumnWidth("125px")
                         .WithVisibility(visible: true, allowChangeVisibility: true)
                         .WithIsSearchable(true);
                    cols.Add("Mobile").WithHeaderText(BOL.Resources.Labels_Sales.Mobile)
                        .WithValueExpression(p => p.Mobile).WithColumnWidth("120px")
                         .WithVisibility(visible: true, allowChangeVisibility: true)
                         .WithIsSearchable(true);
                    cols.Add("Phone").WithHeaderText(BOL.Resources.Labels_Sales.Phone)
                        .WithValueExpression(p => p.Phone).WithColumnWidth("120px")
                         .WithVisibility(visible: true, allowChangeVisibility: true)
                         .WithIsSearchable(true);
                    cols.Add("Email").WithHeaderText(BOL.Resources.Labels_Sales.Email)
                        .WithValueExpression(p => p.Email)
                        .WithVisibility(visible: true, allowChangeVisibility: true)
                        .WithSorting(false).WithIsSearchable(true);
                    cols.Add("CreditLimit").WithHeaderText(BOL.Resources.Labels_Sales.CreditLimit)
                       .WithValueExpression(p => p.CreditLimit.ToString()).WithColumnWidth("100px")
                       .WithVisibility(visible: false, allowChangeVisibility: true)
                       .WithSorting(false).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.SupplierId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "Supplier", new { id = p.SupplierId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddSupplier\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tSuppliers','{Model.SupplierId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Sales.tSuppliers>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Sales].[Fn_tSuppliers_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Sales.tSuppliers> loc = new List<BOL.Sales.tSuppliers>();
                    result.Items = oDs.Tables[0].ToList<BOL.Sales.tSuppliers>();
                    return new QueryResult<BOL.Sales.tSuppliers>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Supplier Grid ======================================

            #region ============== Unit Grid ======================================
            MVCGridDefinitionTable.Add("UnitGrid", new MVCGridBuilder<BOL.Sales.tUnits>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "UnitName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("UnitCode").WithHeaderText(BOL.Resources.Labels_Sales.UnitCode)
                        .WithValueExpression(p => p.UnitCode.ToString()).WithIsSearchable(true);
                    cols.Add("UnitName").WithHeaderText(BOL.Resources.Labels_Sales.UnitName)
                        .WithValueExpression(p => p.UnitName.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_Sales.Description)
                        .WithValueExpression(p => p.Description)
                        .WithVisibility(visible: false, allowChangeVisibility: true)
                        .WithSorting(false).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.UnitId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "Unit", new { id = p.UnitId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddUnit\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tUnits','{Model.UnitId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Sales.tUnits>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Sales].[Fn_tUnits_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Sales.tUnits> loc = new List<BOL.Sales.tUnits>();
                    result.Items = oDs.Tables[0].ToList<BOL.Sales.tUnits>();
                    return new QueryResult<BOL.Sales.tUnits>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Unit Grid ======================================

            #region ============== ItemCategory Grid ======================================
            MVCGridDefinitionTable.Add("ItemCategoryGrid", new MVCGridBuilder<BOL.Sales.tItemCategorys>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "ItemCategoryName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("ItemCategoryCode").WithHeaderText(BOL.Resources.Labels_Sales.ItemCategoryCode)
                        .WithValueExpression(p => p.ItemCategoryCode.ToString()).WithIsSearchable(true);
                    cols.Add("ItemCategoryName").WithHeaderText(BOL.Resources.Labels_Sales.ItemCategoryName)
                        .WithValueExpression(p => p.ItemCategoryName.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_Sales.Description)
                        .WithValueExpression(p => p.Description)
                        .WithVisibility(visible: false, allowChangeVisibility: true)
                        .WithSorting(false).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.ItemCategoryId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "ItemCategory", new { id = p.ItemCategoryId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddItemCategory\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tItemCategorys','{Model.ItemCategoryId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Sales.tItemCategorys>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Sales].[Fn_tItemCategorys_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Sales.tItemCategorys> loc = new List<BOL.Sales.tItemCategorys>();
                    result.Items = oDs.Tables[0].ToList<BOL.Sales.tItemCategorys>();
                    return new QueryResult<BOL.Sales.tItemCategorys>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End ItemCategory Grid ======================================

            #region ============== Item Grid ======================================
            MVCGridDefinitionTable.Add("ItemGrid", new MVCGridBuilder<BOL.Sales.tItems>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "ItemName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("ItemCode").WithHeaderText(BOL.Resources.Labels_Sales.ItemCode)
                        .WithValueExpression(p => p.ItemCode.ToString()).WithIsSearchable(true);
                    cols.Add("ItemName").WithHeaderText(BOL.Resources.Labels_Sales.ItemName)
                        .WithValueExpression(p => p.ItemName.ToString()).WithIsSearchable(true);
                    cols.Add("Unit").WithHeaderText(BOL.Resources.Labels_Sales.Unit)
                        .WithValueExpression(p => p.Unit.ToString()).WithIsSearchable(true);
                    cols.Add("HSNSACNo").WithHeaderText(BOL.Resources.Labels_Sales.HSNSACNo)
                        .WithValueExpression(p => p.HSNSACNo.ToString()).WithIsSearchable(true);
                    cols.Add("Price").WithHeaderText(BOL.Resources.Labels_Sales.Price)
                        .WithValueExpression(p => p.Price.ToString()).WithIsSearchable(true);
                    cols.Add("Discount").WithHeaderText(BOL.Resources.Labels_Sales.Discount)
                        .WithValueExpression(p => p.Discount.ToString()).WithIsSearchable(true);
                    cols.Add("InventoryType").WithHeaderText(BOL.Resources.Labels_Sales.InventoryType)
                       .WithValueExpression(p => p.InventoryType.ToString()).WithIsSearchable(true);
                    cols.Add("ItemType").WithHeaderText(BOL.Resources.Labels_Sales.ItemType)
                        .WithValueExpression(p => p.ItemType.ToString()).WithIsSearchable(true);
                    cols.Add("ItemCategory").WithHeaderText(BOL.Resources.Labels_Sales.ItemCategory)
                        .WithValueExpression(p => p.ItemCategory.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.ItemId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "Item", new { id = p.ItemId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddItem\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tItems','{Model.ItemId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Sales.tItems>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Sales].[Fn_tItems_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Sales.tItems> loc = new List<BOL.Sales.tItems>();
                    result.Items = oDs.Tables[0].ToList<BOL.Sales.tItems>();
                    return new QueryResult<BOL.Sales.tItems>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Item Grid ======================================

            #region ============== PurchaseOrder Grid ======================================
            MVCGridDefinitionTable.Add("PurchaseOrderGrid", new MVCGridBuilder<BOL.Sales.tPurchaseOrders>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "PurchaseOrderNo", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("Edit").WithHtmlEncoding(false)
                           .WithSorting(false)
                           .WithHeaderText("").WithColumnWidth("60px").WithTextAlignment("center")
                           .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "PurchaseOrder", new { id = p.PurchaseOrderId }))
                           .WithValueTemplate(@"
                            <div class='dropdown'>
                                    <button style='padding:4px;padding-left:10px;padding-right:10px;margin-top:-3px;' class='btn btn-default dropdown-toggle' type='button' id='dropdownMenu1' data-toggle='dropdown' aria-haspopup='true' aria-expanded='true'>
                                        <span class=' glyphicon glyphicon-th-list' aria-hidden='true'></span>
                                    </button>
                                    <ul class='dropdown-menu' aria-labelledby='dropdownMenu1'>
                                    <li><a href='{Value}' role='button'data-ajax='true' data-ajax-begin='OnBegin' data-ajax-complete='OnComplete' data-ajax-failure='OnFailure' data-ajax-method='POST' data-ajax-mode='replace' data-ajax-success='OnSuccessEdit' data-ajax-update='#divAddPurchaseOrder'><i class='glyphicon glyphicon-chevron-right'></i><span>&nbsp;" + Resources.Common.Edit + @"</span></a></li>
                                    <li><a href='#' onclick='fnExportInvoiceToPDF({Model.PurchaseOrderId})'><i class='glyphicon glyphicon-chevron-right'></i><span>&nbsp;PDF</span></a</li>
                                    <li><a href='#' onclick=fnOpenAuditLog('tPurchaseOrders','{Model.PurchaseOrderId}',1)><i class='glyphicon glyphicon-chevron-right'></i>&nbsp;Audit Log <span></span></a></li>
                                    </ul>
                                </div>                                  
                            ");

                    cols.Add("PurchaseOrderNo").WithHeaderText(BOL.Resources.Labels_Sales.OrderNo)
                        .WithValueExpression(p => p.PurchaseOrderNo.ToString()).WithIsSearchable(true);
                    cols.Add("PurchaseOrderDate").WithHeaderText(BOL.Resources.Labels_Sales.PurchaseDate)
                        .WithValueExpression(p => p.PurchaseOrderDate.ToString()).WithIsSearchable(true);
                    cols.Add("SupplierName").WithHeaderText(BOL.Resources.Labels_Sales.SupplierName)
                        .WithValueExpression(p => p.SupplierName.ToString()).WithIsSearchable(true);
                    cols.Add("ReferenceNo").WithHeaderText(BOL.Resources.Labels_Sales.ReferenceNo)
                        .WithValueExpression(p => p.ReferenceNo.ToString()).WithIsSearchable(true);
                    cols.Add("Total").WithHeaderText(BOL.Resources.Labels_Sales.Total)
                        .WithValueExpression(p => p.Total.ToString()).WithIsSearchable(true);
                    cols.Add("SGSTValue").WithHeaderText(BOL.Resources.Labels_Sales.SGST)
                       .WithValueExpression(p => p.SGSTValue.ToString()).WithIsSearchable(true);
                    cols.Add("CGSTValue").WithHeaderText(BOL.Resources.Labels_Sales.CGST)
                        .WithValueExpression(p => p.CGSTValue.ToString()).WithIsSearchable(true);
                    cols.Add("IGSTValue").WithHeaderText(BOL.Resources.Labels_Sales.IGST)
                        .WithValueExpression(p => p.IGSTValue.ToString()).WithIsSearchable(true);
                    cols.Add("NetTotal").WithHeaderText(BOL.Resources.Labels_Sales.NetTotal)
                        .WithValueExpression(p => p.NetTotal.ToString()).WithIsSearchable(true);

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridNew")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Sales.tPurchaseOrders>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 6 && arrPermissions[5] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Sales].[Fn_tPurchaseOrders_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Sales.tPurchaseOrders> loc = new List<BOL.Sales.tPurchaseOrders>();
                    result.Items = oDs.Tables[0].ToList<BOL.Sales.tPurchaseOrders>();
                    return new QueryResult<BOL.Sales.tPurchaseOrders>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End PurchaseOrder Grid ======================================

            #region ============== PullPurchaseOrder Grid ======================================
            MVCGridDefinitionTable.Add("PullPurchaseOrderGrid", new MVCGridBuilder<BOL.Sales.tPurchaseOrders>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "PurchaseOrderNo", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .AddColumns(cols =>
                {
                    cols.Add("PurchaseOrderNo").WithHeaderText(BOL.Resources.Labels_Sales.OrderNo)
                        .WithValueExpression(p => p.PurchaseOrderNo.ToString()).WithIsSearchable(true);
                    cols.Add("PurchaseOrderDate").WithHeaderText(BOL.Resources.Labels_Sales.PurchaseDate)
                        .WithValueExpression(p => p.PurchaseOrderDate.ToString()).WithIsSearchable(true);
                    cols.Add("SupplierName").WithHeaderText(BOL.Resources.Labels_Sales.SupplierName)
                        .WithValueExpression(p => p.SupplierName.ToString()).WithIsSearchable(true);
                    cols.Add("ReferenceNo").WithHeaderText(BOL.Resources.Labels_Sales.ReferenceNo)
                        .WithValueExpression(p => p.ReferenceNo.ToString()).WithIsSearchable(true);
                    cols.Add("Total").WithHeaderText(BOL.Resources.Labels_Sales.Total)
                        .WithValueExpression(p => p.Total.ToString()).WithIsSearchable(true);
                    cols.Add("SGSTValue").WithHeaderText(BOL.Resources.Labels_Sales.SGST)
                       .WithValueExpression(p => p.SGSTValue.ToString()).WithIsSearchable(true);
                    cols.Add("CGSTValue").WithHeaderText(BOL.Resources.Labels_Sales.CGST)
                        .WithValueExpression(p => p.CGSTValue.ToString()).WithIsSearchable(true);
                    cols.Add("IGSTValue").WithHeaderText(BOL.Resources.Labels_Sales.IGST)
                       .WithValueExpression(p => p.IGSTValue.ToString()).WithIsSearchable(true);
                    cols.Add("NetTotal").WithHeaderText(BOL.Resources.Labels_Sales.NetTotal)
                        .WithValueExpression(p => p.NetTotal.ToString()).WithIsSearchable(true);
                    cols.Add("Select").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueTemplate("<a onclick=\"fnSelectOrder({Model.PurchaseOrderId})\" style=\"color:white\" class='btn btn-primary btn-xs'><i class=\"glyphicon glyphicon-ok-circle\"></i> <span>" + Resources.Common_Sales.Select + "</span></a>");
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridNew")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Sales.tPurchaseOrders>();
                    var options = context.QueryOptions;

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Sales].[Fn_tPurchaseOrders_SellAll_Pull](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Sales.tPurchaseOrders> loc = new List<BOL.Sales.tPurchaseOrders>();
                    result.Items = oDs.Tables[0].ToList<BOL.Sales.tPurchaseOrders>();
                    return new QueryResult<BOL.Sales.tPurchaseOrders>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End PurchaseOrder Grid ======================================

            #region ============== PurchaseInvoice Grid ======================================
            MVCGridDefinitionTable.Add("PurchaseInvoiceGrid", new MVCGridBuilder<BOL.Sales.tPurchaseInvoices>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "PurchaseInvoiceNo", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("Edit").WithHtmlEncoding(false)
                          .WithSorting(false)
                          .WithHeaderText("").WithColumnWidth("60px").WithTextAlignment("center")
                          .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "PurchaseInvoice", new { id = p.PurchaseInvoiceId }))
                          .WithValueTemplate(@"
                            <div class='dropdown'>
                                    <button style='padding:4px;padding-left:10px;padding-right:10px;margin-top:-3px;' class='btn btn-default dropdown-toggle' type='button' id='dropdownMenu1' data-toggle='dropdown' aria-haspopup='true' aria-expanded='true'>
                                        <span class=' glyphicon glyphicon-th-list' aria-hidden='true'></span>
                                    </button>
                                    <ul class='dropdown-menu' aria-labelledby='dropdownMenu1'>
                                    <li><a href='{Value}' role='button'data-ajax='true' data-ajax-begin='OnBegin' data-ajax-complete='OnComplete' data-ajax-failure='OnFailure' data-ajax-method='POST' data-ajax-mode='replace' data-ajax-success='OnSuccessEdit' data-ajax-update='#divAddPurchaseInvoice'><i class='glyphicon glyphicon-chevron-right'></i><span>&nbsp;" + Resources.Common.Edit + @"</span></a></li>
                                    <li><a href='#' onclick='fnExportInvoiceToPDF({Model.PurchaseInvoiceId})'><i class='glyphicon glyphicon-chevron-right'></i><span>&nbsp;PDF</span></a</li>
                                    <li><a href='#' onclick=fnChangeStatus({Model.PurchaseInvoiceId},{Model.IsActive})><i class='glyphicon glyphicon-chevron-right'></i>&nbsp;Change Status<span></span></a></li>
                                    <li><a href='#' onclick=fnOpenAuditLog('tPurchaseInvoices','{Model.PurchaseInvoiceId}',1)><i class='glyphicon glyphicon-chevron-right'></i>&nbsp;Audit Log <span></span></a></li>
                                    </ul>
                                </div>                                  
                            ");

                    cols.Add("PurchaseInvoiceNo").WithHeaderText(BOL.Resources.Labels_Sales.InvoiceNo)
                        .WithValueExpression(p => p.PurchaseInvoiceNo.ToString()).WithIsSearchable(true);
                    cols.Add("PurchaseInvoiceDate").WithHeaderText(BOL.Resources.Labels_Sales.InvoiceDate)
                        .WithValueExpression(p => p.PurchaseInvoiceDate.ToString()).WithIsSearchable(true);
                    cols.Add("SupplierName").WithHeaderText(BOL.Resources.Labels_Sales.SupplierName)
                        .WithValueExpression(p => p.SupplierName.ToString()).WithIsSearchable(true);
                    cols.Add("ReferenceNo").WithHeaderText(BOL.Resources.Labels_Sales.ReferenceNo)
                        .WithValueExpression(p => p.ReferenceNo.ToString()).WithIsSearchable(true);
                    cols.Add("Total").WithHeaderText(BOL.Resources.Labels_Sales.Total)
                       .WithValueExpression(p => p.Total.ToString()).WithIsSearchable(true);
                    cols.Add("SGSTValue").WithHeaderText(BOL.Resources.Labels_Sales.SGST)
                       .WithValueExpression(p => p.SGSTValue.ToString()).WithIsSearchable(true);
                    cols.Add("CGSTValue").WithHeaderText(BOL.Resources.Labels_Sales.CGST)
                        .WithValueExpression(p => p.CGSTValue.ToString()).WithIsSearchable(true);
                    cols.Add("IGSTValue").WithHeaderText(BOL.Resources.Labels_Sales.IGST)
                       .WithValueExpression(p => p.IGSTValue.ToString()).WithIsSearchable(true);
                    cols.Add("NetTotal").WithHeaderText(BOL.Resources.Labels_Sales.NetTotal)
                        .WithValueExpression(p => p.NetTotal.ToString()).WithIsSearchable(true);
                    cols.Add("Status").WithHeaderText(BOL.Resources.Labels_Travel.Status)
                   .WithValueExpression(p => p.StatusText.ToString()).WithIsSearchable(true);
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridNew")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Sales.tPurchaseInvoices>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 6 && arrPermissions[5] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Sales].[Fn_tPurchaseInvoices_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Sales.tPurchaseInvoices> loc = new List<BOL.Sales.tPurchaseInvoices>();
                    result.Items = oDs.Tables[0].ToList<BOL.Sales.tPurchaseInvoices>();
                    return new QueryResult<BOL.Sales.tPurchaseInvoices>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End PurchaseInvoice Grid ======================================

            #region ============== SalesOrder Grid ======================================
            MVCGridDefinitionTable.Add("SalesOrderGrid", new MVCGridBuilder<BOL.Sales.tSalesOrders>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "SalesOrderNo", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("Edit").WithHtmlEncoding(false)
                         .WithSorting(false)
                         .WithHeaderText("").WithColumnWidth("60px").WithTextAlignment("center")
                         .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "SalesOrder", new { id = p.SalesOrderId }))
                         .WithValueTemplate(@"
                            <div class='dropdown'>
                                    <button style='padding:4px;padding-left:10px;padding-right:10px;margin-top:-3px;' class='btn btn-default dropdown-toggle' type='button' id='dropdownMenu1' data-toggle='dropdown' aria-haspopup='true' aria-expanded='true'>
                                        <span class=' glyphicon glyphicon-th-list' aria-hidden='true'></span>
                                    </button>
                                    <ul class='dropdown-menu' aria-labelledby='dropdownMenu1'>
                                    <li><a href='{Value}' role='button'data-ajax='true' data-ajax-begin='OnBegin' data-ajax-complete='OnComplete' data-ajax-failure='OnFailure' data-ajax-method='POST' data-ajax-mode='replace' data-ajax-success='OnSuccessEdit' data-ajax-update='#divAddSalesOrder'><i class='glyphicon glyphicon-chevron-right'></i><span>&nbsp;" + Resources.Common.Edit + @"</span></a></li>
                                    <li><a href='#' onclick='fnExportInvoiceToPDF({Model.SalesOrderId})'><i class='glyphicon glyphicon-chevron-right'></i><span>&nbsp;PDF</span></a</li>
                                    <li><a href='#' onclick=fnOpenAuditLog('tSalesOrders','{Model.SalesOrderId}',1)><i class='glyphicon glyphicon-chevron-right'></i>&nbsp;Audit Log <span></span></a></li>
                                    </ul>
                                </div>                                  
                            ");


                    cols.Add("SalesOrderNo").WithHeaderText(BOL.Resources.Labels_Sales.OrderNo)
                        .WithValueExpression(p => p.SalesOrderNo.ToString()).WithIsSearchable(true);
                    cols.Add("SalesOrderDate").WithHeaderText(BOL.Resources.Labels_Sales.PurchaseDate)
                        .WithValueExpression(p => p.SalesOrderDate.ToString()).WithIsSearchable(true);
                    cols.Add("CustomerName").WithHeaderText(BOL.Resources.Labels_Sales.CustomerName)
                        .WithValueExpression(p => p.CustomerName.ToString()).WithIsSearchable(true);
                    cols.Add("ReferenceNo").WithHeaderText(BOL.Resources.Labels_Sales.ReferenceNo)
                        .WithValueExpression(p => p.ReferenceNo.ToString()).WithIsSearchable(true);
                    cols.Add("Total").WithHeaderText(BOL.Resources.Labels_Sales.Total)
                      .WithValueExpression(p => p.Total.ToString()).WithIsSearchable(true);
                    cols.Add("SGSTValue").WithHeaderText(BOL.Resources.Labels_Sales.SGST)
                       .WithValueExpression(p => p.SGSTValue.ToString()).WithIsSearchable(true);
                    cols.Add("CGSTValue").WithHeaderText(BOL.Resources.Labels_Sales.CGST)
                        .WithValueExpression(p => p.CGSTValue.ToString()).WithIsSearchable(true);
                    cols.Add("IGSTValue").WithHeaderText(BOL.Resources.Labels_Sales.IGST)
                       .WithValueExpression(p => p.IGSTValue.ToString()).WithIsSearchable(true);
                    cols.Add("NetTotal").WithHeaderText(BOL.Resources.Labels_Sales.NetTotal)
                        .WithValueExpression(p => p.NetTotal.ToString()).WithIsSearchable(true);

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridNew")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Sales.tSalesOrders>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 6 && arrPermissions[5] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Sales].[Fn_tSalesOrders_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Sales.tSalesOrders> loc = new List<BOL.Sales.tSalesOrders>();
                    result.Items = oDs.Tables[0].ToList<BOL.Sales.tSalesOrders>();
                    return new QueryResult<BOL.Sales.tSalesOrders>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End SalesOrder Grid ======================================

            #region ============== PullSalesOrder Grid ======================================
            MVCGridDefinitionTable.Add("PullSalesOrderGrid", new MVCGridBuilder<BOL.Sales.tSalesOrders>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "SalesOrderNo", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .AddColumns(cols =>
                {
                    cols.Add("SalesOrderNo").WithHeaderText(BOL.Resources.Labels_Sales.OrderNo)
                        .WithValueExpression(p => p.SalesOrderNo.ToString()).WithIsSearchable(true);
                    cols.Add("SalesOrderDate").WithHeaderText(BOL.Resources.Labels_Sales.PurchaseDate)
                        .WithValueExpression(p => p.SalesOrderDate.ToString()).WithIsSearchable(true);
                    cols.Add("CustomerName").WithHeaderText(BOL.Resources.Labels_Sales.CustomerName)
                        .WithValueExpression(p => p.CustomerName.ToString()).WithIsSearchable(true);
                    cols.Add("ReferenceNo").WithHeaderText(BOL.Resources.Labels_Sales.ReferenceNo)
                        .WithValueExpression(p => p.ReferenceNo.ToString()).WithIsSearchable(true);
                    cols.Add("Total").WithHeaderText(BOL.Resources.Labels_Sales.Total)
                      .WithValueExpression(p => p.Total.ToString()).WithIsSearchable(true);
                    cols.Add("SGSTValue").WithHeaderText(BOL.Resources.Labels_Sales.SGST)
                       .WithValueExpression(p => p.SGSTValue.ToString()).WithIsSearchable(true);
                    cols.Add("CGSTValue").WithHeaderText(BOL.Resources.Labels_Sales.CGST)
                        .WithValueExpression(p => p.CGSTValue.ToString()).WithIsSearchable(true);
                    cols.Add("IGSTValue").WithHeaderText(BOL.Resources.Labels_Sales.IGST)
                       .WithValueExpression(p => p.IGSTValue.ToString()).WithIsSearchable(true);
                    cols.Add("NetTotal").WithHeaderText(BOL.Resources.Labels_Sales.NetTotal)
                        .WithValueExpression(p => p.NetTotal.ToString()).WithIsSearchable(true);
                    cols.Add("Select").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueTemplate("<a onclick=\"fnSelectOrder({Model.SalesOrderId})\" style=\"color:white\" class='btn btn-primary btn-xs'><i class=\"glyphicon glyphicon-ok-circle\"></i> <span>" + Resources.Common_Sales.Select + "</span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridNew")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Sales.tSalesOrders>();
                    var options = context.QueryOptions;

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Sales].[Fn_tSalesOrders_SellAll_Pull](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Sales.tSalesOrders> loc = new List<BOL.Sales.tSalesOrders>();
                    result.Items = oDs.Tables[0].ToList<BOL.Sales.tSalesOrders>();
                    return new QueryResult<BOL.Sales.tSalesOrders>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End SalesOrder Grid ======================================

            #region ============== SalesInvoice Grid ======================================
            MVCGridDefinitionTable.Add("SalesInvoiceGrid", new MVCGridBuilder<BOL.Sales.tSalesInvoices>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "SalesInvoiceNo", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText("").WithColumnWidth("60px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "SalesInvoice", new { id = p.SalesInvoiceId }))
                        .WithValueTemplate(@"
                            <div class='dropdown'>
                                    <button style='padding:4px;padding-left:10px;padding-right:10px;margin-top:-3px;' class='btn btn-default dropdown-toggle' type='button' id='dropdownMenu1' data-toggle='dropdown' aria-haspopup='true' aria-expanded='true'>
                                        <span class=' glyphicon glyphicon-th-list' aria-hidden='true'></span>
                                    </button>
                                    <ul class='dropdown-menu' aria-labelledby='dropdownMenu1'>
                                    <li><a href='{Value}' role='button'data-ajax='true' data-ajax-begin='OnBegin' data-ajax-complete='OnComplete' data-ajax-failure='OnFailure' data-ajax-method='POST' data-ajax-mode='replace' data-ajax-success='OnSuccessEdit' data-ajax-update='#divAddSalesInvoice'><i class='glyphicon glyphicon-chevron-right'></i><span>&nbsp;" + Resources.Common.Edit + @"</span></a></li>
                                    <li><a href='#' onclick='fnExportInvoiceToPDF({Model.SalesInvoiceId})'><i class='glyphicon glyphicon-chevron-right'></i><span>&nbsp;PDF</span></a</li>
                                    <li><a href='#' onclick=fnChangeStatus({Model.SalesInvoiceId},{Model.IsActive})><i class='glyphicon glyphicon-chevron-right'></i>&nbsp;Change Status<span></span></a></li>
                                    <li><a href='#' onclick=fnOpenAuditLog('tSalesInvoices','{Model.SalesInvoiceId}',1)><i class='glyphicon glyphicon-chevron-right'></i>&nbsp;Audit Log <span></span></a></li>
                                    </ul>
                                </div>                                  
                            ");

                    cols.Add("SalesInvoiceNo").WithHeaderText(BOL.Resources.Labels_Sales.InvoiceNo)
                        .WithValueExpression(p => p.SalesInvoiceNo.ToString()).WithIsSearchable(true);
                    cols.Add("SalesInvoiceDate").WithHeaderText(BOL.Resources.Labels_Sales.InvoiceDate)
                        .WithValueExpression(p => p.SalesInvoiceDate.ToString()).WithIsSearchable(true);
                    cols.Add("CustomerName").WithHeaderText(BOL.Resources.Labels_Sales.CustomerName)
                        .WithValueExpression(p => p.CustomerName.ToString()).WithIsSearchable(true);
                    cols.Add("ReferenceNo").WithHeaderText(BOL.Resources.Labels_Sales.ReferenceNo)
                        .WithValueExpression(p => p.ReferenceNo.ToString()).WithIsSearchable(true);
                    cols.Add("Total").WithHeaderText(BOL.Resources.Labels_Sales.Total)
                      .WithValueExpression(p => p.Total.ToString()).WithIsSearchable(true);
                    cols.Add("SGSTValue").WithHeaderText(BOL.Resources.Labels_Sales.SGST)
                       .WithValueExpression(p => p.SGSTValue.ToString()).WithIsSearchable(true);
                    cols.Add("CGSTValue").WithHeaderText(BOL.Resources.Labels_Sales.CGST)
                        .WithValueExpression(p => p.CGSTValue.ToString()).WithIsSearchable(true);
                    cols.Add("IGSTValue").WithHeaderText(BOL.Resources.Labels_Sales.IGST)
                       .WithValueExpression(p => p.IGSTValue.ToString()).WithIsSearchable(true);
                    cols.Add("NetTotal").WithHeaderText(BOL.Resources.Labels_Sales.NetTotal)
                        .WithValueExpression(p => p.NetTotal.ToString()).WithIsSearchable(true);
                    cols.Add("Status").WithHeaderText(BOL.Resources.Labels_Travel.Status)
                   .WithValueExpression(p => p.StatusText.ToString()).WithIsSearchable(true);
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridNew")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Sales.tSalesInvoices>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 6 && arrPermissions[5] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Sales].[Fn_tSalesInvoices_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Sales.tSalesInvoices> loc = new List<BOL.Sales.tSalesInvoices>();
                    result.Items = oDs.Tables[0].ToList<BOL.Sales.tSalesInvoices>();
                    return new QueryResult<BOL.Sales.tSalesInvoices>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End SalesInvoice Grid ======================================

            #region ============== StockSummary Grid ======================================
            MVCGridDefinitionTable.Add("StockSummaryGrid", new MVCGridBuilder<BOL.Sales.tStockSummary>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: false, defaultSortColumn: "ItemId", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .AddColumns(cols =>
                {
                    cols.Add("SLNO").WithHeaderText(BOL.Resources.Labels_Sales.SLNO)
                        .WithValueExpression(p => p.SLNO == 0 || p.SLNO == 99999999 ? "" : p.SLNO.ToString()).WithSorting(false);
                    cols.Add("ItemName").WithHeaderText(BOL.Resources.Labels_Sales.ItemName)
                        .WithValueExpression(p => p.ItemName.ToString()).WithIsSearchable(true);

                    cols.Add("OQuantity").WithHeaderText(BOL.Resources.Labels_Sales.Quantity).WithTextAlignment("center")
                        .WithValueExpression(p => p.OQuantity.ToString()).WithIsSearchable(true);
                    cols.Add("OPrice").WithHeaderText(BOL.Resources.Labels_Sales.Price).WithTextAlignment("right")
                        .WithValueExpression(p => p.OPrice.ToString()).WithIsSearchable(true);
                    cols.Add("OTotal").WithHeaderText(BOL.Resources.Labels_Sales.Total).WithTextAlignment("right")
                        .WithValueExpression(p => p.OTotal.ToString()).WithIsSearchable(true);


                    cols.Add("PQuantity").WithHeaderText(BOL.Resources.Labels_Sales.Quantity).WithTextAlignment("center")
                        .WithValueExpression(p => p.PQuantity.ToString()).WithIsSearchable(true);
                    cols.Add("PPrice").WithHeaderText(BOL.Resources.Labels_Sales.Price).WithTextAlignment("right")
                        .WithValueExpression(p => p.PPrice.ToString()).WithIsSearchable(true);
                    cols.Add("PTotal").WithHeaderText(BOL.Resources.Labels_Sales.Total).WithTextAlignment("right")
                        .WithValueExpression(p => p.PTotal.ToString()).WithIsSearchable(true);

                    cols.Add("SQuantity").WithHeaderText(BOL.Resources.Labels_Sales.Quantity).WithTextAlignment("center")
                        .WithValueExpression(p => p.SQuantity.ToString()).WithIsSearchable(true);
                    cols.Add("SPrice").WithHeaderText(BOL.Resources.Labels_Sales.Price).WithTextAlignment("right")
                        .WithValueExpression(p => p.SPrice.ToString()).WithIsSearchable(true);
                    cols.Add("STotal").WithHeaderText(BOL.Resources.Labels_Sales.Total).WithTextAlignment("right")
                        .WithValueExpression(p => p.STotal.ToString()).WithIsSearchable(true);

                    cols.Add("CQuantity").WithHeaderText(BOL.Resources.Labels_Sales.Quantity).WithTextAlignment("center")
                        .WithValueExpression(p => p.CQuantity.ToString()).WithIsSearchable(true);
                    cols.Add("CPrice").WithHeaderText(BOL.Resources.Labels_Sales.Price).WithTextAlignment("right")
                        .WithValueExpression(p => p.CPrice.ToString()).WithIsSearchable(true);
                    cols.Add("CTotal").WithHeaderText(BOL.Resources.Labels_Sales.Total).WithTextAlignment("right")
                        .WithValueExpression(p => p.CTotal.ToString()).WithIsSearchable(true);
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridStockSummary")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Sales.tStockSummary>();
                    var options = context.QueryOptions;

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Sales].[Fn_Reports_StockSummary](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    sortColumn = "ItemId asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Sales.tStockSummary> loc = new List<BOL.Sales.tStockSummary>();
                    result.Items = oDs.Tables[0].ToList<BOL.Sales.tStockSummary>();
                    return new QueryResult<BOL.Sales.tStockSummary>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End SalesInvoice Grid ======================================

        }

        public static void RegisterTravelGrids()
        {
            ColumnDefaults colDefauls = new ColumnDefaults()
            {
                EnableSorting = true,
                IsSearchable = true
            };

            #region ============== SubAgent Grid ======================================
            MVCGridDefinitionTable.Add("SubAgentGrid", new MVCGridBuilder<BOL.Travel.tSubAgents>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "SubAgentName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .WithPageParameterNames("AgentId")
                .AddColumns(cols =>
                {
                    cols.Add("Agent").WithHeaderText(BOL.Resources.Labels_Umrah.Agent)
                        .WithValueExpression(p => p.Agent.ToString()).WithIsSearchable(true);
                    cols.Add("SubAgentName").WithHeaderText(BOL.Resources.Labels_Umrah.SubAgentName)
                        .WithValueExpression(p => p.SubAgentName.ToString()).WithIsSearchable(true);
                    cols.Add("CRNumber").WithHeaderText(BOL.Resources.Labels_Sales.CRNumber)
                        .WithValueExpression(p => p.CRNumber).WithColumnWidth("120px")
                         .WithVisibility(visible: true, allowChangeVisibility: true)
                         .WithIsSearchable(true);
                    cols.Add("CRExpiryDateF").WithHeaderText(BOL.Resources.Labels_Sales.CRExpiryDate)
                        .WithValueExpression(p => p.CRExpiryDateF).WithColumnWidth("125px")
                         .WithVisibility(visible: true, allowChangeVisibility: true)
                         .WithIsSearchable(true);
                    cols.Add("Mobile").WithHeaderText(BOL.Resources.Labels_Sales.Mobile)
                        .WithValueExpression(p => p.Mobile).WithColumnWidth("120px")
                         .WithVisibility(visible: true, allowChangeVisibility: true)
                         .WithIsSearchable(true);
                    cols.Add("Phone").WithHeaderText(BOL.Resources.Labels_Sales.Phone)
                        .WithValueExpression(p => p.Phone).WithColumnWidth("120px")
                         .WithVisibility(visible: true, allowChangeVisibility: true)
                         .WithIsSearchable(true);
                    cols.Add("Email").WithHeaderText(BOL.Resources.Labels_Sales.Email)
                        .WithValueExpression(p => p.Email)
                        .WithVisibility(visible: true, allowChangeVisibility: true)
                        .WithSorting(false).WithIsSearchable(true);
                    cols.Add("CreditLimit").WithHeaderText(BOL.Resources.Labels_Sales.CreditLimit)
                       .WithValueExpression(p => p.CreditLimit.ToString()).WithColumnWidth("100px")
                       .WithVisibility(visible: true, allowChangeVisibility: true)
                       .WithSorting(false).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.SubAgentId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "SubAgent", new { id = p.SubAgentId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddSubAgent\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tSubAgents','{Model.SubAgentId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Travel.tSubAgents>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Travel].[Fn_tSubAgents_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "'," + options.GetPageParameterString("AgentId") + ")";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Travel.tSubAgents> loc = new List<BOL.Travel.tSubAgents>();
                    result.Items = oDs.Tables[0].ToList<BOL.Travel.tSubAgents>();
                    return new QueryResult<BOL.Travel.tSubAgents>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End SubAgent Grid ======================================

            #region ============== Location Grid ======================================
            MVCGridDefinitionTable.Add("LocationGrid", new MVCGridBuilder<BOL.Travel.tLocations>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "Location", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("Location").WithHeaderText(BOL.Resources.Labels_Travel.Location)
                        .WithValueExpression(p => p.Location.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_Travel.Description)
                        .WithValueExpression(p => p.Description.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.LocationId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "Travel/Location", new { id = p.LocationId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddLocation\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tLocations','{Model.LocationId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Travel.tLocations>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Travel].[Fn_tLocations_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Travel.tLocations> loc = new List<BOL.Travel.tLocations>();
                    result.Items = oDs.Tables[0].ToList<BOL.Travel.tLocations>();
                    return new QueryResult<BOL.Travel.tLocations>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Location Grid ======================================

            #region ============== Location Grid ======================================
            MVCGridDefinitionTable.Add("StaffGrid", new MVCGridBuilder<BOL.Travel.tStaffs>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "StaffName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("StaffName").WithHeaderText(BOL.Resources.Labels_Travel.StaffName)
                        .WithValueExpression(p => p.StaffName.ToString()).WithIsSearchable(true);
                    cols.Add("StaffCode").WithHeaderText(BOL.Resources.Labels_Travel.StaffCode)
                        .WithValueExpression(p => p.StaffCode.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_Travel.Description)
                        .WithValueExpression(p => p.Description.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.StaffId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "Travel/Staff", new { id = p.StaffId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddStaff\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tLocations','{Model.StaffId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Travel.tStaffs>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Travel].[Fn_tStaffs_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Travel.tStaffs> loc = new List<BOL.Travel.tStaffs>();
                    result.Items = oDs.Tables[0].ToList<BOL.Travel.tStaffs>();
                    return new QueryResult<BOL.Travel.tStaffs>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Location Grid ======================================

            #region ============== AirLine Grid ======================================
            MVCGridDefinitionTable.Add("AirLineGrid", new MVCGridBuilder<BOL.Travel.tAirLines>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "AirLine", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("AirLine").WithHeaderText(BOL.Resources.Labels_Travel.AirLine)
                        .WithValueExpression(p => p.AirLine.ToString()).WithIsSearchable(true);
                    cols.Add("AirLineCode").WithHeaderText(BOL.Resources.Labels_Travel.AirLineCode)
                       .WithValueExpression(p => p.AirLineCode.ToString()).WithIsSearchable(true);
                    cols.Add("Designator").WithHeaderText(BOL.Resources.Labels_Travel.Designator)
                       .WithValueExpression(p => p.Designator.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_Travel.Description)
                        .WithValueExpression(p => p.Description.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.AirLineId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "AirLine", new { id = p.AirLineId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddAirLine\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tAirLines','{Model.AirLineId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Travel.tAirLines>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Travel].[Fn_tAirLines_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Travel.tAirLines> loc = new List<BOL.Travel.tAirLines>();
                    result.Items = oDs.Tables[0].ToList<BOL.Travel.tAirLines>();
                    return new QueryResult<BOL.Travel.tAirLines>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End AirLine Grid ======================================

            #region ============== TicketBooking Grid ======================================
            MVCGridDefinitionTable.Add("TicketBookingGrid", new MVCGridBuilder<BOL.Travel.tTicketBookings>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "BookingTypeText", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search", "_fromDate", "_toDate", "_agentId", "_supplierId", "_journeyTypeId", "_costCenterId", "_staffId", "_airlineId")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("Edit").WithHtmlEncoding(false)
                           .WithSorting(false)
                           .WithHeaderText("").WithColumnWidth("60px").WithTextAlignment("center")
                           .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "Travel/TicketBooking", new { id = p.TBID }))
                           .WithValueTemplate(@"
                            <div class='dropdown'>
                                    <button style='padding:4px;padding-left:10px;padding-right:10px;margin-top:-3px;' class='btn btn-default dropdown-toggle' type='button' id='dropdownMenu1' data-toggle='dropdown' aria-haspopup='true' aria-expanded='true'>
                                        <span class=' glyphicon glyphicon-th-list' aria-hidden='true'></span>
                                    </button>
                                    <ul class='dropdown-menu' aria-labelledby='dropdownMenu1'>
                                    <li><a href='{Value}' role='button'data-ajax='true' data-ajax-begin='OnBegin' data-ajax-complete='OnComplete' data-ajax-failure='OnFailure' data-ajax-method='POST' data-ajax-mode='replace' data-ajax-success='OnSuccessEdit' data-ajax-update='#divAddTicketBooking'><i class='glyphicon glyphicon-chevron-right'></i><span>&nbsp;" + Resources.Common.Edit + @"</span></a></li>
                                    <li><a href='#' onclick='fnExportPurchaseInvoicePDF({Model.TBID})'><i class='glyphicon glyphicon-chevron-right'></i><span>&nbsp;Purchase Invoice</span></a</li>
                                    <li><a href='#' onclick='fnExportSalesInvoicePDF({Model.TBID})'><i class='glyphicon glyphicon-chevron-right'></i><span>&nbsp;Sales Invoice</span></a</li>
                                    <li><a href='#' onclick=fnOpenAuditLog('tTicketBooking','{Model.TBID}',1)><i class='glyphicon glyphicon-chevron-right'></i>&nbsp;Audit Log <span></span></a></li>
                                    </ul>
                                </div>                                  
                            ");
                    cols.Add("InvoiceNo").WithHeaderText(BOL.Resources.Labels_Travel.InvoiceNo)
                        .WithValueExpression(p => p.InvoiceNo.ToString()).WithIsSearchable(true);
                    cols.Add("BookingTypeText").WithHeaderText(BOL.Resources.Labels_Travel.BookingType)
                        .WithValueExpression(p => p.BookingTypeText.ToString()).WithIsSearchable(true);
                    cols.Add("SupplierName").WithHeaderText(BOL.Resources.Labels_Travel.Supplier)
                       .WithValueExpression(p => p.SupplierName.ToString()).WithIsSearchable(true);
                    cols.Add("CustomerName").WithHeaderText(BOL.Resources.Labels_Travel.Agent)
                       .WithValueExpression(p => p.CustomerName.ToString()).WithIsSearchable(true);
                    cols.Add("Sector").WithHeaderText(BOL.Resources.Labels_Travel.Sector)
                        .WithValueExpression(p => p.Sector.ToString()).WithIsSearchable(true);
                    cols.Add("NetSupplierAmount").WithHeaderText(BOL.Resources.Labels_Travel.PurchaseCost)
                        .WithValueExpression(p => p.NetSupplierAmount.ToString()).WithIsSearchable(true);
                    cols.Add("NetSellingPrice").WithHeaderText(BOL.Resources.Labels_Travel.SellingCost)
                        .WithValueExpression(p => p.NetSellingPrice.ToString()).WithIsSearchable(true);
                    cols.Add("Remarks").WithHeaderText(BOL.Resources.Labels_Travel.Remarks)
                        .WithValueExpression(p => p.Remarks.ToString()).WithIsSearchable(true);
                    //cols.Add("Edit").WithHtmlEncoding(false)
                    //    .WithSorting(false)
                    //    .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                    //    .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "TicketBooking", new { id = p.TBID }))
                    //    .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddTicketBooking\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    //cols.Add("Log").WithHtmlEncoding(false)
                    //   .WithSorting(false)
                    //   .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                    //   .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tTicketBookings','{Model.TBID}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridNew")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Travel.tTicketBookings>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }
                    string _agentId = "0";
                    string _fromDate = "";
                    string _toDate = "";
                    string _supplierId = "0";
                    string _journeyTypeId = "0";
                    string _costCenterId = "0";
                    string _staffId = "0";
                    string _airlineId = "0";
                    if (options.GetAdditionalQueryOptionString("_fromDate") != null)
                        _fromDate = options.GetAdditionalQueryOptionString("_fromDate");
                    if (options.GetAdditionalQueryOptionString("_toDate") != null)
                        _toDate = options.GetAdditionalQueryOptionString("_toDate");
                    if (options.GetAdditionalQueryOptionString("_agentId") != null)
                        _agentId = options.GetAdditionalQueryOptionString("_agentId");
                    if (options.GetAdditionalQueryOptionString("_supplierId") != null)
                        _supplierId = options.GetAdditionalQueryOptionString("_supplierId");
                    if (options.GetAdditionalQueryOptionString("_journeyTypeId") != null)
                        _journeyTypeId = options.GetAdditionalQueryOptionString("_journeyTypeId");
                    if (options.GetAdditionalQueryOptionString("_costCenterId") != null)
                        _costCenterId = options.GetAdditionalQueryOptionString("_costCenterId");
                    if (options.GetAdditionalQueryOptionString("_staffId") != null)
                        _staffId = options.GetAdditionalQueryOptionString("_staffId");
                    if (options.GetAdditionalQueryOptionString("_airlineId") != null)
                        _airlineId = options.GetAdditionalQueryOptionString("_airlineId");

                    //"_journeyTypeId", "_costCenterId", "_staffId", "_airlineId"
                    if (_fromDate == "") _fromDate = "1901";
                    if (_toDate == "") _toDate = "2100";

                    string query = options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "','" + _fromDate + "','" + _toDate + "',";
                    query += _agentId + "," + _supplierId + "," + _journeyTypeId + "," + _costCenterId + "," + _staffId + "," + _airlineId;


                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Travel].[Fn_tTicketBookings_SellAll](" + query + ")";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Travel.tTicketBookings> loc = new List<BOL.Travel.tTicketBookings>();
                    result.Items = oDs.Tables[0].ToList<BOL.Travel.tTicketBookings>();
                    return new QueryResult<BOL.Travel.tTicketBookings>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End TicketBooking Grid ======================================

            #region ============== MofaGroupEntry Grid ======================================
            MVCGridDefinitionTable.Add("MofaGroupEntryGrid", new MVCGridBuilder<BOL.Travel.tMofaGroupEntrys>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "Agent", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search", "_agentId", "_supplierId", "_subAgent", "_fromDate", "_toDate")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .WithPageParameterNames("AgentId")
                .AddColumns(cols =>
                {
                    cols.Add("Edit").WithHtmlEncoding(false)
                           .WithSorting(false)
                           .WithHeaderText("").WithColumnWidth("60px").WithTextAlignment("center")
                           .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "Travel/MofaGroupEntry", new { id = p.MGEID }))
                           .WithValueTemplate(@"
                            <div class='dropdown'>
                                    <button style='padding:4px;padding-left:10px;padding-right:10px;margin-top:-3px;' class='btn btn-default dropdown-toggle' type='button' id='dropdownMenu1' data-toggle='dropdown' aria-haspopup='true' aria-expanded='true'>
                                        <span class=' glyphicon glyphicon-th-list' aria-hidden='true'></span>
                                    </button>
                                    <ul class='dropdown-menu' aria-labelledby='dropdownMenu1'>
                                    <li><a href='{Value}' role='button'data-ajax='true' data-ajax-begin='OnBegin' data-ajax-complete='OnComplete' data-ajax-failure='OnFailure' data-ajax-method='POST' data-ajax-mode='replace' data-ajax-success='OnSuccessEdit' data-ajax-update='#divAddMofaGroupEntry'><i class='glyphicon glyphicon-chevron-right'></i><span>&nbsp;" + Resources.Common.Edit + @"</span></a></li>
                                    <li><a href='#' onclick='fnExportPurchaseInvoicePDF({Model.MGEID})'><i class='glyphicon glyphicon-chevron-right'></i><span>&nbsp;Purchase Invoice</span></a</li>
                                    <li><a href='#' onclick='fnExportSalesInvoicePDF({Model.MGEID})'><i class='glyphicon glyphicon-chevron-right'></i><span>&nbsp;Sales Invoice</span></a</li>
                                    <li><a href='#' onclick='fnAddMofaPayment({Model.MGEID})'><i class='glyphicon glyphicon-chevron-right'></i><span>&nbsp;Payments</span></a</li>
                                    <li><a href='#' onclick='fnAddMofaReceipt({Model.MGEID})'><i class='glyphicon glyphicon-chevron-right'></i><span>&nbsp;Receipts</span></a</li>
                                    <li><a href='#' onclick=fnChangeStatus({Model.MGEID},{Model.IsActive})><i class='glyphicon glyphicon-chevron-right'></i>&nbsp;Change Status<span></span></a></li>
                                    <li><a href='#' onclick=fnOpenAuditLog('tMofaGroupEntrys','{Model.MGEID}',1)><i class='glyphicon glyphicon-chevron-right'></i>&nbsp;Audit Log <span></span></a></li>
                                    </ul>
                                </div>                                  
                            ");

                    cols.Add("Agent").WithHeaderText(BOL.Resources.Labels_Travel.Agent)
                        .WithValueExpression(p => p.Agent.ToString()).WithIsSearchable(true);
                    cols.Add("InvoiceNo").WithHeaderText(BOL.Resources.Labels_Travel.InvoiceNo)
                       .WithValueExpression(p => p.InvoiceNo.ToString()).WithIsSearchable(true);
                    cols.Add("InvoiceDate").WithHeaderText(BOL.Resources.Labels_Travel.InvoiceDate)
                        .WithValueExpression(p => p.InvoiceDate.ToString()).WithIsSearchable(true);
                    //cols.Add("MofaDate").WithHeaderText(BOL.Resources.Labels_Travel.MofaDate)
                    //    .WithValueExpression(p => p.MofaDate.ToString()).WithIsSearchable(true);
                    cols.Add("GroupCode").WithHeaderText(BOL.Resources.Labels_Travel.GroupCode)
                        .WithValueExpression(p => p.GroupCode.ToString()).WithIsSearchable(true);
                    cols.Add("GroupName").WithHeaderText(BOL.Resources.Labels_Travel.GroupName)
                        .WithValueExpression(p => p.GroupName.ToString()).WithIsSearchable(true);
                    cols.Add("Country").WithHeaderText(BOL.Resources.Labels_Travel.Country)
                       .WithValueExpression(p => p.Country.ToString()).WithIsSearchable(true);
                    cols.Add("SAdultRate").WithHeaderText(BOL.Resources.Labels_Travel.AdultRate)
                      .WithValueExpression(p => p.SAdultRate.ToString()).WithIsSearchable(true);
                    cols.Add("SAdultQuantity").WithHeaderText(BOL.Resources.Labels_Travel.AdultQuantity)
                      .WithValueExpression(p => p.SAdultQuantity.ToString()).WithIsSearchable(true);
                    cols.Add("SChildQuantity").WithHeaderText(BOL.Resources.Labels_Travel.ChildQuantity)
                      .WithValueExpression(p => p.SChildQuantity.ToString()).WithIsSearchable(true);
                    cols.Add("SInfantRate").WithHeaderText(BOL.Resources.Labels_Travel.InfantRate)
                      .WithValueExpression(p => p.SInfantRate.ToString()).WithIsSearchable(true);
                    cols.Add("SInfantQuantity").WithHeaderText(BOL.Resources.Labels_Travel.InfantQuantity)
                      .WithValueExpression(p => p.SInfantQuantity.ToString()).WithIsSearchable(true);
                    cols.Add("STotalVisa").WithHeaderText(BOL.Resources.Labels_Travel.TotalVisa)
                      .WithValueExpression(p => p.STotalVisa.ToString()).WithIsSearchable(true);
                    cols.Add("SNetTotal").WithHeaderText(BOL.Resources.Labels_Travel.NetTotal)
                      .WithValueExpression(p => p.SNetTotal.ToString()).WithIsSearchable(true);
                    cols.Add("Profit").WithHeaderText(BOL.Resources.Labels_Travel.Profit)
                     .WithValueExpression(p => p.Profit.ToString()).WithIsSearchable(true);
                    cols.Add("Status").WithHeaderText(BOL.Resources.Labels_Travel.Status)
                    .WithValueExpression(p => p.StatusText.ToString()).WithIsSearchable(true);
                    //cols.Add("Edit").WithHtmlEncoding(false)
                    //    .WithSorting(false)
                    //    .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                    //    .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "MofaGroupEntry", new { id = p.MGEID }))
                    //    .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddMofaGroupEntry\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    //cols.Add("Log").WithHtmlEncoding(false)
                    //   .WithSorting(false)
                    //   .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                    //   .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tMofaGroupEntrys','{Model.MGEID}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Travel.tMofaGroupEntrys>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    string _agentId = options.GetPageParameterString("AgentId");
                    string _fromDate = "";
                    string _toDate = "";
                    string _supplierId = "0";
                    string _subAgent = "0";
                    if (options.GetAdditionalQueryOptionString("_agentId") != null)
                        _agentId = options.GetAdditionalQueryOptionString("_agentId");
                    if (options.GetAdditionalQueryOptionString("_supplierId") != null)
                        _supplierId = options.GetAdditionalQueryOptionString("_supplierId");
                    if (options.GetAdditionalQueryOptionString("_fromDate") != null)
                        _fromDate = options.GetAdditionalQueryOptionString("_fromDate");
                    if (options.GetAdditionalQueryOptionString("_toDate") != null)
                        _toDate = options.GetAdditionalQueryOptionString("_toDate");
                    if (options.GetAdditionalQueryOptionString("_subAgent") != null)
                        _subAgent = options.GetAdditionalQueryOptionString("_subAgent");


                    if (_fromDate == "") _fromDate = "1901";
                    if (_toDate == "") _toDate = "2100";

                    string query = options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "','" + _fromDate + "','" + _toDate + "',";
                    query += _agentId + "," + _subAgent + "," + _supplierId;
                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Travel].[Fn_tMofaGroupEntrys_SellAll](" + query + ")";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Travel.tMofaGroupEntrys> loc = new List<BOL.Travel.tMofaGroupEntrys>();
                    result.Items = oDs.Tables[0].ToList<BOL.Travel.tMofaGroupEntrys>();
                    return new QueryResult<BOL.Travel.tMofaGroupEntrys>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End MofaGroupEntry Grid ======================================

            #region ============== SupplierVisaReport Grid ======================================
            MVCGridDefinitionTable.Add("SupplierVisaReportGrid", new MVCGridBuilder<BOL.Travel.tMofaGroupEntrys>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "InvoiceDate", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search", "_supplierId", "_fromDate", "_toDate")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .AddColumns(cols =>
                {
                    cols.Add("InvoiceDate").WithHeaderText(BOL.Resources.Labels_Travel.InvoiceDate)
                        .WithValueExpression(p => p.InvoiceDate.ToString()).WithIsSearchable(true);
                    cols.Add("InvoiceNo").WithHeaderText(BOL.Resources.Labels_Travel.InvoiceNo)
                       .WithValueExpression(p => p.InvoiceNo.ToString()).WithIsSearchable(true);
                    cols.Add("GroupCode").WithHeaderText(BOL.Resources.Labels_Travel.GroupCode)
                        .WithValueExpression(p => p.GroupCode.ToString()).WithIsSearchable(true);
                    cols.Add("Country").WithHeaderText(BOL.Resources.Labels_Hotel.Nationality)
                       .WithValueExpression(p => p.Country.ToString()).WithIsSearchable(true);
                    cols.Add("PAdultQuantity").WithHeaderText(BOL.Resources.Labels_Travel.AdultQuantity)
                      .WithValueExpression(p => p.PAdultQuantity.ToString()).WithIsSearchable(true);
                    cols.Add("PChildQuantity").WithHeaderText(BOL.Resources.Labels_Travel.ChildQuantity)
                      .WithValueExpression(p => p.PChildQuantity.ToString()).WithIsSearchable(true);
                    cols.Add("PAdultRate").WithHeaderText(BOL.Resources.Labels_Travel.AdultRate)
                      .WithValueExpression(p => p.PAdultRate.ToString()).WithIsSearchable(true);
                    cols.Add("AdultSubTotal").WithHeaderText(BOL.Resources.Labels_Travel.SubTotal)
                      .WithValueExpression(p => p.AdultSubTotal.ToString()).WithIsSearchable(true);

                    cols.Add("PInfantQuantity").WithHeaderText(BOL.Resources.Labels_Travel.InfantQuantity)
                      .WithValueExpression(p => p.PInfantQuantity.ToString()).WithIsSearchable(true);
                    cols.Add("PInfantRate").WithHeaderText(BOL.Resources.Labels_Travel.InfantRate)
                      .WithValueExpression(p => p.PInfantRate.ToString()).WithIsSearchable(true);
                    cols.Add("InfantSubTotal").WithHeaderText(BOL.Resources.Labels_Travel.SubTotal)
                      .WithValueExpression(p => p.InfantSubTotal.ToString()).WithIsSearchable(true);

                    cols.Add("PTotalVisa").WithHeaderText(BOL.Resources.Labels_Travel.TotalVisa)
                       .WithValueExpression(p => p.PTotalVisa.ToString()).WithIsSearchable(true);
                    cols.Add("PCommission").WithHeaderText(BOL.Resources.Labels_Travel.Commission)
                      .WithValueExpression(p => p.PCommission.ToString()).WithIsSearchable(true);
                    cols.Add("PTDS").WithHeaderText(BOL.Resources.Labels_Travel.TDS)
                      .WithValueExpression(p => p.PTDS.ToString()).WithIsSearchable(true);
                    cols.Add("PTotal").WithHeaderText(BOL.Resources.Labels_Travel.Total)
                      .WithValueExpression(p => p.PTotal.ToString()).WithIsSearchable(true);
                    cols.Add("PSGST").WithHeaderText(BOL.Resources.Labels_Travel.SGST)
                      .WithValueExpression(p => p.PSGST.ToString()).WithIsSearchable(true);
                    cols.Add("PCGST").WithHeaderText(BOL.Resources.Labels_Travel.CGST)
                      .WithValueExpression(p => p.PCGST.ToString()).WithIsSearchable(true);
                    cols.Add("PIGST").WithHeaderText(BOL.Resources.Labels_Travel.IGST)
                      .WithValueExpression(p => p.PIGST.ToString()).WithIsSearchable(true);

                    cols.Add("Credit").WithHeaderText(BOL.Resources.Labels_Finance.Credit)
                     .WithValueExpression(p => p.Credit.ToString()).WithIsSearchable(true);
                    cols.Add("Debit").WithHeaderText(BOL.Resources.Labels_Finance.Debit)
                     .WithValueExpression(p => p.Debit.ToString()).WithIsSearchable(true);
                    cols.Add("Balance").WithHeaderText(BOL.Resources.Labels_Finance.Balance)
                    .WithValueExpression(p => p.Balance.ToString()).WithIsSearchable(true);
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Travel.tMofaGroupEntrys>();
                    var options = context.QueryOptions;

                    string _fromDate = "";
                    string _toDate = "";
                    string _supplierId = "0";
                    if (options.GetAdditionalQueryOptionString("_supplierId") != null)
                        _supplierId = options.GetAdditionalQueryOptionString("_supplierId");
                    if (options.GetAdditionalQueryOptionString("_fromDate") != null)
                        _fromDate = options.GetAdditionalQueryOptionString("_fromDate");
                    if (options.GetAdditionalQueryOptionString("_toDate") != null)
                        _toDate = options.GetAdditionalQueryOptionString("_toDate");


                    if (_fromDate == "") _fromDate = DateTime.Now.ToString("dd/MM/yyyy");
                    if (_toDate == "") _toDate = DateTime.Now.ToString("dd/MM/yyyy");

                    string query = options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "','" + _fromDate + "','" + _toDate + "'," + _supplierId + ",0,0";
                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Travel].[Fn_MofGroupEntry_Supplier_Report](" + query + ")";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Travel.tMofaGroupEntrys> loc = new List<BOL.Travel.tMofaGroupEntrys>();
                    result.Items = oDs.Tables[0].ToList<BOL.Travel.tMofaGroupEntrys>();
                    return new QueryResult<BOL.Travel.tMofaGroupEntrys>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End SupplierVisa Grid ======================================

            #region ============== CustomerVisaReport Grid ======================================
            MVCGridDefinitionTable.Add("CustomerVisaReportGrid", new MVCGridBuilder<BOL.Travel.tMofaGroupEntrys>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "InvoiceDate", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search", "_AgentId", "_fromDate", "_toDate")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .AddColumns(cols =>
                {
                    cols.Add("InvoiceDate").WithHeaderText(BOL.Resources.Labels_Travel.InvoiceDate)
                        .WithValueExpression(p => p.InvoiceDate.ToString()).WithIsSearchable(true);
                    cols.Add("InvoiceNo").WithHeaderText(BOL.Resources.Labels_Travel.InvoiceNo)
                       .WithValueExpression(p => p.InvoiceNo.ToString()).WithIsSearchable(true);
                    cols.Add("GroupCode").WithHeaderText(BOL.Resources.Labels_Travel.GroupCode)
                        .WithValueExpression(p => p.GroupCode.ToString()).WithIsSearchable(true);
                    cols.Add("Country").WithHeaderText(BOL.Resources.Labels_Hotel.Nationality)
                       .WithValueExpression(p => p.Country.ToString()).WithIsSearchable(true);
                    cols.Add("SAdultQuantity").WithHeaderText(BOL.Resources.Labels_Travel.AdultQuantity)
                      .WithValueExpression(p => p.SAdultQuantity.ToString()).WithIsSearchable(true);
                    cols.Add("SChildQuantity").WithHeaderText(BOL.Resources.Labels_Travel.ChildQuantity)
                      .WithValueExpression(p => p.SChildQuantity.ToString()).WithIsSearchable(true);
                    cols.Add("SAdultRate").WithHeaderText(BOL.Resources.Labels_Travel.AdultRate)
                      .WithValueExpression(p => p.SAdultRate.ToString()).WithIsSearchable(true);
                    cols.Add("AdultSubTotal").WithHeaderText(BOL.Resources.Labels_Travel.SubTotal)
                      .WithValueExpression(p => p.AdultSubTotal.ToString()).WithIsSearchable(true);

                    cols.Add("SInfantQuantity").WithHeaderText(BOL.Resources.Labels_Travel.InfantQuantity)
                      .WithValueExpression(p => p.SInfantQuantity.ToString()).WithIsSearchable(true);
                    cols.Add("SInfantRate").WithHeaderText(BOL.Resources.Labels_Travel.InfantRate)
                      .WithValueExpression(p => p.SInfantRate.ToString()).WithIsSearchable(true);
                    cols.Add("InfantSubTotal").WithHeaderText(BOL.Resources.Labels_Travel.SubTotal)
                      .WithValueExpression(p => p.InfantSubTotal.ToString()).WithIsSearchable(true);

                    cols.Add("STotalVisa").WithHeaderText(BOL.Resources.Labels_Travel.TotalVisa)
                      .WithValueExpression(p => p.STotalVisa.ToString()).WithIsSearchable(true);
                    cols.Add("SCommission").WithHeaderText(BOL.Resources.Labels_Travel.Commission)
                      .WithValueExpression(p => p.SCommission.ToString()).WithIsSearchable(true);
                    cols.Add("STDS").WithHeaderText(BOL.Resources.Labels_Travel.TDS)
                      .WithValueExpression(p => p.STDS.ToString()).WithIsSearchable(true);
                    cols.Add("STotal").WithHeaderText(BOL.Resources.Labels_Travel.Total)
                      .WithValueExpression(p => p.STotal.ToString()).WithIsSearchable(true);
                    cols.Add("SSGST").WithHeaderText(BOL.Resources.Labels_Travel.SGST)
                      .WithValueExpression(p => p.SSGST.ToString()).WithIsSearchable(true);
                    cols.Add("SCGST").WithHeaderText(BOL.Resources.Labels_Travel.CGST)
                      .WithValueExpression(p => p.SCGST.ToString()).WithIsSearchable(true);
                    cols.Add("SIGST").WithHeaderText(BOL.Resources.Labels_Travel.IGST)
                      .WithValueExpression(p => p.SIGST.ToString()).WithIsSearchable(true);

                    cols.Add("Debit").WithHeaderText(BOL.Resources.Labels_Finance.Debit)
                     .WithValueExpression(p => p.Debit.ToString()).WithIsSearchable(true);
                    cols.Add("Credit").WithHeaderText(BOL.Resources.Labels_Finance.Credit)
                     .WithValueExpression(p => p.Credit.ToString()).WithIsSearchable(true);
                    cols.Add("Balance").WithHeaderText(BOL.Resources.Labels_Finance.Balance)
                    .WithValueExpression(p => p.Balance.ToString()).WithIsSearchable(true);
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Travel.tMofaGroupEntrys>();
                    var options = context.QueryOptions;

                    string _fromDate = "";
                    string _toDate = "";
                    string _AgentId = "0";

                    if (options.GetAdditionalQueryOptionString("_AgentId") != null)
                        _AgentId = options.GetAdditionalQueryOptionString("_AgentId");
                    if (options.GetAdditionalQueryOptionString("_fromDate") != null)
                        _fromDate = options.GetAdditionalQueryOptionString("_fromDate");
                    if (options.GetAdditionalQueryOptionString("_toDate") != null)
                        _toDate = options.GetAdditionalQueryOptionString("_toDate");
                    if (_fromDate == "") _fromDate = DateTime.Now.ToString("dd/MM/yyyy");
                    if (_toDate == "") _toDate = DateTime.Now.ToString("dd/MM/yyyy");

                    string query = options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "','"
                    + _fromDate + "','" + _toDate + "',0," + _AgentId + ",0";
                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Travel].[Fn_MofGroupEntry_Customer_Report](" + query + ")";
                    //gridParram.FunctionDetails = "[Travel].[Fn_AgentMofa_ReportR](" + query + ")";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Travel.tMofaGroupEntrys> loc = new List<BOL.Travel.tMofaGroupEntrys>();
                    result.Items = oDs.Tables[0].ToList<BOL.Travel.tMofaGroupEntrys>();
                    return new QueryResult<BOL.Travel.tMofaGroupEntrys>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End CustomerVisa Grid ======================================

            #region ============== AgentStatement Grid ======================================
            MVCGridDefinitionTable.Add("AgentStatementGrid", new MVCGridBuilder<BOL.Travel.TravelStatement>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "SLNO", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 500, allowChangePageSize: true, maxItemsPerPage: 500)
                .WithAdditionalQueryOptionNames("search", "_fromDate", "_toDate", "_agentId", "_supplierId", "_journeyTypeId", "_paxTypeId", "_costCenterId", "_staffId", "_airlineId")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("SLNO").WithHeaderText(BOL.Resources.Labels_Sales.SLNO)
                        .WithValueExpression(p => p.SLNO.ToString()).WithIsSearchable(true);
                    cols.Add("InvoiceDate").WithHeaderText(BOL.Resources.Labels_Sales.InvoiceDate)
                       .WithValueExpression(p => p.InvoiceDate.ToString()).WithIsSearchable(true);
                    cols.Add("InvoiceNo").WithHeaderText(BOL.Resources.Labels_Travel.InvoiceNo)
                        .WithValueExpression(p => p.InvoiceNo.ToString()).WithIsSearchable(true);
                    cols.Add("IssuedDate").WithHeaderText(BOL.Resources.Labels_Travel.IssuedDate)
                        .WithValueExpression(p => p.IssuedDate.ToString()).WithIsSearchable(true);
                    cols.Add("PaxType").WithHeaderText(BOL.Resources.Labels_Travel.PaxType)
                       .WithValueExpression(p => p.PaxType.ToString()).WithIsSearchable(true);
                    cols.Add("PaxName").WithHeaderText(BOL.Resources.Labels_Travel.PaxName)
                       .WithValueExpression(p => p.PaxName.ToString()).WithIsSearchable(true);
                    cols.Add("Sector").WithHeaderText(BOL.Resources.Labels_Travel.Sector)
                        .WithValueExpression(p => p.Sector.ToString()).WithIsSearchable(true);
                    cols.Add("NoOfSegment").WithHeaderText(BOL.Resources.Labels_Travel.NoOfSegment)
                        .WithValueExpression(p => p.NoOfSegment.ToString()).WithIsSearchable(true);
                    cols.Add("FareBasis").WithHeaderText(BOL.Resources.Labels_Travel.FareBasis)
                        .WithValueExpression(p => p.FareBasis.ToString()).WithIsSearchable(true);
                    cols.Add("TourCode").WithHeaderText(BOL.Resources.Labels_Travel.TourCode)
                        .WithValueExpression(p => p.TourCode.ToString()).WithIsSearchable(true);
                    cols.Add("PCC").WithHeaderText(BOL.Resources.Labels_Travel.PCC)
                        .WithValueExpression(p => p.PCC.ToString()).WithIsSearchable(true);
                    cols.Add("IATANO").WithHeaderText(BOL.Resources.Labels_Travel.IATANO)
                        .WithValueExpression(p => p.IATANO.ToString()).WithIsSearchable(true);
                    cols.Add("Airline").WithHeaderText(BOL.Resources.Labels_Travel.AirLine)
                        .WithValueExpression(p => p.Airline.ToString()).WithIsSearchable(true);
                    cols.Add("AirLineCode").WithHeaderText(BOL.Resources.Labels_Travel.AirLineCode)
                        .WithValueExpression(p => p.AirLineCode.ToString()).WithIsSearchable(true);
                    cols.Add("TicketNo").WithHeaderText(BOL.Resources.Labels_Travel.TicketNo)
                        .WithValueExpression(p => p.TicketNo.ToString()).WithIsSearchable(true);
                    cols.Add("AirPNR").WithHeaderText(BOL.Resources.Labels_Travel.AirPNR)
                       .WithValueExpression(p => p.AirPNR.ToString()).WithIsSearchable(true);
                    cols.Add("StaffSign").WithHeaderText(BOL.Resources.Labels_Travel.StaffSign)
                        .WithValueExpression(p => p.StaffSign.ToString()).WithIsSearchable(true);
                    cols.Add("ClientName").WithHeaderText(BOL.Resources.Labels_Travel.ClientName)
                        .WithValueExpression(p => p.ClientName.ToString()).WithIsSearchable(true);
                    cols.Add("FlightClass").WithHeaderText(BOL.Resources.Labels_Travel.FlightClass)
                        .WithValueExpression(p => p.FlightClass.ToString()).WithIsSearchable(true);
                    cols.Add("FlightNo").WithHeaderText(BOL.Resources.Labels_Travel.FlightNo)
                        .WithValueExpression(p => p.FlightNo.ToString()).WithIsSearchable(true);
                    cols.Add("TravelDate").WithHeaderText(BOL.Resources.Labels_Travel.TravelDate)
                        .WithValueExpression(p => p.TravelDate.ToString()).WithIsSearchable(true);
                    cols.Add("ReturnDate").WithHeaderText(BOL.Resources.Labels_Travel.ReturnDate)
                       .WithValueExpression(p => p.ReturnDate.ToString()).WithIsSearchable(true);
                    cols.Add("CostCenter").WithHeaderText(BOL.Resources.Labels_Travel.CostCenter)
                        .WithValueExpression(p => p.CostCenter.ToString()).WithIsSearchable(true);
                    cols.Add("Remarks").WithHeaderText(BOL.Resources.Labels_Travel.Remarks)
                        .WithValueExpression(p => p.Remarks.ToString()).WithIsSearchable(true);
                    cols.Add("DueDate").WithHeaderText(BOL.Resources.Labels_Travel.DueDate)
                        .WithValueExpression(p => p.DueDate.ToString()).WithIsSearchable(true);
                    cols.Add("UserName").WithHeaderText(BOL.Resources.Labels_Travel.CreatedUser)
                        .WithValueExpression(p => p.UserName.ToString()).WithIsSearchable(true);
                    cols.Add("JourneyType").WithHeaderText(BOL.Resources.Labels_Travel.JourneyType)
                        .WithValueExpression(p => p.JourneyType.ToString()).WithIsSearchable(true);
                    cols.Add("LocationName").WithHeaderText(BOL.Resources.Labels_Travel.Location)
                       .WithValueExpression(p => p.LocationName.ToString()).WithIsSearchable(true);
                    cols.Add("MarketFare").WithHeaderText(BOL.Resources.Labels_Travel.MarketFare)
                       .WithValueExpression(p => p.MarketFare.ToString()).WithIsSearchable(true);
                    cols.Add("Tax").WithHeaderText(BOL.Resources.Labels_Travel.Tax)
                       .WithValueExpression(p => p.Tax.ToString()).WithIsSearchable(true);
                    cols.Add("ServiceFee").WithHeaderText(BOL.Resources.Labels_Travel.ServiceFee)
                        .WithValueExpression(p => p.ServiceFee.ToString()).WithIsSearchable(true);
                    cols.Add("Output_STDCommission").WithHeaderText(BOL.Resources.Labels_Travel.Commission)
                     .WithValueExpression(p => p.Output_STDCommission.ToString()).WithIsSearchable(true);
                    cols.Add("Output_TDS").WithHeaderText(BOL.Resources.Labels_Travel.TDS)
                      .WithValueExpression(p => p.Output_TDS.ToString()).WithIsSearchable(true);
                    cols.Add("Output_SGST").WithHeaderText(BOL.Resources.Labels_Travel.SGST)
                      .WithValueExpression(p => p.Output_SGST.ToString()).WithIsSearchable(true);
                    cols.Add("Output_CGST").WithHeaderText(BOL.Resources.Labels_Travel.CGST)
                      .WithValueExpression(p => p.Output_CGST.ToString()).WithIsSearchable(true);
                    cols.Add("Output_IGST").WithHeaderText(BOL.Resources.Labels_Travel.IGST)
                      .WithValueExpression(p => p.Output_IGST.ToString()).WithIsSearchable(true);
                    cols.Add("Debit").WithHeaderText(BOL.Resources.Labels_Finance.Debit)
                       .WithValueExpression(p => p.Debit.ToString()).WithIsSearchable(true);
                    cols.Add("Credit").WithHeaderText(BOL.Resources.Labels_Finance.Credit)
                        .WithValueExpression(p => p.Credit.ToString()).WithIsSearchable(true);
                    cols.Add("Balance").WithHeaderText(BOL.Resources.Labels_Finance.Balance)
                       .WithValueExpression(p => p.Balance.ToString()).WithIsSearchable(true);
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridNew")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Travel.TravelStatement>();
                    var options = context.QueryOptions;

                    string _agentId = "0";
                    string _fromDate = "";
                    string _toDate = "";
                    string _supplierId = "0";
                    string _paxTypeId = "0";
                    string _journeyTypeId = "0";
                    string _costCenterId = "0";
                    string _staffId = "0";
                    string _airlineId = "0";
                    if (options.GetAdditionalQueryOptionString("_fromDate") != null)
                        _fromDate = options.GetAdditionalQueryOptionString("_fromDate");
                    if (options.GetAdditionalQueryOptionString("_toDate") != null)
                        _toDate = options.GetAdditionalQueryOptionString("_toDate");
                    if (options.GetAdditionalQueryOptionString("_agentId") != null)
                        _agentId = options.GetAdditionalQueryOptionString("_agentId");
                    if (options.GetAdditionalQueryOptionString("_supplierId") != null)
                        _supplierId = options.GetAdditionalQueryOptionString("_supplierId");
                    if (options.GetAdditionalQueryOptionString("_journeyTypeId") != null)
                        _journeyTypeId = options.GetAdditionalQueryOptionString("_journeyTypeId");
                    if (options.GetAdditionalQueryOptionString("_costCenterId") != null)
                        _costCenterId = options.GetAdditionalQueryOptionString("_costCenterId");
                    if (options.GetAdditionalQueryOptionString("_staffId") != null)
                        _staffId = options.GetAdditionalQueryOptionString("_staffId");
                    if (options.GetAdditionalQueryOptionString("_airlineId") != null)
                        _airlineId = options.GetAdditionalQueryOptionString("_airlineId");
                    if (options.GetAdditionalQueryOptionString("_paxTypeId") != null)
                        _paxTypeId = options.GetAdditionalQueryOptionString("_paxTypeId");

                    //"_journeyTypeId", "_costCenterId", "_staffId", "_airlineId"
                    if (_fromDate == "") _fromDate = "1901";
                    if (_toDate == "") _toDate = "2100";

                    string query = options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "','" + _fromDate + "','" + _toDate + "',";
                    query += _agentId + "," + _supplierId + "," + _journeyTypeId + "," + _paxTypeId + "," + _costCenterId + "," + _staffId + "," + _airlineId;

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Travel].[Fn_AgentStatement_SellAll](" + query + ")";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Travel.TravelStatement> lstData = oDs.Tables[0].ToList<BOL.Travel.TravelStatement>();
                    decimal balance = 0;
                    foreach (BOL.Travel.TravelStatement data in lstData)
                    {
                        balance = balance + data.Debit - data.Credit;
                        data.Balance = balance;
                    }
                    result.Items = lstData;

                    return new QueryResult<BOL.Travel.TravelStatement>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End TicketBooking Grid ======================================

            #region ============== SupplierStatement Grid ======================================
            MVCGridDefinitionTable.Add("SupplierStatementGrid", new MVCGridBuilder<BOL.Travel.TravelStatement>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "SLNO", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 500, allowChangePageSize: true, maxItemsPerPage: 500)
                .WithAdditionalQueryOptionNames("search", "_fromDate", "_toDate", "_agentId", "_supplierId", "_journeyTypeId", "_paxTypeId", "_costCenterId", "_staffId", "_airlineId")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("SLNO").WithHeaderText(BOL.Resources.Labels_Sales.SLNO)
                        .WithValueExpression(p => p.SLNO.ToString()).WithIsSearchable(true);
                    cols.Add("InvoiceDate").WithHeaderText(BOL.Resources.Labels_Sales.InvoiceDate)
                       .WithValueExpression(p => p.InvoiceDate.ToString()).WithIsSearchable(true);
                    cols.Add("InvoiceNo").WithHeaderText(BOL.Resources.Labels_Travel.InvoiceNo)
                        .WithValueExpression(p => p.InvoiceNo.ToString()).WithIsSearchable(true);
                    cols.Add("IssuedDate").WithHeaderText(BOL.Resources.Labels_Travel.IssuedDate)
                        .WithValueExpression(p => p.IssuedDate.ToString()).WithIsSearchable(true);
                    cols.Add("PaxType").WithHeaderText(BOL.Resources.Labels_Travel.PaxType)
                       .WithValueExpression(p => p.PaxType.ToString()).WithIsSearchable(true);
                    cols.Add("PaxName").WithHeaderText(BOL.Resources.Labels_Travel.PaxName)
                       .WithValueExpression(p => p.PaxName.ToString()).WithIsSearchable(true);
                    cols.Add("Sector").WithHeaderText(BOL.Resources.Labels_Travel.Sector)
                        .WithValueExpression(p => p.Sector.ToString()).WithIsSearchable(true);
                    cols.Add("NoOfSegment").WithHeaderText(BOL.Resources.Labels_Travel.NoOfSegment)
                        .WithValueExpression(p => p.NoOfSegment.ToString()).WithIsSearchable(true);
                    cols.Add("FareBasis").WithHeaderText(BOL.Resources.Labels_Travel.FareBasis)
                        .WithValueExpression(p => p.FareBasis.ToString()).WithIsSearchable(true);
                    cols.Add("TourCode").WithHeaderText(BOL.Resources.Labels_Travel.TourCode)
                        .WithValueExpression(p => p.TourCode.ToString()).WithIsSearchable(true);
                    cols.Add("PCC").WithHeaderText(BOL.Resources.Labels_Travel.PCC)
                        .WithValueExpression(p => p.PCC.ToString()).WithIsSearchable(true);
                    cols.Add("IATANO").WithHeaderText(BOL.Resources.Labels_Travel.IATANO)
                        .WithValueExpression(p => p.IATANO.ToString()).WithIsSearchable(true);
                    cols.Add("Airline").WithHeaderText(BOL.Resources.Labels_Travel.AirLine)
                        .WithValueExpression(p => p.Airline.ToString()).WithIsSearchable(true);
                    cols.Add("AirLineCode").WithHeaderText(BOL.Resources.Labels_Travel.AirLineCode)
                        .WithValueExpression(p => p.AirLineCode.ToString()).WithIsSearchable(true);
                    cols.Add("TicketNo").WithHeaderText(BOL.Resources.Labels_Travel.TicketNo)
                        .WithValueExpression(p => p.TicketNo.ToString()).WithIsSearchable(true);
                    cols.Add("AirPNR").WithHeaderText(BOL.Resources.Labels_Travel.AirPNR)
                       .WithValueExpression(p => p.AirPNR.ToString()).WithIsSearchable(true);
                    cols.Add("StaffSign").WithHeaderText(BOL.Resources.Labels_Travel.StaffSign)
                        .WithValueExpression(p => p.StaffSign.ToString()).WithIsSearchable(true);
                    cols.Add("ClientName").WithHeaderText(BOL.Resources.Labels_Travel.ClientName)
                        .WithValueExpression(p => p.ClientName.ToString()).WithIsSearchable(true);
                    cols.Add("FlightClass").WithHeaderText(BOL.Resources.Labels_Travel.FlightClass)
                        .WithValueExpression(p => p.FlightClass.ToString()).WithIsSearchable(true);
                    cols.Add("FlightNo").WithHeaderText(BOL.Resources.Labels_Travel.FlightNo)
                        .WithValueExpression(p => p.FlightNo.ToString()).WithIsSearchable(true);
                    cols.Add("TravelDate").WithHeaderText(BOL.Resources.Labels_Travel.TravelDate)
                        .WithValueExpression(p => p.TravelDate.ToString()).WithIsSearchable(true);
                    cols.Add("ReturnDate").WithHeaderText(BOL.Resources.Labels_Travel.ReturnDate)
                       .WithValueExpression(p => p.ReturnDate.ToString()).WithIsSearchable(true);
                    cols.Add("CostCenter").WithHeaderText(BOL.Resources.Labels_Travel.CostCenter)
                        .WithValueExpression(p => p.CostCenter.ToString()).WithIsSearchable(true);
                    cols.Add("Remarks").WithHeaderText(BOL.Resources.Labels_Travel.Remarks)
                        .WithValueExpression(p => p.Remarks.ToString()).WithIsSearchable(true);
                    cols.Add("DueDate").WithHeaderText(BOL.Resources.Labels_Travel.DueDate)
                        .WithValueExpression(p => p.DueDate.ToString()).WithIsSearchable(true);
                    cols.Add("UserName").WithHeaderText(BOL.Resources.Labels_Travel.CreatedUser)
                        .WithValueExpression(p => p.UserName.ToString()).WithIsSearchable(true);
                    cols.Add("JourneyType").WithHeaderText(BOL.Resources.Labels_Travel.JourneyType)
                        .WithValueExpression(p => p.JourneyType.ToString()).WithIsSearchable(true);
                    cols.Add("LocationName").WithHeaderText(BOL.Resources.Labels_Travel.Location)
                       .WithValueExpression(p => p.LocationName.ToString()).WithIsSearchable(true);
                    cols.Add("MarketFare").WithHeaderText(BOL.Resources.Labels_Travel.MarketFare)
                       .WithValueExpression(p => p.MarketFare.ToString()).WithIsSearchable(true);
                    cols.Add("Tax").WithHeaderText(BOL.Resources.Labels_Travel.Tax)
                       .WithValueExpression(p => p.Tax.ToString()).WithIsSearchable(true);
                    cols.Add("SupplierFee").WithHeaderText(BOL.Resources.Labels_Travel.SupplierFee)
                        .WithValueExpression(p => p.ServiceFee.ToString()).WithIsSearchable(true);
                    cols.Add("Input_STDCommission").WithHeaderText(BOL.Resources.Labels_Travel.Commission)
                     .WithValueExpression(p => p.Input_STDCommission.ToString()).WithIsSearchable(true);
                    cols.Add("Input_TDS").WithHeaderText(BOL.Resources.Labels_Travel.TDS)
                      .WithValueExpression(p => p.Input_TDS.ToString()).WithIsSearchable(true);
                    cols.Add("Input_SGST").WithHeaderText(BOL.Resources.Labels_Travel.SGST)
                      .WithValueExpression(p => p.Input_SGST.ToString()).WithIsSearchable(true);
                    cols.Add("Input_CGST").WithHeaderText(BOL.Resources.Labels_Travel.CGST)
                      .WithValueExpression(p => p.Input_CGST.ToString()).WithIsSearchable(true);
                    cols.Add("Input_IGST").WithHeaderText(BOL.Resources.Labels_Travel.IGST)
                      .WithValueExpression(p => p.Input_IGST.ToString()).WithIsSearchable(true);
                    cols.Add("Debit").WithHeaderText(BOL.Resources.Labels_Finance.Debit)
                       .WithValueExpression(p => p.Debit.ToString()).WithIsSearchable(true);
                    cols.Add("Credit").WithHeaderText(BOL.Resources.Labels_Finance.Credit)
                        .WithValueExpression(p => p.Credit.ToString()).WithIsSearchable(true);
                    cols.Add("Balance").WithHeaderText(BOL.Resources.Labels_Finance.Balance)
                       .WithValueExpression(p => p.Balance.ToString()).WithIsSearchable(true);
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridNew")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Travel.TravelStatement>();
                    var options = context.QueryOptions;

                    string _agentId = "0";
                    string _fromDate = "";
                    string _toDate = "";
                    string _supplierId = "0";
                    string _paxTypeId = "0";
                    string _journeyTypeId = "0";
                    string _costCenterId = "0";
                    string _staffId = "0";
                    string _airlineId = "0";
                    if (options.GetAdditionalQueryOptionString("_fromDate") != null)
                        _fromDate = options.GetAdditionalQueryOptionString("_fromDate");
                    if (options.GetAdditionalQueryOptionString("_toDate") != null)
                        _toDate = options.GetAdditionalQueryOptionString("_toDate");
                    if (options.GetAdditionalQueryOptionString("_agentId") != null)
                        _agentId = options.GetAdditionalQueryOptionString("_agentId");
                    if (options.GetAdditionalQueryOptionString("_supplierId") != null)
                        _supplierId = options.GetAdditionalQueryOptionString("_supplierId");
                    if (options.GetAdditionalQueryOptionString("_journeyTypeId") != null)
                        _journeyTypeId = options.GetAdditionalQueryOptionString("_journeyTypeId");
                    if (options.GetAdditionalQueryOptionString("_costCenterId") != null)
                        _costCenterId = options.GetAdditionalQueryOptionString("_costCenterId");
                    if (options.GetAdditionalQueryOptionString("_staffId") != null)
                        _staffId = options.GetAdditionalQueryOptionString("_staffId");
                    if (options.GetAdditionalQueryOptionString("_airlineId") != null)
                        _airlineId = options.GetAdditionalQueryOptionString("_airlineId");
                    if (options.GetAdditionalQueryOptionString("_paxTypeId") != null)
                        _paxTypeId = options.GetAdditionalQueryOptionString("_paxTypeId");

                    //"_journeyTypeId", "_costCenterId", "_staffId", "_airlineId"
                    if (_fromDate == "") _fromDate = "1901";
                    if (_toDate == "") _toDate = "2100";

                    string query = options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "','" + _fromDate + "','" + _toDate + "',";
                    query += _agentId + "," + _supplierId + "," + _journeyTypeId + "," + _paxTypeId + "," + _costCenterId + "," + _staffId + "," + _airlineId;

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Travel].[Fn_SupplierStatement_SellAll](" + query + ")";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Travel.TravelStatement> lstData = oDs.Tables[0].ToList<BOL.Travel.TravelStatement>();
                    decimal balance = 0;
                    foreach (BOL.Travel.TravelStatement data in lstData)
                    {
                        balance = balance + data.Debit - data.Credit;
                        data.Balance = balance;
                    }
                    result.Items = lstData;

                    return new QueryResult<BOL.Travel.TravelStatement>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End SupplierStatementGrid Grid ======================================

            #region ============== AirLineBlock Grid ======================================
            MVCGridDefinitionTable.Add("AirlineBlockGrid", new MVCGridBuilder<BOL.Travel.tAirlineBlocks>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "BookingDate", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("AirLine").WithHeaderText(BOL.Resources.Labels_Travel.AirLine)
                        .WithValueExpression(p => p.Airline.ToString()).WithIsSearchable(true);
                    cols.Add("BookingDate").WithHeaderText(BOL.Resources.Labels_Travel.BookingDate)
                        .WithValueExpression(p => p.BookingDate.ToString()).WithIsSearchable(true);
                    cols.Add("Agent").WithHeaderText(BOL.Resources.Labels_Travel.Agent)
                       .WithValueExpression(p => p.Agent.ToString()).WithIsSearchable(true);
                    cols.Add("Supplier").WithHeaderText(BOL.Resources.Labels_Travel.Supplier)
                       .WithValueExpression(p => p.Supplier.ToString()).WithIsSearchable(true);
                    cols.Add("GoingDate").WithHeaderText(BOL.Resources.Labels_Travel.GoingDate)
                       .WithValueExpression(p => p.GoingDate.ToString()).WithIsSearchable(true);
                    cols.Add("ReturnDate").WithHeaderText(BOL.Resources.Labels_Travel.ReturnDate)
                      .WithValueExpression(p => p.ReturnDate.ToString()).WithIsSearchable(true);
                    cols.Add("Days").WithHeaderText(BOL.Resources.Labels_Travel.Days)
                      .WithValueExpression(p => p.Days.ToString()).WithIsSearchable(true);
                    cols.Add("Seats").WithHeaderText(BOL.Resources.Labels_Travel.Seats)
                      .WithValueExpression(p => p.Seats.ToString()).WithIsSearchable(true);
                    cols.Add("Fare").WithHeaderText(BOL.Resources.Labels_Travel.Fare)
                     .WithValueExpression(p => p.Fare.ToString()).WithIsSearchable(true);
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "AirlineBlock", new { id = p.ABID }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddAirlineBlock\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tAirlineBlocks','{Model.ABID}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Travel.tAirlineBlocks>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Travel].[Fn_tAirlineBlocks_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Travel.tAirlineBlocks> loc = new List<BOL.Travel.tAirlineBlocks>();
                    result.Items = oDs.Tables[0].ToList<BOL.Travel.tAirlineBlocks>();
                    return new QueryResult<BOL.Travel.tAirlineBlocks>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End AirLineBlock Grid ======================================
        }

        public static void RegisterPortalGrids()
        {
            ColumnDefaults colDefauls = new ColumnDefaults()
            {
                EnableSorting = true,
                IsSearchable = true
            };

            #region ============== Agent Grid approved ======================================
            MVCGridDefinitionTable.Add("AgentGrid", new MVCGridBuilder<BOL.Portal.tAgents>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "AgentName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("AgentName").WithHeaderText(BOL.Resources.Labels_Portal.AgentName)
                        .WithValueExpression(p => p.AgentName.ToString()).WithIsSearchable(true);
                    cols.Add("UserName").WithHeaderText(BOL.Resources.Labels_Portal.UserName)
                        .WithValueExpression(p => p.AgentUserName.ToString()).WithIsSearchable(true);
                    cols.Add("LicenseNo").WithHeaderText(BOL.Resources.Labels_Portal.LicenseNo)
                        .WithValueExpression(p => p.LicenseNo.ToString()).WithIsSearchable(true);
                    cols.Add("NatureOfBusiness").WithHeaderText(BOL.Resources.Labels_Portal.NatureOfBusiness)
                        .WithValueExpression(p => p.NatureOfBusiness.ToString()).WithIsSearchable(true);
                    cols.Add("OwnerName").WithHeaderText(BOL.Resources.Labels_Portal.OwnerName)
                        .WithValueExpression(p => p.OwnerName.ToString()).WithIsSearchable(true);
                    cols.Add("ReservationEmail").WithHeaderText(BOL.Resources.Labels_Portal.ReservationEmail)
                        .WithValueExpression(p => p.ReservationEmail.ToString()).WithIsSearchable(true);
                    cols.Add("CountryName").WithHeaderText(BOL.Resources.Labels_Portal.Country)
                         .WithValueExpression(p => p.CountryName.ToString()).WithIsSearchable(true);
                    cols.Add("City").WithHeaderText(BOL.Resources.Labels_Portal.City)
                        .WithValueExpression(p => p.City.ToString()).WithIsSearchable(true);
                    cols.Add("StatusUpdatedDate").WithHeaderText("Accepted Date")
                        .WithValueExpression(p => p.StatusUpdatedDate.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.AgentId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "Agent", new { id = p.AgentId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddAgent\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tAgents','{Model.AgentId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tAgents>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tAgents_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "',1)";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tAgents> loc = new List<BOL.Portal.tAgents>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tAgents>();
                    return new QueryResult<BOL.Portal.tAgents>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Agent Grid ======================================

            #region ============== Agent Grid Pending/Rejected ======================================
            MVCGridDefinitionTable.Add("AgentQueueGrid", new MVCGridBuilder<BOL.Portal.tAgents>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "AgentName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("AgentName").WithHeaderText(BOL.Resources.Labels_Portal.AgentName)
                        .WithValueExpression(p => p.AgentName.ToString()).WithIsSearchable(true);
                    cols.Add("LicenseNo").WithHeaderText(BOL.Resources.Labels_Portal.LicenseNo)
                        .WithValueExpression(p => p.LicenseNo.ToString()).WithIsSearchable(true);
                    cols.Add("NatureOfBusiness").WithHeaderText(BOL.Resources.Labels_Portal.NatureOfBusiness)
                        .WithValueExpression(p => p.NatureOfBusiness.ToString()).WithIsSearchable(true);
                    cols.Add("OwnerName").WithHeaderText(BOL.Resources.Labels_Portal.OwnerName)
                        .WithValueExpression(p => p.OwnerName.ToString()).WithIsSearchable(true);
                    cols.Add("ReservationEmail").WithHeaderText(BOL.Resources.Labels_Portal.ReservationEmail)
                        .WithValueExpression(p => p.ReservationEmail.ToString()).WithIsSearchable(true);
                    cols.Add("CountryName").WithHeaderText(BOL.Resources.Labels_Portal.Country)
                        .WithValueExpression(p => p.CountryName.ToString()).WithIsSearchable(true);
                    cols.Add("City").WithHeaderText(BOL.Resources.Labels_Portal.City)
                        .WithValueExpression(p => p.City.ToString()).WithIsSearchable(true);
                    cols.Add("CreatedDate").WithHeaderText(BOL.Resources.Labels.CreatedDate)
                        .WithValueExpression(p => p.CreatedDate.ToString()).WithIsSearchable(true);
                    cols.Add("Status").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.Status)
                        .WithSorting(false)
                        .WithColumnWidth("120px").WithTextAlignment("center")
                        .WithValueTemplate("<span class='badge' style='padding:6px 10px;background-color:{Model.StatusColor}'>{Model.Status}</span>");
                    cols.Add("edit").WithHtmlEncoding(false)
                      .WithSorting(false)
                      .WithHeaderText(" ").WithColumnWidth("100px").WithTextAlignment("center")
                      .WithValueTemplate("<button class='btn btn-primary btn-xs' onclick=fnViewAgentRequest({Model.AgentId})><i class=\"glyphicon glyphicon-edit\"></i><span>View</span></button>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tAgents>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tAgents_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "',2)";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tAgents> loc = new List<BOL.Portal.tAgents>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tAgents>();
                    return new QueryResult<BOL.Portal.tAgents>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Agent Grid ======================================

            #region ============== Supplier Grid ======================================
            MVCGridDefinitionTable.Add("PortalSupplierGrid", new MVCGridBuilder<BOL.Portal.tSuppliers>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "SupplierName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("SupplierName").WithHeaderText(BOL.Resources.Labels_Portal.SupplierName)
                        .WithValueExpression(p => p.SupplierName.ToString()).WithIsSearchable(true);
                    cols.Add("LicenseNo").WithHeaderText(BOL.Resources.Labels_Portal.LicenseNo)
                        .WithValueExpression(p => p.LicenseNo.ToString()).WithIsSearchable(true);
                    cols.Add("PhoneNo").WithHeaderText(BOL.Resources.Labels_Portal.PhoneNo)
                        .WithValueExpression(p => p.PhoneNo.ToString()).WithIsSearchable(true);
                    cols.Add("OwnerName").WithHeaderText(BOL.Resources.Labels_Portal.OwnerName)
                        .WithValueExpression(p => p.OwnerName.ToString()).WithIsSearchable(true);
                    cols.Add("ReservationEmail").WithHeaderText(BOL.Resources.Labels_Portal.ReservationEmail)
                        .WithValueExpression(p => p.ReservationEmail.ToString()).WithIsSearchable(true);
                    cols.Add("SupplierUserName").WithHeaderText(BOL.Resources.Labels_Portal.UserName)
                         .WithValueExpression(p => p.SupplierUserName.ToString()).WithIsSearchable(true);
                    cols.Add("CountryName").WithHeaderText(BOL.Resources.Labels_Portal.Country)
                         .WithValueExpression(p => p.CountryName.ToString()).WithIsSearchable(true);
                    cols.Add("City").WithHeaderText(BOL.Resources.Labels_Portal.City)
                        .WithValueExpression(p => p.City.ToString()).WithIsSearchable(true);
                    cols.Add("CreatedDate").WithHeaderText(BOL.Resources.Labels.CreatedDate)
                        .WithValueExpression(p => p.CreatedDate.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.SupplierId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "Portal/Supplier", new { id = p.SupplierId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddSupplier\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tSuppliers','{Model.SupplierId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tSuppliers>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tSuppliers_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tSuppliers> loc = new List<BOL.Portal.tSuppliers>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tSuppliers>();
                    return new QueryResult<BOL.Portal.tSuppliers>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Supplier Grid ======================================

            #region ============== AgentCredit Grid ======================================
            MVCGridDefinitionTable.Add("AgentCreditGrid", new MVCGridBuilder<BOL.Portal.tAgentDebitCredits>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "AgentName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("CreatedDate").WithHeaderText(BOL.Resources.Labels_Portal.Date)
                       .WithValueExpression(p => p.CreatedDate.ToString()).WithIsSearchable(true);
                    cols.Add("AgentName").WithHeaderText(BOL.Resources.Labels_Portal.AgentName)
                        .WithValueExpression(p => p.AgentName.ToString()).WithIsSearchable(true);
                    cols.Add("CreditTowardsText").WithHeaderText(BOL.Resources.Labels_Portal.CreditTowards)
                        .WithValueExpression(p => p.CreditTowardsText.ToString()).WithIsSearchable(true);
                    cols.Add("CreditTypeText").WithHeaderText(BOL.Resources.Labels_Portal.CreditType)
                        .WithValueExpression(p => p.CreditTypeText.ToString()).WithIsSearchable(true);
                    cols.Add("Credit").WithHeaderText(BOL.Resources.Labels_Portal.CreditAmount)
                        .WithValueExpression(p => p.Credit.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_Portal.Description)
                        .WithValueExpression(p => p.Description.ToString()).WithIsSearchable(true);

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tAgentDebitCredits>();
                    var options = context.QueryOptions;


                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tAgentDebitCredits_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "',2)";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tAgentDebitCredits> loc = new List<BOL.Portal.tAgentDebitCredits>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tAgentDebitCredits>();
                    return new QueryResult<BOL.Portal.tAgentDebitCredits>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Agent Grid ======================================

            #region ============== AgentCredit Grid ======================================
            MVCGridDefinitionTable.Add("AgentDebitGrid", new MVCGridBuilder<BOL.Portal.tAgentDebitCredits>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "AgentName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("CreatedDate").WithHeaderText(BOL.Resources.Labels_Portal.Date)
                       .WithValueExpression(p => p.CreatedDate.ToString()).WithIsSearchable(true);
                    cols.Add("AgentName").WithHeaderText(BOL.Resources.Labels_Portal.AgentName)
                        .WithValueExpression(p => p.AgentName.ToString()).WithIsSearchable(true);
                    cols.Add("CreditTowardsText").WithHeaderText(BOL.Resources.Labels_Portal.DebitTowards)
                        .WithValueExpression(p => p.CreditTowardsText.ToString()).WithIsSearchable(true);
                    cols.Add("CreditTypeText").WithHeaderText(BOL.Resources.Labels_Portal.DebitType)
                        .WithValueExpression(p => p.CreditTypeText.ToString()).WithIsSearchable(true);
                    cols.Add("Credit").WithHeaderText(BOL.Resources.Labels_Portal.DebitAmount)
                        .WithValueExpression(p => p.Debit.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_Portal.Description)
                        .WithValueExpression(p => p.Description.ToString()).WithIsSearchable(true);

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tAgentDebitCredits>();
                    var options = context.QueryOptions;


                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tAgentDebitCredits_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "',1)";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tAgentDebitCredits> loc = new List<BOL.Portal.tAgentDebitCredits>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tAgentDebitCredits>();
                    return new QueryResult<BOL.Portal.tAgentDebitCredits>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Agent Grid ======================================

            #region ============== FlightMarkUp Grid ======================================
            MVCGridDefinitionTable.Add("FlightMarkUpGrid", new MVCGridBuilder<BOL.Portal.tFlightMarkUps>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "CreatedDate", defaultSortDirection: SortDirection.Dsc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("CreatedDate").WithHeaderText(BOL.Resources.Labels_Portal.Date)
                        .WithValueExpression(p => p.CreatedDate.ToString()).WithIsSearchable(true);
                    cols.Add("UserType").WithHeaderText(BOL.Resources.Labels_Portal.UserType)
                        .WithValueExpression(p => p.UserType.ToString()).WithIsSearchable(true);
                    cols.Add("AgentB2C").WithHeaderText(BOL.Resources.Labels_Portal.AgentB2C)
                        .WithValueExpression(p => p.AgentB2C.ToString()).WithIsSearchable(true);
                    cols.Add("Airline").WithHeaderText(BOL.Resources.Labels_Portal.Airline)
                        .WithValueExpression(p => p.Airline.ToString()).WithIsSearchable(true);
                    cols.Add("MarkUpTypeText").WithHeaderText(BOL.Resources.Labels_Portal.MarkUpType)
                        .WithValueExpression(p => p.MarkUpTypeText.ToString()).WithIsSearchable(true);
                    //cols.Add("MarkUpValue").WithHeaderText(BOL.Resources.Labels_Portal.MarkUpValue).WithColumnWidth("100px")
                    //    .WithValueExpression(p => p.MarkUpValue.ToString()).WithIsSearchable(true);
                    cols.Add("MarkUpValue").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels_Portal.MarkUpValue)
                       .WithSorting(false)
                       .WithColumnWidth("100px").WithTextAlignment("center")
                       .WithValueTemplate("<div id='divMarkUpValue_{Model.FMID}' style='width:100%'>{Model.MarkUpValue}</div>");
                    cols.Add("edit").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("100px").WithTextAlignment("center")
                       .WithValueTemplate("<a id='btnEdit_{Model.FMID}' class='btn btn-primary btn-xs' onclick=fnEditMarkUpValue({Model.FMID},{Model.MarkUpValue})><i class=\"glyphicon glyphicon-edit\"></i> <span></span></a><a id='btnSave_{Model.FMID}' class='btn btn-primary btn-xs' style='display:none' onclick=fnSaveMarkUpValue({Model.FMID})><i class=\"glyphicon glyphicon-floppy-disk\"></i> <span></span></a><a class='btn btn-primary btn-xs' onclick=fnDeleteFlightMarkUp({Model.FMID}) style='margin:0px 10px'><i class=\"glyphicon glyphicon-trash\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tFlightMarkUps>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tFlightMarkUps_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tFlightMarkUps> loc = new List<BOL.Portal.tFlightMarkUps>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tFlightMarkUps>();
                    return new QueryResult<BOL.Portal.tFlightMarkUps>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End FlightMarkUp Grid ======================================

            #region ============== HotelMarkUp Grid ======================================
            MVCGridDefinitionTable.Add("HotelMarkUpGrid", new MVCGridBuilder<BOL.Portal.tHotelMarkUps>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "CreatedDate", defaultSortDirection: SortDirection.Dsc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("CreatedDate").WithHeaderText(BOL.Resources.Labels_Portal.Date)
                        .WithValueExpression(p => p.CreatedDate.ToString()).WithIsSearchable(true);
                    cols.Add("UserType").WithHeaderText(BOL.Resources.Labels_Portal.UserType)
                        .WithValueExpression(p => p.UserType.ToString()).WithIsSearchable(true);
                    cols.Add("AgentB2C").WithHeaderText(BOL.Resources.Labels_Portal.AgentB2C)
                        .WithValueExpression(p => p.AgentB2C.ToString()).WithIsSearchable(true);
                    cols.Add("MarkUpTypeText").WithHeaderText(BOL.Resources.Labels_Portal.MarkUpType)
                        .WithValueExpression(p => p.MarkUpTypeText.ToString()).WithIsSearchable(true);
                    cols.Add("MarkUpValue").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels_Portal.MarkUpValue)
                       .WithSorting(false)
                       .WithColumnWidth("100px").WithTextAlignment("center")
                       .WithValueTemplate("<div id='divMarkUpValue_{Model.HMID}' style='width:100%'>{Model.MarkUpValue}</div>");
                    cols.Add("edit").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("100px").WithTextAlignment("center")
                       .WithValueTemplate("<a id='btnEdit_{Model.HMID}' class='btn btn-primary btn-xs' onclick=fnEditMarkUpValue({Model.HMID},{Model.MarkUpValue})><i class=\"glyphicon glyphicon-edit\"></i> <span></span></a><a id='btnSave_{Model.HMID}' class='btn btn-primary btn-xs' style='display:none' onclick=fnSaveMarkUpValue({Model.HMID})><i class=\"glyphicon glyphicon-floppy-disk\"></i> <span></span></a><a class='btn btn-primary btn-xs' onclick=fnDeleteHotelMarkUp({Model.HMID}) style='margin:0px 10px'><i class=\"glyphicon glyphicon-trash\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tHotelMarkUps>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tHotelMarkUps_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tHotelMarkUps> loc = new List<BOL.Portal.tHotelMarkUps>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tHotelMarkUps>();
                    return new QueryResult<BOL.Portal.tHotelMarkUps>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End HotelMarkUp Grid ======================================

            #region ============== CurrencyExchange Grid ======================================
            MVCGridDefinitionTable.Add("CurrencyExchangeGrid", new MVCGridBuilder<BOL.Portal.tCurrencyExchanges>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "SLNO", defaultSortDirection: SortDirection.Dsc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("SLNO").WithHeaderText(BOL.Resources.Labels_Portal.SLNO)
                        .WithValueExpression(p => p.SLNO.ToString()).WithIsSearchable(true);
                    cols.Add("BaseCurrency").WithHeaderText(BOL.Resources.Labels_Portal.BaseCurrency)
                        .WithValueExpression(p => p.BaseCurrency.ToString()).WithIsSearchable(true);
                    cols.Add("ExchangeRate").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels_Portal.ExchangeRate)
                       .WithSorting(false)
                       .WithColumnWidth("150px").WithTextAlignment("center")
                       .WithValueTemplate("<div id='divCurrencyExchange_{Model.CEID}' style='width:100%'>{Model.ExchangeRate}</div>");
                    cols.Add("edit").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("100px").WithTextAlignment("center")
                       .WithValueTemplate("<a id='btnEdit_{Model.CEID}' class='btn btn-primary btn-xs' onclick=fnEditExchangeRate({Model.CEID},{Model.ExchangeRate})><i class=\"glyphicon glyphicon-edit\"></i> <span></span></a><a id='btnSave_{Model.CEID}' class='btn btn-primary btn-xs' style='display:none' onclick=fnSaveExchangeRate({Model.CEID})><i class=\"glyphicon glyphicon-floppy-disk\"></i> <span></span></a><a class='btn btn-primary btn-xs' onclick=fnDeleteCurrencyExchange({Model.CEID}) style='display:none;margin:0px 10px'><i class=\"glyphicon glyphicon-trash\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tCurrencyExchanges>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tCurrencyExchanges_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tCurrencyExchanges> loc = new List<BOL.Portal.tCurrencyExchanges>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tCurrencyExchanges>();
                    return new QueryResult<BOL.Portal.tCurrencyExchanges>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End CurrencyExchange Grid ======================================

            #region ============== Representative Grid ======================================
            MVCGridDefinitionTable.Add("RepresentativeGrid", new MVCGridBuilder<BOL.Portal.tRepresentatives>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "AgentName", defaultSortDirection: SortDirection.Dsc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("AgentName").WithHeaderText(BOL.Resources.Labels_Portal.Agent)
                       .WithValueExpression(p => p.AgentName.ToString()).WithIsSearchable(true);
                    cols.Add("TitleText").WithHeaderText(BOL.Resources.Labels_Portal.Title)
                       .WithValueExpression(p => p.TitleText.ToString()).WithIsSearchable(true);
                    cols.Add("Name").WithHeaderText(BOL.Resources.Labels_Portal.Name)
                        .WithValueExpression(p => p.Name.ToString()).WithIsSearchable(true);
                    cols.Add("Email").WithHeaderText(BOL.Resources.Labels_Portal.Email)
                        .WithValueExpression(p => p.Email.ToString()).WithIsSearchable(true);
                    cols.Add("PhoneNo").WithHeaderText(BOL.Resources.Labels_Portal.PhoneNo)
                        .WithValueExpression(p => p.PhoneNo.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.RPID}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "Representative", new { id = p.RPID }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddRepresentative\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tRepresentatives','{Model.RPID}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tRepresentatives>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tRepresentatives_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tRepresentatives> loc = new List<BOL.Portal.tRepresentatives>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tRepresentatives>();
                    return new QueryResult<BOL.Portal.tRepresentatives>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End CurrencyExchange Grid ======================================

            #region ============== AgentCreditRequest Grid ======================================
            MVCGridDefinitionTable.Add("AgentCreditRequestGrid", new MVCGridBuilder<BOL.Portal.tAgentCreditRequests>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "AgentName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("AgentId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("CreatedDate").WithHeaderText(BOL.Resources.Labels_Portal.Date)
                       .WithValueExpression(p => p.CreatedDate.ToString()).WithIsSearchable(true);
                    cols.Add("CreditTowardsText").WithHeaderText(BOL.Resources.Labels_Portal.CreditTowards)
                        .WithValueExpression(p => p.CreditTowardsText.ToString()).WithIsSearchable(true);
                    cols.Add("CreditAmount").WithHeaderText(BOL.Resources.Labels_Portal.CreditAmount)
                        .WithValueExpression(p => p.CreditAmount.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_Portal.Description)
                        .WithValueExpression(p => p.Description.ToString()).WithIsSearchable(true);
                    cols.Add("Status").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.Status)
                       .WithSorting(false)
                       .WithColumnWidth("120px").WithTextAlignment("center")
                       .WithValueTemplate("<span class='badge' style='padding:6px 10px;background-color:{Model.StatusColor}'>{Model.Status}</span>");
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tAgentCreditRequests>();
                    var options = context.QueryOptions;


                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tAgentCreditRequests_SellAll](" + options.GetPageParameterString("AgentId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    if (sortColumn == " asc") sortColumn = "CRID asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tAgentCreditRequests> loc = new List<BOL.Portal.tAgentCreditRequests>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tAgentCreditRequests>();
                    return new QueryResult<BOL.Portal.tAgentCreditRequests>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Agent Grid ======================================

            #region ============== AgentCreditRequest Grid ======================================
            MVCGridDefinitionTable.Add("AgentCreditRequestApprovalGrid", new MVCGridBuilder<BOL.Portal.tAgentCreditRequests>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "AgentName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("CreatedDate").WithHeaderText(BOL.Resources.Labels_Portal.Date)
                       .WithValueExpression(p => p.CreatedDate.ToString()).WithIsSearchable(true);
                    cols.Add("AgentName").WithHeaderText(BOL.Resources.Labels_Portal.Agent)
                       .WithValueExpression(p => p.AgentName.ToString()).WithIsSearchable(true);
                    cols.Add("CreditTowardsText").WithHeaderText(BOL.Resources.Labels_Portal.CreditTowards)
                        .WithValueExpression(p => p.CreditTowardsText.ToString()).WithIsSearchable(true);
                    cols.Add("CreditAmount").WithHeaderText(BOL.Resources.Labels_Portal.CreditAmount)
                        .WithValueExpression(p => p.CreditAmount.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_Portal.Description)
                        .WithValueExpression(p => p.Description.ToString()).WithIsSearchable(true);
                    cols.Add("Status").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.Status)
                       .WithSorting(false)
                       .WithColumnWidth("120px").WithTextAlignment("center")
                       .WithValueTemplate("<span class='badge' style='padding:6px 10px;background-color:{Model.StatusColor}'>{Model.Status}</span>");
                    cols.Add("edit").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("100px").WithTextAlignment("center")
                       .WithValueTemplate("<button class='btn btn-primary btn-xs' onclick=fnApproveRejectRequest({Model.CRID}) {Model.BtnDisabled}><i class=\"glyphicon glyphicon-edit\"></i><span>View</span></button>");
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tAgentCreditRequests>();
                    var options = context.QueryOptions;


                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tAgentCreditRequests_SellAll_Approval](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    if (sortColumn == " asc") sortColumn = "CRID asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tAgentCreditRequests> loc = new List<BOL.Portal.tAgentCreditRequests>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tAgentCreditRequests>();
                    return new QueryResult<BOL.Portal.tAgentCreditRequests>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Agent Grid ======================================

            #region ============== AgentCreditRequest Grid ======================================
            MVCGridDefinitionTable.Add("CreditLedgerGrid", new MVCGridBuilder<BOL.Portal.tAgentCreditRequests>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "CreatedDate", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search", "_agentId", "_fromDate", "_toDate")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("SLNO").WithHeaderText(BOL.Resources.Labels_Portal.SLNO)
                       .WithValueExpression(p => p.SLNO.ToString()).WithIsSearchable(true);
                    cols.Add("CreatedDate").WithHeaderText(BOL.Resources.Labels_Portal.Date)
                       .WithValueExpression(p => p.CreatedDate.ToString()).WithIsSearchable(true);
                    cols.Add("AgentName").WithHeaderText(BOL.Resources.Labels_Portal.Agent)
                       .WithValueExpression(p => p.AgentName.ToString()).WithIsSearchable(true);
                    cols.Add("CreditTowardsText").WithHeaderText(BOL.Resources.Labels_Portal.CreditTowards)
                        .WithValueExpression(p => p.CreditTowardsText.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_Portal.Description)
                        .WithValueExpression(p => p.Description.ToString()).WithIsSearchable(true);
                    cols.Add("Debit").WithHeaderText(BOL.Resources.Labels_Finance.Debit)
                        .WithValueExpression(p => p.Debit.ToString()).WithIsSearchable(true);
                    cols.Add("Credit").WithHeaderText(BOL.Resources.Labels_Finance.Credit)
                        .WithValueExpression(p => p.Credit.ToString()).WithIsSearchable(true);
                    cols.Add("Balance").WithHeaderText(BOL.Resources.Labels_Finance.Balance)
                        .WithValueExpression(p => p.Balance.ToString()).WithIsSearchable(true);
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tAgentCreditRequests>();
                    var options = context.QueryOptions;
                    string _agentId = options.GetPageParameterString("AgentId");
                    if (_agentId == null) _agentId = "0";
                    string _fromDate = "";
                    string _toDate = "";
                    if (options.GetAdditionalQueryOptionString("_agentId") != null)
                        _agentId = options.GetAdditionalQueryOptionString("_agentId");
                    if (options.GetAdditionalQueryOptionString("_fromDate") != null)
                        _fromDate = options.GetAdditionalQueryOptionString("_fromDate");
                    if (options.GetAdditionalQueryOptionString("_toDate") != null)
                        _toDate = options.GetAdditionalQueryOptionString("_toDate");

                    string query = options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "',";
                    query += _agentId + ",'" + _fromDate + "','" + _toDate + "'";
                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_Report_Credit_Ledger](" + query + ")";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    if (sortColumn == " asc") sortColumn = "CreatedDate asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);
                    DataTable oDt = oDs.Tables[0];
                    decimal balance = 0;
                    foreach (DataRow oDr in oDt.Rows)
                    {
                        balance = balance + Convert.ToDecimal(oDr["Debit"]) - Convert.ToDecimal(oDr["Credit"]);
                        oDr["Balance"] = balance.ToString();
                    }
                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tAgentCreditRequests> loc = new List<BOL.Portal.tAgentCreditRequests>();
                    result.Items = oDt.ToList<BOL.Portal.tAgentCreditRequests>();
                    return new QueryResult<BOL.Portal.tAgentCreditRequests>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Agent Grid ======================================

            #region ============== AgentFlightMarkUp Grid ======================================
            MVCGridDefinitionTable.Add("AgentFlightMarkUpGrid", new MVCGridBuilder<BOL.Portal.tAgentFlightMarkUps>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "CreatedDate", defaultSortDirection: SortDirection.Dsc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("CreatedDate").WithHeaderText(BOL.Resources.Labels_Portal.Date)
                        .WithValueExpression(p => p.CreatedDate.ToString()).WithIsSearchable(true);
                    cols.Add("AgentName").WithHeaderText(BOL.Resources.Labels_Portal.AgentName)
                        .WithValueExpression(p => p.AgentName.ToString()).WithIsSearchable(true);
                    cols.Add("Airline").WithHeaderText(BOL.Resources.Labels_Portal.Airline)
                        .WithValueExpression(p => p.Airline.ToString()).WithIsSearchable(true);
                    cols.Add("MarkUpTypeText").WithHeaderText(BOL.Resources.Labels_Portal.MarkUpType)
                        .WithValueExpression(p => p.MarkUpTypeText.ToString()).WithIsSearchable(true);
                    cols.Add("MarkUpValue").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels_Portal.MarkUpValue)
                       .WithSorting(false)
                       .WithColumnWidth("100px").WithTextAlignment("center")
                       .WithValueTemplate("<div id='divMarkUpValue_{Model.AFMID}' style='width:100%'>{Model.MarkUpValue}</div>");
                    cols.Add("edit").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("100px").WithTextAlignment("center")
                       .WithValueTemplate("<a id='btnEdit_{Model.AFMID}' class='btn btn-primary btn-xs' onclick=fnEditMarkUpValue({Model.AFMID},{Model.MarkUpValue})><i class=\"glyphicon glyphicon-edit\"></i> <span></span></a><a id='btnSave_{Model.AFMID}' class='btn btn-primary btn-xs' style='display:none' onclick=fnSaveMarkUpValue({Model.AFMID})><i class=\"glyphicon glyphicon-floppy-disk\"></i> <span></span></a><a class='btn btn-primary btn-xs' onclick=fnDeleteAgentFlightMarkUp({Model.AFMID}) style='margin:0px 10px'><i class=\"glyphicon glyphicon-trash\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tAgentFlightMarkUps>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tAgentFlightMarkUps_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tAgentFlightMarkUps> loc = new List<BOL.Portal.tAgentFlightMarkUps>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tAgentFlightMarkUps>();
                    return new QueryResult<BOL.Portal.tAgentFlightMarkUps>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End AgentFlightMarkUp Grid ======================================

            #region ============== AgentCashRequest Grid ======================================
            MVCGridDefinitionTable.Add("AgentCashRequestGrid", new MVCGridBuilder<BOL.Portal.tAgentCashRequests>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "AgentName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("AgentId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("CreatedDate").WithHeaderText(BOL.Resources.Labels_Portal.Date)
                       .WithValueExpression(p => p.CreatedDate.ToString()).WithIsSearchable(true);
                    cols.Add("RequestType").WithHeaderText(BOL.Resources.Labels_Portal.RequestType)
                       .WithValueExpression(p => p.RequestTypeText.ToString()).WithIsSearchable(true);
                    cols.Add("Bank").WithHeaderText(BOL.Resources.Labels_Portal.Bank)
                       .WithValueExpression(p => p.BankName.ToString()).WithIsSearchable(true);
                    cols.Add("Branch").WithHeaderText(BOL.Resources.Labels_Portal.Branch)
                       .WithValueExpression(p => p.RequestTypeText.ToString()).WithIsSearchable(true);
                    cols.Add("TransactionNo").WithHeaderText(BOL.Resources.Labels_Portal.TransactionNo)
                       .WithValueExpression(p => p.TransactionNo.ToString()).WithIsSearchable(true);
                    cols.Add("CashTowardsText").WithHeaderText(BOL.Resources.Labels_Portal.CreditTowards)
                        .WithValueExpression(p => p.CreditTowardsText.ToString()).WithIsSearchable(true);
                    cols.Add("CashAmount").WithHeaderText(BOL.Resources.Labels_Portal.Amount)
                        .WithValueExpression(p => p.Amount.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_Portal.Remarks)
                        .WithValueExpression(p => p.Remarks.ToString()).WithIsSearchable(true);
                    cols.Add("Status").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.Status)
                       .WithSorting(false)
                       .WithColumnWidth("120px").WithTextAlignment("center")
                       .WithValueTemplate("<span class='badge' style='padding:6px 10px;background-color:{Model.StatusColor}'>{Model.Status}</span>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tAgentCashRequests>();
                    var options = context.QueryOptions;


                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tAgentCashRequests_SellAll](" + options.GetPageParameterString("AgentId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    if (sortColumn == " asc") sortColumn = "CRID asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tAgentCashRequests> loc = new List<BOL.Portal.tAgentCashRequests>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tAgentCashRequests>();
                    return new QueryResult<BOL.Portal.tAgentCashRequests>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Agent Grid ======================================

            #region ============== AgentCashRequest Grid ======================================
            MVCGridDefinitionTable.Add("AgentCashRequestApprovalGrid", new MVCGridBuilder<BOL.Portal.tAgentCashRequests>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "AgentName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                 .WithAdditionalQueryOptionNames("search", "_agentId", "_statusId", "_fromDate", "_toDate")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("CreatedDate").WithHeaderText(BOL.Resources.Labels_Portal.Date)
                       .WithValueExpression(p => p.CreatedDate.ToString()).WithIsSearchable(true);
                    cols.Add("AgentName").WithHeaderText(BOL.Resources.Labels_Portal.Agent)
                       .WithValueExpression(p => p.AgentName.ToString()).WithIsSearchable(true);
                    cols.Add("RequestType").WithHeaderText(BOL.Resources.Labels_Portal.RequestType)
                       .WithValueExpression(p => p.RequestTypeText.ToString()).WithIsSearchable(true);
                    cols.Add("Bank").WithHeaderText(BOL.Resources.Labels_Portal.Bank)
                       .WithValueExpression(p => p.BankName.ToString()).WithIsSearchable(true);
                    cols.Add("Branch").WithHeaderText(BOL.Resources.Labels_Portal.Branch)
                       .WithValueExpression(p => p.RequestTypeText.ToString()).WithIsSearchable(true);
                    cols.Add("TransactionNo").WithHeaderText(BOL.Resources.Labels_Portal.TransactionNo)
                       .WithValueExpression(p => p.TransactionNo.ToString()).WithIsSearchable(true);
                    cols.Add("CashTowardsText").WithHeaderText(BOL.Resources.Labels_Portal.CreditTowards)
                        .WithValueExpression(p => p.CreditTowardsText.ToString()).WithIsSearchable(true);
                    cols.Add("CashAmount").WithHeaderText(BOL.Resources.Labels_Portal.Amount)
                        .WithValueExpression(p => p.Amount.ToString()).WithIsSearchable(true);
                    cols.Add("Status").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.Status)
                       .WithSorting(false)
                       .WithColumnWidth("120px").WithTextAlignment("center")
                       .WithValueTemplate("<span class='badge' style='padding:6px 10px;background-color:{Model.StatusColor}'>{Model.Status}</span>");
                    cols.Add("edit").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("100px").WithTextAlignment("center")
                       .WithValueTemplate("<button class='btn btn-primary btn-xs' onclick=fnApproveRejectRequest({Model.CRID}) {Model.BtnDisabled}><i class=\"glyphicon glyphicon-edit\"></i><span>View</span></button>");
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tAgentCashRequests>();
                    var options = context.QueryOptions;

                    string _agentId = options.GetPageParameterString("AgentId");
                    if (_agentId == null) _agentId = "0";
                    string _fromDate = "";
                    string _toDate = "";
                    string _statusId = "0";
                    if (options.GetAdditionalQueryOptionString("_agentId") != null)
                        _agentId = options.GetAdditionalQueryOptionString("_agentId");
                    if (options.GetAdditionalQueryOptionString("_statusId") != null)
                        _statusId = options.GetAdditionalQueryOptionString("_statusId");
                    if (options.GetAdditionalQueryOptionString("_fromDate") != null)
                        _fromDate = options.GetAdditionalQueryOptionString("_fromDate");
                    if (options.GetAdditionalQueryOptionString("_toDate") != null)
                        _toDate = options.GetAdditionalQueryOptionString("_toDate");

                    string query = options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "',";
                    query += _agentId + "," +_statusId + ",'" + _fromDate + "','" + _toDate + "'";
                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tAgentCashRequests_SellAll_Approval](" + query + ")";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    if (sortColumn == " asc") sortColumn = "CRID asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tAgentCashRequests> loc = new List<BOL.Portal.tAgentCashRequests>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tAgentCashRequests>();
                    return new QueryResult<BOL.Portal.tAgentCashRequests>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Agent Grid ======================================

            #region ============== AgentCashRequest Grid ======================================
            MVCGridDefinitionTable.Add("CashLedgerGrid", new MVCGridBuilder<BOL.Portal.tAgentCashRequests>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "CreatedDate", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search", "_agentId",  "_fromDate", "_toDate")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("SLNO").WithHeaderText(BOL.Resources.Labels_Portal.SLNO)
                       .WithValueExpression(p => p.SLNO.ToString()).WithIsSearchable(true);
                    cols.Add("CreatedDate").WithHeaderText(BOL.Resources.Labels_Portal.Date)
                       .WithValueExpression(p => p.CreatedDate.ToString()).WithIsSearchable(true);
                    cols.Add("AgentName").WithHeaderText(BOL.Resources.Labels_Portal.Agent)
                       .WithValueExpression(p => p.AgentName.ToString()).WithIsSearchable(true);
                    cols.Add("RequestType").WithHeaderText(BOL.Resources.Labels_Portal.RequestType)
                       .WithValueExpression(p => p.RequestTypeText.ToString()).WithIsSearchable(true);
                    cols.Add("Bank").WithHeaderText(BOL.Resources.Labels_Portal.Bank)
                       .WithValueExpression(p => p.BankName.ToString()).WithIsSearchable(true);
                    cols.Add("CashTowardsText").WithHeaderText(BOL.Resources.Labels_Portal.CreditTowards)
                        .WithValueExpression(p => p.CreditTowardsText.ToString()).WithIsSearchable(true);
                    cols.Add("Debit").WithHeaderText(BOL.Resources.Labels_Finance.Debit)
                       .WithValueExpression(p => p.Debit.ToString()).WithIsSearchable(true);
                    cols.Add("Credit").WithHeaderText(BOL.Resources.Labels_Finance.Credit)
                        .WithValueExpression(p => p.Credit.ToString()).WithIsSearchable(true);
                    cols.Add("Balance").WithHeaderText(BOL.Resources.Labels_Finance.Balance)
                        .WithValueExpression(p => p.Balance.ToString()).WithIsSearchable(true);
                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tAgentCashRequests>();
                    var options = context.QueryOptions;
                    string _agentId = options.GetPageParameterString("AgentId");
                    if (_agentId == null) _agentId = "0";
                    string _fromDate = "";
                    string _toDate = "";
                    if (options.GetAdditionalQueryOptionString("_agentId") != null)
                        _agentId = options.GetAdditionalQueryOptionString("_agentId");
                    if (options.GetAdditionalQueryOptionString("_fromDate") != null)
                        _fromDate = options.GetAdditionalQueryOptionString("_fromDate");
                    if (options.GetAdditionalQueryOptionString("_toDate") != null)
                        _toDate = options.GetAdditionalQueryOptionString("_toDate");

                    string query = options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language")+"'," ;
                    query += _agentId + ",'" + _fromDate + "','" + _toDate + "'";
                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_Report_Cash_Ledger](" + query + ")";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    if (sortColumn == " asc") sortColumn = "CRID asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);
                    DataTable oDt = oDs.Tables[0];
                    decimal balance = 0;
                    foreach (DataRow oDr in oDt.Rows)
                    {
                        balance = balance + Convert.ToDecimal(oDr["Debit"]) - Convert.ToDecimal(oDr["Credit"]);
                        oDr["Balance"] = balance.ToString();
                    }

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tAgentCashRequests> loc = new List<BOL.Portal.tAgentCashRequests>();
                    result.Items = oDt.ToList<BOL.Portal.tAgentCashRequests>();
                    return new QueryResult<BOL.Portal.tAgentCashRequests>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Agent Grid ======================================

            #region ============== RoomType Grid ======================================
            MVCGridDefinitionTable.Add("RoomTypeGrid", new MVCGridBuilder<BOL.Portal.tRoomTypes>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "RoomType", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("RoomType").WithHeaderText(BOL.Resources.Labels_Umrah.RoomType)
                        .WithValueExpression(p => p.RoomType.ToString()).WithIsSearchable(true);
                    cols.Add("NoOfBeds").WithHeaderText(BOL.Resources.Labels_Umrah.NoOfBeds)
                        .WithValueExpression(p => p.NoOfBeds.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_Umrah.Description)
                        .WithValueExpression(p => p.Description.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.RoomTypeId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "RoomType", new { id = p.RoomTypeId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddRoomType\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tRoomTypes','{Model.RoomTypeId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tRoomTypes>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tRoomTypes_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tRoomTypes> loc = new List<BOL.Portal.tRoomTypes>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tRoomTypes>();
                    return new QueryResult<BOL.Portal.tRoomTypes>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End RoomType Grid ======================================

            #region ============== RoomAmenity Grid ======================================
            MVCGridDefinitionTable.Add("RoomAmenityGrid", new MVCGridBuilder<BOL.Portal.tRoomAmenitys>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "RoomAmenity", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("RoomAmenity").WithHeaderText(BOL.Resources.Labels_Portal.RoomAmenity)
                        .WithValueExpression(p => p.RoomAmenity.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_Portal.Description)
                        .WithValueExpression(p => p.Description.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.RoomAmenityId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "RoomAmenity", new { id = p.RoomAmenityId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddRoomAmenity\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tRoomAmenitys','{Model.RoomAmenityId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tRoomAmenitys>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tRoomAmenitys_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tRoomAmenitys> loc = new List<BOL.Portal.tRoomAmenitys>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tRoomAmenitys>();
                    return new QueryResult<BOL.Portal.tRoomAmenitys>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End RoomAmenity Grid ======================================

            #region ============== HotelType Grid ======================================
            MVCGridDefinitionTable.Add("HotelTypeGrid", new MVCGridBuilder<BOL.Portal.tHotelTypes>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "HotelType", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("HotelType").WithHeaderText(BOL.Resources.Labels_Portal.HotelType)
                        .WithValueExpression(p => p.HotelType.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_Portal.Description)
                        .WithValueExpression(p => p.Description.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.HotelTypeId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "HotelType", new { id = p.HotelTypeId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddHotelType\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tHotelTypes','{Model.HotelTypeId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tHotelTypes>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tHotelTypes_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tHotelTypes> loc = new List<BOL.Portal.tHotelTypes>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tHotelTypes>();
                    return new QueryResult<BOL.Portal.tHotelTypes>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End HotelType Grid ======================================

            #region ============== HotelSeason Grid ======================================
            MVCGridDefinitionTable.Add("HotelSeasonGrid", new MVCGridBuilder<BOL.Portal.tHotelSeasons>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "HotelSeason", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("HotelSeason").WithHeaderText(BOL.Resources.Labels_Portal.HotelSeason)
                        .WithValueExpression(p => p.HotelSeason.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_Portal.Description)
                        .WithValueExpression(p => p.Description.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.HotelSeasonId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "HotelSeason", new { id = p.HotelSeasonId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddHotelSeason\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tHotelSeasons','{Model.HotelSeasonId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tHotelSeasons>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tHotelSeasons_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tHotelSeasons> loc = new List<BOL.Portal.tHotelSeasons>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tHotelSeasons>();
                    return new QueryResult<BOL.Portal.tHotelSeasons>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End HotelSeason Grid ======================================

            #region ============== HotelAmenity Grid ======================================
            MVCGridDefinitionTable.Add("HotelAmenityGrid", new MVCGridBuilder<BOL.Portal.tHotelAmenitys>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "HotelAmenity", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("HotelAmenity").WithHeaderText(BOL.Resources.Labels_Portal.HotelAmenity)
                        .WithValueExpression(p => p.HotelAmenity.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_Portal.Description)
                        .WithValueExpression(p => p.Description.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.HotelAmenityId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "HotelAmenity", new { id = p.HotelAmenityId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddHotelAmenity\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tHotelAmenitys','{Model.HotelAmenityId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tHotelAmenitys>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tHotelAmenitys_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tHotelAmenitys> loc = new List<BOL.Portal.tHotelAmenitys>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tHotelAmenitys>();
                    return new QueryResult<BOL.Portal.tHotelAmenitys>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End HotelAmenity Grid ======================================

            #region ============== Hotel Grid ======================================
            MVCGridDefinitionTable.Add("HotelGrid", new MVCGridBuilder<BOL.Portal.tHotels>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "HotelName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("HotelName").WithHeaderText(BOL.Resources.Labels_Portal.HotelName)
                        .WithValueExpression(p => p.HotelName.ToString()).WithIsSearchable(true);
                    cols.Add("Country").WithHeaderText(BOL.Resources.Labels_Portal.Country)
                        .WithValueExpression(p => p.CountryName.ToString()).WithIsSearchable(true);
                    cols.Add("City").WithHeaderText(BOL.Resources.Labels_Portal.City)
                        .WithValueExpression(p => p.CityName.ToString()).WithIsSearchable(true);
                    cols.Add("CheckInTime").WithHeaderText(BOL.Resources.Labels_Portal.CheckInTime)
                        .WithValueExpression(p => p.CheckInTime.ToString()).WithIsSearchable(true);
                    cols.Add("CheckOutTime").WithHeaderText(BOL.Resources.Labels_Portal.CheckOutTime)
                       .WithValueExpression(p => p.CheckOutTime.ToString()).WithIsSearchable(true);
                    cols.Add("StarRating").WithHeaderText(BOL.Resources.Labels_Portal.StarRating)
                      .WithValueExpression(p => p.StarRating.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.HotelId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "Hotel", new { id = p.HotelId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddHotel\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tHotels','{Model.HotelId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tHotels>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tHotels_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tHotels> loc = new List<BOL.Portal.tHotels>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tHotels>();
                    return new QueryResult<BOL.Portal.tHotels>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End Hotel Grid ======================================

            #region ============== RoomAvailabilityType Grid ======================================
            MVCGridDefinitionTable.Add("RoomAvailabilityTypeGrid", new MVCGridBuilder<BOL.Portal.tRoomAvailabilityTypes>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "RoomAvailabilityType", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("RoomAvailabilityType").WithHeaderText(BOL.Resources.Labels_Portal.RoomAvailabilityType)
                        .WithValueExpression(p => p.RoomAvailabilityType.ToString()).WithIsSearchable(true);
                    cols.Add("Description").WithHeaderText(BOL.Resources.Labels_Portal.Description)
                        .WithValueExpression(p => p.Description.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.RoomAvailabilityTypeId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "RoomAvailabilityType", new { id = p.RoomAvailabilityTypeId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddRoomAvailabilityType\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tRoomAvailabilityTypes','{Model.RoomAvailabilityTypeId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tRoomAvailabilityTypes>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tRoomAvailabilityTypes_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tRoomAvailabilityTypes> loc = new List<BOL.Portal.tRoomAvailabilityTypes>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tRoomAvailabilityTypes>();
                    return new QueryResult<BOL.Portal.tRoomAvailabilityTypes>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End RoomAvailabilityType Grid ======================================

            #region ============== HotelRoom Grid ======================================
            MVCGridDefinitionTable.Add("HotelRoomGrid", new MVCGridBuilder<BOL.Portal.tHotelRooms>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "HotelName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("HotelName").WithHeaderText(BOL.Resources.Labels_Portal.HotelName)
                        .WithValueExpression(p => p.HotelName.ToString()).WithIsSearchable(true);
                    cols.Add("RoomType").WithHeaderText(BOL.Resources.Labels_Portal.RoomType)
                        .WithValueExpression(p => p.RoomType.ToString()).WithIsSearchable(true);
                    cols.Add("FromDate").WithHeaderText(BOL.Resources.Labels_Portal.FromDate)
                        .WithValueExpression(p => p.FromDate.ToString()).WithIsSearchable(true);
                    cols.Add("ToDate").WithHeaderText(BOL.Resources.Labels_Portal.ToDate)
                        .WithValueExpression(p => p.ToDate.ToString()).WithIsSearchable(true);
                    cols.Add("NoOfRooms").WithHeaderText(BOL.Resources.Labels_Portal.NoOfRooms)
                        .WithValueExpression(p => p.NoOfRooms.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.HotelRoomId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "HotelRoom", new { id = p.HotelRoomId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddHotelRoom\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tHotelRooms','{Model.HotelRoomId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tHotelRooms>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tHotelRooms_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tHotelRooms> loc = new List<BOL.Portal.tHotelRooms>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tHotelRooms>();
                    return new QueryResult<BOL.Portal.tHotelRooms>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End HotelRoom Grid ======================================

            #region ============== RoomMarkUp Grid ======================================
            MVCGridDefinitionTable.Add("RoomMarkUpGrid", new MVCGridBuilder<BOL.Portal.tRoomMarkUps>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "HotelName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("HotelName").WithHeaderText(BOL.Resources.Labels_Portal.HotelName)
                        .WithValueExpression(p => p.HotelName.ToString()).WithIsSearchable(true);
                    cols.Add("RoomType").WithHeaderText(BOL.Resources.Labels_Portal.RoomType)
                        .WithValueExpression(p => p.RoomType.ToString()).WithIsSearchable(true);
                    cols.Add("MarkUpType").WithHeaderText(BOL.Resources.Labels_Portal.MarkUpType)
                        .WithValueExpression(p => p.MarkUpType.ToString()).WithIsSearchable(true);
                    cols.Add("RoomPrice").WithHeaderText(BOL.Resources.Labels_Portal.RoomPrice)
                        .WithValueExpression(p => p.RoomPrice.ToString()).WithIsSearchable(true);
                   
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.RoomMarkUpId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "RoomMarkUp", new { id = p.RoomMarkUpId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddRoomMarkUp\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tRoomMarkUps','{Model.RoomMarkUpId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tRoomMarkUps>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tRoomMarkUps_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tRoomMarkUps> loc = new List<BOL.Portal.tRoomMarkUps>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tRoomMarkUps>();
                    return new QueryResult<BOL.Portal.tRoomMarkUps>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End RoomMarkUp Grid ======================================

            #region ============== HotelReview Grid ======================================
            MVCGridDefinitionTable.Add("HotelReviewGrid", new MVCGridBuilder<BOL.Portal.tHotelReviews>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "HotelName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("HotelName").WithHeaderText(BOL.Resources.Labels_Portal.HotelName)
                        .WithValueExpression(p => p.HotelName.ToString()).WithIsSearchable(true);
                    cols.Add("UserName").WithHeaderText(BOL.Resources.Labels_Portal.UserName)
                        .WithValueExpression(p => p.UserName.ToString()).WithIsSearchable(true);
                    cols.Add("PostedDate").WithHeaderText(BOL.Resources.Labels_Portal.PostedDate)
                        .WithValueExpression(p => p.PostedDate.ToString()).WithIsSearchable(true);
                    cols.Add("ReviewTitle").WithHeaderText(BOL.Resources.Labels_Portal.ReviewTitle)
                        .WithValueExpression(p => p.ReviewTitle.ToString()).WithIsSearchable(true);
                    cols.Add("ReviewRating").WithHeaderText(BOL.Resources.Labels_Portal.ReviewRating)
                        .WithValueExpression(p => p.ReviewRating.ToString()).WithIsSearchable(true);
                    cols.Add("ReviewPosition").WithHeaderText(BOL.Resources.Labels_Portal.ReviewPosition)
                        .WithValueExpression(p => p.ReviewPosition.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.HotelReviewId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "HotelReview", new { id = p.HotelReviewId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddHotelReview\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tHotelReviews','{Model.HotelReviewId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tHotelReviews>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tHotelReviews_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tHotelReviews> loc = new List<BOL.Portal.tHotelReviews>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tHotelReviews>();
                    return new QueryResult<BOL.Portal.tHotelReviews>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End HotelReview Grid ======================================

            #region ============== HotelRate Grid ======================================
            MVCGridDefinitionTable.Add("HotelRateGrid", new MVCGridBuilder<BOL.Portal.tHotelRates>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "HotelName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("HotelName").WithHeaderText(BOL.Resources.Labels_Portal.HotelName)
                        .WithValueExpression(p => p.HotelName.ToString()).WithIsSearchable(true);
                    cols.Add("HotelSeason").WithHeaderText(BOL.Resources.Labels_Portal.HotelSeason)
                        .WithValueExpression(p => p.HotelSeason.ToString()).WithIsSearchable(true);
                    cols.Add("RoomType").WithHeaderText(BOL.Resources.Labels_Portal.RoomType)
                        .WithValueExpression(p => p.RoomType.ToString()).WithIsSearchable(true);
                    cols.Add("FromDate").WithHeaderText(BOL.Resources.Labels_Portal.FromDate)
                        .WithValueExpression(p => p.FromDate.ToString()).WithIsSearchable(true);
                    cols.Add("ToDate").WithHeaderText(BOL.Resources.Labels_Portal.ToDate)
                        .WithValueExpression(p => p.ToDate.ToString()).WithIsSearchable(true);
                    cols.Add("RoomPrice").WithHeaderText(BOL.Resources.Labels_Portal.RoomPrice)
                        .WithValueExpression(p => p.RoomPrice.ToString()).WithIsSearchable(true);
                    cols.Add("Active").WithHtmlEncoding(false).WithHeaderText(BOL.Resources.Labels.IsActive)
                       .WithSorting(false)
                       .WithColumnWidth("80px").WithTextAlignment("center")
                       .WithValueExpression((p, c) => p.IsActive ? "checked" : "")
                       .WithValueTemplate("<input type='checkbox' class='minimal chkActive' {Value} dataId='{Model.HotelRateId}'/>");
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "HotelRate", new { id = p.HotelRateId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddHotelRate\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tHotelRates','{Model.HotelRateId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tHotelRates>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tHotelRates_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tHotelRates> loc = new List<BOL.Portal.tHotelRates>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tHotelRates>();
                    return new QueryResult<BOL.Portal.tHotelRates>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End HotelRate Grid ======================================

            #region ============== RoomDetail Grid ======================================
            MVCGridDefinitionTable.Add("RoomDetailGrid", new MVCGridBuilder<BOL.Portal.tRoomDetails>(colDefauls)
                .WithAuthorizationType(AuthorizationType.AllowAnonymous)
                .WithSorting(sorting: true, defaultSortColumn: "HotelName", defaultSortDirection: SortDirection.Asc)
                .WithPaging(paging: true, itemsPerPage: 10, allowChangePageSize: true, maxItemsPerPage: 100)
                .WithAdditionalQueryOptionNames("search")
                .WithPageParameterNames("CompanyId")
                .WithPageParameterNames("Language")
                .WithPageParameterNames("Permissions")
                .AddColumns(cols =>
                {
                    cols.Add("HotelName").WithHeaderText(BOL.Resources.Labels_Portal.HotelName)
                        .WithValueExpression(p => p.HotelName.ToString()).WithIsSearchable(true);
                    cols.Add("RoomType").WithHeaderText(BOL.Resources.Labels_Portal.RoomType)
                        .WithValueExpression(p => p.RoomType.ToString()).WithIsSearchable(true);
                    cols.Add("RoomPrice").WithHeaderText(BOL.Resources.Labels_Portal.RoomPrice)
                        .WithValueExpression(p => p.RoomPrice.ToString()).WithIsSearchable(true);
                    cols.Add("RoomTax").WithHeaderText(BOL.Resources.Labels_Portal.RoomTax)
                        .WithValueExpression(p => p.RoomTax.ToString()).WithIsSearchable(true);
                    cols.Add("SmokingPreference").WithHeaderText(BOL.Resources.Labels_Portal.SmokingPreference)
                        .WithValueExpression(p => p.SmokingPreferenceText.ToString()).WithIsSearchable(true);
                    cols.Add("Edit").WithHtmlEncoding(false)
                        .WithSorting(false)
                        .WithHeaderText(" ").WithColumnWidth("80px").WithTextAlignment("center")
                        .WithValueExpression((p, c) => c.UrlHelper.Action("Edit", "RoomDetail", new { id = p.RoomDetailId }))
                        .WithValueTemplate("<a href='{Value}' class='btn btn-primary btn-xs' role='button'data-ajax=\"true\" data-ajax-begin=\"OnBegin\" data-ajax-complete=\"OnComplete\" data-ajax-failure=\"OnFailure\" data-ajax-method=\"POST\" data-ajax-mode=\"replace\" data-ajax-success=\"OnSuccessEdit\" data-ajax-update=\"#divAddRoomDetail\"><i class=\"glyphicon glyphicon-edit\"></i> <span>" + Resources.Common.Edit + "</span></a>");
                    cols.Add("Log").WithHtmlEncoding(false)
                       .WithSorting(false)
                       .WithHeaderText(" ").WithColumnWidth("30px").WithTextAlignment("center")
                       .WithValueTemplate("<a class='btn btn-primary btn-xs' onclick=fnOpenAuditLog('tRoomDetails','{Model.RoomDetailId}',1)><i class=\"fa fa-table\"></i> <span></span></a>");

                })
                .WithNoResultsMessage("<span style='color:red'>" + Resources.Common.NoResults + "</span>")
                .WithClientSideLoadingMessageFunctionName("OnBegin")
                .WithClientSideLoadingCompleteFunctionName("OnCompleteGridLoading")
                .WithPreloadData(true).WithAdditionalSetting("RenderLoadingDiv", false)
                //.WithAdditionalSetting(MVCGrid.Rendering.BootstrapRenderingEngine.SettingNameTableClass, "notreal") 
                .WithRetrieveDataMethod((context) =>
                {
                    var result = new QueryResult<BOL.Portal.tRoomDetails>();
                    var options = context.QueryOptions;

                    string permissions = options.GetPageParameterString("Permissions");
                    var arrPermissions = permissions.ToCharArray();
                    if (arrPermissions.Length >= 7 && arrPermissions[6] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 1].Visible = false;
                    }

                    if (arrPermissions.Length >= 5 && arrPermissions[4] == '0')
                    {
                        options.ColumnVisibility[options.ColumnVisibility.Count - 3].Visible = false;
                    }

                    GridParram gridParram = new GridParram();
                    gridParram.FunctionDetails = "[Portal].[Fn_tRoomDetails_SellAll](" + options.GetPageParameterString("CompanyId") + ",'" + options.GetPageParameterString("Language") + "')";
                    gridParram.StartIndex = options.GetLimitOffset().Value;
                    gridParram.EndIndex = (options.GetLimitOffset().Value + options.GetLimitRowcount().Value);
                    string sortColumn = options.GetSortColumnData<string>();
                    if (options.SortDirection.ToString().ToLower() == "dsc") sortColumn += " desc";
                    else sortColumn += " asc";
                    gridParram.OrderByColumn = sortColumn;
                    gridParram.WhereColumn = context.GetSearchQuery();
                    gridParram.SearchValue = options.GetAdditionalQueryOptionString("search");
                    gridParram.Flag = 1;

                    DataSet oDs = new BLL.Admin.Account().GetDataForGrid(gridParram);

                    gridParram.Flag = 2;
                    int totalRows = Convert.ToInt32(new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0].Rows[0][0].ToString());

                    List<BOL.Portal.tRoomDetails> loc = new List<BOL.Portal.tRoomDetails>();
                    result.Items = oDs.Tables[0].ToList<BOL.Portal.tRoomDetails>();
                    return new QueryResult<BOL.Portal.tRoomDetails>()
                    {
                        Items = result.Items,
                        TotalRecords = totalRows
                    };
                })
            );
            #endregion //============== End RoomDetail Grid ======================================


        }

    }
}