const {test}=require('node:test');
const assert=require('node:assert/strict');
const invoice=require('../ALNASA.PORTAL.UI/Content/app/js/hotelInvoice.js');
function state(){return {booking:{reservationNo:'RES/123',hotel:{name:'Actual hotel'},primaryGuest:{name:'Actual guest'},bookingDetails:{nights:2},roomBreakup:[{roomName:'Twin',roomRate:4000,extraAdult:0,extraChild:0,extraCharges:0,discount:0,tax:720,payments:4720,refund:0,amountInclTax:4720}],totals:{totalRoomPriceExclTax:4000,totalDiscount:0,refund:0,totalExtraCharges:0,totalTax:720,totalAmountInclTax:4720,totalPaidAmount:4720,payAtHotel:0}}};}
test('maps supplied amounts unchanged and refuses missing data without inventing zero',()=>{
 const s=state(),p=invoice.build(s);assert.deepEqual(p.roomBreakup,s.booking.roomBreakup);assert.deepEqual(p.totals,s.booking.totals);assert.equal(p.bookingDetails.roomSummary,'Twin');
 for(const mutate of [s=>delete s.booking.reservationNo,s=>s.booking.hotel.name='',s=>s.booking.primaryGuest.name='',s=>s.booking.bookingDetails.nights=0,s=>s.booking.roomBreakup=[],s=>s.booking.roomBreakup=[null],s=>s.booking.roomBreakup=Array(201).fill({}),s=>s.booking.roomBreakup[0].tax='720',s=>s.booking.currency='USD']){const s=state();mutate(s);assert.throws(()=>invoice.build(s));}
});
test('maps real booking reference, guest and stay dates',()=>{
 const s=state();s.booking.bookingRefNo=s.booking.reservationNo;delete s.booking.reservationNo;delete s.booking.primaryGuest;s.leadGuest={firstName:'Real',lastName:'Guest',phoneno:'123'};s.booking.bookingDetails={};s.bookingSummary={checkIn:'2026-10-10',checkOut:'2026-10-12'};
 const p=invoice.build(s);assert.equal(p.primaryGuest.name,'Real Guest');assert.equal(p.primaryGuest.phone,'123');assert.equal(p.bookingDetails.nights,undefined);assert.equal(p.bookingDetails.checkInDate,'2026-10-10');
});
test('filename prefers UTF-8, handles malformed encoding and sanitizes fallback',()=>{
 assert.equal(invoice.filename("attachment; filename=old.pdf; filename*=UTF-8''Invoice%20%E2%82%B9.pdf",'x'),'Invoice \u20b9.pdf');
 assert.equal(invoice.filename("attachment; filename*=UTF-8''bad%ZZ; filename=basic.pdf",'x'),'basic.pdf');
 assert.equal(invoice.filename(null,'RES/123'),'Hotel_Invoice_RES_123.pdf');
 assert.equal(invoice.filename('attachment; filename=""; filename*=""','RES/123'),'Hotel_Invoice_RES_123.pdf');
});
test('maps authoritative supplier guests, address, invoice number and occupancy after reload',()=>{
 const s=state();delete s.booking.primaryGuest;s.booking.invoiceNo='INV-A';s.booking.addressLine1='First line';s.booking.addressLine2='Second line';s.booking.rooms=[{adultCount:2,childCount:1,hotelPassenger:[{firstName:'Booked',lastName:'Guest',leadPassenger:true,phoneno:'123',gstNumber:'GST-1',gstCompanyName:'Company'}]}];
 s.leadGuest={firstName:'Stale',lastName:'Guest'};
 const p=invoice.build(s);assert.equal(p.primaryGuest.name,'Booked Guest');assert.equal(p.primaryGuest.gstin,'GST-1');assert.equal(p.primaryGuest.companyName,'Company');assert.equal(p.invoiceNumber,'INV-A');assert.equal(p.hotel.address,'First line, Second line');assert.equal(p.bookingDetails.paxSummary,'2 adults, 1 children');
});
test('PascalCase contract and GSTIN are preserved',()=>{
 const pascal=v=>Array.isArray(v)?v.map(pascal):v&&typeof v==='object'?Object.fromEntries(Object.entries(v).map(([k,x])=>[k==='gstin'?'GSTIN':k[0].toUpperCase()+k.slice(1),pascal(x)])):v;
 const s=state();s.booking.primaryGuest.gstin='GST-TEST';const p=invoice.build({booking:pascal(s.booking)});assert.equal(p.primaryGuest.gstin,'GST-TEST');assert.deepEqual(p.totals,s.booking.totals);
});
test('normalizes calendar dates and leaves nights calculation to backend',()=>{
 const s=state();s.booking.bookingDetails={checkInDate:'2026-10-10T14:00:00+05:30',checkOutDate:'2026-10-12T11:00:00+05:30'};assert.deepEqual(JSON.parse(JSON.stringify(invoice.build(s).bookingDetails)),{checkInDate:'2026-10-10',checkOutDate:'2026-10-12',roomSummary:'Twin'});
 s.booking.bookingDetails={checkInDate:'2026-02-30',checkOutDate:'2026-03-04'};assert.throws(()=>invoice.build(s),/nights/);
});
test('non-INR room currency is rejected even if top-level currency is absent',()=>{
 const s=state();s.booking.roomBreakup[0].priceBreakUp={currencyCode:'USD'};assert.throws(()=>invoice.build(s),/INR/);
});
test('reads nested supplier price amounts from the same booking without inventing payments',()=>{
 const s=state(),row=s.booking.roomBreakup[0];
 s.booking.rooms=[{roomName:row.roomName,roomTypeName:'Twin room',priceBreakUp:{currencyCode:'INR',roomRate:row.roomRate,roomTax:row.tax,roomExtraGuestCharges:0,roomChildCharges:0},baseCurrencyPrice:{currencyCode:'INR',otherCharges:0,discount:0},payments:row.payments,refund:row.refund,amountInclTax:row.amountInclTax}];delete s.booking.roomBreakup;
 const p=invoice.build(s);assert.equal(p.roomBreakup[0].roomRate,4000);assert.equal(p.roomBreakup[0].tax,720);assert.equal(p.roomBreakup[0].payments,4720);assert.equal(p.roomBreakup[0].roomType,'Twin room');
 delete s.booking.rooms[0].payments;assert.equal(Object.hasOwn(invoice.build(s).roomBreakup[0],'payments'),false);
});
test('Blob ProblemDetails and invalid JSON are safely handled',async()=>{
 assert.equal(await invoice.problem(new Blob([JSON.stringify({title:'Invalid',detail:'Check invoice',errors:{nights:['Required']}})])),'Invalid\nCheck invoice\nRequired');
 assert.equal(await invoice.problem(new Blob(['<html>error</html>'])), '');
});
test('missing nights, optional charges and totals do not block POST; unknown money is omitted',async()=>{
 const s=state();s.booking.bookingDetails={checkInDate:'2026-10-10T14:00:00+05:30',checkOutDate:'2026-10-12T11:00:00+05:30'};
 s.booking.roomBreakup=[{roomType:'Twin',roomRate:0,tax:0,payments:null,refund:undefined}];delete s.booking.totals;
 const button={disabled:false,textContent:'Download / print voucher'},messages=[];let calls=0;
 await invoice.download(button,s,async(path,options,pdf)=>{
  calls++;assert.equal(path,'HotelInvoice/generate');assert.equal(options.method,'POST');assert.equal(pdf,true);
  const p=JSON.parse(options.body);assert.equal(p.bookingDetails.checkInDate,'2026-10-10');assert.equal(p.bookingDetails.checkOutDate,'2026-10-12');assert.equal(Object.hasOwn(p.bookingDetails,'nights'),false);
  assert.deepEqual(p.roomBreakup,[{roomType:'Twin',roomRate:0,tax:0}]);assert.equal(Object.hasOwn(p,'totals'),false);
  return {ok:false,blob:new Blob(['{"title":"Backend validation message"}'])};
 },text=>messages.push(text));
 assert.equal(calls,1);assert.deepEqual(messages,['Backend validation message']);assert.equal(button.disabled,false);
 s.booking.totals={payAtHotel:0,refund:null};const p=invoice.build(s);assert.deepEqual(p.totals,{payAtHotel:0});
 s.booking.bookingDetails.nights=0;assert.equal(Object.hasOwn(invoice.build(s).bookingDetails,'nights'),false);
});
test('downloads PDF, prevents double clicks, delays revocation, and restores state on errors',async()=>{
 const events=[],messages=[],button={disabled:false,textContent:'Download / print voucher'};
 const old={document:global.document,setTimeout:global.setTimeout,create:URL.createObjectURL,revoke:URL.revokeObjectURL};
 let cleanup;
 global.document={body:{appendChild(){events.push('append')}},createElement(){return {click(){events.push(this.download)},remove(){events.push('remove')}}}};
 global.setTimeout=(fn,delay)=>{assert.equal(delay,1000);cleanup=fn;};URL.createObjectURL=()=>{events.push('url');return 'blob:test'};URL.revokeObjectURL=()=>events.push('revoke');
 const response=(ok,type,body)=>({ok,headers:new Headers({'Content-Type':type,'Content-Disposition':'attachment; filename=invoice.pdf'}),blob:new Blob([body])});
 try{
  let finish,calls=0;
  const request=async(path,options,pdf)=>{calls++;assert.equal(path,'HotelInvoice/generate');assert.equal(options.method,'POST');assert.equal(options.headers.Accept,'application/pdf');assert.equal(pdf,true);return new Promise(r=>finish=r)};
  const first=invoice.download(button,state(),request,(...v)=>messages.push(v));assert.equal(button.textContent,'Downloading...');await invoice.download(button,state(),request,()=>{});assert.equal(calls,1);
  finish(response(true,'application/pdf','%PDF-1.4\nfixture'));await first;assert.deepEqual(events,['url','append','invoice.pdf','remove']);cleanup();assert.equal(events.at(-1),'revoke');assert.equal(button.disabled,false);assert.equal(button.textContent,'Download / print voucher');
  events.length=0;
  for(const r of [response(false,'application/problem+json','{"title":"Invalid invoice"}'),response(true,'text/html','error'),response(true,'application/pdf','not a PDF')])await invoice.download(button,state(),async()=>r,(...v)=>messages.push(v));
  await invoice.download(button,state(),async()=>{throw new TypeError('Failed to fetch')},(...v)=>messages.push(v));
  const missing=state();delete missing.booking.reservationNo;await invoice.download(button,missing,()=>assert.fail('must not send invalid data'),(...v)=>messages.push(v));
  assert.deepEqual(events,[]);assert.ok(messages.some(v=>v[0]==='Invalid invoice'));assert.ok(messages.some(v=>v[0].includes('Check your connection')));assert.equal(button.disabled,false);
 }finally{global.document=old.document;global.setTimeout=old.setTimeout;URL.createObjectURL=old.create;URL.revokeObjectURL=old.revoke;}
});

