(function ($) {

    $.chart = {};
    $("#errGroupName").hide();
    $("#errLedgerName").hide();
    $('[data-showTooltip="yes"]').tooltip();
    $("#divGroupDetails").dialog({
        autoOpen: false,
        closeOnEscape: true,
        resizable: false,
        width: "600px",
        title: "Add Group",
        modal: true,
        open: function (event, ui) {
            //hide close button.
            $(this).parent().children().children('.ui-dialog-titlebar-close').hide();
        }
    });

    $("#divLedgerDetails").dialog({
        autoOpen: false,
        closeOnEscape: true,
        resizable: false,
        width: "600px",
        title: labelAddGroupLedger,
        modal: true,
        open: function (event, ui) {
            //hide close button.
            $(this).parent().children().children('.ui-dialog-titlebar-close').hide();
        }
    });

    $("#cmbChartType").on("change", function () {
        if ($(this).val() == "1") {
            $("#divChartType").show();
            $(".chartGroup").show();
            $(".chartAccount").hide();
        }
        else {
            $(".chartGroup").hide();
            $(".chartAccount").show();
        }
    });

    $.chart.AddGroupOrLedger = function (e) {
        var obj = $(this);
        var companyChartLevel = parseFloat($("#hidCompanyChartLevel").val());
        var currentLevel = 0
        try { currentLevel = parseFloat($(".treegrid-" + obj.attr("dataId")).treegrid('getDepth')) + 1; }
        catch (e) { }
        $("#txtGroupName").val("");
        $("#txtLedgerName").val("");
        $("#txtLedgerAlias").val("");
        $("#hidLedgerId").val("0");
        $("#hidChartId").val("0");
        $("#chkManualCode").iCheck('uncheck');
        $("#txtLedgerCode").attr("disabled", "disabled");
        $("#txtLedgerCode").val("");
        if (currentLevel < (companyChartLevel - 2)) {
            $("#hidChartId").val("0");
            $("#hidParentId").val(obj.attr("dataId"));
            $("#hidRootId").val(obj.attr("rootId"));

            $("#cmbChartType").val("1").trigger("change");
            $("#divChartType").show();
            $(".chartGroup").show();
            $(".chartAccount").hide();
            $("#divLedgerDetails").dialog("open");
        }
        else {
            $("#hidLedgerId").val("0");
            $("#hidParentId").val(obj.attr("dataId"));
            $("#hidRootId").val(obj.attr("rootId"));
            $("#chkDebit").attr("checked", "checked");

            $("#cmbChartType").val("2").trigger("change");
            $("#divChartType").hide();
            $(".chartGroup").hide();
            $(".chartAccount").show();
            $("#divLedgerDetails").dialog("open");
            //alert("Add Ledger Under Construction");
        }
    }

    $.chart.EditGroupOrLedger = function (e) {
        var obj = $(this);
        var companyChartLevel = parseFloat($("#hidCompanyChartLevel").val());
        var currentLevel = 0
        try { currentLevel = parseFloat($(".treegrid-" + obj.attr("dataId")).treegrid('getDepth')) + 1; }
        catch (e) { }
        //alert(obj.attr("dataId"));
        if (currentLevel < (companyChartLevel - 1) && $(this).attr("chartOrLedger") == "chart") {

            $("#hidChartId").val(obj.attr("dataId"));
            $("#hidParentId").val(obj.attr("parentId"));
            $("#hidRootId").val(obj.attr("rootId"));
            var chartsId = obj.attr("dataId");
            $.each(charts, function (index, data) {
                if (data.Id == chartsId) {
                    $("#txtGroupName").val(data.Name);
                }
            });

            $("#cmbChartType").val("1").trigger("change");
            $("#divChartType").hide();
            $(".chartGroup").show();
            $(".chartAccount").hide();
            $("#divLedgerDetails").dialog("open");
        }
        else {
            $("#hidRootId").val(obj.attr("rootId"));
            $("#hidParentId").val(obj.attr("parentId"));
            var ledgerId = parseFloat(obj.attr("dataId")) - parseFloat(contantNumber);
            $("#hidLedgerId").val(ledgerId);
            $.each(ledgers, function (index, data) {
                if (data.Id == ledgerId) {
                    $("#txtLedgerName").val(data.Name);
                    $("#txtLedgerAlias").val(data.AliasName);
                    $("#txtLedgerCode").val(data.Code);
                    if (data.IsCostCenter.toLowerCase() == "true") {
                        $("#chkManualCode").iCheck('check');
                        $("#txtLedgerCode").removeAttr("disabled");
                    }
                    else {
                        $("#chkManualCode").iCheck('uncheck');
                        $("#txtLedgerCode").attr("disabled", "disabled");
                    }
                }
            });
            $("#cmbChartType").val("2").trigger("change");
            $("#divChartType").hide();
            $(".chartGroup").hide();
            $(".chartAccount").show();
            $("#divLedgerDetails").dialog("open");
        }
    }

    $.chart.DeleteGroupOrLedger = function (e) {
        var obj = $(this);
        var obj = $(this);
        $("#hidRootId").val(obj.attr("rootId"));
        var companyChartLevel = parseFloat($("#hidCompanyChartLevel").val());
        var currentLevel = 0
        try { currentLevel = parseFloat($(".treegrid-" + obj.attr("dataId")).treegrid('getDepth')) + 1; }
        catch (e) { }
        if (currentLevel < (companyChartLevel - 1) && $(this).attr("chartOrLedger") == "chart") {
            var url = "/Chart/DeleteGroup";
            var query = { 'id': obj.attr("dataId") };
            $.common.ajax("post", url, query, function (result) {
                var queryResult = $.parseJSON(result);
                if (queryResult.ErrorNo == 0) {
                    //$("#tableChart-" + obj.attr("rootId")).treetable("removeNode", obj.attr("dataId"));
                    $('[data-tt-id="' + obj.attr("dataId") + '"]').remove();
                }
                else {
                    $.common.alert(alertMessage, queryResult.ErrorDesc);
                }
            }, true);
        }
        else {
            var url = "/Chart/DeleteLedger";
            var query = { 'id': obj.attr("dataId") };
            $.common.ajax("post", url, query, function (result) {
                var queryResult = $.parseJSON(result);
                if (queryResult.ErrorNo == 0) {
                    $('[data-tt-id="' + obj.attr("dataId") + '"]').remove();
                }
                else {
                    $.common.alert(alertMessage, queryResult.ErrorDesc);
                }
            }, true);
        }
    }

    $("#btnCancelChart").on("click", function (e) {
        $("#divGroupDetails").dialog("close");
    });

    function saveGroup(companyId, parentId, chartId, sChartName) {
        var url = "/Chart/SaveGroup";
        var query = { 'companyId': companyId, 'parentId': parentId, 'chartId': chartId, 'sChartName': sChartName };
        $.common.ajax("post", url, query, function (result) {
            var queryResult = $.parseJSON(result);
            if (queryResult.ErrorNo == 0) {
                if (chartId == 0) {
                    addNewNodetoTree(parentId, queryResult.RecordId, sChartName + ' - ' + queryResult.OtherData, 'chart');
                    charts.push({ Id: queryResult.RecordId, Code: queryResult.OtherData, Name: sChartName });
                }
                else {
                    $.each(charts, function (index, data) {
                        if (data.Id == chartId) {
                            data.Name = sChartName
                        }
                    });
                    
                    $('[data-tt-id="' + chartId + '"] td:eq(0)').contents().filter(function () {
                        return this.nodeType === Node.TEXT_NODE;
                    }).remove();

                    $('[data-tt-id="' + chartId + '"] td:eq(0)').append(sChartName + ' - ' + queryResult.OtherData);
                }
            }
            else {
                $.common.alert(alertMessage, queryResult.ErrorDesc);
            }
        }, true);
    }

    function addNewNodetoTree(parentId, nodeId, nodeName, chartOrLedger) {
        var sNodeButtonTemplate = '';
        var rootId = $("#hidRootId").val();
        if (chartOrLedger == "chart") {
            sNodeButtonTemplate = '<button dataId="' + nodeId + '" rootId="' + rootId + '" type="button" class="btn btn-primary btn-xs btnAdd"> <span class="glyphicon glyphicon-plus"></span> <span>' + labelAdd + '</span> </button> <button chartOrLedger="' + chartOrLedger + '" parentId="' + parentId + '" dataId="' + nodeId + '"  rootId="' + rootId + '" type="button" class="btn btn-primary btn-xs btnEdit"> <span class="glyphicon glyphicon-edit"></span> <span>' + labelEdit + '</span> </button> <button chartOrLedger="' + chartOrLedger + '" dataId="' + nodeId + '"  rootId="' + rootId + '" type="button" class="btn btn-primary btn-xs btnDelete"> <span class="glyphicon glyphicon-trash"></span> <span>' + labelDelete + '</span> </button>';
        }
        else {
            sNodeButtonTemplate = '<button chartOrLedger="' + chartOrLedger + '" parentId="' + parentId + '" dataId="' + nodeId + '"  rootId="' + rootId + '" type="button" class="btn btn-primary btn-xs btnEdit"> <span class="glyphicon glyphicon-edit"></span> <span>' + labelEdit + '</span> </button> <button chartOrLedger="' + chartOrLedger + '" dataId="' + nodeId + '"  rootId="' + rootId + '" type="button" class="btn btn-primary btn-xs btnDelete"> <span class="glyphicon glyphicon-trash"></span> <span>' + labelDelete + '</span> </button>';
        }
        var sNodeTemplate = "";
        if ($('[data-tt-id="' + parentId +'"').length == 0) {
            if (chartOrLedger == "chart") {
                sNodeTemplate = '<tr data-tt-id="' + nodeId + '" data-tt-parent-id="' + parentId + '" style="background-color:#f0f0f0"><td>' + nodeName + '</td><td>' + sNodeButtonTemplate + '</td></tr>';
            }
            else {
                sNodeTemplate = '<tr data-tt-id="' + nodeId + '" data-tt-parent-id="' + parentId + '" style="background-color:#cbd2d6"><td>' + nodeName + '</td><td>' + sNodeButtonTemplate + '</td></tr>';
            }
            $("#trTemplate-" + parentId).before(sNodeTemplate);
            $("#tableChart-" + rootId).treetable("loadBranch", null, $('[data-tt-id="' + nodeId + '"]'));
            
        }
        else {
            if (chartOrLedger == "chart") {
                sNodeTemplate = '<tr data-tt-id="' + nodeId + '" data-tt-parent-id="' + parentId + '" style="display: table-row;background-color:#f0f0f0"><td>' + nodeName + '</td><td>' + sNodeButtonTemplate + '</td></tr>';
            }
            else {
                sNodeTemplate = '<tr data-tt-id="' + nodeId + '" data-tt-parent-id="' + parentId + '" style="display: table-row;background-color:#cbd2d6"><td>' + nodeName + '</td><td>' + sNodeButtonTemplate + '</td></tr>';
            }

            $('[data-tt-id="' + parentId + '"]').after(sNodeTemplate);
            //$("#trTemplate-" + parentId).before(sNodeTemplate);
            var node = $("#tableChart-" + rootId).treetable("node", parentId);
            $("#tableChart-" + rootId).treetable("loadBranch", node, $('[data-tt-id="' + nodeId + '"]'));
            
        }


        $(".btnAdd").unbind("click", $.chart.AddGroupOrLedger);
        $(".btnAdd").bind("click", $.chart.AddGroupOrLedger);

        $(".btnEdit").unbind("click", $.chart.EditGroupOrLedger);
        $(".btnEdit").bind("click", $.chart.EditGroupOrLedger);

        $(".btnDelete").unbind("click", $.chart.DeleteGroupOrLedger);
        $(".btnDelete").bind("click", $.chart.DeleteGroupOrLedger);
    }

    $('.nav-tabs a[href="#divLiabilities"]').on("click", function () {
        if ($.trim($("#divLiabilities").html()) != "") return;
        var url = "/Chart/ChartTree";
        var query = { 'type': '2' };
        $.common.ajax("post", url, query, function (result) {
            $("#divLiabilities").html(result);
        }, true);
    });

    $('.nav-tabs a[href="#divEquity"]').on("click", function () {
        if ($.trim($("#divEquity").html()) != "") return;
        var url = "/Chart/ChartTree";
        var query = { 'type': '3' };
        $.common.ajax("post", url, query, function (result) {
            $("#divEquity").html(result);
        }, true);
    });

    $('.nav-tabs a[href="#divIncome"]').on("click", function () {
        if ($.trim($("#divIncome").html()) != "") return;
        var url = "/Chart/ChartTree";
        var query = { 'type': '4' };
        $.common.ajax("post", url, query, function (result) {
            $("#divIncome").html(result);
        }, true);
    });

    $('.nav-tabs a[href="#divExpenses"]').on("click", function () {
        if ($.trim($("#divExpenses").html()) != "") return;
        var url = "/Chart/ChartTree";
        var query = { 'type': '5' };
        $.common.ajax("post", url, query, function (result) {
            $("#divExpenses").html(result);
        }, true);
    });

    $('.nav-tabs a[href="#divAll"]').on("click", function () {
        if ($.trim($("#divAll").html()) != "") return;
        var url = "/Chart/ChartAll";
        var query = { 'type': '4' };
        $.common.ajax("post", url, query, function (result) {
            $("#divAll").html(result);
        }, true);
    });

    $("#btnSaveLedger").unbind().click(function () {
        if ($("#cmbChartType").val() == "1") {
            if ($.trim($("#txtGroupName").val()) == "") {
                $("#errGroupName").show();
                return;
            }
            saveGroup($("#hidCompanyId").val(), $("#hidParentId").val(), $("#hidChartId").val(), $("#txtGroupName").val())
            $("#divLedgerDetails").dialog("close");
        }
        else {
            if ($.trim($("#txtLedgerName").val()) == "") {
                $("#errLedgerName").show();
                return;
            }
            var isManualCode = 0;
            if ($("#chkManualCode").is(":checked")) isManualCode = 1;
            saveLedger($("#hidParentId").val(), $("#hidLedgerId").val(), $("#txtLedgerName").val(), $("#txtLedgerAlias").val(), isManualCode, $("#txtLedgerCode").val())
            $("#divLedgerDetails").dialog("close");
        }
    });

    $("#btnCancelLedger").on("click", function (e) {
        $("#divLedgerDetails").dialog("close");
    });

    $('input[type="checkbox"].minimal, input[type="radio"].minimal').iCheck({
        checkboxClass: 'icheckbox_minimal-blue',
        radioClass: 'iradio_minimal-blue'

    });

    $("#chkManualCode").on("ifChecked", function () {
        $("#txtLedgerCode").removeAttr("disabled");
    }).on("ifUnchecked", function () {
        $("#txtLedgerCode").attr("disabled", "disabled");
    });

    function saveLedger(parentId, LedgerId, sLedgerName, sLedgerAlias, isCostCenter, ledgerCode) {
        var url = "/Chart/SaveLedger";
        var query = { 'parentId': parentId, 'LedgerId': LedgerId, 'sLedgerName': sLedgerName, 'sLedgerAlias': sLedgerAlias, 'isCostCenter': isCostCenter, 'ledgerCode': ledgerCode };
        $.common.ajax("post", url, query, function (result) {
            var queryResult = $.parseJSON(result);
            if (queryResult.ErrorNo == 0) {
                if (LedgerId == 0) {
                    addNewNodetoTree(parentId, queryResult.RecordId, sLedgerName + ' - ' + queryResult.OtherData, 'ledger');
                    ledgers.push({ Id: queryResult.RecordId, Code: '', Name: sLedgerName, ParentId: parentId, AliasName: sLedgerAlias });
                }
                else {
                    var editHtml = "";
                    $.each(ledgers, function (index, data) {
                        if (data.Id == LedgerId) {
                            data.Name = sLedgerName
                            data.AliasName = sLedgerAlias
                            if (isCostCenter == "0") data.IsCostCenter = "false";
                            else data.IsCostCenter = "true";
                            data.Code = queryResult.OtherData
                        }
                    });
                    LedgerId = parseFloat(LedgerId) + parseFloat(contantNumber);

                    $('[data-tt-id="' + LedgerId + '"] td:eq(0)').contents().filter(function () {
                        return this.nodeType === Node.TEXT_NODE;
                    }).remove();

                    $('[data-tt-id="' + LedgerId + '"] td:eq(0)').append(sLedgerName + ' - ' + queryResult.OtherData);
                }
            }
            else {
                $.common.alert(alertMessage, queryResult.ErrorDesc);
            }
        }, true);
    }

    $("#txtGroupName").on('keyup', function (e) {
        if ($.trim($(this).val()) != "") {
            $("#errGroupName").hide();
        }
        else {
            $("#errGroupName").show();
        }
    });

    $("#txtLedgerName").on('keyup', function (e) {
        if ($.trim($(this).val()) != "") {
            $("#errLedgerName").hide();
        }
        else {
            $("#errLedgerName").show();
        }
    });
})($);