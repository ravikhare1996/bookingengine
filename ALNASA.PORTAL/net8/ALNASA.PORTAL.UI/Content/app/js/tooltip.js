(function ($) {

    $.tooltip = $.tooltip || {};

    $.tooltip.changeTooltipPosition = function (event) {
        var tooltipX = event.pageX - 8;
        var tooltipY = event.pageY + 8;
        $('div.customtooltip').css({ top: tooltipY, left: tooltipX });
    }

    $.tooltip.showTooltip = function (event) {
        $('div.customtooltip').remove();
        var paymentDue = "Payment Due";
        if ($.common.lang == "ar") paymentDue = "مبالغ مستحقة";
        var dueAmount = "Due Date";
        if ($.common.lang == "ar") dueAmount = "تاريخ المستحقة";
        if ($(this).attr("data-custom") == "1") {
            var dataArr = $(this).attr("data-tooltip").split('~');
            var template = "";
            if (dataArr[0] == "1") {
                template = dataArr[1];
            }
            else if (dataArr[0] == "2") {
                template = dataArr[1] + "<br>";
                template += dataArr[4] + "<br>";
                template += paymentDue + " : " + dataArr[2] + "<br>";
                template += dueAmount + " : " + dataArr[3] + "<br>";
            }
            else if (dataArr[0] == "3") {
                template = dataArr[1] + "<br>";
                template += dataArr[4] + "<br>";
                template += paymentDue +" : " + dataArr[2] + "<br>";
                template += dueAmount + " : " + dataArr[3] + "<br>";
            }
            $('<div class="customtooltip">' + template + '</div>').appendTo('body');
        }
        else {
            $('<div class="customtooltip">' + $(this).attr("data-tooltip") + '</div>').appendTo('body');
        }
        
        $.tooltip.changeTooltipPosition(event);
    }

    $.tooltip.hideTooltip = function () {
        $('div.customtooltip').remove();
    }

    $.tooltip.attachById = function (id) {
        $("#" + id + "").bind({
            mousemove: $.tooltip.changeTooltipPosition,
            mouseenter: $.tooltip.showTooltip,
            mouseleave: $.tooltip.hideTooltip
        });
    }

    $.tooltip.attachByClass = function (className) {
        $("." + className + "").bind({
            mousemove: $.tooltip.changeTooltipPosition,
            mouseenter: $.tooltip.showTooltip,
            mouseleave: $.tooltip.hideTooltip
        });
    }

})($);