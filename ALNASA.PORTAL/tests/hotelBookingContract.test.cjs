const {test}=require('node:test');const assert=require('node:assert/strict');const fs=require('node:fs');const vm=require('node:vm');
const C=require('../ALNASA.PORTAL.UI/Content/app/js/hotelBookingContract.js');const V=require('../ALNASA.PORTAL.UI/Content/app/js/hotelValidation.js');const E=require('../ALNASA.PORTAL.UI/Content/app/js/hotelExplorer.js');
const P=require('../ALNASA.PORTAL.UI/Content/app/js/hotelRatePresentation.js');
const source=fs.readFileSync(require('path').join(__dirname,'../ALNASA.PORTAL.UI/Views/HotelBooking/Index.cshtml'),'utf8');
function load(name,c){const a=source.search(new RegExp('^(async )?function '+name+'\\(','m')),rest=source.slice(a),n=rest.slice(1).search(/^(async )?function /m);assert.ok(a>=0);vm.runInNewContext(rest.slice(0,n<0?undefined:n+1),c);return c[name];}
const code='  opaque%2F|code  ',net=117128.709565741;
const success={bookingId:2199576,bookingRefNo:'REF',confirmationNo:'CONF',hotelBookingStatus:'Confirmed',responseStatus:1,error:{errorCode:0}};
function setup(request){const elements={},store=new Map(),events=[];let lookups=0,calls=0;const rooms=[{adults:1,children:0,childrenAges:[]}];const guests=[{roomNo:1,title:'Mr',firstName:'Ravi',lastName:'Test',paxType:1,age:30,leadPassenger:true,email:'ravi@example.com',phoneno:'9876543210'}];
 const c={HotelBookingContract:C,HotelRatePresentation:P,HotelValidation:{...V,bookingFields:()=>({isPackageFare:false,isCorporate:false,isPackageDetailsMandatory:false})},window:{__HOTEL_END_USER_IP__:'103.120.45.10'},state:{prebook:{},verifiedOffer:{bookingCode:code,netAmount:net,traceId:'TRACE'},selected:{bookingCode:code,hotel:{}},rooms,validation:{},destinationCountry:'IN',search:{checkIn:'2027-01-01',checkOut:'2027-01-02'}},$:id=>elements[id]||=( {value:id==='nationality'?'IN':'',checked:false,classList:{add(){},remove(){}}}),sessionStorage:{getItem:k=>store.get(k)||null,setItem:(k,v)=>store.set(k,v),removeItem:k=>store.delete(k)},travellerPayload:()=>guests,message:t=>events.push(t),show:step=>events.push(step),renderBookingDetails(){},updateHoldButton(){},showBookingSuccess(){},checkStatus:()=>{lookups++;},request:async(...args)=>{calls++;return request(...args);},money:(v,c)=>`${v} ${c}`};load('hotelField',c);load('toTboPassenger',c);load('reviewChangedTerms',c);load('voucherNameKey',c);load('book',c);return {c,elements,events,store,calls:()=>calls,lookups:()=>lookups};}
