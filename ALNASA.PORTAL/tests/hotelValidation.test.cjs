const { test } = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');
const path = require('node:path');
const validation = require('../ALNASA.PORTAL.UI/Content/app/js/hotelValidation.js');
const passenger = (extra = {}) => ({ firstName: 'Amit', middleName: '', lastName: 'Kumar', ...extra });
test('booking page script parses after Razor substitutions and has no duplicate functions', () => {
    const source = fs.readFileSync(path.join(__dirname, '../ALNASA.PORTAL.UI/Views/HotelBooking/Index.cshtml'), 'utf8');
    const js = source.split('<script>')[1].split('</script>')[0].replace('@Html.Raw(apiBase)', '/api/').replaceAll('@@', '@');
    new vm.Script(js);
    const names = [...js.matchAll(/^(?:async )?function (\w+)/gm)].map(m => m[1]);
    assert.equal(names.length, new Set(names).size);
});
test('nested Pascal/camel rules and string false are handled without loosening constraints', () => {
    const r = validation.rules({ HotelResult: [{ ValidationInfo: { PanMandatory: 'false', CorporateBokingAllowed: 'true', CorporateBookingsEnabled: true, SpaceAllowed: false, PanCountRequired: 2 } }], isPackageDetailsMandatory: true });
    assert.equal(r.pan, false); assert.equal(r.corporate, true); assert.equal(r.spaces, false);
    assert.equal(r.panCount, 2); assert.equal(r.packageFare, true); assert.equal(r.arrival, true);
});
test('traveller form preserves infant age and selects an adult lead in each room', () => {
    const source = fs.readFileSync(path.join(__dirname, '../ALNASA.PORTAL.UI/Views/HotelBooking/Index.cshtml'), 'utf8');
    const renderer = source.slice(source.indexOf('function renderTravellers('), source.indexOf('function travellerPayload('));
    const target = { innerHTML: '' };
    const context = { HotelValidation: validation, $: () => target, guestCount: () => [
        { room: 1, type: 'Adult', age: '' }, { room: 1, type: 'Child', age: 0 }, { room: 2, type: 'Adult', age: '' }
    ] };
    vm.runInNewContext(renderer + '\nrenderTravellers({isPassportMandatory:true});', context);
    assert.match(target.innerHTML, /min="0" max="17" value="0"/);
    assert.match(target.innerHTML, /name="lead-2"[^>]*checked/);
    assert.equal((target.innerHTML.match(/class="passport"/g) || []).length, 3);
    assert.equal((target.innerHTML.match(/ disabled\//g) || []).length, 1);
});
test('unique PAN count, format, and mandatory minimum are enforced', () => {
    const r = validation.rules({ ValidationInfo: { PanMandatory: true, PanCountRequired: 2 } });
    const p = passenger({ pan: 'abcpa1234b' }), q = passenger({ firstName: 'Ravi', pan: 'ABCPA1234B' });
    assert.throws(() => validation.validate([p, q], r, false), /2 unique/);
    q.pan = 'ABCPB1234C'; validation.validate([p, q], r, false);
    q.pan = 'invalid'; assert.throws(() => validation.validate([p, q], r, false), /valid PAN/);
    assert.throws(() => validation.validate([passenger()], validation.rules({ PanMandatory: true }), false), /1 unique/);
});
test('eligible Hold defers mandatory PAN to voucher while immediate booking still enforces it', () => {
    const r = validation.rules({ ValidationInfo: { PanMandatory: true, PanCountRequired: 2 } });
    const guests = [passenger(), passenger({ firstName: 'Ravi' })];
    assert.throws(() => validation.validate(guests, r, false, false), /2 unique/);
    validation.validate(guests, r, false, true);
    guests[0].pan = 'bad';
    assert.throws(() => validation.validate(guests, r, false, true), /valid PAN/);
    guests[0].pan = 'ABCPA1234B'; guests[1].pan = 'ABCPB1234C';
    validation.validate(guests, r, false, false);
});
test('name restrictions are dynamic and duplicate comparison ignores case', () => {
    let r = validation.rules({ CharLimit: true, PaxNameMinLength: 2, PaxNameMaxLength: 6 });
    assert.throws(() => validation.validate([passenger({ firstName: 'A' })], r, false), /length/);
    assert.throws(() => validation.validate([passenger({ firstName: 'A Raj' })], r, false), /spaces/);
    assert.throws(() => validation.validate([passenger({ lastName: "O'Neil" })], r, false), /special/);
    assert.throws(() => validation.validate([passenger(), passenger({ firstName: 'AMIT' })], r, false), /different/);
    r = validation.rules({ SamePaxNameAllowed: true, SpaceAllowed: true, SpecialCharAllowed: true, CharLimit: false, PaxNameMaxLength: 1 });
    assert.throws(()=>validation.validate([passenger({ firstName: 'Amit Raj', lastName: "O'Neil" })], r, false),/special/);
    validation.validate([passenger(), passenger()], r, false);
});
test('corporate and nationality restrictions', () => {
    assert.throws(() => validation.validate([passenger()], validation.rules({}), true), /not allowed/);
    assert.throws(() => validation.validate([passenger({ pan: 'ABCPA1234B' })], validation.rules({ CorporateBokingAllowed: true, CorporateBookingsEnabled: true }), true), /individual PAN/);
    validation.nationality('US', 'IN'); validation.nationality('IN', 'AE');
    assert.throws(() => validation.nationality('US', 'AE'), /Only Indian/);
    assert.throws(() => validation.nationality('US', ''), /missing/);
});
function container(fields, guests = []) {
    return { querySelector: key => fields[key] || null, querySelectorAll: () => guests };
}
test('required transport is collected with correct enum and local time', () => {
    const r = validation.rules({ IsPackageFare: true, IsPackageDetailsMandatory: true, DepartureDetailsMandatory: true });
    const transport = container({ '.transportId': { value: 'AB 777' }, '.transportTime': { value: '2026-10-21T12:43' }, '.transportType': { value: '0' } });
    const c = container({ '#ArrivalTransport': transport, '#DepartureTransport': transport });
    const fields = validation.bookingFields([passenger()], r, c);
    assert.equal(fields.isPackageFare, true); assert.equal(fields.arrivalTransport.arrivalTransportType, 0);
    assert.equal(fields.departureTransport.time, '2026-10-21T12:43:00');
    transport.querySelector('.transportId').value = '';
    assert.throws(() => validation.bookingFields([passenger()], r, c), /transport details/);
});
test('GST is sent per passenger only for an allowed corporate booking', () => {
    const values = ['Address', '1234567890', 'Company', 'GST123', 'company@example.com'];
    const guest = container(Object.fromEntries(validation.gstFields.map((f, i) => ['.' + f, { value: values[i] }])));
    const checkbox = { checked: true }, c = container({ '#isCorporate': checkbox, '#corporatePan': { value: 'AAACA1234A' } }, [guest]);
    const r = validation.rules({ CorporateBokingAllowed: true, CorporateBookingsEnabled: true, GSTAllowed: true });
    let p = passenger({pan:"ABCCA1234D"}); validation.bookingFields([p], r, c); assert.equal(p.gstCompanyName, 'Company');
    checkbox.checked = false; p = passenger(); validation.bookingFields([p], r, c); assert.equal(p.gstCompanyName, undefined);
    checkbox.checked = true; guest.querySelector('.GSTNumber').value = '';
    assert.throws(() => validation.bookingFields([passenger({pan:"ABCCA1234D"})], r, c), /Complete all GST/);
});
