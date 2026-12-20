const fs=require('node:fs');
const path=require('node:path');
const cp=require('node:child_process');
const crypto=require('node:crypto');
const root=path.resolve(__dirname,'..');
const newman=require(path.resolve(process.argv[2]));
const privateInput=JSON.parse(fs.readFileSync(0,'utf8').replace(/^\uFEFF/,''));
const runId=crypto.randomUUID();
const bridgeBase={root,apiBearerToken:privateInput.apiBearerToken,runId};
function bridge(values){
 let output;
 try{output=cp.execFileSync('dotnet',[path.join(root,'tmp/flight-postman-session/FlightPostmanSession.dll')],{input:JSON.stringify({...bridgeBase,...values}),encoding:'utf8',maxBuffer:8*1024*1024});}
 catch(error){let detail;try{detail=JSON.parse(error.stdout);}catch{}throw new Error(detail&&detail.ok===false?detail.message:'Local session/reservation helper failed. No diagnostic replay is permitted.');}
 const result=JSON.parse(output);if(!result.ok)throw new Error(result.message||'Local reservation failed');return result;
}
const sensitive=new Set(['authorization','token','tokenid','suppliertoken','password','apibearertoken','firstname','lastname','middlename','dateofbirth','email','contactno','phone','pan','passportno','passportnumber','passportexpiry','passportissuedate','addressline1','addressline2','gstnumber','gstcompanyemail','gstcompanycontactnumber','gstcompanyaddress','gstcompanyname']);
function redact(v){if(Array.isArray(v))return v.map(redact);if(v&&typeof v==='object')return Object.fromEntries(Object.entries(v).map(([k,value])=>[k,sensitive.has(k.toLowerCase())?'[REDACTED]':redact(value)]));return v;}
function json(text){try{return JSON.parse(text);}catch{return null;}}
const script=code=>({type:'text/javascript',exec:code.trim().split('\n')});
function request(name,url,body,tests,pre=''){
 return {name,request:{method:'POST',auth:{type:'noauth'},header:[{key:'Content-Type',value:'application/json'}],url,body:{mode:'raw',raw:body,options:{raw:{language:'json'}}}},event:[...(pre?[{listen:'prerequest',script:script(pre)}]:[]),{listen:'test',script:script(tests)}]};
}
const check=`const d=pm.response.json();const r=d.Response;pm.test('Supplier success',()=>{pm.response.to.have.status(200);pm.expect(r.Error.ErrorCode).to.eql(0);pm.expect(r.ResponseStatus).to.eql(1);});if(!r||r.ResponseStatus!==1||r.Error.ErrorCode!==0)pm.execution.setNextRequest(null);`;
const selection='{"EndUserIp":"{{endUserIp}}","TokenId":"{{supplierToken}}","TraceId":"{{supplierTrace}}","ResultIndex":"{{supplierIndex}}"}';
const collection={info:{name:'Direct TBO Test comparison — cached session and durable reservation',schema:'https://schema.getpostman.com/json/collection/v2.1.0/collection.json',description:'Run with the local operator bridge. It validates the Test profile, reuses the existing managed token and atomically reserves the itinerary before Ticket. No credentials are included in this file. Never replay uncertain bookings.'},variable:[{key:'executeTestBooking',value:'false'}],item:[
 {name:'Preflight',item:[
 request('D1 Direct supplier Search','{{searchUrl}}','{{directSearchBody}}',`${check}
 if(r&&r.ResponseStatus===1){const index=r.Results[0][Number(pm.variables.get('selectionOffset')||2)].ResultIndex;pm.collectionVariables.set('supplierTrace',r.TraceId);pm.collectionVariables.set('supplierIndex',index);}`),
 request('D2 Direct supplier FareRule','{{fareRuleUrl}}',selection,check),
 request('D3 Direct supplier FareQuote','{{fareQuoteUrl}}',selection,`${check}
 if(r&&r.ResponseStatus===1){pm.collectionVariables.set('supplierIndex',r.Results.ResultIndex);}`),
 request('D4 Direct supplier SSR','{{ssrUrl}}',selection,`const d=pm.response.json();const r=d.Response;pm.test('SSR succeeds or explicitly unavailable',()=>pm.expect(r.Error.ErrorCode===0||r.Error.ErrorCode===27).to.eql(true));`)
 ]},
 {name:'Mutation',item:[
 request('D5 Direct supplier Ticket','{{ticketUrl}}','{{ticketBody}}',`${check}
 if(r&&r.Response){pm.collectionVariables.set('supplierPNR',r.Response.PNR||'');pm.collectionVariables.set('supplierBookingId',String(r.Response.BookingId||''));}
 pm.execution.setNextRequest('D6 Direct supplier BookingDetails');`, `if(pm.variables.get('executeTestBooking')!=='true'||!pm.variables.get('reservedAttemptId')){pm.execution.skipRequest();pm.execution.setNextRequest(null);}`),
 request('D6 Direct supplier BookingDetails','{{detailsUrl}}','{{directDetailsBody}}',`${check}
 if(r&&r.ResponseStatus===1){const itinerary=r.FlightItinerary||(r.Response&&r.Response.FlightItinerary);pm.test('Real passenger ticket numbers',()=>pm.expect(itinerary.Passenger.every(p=>p.Ticket&&p.Ticket.TicketNumber)).to.eql(true));}`, `const p=JSON.parse(pm.variables.get('passengerJson'));const b={EndUserIp:pm.variables.get('endUserIp'),TokenId:pm.variables.get('supplierToken'),TraceId:pm.variables.get('supplierTrace'),FirstName:p.FirstName,LastName:p.LastName};const pnr=pm.collectionVariables.get('supplierPNR'),id=pm.collectionVariables.get('supplierBookingId');if(pnr)b.PNR=pnr;if(id)b.BookingId=Number(id);pm.collectionVariables.set('directDetailsBody',JSON.stringify(b));`)
 ]}
]};
fs.writeFileSync(path.join(root,'output/Direct-TBO-Test.postman_collection.json'),JSON.stringify(collection,null,2));
const executions=[],failures=[];
async function run(folder,variables){return await new Promise((resolve,reject)=>{
 newman.run({collection,folder:[folder],environment:{values:Object.entries(variables).map(([key,value])=>({key,value:String(value),enabled:true}))},reporters:[],timeoutRequest:310000,timeoutScript:10000},(err,summary)=>{
  if(err)return reject(err);
  failures.push(...summary.run.failures.map(f=>({request:f.source&&f.source.name,message:f.error&&f.error.message})));
  resolve(summary);
 }).on('request',(err,args)=>{
  const response=args.response;
  executions.push({name:args.item.name,request:{method:args.request.method,url:args.request.url.toString(),body:redact(json(args.request.body.raw))},response:response?{code:response.code,body:redact(json(response.stream.toString()))}:null,error:err?err.message:null});
  console.log(args.item.name+': HTTP '+(response?response.code:'transport error'));
 });
});}
function objects(value){if(Array.isArray(value))return value.flatMap(objects);if(value&&typeof value==='object')return [value,...Object.values(value).flatMap(objects)];return [];}
(async()=>{
 let attemptId=null,prepared;
 try{
  prepared=bridge({mode:'prepare'});
  if(prepared.environment!=='Test')throw new Error('Test profile required');
  const date=privateInput.departureDate||'2026-12-23';
  const variables={...prepared,selectionOffset:privateInput.selectionOffset||'3',passengerJson:privateInput.passengerJson};
  variables.directSearchBody=JSON.stringify({EndUserIp:prepared.endUserIp,TokenId:prepared.supplierToken,AdultCount:1,ChildCount:0,InfantCount:0,DirectFlight:false,OneStopFlight:false,JourneyType:1,PreferredAirlines:null,Segments:[{Origin:'DEL',Destination:'BOM',FlightCabinClass:2,PreferredDepartureTime:date+'T00:00:00',PreferredArrivalTime:date+'T00:00:00'}],Sources:['6E']});
  const preflight=await run('Preflight',variables);
  if(preflight.run.failures.length||preflight.run.executions.length!==4)throw new Error('Supplier preflight failed; no Ticket submitted.');
  const raw=preflight.run.executions.map(e=>JSON.parse(e.response.stream.toString()));
  const q=raw[2].Response;
  if(q.Results.IsLCC!==true||q.IsGSTMandatory||q.Results.IsGSTMandatory||q.IsSeatMandatory||q.Results.IsSeatMandatory||q.IsMealMandatory||q.Results.IsMealMandatory||q.IsPriceChanged||q.IsTimeChanged)throw new Error('This minimal diagnostic requires an unchanged LCC quote without mandatory GST/SSR.');
  const passenger=JSON.parse(privateInput.passengerJson),fd=q.Results.FareBreakdown.find(f=>f.PassengerType===1);
  if(!fd||fd.PassengerCount!==1)throw new Error('A matching one-adult FareBreakdown is required.');
  passenger.Title='Mr';
  for(const key of ['GSTNumber','GSTCompanyName','GSTCompanyAddress','GSTCompanyContactNumber','GSTCompanyEmail'])passenger[key]='';
  if(!q.IsPanRequiredAtTicket&&!q.Results.IsPanRequiredAtTicket)delete passenger.PAN;
  passenger.Fare={BaseFare:fd.BaseFare,Tax:fd.Tax,YQTax:fd.YQTax,TransactionFee:fd.TransactionFee||0,AirTransFee:fd.AirTransFee||0,AdditionalTxnFeePub:fd.AdditionalTxnFeePub||0,AdditionalTxnFeeOfrd:fd.AdditionalTxnFeeOfrd||0,OtherCharges:q.Results.Fare.OtherCharges||0};
  const segments=q.Results.Segments.flat();
  const first=segments[0].Origin.Airport.AirportCode,last=segments[segments.length-1].Destination.Airport.AirportCode;
  const relevant=item=>item.Origin===first&&item.Destination===last||segments.some(s=>s.Origin.Airport.AirportCode===item.Origin&&s.Destination.Airport.AirportCode===item.Destination);
  for(const [field,code] of [['Baggage','NoBaggage'],['MealDynamic','NoMeal'],['SeatDynamic','NoSeat']]){
   const choices=objects(raw[3].Response[field]).filter(o=>o.Code===code&&Number(o.Price)===0&&relevant(o));
   const unique=[...new Map(choices.map(o=>[JSON.stringify(o),o])).values()];if(unique.length)passenger[field]=unique;
  }
  const body={EndUserIp:prepared.endUserIp,TokenId:prepared.supplierToken,TraceId:q.TraceId,ResultIndex:q.Results.ResultIndex,Passengers:[passenger],IsPriceChangeAccepted:false,AgentReferenceNo:'postman-'+runId};
  const reservation=bridge({mode:'reserve',profileId:prepared.profileId,profileVersion:prepared.profileVersion,body,quote:q,rules:raw[1]});
  attemptId=reservation.attemptId;console.log('Durable Test itinerary reservation: '+attemptId);
  const mutation=await run('Mutation',{...variables,executeTestBooking:'true',reservedAttemptId:String(attemptId),supplierTrace:q.TraceId,supplierIndex:q.Results.ResultIndex,ticketBody:JSON.stringify(body)});
  const ticketExecution=mutation.run.executions.find(e=>e.item.name==='D5 Direct supplier Ticket');
  const ticket=ticketExecution&&ticketExecution.response?JSON.parse(ticketExecution.response.stream.toString()):{};
  const completion=bridge({mode:'complete',profileId:prepared.profileId,profileVersion:prepared.profileVersion,attemptId,response:ticket});
  console.log(JSON.stringify({attemptId,traceId:q.TraceId,state:completion.state,errorCode:completion.errorCode,pnr:completion.pnr||null}));
 }catch(error){console.error(error.message);failures.push({request:'Local diagnostic guard',message:error.message});process.exitCode=1;}
 finally{
  fs.writeFileSync(path.join(root,'output/Direct-TBO-Postman-Run.redacted.json'),JSON.stringify({runner:'Newman',environment:'Test',attemptId,executions,failures},null,2));
  if(failures.length)process.exitCode=1;
 }
})();
