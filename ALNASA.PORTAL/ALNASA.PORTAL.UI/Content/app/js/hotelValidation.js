(function (root) {
    'use strict';
    const truth = v => v === true || v === 1 || String(v).toLowerCase() === 'true';
    function rules(response) {
        const nodes = [];
        function visit(value) {
            if (!value || typeof value !== 'object') return;
            nodes.push(value);
            Object.values(value).forEach(visit);
        }
        visit(response);
        function values(names) {
            const keys = names.map(x => x.toLowerCase());
            return nodes.flatMap(n => Object.keys(n).filter(k => keys.includes(k.trim().toLowerCase())).map(k => n[k]));
        }
        const required = (...names) => values(names).some(truth);
        const allowed = (...names) => { const v = values(names); return v.length > 0 && v.every(truth); };
        const counts = (...names) => values(names).map(Number).filter(x => Number.isInteger(x) && x > 0);
        return {
            pan: required('PanMandatory', 'isPanMandatory', 'panRequired', 'requiresPan'),
            panCount: Math.max(0, ...counts('PanCountRequired')),
            corporate: required('CorporateBookingsEnabled') && allowed('CorporateBokingAllowed', 'CorporateBookingAllowed'),
            sameName: allowed('SamePaxNameAllowed'), spaces: allowed('SpaceAllowed'),
            special: allowed('SpecialCharAllowed'), charLimit: required('CharLimit'),
            min: Math.max(0, ...counts('PaxNameMinLength')),
            max: Math.min(Infinity, ...counts('PaxNameMaxLength')),
            packageFare: required('PackageFare', 'IsPackageFare', 'PackageDetailsMandatory', 'IsPackageDetailsMandatory'),
            arrival: required('PackageDetailsMandatory', 'IsPackageDetailsMandatory'),
            departure: required('DepartureDetailsMandatory', 'IsDepartureDetailsMandatory'),
            gst: allowed('GSTAllowed'),
            passport: required('passportRequired', 'requiresPassport', 'isPassportMandatory', 'PassportMandatory')
        };
    }

    function stayDates(checkIn, checkOut, now = new Date()) {
        function parse(value) {
            if (typeof value !== 'string' || !/^\d{4}-\d{2}-\d{2}$/.test(value)) return null;
            const [year, month, day] = value.split('-').map(Number);
            const date = new Date(year, month - 1, day);
            return date.getFullYear() === year && date.getMonth() === month - 1 && date.getDate() === day ? date : null;
        }
        const start = parse(checkIn), end = parse(checkOut);
        if (!start || !end) throw Error('Select valid check-in and check-out dates.');
        const today = new Date(now.getFullYear(), now.getMonth(), now.getDate());
        if (start < today) throw Error('Check-in cannot be in the past. Select today or a future date and search again.');
        if (end <= start) throw Error('Check-out must be after check-in.');
    }

    function occupancy(rooms) {
        if (!Array.isArray(rooms) || !rooms.length) throw Error('Select at least one room.');
        if (rooms.length > 6) throw Error('Maximum 6 rooms are allowed per search.');
        return rooms.map((r, index) => {
            if (!Number.isInteger(r.adults) || r.adults < 1 || r.adults > 8 || !Number.isInteger(r.children) || r.children < 0 || r.children > 4)
                throw Error('Room ' + (index + 1) + ': select 1-8 adults and 0-4 children.');
            if (!Array.isArray(r.childrenAges) || r.childrenAges.length !== r.children || r.childrenAges.some(age => !Number.isInteger(age) || age < 0 || age > 17))
                throw Error('Room ' + (index + 1) + ': enter a whole-number age (0–17) for every child.');
            return { adults: r.adults, children: r.children, childrenAges: r.childrenAges.slice() };
        });
    }

    function roomPassengers(passengers, rooms) {
        occupancy(rooms);
        if (passengers.some(p => !Number.isInteger(p.roomNo) || p.roomNo < 1 || p.roomNo > rooms.length || ![1, 2].includes(p.paxType)))
            throw Error('Passenger room assignment is invalid. Search again.');
        return rooms.map((room, index) => {
            const guests = passengers.filter(p => p.roomNo === index + 1);
            const children = guests.filter(p => p.paxType === 2);
            if (guests.filter(p => p.paxType === 1).length !== room.adults || children.length !== room.children || children.some((p, i) => p.age !== room.childrenAges[i]))
                throw Error('Room ' + (index + 1) + ': passengers and child ages must match the search. Search again to change occupancy.');
            return guests;
        });
    }

    function nationality(nationality, country) {
        if (!/^[A-Z]{2}$/.test(nationality)) throw Error('Select a valid two-letter nationality.');
        if (nationality !== 'IN' && !country) throw Error('Destination country is missing. Please select the city again.');
        if (country && country.toUpperCase() !== 'IN' && nationality !== 'IN') throw Error('Only Indian nationality is supported for international destinations.');
    }

    function validate(passengers, r, corporate, allowPanAtVoucher) {
        allowPanAtVoucher = allowPanAtVoucher === true;
        if (corporate && !r.corporate) throw Error('Corporate booking is not allowed for this rate.');
        const names = new Set(), pans = new Set();
        passengers.forEach((p, i) => {
            const label = 'Passenger ' + (i + 1) + ': ';
            [p.firstName, p.lastName].forEach(name => {
                if (!name) throw Error(label + 'first and last names are required.');
                const minimum = Math.max(2,r.charLimit?r.min:2), maximum = Math.min(25,r.charLimit?r.max:25);
                if(name.length<minimum || name.length>maximum)throw Error(label+'first and last name length must be '+minimum+' to '+maximum+' characters.');
                if (!r.spaces && /\s/.test(name)) throw Error(label + 'spaces are not allowed in first or last name.');
                if (/[^\p{L}\p{M}\s]/u.test(name)) throw Error(label + 'special characters are not allowed in first or last name.');
                if (r.charLimit && (name.length < r.min || name.length > r.max)) throw Error(label + 'name length must meet the hotel limits (' + r.min + ' to ' + (Number.isFinite(r.max) ? r.max : 'unlimited') + ').');
            });
            const name = [p.firstName, p.middleName, p.lastName].filter(Boolean).join(' ').replace(/\s+/g, ' ').toLowerCase();
            if (!r.sameName && names.has(name)) throw Error('Passenger names must be different for this rate.');
            names.add(name);
            if (!corporate && !r.pan && !r.panCount) delete p.pan;
            if (p.pan) {
                p.pan = p.pan.toUpperCase();
                if (!/^[A-Z]{3}[PCHABGJLFT][A-Z][0-9]{4}[A-Z]$/.test(p.pan)) throw Error(label + 'enter a valid PAN (10 characters; 4th character must be P, C, H, A, B, G, J, L, F, or T).');
                if (corporate && p.pan[3] === 'P') throw Error(label + 'enter the corporate customer PAN (4th letter C/H/A/B/G/J/L/F/T), not an individual PAN (P).');
                if (!corporate && p.pan[3] !== 'P') throw Error(r.corporate ? (label + 'corporate PAN requires Corporate customer booking to be selected.') : (label + 'corporate PAN is not allowed for this offer. Enter a valid Personal PAN (4th character P).'));
                pans.add(p.pan);
            }
        });
        if(corporate){if(pans.size!==1)throw Error('Provide one corporate customer PAN.');const pan=[...pans][0];passengers.forEach(p=>delete p.pan);if(passengers[0])passengers[0].pan=pan;}
        const count = corporate?1:(allowPanAtVoucher?0:Math.max(r.panCount, r.pan ? 1 : 0));
        if (pans.size < count) throw Error('Provide at least ' + count + ' unique PAN number(s) for this booking.');
        if(!corporate && !allowPanAtVoucher && r.pan && passengers.some(p=>!p.pan))throw Error('PAN is mandatory for every passenger on this offer.');
    }

    const gstFields = ['GSTCompanyAddress', 'GSTCompanyContactNumber', 'GSTCompanyName', 'GSTNumber', 'GSTCompanyEmail'];
    function input(cls, label, type) {
        return '<div><label>' + label + '</label><input class="' + cls + '" type="' + (type || 'text') + '"/></div>';
    }

    function transportForm(kind) {
        const hoursOptions = Array.from({ length: 24 }, (_, i) => `<option value="${String(i).padStart(2, '0')}">${String(i).padStart(2, '0')}</option>`).join('');
        const minutesOptions = Array.from({ length: 60 }, (_, i) => `<option value="${String(i).padStart(2, '0')}">${String(i).padStart(2, '0')}</option>`).join('');
        const today = new Date().toISOString().split('T')[0];

        return `
        <div class="panel" id="${kind}Transport" style="margin-top:16px;">
            <h3 style="margin-top:0; color:#1769aa;"><i class="fa fa-plane"></i> ${kind} Details:</h3>
            <div style="margin-bottom:10px;">
                <label style="display:inline-block; margin-right:15px;">
                    <input type="radio" name="${kind.toLowerCase()}Mode" value="flight" checked style="width:auto"/> Arriving by flight
                </label>
                <label style="display:inline-block;">
                    <input type="radio" name="${kind.toLowerCase()}Mode" value="surface" style="width:auto"/> Arriving by surface
                </label>
            </div>
            <div class="grid">
                <div>
                    <label>Flight No</label>
                    <input class="transportId" placeholder="e.g. AI-202" />
                </div>
                <div>
                    <label>Date</label>
                    <input class="transportDate" type="date" value="${today}" />
                </div>
                <div>
                    <label>Time</label>
                    <div style="display:flex; gap:5px;">
                        <select class="transportHour">${hoursOptions}</select>
                        <select class="transportMinute">${minutesOptions}</select>
                    </div>
                </div>
            </div>
        </div>`;
    }

    function specialRequestsAndRemarks() {
        return `
        <!-- Special Requests Box -->
        <div class="panel" style="margin-top:16px;">
            <h3 style="margin-top:0; color:#1769aa;"><i class="fa fa-bell-o"></i> Special Requests</h3>
            <p style="color:#d9534f; font-size:13px; font-weight:bold; margin-bottom:8px;">
                Please note: <span style="font-weight:normal;">These remarks are for internal reference only. For any special request please email to <strong>ops1@tbo.com</strong> for international booking and to <strong>ops3@tbo.com</strong> for domestic booking.</span>
            </p>
            <label style="font-weight:bold; margin-bottom:4px; display:block;">Enter Special Request</label>
            <textarea id="txtSpecialRequest" rows="3" class="form-control" style="width:100%; border:1px solid #b9c5d6; border-radius:5px; padding:10px;" placeholder="Type special requests here..."></textarea>
            <p style="color:#d9534f; font-size:12px; margin-top:6px; margin-bottom:0;">
                <strong>Note:</strong> For any additional services, Applicable Charges will be paid directly at hotel.
            </p>
        </div>

        <!-- Remarks Box -->
        <div class="panel" style="margin-top:16px;">
            <h3 style="margin-top:0; color:#1769aa;"><i class="fa fa-edit"></i> Remarks</h3>
            <label style="font-weight:bold; margin-bottom:4px; display:block;">Enter Remark:</label>
            <textarea id="txtBookingRemark" rows="3" class="form-control" style="width:100%; border:1px solid #b9c5d6; border-radius:5px; padding:10px;" placeholder="Type booking remarks here..."></textarea>
        </div>`;
    }

    function render(response, container) {
        const r = rules(response);
        container.querySelectorAll('.guest').forEach(el => {
            el.querySelectorAll('.pan').forEach(x => x.parentElement.remove());
            el.insertAdjacentHTML('beforeend', ((r.pan || r.panCount > 0) ? '<div class="grid panRow">' + input('pan', 'Guest PAN (enter at voucher step if you choose Hold)') + '</div>' : '') +
                (r.gst ? '<fieldset class="gstFields hide"><legend>Corporate customer GST (optional)</legend><div class="grid">' + gstFields.map(f => input(f, f.replace(/^GST/, 'GST ').replace(/([a-z])([A-Z])/g, '$1 $2'), f === 'GSTCompanyEmail' ? 'email' : 'text')).join('') + '</div></fieldset>' : ''));
        });

        // Always render Trip Details (Arrival & Departure) + Special Requests + Remarks
        container.insertAdjacentHTML('beforeend',
            transportForm('Arrival') +
            transportForm('Departure') +
            specialRequestsAndRemarks()
        );

        container.insertAdjacentHTML('afterbegin', '<p>Enter guest names exactly as on their official ID/PAN. ' + (r.pan || r.panCount ? 'This rate requires guest PAN details. If you choose an eligible Hold, provide the PAN when generating its voucher.' : 'PAN is not required for this domestic/standard rate.') + '</p>' +
            (r.corporate ? '<label><input id="isCorporate" type="checkbox" style="width:auto"/> Corporate customer booking</label><div id="corporatePanBox" class="hide" style="margin:8px 0 12px"><label>Corporate Customer PAN *</label><input id="corporatePan" maxlength="10" placeholder="Enter 10-character company PAN (e.g. AAACA1234A)"/><small style="display:block;color:#667085;margin-top:4px">Only one corporate company PAN is required. Agency, TBO and individual (4th letter P) PANs are not accepted.</small></div>' : ''));

        const corporate = container.querySelector('#isCorporate');
        if (corporate) corporate.onchange = () => {
            const on = corporate.checked;
            container.querySelectorAll('.gstFields').forEach(x => x.classList.toggle('hide', !on));
            const corpPanBox = container.querySelector('#corporatePanBox');
            if (corpPanBox) corpPanBox.classList.toggle('hide', !on);
            container.querySelectorAll('.guest .panRow').forEach(x => x.classList.toggle('hide', on));
        };
        return r;
    }

    function transportDetails(container, kind, required) {
        if (!required) return null;
        const section = container.querySelector('#' + kind + 'Transport');
        const value = selector => section?.querySelector(selector)?.value?.trim() || '';
        const mode = section?.querySelector('input[name="' + kind.toLowerCase() + 'Mode"]:checked')?.value;
        const explicitType = value('.transportType');
        const transportType = explicitType !== '' ? Number(explicitType) : mode === 'surface' ? 1 : 0;
        const transportInfoId = value('.transportId');
        let time = value('.transportTime');
        if (!time) {
            const date = value('.transportDate');
            const hour = value('.transportHour');
            const minute = value('.transportMinute');
            if (date && hour && minute) time = date + 'T' + hour + ':' + minute;
        }
        if (!transportInfoId || ![0, 1].includes(transportType) || !/^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}(?::\d{2})?$/.test(time))
            throw Error(kind.toLowerCase() + ' transport details are required.');
        const key = kind.toLowerCase() + 'TransportType';
        return { [key]: transportType, transportInfoId, time: time.length === 16 ? time + ':00' : time };
    }

    function bookingFields(passengers, r, container, isVoucherBooking) {
        let corporate = !!container.querySelector('#isCorporate')?.checked;
        if (!corporate && r.corporate && passengers.some(p => p.pan && /^[A-Z]{3}[CHABGJLFT][A-Z][0-9]{4}[A-Z]$/i.test(p.pan.trim()))) {
            corporate = true;
            const corpPan = passengers.map(p => (p.pan || '').trim().toUpperCase()).find(pan => /^[A-Z]{3}[CHABGJLFT]/.test(pan));
            passengers.forEach(p => { delete p.pan; });
            if (passengers[0] && corpPan) passengers[0].pan = corpPan;
        } else if (corporate) {
            const corpPan = (container.querySelector('#corporatePan')?.value || '').trim().toUpperCase();
            passengers.forEach(p => { delete p.pan; });
            if (passengers[0] && corpPan) passengers[0].pan = corpPan;
        }
        validate(passengers, r, corporate, isVoucherBooking === false);
        const result = {
            isCorporate: corporate,
            isPackageFare: r.packageFare,
            isPackageDetailsMandatory: r.arrival,
            endUserIp: root.__HOTEL_END_USER_IP__ || ''
        };

        const arrivalTransport = transportDetails(container, 'Arrival', r.arrival);
        const departureTransport = transportDetails(container, 'Departure', r.departure);
        if (arrivalTransport) result.arrivalTransport = arrivalTransport;
        if (departureTransport) result.departureTransport = departureTransport;

        container.querySelectorAll('.guest').forEach((el, i) => {
            if (!corporate || !r.gst) return;
            const gst = gstFields.map(f => el.querySelector('.' + f).value.trim());
            if (!gst.some(Boolean)) return;
            if (gst.some(v => !v)) throw Error('Complete all GST details for passenger ' + (i + 1) + ', or leave all blank.');
            if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(gst[4])) throw Error('Enter a valid GST company email.');
            gstFields.forEach((f, j) => { passengers[i][f.replace(/^GST/, 'gst')] = gst[j]; });
        });

        return result;
    }

    const api = { rules, nationality, validate, render, bookingFields, gstFields, occupancy, roomPassengers, stayDates };
    if (typeof module !== 'undefined' && module.exports) module.exports = api;
    else root.HotelValidation = api;
})(typeof window !== 'undefined' ? window : globalThis);
