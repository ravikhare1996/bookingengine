(function (root) {
    'use strict';
    const text = value => String(value ?? '').trim();
    const key = value => text(value).toLowerCase();
    const escape = value => text(value).replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
    const value = (item, ...names) => { for (const name of names) if (item && item[name] !== undefined && item[name] !== null) return item[name]; return null; };
    const number = v => v === null || v === undefined || v === '' || !Number.isFinite(Number(v)) ? null : Number(v);
    const strings = v => [...new Set((Array.isArray(v) ? v : v ? [v] : []).map(x => text(typeof x === 'object' ? value(x, 'name', 'description', 'facilityName', 'amenityName') : x)).filter(Boolean))];
    const flag = v => v === true || v === 1 || key(v) === 'true';
    function amenityGroups(amenities, facilities) {
        const groups = new Map(), seen = new Set();
        for (const item of [...(Array.isArray(amenities) ? amenities : []), ...(Array.isArray(facilities) ? facilities : [])]) {
            if (!item) continue;
            const name = text(typeof item === 'object' ? value(item, 'name', 'facilityName', 'amenityName', 'description') : item);
            if (!name || seen.has(key(name))) continue;
            seen.add(key(name));
            const category = text(typeof item === 'object' ? value(item, 'category', 'categoryName') : '') || 'Other amenities';
            if (!groups.has(category)) groups.set(category, []);
            groups.get(category).push(name);
        }
        return [...groups].map(([category, items]) => ({ category, items }));
    }
    function priceSummary(source, fallback) {
        const breakdown = source.priceBreakdown || {};
        const fields = [['baseFare', 'Base fare'], ['taxes', 'Taxes'], ['fees', 'Fees'], ['discount', 'Discount']];
        return {
            total: number(breakdown.totalPayable ?? source.sellingPrice ?? source.totalFare ?? source.netAmount ?? fallback),
            currency: breakdown.currency || source.currency,
            taxIncluded: breakdown.taxIncluded ?? source.taxIncluded,
            lines: fields.filter(([field]) => number(breakdown[field]) !== null).map(([field, label]) => ({ field, label, amount: number(breakdown[field]) }))
        };
    }
    function room(raw, index) {
        const refund = value(raw, 'isRefundable', 'IsRefundable');
        const cancellation = value(raw, 'cancellationType', 'cancellationPolicyType');
        return { raw, index, name: strings(value(raw, 'roomNames', 'name', 'roomName', 'Name')).join(' + ') || 'Room offer',
            price: number(value(raw, 'sellingPrice', 'recommendedSellingRate', 'price', 'totalFare', 'TotalFare')),
            currency: value(raw, 'currency', 'Currency', 'currencyCode', 'CurrencyCode', 'priceCurrency'), meal: text(value(raw, 'mealType', 'mealPlan', 'MealType')),
            cancellation: ({ FreeCancellation: 'Free cancellation', NonRefundable: 'Non-refundable', PartiallyRefundable: 'Partially refundable' })[cancellation] || text(cancellation) || (refund == null ? '' : flag(refund) ? 'Refundable' : 'Non-refundable'),
            promotions: strings(value(raw, 'roomPromotion', 'promotions', 'offerDescription')),
            code: value(raw, 'bookingCode', 'BookingCode', 'booking_code', 'bookCode') || '' };
    }
    function hotel(raw, index) {
        const offers = value(raw, 'rooms', 'roomOptions', 'availableRooms', 'Rooms');
        const rooms = Array.isArray(offers) ? offers.map(room) : [];
        const prices = rooms.map(r => r.price).filter(p => p !== null);
        return { raw, index, id: text(value(raw, 'hotelCode', 'HotelCode', 'id')) || 'row-' + index,
            name: text(value(raw, 'hotelName', 'name', 'HotelName')) || 'Hotel', address: text(value(raw, 'address', 'hotelAddress', 'Address')),
            stars: number(value(raw, 'hotelRating', 'starRating', 'rating', 'HotelRating')),
            location: text(value(raw, 'locality', 'areaName', 'locationName', 'district', 'cityName')),
            type: text(value(raw, 'propertyType', 'hotelType', 'accommodationType')),
            brand: text(value(raw, 'brandName', 'chainName', 'hotelChain', 'brand')),
            amenities: amenityGroups(raw.amenities, raw.facilities || raw.hotelFacilities).flatMap(g => g.items),
            guestRating: text(value(raw, 'guestRatingDescription', 'reviewRatingDescription', 'reviewCategory')),
            promotions: strings(value(raw, 'promotions', 'offers')).concat(rooms.flatMap(r => r.promotions)),
            price: prices.length ? Math.min(...prices) : number(value(raw, 'minPrice', 'minimumPrice', 'sellingPrice', 'totalFare')),
            currency: text(value(raw, 'currency', 'Currency', 'currencyCode', 'CurrencyCode', 'priceCurrency')) || rooms.find(r => r.currency)?.currency || 'INR', rooms };
    }
    const groups = { stars: 'Star rating', meal: 'Meal preferences', cancellation: 'Cancellation policies', amenities: 'Hotel amenities', type: 'Property types', location: 'Locations', guestRating: 'Guest rating', brand: 'Brands', promotions: 'Promotions & offers' };
    function options(h, group) {
        if (group === 'meal' || group === 'cancellation') return h.rooms.map(r => r[group]).filter(Boolean);
        if (group === 'stars') return [h.stars == null || h.stars === 0 ? 'Unrated' : String(h.stars)];
        return Array.isArray(h[group]) ? h[group] : h[group] ? [h[group]] : [];
    }
    function roomMatches(r, f) {
        return (!f.roomName || key(r.name).includes(key(f.roomName))) &&
            (!f.meal?.length || f.meal.map(key).includes(key(r.meal))) &&
            (!f.cancellation?.length || f.cancellation.map(key).includes(key(r.cancellation))) &&
            (f.min == null || r.price !== null && r.price >= f.min) && (f.max == null || r.price !== null && r.price <= f.max);
    }
    function filter(hotels, f = {}) {
        return hotels.flatMap(h => {
            if (f.name && !key(h.name).includes(key(f.name)) || f.address && !key(h.address).includes(key(f.address))) return [];
            if (f.currency && h.currency !== f.currency) return [];
            for (const group of Object.keys(groups).filter(g => g !== 'meal' && g !== 'cancellation')) {
                if (f[group]?.length && !f[group].some(v => options(h, group).map(key).includes(key(v)))) return [];
            }
            const roomFilter = !!(f.roomName || f.meal?.length || f.cancellation?.length || f.min != null || f.max != null);
            const rooms = h.rooms.filter(r => roomMatches(r, f));
            if (roomFilter && h.rooms.length && !rooms.length) return [];
            if (!h.rooms.length && (f.roomName || f.meal?.length || f.cancellation?.length)) return [];
            if (!h.rooms.length && (f.min != null && (h.price == null || h.price < f.min) || f.max != null && (h.price == null || h.price > f.max))) return [];
            const prices = rooms.map(r => r.price).filter(p => p !== null);
            return [{ ...h, rooms, price: prices.length ? Math.min(...prices) : h.price }];
        });
    }
    function sort(hotels, by) {
        return [...hotels].sort((a, b) => {
            if (by === 'Rating') return (b.stars || 0) - (a.stars || 0) || a.index - b.index;
            if (by === 'Name') return a.name.localeCompare(b.name);
            if (by === 'Recommended') return a.index - b.index;
            if (a.price == null || b.price == null) return a.price == null ? b.price == null ? 0 : 1 : -1;
            return a.currency.localeCompare(b.currency) || (by === 'PriceDesc' ? b.price - a.price : a.price - b.price);
        });
    }
    function facets(hotels, filters) {
        const result = {};
        for (const group of Object.keys(groups)) {
            const candidates = [...new Set(hotels.flatMap(h => options(h, group)))].sort((a, b) => a.localeCompare(b, undefined, { numeric: true }));
            result[group] = candidates.map(label => ({ label, count: filter(hotels, { ...filters, [group]: [label] }).length }));
        }
        return result;
    }
    function read(storage, name, fallback) { try { return JSON.parse(storage.getItem(name) || 'null') ?? fallback; } catch (_) { return fallback; } }
    function write(storage, name, data) { try { storage.setItem(name, JSON.stringify(data)); return true; } catch (_) { return false; } }
    function recent(storage) { const data = read(storage, 'hotelRecentSearches', []); return Array.isArray(data) ? data.filter(p => p && p.cityId && Array.isArray(p.rooms)).slice(0, 6) : []; }
    function saveRecent(storage, search) {
        const fingerprint = p => JSON.stringify([p.cityId, p.hotelCodes || [], p.locationId || null, p.checkIn, p.checkOut, p.guestNationality, p.rooms]);
        const list = recent(storage).filter(p => fingerprint(p) !== fingerprint(search));
        // Whitelist search fields; booking and passenger data must never enter history.
        const entry = Object.fromEntries(['hotelCodes', 'locationId', 'cityId', 'locationName', 'checkIn', 'checkOut', 'guestNationality', 'destinationCountryCode', 'rooms', 'noOfRooms'].map(k => [k, search[k]]));
        write(storage, 'hotelRecentSearches', [entry, ...list].slice(0, 6));
    }
    function renderRecent(container, storage, restore) {
        if (!container) return;
        const entries = recent(storage);
        container.innerHTML = entries.length ? '<div class="hx-recent-heading"><strong>Recent searches</strong><button type="button" data-clear-history>Clear history</button></div><div class="hx-recent-list">' + entries.map((p, i) => {
            const nights = Math.round((Date.parse(p.checkOut) - Date.parse(p.checkIn)) / 86400000);
            const guests = p.rooms.reduce((n, r) => n + Number(r.adults || 0) + Number(r.children || 0), 0);
            return `<div class="hx-recent-card"><button type="button" data-recent="${i}"><strong>${escape(p.locationName)}</strong><span>${escape(p.checkIn)} – ${escape(p.checkOut)} · ${nights} night(s)</span><span>${p.rooms.length} room(s) · ${guests} guests · ${escape(p.guestNationality)}</span></button><button type="button" class="hx-remove" data-remove-recent="${i}" aria-label="Remove recent search">×</button></div>`;
        }).join('') + '</div>' : '';
        container.onclick = e => {
            const button = e.target.closest('button'); if (!button) return;
            if (button.hasAttribute('data-recent')) restore(entries[Number(button.dataset.recent)]);
            else {
                const updated = button.hasAttribute('data-clear-history') ? [] : entries.filter((_, i) => i !== Number(button.dataset.removeRecent));
                write(storage, 'hotelRecentSearches', updated); renderRecent(container, storage, restore);
            }
        };
    }
    function mapUrl(h) {
        const lat = number(value(h, 'latitude', 'Latitude')), lng = number(value(h, 'longitude', 'Longitude'));
        if (lat == null || lng == null || Math.abs(lat) > 90 || Math.abs(lng) > 180 || lat === 0 && lng === 0) return '';
        return 'https://www.google.com/maps/search/?api=1&query=' + encodeURIComponent(lat + ',' + lng);
    }
    function apiFilters(f = {}) {
        return { propertyName: f.name || '', address: f.address || '', roomName: f.roomName || '',
            starRatings: (f.stars || []).filter(v => v !== 'Unrated').map(Number).filter(Number.isFinite),
            includeUnrated: (f.stars || []).includes('Unrated'), mealTypes: f.meal || [], cancellationTypes: f.cancellation || [],
            amenityIds: f.amenities || [], propertyTypeIds: f.type || [], locationIds: f.location || [], brandIds: f.brand || [],
            promotionIds: f.promotions || [], guestRatingCategories: f.guestRating || [], currency: f.currency || null };
    }
    function destination(item) {
        const type = item.type || 'city', cityId = item.cityId || (type === 'city' ? item.id : null);
        return { id: type === 'hotel' ? 'hotel:' + item.hotelCode : type === 'location' ? 'location:' + item.locationId : cityId,
            cityId, type, hotelCode: item.hotelCode || '', locationId: item.locationId || '',
            text: item.displayText || item.text || item.hotelName || item.cityName || item.name || '', countryCode: item.countryCode || '' };
    }
    function apiFacets(source) {
        const names = { stars: 'starRatings', meal: 'mealTypes', cancellation: 'cancellationTypes', amenities: 'amenities', type: 'propertyTypes', location: 'locations', brand: 'brands', promotions: 'promotions', guestRating: 'guestRatingCategories' };
        return Object.fromEntries(Object.entries(names).map(([group, field]) => [group, (Array.isArray(source[field]) ? source[field] : []).map(o => ({ value: group === 'stars' && (o.value === null || o.value === 0) ? 'Unrated' : String(o.value), label: text(o.label ?? o.value), count: number(o.count) ?? 0 }))]));
    }
    function mountFilters(container, hotels, onChange, initial = {}, remoteFacets = null) {
        let state = { ...initial };
        const currencies = remoteFacets?.priceRange?.currency ? [remoteFacets.priceRange.currency] : [...new Set(hotels.map(h => h.currency))];
        const moneyValues = hotels.filter(h => currencies.length === 1 || h.currency === state.currency).flatMap(h => h.rooms.length ? h.rooms.map(r => r.price) : [h.price]).filter(p => p !== null);
        const min = number(remoteFacets?.priceRange?.min) ?? (moneyValues.length ? Math.floor(Math.min(...moneyValues)) : 0), max = number(remoteFacets?.priceRange?.max) ?? (moneyValues.length ? Math.ceil(Math.max(...moneyValues)) : 0);
        const groupHtml = Object.entries(groups).map(([group, title]) => `<details class="hx-facet" open data-group="${group}"><summary>${title}</summary><input type="search" class="hx-option-search" data-options="${group}" placeholder="Find ${title.toLowerCase()}" aria-label="Find ${title.toLowerCase()}"/><div class="hx-options"></div><button type="button" class="hx-more" data-more="${group}">View more</button></details>`).join('');
        container.innerHTML = `<div class="hx-filter-heading"><strong>Filter your results</strong><button type="button" data-reset>Clear all</button></div><label class="hx-field">Property name<input type="search" data-text="name" value="${escape(state.name || '')}" placeholder="Search property name"/></label><label class="hx-field">Address<input type="search" data-text="address" value="${escape(state.address || '')}" placeholder="Area or address"/></label><label class="hx-field">Room name<input type="search" data-text="roomName" value="${escape(state.roomName || '')}" placeholder="e.g. Deluxe room"/></label><details class="hx-facet" open><summary>Price for total stay</summary>${currencies.length > 1 ? `<label class="hx-field">Currency<select data-currency><option value="">All currencies</option>${currencies.map(c => `<option ${state.currency === c ? 'selected' : ''}>${escape(c)}</option>`).join('')}</select></label>` : `<small>${escape(currencies[0] || '')}</small>`}<div class="hx-price-inputs"><label>Min<input type="number" min="0" data-price="min" value="${state.min ?? ''}" placeholder="${min}"/></label><label>Max<input type="number" min="0" data-price="max" value="${state.max ?? ''}" placeholder="${max}"/></label></div>${max > min && currencies.length === 1 ? `<label class="hx-field">Minimum price<input type="range" data-price="min" min="${min}" max="${max}" value="${state.min ?? min}"/></label><label class="hx-field">Maximum price<input type="range" data-price="max" min="${min}" max="${max}" value="${state.max ?? max}"/></label>` : ''}<small class="hx-filter-error" role="status"></small></details>${groupHtml}`;
        function refresh() {
            const counts = remoteFacets ? apiFacets(remoteFacets) : facets(hotels, state);
            for (const group of Object.keys(groups)) {
                const section = container.querySelector(`[data-group="${group}"]`);
                section.hidden = !counts[group].length;
                const search = key(section.querySelector('.hx-option-search').value), expanded = section.dataset.expanded === 'true';
                const options = counts[group].filter(o => key(o.label).includes(search));
                const visible = expanded || search ? options : options.filter((o, i) => i < 5 || state[group]?.includes(o.value ?? o.label));
                section.querySelector('.hx-options').innerHTML = visible.map(o => `<label><input type="checkbox" data-facet="${group}" value="${escape(o.value ?? o.label)}" ${state[group]?.includes(o.value ?? o.label) ? 'checked' : ''} ${!o.count && !state[group]?.includes(o.value ?? o.label) ? 'disabled' : ''}/><span>${escape(o.label)}${!remoteFacets && group === 'stars' && o.label !== 'Unrated' ? ' ★' : ''}</span><small>${o.count}</small></label>`).join('');
                const more = section.querySelector('.hx-more'); more.hidden = !!search || options.length <= 5; more.textContent = expanded ? 'View less' : 'View more';
            }
        }
        function changed() {
            const error = state.min != null && state.max != null && state.min > state.max ? 'Minimum price must not exceed maximum.' : '';
            container.querySelector('.hx-filter-error').textContent = error;
            if (error) return;
            refresh(); onChange({ ...state });
        }
        let timer;
        container.oninput = e => {
            const el = e.target;
            if (el.dataset.options) { refresh(); return; }
            if (el.dataset.text) state[el.dataset.text] = el.value;
            else if (el.dataset.price) {
                state[el.dataset.price] = number(el.value);
                container.querySelectorAll(`[data-price="${el.dataset.price}"]`).forEach(other => { if (other !== el) other.value = el.value; });
            } else return;
            clearTimeout(timer); timer = setTimeout(changed, 120);
        };
        container.onchange = e => {
            const el = e.target;
            if (el.dataset.facet) {
                const set = new Set(state[el.dataset.facet] || []); el.checked ? set.add(el.value) : set.delete(el.value); state[el.dataset.facet] = [...set]; changed();
            } else if (el.hasAttribute('data-currency')) { state.currency = el.value; state.min = state.max = null; container.querySelectorAll('input[data-price]').forEach(input => input.value = ''); changed(); }
        };
        container.onclick = e => {
            const button = e.target.closest('button'); if (!button) return;
            if (button.hasAttribute('data-reset')) { clearTimeout(timer); mountFilters(container, hotels, onChange, {}, remoteFacets); onChange({}); }
            else if (button.dataset.more) { const section = button.closest('details'); section.dataset.expanded = section.dataset.expanded === 'true' ? 'false' : 'true'; refresh(); }
        };
        refresh();
    }
    const api = { hotel, room, filter, sort, facets, escape, strings, number, value, flag, read, write, recent, saveRecent, renderRecent, mapUrl, mountFilters, amenityGroups, priceSummary, apiFilters, apiFacets, destination };
    if (typeof module !== 'undefined' && module.exports) module.exports = api; else root.HotelExplorer = api;
})(typeof window === 'undefined' ? globalThis : window);
