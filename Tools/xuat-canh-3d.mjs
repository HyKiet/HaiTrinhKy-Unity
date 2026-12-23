// Lấy hình khối 3D các cảnh của bản web (chỉ đọc) thành FBX cho Unity, kèm vị trí từng vật.
//   node Tools/xuat-canh-3d.mjs [SaBan LaBan TramBao DungBia DaoXanh ...]   (bỏ trống = tất cả)
// Mỗi cảnh: Temp/canh/<cảnh>.json -> Blender (Tools/dung-fbx.py) -> Art/Models/Web/<cảnh>.fbx + Data/Web/<cảnh>.vitri.json
import { execFile } from 'node:child_process'
import fs from 'node:fs'
import path from 'node:path'
import { createRequire } from 'node:module'
import { promisify } from 'node:util'
import { moWeb, REPO, sleep, WEB } from './trinh-duyet.mjs'

const BLENDER = process.env.BLENDER || 'C:/Program Files/Blender Foundation/Blender 5.3/blender.exe'
const ASSET = path.join(REPO, 'Assets/HaiTrinhKy'), TAM = path.join(REPO, 'Temp/canh')
const nd = JSON.parse(fs.readFileSync(path.join(ASSET, 'Data/Web/noi-dung.json'), 'utf8'))
const viec = nd.scenes.ALL_ACTIVITIES.map((a) => a.id)
const ct = JSON.stringify(nd.structures.STRUCTURES.map((s) => [s.id, s.x, s.z]))