test('Print PDF fetches selected booking before invoice POST and prevents duplicate lookups',async()=>{
 const contract=require('../ALNASA.PORTAL.UI/Content/app/js/hotelBookingContract.js');
 const selected={booking:{bookingId:17,bookingRefNo:'REF-17'},bookingSummary:{checkIn:'2099-01-01',checkOut:'2099-01-02'},leadGuest:{firstName:'Stale',lastName:'Name'}};
 const fresh=state().booking;fresh.bookingId=17;fresh.reservationNo='REF-17';delete fresh.bookingDetails;fresh.checkInDate='2026-10-10T23:00:00-08:00';fresh.checkOutDate='2026-10-12T11:00:00+05:30';delete fresh.totals;
 let resolveLookup;const calls=[],messages=[],button={disabled:false,textContent:'Download / print voucher'};
 const request=async(path,options)=>{calls.push([path,JSON.parse(options.body)]);if(path==='hotels/booking-detail')return new Promise(r=>resolveLookup=r);return {ok:false,blob:new Blob(['{"title":"Test server error"}'])};};
 const load=()=>invoice.bookingForInvoice(selected,request,contract,'103.120.45.10');
 const first=invoice.download(button,selected,request,m=>messages.push(m),load);
 await invoice.download(button,selected,request,m=>messages.push(m),load);
 assert.equal(calls.length,1);assert.deepEqual(calls[0],['hotels/booking-detail',{endUserIp:'103.120.45.10',bookingId:17}]);assert.equal(button.disabled,true);
 resolveLookup(fresh);await first;
 assert.equal(calls[1][0],'HotelInvoice/generate');const sent=calls[1][1];assert.equal(sent.bookingDetails.checkInDate,'2026-10-10');assert.equal(sent.bookingDetails.checkOutDate,'2026-10-12');assert.equal(sent.primaryGuest.name,'Actual guest');assert.equal(sent.reservationNo,'REF-17');assert.equal(sent.roomBreakup[0].roomRate,4000);assert.equal(Object.hasOwn(sent,'totals'),false);assert.equal(Object.hasOwn(sent.bookingDetails,'nights'),false);assert.equal(button.disabled,false);assert.deepEqual(messages,['Test server error']);
});
test('fresh lookup lacking stay reports endpoint and response structure, without stale dates or personal values',async()=>{
 const contract=require('../ALNASA.PORTAL.UI/Content/app/js/hotelBookingContract.js');const fresh=state().booking;delete fresh.bookingDetails;fresh.checkInDate=null;
 const selected={booking:{bookingId:17},bookingSummary:{checkIn:'2026-10-10',checkOut:'2026-10-12'}};
 await assert.rejects(invoice.bookingForInvoice(selected,async()=>fresh,contract,'103.120.45.10'),e=>{assert.match(e.message,/POST \/api\/hotels\/booking-detail/);assert.match(e.message,/"checkInDate":"null"/);assert.doesNotMatch(e.message,/Actual guest|Actual hotel/);return true});
 fresh.nights=3;assert.equal(invoice.build(await invoice.bookingForInvoice(selected,async()=>fresh,contract,'103.120.45.10')).bookingDetails.nights,3);
 fresh.bookingId=99;await assert.rejects(invoice.bookingForInvoice(selected,async()=>fresh,contract,'103.120.45.10'),/different booking ID/);
});
test('lookup failure stops invoice generation and restores button state',async()=>{
 const button={disabled:false,textContent:'Download / print voucher'},messages=[];
 await invoice.download(button,state(),()=>assert.fail('invoice POST must not run'),m=>messages.push(m),async()=>{throw Error('Booking details unavailable')});
 assert.deepEqual(messages,['Booking details unavailable']);assert.equal(button.disabled,false);
});
