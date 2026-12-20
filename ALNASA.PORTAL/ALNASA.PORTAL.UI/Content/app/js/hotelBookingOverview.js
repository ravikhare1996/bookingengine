function cleanRateConditions(conditions) {
    const list = [];
    (Array.isArray(conditions) ? conditions : [conditions]).forEach(item => {
        if (!item) return;
        let text = String(item);
        // Iteratively decode HTML entities so doubly encoded &amp;lt; or &lt; becomes <
        let prev = '';
        while (prev !== text && /&(amp|lt|gt|quot|#39|#039|nbsp);/i.test(text)) {
            prev = text;
            text = text
                .replace(/&amp;/gi, '&')
                .replace(/&lt;/gi, '<')
                .replace(/&gt;/gi, '>')
                .replace(/&quot;/gi, '"')
                .replace(/&#39;/gi, "'")
                .replace(/&#039;/gi, "'")
                .replace(/&nbsp;/gi, ' ');
        }
        // Replace block / list HTML tags with newlines
        text = text.replace(/<\/?(li|ul|ol|p|div|br\/?|tr|td|th)\b[^>]*>/gi, '\n');
        // Strip any remaining HTML tags
        text = text.replace(/<[^>]+>/g, ' ');

        // Split into lines
        text.split(/\r?\n/).forEach(line => {
            let trimmed = line.replace(/^[\u2022\u2023\u25E6\u2043\u2219\*\-\+\s]+/, '').trim();
            // Clean up leading fragments like "reservation" alone or empty tags
            if (!trimmed || trimmed.toLowerCase() === 'reservation' || trimmed.toLowerCase() === 'reservations') {
                return;
            }
            if (trimmed.length > 2) {
                list.push(trimmed);
            }
        });
    });
    return list;
}

function renderHotelBookingOverview(selection, prebook, search, target) {
    const E=HotelExplorer.escape, P=HotelRatePresentation, hotel=selection.hotel||{};
    HotelBookingContract.snapshot(prebook,selection.bookingCode,(search.rooms||[]).length);
    const rate=P.rateDetails(prebook,selection), rooms=search.rooms||[];
    const b2b=typeof window!=='undefined' && window.__HOTEL_DISTRIBUTION__==='B2B';
    const floor=Number(rate.offer.recommendedSellingRate ?? rate.offer.RecommendedSellingRate);
    const total=rate.totalFare==null?null:b2b?rate.totalFare:Math.max(rate.totalFare,Number.isFinite(floor)?floor:0);
    const field=(label,v)=>'<div><small>'+E(label)+'</small><strong>'+E(v==null||v===''?'Not supplied':v)+'</strong></div>';
    const section=(title,items)=>items.length?'<div class="panel"><h3>'+E(title)+'</h3><ul>'+items.map(v=>'<li>'+E(v)+'</li>').join('')+'</ul></div>':'';
    const names=rate.offer.name || rate.offer.Name || [];
    const policies=P.cancellationSchedule(rate.policies,rate.currency);
    const supplements=rate.supplements.map(s=>{
        const type=s.type||s.Type||'', currency=s.currency||s.Currency;
        const amount=s.price??s.Price;
        const payment=/atproperty/i.test(type)?'Pay at property (not included in the room total)':/included/i.test(type)?'Included in the room total':type||'Payment location not supplied';
        return [s.description||s.Description||'Supplement',currency?currency+' '+(amount??'Amount not supplied'):'Amount/currency not supplied',payment,s.index!=null?'Room index '+s.index:s.Index!=null?'Room index '+s.Index:''].filter(Boolean).join(' · ');
    });
    const count=rooms.reduce((n,r)=>n+r.adults+r.children,0);
    target.innerHTML='<div class="panel"><div class="bk-card-head"><div><span class="bk-eyebrow">YOUR VERIFIED STAY</span><h2>'+E(hotel.hotelName||hotel.name||'Selected hotel')+'</h2></div><span class="bk-tag">'+rooms.length+' room(s) · '+count+' guest(s)</span></div><div class="booking-detail-grid">'+
        field('Check-in',search.checkIn)+field('Check-out',search.checkOut)+field('Room / rate',Array.isArray(names)?names.join(' + '):names)+field('Meal type',rate.meal)+field('Currency',rate.currency)+'</div></div>'+
        '<div class="bk-review-grid"><div class="panel"><h3>Room allocation</h3>'+rooms.map((r,i)=>'<div class="booking-detail-room"><strong>Room '+(i+1)+'</strong><p>'+r.adults+' adult(s)'+(r.children?' · '+r.children+' child(ren), ages '+r.childrenAges.map(E).join(', '):'')+'</p></div>').join('')+'</div>'+
        '<div class="panel"><span class="bk-eyebrow">VERIFIED TOTAL FARE</span><h2 style="font-size:30px;color:#176caa">'+E(P.money(total,rate.currency))+'</h2><p class="booking-detail-note">Total fare for the selected offer and all requested rooms. Pay-at-property supplements are shown separately in their original currency.</p></div></div>'+
        section('Room promotions',rate.promotions)+section('Inclusions',rate.inclusions)+section('Supplements and mandatory property charges',supplements)+
        '<div class="panel"><h3>Cancellation policy (UTC)</h3>'+(policies.length?'<ul>'+policies.map(p=>'<li>'+E(p)+'</li>').join('')+'</ul>':'<p>No cancellation schedule was supplied. Review the selected rate conditions.</p>')+
        (rate.cancellationDeadline?field('Supplier cancellation deadline',P.utcText(rate.cancellationDeadline)):'')+(rate.voucherDeadline?field('Last voucher date',P.utcText(rate.voucherDeadline)):'')+'</div>'+
        section('Rate conditions',cleanRateConditions(rate.conditions))+section('Room amenities',rate.amenities)+
        (prebook.hotelNorms?section('Hotel information',cleanRateConditions(prebook.hotelNorms)):'');
}

