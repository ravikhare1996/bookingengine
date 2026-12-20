var uniqueNumber = function () {
    return (Math.floor(Math.random() * 9999999) + 1) * -1;
};

$(document).ready(function () {
    $(".bgLoading").css("min-height", $(document).height());
    $(".bgShadowPopUp").css("min-height", $(document).height());
    $(".bgShadowPopUpAlert").css("min-height", $(document).height());
    
    $(".bgLoading").hide();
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
}

//Ajax.BeginForm Events
function OnBegin() {
    $(".bgLoading").show();
}

function OnBeginMenu() {
    $(".bgLoading").show();
}

function OnBeginForGrids() {
    $(".bgLoading").show();
}

function OnComplete(result) {
    try {
        if (result.responseText == "sessionexpired") {
            document.location.href = "/Account/Login";
        }
        else {
            setTimeout('$(".bgLoading").hide();', 10);
        }
        
        setTimeout(function () {
            $("input").removeAttr("autocomplete");
            $("input").attr("autocomplete","off");
        }, 500);
    }
    catch (e) {
        setTimeout('$(".bgLoading").hide();', 10);
    }
}
function OnCompleteGridNew(result) {
    if (result != undefined && result.responseText == "sessionexpired") {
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
    catch (e) {
        setTimeout('$(".bgLoading").hide();', 10);
      
    }
    //if ($(".form-horizontal").length > 0) {
    //    $(".form-horizontal").height($(".form-horizontal").parent().height());
    //}
}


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