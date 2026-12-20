const {test}=require('node:test');const assert=require('node:assert/strict');const fs=require('node:fs');const vm=require('node:vm');const V=require('../ALNASA.PORTAL.UI/Content/app/js/hotelValidation.js');
const now=new Date(2026,8,28,0,5);
test('past stays, same-day checkout and invalid calendar dates are rejected',()=>{
 for(const [a,b] of [['2026-09-27','2026-09-30'],['2026-09-28','2026-09-28'],['2026-09-29','2026-09-28'],['2026-02-30','2026-10-01'],['','2026-10-01'],['2026-13-01','2027-01-01']])assert.throws(()=>V.stayDates(a,b,now));
});
test('today is valid at local midnight and month/year/leap boundaries work',()=>{
 V.stayDates('2026-09-28','2026-09-29',now);V.stayDates('2026-12-31','2027-01-01',now);V.stayDates('2028-02-29','2028-03-01',now);
 assert.throws(()=>V.stayDates('2027-02-29','2027-03-01',now));
});
test('expired saved stay blocks prebook and booking before fetch',async()=>{
 const source=fs.readFileSync('ALNASA.PORTAL.UI/Views/HotelBooking/Index.cshtml','utf8');const start=source.indexOf('async function request('),end=source.indexOf('\nfunction show(',start);let calls=0;
 const c={HotelValidation:V,state:{search:{checkIn:'2000-01-01',checkOut:'2000-01-02'}},fetch:async()=>{calls++;},api:'/api/'};
 vm.runInNewContext(source.slice(start,end),c);
 for(const route of ['hotels/prebook','hotels/book'])await assert.rejects(c.request(route,{}),/past/);
 assert.equal(calls,0);
});

test('results modify-search accepts international destinations and applies nationality rules', () => {
 const source=fs.readFileSync('ALNASA.PORTAL.UI/Views/SearchHotelDetails/SearchHotelDetails.cshtml','utf8');
 const start=source.indexOf('function validateSearchState('),end=source.indexOf('function getSearchFingerprint(',start);
 const c={HotelValidation:V};vm.runInNewContext(source.slice(start,end),c);
 const d=new Date();d.setDate(d.getDate()+2);const iso=x=>`${x.getFullYear()}-${String(x.getMonth()+1).padStart(2,'0')}-${String(x.getDate()).padStart(2,'0')}`;
 const checkIn=iso(d);d.setDate(d.getDate()+1);
 const state={cityId:123,checkIn,checkOut:iso(d),guestNationality:'IN',destinationCountryCode:'AE',rooms:[{adults:1,children:0,childrenAges:[]}]};
 assert.equal(c.validateSearchState(state),null);
 assert.match(c.validateSearchState({...state,guestNationality:'US'}),/Only Indian/);
 assert.equal(c.validateSearchState({...state,guestNationality:'US',destinationCountryCode:'IN'}),null);
 assert.doesNotMatch(source,/countryCode: "IN"|indianResults|India-only suggestions/);
});
