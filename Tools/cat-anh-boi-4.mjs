// Ảnh giao diện có cạnh không chia hết cho 4 thì Unity không nén được, một tấm nặng gấp 4 đến 8 lần. File này cắt 1–3 điểm ảnh ở mép phải và mép dưới cho chia hết.
// Chạy sau khi thêm ảnh vào UI/Web: node Tools/cat-anh-boi-4.mjs   (xuat-noi-dung.mjs đã tự làm việc này)
import fs from 'node:fs'
import path from 'node:path'
import { createRequire } from 'node:module'
import { fileURLToPath, pathToFileURL } from 'node:url'
const REPO = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..')
const sharp = createRequire(path.resolve(REPO, '../hai-trinh-ky/package.json'))('sharp')

/** Đọc ảnh, cắt cho hai cạnh chia hết cho 4, trả về PNG */
export async function catBoi4(file) {
  const { width: w, height: h } = await sharp(file).metadata()
  const s = sharp(fs.readFileSync(file)); if (w % 4 || h % 4) s.extract({ left: 0, top: 0, width: w - (w % 4), height: h - (h % 4) })
  return { buf: await s.png({ compressionLevel: 9 }).toBuffer(), doi: !!(w % 4 || h % 4) }
}
if (import.meta.url === pathToFileURL(process.argv[1]).href) {
  const goc = path.join(REPO, 'Assets/HaiTrinhKy/UI/Web'); let n = 0
  for (const e of fs.readdirSync(goc, { recursive: true })) { const f = path.join(goc, String(e)); if (!f.endsWith('.png')) continue; const { buf, doi } = await catBoi4(f); if (doi) { fs.writeFileSync(f, buf); n++ } }
  console.log(`Đã cắt ${n} ảnh.`)
}
