(function ($) {
    'use strict';
    $(function () {
        var themeToggle = document.getElementById('b2bThemeToggle');
        function setTheme(theme) {
            document.documentElement.setAttribute('data-b2b-theme', theme);
            document.documentElement.style.colorScheme = theme;
            if (themeToggle) {
                themeToggle.setAttribute('aria-pressed', String(theme === 'dark'));
                themeToggle.setAttribute('aria-label', theme === 'dark' ? 'Switch to light mode' : 'Switch to dark mode');
                themeToggle.title = themeToggle.getAttribute('aria-label');
                themeToggle.querySelector('i').className = theme === 'dark' ? 'fa fa-sun-o' : 'fa fa-moon-o';
                themeToggle.querySelector('span').textContent = theme === 'dark' ? 'Light mode' : 'Dark mode';
            }
            try { localStorage.setItem('alnasa-b2b-theme', theme); } catch (e) { }
        }
        setTheme(document.documentElement.getAttribute('data-b2b-theme') === 'dark' ? 'dark' : 'light');
        if (themeToggle) themeToggle.addEventListener('click', function () {
            setTheme(document.documentElement.getAttribute('data-b2b-theme') === 'dark' ? 'light' : 'dark');
        });
        var tiltEnabled = window.matchMedia('(hover: hover) and (pointer: fine) and (prefers-reduced-motion: no-preference)');
        var MAX_TILT = 14;
        var SCALE = 1.025;

        document.addEventListener('pointerenter', function (event) {
            if (!tiltEnabled.matches) return;
            var card = event.target.closest && event.target.closest('.b2b-metric, .b2b-money');
            if (!card) return;
            card.classList.add('is-hovering');
            card.style.transition = 'transform 0.08s ease-out, box-shadow 0.15s ease';
        }, true);

        document.addEventListener('pointermove', function (event) {
            if (!tiltEnabled.matches) return;
            var card = event.target.closest && event.target.closest('.b2b-metric, .b2b-money');
            if (!card) return;
            var rect = card.getBoundingClientRect();
            var x = event.clientX - rect.left;
            var y = event.clientY - rect.top;

            var percentX = (x / rect.width) * 2 - 1;
            var percentY = (y / rect.height) * 2 - 1;

            var tiltX = (-percentY * MAX_TILT).toFixed(2);
            var tiltY = (percentX * MAX_TILT).toFixed(2);

            card.style.transform = 'perspective(1000px) rotateX(' + tiltX + 'deg) rotateY(' + tiltY + 'deg) scale3d(' + SCALE + ', ' + SCALE + ', ' + SCALE + ') translateY(-6px)';
            card.style.setProperty('--glare-x', x + 'px');
            card.style.setProperty('--glare-y', y + 'px');
        }, true);

        document.addEventListener('pointerleave', function (event) {
            var card = event.target.closest && event.target.closest('.b2b-metric, .b2b-money');
            if (!card) return;
            card.classList.remove('is-hovering');
            card.style.transition = 'transform 0.5s cubic-bezier(0.25, 1, 0.5, 1), box-shadow 0.5s ease';
            card.style.transform = 'perspective(1000px) rotateX(0deg) rotateY(0deg) scale3d(1, 1, 1) translateY(0px)';
        }, true);
        var menu = document.getElementById('chkMenuToggle1');
        var toggle = document.getElementById('b2bMenuToggle');
        var tools = document.getElementById('b2bToolsToggle');
        var sidebar = document.querySelector('.sidePanel');
        var content = document.querySelector('.partialContainer');
        if (!menu || !toggle || !sidebar) return;
        sidebar.id = 'b2bSidebar';
        var modeInput = document.getElementById('menuToggleMode');
        var modeControl = modeInput && modeInput.closest('.navbar-header-container > div');
        var titleContainer = document.querySelector('.navbar-header-container');
        var modeSlot = document.createElement('li');
        modeSlot.className = 'b2b-menu-mode';
        var modeLabel = document.createElement('label');
        modeLabel.htmlFor = 'menuToggleMode';
        modeLabel.textContent = 'Alternate navigation';
        modeSlot.appendChild(modeLabel);
        var accountList = document.querySelector('#b2bAccountTools > ul');
        if (modeControl && accountList) accountList.appendChild(modeSlot);
        function compact() { return window.matchMedia('(max-width: 1199px)').matches; }
        function sync() {
            if (modeControl) {
                var destination = compact() ? modeSlot : titleContainer;
                if (modeControl.parentElement !== destination) destination.appendChild(modeControl);
            }
            toggle.setAttribute('aria-expanded', String(menu.checked));
            sidebar.inert = !menu.checked;
            if (content) content.inert = compact() && menu.checked;
        }
        function closeMenu(returnFocus) {
            if (menu.checked) $(menu).trigger('click');
            sync();
            if (returnFocus) toggle.focus();
        }
        toggle.addEventListener('click', function () {
            document.body.classList.remove('b2b-tools-open');
            if (tools) tools.setAttribute('aria-expanded', 'false');
            $(menu).trigger('click');
            sync();
            if (menu.checked && compact()) {
                var firstLink = sidebar.querySelector('a');
                if (firstLink) firstLink.focus();
            }
        });
        $(menu).on('change.b2b click.b2b', sync);
        $('.b2b-drawer-backdrop').on('click', function () { closeMenu(true); });
        $(sidebar).on('click', 'a', function () { if (compact()) closeMenu(true); });
        if (tools) tools.addEventListener('click', function () {
            closeMenu(false);
            var open = document.body.classList.toggle('b2b-tools-open');
            tools.setAttribute('aria-expanded', String(open));
        });
        document.addEventListener('click', function (event) {
            if (!event.target.closest('#b2bAccountTools, #b2bToolsToggle')) {
                document.body.classList.remove('b2b-tools-open');
                if (tools) tools.setAttribute('aria-expanded', 'false');
            }
        });
        document.addEventListener('keydown', function (event) {
            if (event.key === 'Escape') {
                if (compact() && menu.checked) closeMenu(true);
                if (document.body.classList.contains('b2b-tools-open')) {
                    document.body.classList.remove('b2b-tools-open');
                    if (tools) { tools.setAttribute('aria-expanded', 'false'); tools.focus(); }
                }
            }
        });
        var wasCompact = compact();
        window.addEventListener('resize', function () {
            if (compact() !== wasCompact) { closeMenu(false); wasCompact = compact(); }
            sync();
        });
        if (compact()) closeMenu(false);
        sync();
    });
})(jQuery);
