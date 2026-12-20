(function ($) {

    $.costcenter = {};
    $("#errGroupName").hide();
    $("#errCostCenterName").hide();
    $('[data-showTooltip="yes"]').tooltip();
    $("#divCostCenterDetails").dialog({
        autoOpen: false,
        closeOnEscape: true,
        resizable: false,
        width: "600px",
        title: labelAddGroupCostCenter,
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

    $.costcenter.AddGroupOrCostCenter = function (e) {
        var obj = $(this);
        var companyChartLevel = 10;//parseFloat($("#hidCompanyChartLevel").val());
        var currentLevel = 0
        try { if ($('[data-tt-id="' + obj.attr("dataId") + '"]').hasClass("branch") || $('[data-tt-id="' + obj.attr("dataId") + '"]').hasClass("leaf")) currentLevel = 1 }
        catch (e) { }
        $("#txtGroupName").val("");
        $("#txtCostCenterName").val("");
        $("#txtCostCenterAlias").val("");
        $.common.Select2_Readonly("cmbChartType", false);
        if (currentLevel == 0) {
            $.common.Select2_Readonly("cmbChartType", true);
        }
        if (currentLevel < (companyChartLevel - 1)) {
            $("#hidChartId").val("0");
            $("#hidParentId").val(obj.attr("dataId"));

            $("#cmbChartType").val("1").trigger("change");
            $("#divChartType").show();
            $(".chartGroup").show();
            $(".chartAccount").hide();
            $("#divCostCenterDetails").dialog("open");
        }
        else {
            $("#hidCostCenterId").val("0");
            $("#hidParentId").val(obj.attr("dataId"));
            $("#chkDebit").attr("checked", "checked");

            $("#cmbChartType").val("2").trigger("change");
            $("#divChartType").hide();
            $(".chartGroup").hide();
            $(".chartAccount").show();
            $("#divCostCenterDetails").dialog("open");
            //alert("Add CostCenter Under Construction");
        }
    }

    $.costcenter.EditGroupOrCostCenter = function (e) {
        var obj = $(this);
        var companyChartLevel = parseFloat($("#hidCompanyChartLevel").val());
        var currentLevel = 0
        try { currentLevel = parseFloat($(".treegrid-" + obj.attr("dataId")).treegrid('getDepth')) + 1; }
        catch (e) { }
        //alert(obj.attr("dataId"));
        if (currentLevel < (companyChartLevel) && $(this).attr("chartOrCostCenter") == "chart") {
            $("#hidChartId").val(obj.attr("dataId"));
            $("#hidParentId").val(obj.attr("parentId"));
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
            $("#divCostCenterDetails").dialog("open");
        }
        else {

            $("#hidParentId").val(obj.attr("parentId"));
            var ledgerId = obj.attr("dataId");//parseFloat(obj.attr("dataId")) - parseFloat(contantNumber);
            $("#hidCostCenterId").val(ledgerId);
            $.each(charts, function (index, data) {
                if (data.Id == ledgerId) {
                    $("#txtCostCenterName").val(data.Name);
                }
            });
            $("#cmbChartType").val("2").trigger("change");
            $("#divChartType").hide();
            $(".chartGroup").hide();
            $(".chartAccount").show();
            $("#divCostCenterDetails").dialog("open");
        }
    }

    $.costcenter.DeleteGroupOrCostCenter = function (e) {
        var obj = $(this);
        var obj = $(this);
        var companyChartLevel = parseFloat($("#hidCompanyChartLevel").val());
        var currentLevel = 0
        try { currentLevel = parseFloat($(".treegrid-" + obj.attr("dataId")).treegrid('getDepth')) + 1; }
        catch (e) { }
        if (currentLevel <= (companyChartLevel - 1) && $(this).attr("chartOrCostCenter") == "chart") {
            var url = "/CostCenter/DeleteGroup";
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
        else {
            var url = "/CostCenter/DeleteCostCenter";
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

    function saveGroup(companyId, parentId, chartId, sChartName) {
        var url = "/CostCenter/SaveGroup";
        var query = { 'companyId': companyId, 'parentId': parentId, 'chartId': chartId, 'sCostCenterName': sChartName };
        $.common.ajax("post", url, query, function (result) {
            var queryResult = $.parseJSON(result);
            if (queryResult.ErrorNo == 0) {
                if (chartId == 0) {
                    addNewNodetoTree(parentId, queryResult.RecordId, sChartName, 'chart');
                    charts.push({ Type: 1, Id: queryResult.RecordId, Name: sChartName, ParentId: parentId, IsSystem:false });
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

    function addNewNodetoTree(parentId, nodeId, nodeName, chartOrCostCenter) {
        var sNodeButtonTemplate = '';
        var rootId = $("#hidRootId").val();
        if (chartOrCostCenter == "chart") {
            sNodeButtonTemplate = '<button dataId="' + nodeId + '" type="button" class="btn btn-primary btn-xs btnAdd"> <span class="glyphicon glyphicon-plus"></span> <span>' + labelAdd + '</span> </button> <button chartOrCostCenter="' + chartOrCostCenter + '" parentId="' + parentId + '" dataId="' + nodeId + '" type="button" class="btn btn-primary btn-xs btnEdit"> <span class="glyphicon glyphicon-edit"></span> <span>' + labelEdit + '</span> </button> <button chartOrCostCenter="' + chartOrCostCenter + '" dataId="' + nodeId + '" type="button" class="btn btn-primary btn-xs btnDelete"> <span class="glyphicon glyphicon-trash"></span> <span>' + labelDelete + '</span> </button>';
        }
        else {
            sNodeButtonTemplate = '<button chartOrCostCenter="' + chartOrCostCenter + '" parentId="' + parentId + '" dataId="' + nodeId + '" type="button" class="btn btn-primary btn-xs btnEdit"> <span class="glyphicon glyphicon-edit"></span> <span>' + labelEdit + '</span> </button> <button chartOrCostCenter="' + chartOrCostCenter + '" dataId="' + nodeId + '" type="button" class="btn btn-primary btn-xs btnDelete"> <span class="glyphicon glyphicon-trash"></span> <span>' + labelDelete + '</span> </button>';
        }
        var sNodeTemplate = "";
        if ($('[data-tt-id="' + parentId + '"').length == 0) {
            if (chartOrCostCenter == "chart") {
                sNodeTemplate = '<tr data-tt-id="' + nodeId + '" data-tt-parent-id="' + parentId + '" style="background-color:#f0f0f0"><td>' + nodeName + '</td><td>' + sNodeButtonTemplate + '</td></tr>';
            }
            else {
                sNodeTemplate = '<tr data-tt-id="' + nodeId + '" data-tt-parent-id="' + parentId + '" style="background-color:#cbd2d6"><td>' + nodeName + '</td><td>' + sNodeButtonTemplate + '</td></tr>';
            }
            $("#trTemplate-" + parentId).before(sNodeTemplate);
            $("#tableChart-" + rootId).treetable("loadBranch", null, $('[data-tt-id="' + nodeId + '"]'));
        }
        else {
            if (chartOrCostCenter == "chart") {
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

        $(".btnAdd").unbind("click", $.costcenter.AddGroupOrCostCenter);
        $(".btnAdd").bind("click", $.costcenter.AddGroupOrCostCenter);

        $(".btnEdit").unbind("click", $.costcenter.EditGroupOrCostCenter);
        $(".btnEdit").bind("click", $.costcenter.EditGroupOrCostCenter);

        $(".btnDelete").unbind("click", $.costcenter.DeleteGroupOrCostCenter);
        $(".btnDelete").bind("click", $.costcenter.DeleteGroupOrCostCenter);
    }

    $("#btnSaveCostCenter").unbind().click(function () {
        if ($("#cmbChartType").val() == "1") {
            if ($.trim($("#txtGroupName").val()) == "") {
                $("#errGroupName").show();
                return;
            }
            saveGroup($("#hidCompanyId").val(), $("#hidParentId").val(), $("#hidChartId").val(), $("#txtGroupName").val())
            $("#divCostCenterDetails").dialog("close");
        }
        else {
            if ($.trim($("#txtCostCenterName").val()) == "") {
                $("#errCostCenterName").show();
                return;
            }

            var accountSide = 0;
            if ($("#chkDebit").is(":checked")) accountSide = 1;
            saveCostCenter($("#hidParentId").val(), $("#hidCostCenterId").val(), $("#txtCostCenterName").val(), $("#txtCostCenterAlias").val(), 0, accountSide)
            $("#divCostCenterDetails").dialog("close");
        }
    });

    $("#btnCancelCostCenter").on("click", function (e) {
        $("#divCostCenterDetails").dialog("close");
    });

    $('input[type="checkbox"].minimal, input[type="radio"].minimal').iCheck({
        checkboxClass: 'icheckbox_minimal-blue',
        radioClass: 'iradio_minimal-blue'

    });

    function saveCostCenter(parentId, CostCenterId, sCostCenterName, sCostCenterAlias, isCostCenter, accountSide) {
        var url = "/CostCenter/SaveCostCenter";
        CostCenterId = parseFloat(CostCenterId);
        if (CostCenterId != 0) {
            CostCenterId = CostCenterId - parseFloat(contantNumber);
        }
        var query = { 'parentId': parentId, 'CostCenterId': CostCenterId, 'sCostCenterName': sCostCenterName, 'sCostCenterAlias': sCostCenterAlias, 'isCostCenter': isCostCenter, 'accountSide': accountSide };
        $.common.ajax("post", url, query, function (result) {
            var queryResult = $.parseJSON(result);
            if (queryResult.ErrorNo == 0) {
                if (CostCenterId == 0) {
                    addNewNodetoTree(parentId, queryResult.RecordId, sCostCenterName, 'ledger');
                    charts.push({ Type: 2, Id: queryResult.RecordId, Name: sCostCenterName, ParentId: parentId, IsSystem: false });
                }
                else {
                    var editHtml = "";
                    CostCenterId=parseFloat(CostCenterId) + parseFloat(contantNumber);
                    $.each(charts, function (index, data) {
                        if (data.Id == CostCenterId) {
                            data.Name = sCostCenterName
                        }
                    });

                    $('[data-tt-id="' + CostCenterId + '"] td:eq(0)').contents().filter(function () {
                        return this.nodeType === Node.TEXT_NODE;
                    }).remove();

                    $('[data-tt-id="' + CostCenterId + '"] td:eq(0)').append(sCostCenterName);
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

    $("#txtCostCenterName").on('keyup', function (e) {
        if ($.trim($(this).val()) != "") {
            $("#errCostCenterName").hide();
        }
        else {
            $("#errCostCenterName").show();
        }
    });
})($);