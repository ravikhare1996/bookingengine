var uniqueNumber = function () {
    return (Math.floor(Math.random() * 9999999) + 1) * -1;
};
$(document).ready(function () {
    var sideMenuState = "collapsed";
    var sideActionCompleted = false;
    var isPageLoaded = false;

    fnLoadPage();

    fnKeepSessionAlive();

    $(".partialViewContainer").css("max-height", $(window).height() - 46 - 31 - 40 + 8);
    $(".partialViewContainer").css("min-height", $(window).height() - 46 - 31 - 40 + 8);
    $(".partialViewMainContainer").css("min-height", $(window).height() - 46 - 31 - 40 + 8 - 20);
    $(".rightSidePanelContainer").css("height", $(window).height() - 46);
    
    //$(".partialViewContainer").css("overflow-x", "auto");
    fnInitializeMenu();
    fnInitializeThemes();

    //$('a[data-ajax-update="#divPartialContainer"]').on("click", function () {
    //    $.common.menuClicked = 1;
    //});

    $('a[data-ajax-update="#divPartialContainer"]').attr("onclick" ,"javascript:$.common.menuClicked=1;");
    

    //if width is less than 1000 than hide the side menu
    if ($(window).width() < 1000) {
        if ($("#chkMenuToggle1").is(":checked")) {
            $("#chkMenuToggle1").trigger("click");
        }
    }

    $(window).resize(function () {
        $(".partialViewContainer").css("max-height", $(window).height() - 46 - 31 - 40 + 8);
        $(".partialViewContainer").css("min-height", $(window).height() - 46 - 31 - 40 + 8);
        $(".partialViewMainContainer").css("min-height", $(window).height() - 46 - 31 - 40 + 8 - 20);
        $(".rightSidePanelContainer").css("height", $(window).height() - 46);
        //$(".partialViewContainer").css("overflow-y", "auto");
        //$(".tab-pane").css("min-height", $(".partialViewMainContainer").height() - parseFloat($(".nav-tabs").outerHeight()) - 22);
        $(".tab-pane").css("height", ($(window).height() - 46 - 31 - 40 + 8 - 20) - parseFloat($(".nav-tabs").outerHeight()) - 22);
        
        if ($("#chkMenuToggle1").is(":checked")) {
            $(".partialContainer").width($(window).width() - 230);
            $(".pagefooter").width($(window).width() - 230);
        }
        else if (!$("#chkMenuToggle1").is(":checked")) {
            $(".partialContainer").width($(window).width() - 50);
            $(".pagefooter").width($(window).width() - 50);
        }

        if ($(window).width() < 1000) {
            if ($("#chkMenuToggle1").is(":checked")) {
                $("#chkMenuToggle1").trigger("click");
            }
        }
    });

    $(window).bind('beforeunload', function () {
        $("#divBodyContainer").show();
        $(".bgLoading").hide();
    });

    function fnInitializeMenu() {
        $("#chkMenuToggle1").on("click", function () {
            sideActionCompleted = false;
            if ($("#chkMenuToggle1").is(":checked")) {
                $(".partialContainer").width($(window).width() - 230);
                $(".menuRightIcon").css("transform", "scale(1)");
                //$(".buttonicon-bar").css("left", "-51px");
                //$(".buttonicon-bar").hide();
                setTimeout(function () {
                    $(".buttonicon-bar").show();
                    sideActionCompleted = true;
                    sideMenuState = "expanded";
                    //$(".buttonicon-bar").css("left", "1px");
                }, 500);
            }
            else if (!$("#chkMenuToggle1").is(":checked")) {
                $(".partialContainer").width($(window).width() - 50);
                $(".menuRightIcon").css("transform", "scale(1.35)");
                //$(".buttonicon-bar").hide();
                //$(".buttonicon-bar").css("left", "0px");
                setTimeout(function () {
                    $(".buttonicon-bar").show();
                    sideActionCompleted = true;
                    sideMenuState = "collapsed";
                    //$(".buttonicon-bar").css("left", "51px");
                }, 500);
            }

            //$(".partialViewContainer").css("overflow-y", "hidden");
            $("#chkMenuToggle2").prop("checked", $("#chkMenuToggle1").is(":checked"));
        });

        $("#chkMenuToggleForOver").on("click", function () {
            if (sideMenuState == "collapsed" && sideActionCompleted) {
                $(".partialContainer").width($(window).width() - 50);
                $(".pagefooter").width($(window).width() - 50);
                if ($("#chkMenuToggleForOver").is(":checked")) {
                    $(".menuRightIcon").css("transform", "scale(1)");
                }
                else if (!$("#chkMenuToggleForOver").is(":checked")) {
                    $(".menuRightIcon").css("transform", "scale(1.35)");
                }
            }
        });

        //delay side panel mouse in/out events as it causing issues 
        setTimeout(function () {
            $(".sidePanel").on("mouseover", function () {
                if (sideActionCompleted) {
                    $("#chkMenuToggleForOver").trigger("click");
                }
            });

            $(".sidePanel").on("mouseout", function () {
                if (sideActionCompleted) {
                    $("#chkMenuToggleForOver").trigger("click");
                }
            });
        }, 1000);

        $("#chkMenuToggle1").trigger("click");

        //vertical slide menu
        $('[data-toggle="collapse"]').bind("click", fnMenuToggle);
       

        //scroll for menu
        $(".menu-list").on("mouseover", function () {
            $(this).css("overflow-y", "auto");
        });

        $(".menu-list").on("mouseout", function () {
            $(this).css("overflow-y", "hidden");
        });

        $(".scrolltop-button").hide();
        //scroll events for partialViewContainer
        $(".partialViewContainer").scroll(function () {
            //console.log($(".partialViewContainer").offset().top + "-" + $(".partialViewMainContainer").offset().top);
            if ($(".partialViewMainContainer").offset().top > 80) {
                $(".scrolltop-button").hide();
            }
            else {
                $(".scrolltop-button").show();
            }
        });

        $(".scrolltop-button").on("click", function () {
            $(".partialViewContainer").animate({
                scrollTop: 0
            }, 'slow');
        });

        //resize the tab min heights
        $('.nav-tabs a').on("click", function (e) {
            //$(".tab-pane").css("min-height", $(".partialViewMainContainer").height() - parseFloat($(".nav-tabs").outerHeight()) - 22);
            $(".tab-pane").css("height", $(".partialViewMainContainer").height() - parseFloat($(".nav-tabs").outerHeight()) - 23);
        });

        //button icon bar 
        $("#toggleToolMenu").on("click", function () {
            //alert($(this).find("button").find("i").hasClass("fa-toggle-on"));
            if ($(this).find("i").hasClass("fa-toggle-on")) {
                $(this).find("i").removeClass("fa-toggle-on")
                $(this).find("i").addClass("fa-toggle-off")
                $(this).css("color", "#ea3434");
                $(".buttontooltip").each(function () {
                    if ($(this).find("button").attr("id") != "toggleToolMenu") {
                        $(this).hide();
                    }
                });
            }
            else {
                $(this).find("i").removeClass("fa-toggle-off");
                $(this).find("i").addClass("fa-toggle-on");
                $(this).css("color", "#54fd51");
                $(".buttontooltip").each(function () {
                    if ($(this).find("button").attr("id") != "toggleToolMenu") {
                        $(this).show();
                    }
                });
            }
        });
    }

    function fnMenuToggle() {
        var dataTarget = $(this).attr("data-target");
        var menuLevel = $(this).attr("menulevel");
        $('[data-toggle="collapse"]').removeClass("active");
        if ($(this).attr("menulevel") == "1") {
            $(this).addClass("active");
        }
        else {
            $(this).addClass("active");
        }
        
        $('[data-toggle="collapse"]').each(function () {
            if (menuLevel == "1" && $(this).attr("menulevel") == "1") {
                if ($(this).attr("data-target") != dataTarget) {
                    //console.log($(this).attr("data-target") + "-" + Boolean($(this).attr("aria-expanded")));
                    if ($(this).attr("aria-expanded") == "true") {
                        $('[data-toggle="collapse"]').unbind();
                        $(this).removeClass("active");
                        $(this).trigger("click");
                        //$(this).attr("aria-expanded", "false");
                        $('[data-toggle="collapse"]').bind("click", fnMenuToggle);
                    }
                }
            }
            else if (menuLevel == "2" && $(this).attr("menulevel") == "2") {
                if ($(this).attr("data-target") != dataTarget) {
                    if ($(this).attr("aria-expanded") == "true") {
                        $('[data-toggle="collapse"][menulevel="2"]').unbind();
                        $(this).removeClass("active");
                        $(this).trigger("click");
                        //$(this).attr("aria-expanded", "false");
                        $('[data-toggle="collapse"][menulevel="2"]').bind("click", fnMenuToggle);
                    }
                }
            }

        });
    }

    function fnLoadPage()
    {
        setTimeout(function () {
            if (sideActionCompleted) {
                isPageLoaded = true;
                $("#divBodyContainer").show();
                setTimeout(function () { $(".bgLoading").hide() }, 300);
            }
            else {
                fnLoadPage();
            }
        }, 200);
    }

    

    $("#btnSettings").on("click", function () {
        $(".rightSidePanel").toggleClass('rightSidePanelToggle');
    });

    //common jquery function
    $.fn.hasScrollBar = function () {
        return this.get(0).scrollHeight > this.height();
    }

    function fnKeepSessionAlive() {
        setInterval(function () {
            $.post("/KeepSessionAlive.ashx", null, function () {
                $("#result").append("<p>Session is alive and kicking!<p/>");
            })
        }, 120000);
    }

    $("#txtSearchMenu").on('keyup', function () {
        var value = $(this).val().toLowerCase();
        $("#sideBarMenu li").each(function () {
            if ($(this).text().toLowerCase().search(value) > -1) {
                $(this).show();
            } else {
                $(this).hide();
            }
        });
    })

    $("#menuToggleMode").on("click", function () {
        $("#divMenuTab1").toggle();
        $("#divMenuTab2").toggle();
    });
});
//side menu click
$("#sidebar-menu > li").on("click", function (event) {
    console.log("treeview-" + $(this).hasClass("treeview"));
    if (!$(this).hasClass("treeview")) {
        $("#sidebar-menu > li").removeClass("active");
        $(".sub-menu > li").removeClass("active");
        $(this).addClass("active");
        $("#divPageTitle").html($(this).find("span").html());
        $.common.menuObject = $(this);
        if ($.common.menuClicked == 0 && $.common.menuObject.find("a").length>0) $.common.menuObject.find("a")[0].click();
        $.common.menuClicked = 0;
        setTimeout(function () {
            //if ($.common.menuClicked == 0) $.common.menuObject.find("a")[0].click();
            //$.common.menuClicked = 0;
        }, 200);
       
        $(".partialViewMainContainer").css("padding", "15px");
        $(".partialViewMainContainer").css("padding-top", "0px");
    }
});
$(".sub-menu > li").on("click", function (event) {
    console.log("treeview-" + $(this).hasClass("treeview"));
    if (!$(this).hasClass("treeview")) {
        $(".sub-menu > li").removeClass("active");
        $(this).addClass("active");
        $("#divPageTitle").html($(this).find("span").html());
        $.common.menuObject = $(this);
        //console.log($.common.menuClicked);
        if ($.common.menuClicked == 0) {
            console.log($.common.menuObject);
            $.common.menuObject.find("a")[0].click();
        }
        $.common.menuClicked = 0;
        setTimeout(function () {
            //if ($.common.menuClicked == 0) $.common.menuObject.find("a")[0].click();
            //$.common.menuClicked = 0;
        }, 200);

    }
    $(".partialViewMainContainer").css("padding", "15px");
    $(".partialViewMainContainer").css("padding-top", "0px");
});

