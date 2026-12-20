const { test } = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const source = fs.readFileSync(path.join(__dirname, '../ALNASA.PORTAL.UI/Views/HotelBooking/Index.cshtml'), 'utf8');
function load(name, context) {
    const start = source.search(new RegExp('^(async )?function ' + name + '\\(', 'm'));
    assert.ok(start >= 0);
    const rest = source.slice(start), next = rest.slice(1).search(/^(?:async )?function /m);
    vm.runInNewContext(rest.slice(0, next < 0 ? undefined : next + 1), context);
    return context[name];
}
function setup(responses) {
    const elements = {}, events = [], requests = [];
    const context = { HotelBookingContract: require('../ALNASA.PORTAL.UI/Content/app/js/hotelBookingContract.js'), HotelRatePresentation: require('../ALNASA.PORTAL.UI/Content/app/js/hotelRatePresentation.js'), window: { __HOTEL_END_USER_IP__: '103.120.45.10' },
        state: { selected: { bookingCode: 'offer', expectedSellingPrice: 100, expectedCurrency: 'INR' }, rooms: [] },
        $: id => elements[id] ||= { checked: false, value: '', classList: { add() {}, remove() {} } },
        request: async (...args) => {
            requests.push(args); const response=responses.shift();
            if(args[0]==='hotels/prebook') {
                const totalFare=response.totalFare ?? response.sellingPrice ?? 100, netAmount=response.netAmount ?? 100;
                return {hotelResult:[{currency:'INR',rooms:[{bookingCode:'offer',totalFare,netAmount,cancelPolicies:response.cancelPolicies||[]}]}],...response,netAmount};
            }
            return {netAmount:response.sellingPrice||100,...response};
        },
        prebookFare: p => p.sellingPrice || 100,
        money: (n, c) => c + ' ' + n,
        message: text => events.push(text), show: step => events.push(step),
        showBookingSuccess: () => events.push('celebration'), renderBookingDetails: () => {}, renderTravellers: () => {}, updateHoldButton: () => {}, HotelValidation: { render: () => ({}), rules: () => ({}) }, renderHotelBookingOverview: () => {},
        hotelField: (o, ...keys) => keys.map(k => o[k]).find(v => v != null) || '',
        clearTimeout: () => {}, setTimeout: (_, delay) => { events.push(delay); return 1; }
    };
    return { context, elements, events, requests };
}
test('changed fare cannot be bypassed by pressing Continue a second time without accepting', async () => {
    const x = setup([{ priceChanged: true, sellingPrice: 120 }, { priceChanged: false, sellingPrice: 120 }]);
    const prebook = load('prebook', x.context);
    await prebook(); await prebook();
    assert.equal(x.requests.length, 1); assert.ok(!x.events.includes('travellerStep'));
    x.elements.acceptChange.checked = true; await prebook();
    assert.equal(x.requests.length, 2); assert.ok(x.events.includes('travellerStep'));
});
test('actual guest generator creates one flat entry per adult and child across rooms', () => {
    const x = setup([]);
    x.context.state.rooms = [{ adults: 2, children: 1, childrenAges: [0] }, { adults: 1, children: 1, childrenAges: [8] }];
    const guests = load('guestCount', x.context)();
    assert.equal(guests.length, 5);
    assert.deepEqual(Array.from(guests, g => [g.room, g.type, g.age]), [[1, 'Adult', ''], [1, 'Adult', ''], [1, 'Child', 0], [2, 'Adult', ''], [2, 'Child', 8]]);
    load('renderTravellers', x.context)({});
    const html = x.elements.travellers.innerHTML;
    assert.equal((html.match(/class="panel guest"/g) || []).length, 5);
    assert.equal((html.match(/value="0" required/g) || []).length, 1);
    assert.match(html, /name="lead-2"[^>]*checked/);
});
test('a further price change invalidates an earlier checkbox acceptance', async () => {
    const x = setup([{ priceChanged: true, sellingPrice: 120 }, { priceChanged: true, sellingPrice: 140 }]);
    const prebook = load('prebook', x.context); await prebook(); x.elements.acceptChange.checked = true; await prebook();
    assert.equal(x.elements.acceptChange.checked, false); assert.ok(!x.events.includes('travellerStep'));
});
test('cancellation-only change requires review even without a changed fare', async () => {
    const x = setup([{ cancellationPolicyChanged: true, cancellationPolicy: 'New policy' }]);
    await load('prebook', x.context)();
    assert.equal(x.elements.policy.textContent, 'New policy'); assert.ok(!x.events.includes('travellerStep'));
});
test('failed booking stops polling and passes distinct reference and booking ID', async () => {
    const x = setup([{ bookingStatus: 'Failed' }]); x.context.state.booking = { bookingId: 17, bookingReference: 'REF-1' };
    await load('checkStatus', x.context)();
    assert.equal(x.requests[0][0], 'hotels/booking-detail');
    assert.deepEqual(JSON.parse(x.requests[0][1].body), { endUserIp: '103.120.45.10', bookingId: 17 });
    assert.ok(!x.events.some(v => typeof v === 'number')); assert.equal(x.elements.bookingHeading.textContent, 'Booking Failed');
});
test('unconfirmed does not accidentally match confirmed; pending polling is bounded', async () => {
    const x = setup([{ bookingStatus: 'Unconfirmed' }, { bookingStatus: 'Pending' }]);
    x.context.state.booking = { bookingId: 17 }; const check = load('checkStatus', x.context); await check();
    assert.ok(x.events.includes(120000)); assert.equal(x.elements.bookingHeading?.textContent, 'Confirmation still pending');
    x.context.state.statusChecks = 9; x.events.length = 0; await check();
    assert.equal(x.elements.bookingHeading.textContent, 'Confirmation still pending'); assert.equal(x.events.length, 0);
});

