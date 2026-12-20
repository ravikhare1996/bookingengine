(function (root) {
    'use strict';
    const get = (o, key) => o?.[key] ?? o?.[key[0].toUpperCase() + key.slice(1)] ?? (key === 'gstin' ? o?.GSTIN : undefined);
    const pick = (o, keys) => Object.fromEntries(keys.map(k => [k, get(o, k)]).filter(x => x[1] != null));
    const roomMoney = 'roomRate extraAdult extraChild extraCharges discount tax payments refund amountInclTax'.split(' ');
    const totalMoney = 'totalRoomPriceExclTax totalDiscount refund totalExtraCharges totalTax totalAmountInclTax totalPaidAmount payAtHotel'.split(' ');
    function roomValues(room) {
        const price = get(room, 'priceBreakUp'), base = get(room, 'baseCurrencyPrice');
        // Read explicit supplied amounts only. An offered/published price does not establish payments or refunds.
        const result = {};
        roomMoney.forEach(k => { result[k] = get(room, k) ?? get(price, k); });
        result.roomRate ??= get(base, 'roomPrice');
        result.tax ??= get(price, 'roomTax') ?? get(base, 'tax');
        result.extraAdult ??= get(price, 'roomExtraGuestCharges') ?? get(base, 'extraGuestCharge');
        result.extraChild ??= get(price, 'roomChildCharges') ?? get(base, 'childCharge');
        result.extraCharges ??= get(base, 'otherCharges');
        result.discount ??= get(base, 'discount');
        return result;
    }
    function stayDay(value) {
        if (typeof value !== 'string' || !/^\d{4}-\d{2}-\d{2}(?:$|T)/.test(value)) return NaN;
        const date = value.slice(0, 10), time = Date.parse(date + 'T00:00:00Z');
        return Number.isFinite(time) && new Date(time).toISOString().slice(0, 10) === date ? time : NaN;
    }
    function build(state) {
        const booking = state.booking || {}, invoice = get(booking, 'invoice') || booking;
        const summary = state.bookingSummary || {}, selected = state.selected?.hotel || {};
        const bookedRooms = get(booking, 'rooms') || get(booking, 'hotelRoomsDetails') || [];
        const passengers = Array.isArray(bookedRooms) ? bookedRooms.flatMap(r => get(r, 'hotelPassenger') || get(r, 'passengers') || []).filter(Boolean) : [];
        const hotel = get(invoice, 'hotel') || {};
        const guest = get(invoice, 'primaryGuest') || passengers.find(p => get(p, 'leadPassenger') === true) || state.leadGuest || {};
        const details = get(invoice, 'bookingDetails') || {};
        const currency = get(invoice, 'currency') || get(booking, 'currency') || state.selected?.expectedCurrency;
        const rows = get(invoice, 'roomBreakup') || bookedRooms;
        const currencies = [currency, ...(Array.isArray(rows) ? rows.flatMap(r => [get(r, 'currency'), get(get(r, 'priceBreakUp'), 'currencyCode'), get(get(r, 'baseCurrencyPrice'), 'currencyCode')]) : [])];
        if (currencies.some(c => c && String(c).toUpperCase() !== 'INR')) throw Error('Hotel invoice downloads require INR amounts.');
        const payload = pick(invoice, ['invoiceTitle', 'invoiceNumber', 'bookingDate', 'footerText', 'cancellationPolicy']);
        payload.invoiceNumber ??= get(booking, 'invoiceNumber') || get(booking, 'invoiceNo');
        payload.bookingDate ??= get(booking, 'bookingDate');
        payload.cancellationPolicy ??= get(booking, 'cancellationPolicy');
        const presentation=root.HotelRatePresentation;
        if(presentation && Array.isArray(bookedRooms)){
            const schedule=bookedRooms.flatMap((r,i)=>presentation.cancellationSchedule(get(r,'cancelPolicies')||get(r,'cancellationPolicies')||[],currency).map(v=>'Room '+(i+1)+': '+v));
            if(schedule.length)payload.cancellationPolicy=[payload.cancellationPolicy,...schedule].filter(Boolean).join('\n');
            const supplements=bookedRooms.flatMap((r,i)=>(get(r,'supplements')||[]).flat(Infinity).map(v=>'Room '+(i+1)+': '+[get(v,'description'),get(v,'currency'),get(v,'price'),get(v,'type')].filter(x=>x!=null&&x!=='').join(' ')));
            if(supplements.length)payload.footerText=[payload.footerText,'Supplements (supplier currency and payment type):',...supplements].filter(Boolean).join('\n');
        }
        payload.reservationNo = get(invoice, 'reservationNo') || get(booking, 'bookingRefNo') || get(booking, 'bookingReferenceNo') || get(booking, 'bookingReference');
        payload.hotel = { ...pick(hotel, ['name', 'address', 'phone', 'email', 'website']) };
        payload.hotel.name ||= get(booking, 'hotelName') || get(selected, 'hotelName') || get(selected, 'name') || summary.hotelName;
        payload.hotel.address ??= get(booking, 'hotelAddress') || [get(booking, 'addressLine1'), get(booking, 'addressLine2')].filter(Boolean).join(', ') || get(selected, 'address');
        payload.primaryGuest = pick(guest, ['name', 'phone', 'email', 'address', 'guestNote', 'companyName', 'gstin']);
        payload.primaryGuest.name ||= ['title', 'firstName', 'middleName', 'lastName'].map(k => get(guest, k)).filter(Boolean).join(' ') || summary.guests?.find(g => g.lead)?.name;
        payload.primaryGuest.phone ??= get(guest, 'phoneno');
        payload.primaryGuest.companyName ??= get(guest, 'gstCompanyName');
        payload.primaryGuest.gstin ??= get(guest, 'gstNumber');
        payload.bookingDetails = pick(details, ['checkInDate', 'checkInTime', 'checkOutDate', 'checkOutTime', 'nights', 'roomSummary', 'paxSummary']);
        payload.bookingDetails.checkInDate ??= get(booking, 'checkInDate') || get(booking, 'checkIn') || summary.checkIn;
        payload.bookingDetails.checkOutDate ??= get(booking, 'checkOutDate') || get(booking, 'checkOut') || summary.checkOut;
        payload.bookingDetails.checkInTime ??= get(booking, 'checkInTime');
        payload.bookingDetails.checkOutTime ??= get(booking, 'checkOutTime');
        payload.bookingDetails.nights ??= get(booking, 'nights');
        // The backend derives nights from calendar dates. Do not send a guessed duration.
        for (const key of ['checkInDate', 'checkOutDate']) {
            const value = payload.bookingDetails[key];
            if (Number.isFinite(stayDay(value))) payload.bookingDetails[key] = value.slice(0, 10);
        }
        if (!payload.bookingDetails.roomSummary && Array.isArray(rows)) {
            const names = rows.map(r => get(r, 'roomType') || get(r, 'roomTypeName') || get(r, 'roomName') || get(r, 'verifiedRoomName'));
            if (names.length && names.every(n => typeof n === 'string' && n.trim())) payload.bookingDetails.roomSummary = names.join(', ');
        }
        const occupancy = Array.isArray(bookedRooms) && bookedRooms.length ? bookedRooms.map(r => ({ adults: get(r, 'adultCount'), children: get(r, 'childCount') })) : summary.rooms;
        if (!payload.bookingDetails.paxSummary && Array.isArray(occupancy) && occupancy.length && occupancy.every(r => Number.isInteger(r.adults) && r.adults >= 0 && Number.isInteger(r.children) && r.children >= 0)) {
            payload.bookingDetails.paxSummary = occupancy.reduce((n, r) => n + r.adults, 0) + ' adults, ' + occupancy.reduce((n, r) => n + r.children, 0) + ' children';
        }
        const missing = [];
        for (const [key, value] of [['reservationNo', payload.reservationNo], ['hotel.name', payload.hotel.name], ['primaryGuest.name', payload.primaryGuest.name]]) {
            if (typeof value !== 'string' || !value.trim()) missing.push(key);
        }
        const validStay = stayDay(payload.bookingDetails.checkOutDate) > stayDay(payload.bookingDetails.checkInDate);
        if (!Number.isInteger(payload.bookingDetails.nights) || payload.bookingDetails.nights < 1) {
            if (validStay) delete payload.bookingDetails.nights;
            else missing.push('bookingDetails (valid check-in/check-out dates or nights)');
        }
        const amounts = (source, keys, label) => {
            const result = {};
            keys.forEach(k => {
                const v = get(source, k);
                if (v == null) return; // Unknown amounts are omitted; an actual zero is preserved.
                if (typeof v !== 'number' || !Number.isFinite(v)) missing.push(label + '.' + k);
                else result[k] = v;
            });
            return result;
        };
        if (!Array.isArray(rows) || !rows.length || rows.length > 200 || rows.some(r => !r || typeof r !== 'object' || Array.isArray(r))) missing.push('roomBreakup (1–200 rooms)');
        else payload.roomBreakup = rows.map((r, i) => ({ ...pick({ roomName: get(r, 'roomName'), roomType: get(r, 'roomType') || get(r, 'roomTypeName') || get(r, 'verifiedRoomName') }, ['roomName', 'roomType']), ...amounts(roomValues(r), roomMoney, 'roomBreakup[' + i + ']') }));
        const totals = amounts(get(invoice, 'totals') || booking, totalMoney, 'totals');
        if (typeof get(booking, 'totalFare') === 'number') totals.totalAmountInclTax=get(booking, 'totalFare');
        if (Object.keys(totals).length) payload.totals = totals;
        if (missing.length) throw Error('Invoice details are missing or invalid: ' + missing.join(', '));
        return payload;
    }
    function structure(value, depth = 0) {
        if (value == null) return 'null';
        if (Array.isArray(value)) return value.length ? [structure(value[0], depth + 1)] : [];
        if (typeof value !== 'object') return typeof value;
        if (depth > 3) return 'object';
        return Object.fromEntries(Object.entries(value).map(([k, v]) => [k, structure(v, depth + 1)]));
    }
    async function bookingForInvoice(state, request, contract, ip) {
        const selected = { ...state.booking };
        const query = contract.lookup(selected, ip, state.leadGuest);
        const response = await request('hotels/booking-detail', { method: 'POST', body: JSON.stringify(query) });
        const booking = get(response, 'getBookingDetailResult') || response;
        if(get(booking,'voucherStatus')===false)throw Error('Generate the supplier voucher before downloading it.');
        const error = contract.detailError(booking);
        if (error) throw Error('Unable to load invoice booking details: ' + error);
        const returnedId = get(booking, 'bookingId');
        if (query.bookingId && returnedId != null && String(returnedId) !== String(query.bookingId)) {
            throw Error('Booking-details returned a different booking ID. Invoice download stopped.');
        }
        // Only identifiers may fall back to the selected record. Stay, guests and money must come from this lookup.
        const fresh = { ...booking };
        if (!get(fresh, 'reservationNo') && !get(fresh, 'bookingRefNo') && !get(fresh, 'bookingReferenceNo') && !get(fresh, 'bookingReference')) {
            fresh.reservationNo = get(selected, 'reservationNo') || get(selected, 'bookingRefNo') || get(selected, 'bookingReferenceNo') || get(selected, 'bookingReference');
        }
        try { build({ booking: fresh }); }
        catch (error) {
            const diagnostic = 'POST /api/hotels/booking-detail returned incomplete invoice details. ' + error.message +
                '\nResponse field structure (types only): ' + JSON.stringify(structure(response));
            throw Error(diagnostic);
        }
        return { booking: fresh };
    }
    function filename(disposition, reservation) {
        const extended = /(?:^|;)\s*filename\*\s*=\s*(?:"([^"]*)"|([^;]*))/i.exec(disposition || '');
        let name;
        if (extended) {
            const encoded = /^UTF-8'[^']*'(.*)$/i.exec((extended[1] ?? extended[2] ?? '').trim());
            if (encoded) try { name = decodeURIComponent(encoded[1]); } catch (_) { /* Fall back to filename. */ }
        }
        if (!name) {
            const basic = /(?:^|;)\s*filename\s*=\s*(?:"([^"]*)"|([^;]*))/i.exec(disposition || '');
            name = basic && (basic[1] ?? basic[2] ?? '').trim();
        }
        name = String(name || 'Hotel_Invoice_' + String(reservation).replace(/[^a-z0-9_-]/gi, '_') + '.pdf').replace(/[<>:"/\\|?*\x00-\x1f\x7f]/g, '_');
        return /\.pdf$/i.test(name) ? name : name + '.pdf';
    }
    async function problem(blob) {
        try {
            const p = JSON.parse(await blob.text());
            return [p.title, p.detail, ...Object.values(p.errors || {}).flat()].filter(v => typeof v === 'string' && v.trim()).join('\n');
        } catch (_) { return ''; }
    }
    async function download(button, state, request, message, loadBooking) {
        if (button.disabled) return;
        const label = button.textContent;
        button.disabled = true;
        button.textContent = 'Downloading...';
        try {
            const invoiceState = loadBooking ? await loadBooking() : state;
            const payload = build(invoiceState);
            const response = await request('HotelInvoice/generate', { method: 'POST', headers: { 'Content-Type': 'application/json', Accept: 'application/pdf' }, body: JSON.stringify(payload) }, true);
            const blob = response.blob;
            if (!response.ok) throw Error(await problem(blob) || 'Unable to download the hotel invoice. Please try again.');
            if (!/^application\/pdf(?:\s*;|$)/i.test(response.headers.get('Content-Type') || '') || !blob.size || !(await blob.slice(0, 5).text()).startsWith('%PDF-')) {
                throw Error(await problem(blob) || 'The server did not return a valid PDF. Please try again.');
            }
            const url = URL.createObjectURL(blob), link = document.createElement('a');
            try {
                link.href = url;
                link.download = filename(response.headers.get('Content-Disposition'), payload.reservationNo);
                document.body.appendChild(link);
                link.click();
            } finally {
                link.remove();
                setTimeout(() => URL.revokeObjectURL(url), 1000);
            }
            message('Hotel invoice download started.');
        } catch (error) {
            message(error instanceof TypeError || error.name === 'AbortError' ? 'Unable to download the hotel invoice. Check your connection and try again.' : error.message || 'Unable to download the hotel invoice. Please try again.', true);
        } finally {
            button.disabled = false;
            button.textContent = label;
        }
    }
    const api = { build, filename, problem, download, bookingForInvoice };
    if (typeof module !== 'undefined' && module.exports) module.exports = api;
    else root.HotelInvoice = api;
})(typeof window !== 'undefined' ? window : globalThis);
