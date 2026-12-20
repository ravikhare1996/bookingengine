/* Explicit backend states only: transport success does not establish ticketing. */
(function (root) {
    'use strict';
    const states = ['Held', 'InProgress', 'PendingVerification', 'Unknown', 'Ticketed', 'NeedsReview', 'Rejected', 'Failed', 'Cancelled'];
    function value(object, name) {
        if (!object || typeof object !== 'object') return undefined;
        const key = Object.keys(object).find(key => key.toLowerCase() === name.toLowerCase());
        return key === undefined ? undefined : object[key];
    }
    function unwrap(object) {
        for (let depth = 0; depth < 6 && object && !Array.isArray(object); depth++) {
            if (value(object, 'bookingState') || value(object, 'state') || value(object, 'bookingStatus') || value(object, 'attemptStatus') || states.some(item => item.toLowerCase() === String(value(object, 'status')).toLowerCase())) break;
            const next = value(object, 'data') || value(object, 'response');
            if (!next || typeof next !== 'object') break;
            object = next;
        }
        return object;
    }
    function state(object) {
        object = unwrap(object);
        const raw = value(object, 'bookingState') || value(object, 'state') || value(object, 'bookingStatus') || value(object, 'attemptStatus') || value(object, 'status');
        return states.find(item => typeof raw === 'string' && item.toLowerCase() === raw.toLowerCase()) || 'Unknown';
    }
    function records(object) {
        const output = [];
        function visit(node, leg) {
            if (Array.isArray(node)) { node.forEach(item => visit(item, leg)); return; }
            if (!node || typeof node !== 'object') return;
            const type = value(node, 'type') || value(node, 'leg') || leg;
            const child = value(node, 'data');
            const hasIdentity = value(node, 'pnr') || value(node, 'bookingId') || value(node, 'supplierBookingId') || value(node, 'attemptId') || value(node, 'id');
            const explicit = ['bookingState','state','bookingStatus','attemptStatus','status'].some(field => states.some(item => item.toLowerCase() === String(value(node,field)).toLowerCase()));
            if (hasIdentity || explicit && !child) output.push(Object.assign({}, node, type ? { leg: type } : {}));
            if (child) visit(child, type);
            for (const field of ['attempts', 'legs', 'items', 'completedLegs', 'onwardBooking', 'returnBooking']) {
                const entry = value(node, field);
                if (entry) visit(entry, field === 'onwardBooking' ? 'Onward' : field === 'returnBooking' ? 'Return' : type);
            }
            if (!hasIdentity && !child && value(node, 'response')) visit(value(node, 'response'), type);
        }
        visit(object);
        return output;
    }
    function selection(checkout) {
        const raw = checkout.FullFlightData || checkout.fullFlightData || {};
        const type = String(checkout.type || checkout.JourneyType || checkout.journeyType || '').toLowerCase();
        const index = checkout.ResultIndex || checkout.latestResultIndex || value(raw, 'resultIndex');
        const separate = !!(checkout.onwardFlight && checkout.returnFlight);
        const flightType = String(value(raw, 'flightType') || '').toLowerCase();
        const groups = value(raw, 'segments') || [];
        const special = checkout.IsSpecialReturn === true || value(raw, 'isSpecialReturn') === true;
        const mode = separate ? 'separateReturn' : type === 'multicity' || type === '3' ? 'multicity' :
            special || flightType === 'internationalreturn' || (type === 'roundtrip' || type === '2') && groups.length > 1 ? 'combinedReturn' : 'oneway';
        if (mode === 'separateReturn') return { mode: mode, operation: 'BookFlightRoundTrip', expected: 2, fields: {
            OnwardResultIndex: value(checkout.onwardFlight, 'resultIndex'), ReturnResultIndex: value(checkout.returnFlight, 'resultIndex') } };
        return { mode: mode, operation: mode === 'multicity' ? 'BookFlightMultiCity' : mode === 'combinedReturn' ? 'BookFlightRoundTrip' : 'BookFlight',
            expected: 1, fields: Object.assign({ ResultIndex: index }, special ? { IsSpecialReturn: true } : {}) };
    }
    function intentPrefix(trace) { return 'flight-booking-attempt:' + (root.FLIGHT_CUSTOMER_SCOPE || 'current') + ':' + trace + ':'; }
    function ticketNumbers(object) {
        const numbers = [];
        function visit(node) {
            if (!node || typeof node !== 'object') return;
            for (const key of Object.keys(node)) {
                if (key.toLowerCase() === 'ticketnumber' && node[key]) numbers.push(String(node[key]));
                else if (key.toLowerCase() === 'supplierresponse' && typeof node[key] === 'string') { try { visit(JSON.parse(node[key])); } catch (_) { } }
                else if (typeof node[key] === 'object') visit(node[key]);
            }
        }
        visit(object);
        return Array.from(new Set(numbers));
    }
    function grouped(items) {
        const groups = new Map();
        for (const item of items) {
            const key = item.bookingId ? 'booking:' + item.bookingId : item.pnr ? 'pnr:' + item.pnr : item.attemptId ? 'attempt:' + item.attemptId : 'leg:' + (item.type || 'Flight');
            const list = groups.get(key) || []; list.push(item); groups.set(key, list);
        }
        return Array.from(groups.values()).map(list => {
            list.sort((a,b) => String(a.updatedUtc || '').localeCompare(String(b.updatedUtc || '')));
            const book = list.find(item => String(item.stage).toLowerCase() === 'book') || list.find(item => item.type);
            const latest = list.filter(item => String(item.stage).toLowerCase() === 'ticket').at(-1) || list.at(-1);
            const rejectedTicket = latest.status === 'Rejected' && book?.status === 'Held';
            return Object.assign({}, latest, { type: latest.type || book?.type || 'Flight', resultIndex: latest.resultIndex || book?.resultIndex,
                status: rejectedTicket ? 'Held' : latest.status, ticketRejected: rejectedTicket || latest.ticketRejected === true,
                bookAttemptId: latest.bookAttemptId || book?.bookAttemptId || book?.attemptId,
                pnr: latest.pnr || book?.pnr, bookingId: latest.bookingId || book?.bookingId,
                attemptIds: Array.from(new Set(list.flatMap(item => item.attemptIds || [item.attemptId]).filter(Boolean))),
                ticketNumbers: Array.from(new Set(list.flatMap(item => item.ticketNumbers || []))) });
        });
    }
    function reviewQuote(response, previousIndex) {
        const data = unwrap(response) || {};
        const result = value(data, 'results') || data;
        const price = value(data, 'isPriceChanged') === true || value(result, 'isPriceChanged') === true;
        const time = value(data, 'isTimeChanged') === true || value(result, 'isTimeChanged') === true ||
            value(data, 'isScheduleChanged') === true || value(result, 'isScheduleChanged') === true;
        const fare = value(result, 'fare') || {};
        const segments = value(result, 'segments') || [];
        const flights = segments.flat ? segments.flat() : [].concat.apply([], segments);
        let message = 'The airline changed this flight.\n';
        if (price) {
            const amount = value(fare, 'offeredFare') ?? value(fare, 'publishedFare') ?? value(fare, 'totalFare') ?? value(fare, 'baseFare');
            const currency = value(fare, 'currency') || value(result, 'currency') || 'INR';
            if (amount != null) message += 'Updated fare: ' + currency + ' ' + amount + '\n';
            else message += 'Airline updated fare.\n';
        }
        if (time) {
            const detail = value(data, 'flightDetailChangeInfo') || value(result, 'flightDetailChangeInfo');
            if (detail) message += 'Updated flight details: ' + String(detail) + '\n';
            if (flights.length && !flights.some(flight => !value(value(flight,'origin'),'depTime') || !value(value(flight,'destination'),'arrTime'))) {
                message += 'Updated itinerary:\n' + flights.map(flight => {
                    const from = value(flight,'origin'), to = value(flight,'destination');
                    return (value(value(from,'airport'),'airportCode') || '') + ' ' + value(from,'depTime') + ' -> ' +
                        (value(value(to,'airport'),'airportCode') || '') + ' ' + value(to,'arrTime');
                }).join('\n') + '\n';
            }
        }
        if ((price || time) && !root.confirm(message + 'Accept these changes and continue?')) return null;
        return { index: value(result, 'resultIndex') || value(data, 'resultIndex') || previousIndex,
            price: price, time: time, fare: fare };
    }
    function latestFareQuotes(checkout) {
        const onward = value(checkout, 'onwardFlight'), returning = value(checkout, 'returnFlight');
        if (onward && returning)
            return [value(onward, 'LatestFareQuote'), value(returning, 'LatestFareQuote')].filter(Boolean);
        const quote = value(checkout, 'LatestFareQuote');
        return quote ? [quote] : [];
    }
    function quoteFlag(checkout, name) {
        function enabled(node) {
            if (!node || typeof node !== 'object') return false;
            const flag = value(node, name);
            if (flag === true || flag === 1 || typeof flag === 'string' && flag.toLowerCase() === 'true') return true;
            return Object.values(node).some(child => child && typeof child === 'object' && enabled(child));
        }
        return latestFareQuotes(checkout).some(enabled);
    }
    function flattenSSR(source, allowUnpriced) {
        const output = [];
        function walk(node) {
            if (Array.isArray(node)) { node.forEach(walk); return; }
            if (!node || typeof node !== 'object') return;
            const price = value(node, 'price');
            if (value(node, 'code') != null && (allowUnpriced && price == null || price !== null && price !== undefined && String(price).trim() !== '' && Number.isFinite(Number(price)))) { output.push(node); return; }
            Object.values(node).forEach(walk);
        }
        walk(source); return output;
    }
    function fare(checkout) {
        const latest = unwrap(checkout.LatestFareQuote || {});
        const quote = value(latest, 'results') || latest;
        return checkout.UpdatedFare || value(quote, 'fare') || value(checkout.FullFlightData || checkout, 'fare') || {};
    }
    function gstRequirement(checkout) {
        const quotes = latestFareQuotes(checkout);
        const mandatory = quotes.some(quote => quoteFlag({ LatestFareQuote: quote }, 'isGSTMandatory'));
        const allowed = quotes.some(quote => quoteFlag({ LatestFareQuote: quote }, 'GSTAllowed'));
        return { mandatory: mandatory, allowed: allowed, optional: allowed && !mandatory, enabled: mandatory || allowed };
    }
    function currency(checkout) { return value(fare(checkout), 'currency') || value(checkout.onwardFlight?.fare || {}, 'currency') || ''; }
    function attemptKey(identity, storage, intentId) {
        const key = 'flight-booking-attempt:' + (root.FLIGHT_CUSTOMER_SCOPE || 'current') + ':' + identity;
        let attempt = JSON.parse(storage.getItem(key) || 'null');
        if (!attempt) {
            attempt = { key: intentId || root.crypto.randomUUID(), submitted: false, legs: [] };
            storage.setItem(key, JSON.stringify(attempt));
        }
        return { key: key, attempt: attempt };
    }
    function issued(leg) {
        if (!leg) return false;
        const isTicketedState = leg.status === 'Ticketed' || leg.status === 'Confirmed';
        if (!isTicketedState) return false;
        if (Array.isArray(leg.ticketNumbers) && leg.ticketNumbers.some(number => String(number || '').trim() !== '')) return true;
        return false;
    }
    root.FlightBookingContract = { value: value, unwrap: unwrap, state: state, records: records, attemptKey: attemptKey, reviewQuote: reviewQuote, selection: selection, grouped: grouped, ticketNumbers: ticketNumbers, intentPrefix: intentPrefix, flattenSSR: flattenSSR, fare: fare, currency: currency, latestFareQuotes: latestFareQuotes, quoteFlag: quoteFlag, gstRequirement: gstRequirement, issued: issued };
    if (typeof module !== 'undefined') module.exports = root.FlightBookingContract;
})(typeof window === 'undefined' ? globalThis : window);