test('confirmed booking shows confirmation and unlocks voucher', async () => {
    const x = setup([{ hotelBookingStatus: 'Confirmed', responseStatus:1, error:{errorCode:0}, confirmationNo: 'CONF-17' }]);
    x.context.state.booking = { bookingId: 17, bookingReference: 'REF-1' };
    let shown = false, renders = 0;
    x.elements.voucherButton = { classList: { remove: () => shown = true, add() {} } };
    x.context.renderBookingDetails = () => renders++;
    await load('checkStatus', x.context)();
    assert.equal(x.elements.bookingHeading.textContent, 'Booking confirmed');
    assert.equal(shown, true); assert.equal(renders, 1);
    assert.equal(x.context.state.booking.confirmationNo, 'CONF-17');
    assert.equal(x.elements.refreshBooking.disabled, false);
});

test('booking details escape supplier text and separate requested stay from returned details', () => {
    const x = setup([]);
    x.context.HotelExplorer = require('../ALNASA.PORTAL.UI/Content/app/js/hotelExplorer.js');
    x.context.state.booking = { bookingReference: 'REF-1', hotelName: '<script>unsafe</script>', hotelRoomsDetails: [{ roomName: 'Twin', hotelPassenger: [{ firstName: 'Child', lastName: 'Test', paxType: 2, age: 0 }] }] };
    x.context.state.bookingSummary = { hotelName: 'Requested hotel', checkIn: '2026-12-01', checkOut: '2026-12-02', rooms: [{ adults: 1, children: 1 }], guests: [{ roomNo: 1, name: 'Guest Test', lead: true }] };
    load('renderBookingDetails', x.context)();
    const html = x.elements.bookingDetails.innerHTML;
    assert.match(html, /&lt;script&gt;/); assert.doesNotMatch(html, /<script>/);
    assert.match(html, /Age 0/); assert.match(html, /Your submitted stay/);
    assert.match(html, /Awaiting booking details/); assert.match(html, /REF-1/);
});