test('offer code is opaque and one offer amount covers two passenger rooms without recalculation',()=>{
 assert.equal(E.room({BookingCode:code}).code,code);
 const p={hotelResult:[{rooms:[{bookingCode:code,netAmount:net,name:['Room 1','Room 2']}]}]};assert.equal(C.snapshot(p,code,2).netAmount,net);
 assert.throws(()=>C.snapshot(p,'other',2),/BookingCode/);assert.throws(()=>C.snapshot(p,code,1),/allocation/);assert.throws(()=>C.snapshot({sellingPrice:10},code,1),/NetAmount/);
});
test('strict success requires HTTP 200, responseStatus, hotel status and zero supplier error',()=>{
 assert.equal(C.successful(success),true);for(const d of [{...success,responseStatus:0},{...success,error:{errorCode:5}},{...success,hotelBookingStatus:'Unconfirmed'},{hotelBookingStatus:'Confirmed'}])assert.equal(C.successful(d),false);assert.equal(C.successful(success,502),false);
});
test('detail lookup prefers booking ID and never sends reference as confirmation',()=>{
 assert.deepEqual(C.lookup({...success,bookingReference:'wrong'},'103.120.45.10'),{endUserIp:'103.120.45.10',bookingId:2199576});
 assert.deepEqual(C.lookup({confirmationNo:'C'},'103.120.45.10',{firstName:'Ravi',lastName:'Test'}),{endUserIp:'103.120.45.10',confirmationNo:'C',firstName:'Ravi',lastName:'Test'});
 assert.throws(()=>C.lookup({confirmationNo:'C'},'103.120.45.10'),/identifier/);assert.deepEqual(C.lookup({traceId:'T'},'103.120.45.10'),{endUserIp:'103.120.45.10',traceId:'T'});assert.throws(()=>C.ipv4('::1'));
});
test('held booking GenerateVoucher sends the entered PAN against supplier PaxId without storing it',async()=>{
 const calls=[],held={...success,voucherStatus:false};
 const result=await C.generateVoucher({...success,voucherStatus:false},async(url,options)=>{calls.push({url,body:options?.body?JSON.parse(options.body):null});return url==='hotels/booking-detail'?held:{...success,voucherStatus:true};},'103.120.45.10',[{hotelPassenger:[{paxId:101,pan:'ABCDE1234F'}]}]);
 assert.equal(result.voucherStatus,true);assert.equal(calls.length,2);assert.equal(calls[1].url,'hotels/generate-voucher');
 assert.deepEqual(calls[1].body,{bookingId:2199576,endUserIp:'103.120.45.10',hotelRoomsDetails:[{hotelPassenger:[{paxId:101,pan:'ABCDE1234F'}]}]});
 assert.equal(Object.keys(result).some(k=>/pan/i.test(k)),false);
});
test('passport mandatory flag, actual calendar dates, expiry and evidence masking',()=>{
 assert.equal(V.rules({ValidationInfo:{PassportMandatory:true}}).passport,true);assert.throws(()=>C.passport({passportNo:'P',passportIssueDate:'2020-02-30',passportExpDate:'2030-01-01'},true),/passport/);assert.throws(()=>C.passport({passportNo:'P',passportIssueDate:'2020-01-01',passportExpDate:'2021-01-01'},true),/passport/);C.passport({},false);
 assert.deepEqual(C.redact({email:'x@y.com',rooms:[{PAN:'ABCDE1234F',passportNo:'123',firstName:'Test'}],tboResponses:['raw']}),{email:'[REDACTED]',rooms:[{PAN:'[REDACTED]',passportNo:'[REDACTED]',firstName:'Test'}]});
});
test('double clicks and successful repeated submission produce exactly one Book',async()=>{
 let finish,payload;const h=setup(async(url,opts)=>{assert.equal(url,'hotels/book');payload=JSON.parse(opts.body);return new Promise(resolve=>finish=resolve);});const first=h.c.book();await h.c.book();assert.equal(h.calls(),1);finish(success);await first;await h.c.book();assert.equal(h.calls(),1);assert.equal(h.elements.bookButton.disabled,true);assert.equal(payload.netAmount,net);assert.equal(payload.bookingCode,code);assert.equal(payload.isVoucherBooking,true);assert.deepEqual(Object.keys(payload.hotelRoomsDetails[0]),['hotelPassenger']);assert.equal(h.c.state.prebook,null);
});
for(const status of [502,504,undefined])test(`uncertain Book ${status||'network'} is locked and checks details without retry`,async()=>{
 const h=setup(async()=>{const e=Error('Unavailable');e.httpStatus=status;e.data={traceId:'T'};throw e;});await h.c.book();await h.c.book();assert.equal(h.calls(),1);assert.equal(h.lookups(),1);assert.equal(h.elements.bookButton.disabled,true);assert.ok(h.store.size);
});
test('400 allows correction; 409 invalidates PreBook and requests new acceptance',async()=>{
 for(const status of [400,409]){const h=setup(async()=>{const e=Error('Changed');e.httpStatus=status;e.data={newNetAmount:123,isPriceChanged:true};throw e;});await h.c.book();assert.equal(h.c.state.bookLocked,false);assert.equal(h.store.size,0);if(status===409){assert.equal(h.c.state.prebook,null);assert.equal(h.c.state.verifiedOffer,null);assert.equal(h.elements.acceptChange.checked,false);assert.ok(h.events.includes('prebookStep'));}}
});
test('validation errors and supplier ProblemDetails retain actionable diagnostics',()=>{
 assert.equal(C.errorText({errors:{Age:['Age invalid'],Email:['Email invalid']}}),'Age invalid\nEmail invalid');assert.match(C.errorText({title:'Failure',detail:'Supplier balance',errorCode:42,traceId:'TRACE'}),/Supplier balance.*42.*TRACE/);
});

test('hold submits exact NetAmount with voucher issuance false only with verified future deadlines',async()=>{
 let payload,held=false;
 const h=setup(async(url,o)=>{payload=JSON.parse(o.body);return {...success,voucherStatus:false};});
 h.c.HotelRatePresentation=require('../ALNASA.PORTAL.UI/Content/app/js/hotelRatePresentation.js');
 h.c.state.prebook={lastCancellationDate:'2099-01-01T00:00:00Z',lastVoucherDate:'2099-01-01T00:00:00Z'};
 h.c.showHeldBooking=()=>{held=true;};
 await h.c.book(false);
 assert.equal(payload.isVoucherBooking,false);assert.equal(payload.netAmount,net);assert.equal(held,true);
 const blocked=setup(async()=>{throw Error('Should never dispatch');});blocked.c.HotelRatePresentation=h.c.HotelRatePresentation;
 await blocked.c.book(false);assert.equal(blocked.calls(),0);assert.equal(blocked.c.state.bookLocked,undefined);
});

