/* Search page integration. Uses the page's existing API request and occupancy state. */
let explorerFilters = {}, explorerHotels = [], explorerVisible = [], explorerCompared = new Set();
const savedHotelFavorites = HotelExplorer.read(localStorage, 'hotelFavoriteCodes', []);
let explorerFavorites = new Set(Array.isArray(savedHotelFavorites) ? savedHotelFavorites : []);
let serverHotelFilters = false;
function getApiFilters() { return { minBudget: serverHotelFilters ? explorerFilters.min ?? null : null, maxBudget: serverHotelFilters ? explorerFilters.max ?? null : null, minStarRating: null, maxStarRating: null, filters: serverHotelFilters ? HotelExplorer.apiFilters(explorerFilters) : undefined, searchId: serverHotelFilters ? searchMeta?.searchId : undefined }; }
function changeExplorerFilters(f) { explorerFilters = f; if (serverHotelFilters) runHotelSearch(1, false, true); else applyFilters(); }
function mountExplorerFilters() { HotelExplorer.mountFilters(document.getElementById('dynamicHotelFilters'), explorerHotels, changeExplorerFilters, explorerFilters, serverHotelFilters ? searchMeta?.facets : null); }
function applyApiResponse(response, append) {
    const body = response?.data && !Array.isArray(response.data) ? response.data : response || {};
    const incoming = getResponseHotels(response);
    searchMeta = body; serverHotelFilters = body.filterScope === 'allResults' && !!body.facets;
    hasMoreHotels = body.hasMore != null ? HotelExplorer.flag(body.hasMore) : (Number(body.filteredCount ?? body.totalCount) > (append ? hotelsData.length : 0) + incoming.length);
    if (append) {
        const seen = new Set(hotelsData.map(h => String(h.hotelCode)));
        hotelsData = hotelsData.concat(incoming.filter(h => !seen.has(String(h.hotelCode))));
    } else { hotelsData = incoming; explorerCompared.clear(); }
    currentPage = Number(body.page) || currentPage;
    explorerHotels = hotelsData.map(HotelExplorer.hotel);
    mountExplorerFilters();
    applyFilters(); updateLoadMoreButton();
    HotelExplorer.write(localStorage, 'searchResultData', { ...body, hotels: hotelsData, page: currentPage, hasMore: hasMoreHotels, uiFilters: explorerFilters, uiSort: document.getElementById('sortBy').value });
    if (body.isPartial) showSearchStatus('Some hotel availability could not be checked. Results are incomplete.', 'warning', 'Retry search', () => runHotelSearch(1, false));
    else showSearchStatus('', 'info');
    const params = getSavedSearchParams();
    if (params) activeSearchFingerprint = getSearchFingerprint(getSearchFormState());
}
function applyFilters() {
    explorerVisible = serverHotelFilters ? [...explorerHotels] : HotelExplorer.sort(HotelExplorer.filter(explorerHotels, explorerFilters), document.getElementById('sortBy').value);
    if (document.getElementById('favoriteOnly')?.checked) explorerVisible = explorerVisible.filter(h => explorerFavorites.has(h.id));
    filteredHotels = explorerVisible.map(h => ({ ...h.raw, minPrice: h.price, rooms: h.rooms.map(r => r.raw) }));
    renderHotels();
    const total = Number(searchMeta?.totalCount) || hotelsData.length;
    document.getElementById('resultsCount').textContent = `${explorerVisible.length} matching properties`;
    document.getElementById('filterScope').textContent = `${hotelsData.length} loaded${total > hotelsData.length ? ' of ' + total : ''}. Filters and sort apply to loaded properties${hasMoreHotels ? '; load more to include more hotels.' : '.'}`;
    if (serverHotelFilters && searchMeta) {
        document.getElementById('resultsCount').textContent = `${searchMeta.filteredCount ?? hotelsData.length} matching properties`;
        document.getElementById('filterScope').textContent = `Filters and sort cover all search results. ${hotelsData.length} matching properties loaded${searchMeta.isPartial ? '; supplier results are incomplete.' : '.'}`;
        if (document.getElementById('favoriteOnly')?.checked) document.getElementById('resultsCount').textContent = `${explorerVisible.length} saved properties among loaded results`;
    }
    const chips = Object.entries(explorerFilters).flatMap(([group, value]) => (Array.isArray(value) ? value : value !== '' && value != null ? [value] : []).map(v => `<button type="button" class="hx-chip" data-remove-filter="${HotelExplorer.escape(group)}" data-value="${HotelExplorer.escape(v)}">${HotelExplorer.escape(group)}: ${HotelExplorer.escape(v)} ×</button>`));
    document.getElementById('activeHotelFilters').innerHTML = chips.join('');
    document.getElementById('activeHotelFilters').onclick = e => {
        const b = e.target.closest('button'); if (!b) return;
        const group = b.dataset.removeFilter;
        if (Array.isArray(explorerFilters[group])) explorerFilters[group] = explorerFilters[group].filter(v => String(v) !== b.dataset.value); else delete explorerFilters[group];
        mountExplorerFilters(); changeExplorerFilters(explorerFilters);
    };
}
function sortHotels() { if (serverHotelFilters) runHotelSearch(1, false, true); else applyFilters(); }
function clearFilters() {
    explorerFilters = {};
    if (document.getElementById('favoriteOnly')) document.getElementById('favoriteOnly').checked = false;
    mountExplorerFilters(); changeExplorerFilters({});
}
function formatOfferCancellation(p, cur) {
    const from = p.fromDate || p.FromDate;
    const to = p.toDate || p.ToDate;
    const charge = p.cancellationCharge ?? p.CancellationCharge ?? 0;
    const type = String(p.chargeType || p.ChargeType || '').toLowerCase();
    let text = '';
    if (charge === 0) {
        text = from ? 'Free cancellation until ' + from + ' UTC' : 'Free cancellation available';
    } else if (type === 'percentage' && charge >= 100) {
        text = from ? '100% Non-refundable from ' + from + ' UTC onwards' : '100% Non-refundable';
    } else if (type === 'percentage') {
        text = from ? 'Cancellation fee: ' + charge + '% from ' + from + ' UTC onwards' : 'Cancellation fee: ' + charge + '%';
    } else {
        const c = p.currency || p.Currency || cur || '';
        text = from ? 'Cancellation fee: ' + c + ' ' + charge + ' from ' + from + ' UTC onwards' : 'Cancellation fee: ' + c + ' ' + charge;
    }
    if (to) text += ' up to ' + to + ' UTC';
    return text;
}
function renderOffer(offer, currency, hotelIndex, roomIndex) {
    const r = HotelExplorer.room(offer, roomIndex), E = HotelExplorer.escape;
    const policies = offer.cancelPolicies || offer.cancellationPolicies || [];
    const canBook = !!r.code && r.price != null;
    return `<div class="hx-room"><div class="hx-room-info"><strong>${E(r.name)}</strong><div class="hx-room-meta">${r.meal ? `<span>${E(r.meal)}</span>` : ''}<span>${E(r.cancellation || 'Cancellation policy unavailable')}</span></div>${offer.inclusion ? `<p class="hx-muted">${E(offer.inclusion)}</p>` : ''}${r.promotions.length ? `<p class="text-green-700 text-xs mt-2">${r.promotions.map(E).join(' · ')}</p>` : ''}${offer.roomDescription ? `<details class="text-xs mt-2"><summary>Room description</summary><p>${E(offer.roomDescription)}</p></details>` : ''}${policies.length ? `<details class="text-xs mt-2"><summary>Cancellation policy (All times in UTC)</summary><div class="mt-1 flex flex-col gap-1">${policies.map(p => `<p class="text-gray-700">${E(formatOfferCancellation(p, r.currency || currency))}</p>`).join('')}</div></details>` : ''}</div><div class="hx-room-price"><strong class="text-xl">${r.price == null ? 'Price unavailable' : formatMoney(r.price, r.currency || currency)}</strong><p class="hx-muted">Total stay for requested occupancy</p><button type="button" class="hx-action mt-2" data-book-hotel="${hotelIndex}" data-book-room="${roomIndex}" ${canBook ? '' : 'title="Live booking code not supplied"'}>${canBook ? 'Book this room' : 'Refresh availability'}</button></div></div>`;
}
function renderHotels() {
    const E = HotelExplorer.escape, container = document.getElementById('hotelsContainer');
    if (!explorerVisible.length) {
        container.innerHTML = '<div class="bg-white rounded-lg p-8 text-center"><h3 class="font-bold">No matching properties</h3><p class="hx-muted mt-2">Try removing a filter or loading more hotels.</p><button type="button" class="hx-secondary mt-4" onclick="clearFilters()">Clear filters</button></div>';
        return;
    }
    container.innerHTML = explorerVisible.map((h, i) => {
        const map = HotelExplorer.mapUrl(h.raw);
        return `<article class="hotel-card bg-white rounded-lg shadow-lg overflow-hidden mb-4"><div class="hx-card-head"><img class="hx-card-image" loading="lazy" src="${E(hotelImageSource(h.raw))}" alt="${E(h.name)}"/><div class="hx-card-content"><h3 class="text-xl font-bold text-gray-800">${E(h.name)}</h3><p class="text-yellow-400 mt-1">${h.stars ? '★'.repeat(Math.min(5, Math.floor(h.stars))) : '<span class="hx-muted">Unrated</span>'}</p><p class="text-gray-600 text-sm mt-2">${E(h.address || h.location || 'Address unavailable')}</p>${h.guestRating ? `<p class="text-green-700 text-sm mt-2">${E(h.guestRating)}</p>` : ''}<div class="hx-card-actions">${map ? `<a href="${E(map)}" target="_blank" rel="noopener">View on map ↗</a>` : ''}<button type="button" class="text-blue-700" data-favorite="${i}" aria-pressed="${explorerFavorites.has(h.id)}">${explorerFavorites.has(h.id) ? '♥ Saved' : '♡ Save property'}</button><label><input type="checkbox" data-compare="${i}" ${explorerCompared.has(h.id) ? 'checked' : ''}/> Compare</label></div><p class="hx-muted mt-2">${h.rooms.length} matching room offer(s)</p></div></div>${h.rooms.slice(0, 1).map(r => renderOffer(r.raw, h.currency, i, r.index)).join('')}${!h.rooms.length ? `<div class="hx-room"><span>${h.price == null ? 'Check room availability' : formatMoney(h.price, h.currency)}</span></div>` : ''}<button type="button" class="hx-card-more" data-detail="${i}">${h.rooms.length > 1 ? `View ${h.rooms.length - 1} more matching room offer(s)` : 'View hotel & room details'} →</button></article>`;
    }).join('');
    container.querySelectorAll('img').forEach(img => img.onerror = () => { img.onerror = null; img.removeAttribute('src'); img.alt = 'Hotel image unavailable'; });
    container.onclick = e => {
        const target = e.target.closest('button'); if (!target) return;
        if (target.hasAttribute('data-detail')) {
            const h = explorerVisible[Number(target.dataset.detail)];
            const labels = (group, values) => (values || []).map(value => searchMeta?.facets?.[group]?.find(option => String(option.value) === String(value))?.label || value);
            HotelExplorer.write(sessionStorage, 'hotelRoomFilters', { hotelCode: h.id, roomName: explorerFilters.roomName, meal: labels('mealTypes', explorerFilters.meal), cancellation: labels('cancellationTypes', explorerFilters.cancellation), min: explorerFilters.min, max: explorerFilters.max });
            viewRooms(h.id);
        } else if (target.hasAttribute('data-favorite')) {
            const h = explorerVisible[Number(target.dataset.favorite)]; explorerFavorites.has(h.id) ? explorerFavorites.delete(h.id) : explorerFavorites.add(h.id);
            HotelExplorer.write(localStorage, 'hotelFavoriteCodes', [...explorerFavorites]); applyFilters();
        } else if (target.hasAttribute('data-book-hotel')) {
            const h = explorerVisible[Number(target.dataset.bookHotel)], r = h.rooms.find(r => r.index === Number(target.dataset.bookRoom));
            if (!r?.code || r.price == null) {
                showSearchStatus('This rate has no live booking code. Opening room details to refresh availability.', 'info');
                viewRooms(h.id);
                return;
            }
            let bookPrice = r.price;
            let bookCurrency = r.currency || h.currency || 'INR';
            const searchParams = getSavedSearchParams() || {};
            const nat = (searchParams.guestNationality || 'IN').toUpperCase();
            HotelExplorer.write(localStorage, 'hotelSelection', { hotel: h.raw, room: r.raw, bookingCode: r.code, expectedSellingPrice: bookPrice, expectedCurrency: bookCurrency });
            HotelExplorer.write(localStorage, 'hotelSearchParams', getSavedSearchParams() || {});
            if (typeof showLoading === 'function') {
                showLoading("Securing Room Offer...", "Connecting to live supplier inventory...");
            }
            const bookingUrl = window.hotelBookingUrl || '/HotelBooking';
            window.location.href = `${bookingUrl}${bookingUrl.includes('?') ? '&' : '?'}continue=1`;
        }
    };
    container.onchange = e => {
        if (!e.target.hasAttribute('data-compare')) return;
        const h = explorerVisible[Number(e.target.dataset.compare)];
        if (e.target.checked && explorerCompared.size >= 3) { e.target.checked = false; showSearchStatus('Compare up to three properties at a time.', 'info'); return; }
        e.target.checked ? explorerCompared.add(h.id) : explorerCompared.delete(h.id); updateCompare();
    };
    updateCompare();
}
function updateCompare() {
    const bar = document.getElementById('hotelCompareBar'); bar.hidden = !explorerCompared.size;
    bar.querySelector('span').textContent = `${explorerCompared.size} of 3 properties selected`;
    bar.querySelector('button').disabled = explorerCompared.size < 2;
}
function compareHotels() {
    const selected = explorerHotels.filter(h => explorerCompared.has(h.id)), E = HotelExplorer.escape;
    const dialog = document.getElementById('hotelCompareDialog');
    dialog.querySelector('.hx-compare-body').innerHTML = '<div style="overflow:auto"><table><thead><tr><th>Property</th>' + selected.map(h => `<th>${E(h.name)}</th>`).join('') + '</tr></thead><tbody>' + [
        ['Star rating', h => h.stars || 'Unrated'], ['Address', h => h.address || 'Not supplied'], ['From (total stay)', h => h.price == null ? 'Not supplied' : formatMoney(h.price, h.currency)],
        ['Room offers', h => h.rooms.length], ['Meals', h => [...new Set(h.rooms.map(r => r.meal).filter(Boolean))].join(', ') || 'Not supplied'], ['Amenities', h => h.amenities.join(', ') || 'Not supplied']
    ].map(([label, get]) => '<tr><th>' + label + '</th>' + selected.map(h => '<td>' + E(get(h)) + '</td>').join('') + '</tr>').join('') + '</tbody></table></div><p class="hx-muted mt-4">Prices are subject to live prebook confirmation. Each currency is shown as supplied.</p>';
    dialog.showModal();
}
function showMap() {
    const dialog = document.getElementById('hotelCompareDialog'), E = HotelExplorer.escape;
    const mapped = explorerVisible.filter(h => HotelExplorer.mapUrl(h.raw));
    dialog.querySelector('.hx-compare-body').innerHTML = '<h3 class="font-bold mb-3">Hotels on map</h3>' + (mapped.length ? mapped.map(h => `<p class="mb-3"><a class="text-blue-700" href="${E(HotelExplorer.mapUrl(h.raw))}" target="_blank" rel="noopener">${E(h.name)} ↗</a><br/><small>${E(h.address)}</small></p>`).join('') : '<p>Coordinates are not available for the matching properties.</p>');
    dialog.showModal();
}
function renderResultRecents() {
    HotelExplorer.renderRecent(document.getElementById('hotelRecentSearches'), localStorage, p => {
        HotelExplorer.write(localStorage, 'searchParams', p); restoreSearchParams();
        if (searchRequestController) searchRequestController.abort();
        searchRequestSequence++;
        hotelsData = []; explorerHotels = []; explorerVisible = []; explorerFilters = {}; explorerCompared.clear();
        searchMeta = null; serverHotelFilters = false; hasMoreHotels = false;
        try { localStorage.removeItem('searchResultData'); } catch (_) { }
        clearFilters(); updateCompare(); updateLoadMoreButton();
        document.getElementById('dynamicHotelFilters').inert = false;
        const searchButton = document.getElementById('hotelSearchButton');
        if (searchButton) { searchButton.disabled = false; searchButton.innerText = searchButton.dataset.originalText || 'Search Hotels'; }
        showSearchStatus('Recent search restored. Review dates and guests, then search for fresh prices.', 'info');
        window.scrollTo({ top: 0, behavior: 'smooth' });
    });
}
document.addEventListener('DOMContentLoaded', () => {
    const filterToggle = document.getElementById('toggleHotelFilters');
    filterToggle.onclick = () => {
        const expanded = filterToggle.getAttribute('aria-expanded') !== 'true';
        filterToggle.setAttribute('aria-expanded', String(expanded));
        filterToggle.textContent = expanded ? 'Hide filters' : 'Filter results';
        filterToggle.closest('.hx-filter-column').classList.toggle('hx-filters-open', expanded);
    };
    if (!hotelsData.length) HotelExplorer.mountFilters(document.getElementById('dynamicHotelFilters'), [], f => { explorerFilters = f; applyFilters(); });
    renderResultRecents();
    document.getElementById('favoriteOnly').onchange = applyFilters;
    document.getElementById('hotelCompareDialog').addEventListener('click', e => { if (e.target === e.currentTarget) e.currentTarget.close(); });
});
