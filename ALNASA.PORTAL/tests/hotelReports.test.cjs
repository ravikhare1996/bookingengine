const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');
const path = require('node:path');
const source = fs.readFileSync(path.join(__dirname, '../ALNASA.PORTAL.UI/Content/app/js/hotelReports.js'), 'utf8');
const U = require('../ALNASA.PORTAL.UI/Content/app/js/hotelReports.js');
const tick = () => new Promise(resolve => setImmediate(resolve));
async function settle() { for (let i = 0; i < 8; i++) await tick(); }
function harness(respond, mode = 'sync') {
    const elements = new Map();
    function element(name) {
        if (!elements.has(name)) elements.set(name, { value: '', disabled: false, hidden: false, checked: false, innerHTML: '', textContent: '', click() { return this.onclick?.(); }, querySelector() { return { focus() {}, onclick: null }; }, focus() {}, scrollIntoView() {} });
        return elements.get(name);
    }
    Object.entries({ cityIds: '418069', batch: '25', limit: '10', filter: 'all' }).forEach(([k,v]) => element(k).value = v);
    const root = { dataset: { report: mode, api: '/api/' }, isConnected: true, parentNode: {}, querySelector(selector) { return element(selector.match(/data-ui="([^"]+)"/)[1]); }, querySelectorAll() { return []; } };
    const requests = [];
    const context = { window: {}, document: { querySelectorAll() { return [root]; }, addEventListener() {} }, MutationObserver: class { observe() {} disconnect() {} }, AbortController, setTimeout, clearTimeout, console, fetch: async (url, options) => { requests.push({ url, options }); const data = await respond(url, options); return { ok: data?.__status ? false : true, status: data?.__status || 200, json: async () => data }; } };
    vm.runInNewContext(source, context);
    return { root, element, requests, reinitialize() { vm.runInNewContext(source, context); }, select() { element('selectAll').checked = true; element('selectAll').onchange(); } };
}
function report(pending = 50, extra = {}) { return { cities: [{ cityId: 418069, cityName: 'Delhi <unsafe>', countryCode: 'IN', hotelCount: 100, detailsSynced: 100-pending, detailsPending: pending, hotelsWithImages: 40, hotelsWithoutImages: 60, ...extra }] }; }

test('city scope rejects malformed IDs and deduplicates valid IDs', () => {
    assert.deepEqual(U.ids('418069, 144306,418069'), [418069,144306]);
    assert.deepEqual(U.ids(''), []);
    for (const bad of ['0', '-1', '12,no', '1,', '2147483648', '1.2']) assert.throws(() => U.ids(bad));
});
test('unknown coverage is not reported as zero and CSV/HTML escape untrusted content', () => {
    assert.equal(U.count(null), null); assert.equal(U.percent(null, 100), null); assert.equal(U.percent(0,0), null);
    assert.equal(U.percent(25,100),25); assert.equal(U.canContinue(50,50),false); assert.equal(U.canContinue(50,null),false);
    assert.equal(U.escape('<img onerror="x">'), '&lt;img onerror=&quot;x&quot;&gt;'); assert.equal(U.csv('=1+1'), '"\'=1+1"');
});
test('batch queue advances only after verified progress and finishes at zero', async () => {
    let pending = 50;
    const h = harness(async url => { if (!url.endsWith('/report')) pending -= 25; return url.endsWith('/report') ? report(pending) : { success: true }; });
    await settle(); h.select(); h.element('all').click(); await settle();
    assert.equal(h.requests.filter(r => r.url.includes('SyncHotelDetailsForCity')).length, 2);
    assert.match(h.element('rows').innerHTML, /Delhi &lt;unsafe&gt;/);
    assert.match(h.element('log').innerHTML, /no details pending/);
    assert.equal(h.element('all').disabled, false);
    const before = h.requests.length; h.reinitialize(); await settle(); assert.equal(h.requests.length, before);
});
test('no-progress and mutation failures stop repeated requests', async () => {
    for (const failure of [false, true]) {
        const h = harness(async url => url.endsWith('/report') ? report() : failure ? { success: false, message: 'Supplier rejected' } : { success: true });
        await settle(); h.select(); h.element('all').click(); await settle();
        assert.equal(h.requests.filter(r => r.url.includes('SyncHotelDetailsForCity')).length, 1);
        assert.match(h.element('run').textContent, failure ? /error/ : /attention/);
    }
});
test('stop during an active batch allows refresh but starts no next batch', async () => {
    let finish; let pending = 50;
    const h = harness(async url => { if (url.endsWith('/report')) return report(pending); return new Promise(resolve => { finish = () => { pending = 25; resolve({success:true}); }; }); });
    await settle(); h.select(); h.element('all').click(); await settle(); h.element('stop').click(); finish(); await settle();
    assert.equal(h.requests.filter(r => r.url.includes('SyncHotelDetailsForCity')).length, 1);
    assert.match(h.element('run').textContent, /Stopped/);
});
test('navigation away never starts another batch', async () => {
    let finish;
    const h = harness(async url => url.endsWith('/report') ? report() : new Promise(resolve => { finish = resolve; }));
    await settle(); h.select(); h.element('all').click(); await settle(); h.root.isConnected = false; finish({ success: true }); await settle();
    assert.equal(h.requests.length, 2);
});
test('batch limit bounds a run and repeated clicks do not overlap', async () => {
    let pending = 100;
    const h = harness(async url => { if (url.endsWith('/report')) return report(pending); pending -= 10; return { success: true }; });
    await settle(); h.select(); h.element('limit').value = '2'; h.element('all').click(); h.element('all').click(); await settle();
    assert.equal(h.requests.filter(r => r.url.includes('SyncHotelDetailsForCity')).length, 2);
    assert.match(h.element('log').innerHTML, /batch limit reached/);
});
test('report failure clears stale data and disables bulk actions', async () => {
    let failed = false;
    const h = harness(async () => failed ? { __status: 500 } : report());
    await settle(); h.select(); failed = true; h.element('refresh').click(); await settle();
    assert.equal(h.element('all').disabled, true); assert.match(h.element('rows').innerHTML, /unavailable/); assert.equal(h.element('message').hidden,false);
});
test('missing booking backend shows unavailable, not an empty successful report', async () => {
    const h = harness(async () => ({ __status: 404 }), 'booking'); await settle();
    assert.match(h.element('rows').innerHTML, /Report unavailable/); assert.match(h.element('message').textContent, /404/);
    assert.doesNotMatch(h.element('rows').innerHTML, /No bookings match/);
});
test('booking output escapes supplier text and preserves unknown values', async () => {
    const h = harness(async () => ({ items: [{ hotelName: '<script>bad</script>', status: null, amount: null, passengers: [] }] }), 'booking'); await settle();
    assert.match(h.element('rows').innerHTML, /&lt;script&gt;/); assert.match(h.element('rows').innerHTML, /Unknown/); assert.doesNotMatch(h.element('rows').innerHTML, /<script>/);
    h.element('from').value = '2026-10-01'; h.element('to').value = '2026-09-01'; const count = h.requests.length; h.element('refresh').click(); await settle(); assert.equal(h.requests.length,count);
});