// Mỗi cảnh: hoạt động cần mở, lệnh chuẩn bị, và luật chia vật. Luật chạy trong trang: S = gốc cảnh, K(đường/dẫn) = vật con,
// them(tên, [vật], {bo:[vật bỏ], goc:vật làm tâm})
const CANH = {
  SaBan: { vao: 'outro.timeline', luat: `
    them('Phong',[K('4')],{}); them('Khung',[K('5')],{}); const b=K('6');
    them('ThanBien',[b.children[1]],{}); them('DatDao',[b.children[2]],{});
    const used=new Set(); const gs=b.children.slice(3).filter(o=>o.type==='Group'&&tri(o)>0);
    for(const [id,x,z] of ${ct}){const g=gs.find(o=>!used.has(o)&&Math.hypot(o.position.x-x,o.position.z-z)<.004); if(!g){thieu.push(id);continue} used.add(g);
      let canh=null; g.traverse(o=>{if(!canh&&o.type==='Group'&&Math.abs(o.position.y-.09)<.002&&Math.abs(o.position.z-.004)<.002)canh=o});
      them('CT_'+id,[g],{goc:g,bo:canh?[canh]:[]}); if(canh)them('CT_'+id+'__canh',[canh],{goc:canh})}
    const sea=b.children[0].material.uniforms; tho('T_SaBanBien',sea.uField.value); anh('T_GiayDo',sea.uPaper.value)` },
  LaBan: { vao: 'intro.compass', luat: `
    const c=S.children.filter(o=>o.type==='Group').at(-1), k=c.children, i0=k.findIndex(o=>o.type==='Group'), kim=k.findIndex((o,i)=>i>i0&&o.type==='Group');
    them('NapTrai',[K('7')],{goc:K('7')}); them('NapPhai',[K('8')],{goc:K('8')});
    them('LaBan',[c],{goc:c,bo:[k[0],k[1],...k.slice(i0).filter(o=>o.type==='Group')]}); them('LaBan_Vanh',[k[i0]],{goc:k[i0]}); them('LaBan_Kim',[k[kim]],{goc:k[kim]}); them('LaBan_Trien',[k[0]],{goc:c});
    for(let i=0;i<3;i++){them('LaBan_Rang'+i,[k[kim+1+i]],{goc:k[kim+1+i]});them('LaBan_Khe'+i,[k[kim+4+i]],{goc:k[kim+4+i]});them('LaBan_Manh'+i,[k[kim+7+i]],{goc:k[kim+7+i]})}` },
  TramBao: { vao: 'ch2.storm', luat: `
    const n=S.children, t=n.findIndex(o=>o.type==='Group'&&o.children[0]?.name==='DiaHinh'); them('Dat',[n[t]],{}); them('Cay',n.filter(o=>o.isInstancedMesh&&n.indexOf(o)>t),{});
    const g=n.find(o=>o.type==='Group'&&o.position.x===-2&&o.position.z===-10), p=s=>s.split('/').reduce((o,i)=>o.children[i],g);
    const mai=[];g.traverse(o=>{if(o.name.startsWith('roof_'))mai.push(o)}); const den=[p('0/26/6'),p('0/26/7'),p('0/27/3')];
    them('Tram',[p('0')],{goc:g,bo:[...mai,...den,p('0/25/1'),p('0/25/2')]}); mai.forEach(o=>{o.visible=true;o.position.y-=6;o.traverse(m=>{if(m.material){m.material.opacity=1;m.material.transparent=false;m.material.depthWrite=true}})});S.updateMatrixWorld(true);them('Mai',mai,{goc:g}); them('DenTram',den,{goc:g}); them('BanhDa',[p('0/25/1')],{goc:p('0/25/1')}); them('TayQuay',[p('0/25/2')],{goc:p('0/25/2')});
    them('CotSong',[p('1')],{goc:g,bo:[p('1/4')]}); them('KhiTuong',[p('2')],{goc:g,bo:[p('2/1')]}); them('ChenGio',[p('2/1')],{goc:p('2/1')});
    const h=n[n.indexOf(g)+1]; them('HaiDang',[h],{goc:h,bo:[h.children[6]]}); const s=n[n.indexOf(g)+3]; them('TauHoi',[s.children[0]],{goc:s})` },
  DungBia: { vao: 'ch3.stele1956', luat: `
    const n=S.children, t=n.findIndex(o=>o.type==='Group'&&o.children[0]?.name==='DiaHinh'); them('Dat',[n[t]],{}); them('Cay',n.filter(o=>o.isInstancedMesh&&n.indexOf(o)>t),{});
    const i=n.findIndex(o=>o.type==='Group'&&o.position.x===-45); them('Tau',[n[i]],{goc:n[i]}); them('Be',[n[i+1]],{goc:n[i+1],bo:[n[i+1].children[0].children[3]]}); them('ThungGo',[n[i+2],n[i+3]],{goc:n[i+2]});
    them('Bia',[n[i+4].children[0]],{goc:n[i+4]}); them('Dau',[n[i+5].children[0]],{goc:n[i+5]}); anh('T_VetSon',n[i+1].children[0].children[3].material.map)` },
  DaoXanh: { vao: 'ch4.greenIsland', chuan: `__htk.ch4.setState(s=>({island:{...s.island,placed:['vuon-rau','tuabin','tuabin-2','bang-vuong-1','bang-vuong-2','bang-vuong-3']}}))`, luat: `
    const n=S.children, t=n.findIndex(o=>o.type==='Group'&&o.children[0]?.name==='DiaHinh'); them('Dat',[n[t]],{}); them('Cay',n.filter(o=>o.isInstancedMesh&&n.indexOf(o)>t),{});
    const o=n.filter(o=>o.type==='Group'&&n.indexOf(o)>t&&tri(o)>0); o.forEach((g,i)=>{ let canh=null; g.traverse(c=>{if(!canh&&c!==g&&c.type==='Group'&&Math.abs(c.position.y-11.15)<.01)canh=c});
      const ten='DX_'+g.position.x.toFixed(0)+'_'+g.position.z.toFixed(0); if(parts.some(p=>p.ten===ten))return; them(ten,[g],{goc:g,bo:canh?[canh]:[]}); if(canh)them(ten+'__canh',[canh],{goc:canh}) })` },
}

// Trời và nét sóng của đường biển 1A là tranh vẽ bằng code: chạy đúng đoạn code đó trong trang rồi chụp lại
CANH.TroiBien = { vao: 'intro.sandtable', luat: `
    const src=await (await fetch('/src/scenes3d/ch1/PassageSea.tsx')).text(), cat=(a,b)=>src.slice(src.indexOf(a),src.indexOf(b));
    const f=new Function('T',cat('function brush()','const vertexShader')+cat('const skies','export function PassageSea').replace(/_s\\d*\\(.*/g,'')+';return{brush,sky}')({CanvasTexture:function(c){this.image=c},SRGBColorSpace:'',RepeatWrapping:0});
    anh('T_NetSong',f.brush()); for(let i=0;i<3;i++)anh('T_TroiBien'+i,f.sky(i))` }

