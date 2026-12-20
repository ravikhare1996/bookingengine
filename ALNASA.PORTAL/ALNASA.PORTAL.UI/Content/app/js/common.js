// tripG base function
// dependency: jquery.1.5.1
(function ($) {

    $.common = $.common || {};

    $.common.lang = "en";

    $.common.UserLookUpParentID = "0";

    $.common.DropDownListUIID = "";//with #

    $.common.DropDownListValue = "0";

    $.common.DropDownSelected = true;
    $.common.StartDate = "";
    $.common.EndDate = "";
    $.common.param1 = "";
    $.common.param2 = "";
    $.common.param3 = "";
    $.common.param4 = "";

    $.common.getKeyNum = function (e) {
        var keynum;
        if (window.event)
            keynum = e.keyCode;

        else if (e.which)
            keynum = e.which;

        return keynum;
    };

    $.common.formatWithCommas = function (number) {
        var parts = number.toString().replace(/,/g, "").split(".");
        parts[0] = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ",");
        return parts.join(".");
    }

    $.common.inputNumbers = function (e) {
        var keynum = $.common.getKeyNum(e);
        if (keynum) {
            if (keynum == 8) return true;
            if (keynum == 13) {
                $(this).change().blur();
                return false;
            }
            else {
                var keychar = String.fromCharCode(keynum);
                var numcheck = /\d/;
                return numcheck.test(keychar);
            }
        }
        return true;
    };

    $.common.inputNumbersWithNegative = function (txt, e) {
        var keynum = $.common.getKeyNum(e);
        if (keynum) {
            if (keynum == 8) return true;
            if (keynum == 13) {
                $(this).change().blur();
                return false;
            }
            else {
                var keychar = String.fromCharCode(keynum);
                var numcheck = /\d/;
                if (keychar == "-" && txt.val() == "") return true;
                return numcheck.test(keychar);
            }
        }
        return true;
    };

    $.common.inputDecimals = function (txtDec, e) {
        var keynum = $.common.getKeyNum(e);
        var txtId = txtDec.attr("id");
        if (keynum) {
            if (txtDec.val().indexOf('.') !== -1) {
                if (txtDec.val().split('.')[1].length == 2 && $.common.ShowSelection(txtId) != txtDec.val()) return false;
            }
            if (keynum == 8) return true;
            if (keynum == 13) return false;
            else {
                var newVal = txtDec.val();
                var keychar = String.fromCharCode(keynum);
                var numcheck = /\d/;
                if (keychar == '.' && $.common.ShowSelection(txtId) != "") return false;
                return (numcheck.test(keychar) || (keychar == '.' && newVal.indexOf('.') < 0 && newVal != ""));
            }
        }
        return true;
    };

    $.common.uniqueNumberSN = function () {
        return (new Date().getYear()) + '' + (new Date().getMonth() + 1) + '' + (new Date().getDate()) + '' + (new Date().getHours()) + '' + (new Date().getMinutes()) + '' + (new Date().getSeconds()) + '' + (new Date().getMilliseconds());
    };

    $.common.ShowSelection = function (txtId) {
        var textComponent = document.getElementById(txtId);
        var selectedText;
        // IE version
        if (document.selection != undefined) {
            textComponent.focus();
            var sel = document.selection.createRange();
            selectedText = sel.text;
        }
            // Mozilla version
        else if (textComponent.selectionStart != undefined) {
            var startPos = textComponent.selectionStart;
            var endPos = textComponent.selectionEnd;
            selectedText = textComponent.value.substring(startPos, endPos)
        }
        return selectedText;
    }

    $.common.alert = function (txt, message, ok) {
        $('#alert-text').html(txt);
        $('#alert-message').html(message);
        $('.bgShadowPopUpAlert').show();
        $('#alert-box').center().show();
        $('#alert-btn-ok').focus();
        $('#alert-btn-ok').unbind('click').click(function () {
            $('.bgShadowPopUpAlert').hide();
            $('#alert-box').hide();
            if (ok) ok();
            return false;
        });
        return false;
    };

    $.common.confirm = function (txt, message, ok, cancel, txtOk, txtCancel) {
        var txtOk = txtOk || 'OK';
        var txtCancel = txtCancel || 'Cancel';
        $('#confirm-text').html(txt);
        $('#confirm-message').html(message);
        $('.bgShadowPopUpAlert').show();
        $('#confirm-box').center().show();
        $('#confirm-btn-ok').focus();
        $('#confirm-btn-ok').html(txtOk).unbind('click').click(function () {
            $('.bgShadowPopUpAlert').hide();
            $('#confirm-box').hide();
            if (ok) ok();
            return false;
        });
        $('#confirm-btn-cancel').html(txtCancel).unbind('click').click(function () {
            $('.bgShadowPopUpAlert').hide();
            $('#confirm-box').hide();
            if (cancel) cancel();
            return false;
        });
    };

    $.fn.center = function () {
        $(this).each(function () {
            var div = $(this);
            div.css("position", "absolute")
               .css("top", ($(window).height() - div.height()) / 2 + $(window).scrollTop() + "px")
               .css("left", ($(window).width() - div.width()) / 2 + $(window).scrollLeft() + "px");
        });
        return this;
    };

    $.common.selectTab = function (tab) {
        $('.nav-tabs a[href="#' + tab + '"]').tab('show');
    };

    $.common.uniqueNumber = function () {
        return (Math.floor(Math.random() * 9999999) + 1) * -1;
    };

    $.common.uniqueNumberNegative = function () {
        return (Math.floor(Math.random() * 9999999) + 1) * -1;
    };

    $.common.round = function (value, digits) {
        return Math.round(value * Math.pow(10, digits)) / Math.pow(10, digits)
    }

    $.common.dragElement = function (elmnt) {
        var pos1 = 0, pos2 = 0, pos3 = 0, pos4 = 0;
        if (document.getElementById(elmnt.id + "header")) {
            /* if present, the header is where you move the DIV from:*/
            document.getElementById(elmnt.id + "header").onmousedown = dragMouseDown;
        } else {
            /* otherwise, move the DIV from anywhere inside the DIV:*/
            elmnt.onmousedown = dragMouseDown;
        }

        function dragMouseDown(e) {
            elmnt.style.opacity = ".5";
            e = e || window.event;
            // get the mouse cursor position at startup:
            pos3 = e.clientX;
            pos4 = e.clientY;
            document.onmouseup = closeDragElement;
            // call a function whenever the cursor moves:
            document.onmousemove = elementDrag;
        }

        function elementDrag(e) {
            e = e || window.event;
            // calculate the new cursor position:
            pos1 = pos3 - e.clientX;
            pos2 = pos4 - e.clientY;
            pos3 = e.clientX;
            pos4 = e.clientY;
            // set the element's new position:
            elmnt.style.top = (elmnt.offsetTop - pos2) + "px";
            elmnt.style.left = (elmnt.offsetLeft - pos1) + "px";
        }

        function closeDragElement() {
            /* stop moving when mouse button is released:*/
            document.onmouseup = null;
            document.onmousemove = null;
            elmnt.style.opacity = "1";
        }
    }


    $.common.Select2_Disabled = function (objId, action) {
        $.each($(".select2"), function () {
            if ($(this).parent().find("select").attr("id") == objId) {
                if (action) {
                    $(this).prepend('<div class="disabled-select"></div>');
                }
                else {
                    if ($(this).find("div").hasClass("disabled-select")) {
                        $(this).find("div").remove();
                    }
                }
            }
        });
    }

    $.common.Select2_Readonly = function (objId, action) {
        $.each($(".select2"), function () {
            if ($(this).parent().find("select").attr("id") == objId) {
                if (action) {
                    $(this).prepend('<div class="readonly-select"></div>');
                }
                else {
                    if ($(this).find("div").hasClass("readonly-select")) {
                        $(this).find("div").remove();
                    }
                }
            }
        });
    }

    $.common.ViewMode = function (objId) {
        $("#" + objId + "").find("input").attr("readonly", "readonly");
        $("#" + objId + "").find("input").css("background-color", "#fcfcfc");
        $("#" + objId + "").find("textarea").attr("readonly", "readonly");
        $("#" + objId + "").find("textarea").css("background-color", "#fcfcfc");
        $("#" + objId + "").find("select").each(function () {
            $.common.Select2_Readonly($(this).attr("id"), true);
        });
    }

    $.common.AddDaysToDate = function (sdate, days) {
        var arrDate = sdate.split("/");
        var inputDate = new Date(arrDate[2], (parseInt(arrDate[1]) - 1), arrDate[0]);
        inputDate.setDate(inputDate.getDate() + days);
        return inputDate.getDate() + "/" + (inputDate.getMonth() + 1) + "/" + inputDate.getFullYear();
    }

    $.common.ajaxBusy = false;

    $.common.ajax = function (getPost, url, query, callback, isLoadingRequired) {
        //if ($.common.ajaxBusy) {
        //    $.common.nextCall = function () {
        //        $.common.ajax(url, query, callback, isLoadingRequired);
        //    };
        //    setTimeout('$.common.nextCall()', 500);
        //    return;
        //}
        //$.common.ajaxBusy = true;
        $.ajax({
            type: getPost,
            url: url,
            data: query,
            cache: false,
            beforeSend: function () {
                if (isLoadingRequired) {
                    $(".bgLoading").show();
                }
            },
            success: function (result) {
                callback(result)
            },
            error: function (request, status, error) {
                $.common.ajaxBusy = false;
            },
            complete: function () {
                $(".bgLoading").hide();
                $.common.ajaxBusy = false;
            }
        });
    };

    $.common.Select2Data = function ($elementSelect2) {
        var data = [],
            adapter = $elementSelect2.data().select2.dataAdapter;
        $elementSelect2.children().each(function () {
            if (!$(this).is('option') && !$(this).is('optgroup')) {
                return true;
            }
            data.push(adapter.item($(this)));
        });
        return data;
    }

    // A few newer pages use native <select> controls.  Do not call the Select2
    // command API unless this particular element has actually been initialized.
    // Select2 otherwise throws before the page's search handler can run.
    $.common.GetSelectData = function (cmbName) {
        var $select = $("#" + cmbName);
        if (!$select.length) return [];

        var select2Instance = $select.data('select2');
        if (select2Instance && select2Instance.dataAdapter && typeof select2Instance.dataAdapter.current === 'function') {
            var selectedData = [];
            select2Instance.dataAdapter.current(function (items) {
                selectedData = items || [];
            });
            return selectedData;
        }

        return $select.find('option').map(function () {
            var $option = $(this);
            return {
                id: $option.val(),
                text: $option.text(),
                val1: $option.data('val1'),
                val2: $option.data('val2'),
                val3: $option.data('val3'),
                val4: $option.data('val4')
            };
        }).get();
    }

    $.common.GetSearchValue = function (gridName) {
        var searchValue = "";
        $('[data-mvcgrid-name="' + gridName + '"]').each(function () {
            try {
                if ($(this).context.localName == "input")
                    searchValue = $(this).val();
            }
            catch (e) { }
        });
        return searchValue;
    }

    $.common.GetIDFromSelect = function (cmbName, val1) {
        var id = "";
        var dataArr = $.common.GetSelectData(cmbName);
        console.log(dataArr);
        $.each(dataArr, function (index, data) {
            console.log(data.val1);
            if (data.val1 == val1) {
                id = data.id;
                return false;
            }
        });
        return id;
    }

    $.common.GetTextFromSelect = function (cmbName) {
        var selectedValue = $("#" + cmbName + "").val();
        if (selectedValue == "0") return "";
        var selectedText = "";
        var dataArr = $.common.GetSelectData(cmbName);

        $.each(dataArr, function (index, data) {
            if (data.id == selectedValue) {
                selectedText = data.text;
                return false;
            }
        });
        return selectedText;
    }

    $.common.GetVal1FromSelect = function (cmbName) {
        var selectedValue = $("#" + cmbName + "").val();
        if (selectedValue == "0") return "";
        var selectedText = "";
        var dataArr = $.common.GetSelectData(cmbName);

        $.each(dataArr, function (index, data) {
            if (data.id == selectedValue) {
                selectedText = data.val1;
                return false;
            }
        });
        return selectedText;
    }

    $.common.GetVal2FromSelect = function (cmbName) {
        var selectedValue = $("#" + cmbName + "").val();
        if (selectedValue == "0") return "";
        var selectedText = "";
        var dataArr = $.common.GetSelectData(cmbName);

        $.each(dataArr, function (index, data) {
            if (data.id == selectedValue) {
                selectedText = data.val2;
                return false;
            }
        });
        return selectedText;
    }

    $.common.GetVal3FromSelect = function (cmbName) {
        var selectedValue = $("#" + cmbName + "").val();
        if (selectedValue == "0") return "";
        var selectedText = "";
        var dataArr = $.common.GetSelectData(cmbName);

        $.each(dataArr, function (index, data) {
            if (data.id == selectedValue) {
                selectedText = data.val3;
                return false;
            }
        });
        return selectedText;
    }

    $.common.GetVal4FromSelect = function (cmbName) {
        var selectedValue = $("#" + cmbName + "").val();
        if (selectedValue == "0") return "";
        var selectedText = "";
        var dataArr = $.common.GetSelectData(cmbName);

        $.each(dataArr, function (index, data) {
            if (data.id == selectedValue) {
                selectedText = data.val4;
                return false;
            }
        });
        return selectedText;
    }

    $.common.IsValidateEmail = function (email) {
        var mailformat = /^\w+([\.-]?\w+)*@\w+([\.-]?\w+)*(\.\w{2,3})+$/;
        if (email.match(mailformat)) {
            return true;
        }
        else {
            return false;
        }
    }

    $.common.ConvertToCurrency = function (number) {
        //var output = parseFloat(number).toFixed(2);
        //output = parseFloat(output).toLocaleString();

        //var arrResult = output.toString().split('.');
        //if (arrResult.length == 1) output = arrResult[0] + ".00";
        //else if (arrResult[1].length == 1) output = arrResult[0] + "." + arrResult[1] + "0";
        //return output;

        var parts = number.toString().replace(/,/g, "").split(".");
        parts[0] = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ",");
        return parts.join(".");
    }

    $.common.formatWithCommas = function (number) {
        var parts = number.toString().replace(/,/g, "").split(".");
        parts[0] = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ",");
        return parts.join(".");
    }

    $.common.ddmmyyyyTOmmddyyyy = function (date) {
        var dateArr = date.split('/');
        if (dateArr.length >= 3)
            return dateArr[1] + '/' + dateArr[0] + '/' + dateArr[2];
        else return date;
    }

    $.common.fnReloadValidationScript = function () {
        //reloading js files for partial views
        var validationScript = $("#validationScript");
        validationScript.remove();
        var heads = document.getElementsByTagName("head");
        if (heads && heads.length) {
            var head = heads[0];
            if (head) {
                //validation Script
                var script = document.createElement('script');
                script.id = "validationScript";
                script.setAttribute('src', '../Content/app/js/jquery.validate.unobtrusive.js?1=3');
                script.setAttribute('type', 'text/javascript');
                //if (charset) script.setAttribute('charset', charset);
                head.appendChild(script);
            }
        }
    }
    $.common.ValidateForm = function () {
        $('#form0').validate();
        $('#form0').valid();
    }
    
})($);
