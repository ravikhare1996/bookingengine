const {test}=require('node:test');
const assert=require('node:assert/strict');
const fs=require('node:fs');
const path=require('node:path');
test('hotel results load their explorer before initializing recent searches',()=>{
 const view=fs.readFileSync(path.join(__dirname,'../ALNASA.PORTAL.UI/Views/SearchHotelDetails/SearchHotelDetails.cshtml'),'utf8');
 const explorerDependency=view.indexOf('~/Content/app/js/hotelExplorer.js');
 const recentInitialization=view.indexOf('renderResultRecents();');
 assert.ok(explorerDependency>=0 && explorerDependency<recentInitialization);
 assert.ok(recentInitialization>=0 && recentInitialization<view.indexOf('function renderResultRecents()'));
 assert.ok(view.includes('window.HotelExplorer.renderRecent(container, localStorage'));
 const deploy=fs.readFileSync(path.join(__dirname,'../artifacts/deploy-flight-release.ps1'),'utf8');
 assert.ok(deploy.includes("'Content/app/b2b-hotel'"));
});
test('hotel results use the live-rate booking details flow',()=>{
 const view=fs.readFileSync(path.join(__dirname,'../ALNASA.PORTAL.UI/Views/SearchHotelDetails/SearchHotelDetails.cshtml'),'utf8');
 assert.ok(view.includes("new URL('/HotelDetailsView/HotelDetailsView'"));
 assert.ok(!view.includes('/B2CHotel/Details'));
 const details=fs.readFileSync(path.join(__dirname,'../ALNASA.PORTAL.UI/Views/HotelDetailsView/HotelDetailsView.cshtml'),'utf8');
 assert.ok(details.includes('@Url.Action("Index", "HotelBooking")'));
});
test('unvouchered booking helper requires a confirmed supplier response',()=>{
 const contract=require('../ALNASA.PORTAL.UI/Content/app/js/hotelBookingContract.js');
 const held={responseStatus:1,error:{errorCode:0},hotelBookingStatus:'Confirmed',voucherStatus:false};
 assert.equal(contract.unvouchered(held),true);
 assert.equal(contract.unvouchered({...held,hotelBookingStatus:'Failed'}),false);
 assert.equal(contract.unvouchered({...held,error:{errorCode:3}}),false);
 assert.equal(contract.unvouchered({...held,voucherStatus:true}),false);
 assert.equal(contract.unvouchered({}),false);
});
