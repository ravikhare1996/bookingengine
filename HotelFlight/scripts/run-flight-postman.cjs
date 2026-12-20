const fs=require('node:fs');
const path=require('node:path');
const newman=require(path.resolve(process.argv[2]));
const input=JSON.parse(fs.readFileSync(0,'utf8').replace(/^\uFEFF/,''));
const root=path.resolve(__dirname,'..');
const collectionFile=input.collectionFile||'Flight-Test-Lifecycle.postman_collection.json';
const reportFile=input.reportFile||'Postman-Flight-Test-Run.redacted.json';
if(path.basename(collectionFile)!==collectionFile||path.basename(reportFile)!==reportFile)throw new Error('Collection/report must be filenames inside output.');
const sensitive=new Set(['authorization','token','tokenid','password','apibearertoken','firstname','lastname','middlename','dateofbirth','email','contactno','phone','pan','passportno','passportnumber','passportexpiry','passportissuedate','addressline1','addressline2','gstnumber','gstcompanyemail','gstcompanycontactnumber','gstcompanyaddress','gstcompanyname']);
function redact(value){if(Array.isArray(value))return value.map(redact);if(value&&typeof value==='object')return Object.fromEntries(Object.entries(value).map(([k,v])=>[k,sensitive.has(k.toLowerCase())?'[REDACTED]':redact(v)]));return value;}
function parse(text){try{return JSON.parse(text);}catch{return '[Non-JSON payload omitted]';}}
const executions=[];
newman.run({collection:path.join(root,'output',collectionFile),environment:{name:'Private local Test run',values:Object.entries(input).map(([key,value])=>({key,value:String(value),enabled:true}))},reporters:[],timeoutRequest:270000,timeoutScript:10000},(err,summary)=>{
 if(err){console.error(err.message);process.exitCode=1;return;}
 const report={runner:'Newman '+require(path.resolve(process.argv[2],'package.json')).version,collection:summary.collection.name||collectionFile,executions,stats:summary.run.stats,failures:summary.run.failures.map(f=>({at:f.at,request:f.source&&f.source.name,message:f.error&&f.error.message}))};
 const output=path.join(root,'output',reportFile);
 fs.writeFileSync(output,JSON.stringify(report,null,2));
 console.log(JSON.stringify({requests:executions.length,failedAssertions:report.failures.length,report:'output/'+reportFile}));
 if(report.failures.length)process.exitCode=1;
}).on('request',(err,args)=>{
 const request=args.request;
 const response=args.response;
 const row={name:args.item.name,request:{method:request.method,url:request.url.toString(),headers:request.headers.toJSON().map(h=>({key:h.key,value:/authorization|cookie/i.test(h.key)?'[REDACTED]':h.value})),body:request.body&&request.body.raw?redact(parse(request.body.raw)):null},response:response?{code:response.code,status:response.status,body:redact(parse(response.stream.toString()))}:null,error:err?err.message:null};
 executions.push(row);console.log(row.name+': HTTP '+(response?response.code:'transport error'));
});
