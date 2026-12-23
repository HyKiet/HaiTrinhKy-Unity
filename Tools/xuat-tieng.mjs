// Dựng các tiếng động và nền âm mà bản web tự tổng hợp (systems/sfx.ts, systems/ambience.ts) thành file WAV cho Unity.
//   node Tools/xuat-tieng.mjs          Chỉ đọc ../hai-trinh-ky. File đã có trong Audio/Sfx thì giữ nguyên.
import { readFileSync, writeFileSync, existsSync } from 'node:fs'
import { stripTypeScriptTypes } from 'node:module'
import { resolve, dirname } from 'node:path'
import { fileURLToPath } from 'node:url'
const goc = resolve(dirname(fileURLToPath(import.meta.url)), '..'), web = resolve(goc, '../hai-trinh-ky/src/systems'), ra = resolve(goc, 'Assets/HaiTrinhKy/Audio/Sfx')
function nap(file, ham) {
  const ts = readFileSync(resolve(web, file), 'utf8').replace(/^import .*$/gm, '').replace(/^export /gm, '')
  const js = stripTypeScriptTypes(ts).replace('return URL.createObjectURL(new Blob([buf], { type: \'audio/wav\' }))', 'return Buffer.from(buf)')
  return new Function('Buffer', `${js.split(ham.cat)[0]}\nreturn { RECIPES, tao: ${ham.ten} }`)(Buffer)
}
let n = 0
for (const [file, ham, ten] of [['sfx.ts', { ten: 'synthWav', cat: 'const bank' }, x => x], ['ambience.ts', { ten: 'synthLoop', cat: 'let current' }, x => `nen_${x}`]]) {
  const { RECIPES, tao } = nap(file, ham)
  for (const id of Object.keys(RECIPES)) { const p = resolve(ra, `${ten(id)}.wav`); if (existsSync(p)) continue; writeFileSync(p, tao(id)); n++; console.log('  ', ten(id)) }
}
console.log(`[tiếng] ${n} file mới`)