test('supplier credential failure preserves confirmed booking and voucher without polling', async () => {
    const x = setup([{ bookingId: 0, voucherStatus: false, confirmationNo: null, tboResponses: [{ body: { GetBookingDetailResult: { ResponseStatus: 4, Error: { ErrorCode: 6, ErrorMessage: 'Invalid Login Credentials' } } } }] }]);
    x.context.state.booking = { bookingId: 17, bookingRefNo: 'REF-17', confirmationNo: 'CONF-17', hotelBookingStatus: 'Confirmed', responseStatus: 1, error: { errorCode: 0 }, voucherStatus: true };
    await load('checkStatus', x.context)();
    assert.equal(x.context.state.booking.bookingId, 17);
    assert.equal(x.context.state.booking.confirmationNo, 'CONF-17');
    assert.equal(x.context.state.booking.voucherStatus, true);
    assert.equal(x.elements.bookingHeading.textContent, 'Booking confirmed');
    assert.match(x.elements.bookingText.textContent, /remains confirmed/);
    assert.ok(!x.events.some(v => typeof v === 'number'));
});

test('success popup opens only once and uses text for supplier references', () => {
    const x = setup([]); let opens = 0;
    x.context.state.booking = { bookingId: 17, bookingRefNo: '<reference>', confirmationNo: 'CONF-17' };
    x.elements.bookingSuccess = { showModal: () => opens++, close() {} };
    x.context.window.matchMedia = () => ({ matches: true });
    const showSuccess = load('showBookingSuccess', x.context);
    showSuccess(); showSuccess();
    assert.equal(opens, 1);
    assert.equal(x.elements.successReference.textContent, '<reference>');
    assert.equal(x.elements.successConfirmation.textContent, 'CONF-17');
});

for (const confirmed of [false, true]) {
    test(`502 lookup preserves booking and does not report failure (confirmed=${confirmed})`, async () => {
        const x = setup([]);
        const booking = { bookingId: 17, bookingRefNo: 'REF-17', ...(confirmed ? { hotelBookingStatus: 'Confirmed', responseStatus: 1, error: { errorCode: 0 }, voucherStatus: true } : {}) };
        x.context.state.booking = booking;
        let payload;
        x.context.request = async (url, options) => { payload = JSON.parse(options.body); throw Object.assign(new Error('Bad Gateway'), { httpStatus: 502 }); };
        await load('checkStatus', x.context)();
        assert.deepEqual(payload, { endUserIp: '103.120.45.10', bookingId: 17 });
        assert.equal(x.context.state.booking, booking);
        assert.equal(x.elements.bookingHeading.textContent, confirmed ? 'Booking confirmed' : 'Unable to fetch booking status');
        assert.match(x.elements.bookingText.textContent, /Unable to fetch booking status right now/);
        assert.equal(x.elements.refreshBooking.disabled, false);
        assert.ok(!x.events.includes('celebration'));
    });
}

test('lookup rooms array takes precedence over legacy rooms and escapes guest values', () => {
    const x = setup([]);
    x.context.HotelExplorer = require('../ALNASA.PORTAL.UI/Content/app/js/hotelExplorer.js');
    x.context.state.booking = { hotelRoomsDetails: [], rooms: [{ roomName: 'Deluxe', passengers: [{ firstName: '<Guest>', lastName: 'Test', paxType: 1 }] }, { roomName: 'Twin', hotelPassenger: [] }] };
    load('renderBookingDetails', x.context)();
    assert.match(x.elements.bookingDetails.innerHTML, /Deluxe/);
    assert.match(x.elements.bookingDetails.innerHTML, /Twin/);
    assert.match(x.elements.bookingDetails.innerHTML, /&lt;Guest&gt;/);
    assert.doesNotMatch(x.elements.bookingDetails.innerHTML, /<Guest>/);
});
