// Lấy chữ, số liệu, ảnh và giọng đọc từ bản web (chỉ đọc) sang project Unity. Không gõ lại chữ nào bằng tay.
//   node Tools/xuat-noi-dung.mjs [thư mục bản web, mặc định ../hai-trinh-ky]
import fs from 'node:fs'
import path from 'node:path'
import { execFileSync } from 'node:child_process'
import { createRequire } from 'node:module'
import { fileURLToPath, pathToFileURL } from 'node:url'
import { catBoi4 } from './cat-anh-boi-4.mjs'

const REPO = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..')
const WEB = path.resolve(process.argv[2] || path.join(REPO, '../hai-trinh-ky'))
const OUT = path.join(REPO, 'Assets/HaiTrinhKy')
const need = createRequire(path.join(WEB, 'package.json'))
const { createServer } = await import(pathToFileURL(path.join(WEB, 'node_modules/vite/dist/node/index.js')))
const sharp = need('sharp')

const vite = await createServer({ root: WEB, server: { middlewareMode: true, hmr: false, watch: null }, appType: 'custom', logLevel: 'error', optimizeDeps: { noDiscovery: true }, cacheDir: path.join(REPO, 'Temp/vite') })
const load = (p) => vite.ssrLoadModule('/src/' + p)
const out = {}
const plain = (v) => JSON.parse(JSON.stringify(v, (k, x) => (typeof x === 'function' || k === 'el' ? undefined : x === Infinity ? 1e9 : x instanceof Map || x instanceof Set ? [...x] : x)))
for (const f of fs.readdirSync(path.join(WEB, 'src/content')).filter((f) => f.endsWith('.ts') && !f.includes('.test.'))) {
  const m = await load('content/' + f)
  const o = {}
  for (const [k, v] of Object.entries(m)) if (typeof v !== 'function') o[k] = plain(v)
  if (f === 'voices.ts') delete o.VOICES // mã giọng ElevenLabs: chỉ công cụ thu âm của bản web cần
  out[f.replace('.ts', '')] = o
}
const st = await load('scenes3d/diorama/structures.tsx')
out.structures = plain({ STRUCTURES: st.STRUCTURES, BUILD_GROUPS: st.BUILD_GROUPS })
await vite.close()

fs.mkdirSync(path.join(OUT, 'Data/Web'), { recursive: true })
fs.writeFileSync(path.join(OUT, 'Data/Web/noi-dung.json'), JSON.stringify(out, null, 1) + '\n')

// Ảnh giao diện: Unity không đọc webp
let n = 0
for (const e of fs.readdirSync(path.join(WEB, 'public/ui'), { recursive: true })) {
  const f = String(e).replaceAll('\\', '/')
  if (!f.endsWith('.webp') || /-(b|c)-\w+\.webp$/.test(f)) continue // bộ mặt b, c của bản web: Unity chỉ có một Thực tập sinh
  const to = path.join(OUT, 'UI/Web', f.replace('.webp', '.png'))
  fs.mkdirSync(path.dirname(to), { recursive: true })
  fs.writeFileSync(to, (await catBoi4(path.join(WEB, 'public/ui', f))).buf)
  n++
}
// Giọng đọc: tên file là khóa của câu thoại (Scripts/Khung/NoiDung.cs KhoaGiong), đọc nhanh 1,2 lần như bản web
const BLENDER = process.env.BLENDER ?? 'C:/Program Files/Blender Foundation/Blender 5.3/blender.exe'
const giong = execFileSync(BLENDER, ['-b', '--factory-startup', '-P', path.join(path.dirname(fileURLToPath(import.meta.url)), 'giong-nhanh.py'), '--', path.join(WEB, 'public/audio/voice'), path.join(OUT, 'Audio/Voice/Web')], { encoding: 'utf8' })
const a = giong.match(/\[giọng\] (\d+)/)?.[1] ?? 'HỎNG'
console.log(`Nội dung: ${Object.keys(out).length} nhóm. Ảnh: ${n}. Giọng: ${a}.`)
process.exit(0)
