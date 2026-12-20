const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');
function load() {
    const nodes = {};
    const document = {getElementById:id => nodes[id] ||= {},querySelector:id => nodes[id] ||= {}};
    const window = {document};
    const context = vm.createContext({window,console});
    for (const file of ['flightBookingContract.js','flightCheckoutPresentation.js']) vm.runInContext(fs.readFileSync('ALNASA.PORTAL.UI/Content/app/js/'+file,'utf8'),context);
    return {P:window.FlightCheckoutPresentation,nodes};
}
function segment(from,to,departure='2026-12-15T18:10:00',arrival='2026-12-15T20:30:00') {
    return {Origin:{Airport:{AirportCode:from,CityName:from,AirportName:'Airport '+from,Terminal:'2'},DepTime:departure},Destination:{Airport:{AirportCode:to,CityName:to},ArrTime:arrival},Airline:{AirlineCode:'IX',FlightNumber:'1465',AirlineName:'Air India Express'},Duration:140,Baggage:'15 KG',CabinBaggage:'7 KG'};
}
test('checkout preserves connecting segments and every journey for all supported selection shapes',()=>{
    const {P}=load();
    const onward={Segments:[[segment('DEL','GOI'),segment('GOI','BOM')]],resultIndex:'O'};
    const back={Segments:[[segment('BOM','DEL')]],resultIndex:'R'};
    assert.equal(P.journeys({FullFlightData:onward})[0].segments.length,2);
    assert.deepEqual(Array.from(P.journeys({onwardFlight:onward,returnFlight:back}),j=>j.label),['Onward','Return']);
    const combined={Segments:[onward.Segments[0],back.Segments[0]],resultIndex:'C'};
    assert.deepEqual(Array.from(P.journeys({JourneyType:2,FullFlightData:combined}),j=>j.label),['Onward','Return']);
    assert.deepEqual(Array.from(P.journeys({JourneyType:3,FullFlightData:combined}),j=>j.label),['Flight 1','Flight 2']);
});
test('supplier local clock and date are preserved even when timestamps carry an offset',()=>{
    const {P}=load();
    const value=P.stamp('2026-12-15T23:55:00-08:00');
    assert.equal(value.time,'23:55');assert.match(value.date,/15 Dec 2026/);
    assert.equal(P.stamp(null).time,'Not supplied');
});
test('itinerary and baggage map actual supplier values and escape supplier markup',()=>{
    const {P,nodes}=load();const raw=segment('DEL','BOM');raw.Airline.AirlineName='<img src=x onerror=alert(1)>';
    P.render({FullFlightData:{Segments:[[raw]]}});
    assert.match(nodes.modalItineraryContent.innerHTML,/&lt;img/);
    assert.doesNotMatch(nodes.modalItineraryContent.innerHTML,/<img/);
    assert.match(nodes.modalItineraryContent.innerHTML,/18:10/);
    assert.match(nodes['#baggage .table-responsive'].innerHTML,/15 KG/);
    assert.match(nodes['#baggage .table-responsive'].innerHTML,/7 KG/);
    assert.match(nodes.checkoutItinerary.innerHTML,/DEL → BOM/);
});
test('fare rules are extracted from supplier envelopes without rendering executable HTML',()=>{
    const {P}=load();
    const rules=P.ruleText({Response:{FareRules:[{FareRuleDetail:'Change fee<br>As supplied <b>by airline</b>'}]}});
    assert.equal(rules[0],'Change fee\nAs supplied by airline');
    assert.equal(P.ruleText({Response:{}}).length,0);
});
test('fare summary reconciles per-leg base/tax/adjustment and original zero-price services without double counting taxes',()=>{
    const {P}=load();
    const flight=(base,tax,total)=>({fare:{currency:'INR',baseFare:base,tax,offeredFare:total,taxBreakup:[{key:'YQ',value:tax}]},resultIndex:'x'});
    const summary=P.fareDetails({onwardFlight:flight(100,20,115),returnFlight:flight(200,30,230)},[
        {label:'adult 1 · Onward baggage',object:{Code:'NONE',Price:0,Currency:'INR'}},
        {label:'adult 1 · Return meal',object:{Code:'MEAL',Price:25.5,Currency:'INR'}},
        {label:'adult 1 · seat preference',object:{Code:'W'}}]);
    assert.equal(summary.sections[0].rows[2].amount,-5);
    assert.equal(summary.sections[0].taxes[0].amount,20);
    assert.equal(summary.services[0].amount,0);assert.equal(summary.services[2].amount,null);
    assert.equal(summary.fareTotal,345);assert.equal(summary.serviceTotal,25.5);assert.equal(summary.total,370.5);
    assert.throws(()=>P.fareDetails({FullFlightData:flight(100,20,120)},[{object:{Price:10,Currency:'USD'}}]),/currency/);
});