$("#btnSignOut").on("click", function () {
    var query = {};
    var url = "/Account/SignOut";
    $.common.ajax("post", url, query, function (result) {
        document.location.href = "/Account/Login";
    }, true);
});

function fnChangeLanguage(lang) {
    var query = {"lang":lang};
    var url = "/Account/ChangeLanguage";
    $.common.ajax("post", url, query, function (result) {
        document.location.href = "/Account/Login";
    }, true);
}

//$(".liLanguageMenu").on("click", function () { alert();});
//ajax.begin event for pop up add
function OnBegin_PopUp() {
    $(".bgLoading").show();
    $("#divAddContainer_layout").html("");
}

//Ajax.BeginForm Events
function OnBegin() {
    if (this.url != null && this.url != undefined && this.url.toLowerCase().indexOf("tracking") > 0 && this.url.toLowerCase().indexOf("trackinghistory") < 0) {
        $("#divPartialContainer").css("padding", "0px");
    }
    else {
        $("#divPartialContainer").css("padding-top", "0px");
        $("#divPartialContainer").css("padding-bottom", "0px");
    }
    $(".bgLoading").show();
}

function OnBeginMenu() {
    if (this.url != null && this.url != undefined && this.url.toLowerCase().indexOf("tracking") > 0 && this.url.toLowerCase().indexOf("trackinghistory") < 0) {
        $("#divPartialContainer").css("padding", "0px");
    }
    else {
        $("#divPartialContainer").css("padding-top", "0px");
        $("#divPartialContainer").css("padding-bottom", "0px");
    }
    $(".bgLoading").show();
    //Remove the popup's after moving to next screen to avoid event bubling
    //finance
    if ($("#divChartingLevel").length > 0) $("#divChartingLevel").remove();
    if ($("#divGroupDetails").length > 0) $("#divGroupDetails").remove();
    if ($("#divLedgerDetails").length > 0) $("#divLedgerDetails").remove();
    if ($("#divCostCenterDetails").length > 0) $("#divCostCenterDetails").remove();

    //Sales
    if ($("#divViewFileUploaded").length > 0) $("#divViewFileUploaded").remove();
    if ($("#divPullfromOrderPopUp").length > 0) $("#divPullfromOrderPopUp").remove();

    //Hotel
    if ($("#divPopUp_HouseStatus").length > 0) $("#divPopUp_HouseStatus").remove();
    if ($("#divPopUp_BlockRoom").length > 0) $("#divPopUp_BlockRoom").remove();
    if ($("#divPopUp_WorkOrder").length > 0) $("#divPopUp_WorkOrder").remove();
    if ($("#divPopUp_DragResult").length > 0) $("#divPopUp_DragResult").remove();
    if ($("#divPopUp_GuestCheckIn").length > 0) $("#divPopUp_GuestCheckIn").remove();
    if ($("#divPopUp_MaintenanceMenu").length > 0) $("#divPopUp_MaintenanceMenu").remove();
    if ($("#divPopUp_BlockRoom").length > 0) $("#divPopUp_BlockRoom").remove();
    if ($("#divPopUp_Payment").length > 0) $("#divPopUp_Payment").remove();
    if ($("#divPopUp_Receipt").length > 0) { $("#divPopUp_Receipt").remove(); }
    
    if ($("#divPopUp_AmendStay").length > 0) $("#divPopUp_AmendStay").remove();
    if ($("#divPopUp_RoomMove").length > 0) $("#divPopUp_RoomMove").remove();
    if ($("#divPopUp_ExchangeRoom").length > 0) $("#divPopUp_ExchangeRoom").remove();
    if ($("#divPopUp_StopRoomMove").length > 0) $("#divPopUp_StopRoomMove").remove();
    if ($("#divPopUp_VoidReservation").length > 0) $("#divPopUp_VoidReservation").remove();
    if ($("#divPopUp_CancelReservation").length > 0) $("#divPopUp_CancelReservation").remove();
    if ($("#divPopUp_AddCharges").length > 0) $("#divPopUp_AddCharges").remove();
    if ($("#divPopUp_WorkOrders").length > 0) $("#divPopUp_WorkOrders").remove();
    if ($("#divPopUp_List").length > 0) $("#divPopUp_List").remove();
    if ($("#divPopUp_StatusColor").length > 0) $("#divPopUp_StatusColor").remove();
    if ($("#divPopUp_ChangeRelease").length > 0) $("#divPopUp_ChangeRelease").remove();
    if ($("#divPopUp_Discount").length > 0) $("#divPopUp_Discount").remove();
    if ($("#divPopUp_BulkUpdate").length > 0) $("#divPopUp_BulkUpdate").remove();
    if ($("#divPopUp_TransportDetails").length > 0) $("#divPopUp_TransportDetails").remove();
    if ($("#divPopUp_ChangeStatus").length > 0) $("#divPopUp_ChangeStatus").remove();
    if ($("#divPopUp_AssignVehicle").length > 0) $("#divPopUp_AssignVehicle").remove();
    if ($("#divPopUp_AssignMandoob").length > 0) $("#divPopUp_AssignMandoob").remove();
    if ($("#divPopUp_RejectTransport").length > 0) $("#divPopUp_RejectTransport").remove();
    if ($("#divPopUp_AssignRoom").length > 0) $("#divPopUp_AssignRoom").remove();
    if ($("#divPopUp_AssignTransporter").length > 0) $("#divPopUp_AssignTransporter").remove();
    if ($("#divPopUp_CancelTrip").length > 0) $("#divPopUp_CancelTrip").remove();
    if ($("#divPopUp_UnCancelTrip").length > 0) $("#divPopUp_UnCancelTrip").remove();
    if ($("#divPopUp_CancelUnCancelReason").length > 0) $("#divPopUp_CancelUnCancelReason").remove();
    if ($("#divLinkAllotmentTypePopUp").length > 0) $("#divLinkAllotmentTypePopUp").remove();
    if ($("#divLinkRoomTypePopUp").length > 0) $("#divLinkRoomTypePopUp").remove();
    if ($("#divPopUp_UnAssignRoom").length > 0) $("#divPopUp_UnAssignRoom").remove();

    //portal
    if ($("#divPopUp_ViewCreditRequest").length > 0) $("#divPopUp_ViewCreditRequest").remove();
    if ($("#divPopUp_ViewCashRequest").length > 0) $("#divPopUp_ViewCashRequest").remove();
    if ($("#divPopUp_ViewAgentRequest").length > 0) $("#divPopUp_ViewAgentRequest").remove();
    
}

