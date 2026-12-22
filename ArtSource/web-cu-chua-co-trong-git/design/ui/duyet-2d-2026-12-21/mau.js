'use strict'
const DUYET = window.DUYET
const asset = (name) => window.TEP_NHUNG?.[name] ?? name
const $ = (id) => document.getElementById(id)
const data = DUYET.items
const shots = '../../../production/qa/evidence/giao-dien-2d-2026-12-20/sau/'
const pathById = new Map(data.flatMap((g) => g.a.map((p) => [Number(p.slice(0, 3)), p])))
const art = ['tu-kinh', 'la-ban', 'van-kho', 'dien-dan']
const titles = ['Đèn pin', 'La bàn đồng', 'Bàn công văn', 'Diễn đàn']
const prompts = [
  'Rê đèn pin lên ba tủ kính để tìm ba con số',
  'Đặt ba mảnh đồng vào đúng khe trên la bàn',
  'Soi kính lúp, đóng dấu DUYỆT hoặc LOẠI từng công văn',
  'Chọn thẻ bác bỏ đúng luận điệu ở mỗi vòng',
]
const help = [
  'Rê lên tủ 0,7 giây hoặc bấm để hiện số.',
  'Chọn hình khắc để xem vị trí một mảnh đồng.',
  'Bấm kính lúp để soi. Bấm thoại để thử đóng dấu.',
  'Bấm một thẻ để xem phản hồi. Có thể thử đủ 5 vòng.',
]
const earlier = [46, 48, 91, 123]
const params = new URLSearchParams(location.search)
let page = -1
let mode = 'new'
let found = new Set(),
  round = 0,
  done = false,
  dwell
const numbers = ['10', '48860', '1838'],
  names = ['Số cọc gỗ', 'Mã trạm khí tượng', 'Năm hoàn thành bản đồ']
