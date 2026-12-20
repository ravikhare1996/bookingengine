(function(root){'use strict';
const text=value=>String(value??'').trim();
const value=(item,...names)=>names.map(n=>item?.[n]).find(v=>v!==undefined&&v!==null);
const number=v=>v==null||v===''||!Number.isFinite(Number(v))?null:Number(v);
    function utcDate(input) {
        const raw = text(input);
        if (!raw) return null;
        let normalized = raw;
        const dayFirst = /^(\d{2})[-/](\d{2})[-/](\d{4})(?:[ T](\d{2}):(\d{2})(?::(\d{2}))?)?$/.exec(raw);
        if (dayFirst) normalized = `${dayFirst[3]}-${dayFirst[2]}-${dayFirst[1]}T${dayFirst[4] || '00'}:${dayFirst[5] || '00'}:${dayFirst[6] || '00'}Z`;
        else if (/^\d{4}-\d{2}-\d{2}(?:[ T]\d{2}:\d{2}(?::\d{2}(?:\.\d+)?)?)?$/.test(raw)) normalized = raw.replace(' ', 'T') + (raw.length === 10 ? 'T00:00:00Z' : 'Z');
        else if (!/^\d{4}-\d{2}-\d{2}T.*(?:Z|[+-]\d{2}:?\d{2})$/i.test(raw)) return null;
        const calendar = /^(\d{4})-(\d{2})-(\d{2})T(\d{2}):(\d{2}):(\d{2})/.exec(normalized);
        if (calendar) {
            const date = new Date(Date.UTC(+calendar[1], +calendar[2]-1, +calendar[3]));
            if (date.toISOString().slice(0,10) !== normalized.slice(0,10) || +calendar[4]>23 || +calendar[5]>59 || +calendar[6]>59) return null;
        }
        const time = Date.parse(normalized);
        return Number.isFinite(time) ? new Date(time) : null;
    }
    function utcText(input) {
        const date = utcDate(input);
        return date ? date.toISOString().replace('T', ' ').replace(/\.\d{3}Z$/, ' UTC') : input ? text(input) + ' (supplier date; format unverified)' : 'effective time not supplied';
    }
    function cancellationSchedule(items, currency) {
        const policies = Array.isArray(items) ? items.flat(Infinity).filter(p => p && typeof p === 'object') : [];
        return policies.map(p => {
            const from = value(p, 'fromDate', 'FromDate'), to = value(p, 'toDate', 'ToDate');
            const index = value(p, 'index', 'Index');
            const start = utcDate(from)?.getTime();
            const next = policies.filter(q => value(q, 'index', 'Index') === index).map(q => utcDate(value(q, 'fromDate', 'FromDate'))?.getTime()).filter(t => t > start).sort((a,b)=>a-b)[0];
            const period = (from ? 'From ' + utcText(from) : 'Start time not supplied') + (to ? ' to ' + utcText(to) : next != null ? ' until before ' + utcText(new Date(next).toISOString()) : ' onwards');
            const amount = number(value(p, 'cancellationCharge', 'CancellationCharge', 'charge', 'Charge'));
            const rawType = text(value(p, 'chargeType', 'ChargeType'));
            const type = rawType === '1' ? 'Fixed' : rawType === '2' ? 'Percentage' : rawType;
            const charge = amount === null ? 'charge not supplied' : amount === 0 ? 'No cancellation charge' : /percent/i.test(type) ? amount + '% of total fare' : /fixed|amount/i.test(type) ? [value(p,'currency','Currency') || currency, amount].filter(v=>v!=null&&v!=='').join(' ') : amount + (type ? ' (' + type + ')' : ' (charge unit not supplied)');
            return (index != null && index !== '' ? 'Room index ' + index + ': ' : '') + period + ': ' + charge;
        });
    }
    function rateDetails(prebook, selection = {}) {
        const hotels = value(prebook, 'hotelResult', 'HotelResult') || [];
        const sourceHotel = (Array.isArray(hotels) ? hotels : [hotels]).find(h => (value(h,'rooms','Rooms') || []).some(r => value(r,'bookingCode','BookingCode') === selection.bookingCode)) || {};
        const offer = (value(sourceHotel,'rooms','Rooms') || []).find(r => value(r,'bookingCode','BookingCode') === selection.bookingCode) || prebook;
        const list = input => (Array.isArray(input) ? input.flat(Infinity) : input == null ? [] : [input]);
        const textList = input => list(input).filter(v => typeof v === 'string' || typeof v === 'number').map(text).filter(Boolean);
        const amenityList = input => list(input).map(v => v && typeof v === 'object'
            ? value(v, 'name', 'Name', 'description', 'Description', 'label', 'Label') : v)
            .filter(v => typeof v === 'string' || typeof v === 'number').map(text).filter(Boolean);
        let supplements = value(offer,'supplements','Supplements');
        if (supplements && !Array.isArray(supplements)) supplements = value(supplements,'value','Value') || supplements;
        return { offer, sourceHotel,
            totalFare: number(value(offer,'totalFare','TotalFare')),
            currency: value(sourceHotel,'currency','Currency') || value(prebook,'currency','Currency') || selection.expectedCurrency,
            meal: text(value(offer,'mealType','MealType')).replace(/_/g,' ') || 'Not supplied',
            inclusions: textList(value(offer,'inclusion','Inclusion','inclusions','Inclusions')),
            promotions: textList(value(offer,'roomPromotion','RoomPromotion','roomPromotions','RoomPromotions')),
            supplements: list(supplements).filter(s=>s&&typeof s==='object'),
            conditions: textList(value(offer,'rateConditions','RateConditions') || value(sourceHotel,'rateConditions','RateConditions') || value(prebook,'rateConditions','RateConditions')),
            amenities: amenityList(value(offer,'amenities','Amenities') || value(sourceHotel,'amenities','Amenities') ||
                (root.__HOTEL_DISTRIBUTION__ === 'B2B' ? value(selection.hotel,'amenities','Amenities','facilities','Facilities') : null)),
            policies: list(value(offer,'cancelPolicies','CancelPolicies','cancellationPolicies') || value(prebook,'cancelPolicies','CancelPolicies')),
            cancellationDeadline: value(offer,'lastCancellationDeadline','LastCancellationDeadline','lastCancellationDate','LastCancellationDate') || value(prebook,'lastCancellationDeadline','LastCancellationDeadline','lastCancellationDate','LastCancellationDate'),
            voucherDeadline: value(offer,'lastVoucherDate','LastVoucherDate') || value(prebook,'lastVoucherDate','LastVoucherDate') };
    }

function money(amount,currency){const n=number(amount);if(n===null)return 'Not supplied';if(!/^[A-Z]{3}$/.test(currency||''))return String(n)+' (currency not supplied)';return new Intl.NumberFormat('en-IN',{style:'currency',currency,maximumFractionDigits:2}).format(n);}
// TBO documents the last cancellation date as the deadline for voucherizing a hold.
// LastVoucherDate is not present in every valid PreBook response; if supplied, it
// remains an additional deadline and must also be in the future.
function holdAvailable(rate,now=Date.now()){
 const cancellation=utcDate(rate.cancellationDeadline);
 if(!cancellation||cancellation.getTime()<=now)return false;
 if(rate.voucherDeadline==null||String(rate.voucherDeadline).trim()==='')return true;
 const voucher=utcDate(rate.voucherDeadline);
 return !!voucher&&voucher.getTime()>now;
}
const api={utcDate,utcText,cancellationSchedule,rateDetails,money,holdAvailable};if(typeof module!=='undefined'&&module.exports)module.exports=api;else root.HotelRatePresentation=api;
})(typeof window==='undefined'?globalThis:window);
