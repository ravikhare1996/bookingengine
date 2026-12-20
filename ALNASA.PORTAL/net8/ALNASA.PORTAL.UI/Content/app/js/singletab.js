(function ($) {
    var setCookie,
        removeCookie,
        // Create constants for things instead of having same string
        // in multiple places in code.
        COOKIE_NAME = 'TabOpen',
        SITE_WIDE_PATH = { path: '/' };

    setCookie = function () {
        $.cookie(COOKIE_NAME, '1', SITE_WIDE_PATH);
    };

    removeCookie = function () {
        $.removeCookie(COOKIE_NAME, SITE_WIDE_PATH);
    };

    // We don't need to wait for DOM ready to check the cookie
    if ($.cookie(COOKIE_NAME) === undefined) {
        setCookie();
        $(window).unload(removeCookie);
    } else {
        // Replace the whole body with an error message when the DOM is ready.
        $(function () {
            //$('body').html('<div class="error">' +
            //    '<h1>Sorry!</h1>' +
            //    '<p>You can only have one instance of this web page open at a time.</p>' +
            //    '</div>');
            $("#hidAllowUnload").val("false");
            //document.location.href = "/Account/MultipleTabs";
        });
    }
}($));