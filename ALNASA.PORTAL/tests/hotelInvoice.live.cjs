// Run manually with the local backend running: node tests/hotelInvoice.live.cjs
// Uses test invoice data only; does not create or modify a hotel booking.
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const invoice = require('../ALNASA.PORTAL.UI/Content/app/js/hotelInvoice.js');
const root = path.join(__dirname, '..');
const view = fs.readFileSync(path.join(root, 'ALNASA.PORTAL.UI/Views/HotelBooking/Index.cshtml'), 'utf8');
const config = fs.readFileSync(path.join(root, 'ALNASA.PORTAL.UI/Web.config'), 'utf8');
const base = /key="HotelApiBaseUrl"\s+value="([^"]+)"/.exec(config)[1];
const api = process.env.HOTEL_INVOICE_API_BASE || base;
const origin = process.env.HOTEL_INVOICE_FRONTEND_ORIGIN || 'http://localhost:57999';
const fixture = require('./fixtures/hotel-invoice.json');
const start = view.indexOf('async function request('), end = view.indexOf('\nfunction extractHotelApiError', start);
const context = { api, state: {}, data: x => x, AbortController, setTimeout, clearTimeout,
    fetch: (url, options) => fetch(url, { ...options, headers: { ...options.headers, Origin: origin }, signal: AbortSignal.any([options.signal, AbortSignal.timeout(10000)]) }) };
vm.runInNewContext(view.slice(start, end), context);
(async () => {
    const payload = invoice.build({ booking: fixture });
    const response = await context.request('HotelInvoice/generate', {
        method: 'POST', headers: { 'Content-Type': 'application/json', Accept: 'application/pdf' }, body: JSON.stringify(payload)
    }, true);
    assert.equal(response.status, 200);
    assert.match(response.headers.get('Content-Type'), /^application\/pdf/);
    assert.equal(response.headers.get('Access-Control-Allow-Origin'), origin);
    assert.match(response.headers.get('Access-Control-Expose-Headers'), /Content-Disposition/i);
    assert.equal(invoice.filename(response.headers.get('Content-Disposition'), payload.reservationNo), 'Hotel_Invoice_RES_123.pdf');
    assert.equal(await response.blob.slice(0, 5).text(), '%PDF-');
    const output = path.join(root, 'tmp/pdfs');
    fs.mkdirSync(output, { recursive: true });
    fs.writeFileSync(path.join(output, 'hotel-invoice.pdf'), Buffer.from(await response.blob.arrayBuffer()));
    console.log('PASS: real frontend request helper downloads backend PDF with filename and CORS headers');
    const sparse = structuredClone(fixture);
    delete sparse.bookingDetails.nights;
    sparse.bookingDetails.checkInDate = '2026-10-10T14:00:00+05:30';
    sparse.bookingDetails.checkOutDate = '2026-10-12T11:00:00+05:30';
    delete sparse.totals;
    for (const row of sparse.roomBreakup) {
        for (const key of ['extraCharges', 'discount', 'payments', 'refund', 'amountInclTax']) delete row[key];
    }
    const sparsePayload = invoice.build({ booking: sparse });
    assert.equal(Object.hasOwn(sparsePayload, 'totals'), false);
    assert.equal(Object.hasOwn(sparsePayload.bookingDetails, 'nights'), false);
    const sparseResponse = await context.request('HotelInvoice/generate', {
        method: 'POST', headers: { 'Content-Type': 'application/json', Accept: 'application/pdf' }, body: JSON.stringify(sparsePayload)
    }, true);
    assert.equal(sparseResponse.status, 200, await invoice.problem(sparseResponse.blob));
    assert.match(sparseResponse.headers.get('Content-Type'), /^application\/pdf/);
    assert.equal(await sparseResponse.blob.slice(0, 5).text(), '%PDF-');
    fs.writeFileSync(path.join(output, 'hotel-invoice-optional-fields.pdf'), Buffer.from(await sparseResponse.blob.arrayBuffer()));
    console.log('PASS: live POST without nights, optional charges or totals returns PDF');
    const invalid = await context.request('HotelInvoice/generate', {
        method: 'POST', headers: { 'Content-Type': 'application/json', Accept: 'application/pdf' }, body: '{}'
    }, true);
    assert.equal(invalid.status, 400);
    assert.match(await invoice.problem(invalid.blob), /ReservationNo|reservationNo/);
    console.log('PASS: live missing-field response is parsed as ValidationProblemDetails');
    const preflight = await fetch(api.replace(/\/$/, '') + '/HotelInvoice/generate', {
        method: 'OPTIONS', headers: { Origin: origin, 'Access-Control-Request-Method': 'POST', 'Access-Control-Request-Headers': 'content-type,accept' }, signal: AbortSignal.timeout(10000)
    });
    assert.equal(preflight.status, 204);
    assert.equal(preflight.headers.get('Access-Control-Allow-Origin'), origin);
    assert.match(preflight.headers.get('Access-Control-Allow-Methods'), /POST/);
    console.log('PASS: POST preflight permits configured frontend origin');
})().catch(error => { console.error(error.message); process.exitCode = 1; });