const TRANG = `(async()=>{
 const V=__scenes[0].position.constructor, M4=__scenes[0].matrix.constructor, Q=__scenes[0].quaternion.constructor;
 const tri=o=>{let n=0;o.traverse(m=>{if(m.isMesh&&m.geometry&&m.visible){const g=m.geometry;n+=(g.index?g.index.count:g.attributes.position.count)/3*(m.isInstancedMesh?m.count:1)}});return n};
 const S=__scenes.map(s=>[tri(s),s]).sort((a,b)=>b[0]-a[0])[0][1]; S.updateMatrixWorld(true);
 const K=s=>s.split('/').reduce((o,i)=>o.children[+i],S);
 const parts=[],images={},thieu=[]; const b64=a=>{const u=new Uint8Array(new Float32Array(a).buffer);let s='';for(let i=0;i<u.length;i+=32768)s+=String.fromCharCode.apply(null,u.subarray(i,i+32768));return btoa(s)};
 const toS=x=>{x=Math.min(1,Math.max(0,x));return x<=.0031308?x*12.92:1.055*Math.pow(x,1/2.4)-.055}, toL=x=>x<=.04045?x/12.92:Math.pow((x+.055)/1.055,2.4);
 const px=new Map(); const diem=t=>{if(px.has(t))return px.get(t);const im=t.image,w=im.width||im.videoWidth,h=im.height;let d;if(im.data)d=im.data;else{const c=document.createElement('canvas');c.width=w;c.height=h;const g=c.getContext('2d',{willReadFrequently:true});g.drawImage(im,0,0);d=g.getImageData(0,0,w,h).data}const r={w,h,d};px.set(t,r);return r};
 const anh=(ten,t)=>{if(images[ten])return ten;const im=t.image;if(im.data)return tho(ten,t);const c=document.createElement('canvas');c.width=im.width;c.height=im.height;c.getContext('2d').drawImage(im,0,0);images[ten]={png:c.toDataURL('image/png').split(',')[1]};return ten};
 const tho=(ten,t)=>{const d=new Uint8Array(t.image.data.buffer||t.image.data);let s='';for(let i=0;i<d.length;i+=32768)s+=String.fromCharCode.apply(null,d.subarray(i,i+32768));images[ten]={raw:btoa(s),w:t.image.width,h:t.image.height};return ten};
 let nTex=0; const texTen=new Map();
 const them=(ten,objs,{bo=[],goc=null})=>{
  const inv=new M4(), pos=new V(), quat=new Q(), sc=new V(); if(goc){goc.matrixWorld.decompose(pos,quat,sc);inv.compose(pos,quat,new V(1,1,1)).invert()}
  const slots={}; const skip=new Set(bo);
  const mot=(m)=>{ const mat=Array.isArray(m.material)?m.material[0]:m.material, g0=m.geometry; if(!g0?.attributes?.position)return;
   const muc=!!m.userData.__htkOutline; if(mat.type==='ShaderMaterial'&&!muc)return; if(!muc&&mat.transparent&&(mat.opacity<.6||mat.depthWrite===false))return; if(m.isPoints||m.isLine)return;
   if(muc&&m.isInstancedMesh)return; // cây cỏ nhiều: không viền
   const count=g0.index?g0.index.count:g0.attributes.position.count, P=g0.attributes.position, N=muc?(g0.attributes.creaseNormal||g0.attributes.normal):g0.attributes.normal, C=mat.vertexColors?g0.attributes.color:null, U=g0.attributes.uv;
   const lon=mat.map&&count/3<=200; let slot=muc?'MUC':mat.type==='MeshBasicMaterial'?'SANG':'VC';
   if(lon){ if(!texTen.has(mat.map)){texTen.set(mat.map,anh('T_Web'+TEN+(nTex++),mat.map))} slot=(mat.type==='MeshBasicMaterial'?'S:':'L:')+texTen.get(mat.map) }
   const o=slots[slot]??={p:[],n:[],c:[],u:[]}; if(mat.map)mat.map.updateMatrix(); const tm=mat.map?.matrix?.elements;
   const v=new V(),v1=new V(),v2=new V(),n=new V(),im=new M4(),W=new M4(); const T=mat.map&&!lon?diem(mat.map):null;
   for(let k=0;k<(m.isInstancedMesh?m.count:1);k++){ W.copy(m.matrixWorld); if(m.isInstancedMesh){m.getMatrixAt(k,im);W.multiply(im)} W.premultiply(inv); const det=W.determinant(); if(Math.abs(det)<1e-12)continue; const flip=det<0; const NW=W.clone().invert().transpose();
    const ic=m.isInstancedMesh&&m.instanceColor?m.instanceColor.array.slice(k*3,k*3+3):[1,1,1];
    for(let i=0;i<count;i+=3){ const ids=[0,flip?2:1,flip?1:2].map(j=>g0.index?g0.index.getX(i+j):i+j); let fn=null;
     if(!muc&&(mat.flatShading||!N)){v.fromBufferAttribute(P,ids[0]).applyMatrix4(W);v1.fromBufferAttribute(P,ids[1]).applyMatrix4(W).sub(v);v2.fromBufferAttribute(P,ids[2]).applyMatrix4(W).sub(v);fn=v1.cross(v2).normalize().clone()}
     for(const q of ids){ v.fromBufferAttribute(P,q).applyMatrix4(W);o.p.push(v.x,v.y,v.z); if(fn)n.copy(fn);else n.fromBufferAttribute(N,q).transformDirection(NW);o.n.push(n.x,n.y,n.z);
      let r=1,g=1,b=1; if(muc)r=g=b=0; else{ const mc=mat.color||{r:1,g:1,b:1}; r=mc.r*ic[0];g=mc.g*ic[1];b=mc.b*ic[2]; if(C){r*=C.getX(q);g*=C.getY(q);b*=C.getZ(q)} }
      let uu=0,vv=0; if(U&&mat.map){const a=U.getX(q),e=U.getY(q);uu=tm[0]*a+tm[3]*e+tm[6];vv=tm[1]*a+tm[4]*e+tm[7]}
      if(T){const fx=((uu%1)+1)%1,fy=((vv%1)+1)%1;const x=Math.min(T.w-1,Math.floor(fx*T.w)),y=Math.min(T.h-1,Math.floor((mat.map.flipY?1-fy:fy)*T.h)),z=(y*T.w+x)*4;r*=toL(T.d[z]/255);g*=toL(T.d[z+1]/255);b*=toL(T.d[z+2]/255)}
      o.c.push(toS(r),toS(g),toS(b)); o.u.push(uu,mat.map&&!mat.map.flipY?1-vv:vv) } } } };
  const di=o=>{if(skip.has(o)||!o.visible||o.type.includes('Light'))return;if(o.isMesh)mot(o);o.children.forEach(di)}; objs.filter(Boolean).forEach(di);
  const s={};let t=0;for(const[k,x]of Object.entries(slots)){t+=x.p.length/9;s[k]={p:b64(x.p),n:b64(x.n),c:b64(x.c),u:b64(x.u)}} if(t)parts.push({ten,pos:pos.toArray(),quat:quat.toArray(),tri:Math.round(t),slots:s});else thieu.push(ten) };
 LUAT
 return JSON.stringify({parts,images,thieu})})()`