test('B2B Hold button accepts future LastCancellationDeadline when optional LastVoucherDate is absent',()=>{
 const button={disabled:true},note={textContent:''};
 const c={HotelRatePresentation:P,state:{prebook:{hotelResult:[{rooms:[{bookingCode:'hold-code',lastCancellationDeadline:'11-04-2027 23:59:59',isRefundable:true}]}]},selected:{bookingCode:'hold-code'}},$:id=>id==='holdButton'?button:note};
 load('updateHoldButton',c)();assert.equal(button.disabled,false);assert.match(note.textContent,/Hold is available/);
});
test('B2B voucher dialog requires a valid PAN and maps it only to the matching booked PaxId',async()=>{
 const handlers={},inputs=[{dataset:{room:'0',pax:'101'},value:''},{dataset:{room:'0',pax:'102'},value:''}],list={innerHTML:'',cleared:false,querySelectorAll:()=>inputs,replaceChildren(){this.cleared=true;}};
 const dialog={open:false,showModal(){this.open=true;},close(){this.open=false;},addEventListener:(k,f)=>handlers['dialog:'+k]=f,removeEventListener:k=>delete handlers['dialog:'+k]};
 const form={addEventListener:(k,f)=>handlers['form:'+k]=f,removeEventListener:k=>delete handlers['form:'+k]};
 const cancel={addEventListener:(k,f)=>handlers['cancel:'+k]=f,removeEventListener:k=>delete handlers['cancel:'+k]};
 const error={textContent:''},elements={voucherPanDialog:dialog,voucherPanGuests:list,voucherPanForm:form,voucherPanError:error,cancelVoucherPan:cancel};
 const c={HotelBookingContract:C,HotelExplorer:E,state:{voucherPanDraft:[]},$:id=>elements[id]};load('voucherNameKey',c);load('requestVoucherPanRooms',c);
 const pending=c.requestVoucherPanRooms({rooms:[{hotelPassenger:[{paxId:101,title:'Mr',firstName:'Ravi',lastName:'Test',leadPassenger:true},{paxId:102,title:'Ms',firstName:'Mina',lastName:'Test'}]}]});
 handlers['form:submit']({preventDefault(){}});assert.match(error.textContent,/at least one/);
 inputs[0].value='bad';handlers['form:submit']({preventDefault(){}});assert.match(error.textContent,/format is invalid/);
 inputs[0].value='ABCDE1234F';const voucherRooms=await (handlers['form:submit']({preventDefault(){}}),pending);
 assert.deepEqual(JSON.parse(JSON.stringify(voucherRooms)),[{hotelPassenger:[{paxId:101,pan:'ABCDE1234F'}]}]);assert.equal(dialog.open,false);assert.equal(list.cleared,true);assert.match(list.innerHTML,/Ravi/);
});
test('plain email rejects markdown and mailto strings',()=>{
 assert.equal(C.plainEmail('ravi@example.com'),true);
 for(const value of ['[ravi@example.com](mailto:ravi@example.com)','mailto:ravi@example.com','ravi@@example.com'])assert.equal(C.plainEmail(value),false);
});
test('request preserves HTTP status and detailed conflict response',async()=>{
 const c={HotelValidation:{stayDates(){}},HotelBookingContract:C,state:{search:{}},api:'/api/',$:()=>({value:''}),AbortController,setTimeout:()=>1,clearTimeout(){},data:x=>x,fetch:async()=>({status:409,ok:false,json:async()=>({detail:'Price changed',newNetAmount:123,isPriceChanged:true})})};
 const request=load('request',c);await assert.rejects(request('hotels/book',{body:'{}'}),e=>e.httpStatus===409&&e.data.newNetAmount===123&&e.message==='Price changed');
 c.fetch=async()=>({status:201,ok:true,json:async()=>success});const r=await request('hotels/book',{body:'{}'});assert.equal(C.successful(r,r.__httpStatus),false);
});

test('routing IP rejects loopback and missing configuration',()=>{
 for(const ip of ['', '127.0.0.1','127.2.3.4','0.0.0.0','::1','999.1.1.1'])assert.throws(()=>C.ipv4(ip),/routing IPv4/);
 assert.equal(C.ipv4('103.120.45.10'),'103.120.45.10');
});
test('diagnostic trace is never a booking lookup identifier',()=>{
 const trace='00-c2043012345678901234567890123456-1234567890abcdef-00';
 assert.throws(()=>C.lookup({traceId:trace},'103.120.45.10'),/supplier booking lookup identifier/);
 assert.deepEqual(C.identifiers({traceId:trace},true),{});
 assert.deepEqual(C.identifiers({traceId:'ambiguous-error-trace'},true),{});
 assert.deepEqual(C.identifiers({supplierTraceId:'TBO-123',traceId:trace},true),{supplierTraceId:'TBO-123'});
 assert.deepEqual(C.lookup(C.identifiers({traceId:'TBO-123'}),'103.120.45.10'),{endUserIp:'103.120.45.10',traceId:'TBO-123'});
});
