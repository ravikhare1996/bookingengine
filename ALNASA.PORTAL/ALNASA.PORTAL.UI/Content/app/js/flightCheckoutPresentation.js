(function (root) {
    'use strict';
    const C = root.FlightBookingContract;
    const get = C.value;
    const escape = value => String(value ?? '').replace(/[&<>"']/g, c => ({ '&':'&amp;', '<':'&lt;', '>':'&gt;', '"':'&quot;', "'":'&#39;' }[c]));
    // Supplier timestamps are local airport times. Preserve their wall-clock value.
    function stamp(value) {
        const match = String(value || '').match(/^(\d{4})-(\d{2})-(\d{2})T(\d{2}):(\d{2})/);
        if (!match) return { time:'Not supplied', date:'' };
        const date = new Date(Date.UTC(+match[1], +match[2]-1, +match[3]));
        return { time:match[4]+':'+match[5], date:date.toLocaleDateString('en-GB',{day:'2-digit',month:'short',year:'numeric',timeZone:'UTC'}) };
    }
    function point(raw, direction) {
        const airport = get(raw,'airport') || {};
        return { code:get(airport,'airportCode') || '—', city:get(airport,'cityName') || '',
            airport:get(airport,'airportName') || '', terminal:get(airport,'terminal'),
            stamp:stamp(get(raw,direction === 'origin' ? 'depTime' : 'arrTime')) };
    }
    function journeys(data) {
        const shape = C.selection(data);
        const flights = shape.mode === 'separateReturn' ? [data.onwardFlight,data.returnFlight] : [data.FullFlightData];
        const result = [];
        flights.forEach((flight,flightIndex) => {
            const groups = get(flight,'segments') || [];
            groups.forEach((group,groupIndex) => {
                if (!Array.isArray(group) || !group.length) return;
                const label = shape.mode === 'separateReturn' ? (flightIndex ? 'Return' : 'Onward') : shape.mode === 'combinedReturn' ? (groupIndex ? 'Return' : 'Onward') : shape.mode === 'multicity' ? 'Flight '+(groupIndex+1) : 'Outbound';
                result.push({ label, segments:group.map(segment => {
                    const airline = get(segment,'airline') || {};
                    return { origin:point(get(segment,'origin') || {},'origin'), destination:point(get(segment,'destination') || {},'destination'),
                        airline:get(airline,'airlineName') || get(airline,'airlineCode') || 'Airline not supplied',
                        number:[get(airline,'airlineCode'),get(airline,'flightNumber')].filter(Boolean).join(' '),
                        duration:get(segment,'duration'), baggage:get(segment,'baggage'), cabinBaggage:get(segment,'cabinBaggage') };
                }) });
            });
        });
        return result;
    }
    const duration = minutes => Number.isFinite(Number(minutes)) && minutes != null ? Math.floor(Number(minutes)/60)+'h '+Number(minutes)%60+'m' : 'Duration not supplied';
    function render(data) {
        const items = journeys(data);
        const container = root.document.getElementById('modalItineraryContent');
        container.innerHTML = items.map(journey => '<section class="checkout-journey"><h3>'+escape(journey.label)+' <span>'+escape(journey.segments.length === 1 ? 'Non-stop' : (journey.segments.length-1)+' stop(s)')+'</span></h3>'+journey.segments.map((s,index) =>
            (index ? '<div class="checkout-connection">Connection at '+escape(s.origin.city || s.origin.code)+'</div>' : '')+
            '<div class="checkout-segment"><div class="checkout-airline"><strong>'+escape(s.airline)+'</strong><span>'+escape(s.number)+'</span></div>'+[s.origin,s.destination].map((p,i) => '<div class="checkout-point"><small>'+(i ? 'Arrival' : 'Departure')+'</small><strong>'+escape(p.stamp.time)+' <span>'+escape(p.code)+'</span></strong><span>'+escape(p.stamp.date)+'</span><span>'+escape(p.airport || p.city)+(p.terminal ? ' · Terminal '+escape(p.terminal) : '')+'</span></div>').join('')+'<div class="checkout-duration">'+escape(duration(s.duration))+'</div></div>').join('')+'</section>').join('') || '<p>Itinerary not supplied. Start a fresh flight search.</p>';
        const baggage = root.document.querySelector('#baggage .table-responsive');
        baggage.innerHTML = '<table class="baggage-table"><thead><tr><th>Flight / route</th><th>Check-in baggage</th><th>Cabin baggage</th></tr></thead><tbody>'+items.flatMap(j => j.segments.map(s => '<tr><td>'+escape(j.label+' · '+s.number+' · '+s.origin.code+' → '+s.destination.code)+'</td><td>'+escape(s.baggage || 'Not supplied')+'</td><td>'+escape(s.cabinBaggage || 'Not supplied')+'</td></tr>')).join('')+'</tbody></table><p class="checkout-note">Allowances shown are from the selected supplier itinerary. Additional services appear in each passenger card.</p>';
        const routes = items.map(j => j.segments[0].origin.code+' → '+j.segments.at(-1).destination.code);
        root.document.getElementById('modalHeaderRoute').textContent = 'Flight details · '+routes.join(' / ');
        const summary = root.document.getElementById('checkoutItinerary');
        summary.innerHTML = '<h2>Your itinerary</h2>'+items.map(j => '<div class="checkout-route"><strong>'+escape(j.label)+'</strong><span>'+escape(j.segments[0].origin.code+' → '+j.segments.at(-1).destination.code)+'</span><span>'+escape(j.segments[0].origin.stamp.date)+'</span><small>'+escape(j.segments.length === 1 ? 'Non-stop' : (j.segments.length-1)+' stop(s)')+'</small></div>').join('');
        return items;
    }
    function ruleText(source) {
        const result = [];
        function visit(node) {
            if (!node || typeof node !== 'object') return;
            if (Array.isArray(node)) { node.forEach(visit); return; }
            const detail = get(node,'fareRuleDetail');
            if (detail) {
                // Supplier markup is text, never executable HTML.
                result.push(String(detail).replace(/<br\s*\/?>/gi,'\n').replace(/<[^>]*>/g,'').replace(/&nbsp;/gi,' '));
            }
            Object.keys(node).filter(k => k.toLowerCase() !== 'fareruledetail').forEach(k => visit(node[k]));
        }
        visit(source); return [...new Set(result)];
    }
    function fareDetails(data, services) {
        const shape = C.selection(data), currency = C.currency(data);
        const quotes = shape.mode === 'separateReturn' ? [data.onwardFlight,data.returnFlight] : [data];
        let fareTotal = 0, serviceTotal = 0;
        const sections = quotes.map((quote,index) => {
            const fare = C.fare(quote), amount = get(fare,'offeredFare') ?? get(fare,'publishedFare');
            if (!currency || get(fare,'currency') !== currency || amount == null || !Number.isFinite(Number(amount))) throw Error('A current supplier fare in one currency is required. Refresh the quote before booking.');
            const total = Number(amount), base = get(fare,'baseFare'), tax = get(fare,'tax');
            fareTotal += total;
            const rows = [];
            if (base != null && Number.isFinite(Number(base))) rows.push({label:'Base fare',amount:Number(base)});
            if (tax != null && Number.isFinite(Number(tax))) rows.push({label:'Taxes & surcharges',amount:Number(tax)});
            if (base != null && tax != null && Number.isFinite(Number(base)+Number(tax))) {
                const adjustment = Math.round((total-Number(base)-Number(tax))*100)/100;
                if (adjustment) rows.push({label:adjustment < 0 ? 'Quoted fare adjustment / discount' : 'Other quoted charges',amount:adjustment});
            }
            const taxSource = get(fare,'taxBreakup');
            const taxes = (Array.isArray(taxSource) ? taxSource : []).map(item => ({label:get(item,'key') || get(item,'taxType') || 'Supplier tax',amount:get(item,'value') ?? get(item,'amount')})).filter(item => item.amount != null && Number.isFinite(Number(item.amount)));
            return {label:quotes.length > 1 ? (index ? 'Return fare' : 'Onward fare') : 'Flight fare',rows,taxes,total};
        });
        const selected = services.map(service => {
            const object = service.object, price = get(object,'price');
            const ownCurrency = get(object,'currency') || currency;
            if (price != null && (ownCurrency !== currency || String(price).trim() === '' || !Number.isFinite(Number(price)))) throw Error('Selected services require a valid supplier price in the booking currency.');
            const amount = price == null ? null : Number(price);
            if (amount != null) serviceTotal += amount;
            return {label:service.label,amount};
        });
        return {currency,sections,services:selected,fareTotal,serviceTotal,total:fareTotal+serviceTotal};
    }
    root.FlightCheckoutPresentation = { journeys, stamp, render, ruleText, fareDetails };
})(window);
