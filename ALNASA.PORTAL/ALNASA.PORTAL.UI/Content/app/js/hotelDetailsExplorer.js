function enhanceHotelDetails(hotel, availability, search) {
    const E = HotelExplorer.escape;
    const stay = document.getElementById('hotelStaySummary');
    const guests = search.rooms.reduce((n, r) => n + r.adults + r.children, 0);
    stay.innerHTML = `<strong>${E(search.checkIn.slice(0, 10))} → ${E(search.checkOut.slice(0, 10))}</strong><span>${search.rooms.length} room(s) · ${guests} guest(s)</span><span>Nationality: ${E(search.guestNationality)}</span>${hotel.checkInTime ? `<span>Check-in after ${E(hotel.checkInTime)}</span>` : ''}${hotel.checkOutTime ? `<span>Check-out before ${E(hotel.checkOutTime)}</span>` : ''}`;
    const map = HotelExplorer.mapUrl(hotel);
    document.getElementById('hotelMapSection').innerHTML = map ? `<a class="text-blue-700" href="${E(map)}" target="_blank" rel="noopener">Open ${E(hotel.hotelName)} on map ↗</a>` : '<p class="hx-muted">Map coordinates are not supplied for this hotel.</p>';
    const categories = HotelExplorer.amenityGroups(hotel.amenities, hotel.facilities);
    document.getElementById('facilitiesList').innerHTML = categories.length ? categories.map(group => `<li class="hx-amenity-group"><h4>${E(group.category)}</h4><ul>${group.items.map(f => `<li class="flex items-start gap-2 mb-2"><span class="text-green-600">✓</span>${E(f)}</li>`).join('')}</ul></li>`).join('') : '<li>Amenities information is not available.</li>';
    const rawImages = hotel.images || hotel.hotelImages || [];
    if (Array.isArray(rawImages)) {
        const categories = [...new Set(rawImages.map(i => i && typeof i === 'object' && (i.category || i.imageCategory)).filter(Boolean))];
        const holder = document.getElementById('hotelGalleryCategories');
        holder.innerHTML = categories.length ? '<button type="button" class="hx-chip" data-category="">All photos</button>' + categories.map(c => `<button type="button" class="hx-chip" data-category="${E(c)}">${E(c)}</button>`).join('') : '';
        holder.onclick = e => { const b = e.target.closest('button'); if (!b) return; const items = rawImages.filter(i => i && (!b.dataset.category || (i.category || i.imageCategory) === b.dataset.category)); updateSwiperModal(normalizeImages(items), b.dataset.category || 'All photos'); openModal(); };
    }
    const offers = Array.isArray(availability.rooms) ? availability.rooms : [];
    const normalized = offers.map(HotelExplorer.room);
    const holder = document.getElementById('liveRoomFilters');
    if (!offers.length || availability.availabilityCheckFailed) { holder.hidden = true; return; }
    holder.hidden = false;
    const meals = [...new Set(normalized.map(r => r.meal).filter(Boolean))], cancellations = [...new Set(normalized.map(r => r.cancellation).filter(Boolean))];
    const prices = normalized.map(r => r.price).filter(v => v != null);
    const saved = HotelExplorer.read(sessionStorage, 'hotelRoomFilters', {});
    const initial = String(saved.hotelCode) === String(hotelCode) ? saved : {};
    function choices(items, chosen) { const key = value => String(value).toLowerCase().replace(/[^a-z0-9]/g, ''); return '<option value="">All</option>' + items.map(s => `<option value="${E(s)}" ${chosen?.some(value => key(value) === key(s)) ? 'selected' : ''}>${E(s)}</option>`).join(''); }
    holder.innerHTML = `<div class="grid grid-cols-1 md:grid-cols-3 gap-3"><label class="hx-field">Room name<input id="detailRoomName" type="search" value="${E(initial.roomName || '')}" placeholder="e.g. Deluxe room"/></label><label class="hx-field">Meal preference<select id="detailMeal" multiple size="3">${choices(meals, initial.meal)}</select></label><label class="hx-field">Cancellation policy<select id="detailCancellation" multiple size="3">${choices(cancellations, initial.cancellation)}</select></label></div><div class="flex flex-wrap gap-3 items-end"><label class="hx-field">Min total price<input id="detailMin" type="number" min="0" value="${initial.min ?? ''}" placeholder="${prices.length ? Math.min(...prices) : ''}"/></label><label class="hx-field">Max total price<input id="detailMax" type="number" min="0" value="${initial.max ?? ''}" placeholder="${prices.length ? Math.max(...prices) : ''}"/></label><button type="button" class="hx-secondary mb-4" id="resetRoomFilters">Clear room filters</button></div><p id="detailFilterCount" class="hx-muted mb-4" role="status"></p>`;
    function apply() {
        const min = HotelExplorer.number(document.getElementById('detailMin').value), max = HotelExplorer.number(document.getElementById('detailMax').value);
        if (min != null && max != null && min > max) { document.getElementById('detailFilterCount').textContent = 'Minimum price must not exceed maximum.'; return; }
        const filters = { roomName: document.getElementById('detailRoomName').value, min, max,
            meal: [...document.getElementById('detailMeal').selectedOptions].map(o=>o.value).filter(Boolean),
            cancellation: [...document.getElementById('detailCancellation').selectedOptions].map(o=>o.value).filter(Boolean) };
        const matches = HotelExplorer.filter([HotelExplorer.hotel({ rooms: offers })], filters)[0]?.rooms || [];
        document.getElementById('detailFilterCount').textContent = `Showing ${matches.length} of ${offers.length} room offers`;
        document.getElementById('liveRoomOffers').innerHTML = matches.length ? renderAvailability({ ...availability, rooms: matches.map(r => r.raw) }) : '<div class="p-6 rounded border text-gray-600">No room offers match these filters. Clear a filter to see more options.</div>';
    }
    holder.oninput = apply;
    holder.onchange = e => { if (e.target.tagName === 'SELECT') apply(); };
    document.getElementById('resetRoomFilters').onclick = () => { holder.querySelectorAll('input').forEach(el => el.value = ''); holder.querySelectorAll('option').forEach(el => el.selected = el.value === ''); apply(); };
    apply();
}
