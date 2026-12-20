(function(root){
'use strict';
const get=(o,...keys)=>keys.map(k=>o?.[k]).find(v=>v!==undefined&&v!==null);
function errorText(error){const d=error?.response?.data??error?.data??error;const fields=d?.errors||d?.Errors;if(fields&&typeof fields==='object'){const messages=Object.values(fields).flat().filter(Boolean);if(messages.length)return messages.join('\n');}const text=get(d,'detail','Detail','message','Message','title','Title','errorMessage','ErrorMessage')||error?.message||'Unable to complete the hotel booking.'; const code=get(d,'errorCode','ErrorCode'),trace=get(d,'traceId','TraceId');return text+(code!=null?' ? Error '+code:'')+(trace?' ? Trace '+trace:'');}
function changed(d){return ['priceChanged','PriceChanged','isPriceChanged','IsPriceChanged','cancellationPolicyChanged','CancellationPolicyChanged','isCancellationPolicyChanged','IsCancellationPolicyChanged'].some(k=>d?.[k]===true);}
function snapshot(p,code,roomCount){
 if(typeof code!=='string'||!code.length)throw Error('Select a fresh booking offer.');
 const hotels=get(p,'hotelResult','HotelResult')||[];
 const offers=Array.isArray(hotels)?hotels.flatMap(h=>get(h,'rooms','Rooms')||[]):[];
 const matches=offers.filter(r=>get(r,'bookingCode','BookingCode')===code);
 if(matches.length>1)throw Error('PreBook returned an ambiguous offer. Search again.');
 const offer=matches[0];
 if(offers.length&&!offer)throw Error('PreBook did not verify the selected BookingCode. Search again.');
 const amount=get(p,'netAmount','NetAmount')??get(offer,'netAmount','NetAmount');
 if(typeof amount!=='number'||!Number.isFinite(amount)||amount<=0)throw Error('Exact NetAmount is missing from PreBook. Search again.');
 const names=get(offer,'name','Name');
 if(Array.isArray(names)&&names.length&&names.length!==roomCount)throw Error('PreBook room allocation does not match your requested rooms.');
 return {bookingCode:code,netAmount:amount,traceId:get(p,'traceId','TraceId'),expiresAt:get(p,'expiresAt','ExpiresAt')};
}
function plainEmail(value){return /^[^\s@<>()[\]:]+@[^\s@<>()[\]:]+\.[^\s@<>()[\]:]+$/.test(value);}
function ipv4(value){if(typeof value!=='string'||!/^\d{1,3}(\.\d{1,3}){3}$/.test(value)||value.split('.').some(x=>Number(x)>255)||/^(127|0)\./.test(value)||value==='255.255.255.255')throw Error('A configured routing IPv4 is required. Set HotelEndUserIp to the backend-approved address; loopback addresses are not allowed.');return value;}
function supplierTrace(value){return typeof value==='string'&&value.length>0&&!/^[0-9a-f]{2}-[0-9a-f]{32}-[0-9a-f]{16}-[0-9a-f]{2}$/i.test(value)&&!/^00-/i.test(value)?value:null;}
function identifiers(value,fromError=false){const ids={};const id=get(value,'bookingId','BookingId');if(Number.isInteger(Number(id))&&Number(id)>0)ids.bookingId=Number(id);for(const key of ['confirmationNo','bookingRefNo']){const v=get(value,key,key[0].toUpperCase()+key.slice(1));if(typeof v==='string'&&v)ids[key]=v;}const trace=supplierTrace(get(value,'supplierTraceId','SupplierTraceId')||(!fromError?get(value,'traceId','TraceId'):null));if(trace)ids.supplierTraceId=trace;return ids;}
function lookup(booking,ip,lead){const payload={endUserIp:ipv4(ip)},id=get(booking,'bookingId','BookingId','id'),confirmation=get(booking,'confirmationNo','ConfirmationNo'),trace=supplierTrace(get(booking,'supplierTraceId','SupplierTraceId','traceId','TraceId'));if(Number.isInteger(Number(id))&&Number(id)>0)payload.bookingId=Number(id);else if(confirmation&&lead?.firstName&&lead?.lastName)Object.assign(payload,{confirmationNo:confirmation,firstName:lead.firstName,lastName:lead.lastName});else if(trace)payload.traceId=trace;else {const error=Error('No supplier booking lookup identifier was returned. Contact support before trying another booking.');error.code='NO_BOOKING_IDENTIFIER';throw error;}return payload;}
function successful(d,http=200){const error=get(d,'error','Error');return get(d,'voucherStatus','VoucherStatus')!==false&&http===200&&Number(get(d,'responseStatus','ResponseStatus'))===1&&Number(get(error,'errorCode','ErrorCode'))===0&&/^(confirmed|success|successful|ticketed|vouchered)$/i.test(String(get(d,'hotelBookingStatus','HotelBookingStatus')||''));}
function unvouchered(d,http=200){const error=get(d,'error','Error');return http===200&&Number(get(d,'responseStatus','ResponseStatus'))===1&&Number(get(error,'errorCode','ErrorCode'))===0&&/^(confirmed|onhold|on hold|unvouchered)$/i.test(String(get(d,'hotelBookingStatus','HotelBookingStatus')||''))&&(/^(false|onhold|on hold|unvouchered)$/i.test(String(get(d,'voucherStatus','VoucherStatus'))));}
async function generateVoucher(booking,request,ip,hotelRoomsDetails){
 const id=Number(get(booking,'bookingId','BookingId'));
 if(!Number.isInteger(id)||id<=0)throw Error('A confirmed supplier booking ID is required to generate a voucher.');
 const current=await request('hotels/booking-detail',{method:'POST',body:JSON.stringify({bookingId:id,endUserIp:ipv4(ip)})});
 if(Number(get(current,'bookingId','BookingId'))!==id||!(successful(current,current.__httpStatus??200)||unvouchered(current,current.__httpStatus??200))||detailError(current))throw Error('Verify the confirmed booking before generating its voucher.');
 if(get(current,'voucherStatus','VoucherStatus')===true)return {...booking,...current};
 if(!unvouchered(current))throw Error('The supplier has not verified the voucher status. Refresh booking details.');
 const voucherRequest={bookingId:id,endUserIp:ipv4(ip)};
 if(Array.isArray(hotelRoomsDetails))voucherRequest.hotelRoomsDetails=hotelRoomsDetails;
 const result=await request('hotels/generate-voucher',{method:'POST',body:JSON.stringify(voucherRequest)});
 if((result.__httpStatus??200)!==200||Number(get(result,'bookingId','BookingId'))!==id||!successful(result)||get(result,'voucherStatus','VoucherStatus')!==true)throw Error('Voucher confirmation is pending. Refresh booking status before trying again.');
 return {...booking,...current,...result};
}
function passport(p,required,now=new Date()){
 const values=[p.passportNo,p.passportIssueDate,p.passportExpDate];if(!required&&!values.some(Boolean))return;
 const valid=v=>typeof v==='string'&&/^\d{4}-\d{2}-\d{2}$/.test(v)&&Number(v.slice(0,4))>1900&&!isNaN(Date.parse(v))&&new Date(v+'T00:00:00Z').toISOString().slice(0,10)===v;
 const today=new Date(now.getTime()-now.getTimezoneOffset()*60000).toISOString().slice(0,10);
 if(!p.passportNo||!valid(p.passportIssueDate)||!valid(p.passportExpDate)||p.passportIssueDate>today||p.passportExpDate<=today||p.passportExpDate<=p.passportIssueDate)throw Error('Enter a real passport number, valid issue date and unexpired expiry date.');
}
function redact(value){if(Array.isArray(value))return value.map(redact);if(!value||typeof value!=='object')return value;return Object.fromEntries(Object.entries(value).filter(([k])=>!/^tboResponses$/i.test(k)).map(([k,v])=>[k,/email|phone|pan$|passport/i.test(k)&&v!=null?'[REDACTED]':redact(v)]));}
function detailError(d){
 const responses=get(d,'tboResponses','TboResponses')||[];
 const nested=responses.map(r=>get(r.body,'GetBookingDetailResult','getBookingDetailResult')).filter(Boolean);
 for(const result of [d,...nested]){
  const error=get(result,'error','Error'),code=get(error,'errorCode','ErrorCode'),status=get(result,'responseStatus','ResponseStatus');
  if((code!=null&&Number(code)!==0)||(status!=null&&Number(status)!==1))return errorText(error||result);
 }
 return null;
}
const api={detailError,supplierTrace,identifiers,plainEmail,get,errorText,changed,snapshot,ipv4,lookup,successful,unvouchered,generateVoucher,passport,redact};if(typeof module!=='undefined'&&module.exports)module.exports=api;else root.HotelBookingContract=api;
})(typeof window!=='undefined'?window:globalThis);
