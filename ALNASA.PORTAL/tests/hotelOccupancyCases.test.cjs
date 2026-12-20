const {test}=require('node:test');
const assert=require('node:assert/strict');
const fs=require('node:fs');
const vm=require('node:vm');
const C=require('../ALNASA.PORTAL.UI/Content/app/js/hotelBookingContract.js');
const V=require('../ALNASA.PORTAL.UI/Content/app/js/hotelValidation.js');
const source=fs.readFileSync(require('path').join(__dirname,'../ALNASA.PORTAL.UI/Views/HotelBooking/Index.cshtml'),'utf8');
function load(name,c){const start=source.search(new RegExp('^(async )?function '+name+'\\(','m'));assert.ok(start>=0);const rest=source.slice(start),next=rest.slice(1).search(/^(?:async )?function /m);vm.runInNewContext(rest.slice(0,next<0?undefined:next+1).replaceAll('@@','@'),c);return c[name];}
const shapes=[[[1,0]],[[2,2]],[[1,0],[1,0]],[[1,2],[2,0]]];
for(const [destination,country] of [['Domestic','IN'],['International','AE']]) for(const [i,shape] of shapes.entries()){
 test(`Case ${i+1+(country==='AE'?4:0)}: ${destination} search and room-wise booking payload`,async()=>{
  const rooms=shape.map(([adults,children])=>({adults,children,childrenAges:children?[0,8]:[]}));
  const nodes={city:{dataset:{id:'123'}},nationality:{value:'IN'},checkIn:{value:'2026-12-10'},checkOut:{value:'2026-12-12'},sort:{value:'Price'}};
  let sent;
  const c={HotelBookingContract:C,window:{__HOTEL_END_USER_IP__:"103.120.45.10"},state:{rooms,destinationCountry:country,selected:{bookingCode:'OFFER',hotel:{}},verifiedOffer:{bookingCode:'OFFER',netAmount:117128.709565741},validation:V.rules({}),prebook:{hotelResult:[{rooms:rooms.map((_,j)=>({bookingCode:'ROOM-'+j,netAmount:100+j*50}))}]}},HotelValidation:V,$:id=>nodes[id]||=( {value:'',disabled:false,classList:{add(){},remove(){}}}),num:()=>null,message:t=>{throw Error(t)},sessionStorage:{setItem(){},getItem(){return null;},removeItem(){}},show(){},renderBookingDetails(){},updateHoldButton(){},showBookingSuccess(){},checkStatus(){},request:async(route,opts)=>{assert.equal(route,'hotels/book');sent=JSON.parse(opts.body);return {bookingId:1,hotelBookingStatus:'Confirmed',responseStatus:1,error:{errorCode:0}};}};
  const search=load('searchPayload',c)();assert.deepEqual(JSON.parse(JSON.stringify(search.rooms)),rooms);assert.equal(search.noOfRooms,rooms.length);
  const guests=load('guestCount',c)();
  c.travellerPayload=()=>Array.from(guests,(g,j)=>({roomNo:g.room,paxType:g.type==='Adult'?1:2,age:g.type==='Adult'?30:g.age,title:'Mr',firstName:'Guest'+j,lastName:'Test',leadPassenger:j===0||guests[j-1].room!==g.room,email:'test@example.com',phoneno:'1234567890'}));
  // Keep supplier-specific validation separate; test the actual grouping and outgoing request.
  c.HotelValidation={...V,bookingFields:()=>({})};load('hotelField',c);load('toTboPassenger',c);await load('book',c)();
    assert.equal(sent.hotelRoomsDetails.length,rooms.length);assert.equal(sent.guestNationality,'IN');
    sent.hotelRoomsDetails.forEach((r,j)=>{assert.equal(r.hotelPassenger.filter(p=>p.paxType===1).length,rooms[j].adults);assert.deepEqual(r.hotelPassenger.filter(p=>p.paxType===2).map(p=>p.age),rooms[j].childrenAges);assert.equal(r.hotelPassenger.filter(p=>p.leadPassenger).length,1);assert.equal(Object.hasOwn(r,'netAmount'),false);});
    assert.equal(sent.netAmount,117128.709565741);assert.equal(sent.bookingCode,'OFFER');assert.equal(sent.isVoucherBooking,true);
 });
}
test('blank, fractional, missing ages and zero adults cannot become a search',()=>{
 for(const rooms of [[],[{adults:0,children:0,childrenAges:[]}],[{adults:1,children:2,childrenAges:[8]}],[{adults:1,children:1,childrenAges:[NaN]}],[{adults:1,children:1,childrenAges:[1.5]}]])assert.throws(()=>V.occupancy(rooms));
});
test('booking cannot change child ages or move guests between rooms',()=>{
 const rooms=[{adults:1,children:1,childrenAges:[8]}];
 assert.throws(()=>V.roomPassengers([{roomNo:1,paxType:1,age:30},{roomNo:1,paxType:2,age:9}],rooms),/match the search/);
 assert.throws(()=>V.roomPassengers([{roomNo:2,paxType:1,age:30}],rooms),/assignment/);
});
test('missing verified offer blocks booking before submission',async()=>{
 let sent=false,error='';const rooms=[{adults:1,children:0,childrenAges:[]},{adults:1,children:0,childrenAges:[]}];
 const c={HotelBookingContract:C,state:{rooms,selected:{bookingCode:'X'},prebook:{rooms:[{netAmount:100}]}},HotelValidation:V,$:()=>({}),travellerPayload:()=>rooms.map((_,i)=>({roomNo:i+1,paxType:1,age:30})),message:t=>error=t,updateHoldButton(){},request:async()=>{sent=true;}};load('hotelField',c);await load('book',c)();assert.equal(sent,false);assert.match(error,/fresh PreBook/);
});
