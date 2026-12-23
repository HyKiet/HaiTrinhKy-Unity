// Mở bản web (chỉ đọc) trong Chrome không cửa sổ và điều khiển nó. Dùng chung cho các công cụ xuất cảnh.
import { spawn } from 'node:child_process'
import fs from 'node:fs'
import os from 'node:os'
import path from 'node:path'
import { fileURLToPath, pathToFileURL } from 'node:url'

export const REPO = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..')
export const WEB = path.resolve(process.env.WEB || path.join(REPO, '../hai-trinh-ky'))
const CHROME = process.env.CHROME || 'C:/Program Files/Google/Chrome/Application/chrome.exe'
export const sleep = (ms) => new Promise((r) => setTimeout(r, ms))

export async function moWeb() {
  const { createServer } = await import(pathToFileURL(path.join(WEB, 'node_modules/vite/dist/node/index.js')))
  const vite = await createServer({ root: WEB, logLevel: 'error', cacheDir: path.join(REPO, 'Temp/vite-web'), server: { port: 5391, host: '127.0.0.1', strictPort: false, watch: null, fs: { allow: [WEB, REPO] } } })
  await vite.listen()
  const base = `http://127.0.0.1:${vite.httpServer.address().port}`
  const profile = fs.mkdtempSync(path.join(os.tmpdir(), 'htk-xuat-'))
  const port = 9300 + Math.floor(Math.random() * 600)
  const chrome = spawn(CHROME, ['--headless=new', '--autoplay-policy=no-user-gesture-required', '--mute-audio', `--user-data-dir=${profile}`, '--window-size=1600,900', `--remote-debugging-port=${port}`, 'about:blank'])
  let page
  for (let i = 0; i < 40 && !page; i++) {
    await sleep(400)
    try { page = (await (await fetch(`http://127.0.0.1:${port}/json`)).json()).find((t) => t.type === 'page') } catch {}
  }
  const ws = new WebSocket(page.webSocketDebuggerUrl)
  await new Promise((r) => ws.addEventListener('open', r))
  let id = 0
  const pending = new Map()
  ws.addEventListener('message', (e) => { const m = JSON.parse(e.data); if (pending.has(m.id)) { pending.get(m.id)(m); pending.delete(m.id) } })
  const send = (method, params = {}) => new Promise((r) => { pending.set(++id, r); ws.send(JSON.stringify({ id, method, params })) })
  const evalJs = async (expression) => {
    const r = (await send('Runtime.evaluate', { expression, awaitPromise: true, returnByValue: true })).result
    if (r?.exceptionDetails) throw new Error(r.exceptionDetails.exception?.description || r.exceptionDetails.text)
    return r?.result?.value
  }
  await send('Network.enable'); await send('Network.setBlockedURLs', { urls: ['*://*.supabase.co/*'] }) // không gửi log chơi giả
  await send('Page.enable'); await send('Runtime.enable')
  // three.js báo mọi Scene nó tạo cho công cụ phát triển: hứng lại để đọc hình khối
  await send('Page.addScriptToEvaluateOnNewDocument', { source: `window.__scenes=[];window.__THREE_DEVTOOLS__=new EventTarget();__THREE_DEVTOOLS__.addEventListener('observe',e=>{if(e.detail&&e.detail.isScene)__scenes.push(e.detail)})` })
  /** Vào thẳng một hoạt động: đánh dấu mọi việc trước đó đã xong */
  const vao = async (activity, done, cho = 5000) => {
    await send('Page.navigate', { url: `${base}/?notitle&nodiary&camera=34&debug&activity=${activity}` })
    for (let i = 0; i < 260 && !(await evalJs('!!window.__htk?.game && __scenes.length > 0')); i++) {
      await sleep(150)
      if (i === 20) await evalJs(`window.__htk?.game.setState({completedActivities:${JSON.stringify(done)}})`)
    }
    await evalJs(`window.__htk.game.setState({completedActivities:${JSON.stringify(done)}});window.__htk.dialogue.setState({queue:[],index:0})`)
    await sleep(cho)
    await evalJs('window.__htk.dialogue.setState({queue:[],index:0})')
  }
  const chup = async (file) => fs.writeFileSync(file, Buffer.from((await send('Page.captureScreenshot', { format: 'png' })).result.data, 'base64'))
  const dong = async () => { ws.close(); chrome.kill(); await vite.close(); await sleep(800); try { fs.rmSync(profile, { recursive: true, force: true }) } catch {} }
  return { base, evalJs, send, vao, chup, dong }
}