const marks = ['Nội thủy', 'Lãnh hải', 'Vùng tiếp giáp lãnh hải', 'Vùng đặc quyền kinh tế', 'Thềm lục địa']
const engravings = [
  'M10 3h6v22h-6zM6 8h14M6 19h14',
  'M7 26l4-14h8l4 14zM10 12V7h10v5M8 7l7-5 7 5M2 5l4 2M28 5l-4 2',
  'M6 6h18a3 3 0 0 1 3 3v13h-6M6 6a3 3 0 0 0 0 6h15M6 12v13h15V9a3 3 0 0 1 3-3M10 17h7M10 21h4',
]
const labels = ['Hình cọc gỗ', 'Hình hải đăng', 'Hình cuộn bản đồ']
const quotes = [
  'Ơ, mất điện à? Máy quét còn đang chạy dở mà. Đèn pin… đèn pin để đâu rồi nhỉ?',
  'Đủ ba số rồi! Cái la bàn đồng kia có đúng ba khe, chắc là dành cho mấy số này.',
  'Hộp hồ sơ từ trạm 48860 đã về văn khố. Từ nay giấy tờ nào ra đảo cũng phải qua bàn này. Ngồi xuống, đêm nay còn dài.',
]
const head = ['Màn mở đầu', 'Màn mở đầu', 'Chương 3', 'Chương 4']
const roles = ['Thực tập sinh Gen Z', 'Thực tập sinh Gen Z', 'Chuyên viên văn khố']
const faces = ['thuc-tap', 'thuc-tap-vui', 'chuyen-vien']
const captions = ['Tủ kính', 'La bàn đồng', 'Đêm trước chuyến tàu (1956)', 'Diễn đàn Luật Biển']
function meters(n, len) {
  return '<div class="meter">' + Array.from({ length: len }, (_, i) => '<i class="' + (i < n ? 'on' : '') + '"></i>').join('') + '</div>'
}
function journal() {
  let inner = ''
  if (page === 0)
    inner =
      '<div class="lines">' +
      numbers
        .map(
          (a, i) =>
            '<div class="line"><i>0' +
            (i + 1) +
            '</i><strong id="num' +
            i +
            '">' +
            (found.has(i) ? a : '?') +
            '</strong><span>' +
            names[i] +
            '</span></div>',
        )
        .join('') +
      '</div><span class="foot" id="found">Đã tìm ' +
      found.size +
      '/3 con số</span>'
  if (page === 1)
    inner =
      '<div class="coin" aria-hidden="true">✥</div><div class="digits">' +
      numbers.map((n, i) => '<div><b>' + n + '</b>' + names[i] + '</div>').join('') +
      '</div><span class="foot" id="matched">Đã khớp 0/3 mảnh</span>'
  if (page === 2)
    inner =
      '<div class="rule"><b>Bảng luật</b>1956 · Trường Sa thuộc tỉnh Phước Tuy · Sắc lệnh 143/NV</div><p>Đối chiếu Toàn đồ 1838: Hoàng Sa, Vạn Lý Trường Sa trong cương vực.</p><span class="foot">Nhịp 1 · tờ 1/5</span>'
  if (page === 3)
    inner =
      '<span class="foot">Thẻ Di Sản</span><div class="record-row"><img src="' +
      asset('../../../public/ui/the/the-3.webp') +
      '" alt="">Chỉ dụ Minh Mạng và đo đạc Vạn Lý Trường Sa</div><div class="record-row"><img src="' +
      asset('../../../public/ui/the/the-8.webp') +
      '" alt="">Hải đăng và trạm khí tượng 48860</div>'
  return '<aside class="journal"><div class="page"><h2>Sổ Hải Trình</h2>' + inner + '</div></aside>'
}
function header() {
  const text = page === 3 ? captions[3] + ' · Vòng ' + (round + 1) + '/5' : page === 2 ? captions[2] : 'Nhiệm vụ'
  const status =
    page === 0
      ? 'Phòng Lưu trữ<b>2026</b>'
      : page === 1
        ? 'La bàn đồng<b>3 mảnh ghép</b>'
        : page === 2
          ? '<div>Lọ mực dấu<b>Mực còn 3/3 lần</b>' + meters(3, 3) + '</div><span class="watch">9 s</span>'
          : '<div><b>Vùng đã sáng</b>' + meters(round + (done ? 1 : 0), 5) + '</div>' + (done ? '' : '<span class="watch">30 s</span>')
  return (
    '<div class="brand"><strong>HẢI TRÌNH KÝ</strong><div>' +
    head[page] +
    '</div></div><div class="mission"><div class="rag"><small>' +
    text +
    '</small>' +
    prompts[page] +
    '</div></div><div class="status">' +
    status +
    '</div>'
  )
}
function letter() {
  return (
    '<button id="letter" class="letter ' +
    (page === 2 ? 'left' : '') +
    '"><img alt="" class="face" src="' +
    asset('tranh/' + faces[page] + '.webp') +
    '"><span class="nameplate">' +
    roles[page] +
    '</span><p>' +
    quotes[page] +
    '</p><span class="advance">Tiếp ▸</span></button>'
  )
}
function who(cls, name, src) {
  return '<div class="who ' + cls + '"><img alt="" src="' + asset('tranh/' + src + '.webp') + '"><b>' + name + '</b></div>'
}
function bodyScene() {
  if (page === 0)
    return (
      [493, 808, 1110]
        .map(
          (x, i) =>
            '<button class="vitrine" aria-label="Tủ kính ' +
            (i + 1) +
            ' chưa soi" style="width:' +
            [244, 211, 195][i] +
            'px;left:' +
            x +
            'px"><b>Tủ ' +
            (i + 1) +
            '</b></button>',
        )
        .join('') + letter()
    )
  if (page === 1)
    return (
      [
        [775, 206],
        [595, 332],
        [930, 405],
      ]
        .map(
          ([x, y], i) =>
            '<button class="slot" style="left:' +
            x +
            'px;top:' +
            y +
            'px" aria-label="' +
            labels[i] +
            '" aria-pressed="false"><svg viewBox="0 0 30 30" fill="none" stroke="currentColor" stroke-width="2"><path d="' +
            engravings[i] +
            '"/></svg></button>',
        )
        .join('') + letter()
    )
  if (page === 2)
    return '<button id="glass" class="glass" aria-label="Soi công văn" aria-pressed="false">Công văn<br>1956</button>' + letter()
  const r = DUYET.rounds[round]
  return (
    who('me', 'Khảo sát viên trẻ', 'khao-sat') +
    who('rival', 'Đại diện phản biện', 'phan-bien') +
    '<blockquote class="bubble"><small>Đại diện phản biện</small>“' +
    r.title.replace(/"/g, '’').replace(/^’/, '‘') +
    '”</blockquote><div class="answer" role="status" hidden></div><div class="hand">' +
    r.options.map((o) => '<button><b>' + o.type + '</b>' + o.text + '</button>').join('') +
    '</div>'
  )
}
function paint() {
  clearTimeout(dwell)
  const stage = $('stage')
  stage.className = 's' + page
  stage.innerHTML =
    '<div class="scenery" style="background-image:url(' +
    asset('tranh/' + art[page] + '.webp') +
    ')"></div>' +
    header() +
    journal() +
    bodyScene()
  const letterEl = $('letter')
  if (letterEl)
    letterEl.onclick = () => {
      if (page < 2) {
        select(page + 1)
        return
      }
      letterEl.outerHTML =
        '<div class="tray rag"><p id="result">Công văn chuẩn bị chuyến tàu ra Trường Sa</p><button class="seal" id="approve">Đóng dấu DUYỆT</button><button id="reject" class="seal alt">Đóng dấu LOẠI</button></div>'
      $('approve').onclick = () => {
        $('result').textContent = '✓ DUYỆT · Phước Tuy · 143/NV'
      }
      $('reject').onclick = () => {
        $('result').textContent = '✗ LOẠI · ' + document.querySelector('.rule').lastChild.textContent
      }
    }
  document.querySelectorAll('.vitrine').forEach((b, i) => {
    const show = () => {
      if (found.has(i)) return
      found.add(i)
      b.insertAdjacentHTML('beforeend', '<em>' + numbers[i] + '</em>')
      b.setAttribute('aria-label', names[i] + ' ' + numbers[i])
      $('num' + i).textContent = numbers[i]
      $('found').textContent = 'Đã tìm ' + found.size + '/3 con số'
    }
    b.onclick = show
    const light = document.querySelector('.scenery')
    b.onpointerenter = () => {
      clearTimeout(dwell)
      dwell = setTimeout(show, 700)
    }
    b.onpointermove = (e) => {
      const { width, height, left, top } = light.getBoundingClientRect()
      light.style.setProperty('--x', ((e.clientX - left) / width) * 100 + '%')
      light.style.setProperty('--y', ((e.clientY - top) / height) * 100 + '%')
      light.classList.add('lit')
    }
    b.onpointerleave = () => {
      clearTimeout(dwell)
      light.classList.remove('lit')
    }
  })
  document.querySelectorAll('.slot').forEach(
    (b, i) =>
      (b.onclick = () => {
        b.textContent = numbers[i]
        b.setAttribute('aria-pressed', 'true')
        if (i === 1) b.classList.add('long')
        $('matched').textContent = 'Đã khớp ' + document.querySelectorAll('.slot[aria-pressed=true]').length + '/3 mảnh'
      }),
  )
  if ($('glass'))
    $('glass').onclick = () => {
      const el = $('glass'),
        on = el.classList.toggle('open')
      el.innerHTML = on ? 'Phước Tuy<br>143/NV' : 'Công văn<br>1956'
      el.setAttribute('aria-pressed', String(on))
    }
  document.querySelectorAll('.hand button').forEach(
    (b, i) =>
      (b.onclick = () => {
        if (done) return
        const o = DUYET.rounds[round].options[i]
        const msg = document.querySelector('.answer')
        msg.hidden = false
        if (!o.ok) {
          msg.textContent = '✗ ' + o.why
          b.disabled = true
          return
        }
        done = true
        b.classList.add('picked')
        msg.classList.add('good')
        msg.innerHTML =
          '✓ Bác bỏ · ' + marks[round] + '. <button id="continue">' + (round === 4 ? 'Xem lại' : 'Vòng tiếp theo') + '</button>'
        document.querySelector('.status').outerHTML = header().slice(header().indexOf('<div class="status">'))
        $('continue').onclick = () => {
          round = (round + 1) % 5
          done = false
          paint()
        }
      }),
  )
}
function scale() {
  const box = $('visor')
  const s = Math.min(box.clientWidth / 1280, box.clientHeight / 720)
  $('stage').style.transform = 'scale(' + s + ') translate(-50%,-50%)'
}
function swap(m) {
  mode = m
  $('old').setAttribute('aria-pressed', String(m === 'old'))
  $('new').setAttribute('aria-pressed', String(m === 'new'))
  $('original').hidden = m === 'new'
  $('stage').hidden = m === 'old'
  $('guide').textContent =
    m === 'new' ? help[page] : 'Ảnh ' + String(earlier[page]).padStart(3, '0') + ' · ' + DUYET.refs[earlier[page] - 1]
}
function select(i) {
  page = i
  found.clear()
  round = 0
  done = false
  for (const [j, b] of [...$('choices').children].entries()) b.setAttribute('aria-pressed', String(j === page))
  $('original').src = asset(shots + pathById.get(earlier[page]))
  paint()
  swap('new')
  scale()
}
function options(id, label, key) {
  const select = $(id)
  select.add(new Option(label, ''))
  for (const value of new Set(data.map((g) => g[key]))) select.add(new Option(value, value))
  select.onchange = filter
}
let list = [],
  pointer = 0
function showShot(i) {
  pointer = (i + list.length) % list.length
  const p = list[pointer],
    n = parseInt(p)
  $('still').src = asset(shots + p)
  $('still').alt = DUYET.refs[n - 1]
  $('caption').textContent = p.slice(0, 3) + ' · ' + DUYET.refs[n - 1]
  if (!$('zoom').open) $('zoom').showModal()
}
function filter() {
  const strip = (s) =>
    s
      .toLowerCase()
      .normalize('NFD')
      .replace(/[\u0300-\u036f]/g, '')
      .replaceAll('đ', 'd')
  const filtered = data.filter(
    (g) =>
      (!$('area').value || $('area').value === g.s) &&
      (!$('layer').value || $('layer').value === g.kind) &&
      strip([g.n, g.f, g.id, g.note].join(' ')).includes(strip($('find').value.trim())),
  )
  list = [...new Set(filtered.flatMap((g) => g.a))].sort()
  $('count').textContent = filtered.length + ' nhóm · ' + list.length + ' ảnh'
  $('inventory').innerHTML =
    filtered
      .map(
        (g) =>
          '<article class="entry"><button class="view" data-index="' +
          list.indexOf(g.a[0]) +
          '"><img loading="lazy" src="' +
          asset(shots + g.a[0]) +
          '" alt="Xem ' +
          g.n +
          '"></button><div><span class="index">' +
          g.s +
          ' · ' +
          g.kind +
          '</span><h2>' +
          g.n +
          '</h2><p>' +
          g.note +
          '</p><details><summary>Tệp liên quan</summary>' +
          [g.id, ...g.f]
            .filter(Boolean)
            .map((f) => '<code>' + f + '</code>')
            .join('') +
          '</details><div class="shots">' +
          g.a
            .map(
              (p) =>
                '<button data-index="' +
                list.indexOf(p) +
                '" title="' +
                DUYET.refs[parseInt(p) - 1].replaceAll('"', '&quot;') +
                '">' +
                p.slice(0, 3) +
                '</button>',
            )
            .join('') +
          '</div></div></article>',
      )
      .join('') || '<p>Không tìm thấy nhóm phù hợp.</p>'
}
if (params.has('anh')) document.body.classList.add('export')
$('choices').innerHTML = titles.map((t, i) => '<button><span>0' + (i + 1) + '</span>' + t + '</button>').join('')
for (const [j, b] of [...$('choices').children].entries()) b.onclick = () => select(j)
$('new').onclick = () => swap('new')
$('old').onclick = () => swap('old')
$('reset').onclick = () => select(page)
$('full').onclick = () => $('visor').requestFullscreen()
$('inventory').onclick = (e) => {
  const btn = e.target.closest('[data-index]')
  if (btn) showShot(Number(btn.dataset.index))
}
$('find').oninput = filter
$('exit').onclick = () => $('zoom').close()
$('previous').onclick = () => showShot(pointer - 1)
$('next').onclick = () => showShot(pointer + 1)
window.addEventListener('keydown', (e) => {
  if (e.ctrlKey || e.metaKey || e.altKey || e.target.matches('input,select')) return
  if ($('zoom').open) {
    if (e.key === 'ArrowRight') showShot(pointer + 1)
    if (e.key === 'ArrowLeft') showShot(pointer - 1)
    return
  }
  if (/^[1234]$/.test(e.key)) select(Number(e.key) - 1)
  if (e.code === 'KeyC') swap(mode === 'new' ? 'old' : 'new')
})
options('area', 'Cả sáu màn', 's')
options('layer', 'Tất cả', 'kind')
new ResizeObserver(scale).observe($('visor'))
select([1, 2, 3, 4].includes(+params.get('mau')) ? Number(params.get('mau')) - 1 : 0)
if (!params.has('anh')) filter()
