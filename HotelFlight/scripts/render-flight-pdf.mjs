import fs from 'node:fs';
import path from 'node:path';
import { createCanvas, DOMMatrix, ImageData, Path2D } from '../.tmp/pdf-tools/node_modules/@napi-rs/canvas/index.js';
Object.assign(globalThis, {DOMMatrix,ImageData,Path2D});
const pdfjs=await import('../.tmp/pdf-tools/node_modules/pdfjs-dist/legacy/build/pdf.mjs');
const [input,output]=process.argv.slice(2);
if(!input||!output)throw new Error('Usage: node scripts/render-flight-pdf.mjs input.pdf output-prefix');
fs.mkdirSync(path.dirname(output),{recursive:true});
const doc=await pdfjs.getDocument({data:new Uint8Array(fs.readFileSync(input)),useSystemFonts:true,disableFontFace:true}).promise;
let text=[];
for(let p=1;p<=doc.numPages;p++){
 const page=await doc.getPage(p),viewport=page.getViewport({scale:1.5});
 const canvas=createCanvas(Math.ceil(viewport.width),Math.ceil(viewport.height));
 await page.render({canvasContext:canvas.getContext('2d'),viewport,canvasFactory:{create:(w,h)=>{const c=createCanvas(w,h);return {canvas:c,context:c.getContext('2d')};},reset:(s,w,h)=>{s.canvas.width=w;s.canvas.height=h;},destroy:s=>{s.canvas.width=0;s.canvas.height=0;s.canvas=null;s.context=null;}}}).promise;
 fs.writeFileSync(output+'-'+p+'.png',canvas.toBuffer('image/png'));
 text.push({page:p,text:(await page.getTextContent()).items.map(i=>i.str).join(' ')});
}
fs.writeFileSync(output+'-text.json',JSON.stringify(text,null,2));
console.log(JSON.stringify({pages:doc.numPages,prefix:output}));
