const fs = require('node:fs');
const path = require('node:path');
const root = path.resolve(__dirname, '..');
const target = path.join(root, 'output', 'Flight-Test-Lifecycle.postman_collection.json');
const script = code => ({ type: 'text/javascript', exec: code.trim().split('\n') });
const stop = `pm.execution.setNextRequest(null);`;
const req = (name, method, url, body, tests, pre = '') => ({
  name,
  request: { method, auth: { type:'bearer', bearer:[{key:'token',value:'{{apiBearerToken}}',type:'string'}] },
    header: body ? [{key:'Content-Type',value:'application/json'}] : [],
    url, ...(body ? {body:{mode:'raw',raw:body,options:{raw:{language:'json'}}}} : {}) },
  event: [...(pre ? [{listen:'prerequest',script:script(pre)}] : []), {listen:'test',script:script(tests)}]
});
const selected = `const d=pm.response.json(); pm.test('HTTP 200',()=>pm.response.to.have.status(200));
if(pm.response.code!==200){${stop}}`;
const items = [
req('01 Authenticate — assert Test', 'GET', '{{apiBase}}/Authenticate', null, `
const d=pm.response.json();
pm.test('Authenticated Test supplier profile',()=>{pm.response.to.have.status(200);pm.expect(d.environment).to.eql('Test');});
pm.collectionVariables.set('verifiedTest',d.environment==='Test'&&pm.response.code===200?'true':'false');
if(!pm.variables.get('runId'))pm.collectionVariables.set('runId',pm.variables.replaceIn('{{$guid}}'));
if(d.environment!=='Test'||pm.response.code!==200){${stop}}
`),
req('02 Search', 'POST', '{{apiBase}}/SearchFlightsAsync', '{{searchBody}}', `
const d=pm.response.json(); pm.test('Search succeeds',()=>pm.response.to.have.status(200));
if(pm.response.code!==200){${stop}}else{
 const r=d.supplierResponse.Response;
 const offset=Number(pm.variables.get('selectionOffset')||0);
 const type=Number(pm.variables.get('journeyType')||1);
 const nonLcc=pm.variables.get('requireNonLcc')==='true';
 const indices=r.Results.map((g,i)=>{const candidates=nonLcc?g.filter(f=>f.IsLCC===false):g;const flight=pm.variables.get(i===0?'flightNumber':'returnFlightNumber');const chosen=flight?candidates.find(f=>f.Segments[0].length===1&&String(f.Segments[0][0].Airline.FlightNumber)===flight):candidates[offset];return chosen&&chosen.ResultIndex;});
 pm.test('Original supplier selections and TraceId exist',()=>{pm.expect(r.TraceId).to.be.a('string').and.not.empty;pm.expect(indices.every(Boolean)).to.eql(true);});
 if(!indices.every(Boolean)){${stop}}else{
 pm.collectionVariables.set('traceId',r.TraceId);
 pm.collectionVariables.set('lookupTrace',r.TraceId);
 pm.collectionVariables.set('resultIndex',indices[0]);
 pm.collectionVariables.set('originalIndex',indices[0]);
 pm.collectionVariables.set('returnIndex',indices[1]||'');
 if(type===2&&indices.length!==2){pm.test('Separate domestic return groups',()=>pm.expect(indices.length).to.eql(2));${stop}}
 }
}
`, `
if(pm.collectionVariables.get('verifiedTest')!=='true'){pm.execution.skipRequest();${stop}}
const origin=pm.variables.get('origin')||'DEL', destination=pm.variables.get('destination')||'BOM';
const type=Number(pm.variables.get('journeyType')||1), day=pm.variables.get('departureDate');
const segments=[{Origin:origin,Destination:destination,FlightCabinClass:2,PreferredDepartureTime:day+'T00:00:00',PreferredArrivalTime:day+'T00:00:00'}];
if(type>1){const date=new Date(day+'T00:00:00Z');date.setUTCDate(date.getUTCDate()+3);const next=date.toISOString().slice(0,10)+'T00:00:00';segments.push({Origin:destination,Destination:type===2?origin:'BLR',FlightCabinClass:2,PreferredDepartureTime:next,PreferredArrivalTime:next});}
pm.collectionVariables.set('searchBody',JSON.stringify({TokenId:null,AdultCount:1,ChildCount:0,InfantCount:0,DirectFlight:false,OneStopFlight:false,JourneyType:type,Sources:JSON.parse(pm.variables.get('sources')||'null'),Segments:segments,PageNumber:1,PageSize:1000}));
`),
req('03 FareRule', 'POST', '{{apiBase}}/GetFareRule', '{"TokenId":"session:{{traceId}}","TraceId":"{{traceId}}","ResultIndex":"{{originalIndex}}"}', selected),
req('04 FareQuote', 'POST', '{{apiBase}}/GetFareQuote', '{"TokenId":"session:{{traceId}}","TraceId":"{{traceId}}","ResultIndex":"{{originalIndex}}"}', `
${selected}
if(pm.response.code===200){
 const envelope=d.supplierResponse.Response;
 const q=envelope.Results;
 if(pm.variables.get('requireNonLcc')==='true'){pm.test('Supplier confirms Non-LCC quote',()=>pm.expect(q.IsLCC).to.eql(false));if(q.IsLCC!==false){pm.execution.setNextRequest(null);}}
 pm.test('Quote matches search trace',()=>pm.expect(envelope.TraceId).to.eql(pm.collectionVariables.get('traceId')));
 pm.collectionVariables.set('resultIndex',q.ResultIndex);
 pm.collectionVariables.set('quote',JSON.stringify(q));
 const reviewed=pm.variables.get('acceptReviewedQuoteChanges')==='true';
 const limit=Number(pm.variables.get('reviewedFareLimit')||0);
 const changes=envelope.IsPriceChanged||envelope.IsTimeChanged||envelope.FlightDetailChangeInfo;
 if(envelope.IsGSTMandatory||q.IsGSTMandatory||envelope.IsSeatMandatory||q.IsSeatMandatory||envelope.IsMealMandatory||q.IsMealMandatory||(changes&&(!reviewed||!limit||q.Fare.PublishedFare>limit))){pm.test('No unreviewed required GST/SSR or quote changes',()=>pm.expect(false).to.eql(true));${stop}}
}
`),
req('05 SSR', 'POST', '{{apiBase}}/GetSSR', '{"TokenId":"session:{{traceId}}","TraceId":"{{traceId}}","ResultIndex":"{{resultIndex}}"}', `
const d=pm.response.json(); const code=(d.supplierResponse&&d.supplierResponse.Response&&d.supplierResponse.Response.Error&&d.supplierResponse.Response.Error.ErrorCode)||0;
pm.test('SSR available or supplier explicitly reports no optional SSR',()=>pm.expect(pm.response.code===200||code===27).to.eql(true));
if(pm.response.code!==200&&code!==27){${stop}}
`),
req('06 Existing attempts for fresh trace', 'GET', '{{apiBase}}Operations/attempts?traceId={{traceId}}', null, `
const d=pm.response.json();
pm.test('No previous mutation for fresh trace',()=>{pm.response.to.have.status(200);pm.expect(d).to.be.an('array').with.lengthOf(0);});
if(pm.response.code!==200||!Array.isArray(d)||d.length){${stop}}
`),
req('07 Book / LCC Ticket', 'POST', '{{apiBase}}/{{bookingOperation}}', '{{bookingBody}}', `
const d=pm.response.json();
pm.test('Supplier booking accepted with PNR',()=>{pm.response.to.have.status(200);pm.expect(d.pnr||d.data).to.exist;});
pm.collectionVariables.set('lookupTrace',d.traceId||pm.collectionVariables.get('traceId'));
let refs=[];if(d.pnr)refs=[{pnr:d.pnr,bookingId:d.bookingId}];
else if(Array.isArray(d.data))refs=d.data.map(row=>row.data).filter(Boolean).map(row=>({pnr:row.pnr||row.PNR,bookingId:row.bookingId||row.BookingId})).filter(row=>row.pnr);
else if(d.onwardBooking)refs=[{pnr:d.onwardBooking.pnr,bookingId:d.onwardBooking.bookingId}];
const first=refs.shift()||{};pm.collectionVariables.set('pnr',first.pnr||'');pm.collectionVariables.set('bookingId',String(first.bookingId||''));pm.collectionVariables.set('pendingReferences',JSON.stringify(refs));
pm.execution.setNextRequest('08 BookingDetails');
`, `
if(pm.variables.get('executeTestBooking')!=='true'||pm.collectionVariables.get('verifiedTest')!=='true'){pm.execution.skipRequest();${stop}}else{
 const passenger=JSON.parse(pm.variables.get('passengerJson'));
 passenger.Title='Mr';
 for(const key of ['GSTNumber','GSTCompanyName','GSTCompanyAddress','GSTCompanyContactNumber','GSTCompanyEmail'])delete passenger[key];
 const trace=pm.collectionVariables.get('traceId'),type=Number(pm.variables.get('journeyType')||1);
 const body={TokenId:'session:'+trace,TraceId:trace,Passengers:[passenger]};
 if(pm.variables.get('acceptReviewedQuoteChanges')==='true'){body.IsPriceChangedAccepted=true;body.IsTimeChangedAccepted=true;}
 if(type===2){body.OnwardResultIndex=pm.collectionVariables.get('resultIndex');body.ReturnResultIndex=pm.collectionVariables.get('returnIndex');}else body.ResultIndex=pm.collectionVariables.get('resultIndex');
 pm.collectionVariables.set('bookingOperation',type===2?'BookFlightRoundTrip':type===3?'BookFlightMultiCity':'BookFlight');
 pm.collectionVariables.set('bookingBody',JSON.stringify(body));
 pm.request.headers.upsert({key:'Idempotency-Key',value:pm.variables.get('runId')+':book'});
}
`),
req('08 BookingDetails', 'POST', '{{apiBase}}/SyncBooking', '{{lookupBody}}', `
const d=pm.response.json();
pm.test('Booking details exist',()=>pm.response.to.have.status(200));
pm.test('Booking is held or ticketed',()=>pm.expect(['Held','Ticketed']).to.include(d.bookingState));
pm.collectionVariables.set('bookingState',d.bookingState||'Unknown');
if(d.bookingState==='Held'){
 pm.collectionVariables.set('pnr',d.data.pnr||d.data.PNR);pm.collectionVariables.set('bookingId',String(d.data.bookingId||d.data.BookingId));
}else{if(d.bookingState==='Ticketed'){const itinerary=d.data.flightItinerary||d.data.FlightItinerary;const passengers=itinerary.passenger||itinerary.Passenger;pm.test('Actual passenger ticket numbers exist',()=>pm.expect(passengers.every(p=>{const t=p.ticket||p.Ticket;return t&&(t.ticketNumber||t.TicketNumber);})).to.eql(true));}const pending=JSON.parse(pm.collectionVariables.get('pendingReferences')||'[]');if(d.bookingState==='Ticketed'&&pending.length){const next=pending.shift();pm.collectionVariables.set('pnr',next.pnr);pm.collectionVariables.set('bookingId',String(next.bookingId));pm.collectionVariables.set('pendingReferences',JSON.stringify(pending));pm.execution.setNextRequest('08 BookingDetails');}else{${stop}}}
`, `
const p=JSON.parse(pm.variables.get('passengerJson'));
const body={TokenId:'session:'+pm.collectionVariables.get('lookupTrace'),TraceId:pm.collectionVariables.get('lookupTrace'),FirstName:p.FirstName,LastName:p.LastName};
if(pm.collectionVariables.get('pnr'))body.PNR=pm.collectionVariables.get('pnr');
if(pm.collectionVariables.get('bookingId'))body.BookingId=pm.collectionVariables.get('bookingId');
pm.collectionVariables.set('lookupBody',JSON.stringify(body));
`),
req('09 Confirm held Non-LCC Ticket', 'POST', '{{apiBase}}/ConfirmTicket', '{{ticketBody}}', `
pm.test('Held Ticket request accepted',()=>pm.expect([200,202]).to.include(pm.response.code));
`, `
if(pm.variables.get('executeTestBooking')!=='true'||pm.collectionVariables.get('bookingState')!=='Held'){pm.execution.skipRequest();${stop}}else{
 const body=JSON.parse(pm.collectionVariables.get('lookupBody'));body.Passengers=[JSON.parse(pm.variables.get('passengerJson'))];
 pm.collectionVariables.set('ticketBody',JSON.stringify(body));pm.request.headers.upsert({key:'Idempotency-Key',value:pm.variables.get('runId')+':ticket:'+body.BookingId});
}
`),
req('10 Final ticket details', 'POST', '{{apiBase}}/SyncBooking', '{{lookupBody}}', `
const d=pm.response.json();pm.test('Final verified ticket and passenger ticket numbers',()=>{pm.response.to.have.status(200);pm.expect(d.bookingState).to.eql('Ticketed');const itinerary=d.data.flightItinerary||d.data.FlightItinerary;pm.expect((itinerary.passenger||itinerary.Passenger).every(p=>{const t=p.ticket||p.Ticket;return t&&(t.ticketNumber||t.TicketNumber);})).to.eql(true);});
const pending=JSON.parse(pm.collectionVariables.get('pendingReferences')||'[]');if(d.bookingState==='Ticketed'&&pending.length){const next=pending.shift();pm.collectionVariables.set('pnr',next.pnr);pm.collectionVariables.set('bookingId',String(next.bookingId));pm.collectionVariables.set('pendingReferences',JSON.stringify(pending));pm.execution.setNextRequest('08 BookingDetails');}else{${stop}}
`)
];
const variables={apiBase:'http://localhost:5248/api/Flight',apiBearerToken:'',executeTestBooking:'false',journeyType:'1',origin:'DEL',destination:'BOM',departureDate:'2026-12-23',sources:'["6E"]',selectionOffset:'1',flightNumber:'',returnFlightNumber:'',passengerJson:'{}',runId:''};
const collection={info:{name:'Flight Test — Search to verified ticket',schema:'https://schema.getpostman.com/json/collection/v2.1.0/collection.json',description:'Local server-managed Test profile only. Mutation is disabled by default. Do not rerun an uncertain itinerary. Credentials and passenger inputs must be supplied privately.'},variable:Object.entries(variables).map(([key,value])=>({key,value,type:'string'})),item:items};
fs.mkdirSync(path.dirname(target),{recursive:true});fs.writeFileSync(target,JSON.stringify(collection,null,2));
console.log('Created output/Flight-Test-Lifecycle.postman_collection.json');