async function xuat(ten, c, sharp) {
  const w = await moWeb()
  let r
  try {
    await w.vao(c.vao, viec.slice(0, viec.indexOf(c.vao)), 5000)
    if (c.chuan) { await w.evalJs(c.chuan); await sleep(2500) }
    r = JSON.parse(await w.evalJs(TRANG.replace('TEN+', `'${ten}'+`).replace('LUAT', () => c.luat)))
  } finally { await w.dong() }
  fs.mkdirSync(TAM, { recursive: true })
  for (const [k, v] of Object.entries(r.images)) {
    const f = path.join(ASSET, 'Art/Textures', k + '.png')
    if (v.png) fs.writeFileSync(f, Buffer.from(v.png, 'base64'))
    else await sharp(Buffer.from(v.raw, 'base64'), { raw: { width: v.w, height: v.h, channels: 4 } }).png().toFile(f)
  }
  if (r.parts.length) ghi(ten, r.parts)
  console.log(`${ten}: ${r.parts.length} vật, ${r.parts.reduce((n, p) => n + p.tri, 0)} tam giác, ảnh ${Object.keys(r.images)}${r.thieu.length ? ', THIẾU ' + r.thieu : ''}`)
  if (r.parts.length) await blender(ten)
}
function ghi(ten, parts) {
  fs.mkdirSync(TAM, { recursive: true })
  fs.writeFileSync(path.join(TAM, ten + '.json'), JSON.stringify(parts))
  const so = (a) => a.map((x) => +x.toFixed(5))
  fs.writeFileSync(path.join(ASSET, `Data/Web/${ten}.vitri.json`), JSON.stringify({ parts: parts.map((p) => ({ ten: p.ten, pos: so(p.pos), quat: so(p.quat), tri: p.tri })) }, null, 0).replaceAll('{"ten"', '\n{"ten"') + '\n')
}
async function blender(ten) {
  fs.mkdirSync(path.join(ASSET, 'Art/Models/Web'), { recursive: true })
  const { stdout } = await promisify(execFile)(BLENDER, ['-b', '--factory-startup', '--python-exit-code', '1', '-P', path.join(REPO, 'Tools/dung-fbx.py'), '--', path.join(TAM, ten + '.json'), path.join(ASSET, `Art/Models/Web/${ten}.fbx`), path.join(REPO, `ArtSource/Web/${ten}.blend`)], { maxBuffer: 1e8 })
  console.log(stdout.split('\n').filter((l) => l.startsWith('[fbx]')).join('\n'))
}
/** Đường biển 1A: khối màu phẳng có sẵn trong haiTrinh.json */
async function haiTrinh() {
  const d = JSON.parse(fs.readFileSync(path.join(WEB, 'src/scenes3d/ch1/haiTrinh.json'), 'utf8')), parts = []
  for (const [ten, v] of Object.entries(d)) {
    const p = [], n = [], c = [], u = []
    for (let i = 0; i + 2 < v.length; i += 3) {
      const [a, b, e] = [v[i], v[i + 1], v[i + 2]], x = [0, 1, 2].map((k) => b[k] - a[k]), y = [0, 1, 2].map((k) => e[k] - a[k])
      const m = [x[1] * y[2] - x[2] * y[1], x[2] * y[0] - x[0] * y[2], x[0] * y[1] - x[1] * y[0]], l = Math.hypot(...m) || 1
      for (const q of [a, b, e]) { p.push(q[0], q[1], q[2]); n.push(...m.map((k) => k / l)); const h = parseInt(q[3].replace('#', ''), 16); c.push((h >> 16) / 255, ((h >> 8) & 255) / 255, (h & 255) / 255); u.push(0, 0) }
    }
    const b64 = (a) => Buffer.from(new Float32Array(a).buffer).toString('base64')
    parts.push({ ten, pos: [0, 0, 0], quat: [0, 0, 0, 1], tri: p.length / 9, slots: { VC: { p: b64(p), n: b64(n), c: b64(c), u: b64(u) } } })
  }
  ghi('HaiTrinh', parts); console.log('HaiTrinh:', parts.map((p) => p.ten + ' ' + p.tri).join(', ')); await blender('HaiTrinh')
}

const chon = process.argv.slice(2), lay = Object.keys(CANH).filter((t) => !chon.length || chon.includes(t))
const sharp = createRequire(path.join(WEB, 'package.json'))('sharp')
let loi = 0
const lam = async (t) => { try { await xuat(t, CANH[t], sharp) } catch (e) { loi = 1; console.log(`${t}: LỖI ${e.message}`) } }
if (!chon.length || chon.includes('HaiTrinh')) await haiTrinh()
for (let i = 0; i < lay.length; i += 2) await Promise.all(lay.slice(i, i + 2).map(lam))
process.exit(loi)
