// Run with node Tools/hai-do.mjs. Original UI Kit nine-slice artwork.
import {deflateSync,crc32} from 'node:zlib';
import {writeFileSync} from 'node:fs';
function u(n){let b=Buffer.alloc(4);b.writeUInt32BE(n);return b}
function chunk(k,data){let b=Buffer.concat([Buffer.from(k),data]);return Buffer.concat([u(data.length),b,u(crc32(b))])}
function save(name,w,h,pixel){
 let b=Buffer.alloc((4*w+1)*h),i=0;
 for(let y=0;y<h;y++){i++;for(let x=0;x<w;x++)for(let v of pixel(x,y)) b[i++]=Math.min(255,Math.max(0,Math.round(v)))}
 let head=Buffer.concat([u(w),u(h),Buffer.from([8,6,0,0,0])]);
 writeFileSync(new URL('../Assets/HaiTrinhKy/UI/'+name+'.png',import.meta.url),Buffer.concat([Buffer.from('89504e470d0a1a0a','hex'),chunk('IHDR',head),chunk('IDAT',deflateSync(b)),chunk('IEND',Buffer.alloc(0))]));
}
const {sin,cos,abs,min,max,hypot,PI,atan2,exp,floor}=Math;
function hash(x,y){let n=Math.imul(x,394693)+Math.imul(y,175493);n=Math.imul(n^n>>>15,0x45d9f3b);return ((n^n>>>16)>>>0)/4294967296-.5}
function lerp(a,b,k){return a+(b-a)*k}
function noise(x,y){let i=floor(x),j=floor(y),a=x-i,b=y-j;return lerp(lerp(hash(i,j),hash(i+1,j),a),lerp(hash(i,j+1),hash(i+1,j+1),a),b)}
const sat=t=>max(0,min(1,t));
function mix(c,b,k){return c.map((v,i)=>lerp(v,b[i],sat(k)))}
function rose(x,y){
 let a=atan2(x,-y),r=hypot(x,y),v=0;
 for(let [t,s] of [[44,1],[48,.65],[22,.75],[8,1.1]])v=max(v,sat(s+.4-abs(r-t)));
 if(r>38&&r<44)v=max(v,sat(1.4-abs(sin(a*24))*2));
 let k=Math.round(4*a/PI),b=a-k*PI/4;
 if(r<48&&abs(sin(4*a))*r<1.6)v=max(v,.55);
 if(r>8&&r*cos(b)/(k%2?34:56)+abs(r*sin(b))/10<1)v=b<0?1:.32;
 return v;
}
for(let [name,W,H,base,mode] of [
 ['HaiDo',640,480,[249,231,192],0],['Phieu',432,264,[255,245,216],1],
 ['VaiBuom',384,216,[24,60,68],2],['SonDo',304,100,[154,55,35],3],['Lenh',580,92,[253,232,189],4]]){
 const dark=mode===2||mode===3, small=H<110;
 const cuts=[[[.09,4,11],[.72,2,6],[.902,7,8]],[[.18,7,7],[.34,3,10],[.82,3,5]],[[.32,3,7],[.84,5,5]],[[.17,2,7],[.63,6,5]]];
 function edge(z,len,j){
 let t=z/len,off=j*177+mode*51;
 let d=noise(z/58,off)*4+noise(z/12,off)*2+noise(z/3,off)*1.7+hash(z,off);
 for(let [p,w,h] of cuts[j]){if(mode%2)p=1-p;let a=z-p*len;d+=max(0,1-abs(a)/(a>0?w:w*.54))*h;}
 return d*(dark?.34:small?.52:1);
 }
 const mx=small?5:9;
 save(name,W,H,(x,y)=>{
 let X=W-1-x,Y=H-1-y,s=min(x,X),t=min(y,Y);
 let d=min(y-edge(x,W,0),Y-edge(x,W,1),x-edge(y,H,2),X-edge(y,H,3),s+t-mx-(small?4:10)-noise(x/3,y/5)*4)-mx;
 if(d<0)return [44,25,14,110*sat(1+d/(mx+(y>H/2?2:-2)))];
 let v=hash(x,y)*7+noise(x/5,y/3)*4+noise(x/42,y/37)*8+noise(x/93,y/117)*9+noise(x/13,y)*2;
 let c=base.map((b,i)=>b+v*(dark?.68:1)+((.5-y/H)*(dark?14:6)));
 const ink=dark?[242,196,117]:[126,72,30];
 c=mix(c,dark?[9,16,19]:[158,86,32],.32*exp(-d/13)+.26*exp(-d/2));
 if(d<1.6)c=mix(c,[255,235,182],.66);
 if(mode===0||mode===1){
 let dx=X-(mode?31:78),dy=Y-(mode?35:76);
 if(!mode){
 c=mix(c,ink,.18*rose(dx*.68,dy*.68));
 if(min(abs(dx),abs(dy),abs(dx+dy)*.71,abs(dx-dy)*.71)<.8&&d>12)c=mix(c,ink,.075);
 }
 let r=hypot(x-49,y-41);
 if(r<54&&d>5)c=mix(c,ink,.085*sat(1-abs(r-40+3*noise(x/9,y/8))/4));
 if(d<38&&hash(x*3,y)>.48)c=mix(c,ink,.26);
 }
 if(mode===4)c=mix(c,[96,51,21],rose((x-52)*1.74,(y-H/2)*1.74)*.79);
 let l=min(s,t)-(small?10:mode===1?15:21);
 if(l>=0&&l<1&&d>2)c=mix(c,ink,dark?.82:.49);
 if(l===4&&!small&&min(s,t)>14&&max(s,t)<89)c=mix(c,ink,.43);
 if(mode===2&&max(s,t)<32&&abs(s+t-48)<4)c=mix(c,ink,.95);
 return [...c,255];
 });
}
// Plotting sheet: keep the central bearing rings clear for interactive markers.
save("LuoiDo",560,380,(x,y)=>{
 let z=hash(x,y)*6+noise(x/57,y/55)*9+noise(x/4,y/9)*4;
 let d=min(x,y,559-x,379-y), ink=[31,76,79];
 let c=[164+z,208+z,198+z];
 if(x%38===14||y%38===0)c=mix(c,ink,.15);
 if(d<6&&(min(x,559-x)===d?y:x)%10<5)c=mix(c,ink,.58);
 if(d===9)c=mix(c,ink,.6);
 let X=x-66,Y=y-68;
 c=mix(c,ink,.61*rose(X*1.25,Y*1.25));
 if(Y<0&&abs(X)<-Y*.18&&hypot(X,Y)<45)c=mix(c,[151,51,21],.72*rose(X*1.25,Y*1.25));
 for(let [i,j] of [[510,307],[459,343],[491,251],[43,277],[112,330]]){
 let a=abs(x-i),b=y-j;
 if(a<=12&&abs(b-1.9*cos(a*.52))<.8)c=mix(c,ink,.46);
 }
 return [...c,255];
});
