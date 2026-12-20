const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');
const path = require('node:path');
const scripts = path.join(__dirname, '../../ALNASA.PORTAL.UI/Content/app/js');
function setup(handler, shared) {
    const stored = shared || new Map(), calls = [];
    const storage = { getItem: key => stored.get(key) || null, setItem: (key,value) => stored.set(key,value), removeItem: key => stored.delete(key) };
    const context = { crypto: { randomUUID: () => '11111111-1111-4111-8111-111111111111' }, console, URL, setTimeout, clearTimeout,
        localStorage: storage, sessionStorage: storage, API_BASE_URL: '/FlightGateway/Call/', FLIGHT_CUSTOMER_SCOPE:'company:customer-1', confirm:()=>true };
    context.window=context;
    context.flightFetch=async(url,options)=>{
        const operation=url.replace(context.API_BASE_URL,'').split('?')[0]; calls.push({operation,url,options});
        const result=await handler(operation,options,calls,url);
        return {ok:(result.http||200)<300,status:result.http||200,headers:new Headers(result.headers||{}),
            text:async()=>typeof result.data==='string'?result.data:JSON.stringify(result.data),blob:async()=>new Blob(['%PDF-test'])};
    };
    vm.createContext(context);
    for(const file of ['flightBookingContract.js','flightBookingFlow.js'])vm.runInContext(fs.readFileSync(path.join(scripts,file),'utf8'),context);
    return {context,calls,stored,C:context.FlightBookingContract,flow:context.FlightBookingFlow};
}
const payload=()=>({TraceId:'trace-1',ResultIndex:'result-1',IsLCC:false,Passengers:[],_clientIntentId:'11111111-1111-4111-8111-111111111111'});
const row=(state, overrides)=>Object.assign({Id:'book-1',JourneyType:1,Stage:'Book',Leg:'Onward',TraceId:'trace-1',PNR:'P1',SupplierBookingId:101,State:state,UpdatedUtc:'2026-10-23T10:00:00Z'},overrides);
test('bookingState, SQL State and detail state are recognized; success flags never establish ticketing',()=>{
    const {C}=setup(()=>{});
    assert.equal(C.state({bookingState:'Held'}),'Held');assert.equal(C.state({State:'PendingVerification'}),'PendingVerification');
    assert.equal(C.state({data:{state:'Ticketed'}}),'Ticketed');assert.notEqual(C.state({success:true,status:'Success'}),'Ticketed');
    for(const state of ['InProgress','Unknown','NeedsReview','Rejected'])assert.equal(C.state({bookingState:state}),state);
});
test('SQL Book/Ticket records group by supplier booking, preserving the Book leg and issued attempt ID',()=>{
    const {C,flow}=setup(()=>{});
    const list=[row('Held'),row('Ticketed',{Id:'ticket-1',Stage:'Ticket',Leg:null})].map(item=>flow.summary(item));
    const grouped=C.grouped(list);assert.equal(grouped.length,1);assert.equal(grouped[0].type,'Onward');assert.equal(grouped[0].attemptId,'ticket-1');
    assert.equal(grouped[0].bookingId,'101');assert.equal(grouped[0].status,'Ticketed');
    const noLeg=C.grouped([row('Held',{Leg:null}),row('Ticketed',{Id:'ticket-1',Stage:'Ticket',Leg:null})].map(item=>flow.summary(item)));
    assert.equal(C.grouped(noLeg)[0].bookAttemptId,'book-1');
});
test('one-way, separate return, combined international return, multicity and special-return selection envelopes',()=>{
    const {C}=setup(()=>{});
    const cases=[
        [{type:'oneway',ResultIndex:'r'},'BookFlight',1],
        [{type:'roundtrip',onwardFlight:{resultIndex:'o'},returnFlight:{resultIndex:'r'}},'BookFlightRoundTrip',2],
        [{type:'roundtrip',ResultIndex:'combined',FullFlightData:{flightType:'InternationalReturn',segments:[[],[]]}},'BookFlightRoundTrip',1],
        [{type:'multicity',ResultIndex:'multi',FullFlightData:{segments:[[],[],[]]}},'BookFlightMultiCity',1]];
    for(const [checkout,route,count]of cases){const chosen=C.selection(checkout);assert.equal(chosen.operation,route);assert.equal(chosen.expected,count);assert(!(chosen.fields.ResultIndex&&chosen.fields.OnwardResultIndex));}
    const separate=C.selection(cases[1][0]);
    assert.deepEqual(JSON.parse(JSON.stringify(separate.fields)),{OnwardResultIndex:'o',ReturnResultIndex:'r'});
    assert.deepEqual(JSON.parse(JSON.stringify(C.selection(cases[3][0]).fields)),{ResultIndex:'multi'});
    assert.deepEqual(JSON.parse(JSON.stringify(C.selection(cases[0][0]).fields)),{ResultIndex:'r'});
    assert.equal(C.selection({ResultIndex:'special',IsSpecialReturn:true}).fields.IsSpecialReturn,true);
});
test('GST eligibility comes only from latest FareQuote and mandatory takes precedence over optional allowed',()=>{
    const {C}=setup(()=>{});
    assert.equal(C.quoteFlag({FullFlightData:{IsPanRequiredAtBook:true},LatestFareQuote:{Results:{IsPanRequiredAtBook:false}}},'isPanRequiredAtBook'),false);
    assert.equal(C.quoteFlag({onwardFlight:{LatestFareQuote:{data:{results:{IsPanRequiredAtBook:'true'}}}},returnFlight:{LatestFareQuote:{Results:{IsPanRequiredAtBook:false}}}},'isPanRequiredAtBook'),true);
    assert.equal(C.quoteFlag({onwardFlight:{LatestFareQuote:{Results:{IsPanRequiredAtBook:false}}},returnFlight:{LatestFareQuote:{Results:{IsPanRequiredAtBook:false}}},LatestFareQuote:{Results:{IsPanRequiredAtBook:true}}},'isPanRequiredAtBook'),false);
    assert.deepEqual(JSON.parse(JSON.stringify(C.gstRequirement({
        FullFlightData:{isGSTMandatory:true,GSTAllowed:true},
        LatestFareQuote:{ResponseStatus:1,Results:{isGSTMandatory:false,GSTAllowed:false}}
    }))),{mandatory:false,allowed:false,optional:false,enabled:false});
    assert.deepEqual(JSON.parse(JSON.stringify(C.gstRequirement({
        onwardFlight:{LatestFareQuote:{data:{results:{IsGSTMandatory:true,GSTAllowed:false}}}},
        returnFlight:{LatestFareQuote:{results:{IsGSTMandatory:false,GSTAllowed:true}}}
    }))),{mandatory:true,allowed:true,optional:false,enabled:true});
    assert.deepEqual(JSON.parse(JSON.stringify(C.gstRequirement({
        LatestFareQuote:{results:{IsGSTMandatory:false,GSTAllowed:true}}
    }))),{mandatory:false,allowed:true,optional:true,enabled:true});
});
test('Book Held never auto-tickets; deliberate ConfirmTicket uses a stable per-booking key and then SyncBooking',async()=>{
    let ticketed=false;
    const {flow,calls}=setup((operation)=>{
        if(operation==='BookFlight')return {data:{bookingState:'Held',pnr:'P1',bookingId:101,isLCC:false}};
        if(operation==='Attempts')return {data:ticketed?[row('Held'),row('Ticketed',{Id:'ticket-1',Stage:'Ticket',Leg:null})]:[row('Held')]};
        if(operation==='Attempt')return {data:{attemptId:ticketed?'ticket-1':'book-1',state:ticketed?'Ticketed':'Held',supplierResponse:{Response:{Response:{FlightItinerary:{Passenger:[{PaxId:86,Ticket:{TicketNumber:'098-1234567890'}}]}}}}}};
        if(operation==='ConfirmTicket')return {http:202,data:{bookingState:'PendingVerification'}};
        if(operation==='SyncBooking'){ticketed=true;return {data:{bookingState:'Ticketed'}};}
        throw Error(operation);
    });
    const first=await flow.submit(payload(),false);assert.equal(first.status,'Held');assert(!calls.some(call=>call.operation==='ConfirmTicket'));
    const final=await flow.confirmHeld(payload(),false);assert.equal(final.status,'Ticketed');assert.equal(final.legs.length,1);
    assert.equal(calls.find(call=>call.operation==='BookFlight').options.headers['Idempotency-Key'],payload()._clientIntentId+':book');
    const confirm=calls.find(call=>call.operation==='ConfirmTicket');assert.equal(confirm.options.headers['Idempotency-Key'],payload()._clientIntentId+':ticket:101');
    assert.equal(JSON.parse(confirm.options.body).BookingId,'101');assert.equal(final.legs[0].ticketNumbers[0],'098-1234567890');
});
test('held-ticket confirmation does not mutate when booking status cannot be retrieved',async()=>{
    const {flow,calls,stored}=setup(operation=>operation==='Attempts'?{http:503,data:{message:'status unavailable'}}:{data:{}});
    const p=payload(),handle=flow.handleFor(p,false);
    handle.attempt.submitted=true;handle.attempt.legs=[{status:'Held',pnr:'P1',bookingId:'101'}];
    stored.set(handle.key,JSON.stringify(handle.attempt));
    const result=await flow.confirmHeld(p,false);
    assert.equal(result.status,'PendingVerification');
    assert.match(result.message,/no ticketing action was sent/);
    assert.equal(calls.some(call=>call.operation==='ConfirmTicket'),false);
});
test('409 Blocked retrieves the existing Ticketed attempt by attemptId and shows only verified ticket details',async()=>{
    const {flow,calls}=setup(operation=>operation==='BookFlight'
        ? {http:409,data:{status:'Blocked',message:'An existing booking was found.',existingAttempt:{attemptId:'existing-1',state:'Ticketed',message:'Already ticketed'}}}
        : operation==='Attempt'
            ? {data:{attemptId:'existing-1',traceId:'old-trace',state:'Ticketed',PNR:'P-OLD',BookingId:901,supplierResponse:{Ticket:{TicketNumber:'098-7654321098'}}}}
            : {data:{}});
    const result=await flow.submit(payload(),false);
    assert.equal(result.status,'Ticketed');
    assert.deepEqual(JSON.parse(JSON.stringify(result.existingAttempt)),{attemptId:'existing-1',state:'Ticketed',message:'Already ticketed'});
    assert.equal(result.legs[0].ticketNumbers[0],'098-7654321098');
    assert.deepEqual(calls.map(call=>call.operation),['BookFlight','Attempt']);
    assert.match(calls[1].url,/Attempt\?attemptId=existing-1$/);
});
test('409 Blocked recovers a Held Non-LCC attempt on its existing trace for deliberate ticket continuation',async()=>{
    const {flow,calls,stored}=setup((operation,options)=>{
        if(operation==='BookFlight')return {http:409,data:{status:'Blocked',message:'Existing held booking.',existingAttempt:{attemptId:'existing-book-1',state:'Held',message:'PNR is held'}}};
        if(operation==='Attempt')return {data:{attemptId:'existing-book-1',traceId:'old-trace',state:'Held',PNR:'P-OLD',BookingId:902,isLCC:false,supplierResponse:{Response:{Response:{FlightItinerary:{Passenger:[]}}}}}};
        if(operation==='Attempts')return {data:[row('Held',{Id:'existing-book-1',TraceId:'old-trace',PNR:'P-OLD',SupplierBookingId:902})]};
        if(operation==='ConfirmTicket')return {http:202,data:{bookingState:'PendingVerification'}};
        if(operation==='SyncBooking')return {http:202,data:{bookingState:'PendingVerification'}};
        throw Error('Unexpected operation: '+operation);
    });
    const result=await flow.submit(payload(),false);
    assert.equal(result.status,'Held');
    assert.equal(result.recoveredPayload.TraceId,'old-trace');
    assert.equal(result.recoveredSelection.expected,1);
    assert.equal(result.legs[0].pnr,'P-OLD');
    assert.equal(result.legs[0].bookingId,'902');
    assert.equal(result.legs[0].bookAttemptId,'existing-book-1');
    const handle=flow.handleFor(result.recoveredPayload,result.recoveredSelection);
    assert.equal(handle.attempt.submitted,true);
    assert.equal(JSON.parse(stored.get(handle.key)).submitted,true);
    const blockedIntent=[...stored.entries()].find(([key,value])=>key.startsWith('flight-booking-attempt:company:customer-1:trace-1:')&&JSON.parse(value).blockedExistingAttempt);
    assert.equal(JSON.parse(blockedIntent[1]).blockedExistingAttempt.attemptId,'existing-book-1');
    const ticketing=await flow.confirmHeld(result.recoveredPayload,result.recoveredSelection);
    assert.equal(ticketing.status,'PendingVerification');
    assert.equal(ticketing.syncPending,true);
    const confirm= calls.find(call=>call.operation==='ConfirmTicket');
    assert.equal(JSON.parse(confirm.options.body).TraceId,'old-trace');
    assert.equal(JSON.parse(confirm.options.body).BookingId,'902');
    assert.deepEqual(calls.map(call=>call.operation),['BookFlight','Attempt','Attempts','Attempt','Attempt','ConfirmTicket','SyncBooking']);
    assert(stored.has(handle.key));
});
test('409 Blocked review or unknown states never repeat Book and preserve attempt message',async()=>{
    const {flow,calls}=setup(operation=>operation==='BookFlight'
        ? {http:409,data:{status:'Blocked',message:'Booking still being checked.',existingAttempt:{attemptId:'existing-review-1',state:'PendingVerification',message:'Supplier check ongoing'}}}
        : operation==='Attempt'
            ? {data:{attemptId:'existing-review-1',traceId:'old-trace',state:'NeedsReview'}}
            : {data:{}});
    const result=await flow.submit(payload(),false);
    assert.equal(result.status,'NeedsReview');
    assert.equal(result.existingAttempt.state,'NeedsReview');
    assert.match(result.message,/Supplier check ongoing/);
    assert.deepEqual(calls.map(call=>call.operation),['BookFlight','Attempt']);
});
test('409 Blocked with an unowned or unavailable existing attempt does not fall back to the new TraceId',async()=>{
    const {flow,calls}=setup(operation=>operation==='BookFlight'
        ? {http:409,data:{status:'Blocked',message:'Existing attempt.',existingAttempt:{attemptId:'foreign-1',state:'Held'}}}
        : {http:403,data:{message:'Attempt is not owned'}});
    const result=await flow.submit(payload(),false);
    assert.equal(result.status,'NeedsReview');
    assert.match(result.message,/authenticated gateway/);
    assert.deepEqual(calls.map(call=>call.operation),['BookFlight','Attempt']);
    assert.match(calls[1].url,/Attempt\?attemptId=foreign-1$/);
});
test('SyncBooking 202 is retried every ten seconds without repeating BookFlight or ConfirmTicket',async()=>{
    let syncCount=0;
    const {flow,calls,stored}=setup(operation=>{
        if(operation==='SyncBooking') {
            syncCount++;
            return syncCount===1
                ? {http:202,data:{bookingState:'PendingVerification'}}
                : {data:{bookingState:'Ticketed'}};
        }
        if(operation==='Attempts')return {data:[row('Ticketed',{Stage:'Ticket',Id:'ticket-1'})]};
        if(operation==='Attempt')return {data:{attemptId:'ticket-1',state:'Ticketed',supplierResponse:{Ticket:{TicketNumber:'098-1234567890'}}}};
        throw Error('Unexpected operation: '+operation);
    });
    const p=payload(),handle=flow.handleFor(p,false);
    handle.attempt.submitted=true;
    handle.attempt.legs=[{type:'Onward',status:'PendingVerification',pnr:'P1',bookingId:'101'}];
    handle.attempt.tickets={'101':{submitted:true,syncPending:true}};
    stored.set(handle.key,JSON.stringify(handle.attempt));

    const pending=await flow.syncPendingOnce('trace-1',handle);
    assert.equal(pending.syncPending,true);
    assert.deepEqual(calls.map(call=>call.operation),['SyncBooking']);
    const final=await flow.syncPendingOnce('trace-1',handle);
    assert.equal(final.status,'Ticketed');
    assert.equal(final.legs[0].ticketNumbers[0],'098-1234567890');
    assert.deepEqual(calls.map(call=>call.operation),['SyncBooking','SyncBooking','Attempts','Attempt']);
    assert(!calls.some(call=>call.operation==='BookFlight'||call.operation==='ConfirmTicket'));
});
test('SyncBooking polling waits ten seconds and only repeats while the saved leg is pending',async()=>{
    let syncCount=0;
    const {flow,calls,stored}=setup(operation=>{
        if(operation==='SyncBooking') {
            syncCount++;
            return syncCount===1
                ? {http:202,data:{bookingState:'PendingVerification'}}
                : {data:{bookingState:'Ticketed'}};
        }
        if(operation==='Attempts')return {data:[row('Ticketed',{Stage:'Ticket',Id:'ticket-1'})]};
        if(operation==='Attempt')return {data:{attemptId:'ticket-1',state:'Ticketed',supplierResponse:{Ticket:{TicketNumber:'098-1234567890'}}}};
        throw Error('Unexpected operation: '+operation);
    });
    const p=payload(),handle=flow.handleFor(p,false),queue=[],states=[];
    handle.attempt.submitted=true;
    handle.attempt.legs=[{type:'Onward',status:'PendingVerification',pnr:'P1',bookingId:'101'}];
    handle.attempt.tickets={'101':{submitted:true,syncPending:true}};
    stored.set(handle.key,JSON.stringify(handle.attempt));
    flow.pollSync('trace-1',handle,state=>states.push(state),(callback,delay)=>{
        assert.equal(delay,10000);queue.push(callback);return queue.length;
    });
    assert.equal(queue.length,1);
    await queue.shift()();
    assert.equal(states[0].syncPending,true);
    assert.deepEqual(calls.map(call=>call.operation),['SyncBooking']);
    await queue.shift()();
    assert.equal(states[1].status,'Ticketed');
    assert.deepEqual(calls.map(call=>call.operation),['SyncBooking','SyncBooking','Attempts','Attempt']);
    assert(!calls.some(call=>call.operation==='BookFlight'||call.operation==='ConfirmTicket'));
});
test('SyncBooking 502 preserves the booking and rechecks only its supplier booking reference',async()=>{
    let syncCount=0;
    const {flow,calls,stored}=setup(operation=>{
        if(operation==='SyncBooking') {
            syncCount++;
            return syncCount===1
                ? {http:502,data:{bookingState:'PendingVerification',message:'supplier timeout'}}
                : {data:{bookingState:'Ticketed'}};
        }
        if(operation==='Attempts')return {data:[row('Ticketed',{Stage:'Ticket',Id:'ticket-1'})]};
        if(operation==='Attempt')return {data:{attemptId:'ticket-1',state:'Ticketed',supplierResponse:{Ticket:{TicketNumber:'098-1234567890'}}}};
        throw Error('Unexpected operation: '+operation);
    });
    const p=payload(),handle=flow.handleFor(p,false);
    handle.attempt.submitted=true;
    handle.attempt.legs=[{type:'Onward',status:'Held',pnr:'P1',bookingId:'101'}];
    handle.attempt.tickets={'101':{submitted:true,syncPending:true}};
    stored.set(handle.key,JSON.stringify(handle.attempt));
    const pending=await flow.syncPendingOnce('trace-1',handle);
    assert.equal(pending.syncPending,true);
    assert.match(pending.legs[0].message,/HTTP 502/);
    const final=await flow.syncPendingOnce('trace-1',handle);
    assert.equal(final.status,'Ticketed');
    assert.deepEqual(calls.filter(call=>call.operation==='SyncBooking').map(call=>JSON.parse(call.options.body)),[
        {TraceId:'trace-1',PNR:'P1',BookingId:'101'},
        {TraceId:'trace-1',PNR:'P1',BookingId:'101'}
    ]);
    assert(!calls.some(call=>call.operation==='BookFlight'||call.operation==='ConfirmTicket'));
});
test('roundtrip SyncBooking polling retries only the pending leg',async()=>{
    const pendingByBooking={'101':false,'102':true};
    const {flow,calls,stored}=setup(operation=>{
        if(operation==='SyncBooking') {
            const body=JSON.parse(calls.at(-1).options.body);
            if(body.BookingId==='101')return {data:{bookingState:'Ticketed'}};
            return pendingByBooking['102']
                ? {http:202,data:{bookingState:'PendingVerification'}}
                : {data:{bookingState:'Ticketed'}};
        }
        if(operation==='Attempts')return {data:[
            row('Ticketed',{Id:'ticket-1',Stage:'Ticket',PNR:'P1',SupplierBookingId:101,Leg:'Onward'}),
            row('Ticketed',{Id:'ticket-2',Stage:'Ticket',PNR:'P2',SupplierBookingId:102,Leg:'Return'})
        ]};
        if(operation==='Attempt') {
            const id=new URL(calls.at(-1).url,'https://portal.test').searchParams.get('attemptId');
            return {data:{attemptId:id,state:'Ticketed',supplierResponse:{Ticket:{TicketNumber:id==='ticket-1'?'098-1111111111':'098-2222222222'}}}};
        }
        throw Error('Unexpected operation: '+operation);
    });
    const p={...payload(),OnwardResultIndex:'o',ReturnResultIndex:'r'};
    const handle=flow.handleFor(p,true);
    handle.attempt.submitted=true;
    handle.attempt.expected=2;
    handle.attempt.legs=[
        {type:'Onward',status:'PendingVerification',pnr:'P1',bookingId:'101'},
        {type:'Return',status:'PendingVerification',pnr:'P2',bookingId:'102'}
    ];
    handle.attempt.tickets={'101':{submitted:true,syncPending:true},'102':{submitted:true,syncPending:true}};
    stored.set(handle.key,JSON.stringify(handle.attempt));
    const first=await flow.syncPendingOnce('trace-1',handle);
    assert.equal(first.syncPending,true);
    assert.deepEqual(calls.filter(call=>call.operation==='SyncBooking').map(call=>JSON.parse(call.options.body).BookingId),['101','102']);
    pendingByBooking['102']=false;
    const final=await flow.syncPendingOnce('trace-1',handle);
    assert.equal(final.status,'Ticketed');
    assert.deepEqual(Array.from(final.legs,leg=>leg.ticketNumbers[0]),['098-1111111111','098-2222222222']);
    assert.deepEqual(calls.filter(call=>call.operation==='SyncBooking').map(call=>JSON.parse(call.options.body).BookingId),['101','102','102']);
});
test('two held return PNRs use separate ticket keys and stay pending on HTTP 202',async()=>{
    const rows=[row('Held'),row('Held',{Id:'book-2',PNR:'P2',SupplierBookingId:102,Leg:'Return'})];let confirmed=0;
    const {flow,calls}=setup((operation,options)=>{
        if(operation==='BookFlightRoundTrip')return {data:{data:rows.map(item=>({type:item.Leg,data:{bookingState:'Held',pnr:item.PNR,bookingId:item.SupplierBookingId,isLCC:false}}))}};
        if(operation==='Attempts')return {data:confirmed?rows.map(item=>Object.assign({},item,{State:'PendingVerification',Stage:'Ticket'})):rows};
        if(operation==='Attempt')return {data:{state:'Held',supplierResponse:{}}};
        if(operation==='ConfirmTicket'){confirmed++;return {http:202,data:{bookingState:'PendingVerification'}};}
        return {data:{bookingState:'PendingVerification'}};
    });
    const p={...payload(),ResultIndex:undefined,OnwardResultIndex:'o',ReturnResultIndex:'r',OnwardIsLCC:false,ReturnIsLCC:false};
    await flow.submit(p,true);const state=await flow.confirmHeld(p,true);assert.notEqual(state.status,'Ticketed');
    const keys=calls.filter(call=>call.operation==='ConfirmTicket').map(call=>call.options.headers['Idempotency-Key']);
    assert.equal(keys.length,2);assert.notEqual(keys[0],keys[1]);assert(keys.every(key=>key.length<=100));
});
test('207 leg fields preserve reservations; SQL recovery has no ResultIndex and does not repeat Book',async()=>{
    const {flow,calls}=setup(operation=>operation==='BookFlightRoundTrip'?{http:207,data:{status:'PartialSuccess',onwardBooking:{bookingState:'Ticketed',pnr:'P1',bookingId:101},completedLegs:[{type:'Onward',data:{bookingState:'Ticketed',pnr:'P1',bookingId:101}}],data:[{type:'Return',data:{bookingState:'PendingVerification'}}]}}:
        operation==='Attempts'?{data:[row('Ticketed'),row('PendingVerification',{Id:'book-2',Leg:'Return',PNR:'P2',SupplierBookingId:102})]}:{data:{attemptId:'book-1',state:'Ticketed',supplierResponse:{}}});
    const p={...payload(),ResultIndex:undefined,OnwardResultIndex:'o',ReturnResultIndex:'r'};
    const result=await flow.submit(p,true);assert.equal(result.partial,true);assert.notEqual(result.status,'Ticketed');assert(result.legs.some(leg=>leg.pnr==='P1'));
    await flow.submit(p,true);assert.equal(calls.filter(call=>call.operation==='BookFlightRoundTrip').length,1);
});
test('207 changed return retries only after consent, with the same intent and the saved onward result',async()=>{
    let submissions=0, confirmations=0, acceptChange=false;
    const onward=row('Ticketed',{JourneyType:2,Leg:'Onward',Id:'book-out',PNR:'P-OUT',SupplierBookingId:201,ResultIndex:'out'});
    const rejectedReturn=row('Rejected',{JourneyType:2,Leg:'Return',Id:'book-return',PNR:null,SupplierBookingId:null,ResultIndex:'ret'});
    const heldReturn=row('Held',{JourneyType:2,Leg:'Return',Id:'book-return',PNR:'P-RET',SupplierBookingId:202,ResultIndex:'ret'});
    const {context,flow,calls}=setup(operation=>{
        if(operation==='BookFlightRoundTrip'){
            submissions++;
            return submissions===1
                ? {http:207,data:{Status:'PartialSuccess',IsPriceChanged:true,UpdatedFare:{Fare:{Currency:'INR',OfferedFare:1500}},OnwardBooking:{PNR:'P-OUT',BookingId:201}}}
                : {data:{Data:[{Type:'Onward',Data:{BookingState:'Ticketed',PNR:'P-OUT',BookingId:201}},{Type:'Return',Data:{BookingState:'Held',PNR:'P-RET',BookingId:202,IsLCC:true}}]}};
        }
        if(operation==='Attempts')return {data:submissions===1?[onward,rejectedReturn]:[onward,heldReturn]};
        throw Error(operation);
    });
    context.confirm=message=>{confirmations++;assert.match(message,/INR 1500/);return acceptChange;};
    const p={...payload(),ResultIndex:undefined,OnwardResultIndex:'out',ReturnResultIndex:'ret',OnwardIsLCC:true,ReturnIsLCC:true};
    const partial=await flow.submit(p,true);
    assert.equal(partial.canResumeReturn,true);assert.equal(partial.partial,true);assert.equal(submissions,1);
    const declined=await flow.submit(p,true);assert.equal(declined.canResumeReturn,true);assert.equal(submissions,1);
    acceptChange=true;
    const completed=await flow.submit(p,true);
    assert.equal(confirmations,2);assert.equal(submissions,2);assert.equal(completed.legs.some(leg=>leg.pnr==='P-OUT'),true);
    const books=calls.filter(call=>call.operation==='BookFlightRoundTrip');
    assert.equal(books[0].options.headers['Idempotency-Key'],books[1].options.headers['Idempotency-Key']);
    const retry=JSON.parse(books[1].options.body);assert.equal(retry.ReturnIsPriceChangedAccepted,true);assert.equal(retry.OnwardIsPriceChangedAccepted,undefined);assert.equal(retry.IsPriceChangedAccepted,undefined);
});
test('return schedule consent shows supplier change details before allowing retry',()=>{
    const {C,context}=setup(()=>{});
    context.confirm=message=>{assert.match(message,/Updated flight details: Departure moved by 35 minutes/);return false;};
    assert.equal(C.reviewQuote({isTimeChanged:true,flightDetailChangeInfo:'Departure moved by 35 minutes'},'return-index'),null);
});
test('a saved rejected return can resume after page reload without creating a new intent key',async()=>{
    const shared=new Map();let submissions=0;
    const handler=operation=>{
        if(operation==='BookFlightRoundTrip'){
            submissions++;
            return submissions===1
                ? {http:207,data:{Status:'PartialSuccess',IsTimeChanged:true,Leg:'Return',FlightDetailChangeInfo:'Departure moved by 35 minutes',OnwardBooking:{PNR:'P-OUT',BookingId:201}}}
                : {data:{Data:[{Type:'Onward',Data:{BookingState:'Ticketed',PNR:'P-OUT',BookingId:201}},{Type:'Return',Data:{BookingState:'Held',PNR:'P-RET',BookingId:202,IsLCC:true}}]}};
        }
        if(operation==='Attempts')return {data:submissions===1
            ? [row('Ticketed',{JourneyType:2,Leg:'Onward',Id:'book-out',PNR:'P-OUT',SupplierBookingId:201}),row('Rejected',{JourneyType:2,Leg:'Return',Id:'book-return',PNR:null,SupplierBookingId:null})]
            : [row('Ticketed',{JourneyType:2,Leg:'Onward',Id:'book-out',PNR:'P-OUT',SupplierBookingId:201}),row('Held',{JourneyType:2,Leg:'Return',Id:'book-return',PNR:'P-RET',SupplierBookingId:202})]};
        throw Error(operation);
    };
    const first=setup(handler,shared),p={...payload(),ResultIndex:undefined,OnwardResultIndex:'out',ReturnResultIndex:'ret'};
    assert.equal((await first.flow.submit(p,true)).canResumeReturn,true);
    const reloaded=setup(handler,shared),resumed=await reloaded.flow.submit(p,true);
    assert.equal(submissions,2);assert(resumed.legs.some(leg=>leg.pnr==='P-OUT'));
    const calls=reloaded.calls.filter(call=>call.operation==='BookFlightRoundTrip');
    assert.equal(calls.length,1);assert.equal(calls[0].options.headers['Idempotency-Key'],p._clientIntentId+':book');
    const body=JSON.parse(calls[0].options.body);assert.equal(body.ReturnIsTimeChangedAccepted,true);assert.equal(body.OnwardIsTimeChangedAccepted,undefined);
});
test('timeout and a new page/context retain one intent; recovery never replays the mutation',async()=>{
    let books=0;
    const handler=operation=>{if(operation==='BookFlight'){books++;throw Error('timeout');}return {data:[]};};
    const first=setup(handler);const pending=await first.flow.submit(payload(),false);assert.equal(pending.status,'PendingVerification');
    const reloaded=setup(handler,first.stored);await reloaded.flow.submit(payload(),false);assert.equal(books,1);
});
test('400 price rejection is corrected only after acceptance, with the same :book key and refreshed index',async()=>{
    let books=0;const {context,flow,calls}=setup(operation=>{
        if(operation==='BookFlight'){books++;return books===1?{http:400,data:{bookingState:'Rejected',isPriceChanged:true,results:{resultIndex:'new-index',fare:{offeredFare:999,currency:'INR'}}}}:{data:{bookingState:'PendingVerification'}};}
        return {data:[]};
    });
    const p={...payload(),IsTimeChangedAccepted:true};assert.equal((await flow.submit(p,false)).status,'Rejected');
    context.confirm=()=>false;await flow.submit(p,false);assert.equal(books,1);
    context.confirm=()=>true;await flow.submit(p,false);assert.equal(books,2);
    const bookCalls=calls.filter(call=>call.operation==='BookFlight');assert.equal(bookCalls[0].options.headers['Idempotency-Key'],bookCalls[1].options.headers['Idempotency-Key']);
    const corrected=JSON.parse(bookCalls[1].options.body);assert.equal(corrected.ResultIndex,'new-index');assert.equal(corrected.IsPriceChangedAccepted,true);assert.equal(corrected.IsTimeChangedAccepted,undefined);
});
test('supplier booking failures preserve actionable details after status refresh without retrying',async()=>{
    let books=0;
    const {flow,calls}=setup(operation=>{
        if(operation==='BookFlight'){
            books++;
            return {http:400,data:{status:'Failed',category:'SupplierBookingFailure',supplierOperation:'Ticket',
                message:'Selected seat has already been reserved, Please choose different seat.',errorCode:3,
                traceId:'trace-1',bookingState:'Unknown',retryable:false,
                action:'Check booking status before retrying. If unresolved, contact the supplier with TraceId and SupplierOperation.',
                supplierResponse:{Response:{Error:{ErrorCode:3,ErrorMessage:'Selected seat has already been reserved, Please choose different seat.'}}}}};
        }
        return {data:[]};
    });
    const result=await flow.submit(payload(),false);
    assert.equal(result.errorDetails.category,'SupplierBookingFailure');
    assert.equal(result.errorDetails.supplierOperation,'Ticket');
    assert.equal(result.errorDetails.errorCode,3);
    assert.equal(result.errorDetails.message,'Selected seat has already been reserved, Please choose different seat.');
    assert.equal(result.errorDetails.retryable,false);
    assert.match(result.errorDetails.action,/Check booking status before retrying/);
    assert.equal(books,1);
    assert.equal(calls.filter(call=>call.operation==='Attempts').length,1);
});
test('SSR flattening retains complete original objects, nested seat identity, actual price and direction',()=>{
    const {C}=setup(()=>{});const seat={Code:'12A',Origin:'DEL',Destination:'BOM',WayType:2,Price:480,Currency:'INR',SeatNo:'12A'};
    const found=C.flattenSSR([{SegmentSeat:[{RowSeats:[{Seats:[seat]}]}]}]);assert.equal(found[0],seat);assert.equal(found[0].Price,480);assert.equal(found[0].WayType,2);
    assert.equal(C.flattenSSR([{Code:'M',Price:undefined}]).length,0);
});
test('polling reads DB attempts every 10 seconds and ends as pending after two minutes, never failure',async()=>{
    const {flow,calls}=setup(()=>({data:[row('PendingVerification')]}));const queue=[],states=[];
    const handle=flow.handleFor(payload(),false);flow.poll('trace-1',handle,state=>states.push(state),(callback,delay)=>{assert.equal(delay,10000);queue.push(callback);return queue.length;});
    for(let i=0;i<12;i++){const callback=queue.shift();assert(callback);await callback();}
    assert.equal(queue.length,0);assert.equal(states.at(-1).status,'PendingVerification');assert.match(states.at(-1).message,/manual refresh/);assert(calls.every(call=>call.operation==='Attempts'));
});
test('PDF download rejects unverified states before any network request',async()=>{
    const {flow,calls}=setup(()=>{});await assert.rejects(()=>flow.download({status:'Held',attemptId:'a'}),/verified ticketed/);assert.equal(calls.length,0);
});
test('transport uses same-origin CSRF, removes client Authorization and keeps supplier errorCode 6 distinct from logout',async()=>{
    let seen;const storage=new Map();const context={Headers,URL,console,location:{href:'https://portal.test/FlightList/FlightList',origin:'https://portal.test'},
        sessionStorage:{getItem:key=>storage.get(key),setItem:(key,value)=>storage.set(key,value),removeItem:key=>storage.delete(key)},FLIGHT_CUSTOMER_SCOPE:'c1',
        document:{querySelector:()=>({value:'csrf'}),getElementById:()=>null},API_BASE_URL:'/FlightGateway/Call/',
        fetch:async(url,options)=>{seen={url,options};return {status:401,clone:()=>({text:async()=>JSON.stringify({errorCode:6,message:'Supplier token rejected'})})};}};
    context.window=context;vm.createContext(context);vm.runInContext(fs.readFileSync(path.join(scripts,'flightTransport.js'),'utf8'),context);
    storage.set('globalTraceId','existing-held-trace');await context.flightFetch('/FlightGateway/Call/GetSSR',{headers:{Authorization:'Bearer session:placeholder'}});
    assert.equal(seen.options.headers.get('Authorization'),null);assert.equal(seen.options.headers.get('X-Flight-CSRF'),'csrf');assert.equal(storage.get('globalTraceId'),'existing-held-trace');
    await assert.rejects(()=>context.flightFetch('https://backend.test/api/Flight/BookFlight'),/portal gateway/);
});
test('actual passenger builder preserves original supplier SSR objects and emits only the chosen index form',()=>{
    const source=fs.readFileSync(path.join(__dirname,'../../ALNASA.PORTAL.UI/Views/BookFlight/BookFlight.cshtml'),'utf8');
    const start=source.indexOf('        function buildMasterPayload()');
    const end=source.indexOf('        let submittedFlightPayload',start);
    assert(start >= 0 && end > start, 'passenger builder source boundaries must exist');
    const code=source.slice(start,end);
    const fare={currency:'INR',offeredFare:120,baseFare:100,tax:20};
    const breakdown=[{passengerType:1,passengerCount:1,baseFare:100,tax:20,publishedFare:120,offeredFare:120,currency:'INR'}];
    const meal={Code:'VGML',Origin:'BOM',Destination:'DEL',WayType:2,Price:375,Currency:'INR',FlightNumber:'123',AirlineCode:'AI'};
    const seat={Code:'12A',Origin:'DEL',Destination:'BOM',WayType:1,Price:490,Currency:'INR',SeatNo:'12A'};
    const baggage={Code:'NoBaggage',Price:0,Currency:'INR',Origin:'DEL',Destination:'BOM',AirlineCode:'AI',FlightNumber:'123',WayType:1,Weight:0};
    for(const checkout of [
        {type:'oneway',ResultIndex:'one',FullFlightData:{fare,fareBreakdown:breakdown}},
        {type:'roundtrip',onwardFlight:{resultIndex:'out',fare,fareBreakdown:breakdown,isLCC:false},returnFlight:{resultIndex:'back',fare,fareBreakdown:breakdown,isLCC:false}},
        {type:'roundtrip',ResultIndex:'combined',FullFlightData:{flightType:'InternationalReturn',segments:[[],[]],fare,fareBreakdown:breakdown}},
        {type:'multicity',ResultIndex:'multi',FullFlightData:{segments:[[],[],[]],fare,fareBreakdown:breakdown}}]) {
        const {context,C}=setup(()=>{});
        Object.assign(checkout,{TraceId:'trace-1',clientIntentId:payload()._clientIntentId,SearchProfile:{adults:1,children:0,infants:0}});
        context.sessionStorage.setItem('bookingData',JSON.stringify(checkout));
        context.FormData=class {get(key){return ({'firstName_adult-1':'TEST','lastName_adult-1':'TRAVELLER','gender_adult-1':'1','title_adult-1':'MR','dob_adult-1':'1990-01-01','email':'example@example.test','mobile':'9999999999'})[key]||'';}};
        const option=object=>({value:'1',selectedOptions:[{getAttribute:name=>name==='data-ssr'?JSON.stringify(object):null}]});
        context.document={getElementById:()=>({}),querySelectorAll:selector=>selector.includes('kind="meal"')?[option(meal)]:selector.includes('kind="seat"')?[option(seat)]:selector.includes('kind="baggage"')?[option(baggage)]:[]};
        context.getPassengerCounts=()=>checkout.SearchProfile;context.getFareQuoteSettings=()=>({});context.showAlert=message=>{throw Error(message);};context.FLIGHT_END_USER_IP='configured';
        vm.runInContext(code,context);const built=context.buildMasterPayload();
        assert.deepEqual(JSON.parse(JSON.stringify(built.Passengers[0].MealDynamic[0])),meal);
        assert.deepEqual(JSON.parse(JSON.stringify(built.Passengers[0].SeatDynamic[0])),seat);
        assert.deepEqual(JSON.parse(JSON.stringify(built.Passengers[0].Baggage[0])),baggage);
        const selected=C.selection(checkout);assert.equal(built.ResultIndex,selected.fields.ResultIndex);assert.equal(built.OnwardResultIndex,selected.fields.OnwardResultIndex);
        assert(!(built.ResultIndex&&built.OnwardResultIndex));assert.equal(built._clientIntentId,checkout.clientIntentId);
        context.document.querySelectorAll=()=>[];const optional=context.buildMasterPayload().Passengers[0];
        for(const name of ['MealDynamic','SeatDynamic','Baggage','Meal','Seat'])assert.equal(optional[name],null);
    }
});
test('GST payload omits disabled optional values and sends normalized complete GST only on lead passenger',()=>{
    const source=fs.readFileSync(path.join(__dirname,'../../ALNASA.PORTAL.UI/Views/BookFlight/BookFlight.cshtml'),'utf8');
    const start=source.indexOf('        function buildMasterPayload()');
    const end=source.indexOf('        let submittedFlightPayload',start);
    const code=source.slice(start,end);
    const {context,C}=setup(()=>{});
    const quote={ResponseStatus:1,Results:{IsGSTMandatory:false,GSTAllowed:true}};
    const checkout={type:'oneway',ResultIndex:'r',TraceId:'trace-1',clientIntentId:payload()._clientIntentId,
        LatestFareQuote:quote,FullFlightData:{fare:{currency:'INR'},fareBreakdown:[{passengerType:1,passengerCount:2,baseFare:100,tax:20}]},
        SearchProfile:{adults:2,children:0,infants:0}};
    context.sessionStorage.setItem('bookingData',JSON.stringify(checkout));
    context.FormData=class {get(key){return ({
        'firstName_adult-1':'LEAD','firstName_adult-2':'SECOND','lastName_adult-1':'TRAVELLER','lastName_adult-2':'TRAVELLER',
        'gender_adult-1':'1','gender_adult-2':'1','title_adult-1':'MR','title_adult-2':'MR',
        gstCompanyName:'  Example Ltd  ',gstEmail:' gst@example.test ',gstContact:' 1234567890 ',
        gstNumber:'  abcd1234567  ',gstAddress:'  Example Street  '
    })[key]||'';}};
    context.document={getElementById:id=>id==='gstAllowedToggle'?{checked:context.gstChecked}:{},
        querySelectorAll:()=>[]};
    context.getPassengerCounts=data=>data.SearchProfile;
    context.getFareQuoteSettings=data=>{const gst=C.gstRequirement(data);return {isGstMandatory:gst.mandatory,isGstAllowed:gst.allowed};};
    context.showAlert=message=>{throw Error(message);};context.FLIGHT_END_USER_IP='configured';
    vm.runInContext(code,context);

    context.gstChecked=false;
    const withoutGST=context.buildMasterPayload().Passengers;
    for(const pax of withoutGST) for(const name of ['GSTCompanyAddress','GSTCompanyContactNumber','GSTCompanyName','GSTNumber','GSTCompanyEmail']) assert.equal(Object.hasOwn(pax,name),false);

    context.gstChecked=true;
    const withGST=context.buildMasterPayload().Passengers;
    assert.deepEqual(JSON.parse(JSON.stringify({
        GSTCompanyAddress:withGST[0].GSTCompanyAddress,GSTCompanyContactNumber:withGST[0].GSTCompanyContactNumber,
        GSTCompanyName:withGST[0].GSTCompanyName,GSTNumber:withGST[0].GSTNumber,GSTCompanyEmail:withGST[0].GSTCompanyEmail
    })),{GSTCompanyAddress:'Example Street',GSTCompanyContactNumber:'1234567890',GSTCompanyName:'Example Ltd',GSTNumber:'ABCD1234567',GSTCompanyEmail:'gst@example.test'});
    for(const name of ['GSTCompanyAddress','GSTCompanyContactNumber','GSTCompanyName','GSTNumber','GSTCompanyEmail']) assert.equal(Object.hasOwn(withGST[1],name),false);

    checkout.LatestFareQuote.Results.IsGSTMandatory=true;
    context.sessionStorage.setItem('bookingData',JSON.stringify(checkout));
    context.gstChecked=false;
    assert.equal(context.buildMasterPayload().Passengers[0].GSTNumber,'ABCD1234567');
});
test('owner-scoped intent storage cannot collide across customers',()=>{
    const {C,context}=setup(()=>{});const storage=context.localStorage;
    const first=C.attemptKey('trace-1:intent',storage,payload()._clientIntentId);
    context.FLIGHT_CUSTOMER_SCOPE='company:other-customer';const second=C.attemptKey('trace-1:intent',storage,payload()._clientIntentId);
    assert.notEqual(first.key,second.key);
});
test('Unknown partial leg is preserved; schedule consent shows every nested segment and resets independent flags',()=>{
    const {C,context}=setup(()=>{});const records=C.records({data:[{type:'return',data:{bookingState:'Unknown'}}]});
    assert.equal(records.length,1);assert.equal(C.state(records[0]),'Unknown');
    let shown='';context.confirm=message=>{shown=message;return true;};
    const leg=(from,to,time)=>({origin:{airport:{airportCode:from},depTime:time},destination:{airport:{airportCode:to},arrTime:time+'-arrival'}});
    const accepted=C.reviewQuote({isTimeChanged:true,results:{resultIndex:'r2',segments:[[leg('DEL','DXB','out')],[leg('DXB','LHR','connection')],[leg('LHR','DEL','return')]]}},'r1');
    assert.equal(accepted.time,true);assert.equal(accepted.price,false);assert(shown.includes('connection'));assert(shown.includes('return'));
});
test('verified ticket download uses attempt detail and the actual ETicket attempt query',async()=>{
    const {context,flow,calls}=setup(operation=>operation==='Attempt'?{data:{attemptId:'issued-1',state:'Ticketed',supplierResponse:{Ticket:{TicketNumber:'098-1234567890'}}}}:{data:'%PDF',headers:{'Content-Type':'application/pdf'}});
    let clicked=false;context.document={createElement:()=>({click:()=>{clicked=true;},remove:()=>{}}),body:{appendChild:()=>{}}};
    context.URL={createObjectURL:()=> 'blob:ticket',revokeObjectURL:()=>{}};context.setTimeout=callback=>{callback();return 1;};
    await flow.download({status:'Ticketed',attemptId:'issued-1'});assert(clicked);assert.deepEqual(calls.map(call=>call.operation),['Attempt','ETicket']);assert(calls[1].url.endsWith('ETicket?attemptId=issued-1'));
});
test('Ticketed without an actual ticket number remains verification pending and cannot download',async()=>{
    const {flow,C}=setup(()=>({data:{attemptId:'issued-1',state:'Ticketed',supplierResponse:{}}}));
    assert.equal(C.issued({status:'Ticketed',ticketNumbers:[]}),false);
    assert.equal(flow.outcome([{status:'Ticketed',attemptId:'issued-1',bookingId:'1',pnr:'P1'}],1).status,'PendingVerification');
    await assert.rejects(()=>flow.download({status:'Ticketed',attemptId:'issued-1'}),/ticket numbers/);
    assert.equal(C.flattenSSR([{Code:'FREE',Price:0},{Code:'INVALID',Price:''}]).length,1);
});
