const {test}=require('node:test');
const assert=require('node:assert/strict');
const fs=require('node:fs'),path=require('node:path'),vm=require('node:vm');
const explorer=require('../ALNASA.PORTAL.UI/Content/app/js/hotelRatePresentation.js');
const escapeHelper=require('../ALNASA.PORTAL.UI/Content/app/js/hotelExplorer.js');
const contract=require('../ALNASA.PORTAL.UI/Content/app/js/hotelBookingContract.js');
const validation=require('../ALNASA.PORTAL.UI/Content/app/js/hotelValidation.js');
const selection={bookingCode:'offer',expectedCurrency:'INR',expectedSellingPrice:999,hotel:{hotelName:'Hotel'},room:{name:['Old room'],mealType:'Old meal'}};
const prebook={hotelResult:[{currency:'INR',rateConditions:['<p>Late arrival</p>'],rooms:[{bookingCode:'offer',name:['Verified room'],totalFare:120,netAmount:99.12345678,mealType:'Breakfast_For_2',inclusion:'Breakfast',roomPromotion:[['Promotion <one>'],['Promotion two']],supplements:[[{description:'City tax',price:0,currency:'AED',type:'AtProperty',isMandatory:true}]],amenities:['WiFi'],cancelPolicies:[{fromDate:'10-12-2026 00:00:00',chargeType:'Fixed',cancellationCharge:0},{fromDate:'12-12-2026 00:00:00',chargeType:'Percentage',cancellationCharge:100}]}]}]};
test('PreBook overview uses published fare and retains nested supplier room facts',()=>{
 const model=explorer.rateDetails(prebook,selection);
 assert.equal(model.totalFare,120);assert.deepEqual(model.promotions,['Promotion <one>','Promotion two']);assert.equal(model.supplements[0].price,0);
 const target={innerHTML:''};
 const context={HotelExplorer:escapeHelper,HotelRatePresentation:explorer,HotelBookingContract:contract,Intl};
 vm.runInNewContext(fs.readFileSync(path.join(__dirname,'../ALNASA.PORTAL.UI/Content/app/js/hotelBookingOverview.js'),'utf8'),context);
 context.renderHotelBookingOverview(selection,prebook,{checkIn:'2026-12-10',checkOut:'2026-12-13',rooms:[{adults:2,children:0,childrenAges:[]}]},target);
 for(const text of ['120.00','Breakfast For 2','Breakfast','Promotion &lt;one&gt;','Promotion two','City tax','AED','Pay at property','WiFi','Late arrival','until before 2026-12-12','100%'])assert.ok(target.innerHTML.includes(text),text);
 assert.ok(!target.innerHTML.includes('[object Object]'));
 assert.ok(!target.innerHTML.includes('99.12345678'));
 assert.ok(!target.innerHTML.includes('Base Net Amount'));
 assert.equal(contract.snapshot(prebook,'offer',1).netAmount,99.12345678);
});
test('B2B PreBook overview displays TotalFare and does not substitute NetAmount or B2C selling floor',()=>{
 const b2bSelection={...selection,expectedSellingPrice:150};
 const b2bPrebook={hotelResult:[{currency:'INR',rooms:[{bookingCode:'offer',totalFare:120,recommendedSellingRate:150,netAmount:99.12345678,name:['Verified room']}]}]};
 const target={innerHTML:''};
 const context={HotelExplorer:escapeHelper,HotelRatePresentation:explorer,HotelBookingContract:contract,Intl,window:{__HOTEL_DISTRIBUTION__:'B2B'}};
 vm.runInNewContext(fs.readFileSync(path.join(__dirname,'../ALNASA.PORTAL.UI/Content/app/js/hotelBookingOverview.js'),'utf8'),context);
 context.renderHotelBookingOverview(b2bSelection,b2bPrebook,{checkIn:'2026-12-10',checkOut:'2026-12-11',rooms:[{adults:1,children:0,childrenAges:[]}]},target);
 assert.ok(target.innerHTML.includes('120.00'));
 assert.ok(!target.innerHTML.includes('150.00'));
 assert.ok(!target.innerHTML.includes('99.12345678'));
});
test('missing published price and meal are not replaced by net amount or invented board basis',()=>{
 const model=explorer.rateDetails({hotelResult:[{rooms:[{bookingCode:'offer',netAmount:99}]}]},selection);
 assert.equal(model.totalFare,null);assert.equal(model.meal,'Not supplied');
});
test('booking child ages remain 13–17 and require no conversion to adults',()=>{
 const rooms=[{adults:1,children:2,childrenAges:[13,17]}];
 assert.deepEqual(validation.occupancy(rooms),rooms);
 const guests=[{roomNo:1,paxType:1,age:30,leadPassenger:true},{roomNo:1,paxType:2,age:13},{roomNo:1,paxType:2,age:17}];
 assert.deepEqual(validation.roomPassengers(guests,rooms)[0].filter(p=>p.paxType===2).map(p=>p.age),[13,17]);
});
test('cancellation effective ranges are UTC and stay within each room index',()=>{
 const lines=explorer.cancellationSchedule([
  {index:1,fromDate:'10-12-2026 00:00:00',chargeType:'Fixed',cancellationCharge:0},
  {index:2,fromDate:'11-12-2026 00:00:00',chargeType:'Fixed',cancellationCharge:50},
  {index:1,fromDate:'12-12-2026 00:00:00',chargeType:'Percentage',cancellationCharge:100}
 ],'INR');
 assert.match(lines[0],/From 2026-12-10 00:00:00 UTC until before 2026-12-12 00:00:00 UTC: No cancellation charge/);
 assert.match(lines[1],/INR 50/);assert.match(lines[2],/100% of total fare/);
 assert.equal(explorer.utcText('2026-12-10T06:30:00+05:30'),'2026-12-10 01:00:00 UTC');
 assert.equal(explorer.utcDate('31-02-2026 00:00:00'),null);
 assert.ok(!explorer.cancellationSchedule([{fromDate:'10-12-2026 00:00:00'}],'INR')[0].includes('No cancellation charge'));
 assert.match(explorer.cancellationSchedule([{fromDate:'10-12-2026 00:00:00',chargeType:'Fixed'}],'INR')[0],/charge not supplied/);
 const searchResults=fs.readFileSync(path.join(__dirname,'../ALNASA.PORTAL.UI/Content/app/js/hotelResults.js'),'utf8');
 assert.ok(searchResults.includes('HotelRatePresentation.cancellationSchedule(policies'));
 assert.ok(searchResults.includes('Cancellation policy (UTC)'));
});
test('B2B direct search cards show supplier cancellation ranges in UTC',()=>{
 const view=fs.readFileSync(path.join(__dirname,'../ALNASA.PORTAL.UI/Views/HotelBooking/Index.cshtml'),'utf8');
 const start=view.indexOf('function renderResults(response){'),end=view.indexOf('function choose(',start);
 assert.ok(start>=0&&end>start);
 const element={innerHTML:''},context={HotelExplorer:escapeHelper,HotelRatePresentation:explorer,
  $:id=>element,list:x=>x.hotels||[],hotelField:(h,...keys)=>keys.map(k=>h?.[k]).find(v=>v!=null)||'',hotelImages:()=>[],
  money:(v,c)=>`${c} ${v}`,state:{},show(){}};
 vm.runInNewContext(view.slice(start,end),context);
 context.renderResults({hotels:[{hotelName:'Verified Hotel',currency:'INR',rooms:[{roomName:'Deluxe',sellingPrice:120,cancelPolicies:[
  {index:'1',fromDate:'10-12-2026 00:00:00',chargeType:'Fixed',cancellationCharge:0},
  {index:'1',fromDate:'12-12-2026 00:00:00',chargeType:'Percentage',cancellationCharge:100}
 ]}]}]});
 for(const value of ['Cancellation policy (UTC)','No cancellation charge','until before 2026-12-12 00:00:00 UTC','100% of total fare'])assert.ok(element.innerHTML.includes(value),value);
});
test('B2B Hold button enables for a future supplier LCD and explains missing or expired deadlines',()=>{
 for(const file of ['../ALNASA.PORTAL.UI/Views/HotelBooking/Index.cshtml','../net8/ALNASA.PORTAL.UI/Views/HotelBooking/Index.cshtml']){
  const view=fs.readFileSync(path.join(__dirname,file),'utf8');
  const start=view.indexOf('function updateHoldButton(){'),end=view.indexOf('function showHeldBooking()',start);
  assert.ok(start>=0&&end>start,file);
  const elements={holdButton:{disabled:true},holdAvailabilityNote:{textContent:''}};
  const context={HotelRatePresentation:explorer,$:id=>elements[id],state:{selected:{bookingCode:'offer'},prebook:{hotelResult:[{currency:'INR',rooms:[{bookingCode:'offer',totalFare:120,netAmount:100,lastCancellationDate:'2027-04-11 23:59:59'}]}]}}};
  vm.runInNewContext(view.slice(start,end),context);
  context.updateHoldButton();
  assert.equal(elements.holdButton.disabled,false,file);
  assert.match(elements.holdAvailabilityNote.textContent,/Hold is available/,file);
  assert.match(elements.holdAvailabilityNote.textContent,/2027-04-11 23:59:59 UTC/,file);
  context.state.prebook={hotelResult:[{currency:'INR',rooms:[{bookingCode:'offer',totalFare:120,netAmount:100}]}]};
  context.updateHoldButton();
  assert.equal(elements.holdButton.disabled,true,file);
  assert.match(elements.holdAvailabilityNote.textContent,/did not return a verifiable last cancellation date/,file);
  context.state.prebook={hotelResult:[{currency:'INR',rooms:[{bookingCode:'offer',totalFare:120,netAmount:100,lastCancellationDate:'2026-11-27 23:59:59'}]}]};
  context.updateHoldButton();
  assert.equal(elements.holdButton.disabled,true,file);
  assert.match(elements.holdAvailabilityNote.textContent,/cancellation deadline .* has passed/,file);
 }
});
test('PreBook root LastCancellationDeadline alias enables Hold when supplier supplies the future LCD',()=>{
 const rate=explorer.rateDetails({lastCancellationDeadline:'2027-04-11 23:59:59'},selection);
 assert.equal(rate.cancellationDeadline,'2027-04-11 23:59:59');
 assert.equal(explorer.holdAvailable(rate),true);
});
test('changed Book terms show only supplier TotalFare and returned cancellation schedule',()=>{
 const view=fs.readFileSync(path.join(__dirname,'../ALNASA.PORTAL.UI/Views/HotelBooking/Index.cshtml'),'utf8');
 const start=view.indexOf('function reviewChangedTerms(response){'),end=view.indexOf('function setDates()',start);
 assert.ok(start>=0&&end>start);
 const elements={acceptChange:{checked:true},prebookSummary:{textContent:''},policy:{textContent:''},priceChange:{classList:{remove(){}}}};
 const context={state:{selected:{expectedCurrency:'INR'}},$:id=>elements[id],HotelBookingContract:contract,HotelRatePresentation:explorer,
  money:(amount,currency)=>`${currency} ${amount}`,show(){},message(){}};
 vm.runInNewContext(view.slice(start,end),context);
 context.reviewChangedTerms({totalFare:155.75,netAmount:99,currency:'INR',cancelPolicies:[
  {fromDate:'10-12-2026 00:00:00',chargeType:'Fixed',cancellationCharge:0},
  {fromDate:'12-12-2026 00:00:00',chargeType:'Percentage',cancellationCharge:100}
 ]});
 assert.match(elements.prebookSummary.textContent,/155\.75/);
 assert.doesNotMatch(elements.prebookSummary.textContent,/99/);
 assert.match(elements.policy.textContent,/No cancellation charge/);
 assert.match(elements.policy.textContent,/100% of total fare/);
});
const confirmed={bookingId:7,responseStatus:1,error:{errorCode:0},hotelBookingStatus:'Confirmed',voucherStatus:false};
test('corporate launch defaults off even when supplier allows corporate, and held is not issued',()=>{
 assert.equal(validation.rules({CorporateBokingAllowed:true}).corporate,false);
 assert.equal(contract.successful(confirmed),false);
 assert.equal(contract.unvouchered(confirmed),true);
 assert.equal(explorer.holdAvailable({voucherDeadline:'2026-12-10T00:00:00Z',cancellationDeadline:'2026-12-09T00:00:00Z'},Date.parse('2026-12-01T00:00:00Z')),true);
 assert.equal(explorer.holdAvailable({voucherDeadline:'2026-12-10T00:00:00Z'},Date.parse('2026-12-01T00:00:00Z')),false);
 assert.equal(explorer.holdAvailable({voucherDeadline:'invalid',cancellationDeadline:'2026-12-09T00:00:00Z'}),false);
});
test('held booking generates actual supplier voucher before PDF and skips already issued vouchers',async()=>{
 const calls=[];
 const request=async (url,options)=>{calls.push([url,JSON.parse(options.body)]);return url.endsWith('booking-detail')?confirmed:{...confirmed,voucherStatus:true};};
 const result=await contract.generateVoucher(confirmed,request,'103.120.45.10');
 assert.equal(result.voucherStatus,true);assert.deepEqual(calls.map(c=>c[0]),['hotels/booking-detail','hotels/generate-voucher']);
 assert.deepEqual(calls[1][1],{bookingId:7,endUserIp:'103.120.45.10'});
 calls.length=0;await contract.generateVoucher(confirmed,async url=>{calls.push(url);return {...confirmed,voucherStatus:true}},'103.120.45.10');
 assert.deepEqual(calls,['hotels/booking-detail']);
});
test('pending or mismatched vouchers cannot become successful document issuance',async()=>{
 await assert.rejects(()=>contract.generateVoucher(confirmed,async url=>url.endsWith('booking-detail')?confirmed:{...confirmed,voucherStatus:false,__httpStatus:202},'103.120.45.10'),/pending/);
 await assert.rejects(()=>contract.generateVoucher(confirmed,async()=>({...confirmed,bookingId:8}),'103.120.45.10'),/Verify/);
});
const passenger=extra=>({firstName:'Test',lastName:'Guest',...extra});
test('non-required PAN is removed and corporate mode uses one company PAN without bypassing guest validation',()=>{
 const p=[passenger({pan:'ABCPA1234B'})];validation.validate(p,validation.rules({}),false);assert.equal(p[0].pan,undefined);
 const guests=[passenger({pan:'ABCCA1234D'}),passenger({firstName:'Other',pan:'ABCCA1234D'})];
 const rules=validation.rules({CorporateBokingAllowed:true,CorporateBookingsEnabled:true});
 validation.validate(guests,rules,true,'ABCCA1234D');
 assert.equal(guests[0].pan,'ABCCA1234D');assert.equal(guests[1].pan,undefined);
 assert.throws(()=>validation.validate([passenger({firstName:'Invalid Name'})],rules,true,'ABCCA1234D'),/spaces|PAN/);
});
test('TBO max 6-room search cap is enforced in validation and UI views',()=>{
 assert.equal(validation.occupancy(Array.from({length:6},()=>({adults:1,children:0,childrenAges:[]}))).length,6);
 assert.throws(()=>validation.occupancy(Array.from({length:7},()=>({adults:1,children:0,childrenAges:[]}))),/Maximum 6 rooms/);
 for(const root of ['../ALNASA.PORTAL.UI/Views','../net8/ALNASA.PORTAL.UI/Views'])for(const name of ['ShowHotel/ShowHotel.cshtml','SearchHotelDetails/SearchHotelDetails.cshtml','HotelBooking/Index.cshtml']){
  const view=fs.readFileSync(path.join(__dirname,root,name),'utf8');assert.ok(/Maximum 6 rooms|Select 1 to 6 rooms/.test(view),`${root}/${name}`);
 }
 const b2bView=fs.readFileSync(path.join(__dirname,'../ALNASA.PORTAL.UI/Views/ShowHotel/ShowHotel.cshtml'),'utf8');
 assert.match(b2bView,/container\.html\(roomMarkup\.join\(''\)\)/);
 assert.match(b2bView,/paxRooms\.length !== Number\(\$\('#cmbRooms'\)\.val\(\)\)/);
 assert.match(b2bView,/noOfRooms: parseInt\(\$\("#cmbRooms"\)\.val\(\)\)/);
 assert.match(b2bView,/rooms: paxRooms/);
 const bookingView=fs.readFileSync(path.join(__dirname,'../net8/ALNASA.PORTAL.UI/Views/HotelBooking/Index.cshtml'),'utf8');
 assert.match(bookingView,/max="4" data-r="\$\{i\}" data-k="children"/);
 assert.match(bookingView,/<dialog id="voucherPanDialog"/);
 assert.match(bookingView,/generateVoucher\(state\.booking,request,window\.__HOTEL_END_USER_IP__,panRooms\)/);
 assert.match(fs.readFileSync(path.join(__dirname,'../ALNASA.PORTAL.UI/Content/app/js/hotelValidation.js'),'utf8'),/0-4 children/);
});
test('SearchHotelDetails room edits commit only on Done; closing the picker discards them',()=>{
 const view=fs.readFileSync(path.join(__dirname,'../ALNASA.PORTAL.UI/Views/SearchHotelDetails/SearchHotelDetails.cshtml'),'utf8');
 const start=view.indexOf('function showGuestsModal()'),end=view.indexOf('function viewRooms(',start);
 assert.ok(start>=0&&end>start);
 const nodes={
  guestsModal:{classList:{remove(){},add(){}}},
  roomsContainer:{innerHTML:'',children:[],appendChild(child){this.children.push(child);}},
  guestEditSummary:{textContent:''},
  btnRemoveRoom:{disabled:false,classList:{toggle(){}}},
  guestsInput:{value:'1 Room(s), 2 Adult(s)',focus(){}}
 };
 const context=vm.createContext({document:{
  body:{classList:{add(){},remove(){}}},
  getElementById:id=>nodes[id]||null,
  createElement:()=>({className:'',innerHTML:''})
 }});
 vm.runInContext('let rooms=[{adults:2,children:0,childAges:[]}]; let editingRooms=null;',context);
 vm.runInContext(view.slice(start,end),context);
 context.showGuestsModal();context.addRoom();
 assert.equal(vm.runInContext('rooms.length',context),1,'unconfirmed room must not mutate active search occupancy');
 assert.equal(vm.runInContext('editingRooms.length',context),2);
 assert.match(nodes.guestEditSummary.textContent,/Editing 2 room\(s\).*Changes apply when you press Done/);
 context.closeGuestsModal();
 assert.equal(vm.runInContext('rooms.length',context),1,'closing the picker must discard its room edits');
 context.showGuestsModal();context.addRoom();context.confirmGuests();
 assert.equal(vm.runInContext('rooms.length',context),2,'Done must commit the selected occupancy');
 assert.equal(nodes.guestsInput.value,'2 Room(s), 4 Adult(s)');
 assert.match(view,/max-height:\s*88dvh/);
 assert.match(view,/Child \(0-17 yrs\)/);
});
