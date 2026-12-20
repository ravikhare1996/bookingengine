(function (global) {
    'use strict';
    var U = {
        escape: function (v) { return String(v == null ? '' : v).replace(/[&<>"']/g, function (c) { return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]; }); },
        count: function (v) { return typeof v === 'number' && Number.isFinite(v) && v >= 0 ? v : null; },
        ids: function (value) {
            if (!value || !value.trim()) return [];
            // Reject empty comma-separated entries (for example "1,") instead
            // of silently changing the requested city scope.
            var parts = value.split(',').map(function (v) { return v.trim(); });
            if (!parts.length) return [];
            if (parts.some(function (v) { return !/^\d+$/.test(v) || Number(v) <= 0 || Number(v) > 2147483647; })) throw Error('Enter valid city IDs separated by commas.');
            return Array.from(new Set(parts.map(Number)));
        },
        percent: function (part, total) { return U.count(part) !== null && U.count(total) !== null && total > 0 ? Math.min(100, part / total * 100) : null; },
        csv: function (v) { var s = String(v == null ? '' : v); if (/^[\s]*[=+@-]/.test(s)) s = "'" + s; return '"' + s.replace(/"/g, '""') + '"'; },
        cities: function (value) { var data = value && value.data != null ? value.data : value; var list = Array.isArray(data) ? data : data && (data.cities || data.results); if (!Array.isArray(list)) throw Error('The sync report response has no city list.'); if (list.some(function (c) { return !c || !Number.isInteger(c.cityId) || c.cityId <= 0; })) throw Error('The sync report returned an invalid city.'); return list; },
        canContinue: function (before, after) { return U.count(before) !== null && U.count(after) !== null && after > 0 && after < before; }
    };
    if (typeof module !== 'undefined' && module.exports) { module.exports = U; return; }
    var number = function (v) { return U.count(v) === null ? '—' : v.toLocaleString(); };
    var date = function (v) { var d = v ? new Date(v) : null; return d && !isNaN(d.getTime()) ? d.toLocaleString() : 'Not available'; };
    var esc = U.escape;
    function stat(label, value, note, color) { return '<div class="hr-stat ' + (color || '') + '"><span class="hr-stat-label">' + esc(label) + '</span><strong>' + esc(value) + '</strong><small>' + esc(note) + '</small></div>'; }
    function init(root) {
        if (root.dataset.initialized) return;
        root.dataset.initialized = 'true';
        var el = function (name) { return root.querySelector('[data-ui="' + name + '"]'); };
        var api = root.dataset.api;
        function message(text, error) { el('message').hidden = !text; el('message').className = 'hr-message' + (error ? ' hr-error' : ''); el('message').textContent = text; }
        async function call(path, body, mutation) {
            var controller = new AbortController(), timer = setTimeout(function () { controller.abort(); }, mutation ? 120000 : 30000);
            try {
                var response = await fetch(api + path, { method: 'POST', credentials: 'same-origin', headers: { 'Content-Type': 'application/json' }, body: body === undefined ? undefined : JSON.stringify(body), signal: controller.signal });
                var json = await response.json().catch(function () { return null; });
                if (!response.ok) throw Error(response.status === 404 ? 'This report service is not available yet (404).' : (json && (json.message || json.title) || 'Request failed (HTTP ' + response.status + ').'));
                if (!json) throw Error('The service returned an unreadable response.');
                var data = json.data != null ? json.data : json;
                if (data.success === false || data.isSuccess === false || data.error || data.errorNo < 0) throw Error(data.message || 'The service reported a failed operation.');
                return data;
            } catch (error) {
                if (error.name === 'AbortError') throw Error(mutation ? 'Request timed out. It may still be running on the server. Refresh the report before trying again.' : 'Report request timed out. Please retry.');
                throw error;
            } finally { clearTimeout(timer); }
        }
        if (root.dataset.report === 'sync') syncReport(root, el, call, message);
        else bookingReport(root, el, call, message);
    }
    function syncReport(root, el, call, message) {
        var cities = [], selected = new Set(), busy = false, stopped = false, logs = [], loaded = false;
        var selectedCityId = null, currentPage = 1, activeAcIndex = -1;
        var controls = ['refresh', 'master', 'details', 'all', 'single', 'batch', 'limit', 'cityIds', 'hotelCode', 'citySearch', 'filter', 'selectAll', 'showAllBtn', 'pageSize', 'prevPage', 'nextPage'];
        function live() { return root.isConnected; }
        var observer = new MutationObserver(function () { if (!live()) { stopped = true; observer.disconnect(); } });
        observer.observe(root.parentNode, { childList: true });
        function setBusy(value) {
            busy = value;
            controls.forEach(function (name) { var node = el(name); if (node) node.disabled = value; });
            el('stop').disabled = !value;
            root.querySelectorAll('[data-city],[data-sync]').forEach(function (node) { node.disabled = value || node.dataset.unavailable === 'true'; });
            ['master', 'details', 'all'].forEach(function (name) { el(name).disabled = value || selected.size === 0 || !loaded; });
            el('export').disabled = value || !loaded || !cities.length;
        }
        function log(text) { logs.unshift({ time: new Date().toLocaleTimeString(), text: text }); logs = logs.slice(0, 100); el('log').innerHTML = logs.map(function (l) { return '<li><time>' + esc(l.time) + '</time>' + esc(l.text) + '</li>'; }).join(''); }
        function total(key) { if (!loaded) return null; var values = cities.map(function (c) { return U.count(c[key]); }); return values.some(function (v) { return v === null; }) ? null : values.reduce(function (a, b) { return a + b; }, 0); }
        function coverage(done, count, image) {
            var p = U.percent(done, count);
            return '<strong>' + number(done) + ' <small style="display:inline">/ ' + number(count) + '</small></strong><div class="hr-progress ' + (image ? 'hr-image' : '') + '"><span style="width:' + (p || 0) + '%"></span></div><small>' + (p === null ? 'Coverage unavailable' : p.toFixed(1) + '% coverage') + '</small>';
        }
        function visible() {
            var filter = el('filter').value;
            if (selectedCityId != null) {
                return cities.filter(function (c) { return c.cityId === selectedCityId; });
            }
            var q = (el('citySearch') ? el('citySearch').value.trim().toLowerCase() : '');
            return cities.filter(function (c) {
                var matchesText = !q || (String(c.cityName || '') + ' ' + c.cityId + ' ' + (c.countryCode || '')).toLowerCase().includes(q);
                var matchesStatus = (filter === 'all' ||
                    filter === 'pending' && c.detailsPending > 0 ||
                    filter === 'images' && c.hotelsWithoutImages > 0 ||
                    filter === 'complete' && c.hotelCount > 0 && c.detailsPending === 0 && c.hotelsWithoutImages === 0);
                return matchesText && matchesStatus;
            });
        }
        function draw() {
            var hotels = total('hotelCount'), synced = total('detailsSynced'), pending = total('detailsPending'), images = total('hotelsWithImages'), missing = total('hotelsWithoutImages'), pct = U.percent(synced, hotels);
            el('stats').innerHTML = stat('Hotels in scope', number(hotels), loaded ? cities.length + ' loaded cities' : 'Waiting for report') + stat('Details synced', number(synced), pct === null ? 'Coverage not available' : pct.toFixed(1) + '% of hotel master', 'hr-green') + stat('Details pending', number(pending), 'Awaiting hotel detail sync', 'hr-amber') + stat('Hotels with images', number(images), number(missing) + ' hotels missing images', 'hr-purple');
            
            var allRows = visible();
            var pageSizeVal = el('pageSize') ? el('pageSize').value : '50';
            var take = pageSizeVal === 'all' ? allRows.length : (Number(pageSizeVal) || 50);
            var totalPages = Math.max(1, Math.ceil(allRows.length / (take || 1)));
            if (currentPage > totalPages) currentPage = totalPages;
            if (currentPage < 1) currentPage = 1;

            var start = (currentPage - 1) * take;
            var rows = pageSizeVal === 'all' ? allRows : allRows.slice(start, start + take);

            el('rows').innerHTML = rows.length ? rows.map(function (c) {
                return '<tr><td><input type="checkbox" data-city="' + c.cityId + '" aria-label="Select ' + esc(c.cityName || c.cityId) + '" ' + (selected.has(c.cityId) ? 'checked' : '') + ' /></td><td><strong>' + esc(c.cityName || 'Unnamed city') + '</strong><small>' + esc(c.countryCode || 'Country unavailable') + ' · ' + c.cityId + '</small></td><td><strong>' + number(c.hotelCount) + '</strong><small>Master records</small></td><td>' + coverage(c.detailsSynced, c.hotelCount) + '</td><td><span class="hr-count ' + (c.detailsPending === 0 ? 'hr-done' : '') + '">' + number(c.detailsPending) + '</span></td><td>' + coverage(c.hotelsWithImages, c.hotelCount, true) + '</td><td><span class="hr-count ' + (c.hotelsWithoutImages === 0 ? 'hr-done' : '') + '">' + number(c.hotelsWithoutImages) + '</span></td><td>' + esc(date(c.lastHotelMasterUpdatedUtc)) + '</td><td><button class="hr-btn hr-secondary" type="button" data-sync="master" data-id="' + c.cityId + '">Hotel list</button><button class="hr-btn hr-secondary" type="button" data-sync="details" data-id="' + c.cityId + '" data-unavailable="' + !(c.detailsPending > 0) + '">Next batch</button></td></tr>';
            }).join('') : '<tr><td colspan="9" class="hr-empty">' + (loaded ? 'No cities match this view.' : 'Report unavailable. Refresh to try again.') + '</td></tr>';

            el('selected').textContent = selected.size + ' cities selected';
            el('rowCount').textContent = (allRows.length === cities.length)
                ? allRows.length + ' cities loaded'
                : allRows.length + ' of ' + cities.length + ' cities shown';

            if (el('pagination')) {
                el('pagination').hidden = allRows.length <= 50 && pageSizeVal !== 'all';
                if (el('prevPage')) el('prevPage').disabled = currentPage <= 1;
                if (el('nextPage')) el('nextPage').disabled = currentPage >= totalPages;
                if (el('pageInfo')) el('pageInfo').textContent = 'Page ' + currentPage + ' of ' + totalPages + ' (' + number(allRows.length) + ' cities)';
            }

            el('selectAll').checked = rows.length > 0 && rows.every(function (c) { return selected.has(c.cityId); });
            el('selectAll').indeterminate = rows.some(function (c) { return selected.has(c.cityId); }) && !el('selectAll').checked;
            setBusy(busy);
        }
        function updateAutocomplete() {
            if (!el('cityDropdown') || !el('citySearch')) return;
            var q = el('citySearch').value.trim().toLowerCase();
            if (!q) {
                el('cityDropdown').hidden = true;
                activeAcIndex = -1;
                return;
            }
            var matches = cities.filter(function (c) {
                return (String(c.cityName || '') + ' ' + c.cityId + ' ' + (c.countryCode || '')).toLowerCase().includes(q);
            });
            var topMatches = matches.slice(0, 50);
            var html = '<div class="hr-ac-item hr-ac-item-reset" data-action="all"><span>✨ Show All Cities (' + number(cities.length) + ' loaded)</span></div>';
            if (topMatches.length) {
                html += topMatches.map(function (c, idx) {
                    return '<div class="hr-ac-item" data-id="' + c.cityId + '" data-idx="' + idx + '">' +
                        '<div class="hr-ac-title"><strong>' + esc(c.cityName || 'City ' + c.cityId) + '</strong><span class="hr-ac-badge">' + esc(c.countryCode || '—') + '</span></div>' +
                        '<div class="hr-ac-meta">ID: <strong>' + c.cityId + '</strong> · ' + number(c.hotelCount) + ' hotels' + (c.detailsPending > 0 ? ' · <span style="color:#c67d0a">' + number(c.detailsPending) + ' pending</span>' : '') + '</div>' +
                        '</div>';
                }).join('');
            } else {
                html += '<div class="hr-ac-empty">No matching cities found in loaded master.</div>';
            }
            el('cityDropdown').innerHTML = html;
            el('cityDropdown').hidden = false;
            activeAcIndex = -1;
        }
        function selectCity(id) {
            var c = cities.find(function (x) { return x.cityId === id; });
            if (!c) return;
            selectedCityId = id;
            if (el('citySearch')) el('citySearch').value = (c.cityName || 'City ' + id) + ' (' + id + ')';
            if (el('citySearchClear')) el('citySearchClear').hidden = false;
            if (el('cityDropdown')) el('cityDropdown').hidden = true;
            currentPage = 1;
            draw();
        }
        function resetCityFilter() {
            selectedCityId = null;
            if (el('citySearch')) el('citySearch').value = '';
            if (el('citySearchClear')) el('citySearchClear').hidden = true;
            if (el('cityDropdown')) el('cityDropdown').hidden = true;
            currentPage = 1;
            draw();
        }
        async function refresh() {
            var ids = U.ids(el('cityIds').value);
            var data = await call('admin/master-sync/report', { cityIds: ids });
            cities = U.cities(data); loaded = true;
            selected = new Set(Array.from(selected).filter(function (id) { return cities.some(function (c) { return c.cityId === id; }); }));
            el('updated').textContent = 'Refreshed ' + new Date().toLocaleTimeString();
            currentPage = 1;
            draw();
        }
        async function load() { if (busy) return; setBusy(true); message(''); try { await refresh(); } catch (error) { loaded = false; cities = []; selected.clear(); draw(); message(error.message, true); } finally { setBusy(false); } }
        async function run(mode, targets) {
            if (busy || !live()) return;
            var code = el('hotelCode').value.trim();
            if (mode === 'single' && (!/^\d+$/.test(code) || !/[1-9]/.test(code) || code.length > 18)) { message('Enter a valid numeric hotel code.', true); return; }
            if (mode !== 'single' && !targets.length) { message('Select at least one city.', true); return; }
            var batch = Number(el('batch').value), limit = mode === 'all' ? Number(el('limit').value) : 1;
            stopped = false; setBusy(true); message(''); var errors = 0;
            try {
                if (mode === 'single') {
                    el('run').textContent = 'Requesting details for hotel ' + code + '…';
                    await call('admin/master-sync/SyncHotelsDetailsAsync?HotelCode=' + encodeURIComponent(code), undefined, true);
                    log('Hotel ' + code + ': sync request returned. Check refreshed coverage; image recovery is not guaranteed.');
                    if (live()) await refresh();
                } else {
                    for (var id of targets) {
                        if (stopped || !live()) break;
                        for (var iteration = 0; iteration < limit; iteration++) {
                            if (stopped || !live()) break;
                            var city = cities.find(function (c) { return c.cityId === id; });
                            if (!city) { log('City ' + id + ' was not returned by the report; skipped.'); break; }
                            if (mode !== 'master' && !(city.detailsPending > 0)) { log((city.cityName || id) + ': no confirmed pending details; skipped.'); break; }
                            var before = city.detailsPending, name = city.cityName || id;
                            el('run').textContent = name + ' · ' + (mode === 'master' ? 'Updating hotel list' : 'Details batch ' + (iteration + 1) + ' of ' + limit) + '…';
                            log(name + ': ' + (mode === 'master' ? 'hotel list request started.' : 'details batch started (' + batch + ' requested).'));
                            await call('admin/master-sync/' + (mode === 'master' ? 'SyncHotelsForCity?City_Id=' + id : 'SyncHotelDetailsForCity?cityId=' + id + '&take=' + batch), undefined, true);
                            if (!live()) break;
                            await refresh();
                            var afterCity = cities.find(function (c) { return c.cityId === id; }), after = afterCity ? U.count(afterCity.detailsPending) : null;
                            if (mode === 'master') { log(name + ': hotel list request returned; report refreshed.'); break; }
                            log(name + ': pending details ' + number(before) + ' → ' + number(after) + '.');
                            if (after === 0) { log(name + ': no details pending. Image coverage is tracked separately.'); break; }
                            if (!U.canContinue(before, after)) { log(name + ': no verified reduction in pending details. Stopped this city; inspect supplier failures before retrying.'); errors++; break; }
                            if (mode === 'all' && iteration + 1 === limit) log(name + ': batch limit reached. ' + number(after) + ' pending; start another run to continue.');
                        }
                    }
                }
                el('run').textContent = stopped ? 'Stopped. No further batches will be started.' : errors ? 'Run finished with items needing attention. Review the activity log.' : 'Run finished. Review the latest coverage and activity log.';
            } catch (error) { message(error.message, true); log('Run stopped: ' + error.message); el('run').textContent = 'Run stopped after an error. Refresh counts before retrying.'; }
            finally { setBusy(false); }
        }
        el('stop').onclick = function () { stopped = true; el('stop').disabled = true; el('run').textContent = 'Stop requested. Waiting for the current request to return…'; };
        el('refresh').onclick = function () { resetCityFilter(); load(); };
        if (el('showAllBtn')) el('showAllBtn').onclick = resetCityFilter;
        if (el('citySearch')) {
            el('citySearch').oninput = function () {
                selectedCityId = null;
                if (el('citySearchClear')) el('citySearchClear').hidden = !el('citySearch').value.trim();
                currentPage = 1;
                draw();
                updateAutocomplete();
            };
            el('citySearch').onfocus = function () {
                if (el('citySearch').value.trim() && !selectedCityId) updateAutocomplete();
            };
            el('citySearch').onkeydown = function (e) {
                var items = el('cityDropdown') ? el('cityDropdown').querySelectorAll('.hr-ac-item') : [];
                if (!items.length || el('cityDropdown').hidden) return;
                if (e.key === 'ArrowDown') {
                    e.preventDefault();
                    activeAcIndex = (activeAcIndex + 1) % items.length;
                    items.forEach(function (it, idx) { it.classList.toggle('hr-ac-active', idx === activeAcIndex); });
                    items[activeAcIndex].scrollIntoView({ block: 'nearest' });
                } else if (e.key === 'ArrowUp') {
                    e.preventDefault();
                    activeAcIndex = (activeAcIndex - 1 + items.length) % items.length;
                    items.forEach(function (it, idx) { it.classList.toggle('hr-ac-active', idx === activeAcIndex); });
                    items[activeAcIndex].scrollIntoView({ block: 'nearest' });
                } else if (e.key === 'Enter') {
                    if (activeAcIndex >= 0 && items[activeAcIndex]) {
                        e.preventDefault();
                        items[activeAcIndex].click();
                    }
                } else if (e.key === 'Escape') {
                    el('cityDropdown').hidden = true;
                }
            };
        }
        if (el('citySearchClear')) el('citySearchClear').onclick = resetCityFilter;
        if (el('cityDropdown')) {
            el('cityDropdown').onclick = function (e) {
                var item = e.target.closest('.hr-ac-item');
                if (!item) return;
                if (item.dataset.action === 'all') {
                    resetCityFilter();
                } else if (item.dataset.id) {
                    selectCity(Number(item.dataset.id));
                }
            };
        }
        document.addEventListener('click', function (e) {
            if (!root.contains(e.target)) return;
            if (!e.target.closest('.hr-ac-wrap')) {
                if (el('cityDropdown')) el('cityDropdown').hidden = true;
            }
        });
        el('filter').onchange = function () { currentPage = 1; draw(); };
        if (el('pageSize')) el('pageSize').onchange = function () { currentPage = 1; draw(); };
        if (el('prevPage')) el('prevPage').onclick = function () { if (currentPage > 1) { currentPage--; draw(); } };
        if (el('nextPage')) el('nextPage').onclick = function () { currentPage++; draw(); };
        el('selectAll').onchange = function () { var check = el('selectAll').checked; visible().forEach(function (c) { if (check) selected.add(c.cityId); else selected.delete(c.cityId); }); draw(); };
        el('rows').onchange = function (event) { var id = Number(event.target.dataset.city); if (!id || busy) return; if (event.target.checked) selected.add(id); else selected.delete(id); draw(); };
        el('rows').onclick = function (event) { var button = event.target.closest('[data-sync]'); if (button) run(button.dataset.sync, [Number(button.dataset.id)]); };
        ['master', 'details', 'all'].forEach(function (mode) { el(mode).onclick = function () { run(mode, Array.from(selected)); }; });
        el('single').onclick = function () { run('single', []); };
        el('export').onclick = function () {
            var rows = [['City ID', 'City', 'Country', 'Hotels', 'Details synced', 'Details pending', 'With images', 'Images missing', 'Last master update']];
            visible().forEach(function (c) { rows.push([c.cityId, c.cityName, c.countryCode, c.hotelCount, c.detailsSynced, c.detailsPending, c.hotelsWithImages, c.hotelsWithoutImages, c.lastHotelMasterUpdatedUtc]); });
            var url = URL.createObjectURL(new Blob(['\uFEFF' + rows.map(function (row) { return row.map(U.csv).join(','); }).join('\r\n')], { type: 'text/csv;charset=utf-8' }));
            var a = document.createElement('a'); a.href = url; a.download = 'hotel-master-sync.csv'; a.click(); setTimeout(function () { URL.revokeObjectURL(url); }, 1000);
        };
        draw(); load();
    }
    function bookingReport(root, el, call, message) {
        var bookings = [], busy = false;
        function stats(loaded) { var count = function (status) { return loaded ? number(bookings.filter(function (b) { return b.status === status; }).length) : '—'; }; el('stats').innerHTML = stat('Bookings returned', loaded ? number(bookings.length) : '—', 'Current response') + stat('Confirmed', count('Confirmed'), 'In returned records', 'hr-green') + stat('Pending', count('Pending'), 'In returned records', 'hr-amber') + stat('Failed', count('Failed'), 'In returned records', 'hr-purple'); }
        function localDate(d) { return d.getFullYear() + '-' + String(d.getMonth() + 1).padStart(2, '0') + '-' + String(d.getDate()).padStart(2, '0'); }
        el('to').value = localDate(new Date()); var start = new Date(); start.setDate(1); el('from').value = localDate(start);
        function badge(status) { var known = ['Confirmed', 'Pending', 'VerifyPrice', 'Failed', 'Cancelled']; return '<span class="hr-status ' + (known.includes(status) ? status.toLowerCase() : '') + '">' + esc(status || 'Unknown') + '</span>'; }
        function field(label, value) { return '<div><small>' + esc(label) + '</small><strong>' + esc(value == null || value === '' ? 'Not provided' : value) + '</strong></div>'; }
        function detail(index) {
            var b = bookings[index]; if (!b) return;
            var passengers = Array.isArray(b.passengers) ? b.passengers : [], events = Array.isArray(b.auditTimeline) ? b.auditTimeline : [];
            el('detail').innerHTML = '<div class="hr-panel-title"><div><h2>' + esc(b.hotelName || 'Booking details') + '</h2><p>' + esc(b.bookingRefNo || b.bookingReference || 'Reference not provided') + '</p></div><button type="button" class="hr-btn hr-secondary" data-close>Close details</button></div><div class="hr-detail-grid">' + field('Booking ID', b.bookingId) + field('Confirmation', b.confirmationNo) + field('Correlation ID', b.correlationId) + field('Trace ID', b.traceId) + field('Hotel code', b.hotelCode) + field('Room', b.roomName) + field('Meal plan', b.mealPlan) + field('Cancellation', b.isRefundable === true ? 'Refundable' : b.isRefundable === false ? 'Non-refundable' : null) + field('Fare / tax', (b.totalFare == null ? 'Not provided' : b.totalFare) + ' / ' + (b.totalTax == null ? 'Not provided' : b.totalTax)) + '</div><div class="hr-detail-section"><h3>Cancellation policy</h3><p>' + esc(b.cancellationPolicy || 'Not provided') + '</p></div><div class="hr-detail-section"><h3>Passengers</h3>' + (passengers.map(function (p) { var email = String(p.email || '').split('@'), phone = String(p.phone || p.phoneno || ''); return '<div class="hr-booking-passenger"><strong>' + esc([p.title, p.firstName, p.lastName].filter(Boolean).join(' ')) + '</strong><p>' + esc(p.paxType || '') + (p.age == null ? '' : ' · Age ' + esc(p.age)) + (p.leadPassenger ? ' · Lead guest' : '') + '</p><p>' + esc(email.length === 2 ? email[0].slice(0, 2) + '***@' + email[1] : '') + ' ' + esc(phone ? '*'.repeat(Math.max(0, phone.length - 4)) + phone.slice(-4) : '') + '</p></div>'; }).join('') || '<p>No passenger records provided.</p>') + '</div><div class="hr-detail-section"><h3>Audit timeline</h3><ol class="hr-log">' + (events.map(function (e) { return '<li><time>' + esc(date(e.createdUtc)) + '</time>' + esc(e.event || e.status || 'Event') + '</li>'; }).join('') || '<li>No audit events provided.</li>') + '</ol></div>';
            el('detail').hidden = false; el('detail').querySelector('[data-close]').onclick = function () { el('detail').hidden = true; var trigger = el('rows').querySelector('[data-detail="' + index + '"]'); if (trigger) trigger.focus(); }; el('detail').focus(); el('detail').scrollIntoView({ behavior: 'smooth', block: 'start' });
        }
        el('rows').onclick = function (event) { var button = event.target.closest('[data-detail]'); if (button) detail(Number(button.dataset.detail)); };
        el('refresh').onclick = async function () {
            if (busy) return;
            if (!el('from').value || !el('to').value || el('from').value > el('to').value) { message('Choose a valid date range, with From on or before To.', true); return; }
            var cityValue = el('city').value.trim();
            if (cityValue && (!/^\d+$/.test(cityValue) || Number(cityValue) <= 0 || Number(cityValue) > 2147483647)) { message('Enter a valid city ID or leave it blank for all cities.', true); return; }
            busy = true; el('refresh').disabled = true; message(''); el('detail').hidden = true; el('rows').innerHTML = '<tr><td colspan="8" class="hr-empty">Loading bookings…</td></tr>';
            try {
                var data = await call('admin/hotel-bookings/report', { fromDate: el('from').value, toDate: el('to').value, bookingStatus: el('status').value || null, cityId: cityValue ? Number(cityValue) : null, search: el('search').value.trim() || null });
                bookings = Array.isArray(data) ? data : data.items || data.bookings;
                if (!Array.isArray(bookings)) throw Error('The booking service returned an unsupported report response.');
                stats(true);
                el('resultInfo').textContent = bookings.length + ' records returned' + (data.totalCount != null ? ' of ' + data.totalCount : '') + '. Summary cards cover returned records only.';
                el('rows').innerHTML = bookings.length ? bookings.map(function (b, i) { return '<tr><td>' + esc(date(b.createdUtc)) + '</td><td><strong>' + esc(b.bookingRefNo || b.bookingReference || 'Not provided') + '</strong></td><td>' + esc(b.confirmationNo || '—') + '</td><td><strong>' + esc(b.hotelName || 'Not provided') + '</strong><small>' + esc(b.leadGuestName || 'Guest not provided') + '</small></td><td>' + esc(number(b.amount)) + ' ' + esc(b.currency || '') + '</td><td>' + badge(b.status) + '</td><td>' + esc(b.voucherStatus || '—') + '</td><td><button type="button" class="hr-btn hr-secondary" data-detail="' + i + '">View details</button></td></tr>'; }).join('') : '<tr><td colspan="8" class="hr-empty">No bookings match these filters.</td></tr>';
            } catch (error) { bookings = []; stats(false); message(error.message, true); el('resultInfo').textContent = 'Booking data could not be loaded.'; el('rows').innerHTML = '<tr><td colspan="8" class="hr-empty">Report unavailable. Retry when the booking report service is ready.</td></tr>'; }
            finally { busy = false; el('refresh').disabled = false; }
        };
        stats(false); el('refresh').click();
    }
    document.querySelectorAll('.hr-report[data-report]').forEach(init);
})(typeof window !== 'undefined' ? window : globalThis);