function OnBeginForGrids() {
    $(".bgLoading").show();
    if ($("#divCancelAgreement").length > 0) $("#divItemDetails").remove();
}

function OnComplete(result) {
    try {
        if (result.responseText == "sessionexpired") {
            $("#divPartialContainer").html("");
            document.location.href = "/Account/Login";
        }
        else {
            setTimeout('$(".bgLoading").hide();', 10);
        }
        
        setTimeout(function () {
            $("input").removeAttr("autocomplete");
            $("input").attr("autocomplete","off");
        }, 500);
        
        //reloading js files for partial views
        var validationScript = $("#validationScript");
        validationScript.remove();
        var mvcGridScript = $("#mvcGridScript");
        mvcGridScript.remove();
        var heads = document.getElementsByTagName("head");
        if (heads && heads.length) {
            var head = heads[0];
            if (head) {
                //validation Script
                var script = document.createElement('script');
                script.id = "validationScript";
                script.setAttribute('src', '../Content/app/js/jquery.validate.unobtrusive.js?1=2');
                script.setAttribute('type', 'text/javascript');
                //if (charset) script.setAttribute('charset', charset);
                head.appendChild(script);
            }
        }
    }
    catch (e) {
        setTimeout('$(".bgLoading").hide();', 10);
    }
    //if ($(".form-horizontal").length > 0) {
    //    $(".form-horizontal").height($(".form-horizontal").parent().height());
    //}
    //issue with right space next to tabs
    //if ($.common.lang == "ar") {
    //    if ($("#divPartialContainer").hasScrollBar()) {
    //        $(".content-wrapper").css("margin-right", "215px");
    //    }
    //    else {
    //        $(".content-wrapper").css("margin-right", "230px");
    //    }
    //}
}
function OnCompleteGridNew(result) {
    if (result != undefined && result.responseText == "sessionexpired") {
        $("#divPartialContainer").html("");
        document.location.href = "/Account/Login";
    }
    else {
        setTimeout('$(".bgLoading").hide();', 10);
    }

    setTimeout(function () {
        $('input[type="text"]').attr("autocomplete", "off");
    }, 300);

    $('input[type="checkbox"].chkActive').iCheck({
        checkboxClass: 'icheckbox_minimal-red'
    });
}
function OnCompleteGrid(result) {
    try {
        if (result!= undefined && result.responseText == "sessionexpired") {
            $("#divPartialContainer").html("");
            document.location.href = "/Account/Login";
        }
        else {
            setTimeout('$(".bgLoading").hide();', 10);
        }

        setTimeout(function () {
            $('input[type="text"]').attr("autocomplete", "off");
        }, 300);

        //reloading js files for partial views
        setTimeout(function () {
            var validationScript = $("#validationScript");
            validationScript.remove();
            var mvcGridScript = $("#mvcGridScript");
            mvcGridScript.remove();
            var heads = document.getElementsByTagName("head");
            if (heads && heads.length) {
                var head = heads[0];
                if (head) {
                    //validation Script
                    var script = document.createElement('script');
                    script.id = "mvcGridScript";
                    script.setAttribute('src', '../MVCGridHandler.axd/script.js');
                    script.setAttribute('type', 'text/javascript');
                    //if (charset) script.setAttribute('charset', charset);
                    head.appendChild(script);
                }
            }
        }, 10);

        $('input[type="checkbox"].chkActive').iCheck({
            checkboxClass: 'icheckbox_minimal-red'
        });
    }
    catch (e) {
        setTimeout('$(".bgLoading").hide();', 10);
      
    }
    //if ($(".form-horizontal").length > 0) {
    //    $(".form-horizontal").height($(".form-horizontal").parent().height());
    //}
}

    function fnOpenAuditLog(tableName, pkValue, master) {
        var query = { 'tableName': tableName, 'pkValue': pkValue, 'master': master };
        var url = "/Account/AuditLog";
        $.common.ajax("post", url, query, function (result) {
            $("#divPopUp_AuditLog_Container").html(result);
            $("#divPopUp_AuditLog").dialog("open");
        }, true);
    }

    function OnSuccessMenu() {
        $(".tab-pane").css("min-height", $(window).height() - 46 - 31 - 40 + 8 - 78 - 10);
        fnInitializeThemes();
    }

    function OnFailure(xhr, status) {
        $(".bgLoading").hide();
        if (status === "abort") return;
        if ($.common && $.common.alert) {
            $.common.alert("Unable to open page", "The request could not be completed. Please try again.");
        }
    }

    window.onbeforeunload = function (event) {
        if ($("#hidAllowUnload").val() == "false") return;
        $(".bgLoading").show();
        //$.ajax({
        //    type: "POST",
        //    url: "/Account/AbandonSession",
        //    data: { sessionId: $("#hidSessionId").val() },
        //    cache: false,
        //    beforeSend: function () {
        //        //$(".bgLoading").show();
        //    },
        //    success: function (result) {
        //    },
        //    error: function (request, status, error) {
        //    },
        //    complete: function () {
        //        //$(".bgLoading").hide();
        //    }
        //});
        //alert("your session will be closed");
    };


    $(document).on('keydown', function (event) {
        if (event.key == "Escape") {
            $(".bgLoading").hide();
            $(".bgShadowPopUp").hide();
            $(".bgShadowPopUpAlert").hide();
            $('#alert-box').hide();
            $('#alert-box').hide();
            $('#confirm-box').hide();
        }
    });

    function fnInitializeThemes() {
        $('input[type="radio"].minimal').iCheck({
            checkboxClass: 'icheckbox_minimal-blue',
            radioClass: 'iradio_minimal-blue'
        }).on("ifChecked", function () {
            var userTheme="skin-" + $(this).attr("theme");
            var query = { 'userId': $("#hidUserId").val(), 'userTheme': userTheme };
            var url = "/Users/ChangeTheme";
            $.common.ajax("post", url, query, function (result) {
                $("#lnkThemes").attr("href", "/Content/app/css/skins/" + userTheme + ".css?" + uniqueNumber + "=" + uniqueNumber)
            }, false);
        });
    }
