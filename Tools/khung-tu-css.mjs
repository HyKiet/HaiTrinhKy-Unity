// Chụp các mảnh giấy, khung và nhãn mà bản web vẽ bằng CSS (clip-path, box-shadow) ra PNG cho UI Toolkit.
// Chạy: node Tools/khung-tu-css.mjs. Kết quả ở Assets/HaiTrinhKy/UI/Web/khung, tỉ lệ gấp đôi điểm ảnh của giao diện 1920 × 1080.
import fs from 'node:fs'
import path from 'node:path'
import { moWeb, REPO, sleep, WEB } from './trinh-duyet.mjs'

const css = fs.readFileSync(path.join(WEB, 'src/ui/kit/archive.css'), 'utf8')
const bien = css.slice(css.indexOf('[data-art] {'), css.indexOf("[data-art='ch1']")).replace('[data-art]', ':root')
const manh = {
  giay: [640, 400, 'background:var(--giay);background-color:#faf1df;border-radius:3px;box-shadow:inset 0 0 0 1px #562e17,inset 0 0 0 6px #f7dfbb,inset 0 0 0 7px #923122bf,inset 0 0 30px #8d52283b'],
  'giay-tron': [300, 190, 'background:var(--giay);background-color:#faf1df;border-radius:3px;box-shadow:inset 0 0 0 1px #793b228c,inset 0 0 22px #a3592133'],
  viec: [820, 76, 'background:var(--giay);background-color:#faf1df;clip-path:var(--rag);outline:1.5px solid #a35336;outline-offset:-6px;box-shadow:inset 0 0 20px #85400955'],
  son: [240, 44, 'background:var(--son);clip-path:var(--rag);outline:1px solid #ebb777aa;outline-offset:-4px'],
  ten: [240, 40, 'background:var(--son);clip-path:var(--rag)'],
  so: [250, 66, "background:linear-gradient(110deg,#411c17ef,#231513f2),url('/ui/vat-lieu/vai.webp');clip-path:var(--rag);outline:1px solid #ce9f6e;outline-offset:-5px"],
  'nhan-dao': [130, 32, 'background:linear-gradient(105deg,#ffe5ad,#fff4d5 50%,#efd39c);border:1px solid #67401e;border-radius:3px;box-sizing:border-box;box-shadow:inset 0 0 0 1px #fff3c6'],
  'nhan-quan-dao': [250, 42, 'background:linear-gradient(115deg,#0e454b,#082329 72%,#164447);border:1px solid #ffdf97;border-radius:5px;box-sizing:border-box;box-shadow:inset 0 0 0 2px #082a30,inset 0 0 0 3px #cba667aa'],
  'bang-lai': [250, 60, 'background:linear-gradient(135deg,#183941ee,#0b222eee);border:1px solid #e6bc77;border-radius:5px;box-sizing:border-box'],
}
const w = await moWeb()
try {
  await w.send('Page.navigate', { url: w.base + '/ui/khung/bang.webp' })
  await sleep(1200)
  const x = 10
  let y = 10
  const cho = {}
  let html = ''
  for (const [ten, [r, c, s]] of Object.entries(manh)) {
    cho[ten] = { x, y, width: r, height: c, scale: 2.434 }
    html += `<div style="position:absolute;left:${x}px;top:${y}px;width:${r}px;height:${c}px;${s}"></div>`
    y += c + 20
  }
  await w.evalJs(`document.documentElement.innerHTML=${JSON.stringify(`<head><style>${bien}body{background:none;margin:0}</style></head><body>${html}</body>`)}`)
  await w.send('Emulation.setDefaultBackgroundColorOverride', { color: { r: 0, g: 0, b: 0, a: 0 } })
  await sleep(1500)
  for (const [ten, clip] of Object.entries(cho)) {
    const r = await w.send('Page.captureScreenshot', { format: 'png', clip, captureBeyondViewport: true })
    fs.writeFileSync(path.join(REPO, `Assets/HaiTrinhKy/UI/Web/khung/${ten}.png`), Buffer.from(r.result.data, 'base64'))
  }
  console.log('Đã chụp', Object.keys(manh).length, 'mảnh')
} finally { await w.dong() }
process.exit(0)
