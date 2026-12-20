/* Same-origin transport. Backend authorization is added only by FlightGateway. */
(function (root) {
    'use strict';
    function customerScope() {
        const scope = root.FLIGHT_CUSTOMER_SCOPE || 'anonymous';
        const previous = root.B2CFlightSessionStorage.getItem('flight-customer-scope');
        if (previous && previous !== scope) {
            for (const key of ['bookingData', 'globalTraceId', 'globalTokenId']) root.B2CFlightSessionStorage.removeItem(key);
        }
        root.B2CFlightSessionStorage.setItem('flight-customer-scope', scope);
    }
    function headers(extra) {
        const result = new Headers(extra || {});
        result.delete('Authorization');
        const token = document.querySelector('#flight-gateway-csrf input[name="__RequestVerificationToken"]');
        if (!token) throw new Error('Reload the flight page before continuing.');
        result.set('X-Flight-CSRF', token.value);
        return result;
    }
    root.flightFetch = async function (url, options) {
        customerScope();
        const target = new URL(url, location.href);
        const gateway = new URL(root.API_BASE_URL, location.href);
        if (target.origin !== location.origin || !target.pathname.startsWith(gateway.pathname))
            throw new Error('Flight calls must use the portal gateway.');
        const settings = Object.assign({}, options, { credentials: 'same-origin', headers: headers(options && options.headers) });
        const response = await fetch(target.href, settings);
        if (response.status === 401 || response.status === 409) {
            let message = '';
            let category = '';
            try {
                const text = await response.clone().text();
                let body; try { body = JSON.parse(text); } catch (_) { body = { message: text }; }
                const field = name => body[Object.keys(body).find(key => key.toLowerCase() === name)];
                message = field('message') || ''; category = field('category') || '';
            } catch (_) { }
            if (category === 'CustomerSessionExpired' || response.status === 409 && /fresh search|profile changed|wrong selection|(?:session|checkout).*expired|expired.*(?:session|checkout)/i.test(message)) {
                root.B2CFlightSessionStorage.removeItem('globalTraceId');
                root.B2CFlightSessionStorage.removeItem('globalTokenId');
                const freshSearch = document.getElementById('flight-fresh-search');
                if (freshSearch) freshSearch.hidden = false;
                throw new Error(message);
            }
        }
        return response;
    };
    root.FlightTransport = {
        ajaxHeaders: function () { return Object.fromEntries(headers().entries()); }
    };
})(window);
