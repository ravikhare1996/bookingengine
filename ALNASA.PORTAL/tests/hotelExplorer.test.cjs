const { test } = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const H = require('../ALNASA.PORTAL.UI/Content/app/js/hotelExplorer.js');
const fixture = [
    { hotelCode: '101', hotelName: 'Central Stay', hotelRating: 5, address: 'Airport road', cityName: 'Delhi', brandName: 'A', facilities: ['Wifi', 'Parking'], currency: 'INR', rooms: [
        { name: ['Deluxe'], mealType: 'Breakfast', isRefundable: false, totalFare: 4000, bookingCode: 'deluxe' },
        { name: ['Suite'], mealType: 'Room Only', isRefundable: true, totalFare: 7000, bookingCode: 'suite' }
    ] },
    { hotelCode: '102', hotelName: 'Garden Hotel', hotelRating: 3, address: 'Central park', cityName: 'Delhi', facilities: ['Wifi'], currency: 'INR', rooms: [
        { roomName: 'Garden Deluxe', mealPlan: 'Breakfast', isRefundable: true, sellingPrice: 5000, bookingCode: 'garden' }
    ] },
    { hotelCode: '103', hotelName: 'Quiet Lodge', hotelRating: 4, currency: 'INR', rooms: [{ roomName: 'Room', price: 9000 }] },
    { hotelCode: '104', hotelName: 'Unknown Price', rooms: [{ roomName: 'Unpriced' }] }
].map(H.hotel);
test('room filters must match one offer together, not unrelated rooms in the same hotel', () => {
    const result = H.filter(fixture, { meal: ['Breakfast'], cancellation: ['Refundable'], max: 6000 });
    assert.deepEqual(result.map(h => h.id), ['102']);
    assert.equal(result[0].rooms[0].code, 'garden');
});
test('non-contiguous star choices are exact, not a min/max range', () => {
    assert.deepEqual(H.filter(fixture, { stars: ['3', '5'] }).map(h => h.id), ['101', '102']);
});
test('room-name filtering changes displayed from price and preserves source index', () => {
    const result = H.filter(fixture, { roomName: 'suite' });
    assert.equal(result[0].price, 7000); assert.equal(result[0].rooms[0].index, 1); assert.equal(result[0].rooms[0].code, 'suite');
});
test('different filter groups intersect and selected values within a group are OR', () => {
    assert.deepEqual(H.filter(fixture, { stars: ['3', '5'], amenities: ['Parking'], address: 'airport', name: 'central' }).map(h => h.id), ['101']);
});
test('missing prices do not become zero and missing refundability is not non-refundable', () => {
    assert.equal(fixture[3].price, null); assert.equal(fixture[2].rooms[0].cancellation, '');
    assert.deepEqual(H.filter(fixture, { max: 4000 }).map(h => h.id), ['101']);
    assert.equal(H.sort(fixture, 'PriceDesc').at(-1).id, '104');
});
test('facets are derived from supplier data and counts reflect matching offers', () => {
    const f = H.facets(fixture, { cancellation: ['Refundable'] });
    assert.deepEqual(f.brand.map(x => x.label), ['A']);
    assert.equal(f.meal.find(x => x.label === 'Breakfast').count, 1);
    assert.equal(f.amenities.find(x => x.label === 'Wifi').count, 2);
});
test('price sorting keeps currencies separate without pretending to convert', () => {
    const multi = [{ hotelCode: '1', minPrice: 20, currency: 'USD' }, { hotelCode: '2', minPrice: 200, currency: 'INR' }].map(H.hotel);
    assert.deepEqual(H.filter(multi, { currency: 'USD' }).map(x => x.id), ['1']);
    assert.equal(H.sort(multi, 'Price')[0].currency, 'INR');
});
test('history restores full occupancy, deduplicates, caps at six and excludes passenger data', () => {
    const data = new Map(), storage = { getItem: k => data.get(k), setItem: (k, v) => data.set(k, v) };
    const base = { cityId: 1, locationName: 'Delhi', checkIn: '2026-10-10', checkOut: '2026-10-12', guestNationality: 'IN', rooms: [{ adults: 2, children: 1, childrenAges: [0] }], pan: 'private' };
    H.saveRecent(storage, base); H.saveRecent(storage, base);
    assert.equal(H.recent(storage).length, 1); assert.deepEqual(H.recent(storage)[0].rooms[0].childrenAges, [0]); assert.equal(H.recent(storage)[0].pan, undefined);
    for (let i = 2; i < 10; i++) H.saveRecent(storage, { ...base, cityId: i });
    assert.equal(H.recent(storage).length, 6); assert.equal(H.recent(storage)[0].cityId, 9);
    data.set('hotelRecentSearches', 'invalid'); assert.deepEqual(H.recent(storage), []);
});
test('coordinate validation handles equator and excludes absent or invalid coordinates', () => {
    assert.ok(H.mapUrl({ latitude: 0, longitude: 10 })); assert.equal(H.mapUrl({}), ''); assert.equal(H.mapUrl({ latitude: 91, longitude: 20 }), '');
});
test('categorized amenities keep supplier categories and merge uncategorized facilities without duplicates', () => {
    assert.deepEqual(H.amenityGroups([{ name: 'Wifi', category: 'Internet' }, { name: 'Pool', category: 'Leisure' }, null], ['WiFi', 'Parking']), [
        { category: 'Internet', items: ['Wifi'] }, { category: 'Leisure', items: ['Pool'] }, { category: 'Other amenities', items: ['Parking'] }
    ]);
    assert.deepEqual(H.hotel({ facilities: [], amenities: [{ name: 'Wifi', category: 'Internet' }] }).amenities, ['Wifi']);
});
test('authoritative price breakdown preserves zero amounts without adding tax twice', () => {
    const summary = H.priceSummary({ sellingPrice: 1000, priceBreakdown: { totalPayable: 1100, baseFare: 1000, taxes: 100, fees: 0, discount: null, taxIncluded: true, currency: 'INR' } }, 900);
    assert.equal(summary.total, 1100); assert.equal(summary.taxIncluded, true);
    assert.deepEqual(summary.lines.map(l => l.amount), [1000, 100, 0]);
    assert.equal(H.priceSummary({}, null).total, null);
});
test('supplier cancellation types remain distinct from refundable boolean', () => {
    assert.equal(H.room({ cancellationType: 'FreeCancellation', isRefundable: true }).cancellation, 'Free cancellation');
    assert.equal(H.room({ isRefundable: true }).cancellation, 'Refundable');
    assert.equal(H.room({ cancellationType: 'PartiallyRefundable' }).cancellation, 'Partially refundable');
});
test('server filters preserve exact stars and supplier IDs independently from display labels', () => {
    const f = H.apiFilters({ stars: ['3', '5', 'Unrated'], amenities: ['wifi-id'], meal: ['Breakfast'], brand: ['brand-1'] });
    assert.deepEqual(f.starRatings, [3, 5]); assert.equal(f.includeUnrated, true); assert.deepEqual(f.amenityIds, ['wifi-id']);
    const facets = H.apiFacets({ amenities: [{ value: 'wifi-id', label: 'Free Wi-Fi', count: 300 }], starRatings: [{ value: 5, label: '5 stars', count: 70 }] });
    assert.equal(facets.amenities[0].value, 'wifi-id'); assert.equal(facets.amenities[0].label, 'Free Wi-Fi'); assert.equal(facets.amenities[0].count, 300);
});
test('hotel and location autocomplete retain city IDs without conflating suggestion IDs', () => {
    const h = H.destination({ type: 'hotel', cityId: 42, hotelCode: '99', displayText: 'Example hotel' });
    assert.equal(h.id, 'hotel:99'); assert.equal(h.cityId, 42); assert.equal(h.hotelCode, '99');
    const l = H.destination({ type: 'location', cityId: 42, locationId: 'airport' });
    assert.equal(l.id, 'location:airport'); assert.equal(l.locationId, 'airport');
    assert.equal(H.destination({ cityId: 42, cityName: 'Delhi' }).id, 42);
});
test('all modified view scripts parse after Razor expression substitution', () => {
    for (const file of ['ShowHotel/ShowHotel.cshtml', 'SearchHotelDetails/SearchHotelDetails.cshtml', 'HotelDetailsView/HotelDetailsView.cshtml', 'HotelBooking/Index.cshtml']) {
        const source = fs.readFileSync(path.join(__dirname, '../ALNASA.PORTAL.UI/Views', file), 'utf8');
        for (const match of source.matchAll(/<script(?:\s[^>]*)?>([\s\S]*?)<\/script>/g)) {
            const js = match[1].replace(/@Html.Raw\([^)]*\)/g, '/api/').replace(/@Url.Action\([^)]*\)/g, '/HotelBooking').replaceAll('@@', '@');
            new vm.Script(js, { filename: file });
        }
    }
});
