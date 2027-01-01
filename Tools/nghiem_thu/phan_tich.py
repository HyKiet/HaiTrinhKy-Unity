# OpenCV: so mô hình với ảnh tham chiếu và với vòng đã chốt trước đó. Ra chan_doan.jpg, goc_truoc_sau.jpg, chi_so.json
import cv2, json, numpy as np
VANG, DO, LAM, TIM, TRANG = (0, 230, 255), (40, 40, 255), (255, 160, 0), (255, 0, 255), (255, 255, 255)
doc = lambda p: cv2.imread(p, cv2.IMREAD_UNCHANGED)
mn = lambda a: (a[..., 3] > 127).astype(np.uint8)
def nen(a, mau=(120, 105, 92)): k = a[..., 3:] / 255.; return (a[..., :3] * k + np.array(mau) * (1 - k)).astype(np.uint8)
def vien(m): return cv2.morphologyEx(m, cv2.MORPH_GRADIENT, np.ones((3, 3), np.uint8), borderValue=0) & m
def chu(im, s, x=8, y=24, c=TRANG, k=.6): cv2.putText(im, s, (x, y), 0, k, (0, 0, 0), 4, cv2.LINE_AA); cv2.putText(im, s, (x, y), 0, k, c, 1, cv2.LINE_AA); return im
def lech(A, B, day):
    """A tham chiếu, B mô hình. Viền sát mép cắt ảnh không tính"""
    a, b = vien(A), vien(B)
    for e in (a, b): e[day - 2:] = 0
    da, db = [cv2.distanceTransform(1 - e, cv2.DIST_L2, 5) for e in (a, b)]; x = np.concatenate([da[b > 0], db[a > 0]])
    return {'iou': float((A & B).sum() / max(1, (A | B).sum())), 'lech_tb_px': float(x.mean()), 'lech_p95_px': float(np.percentile(x, 95)), 'f_bien_6px': float((x <= 6).mean())}, da
def ho(m):
    """Lỗ nhìn xuyên qua mô hình: vùng nền bị bao kín trong hình"""
    n, lb, st, ct = cv2.connectedComponentsWithStats(1 - m, connectivity=4); v = set(np.unique(np.concatenate([lb[0], lb[-1], lb[:, 0], lb[:, -1]])))
    return [(int(st[i, 4]), *map(int, st[i, :4])) for i in range(1, n) if i not in v and st[i, 4] >= 4]
def do(d, c, mask):
    day = c['day_xet']; A = (mask > 0).astype(np.uint8); A[day:] = 0; im = {k: doc(f'{d}/{k}.png') for k in ('tham_chieu', *c['goc_ten'])}; B = mn(im['tham_chieu']); B[day:] = 0
    hh = json.load(open(d + '/hinh_hoc.json')); ok = set(c['tiep_xuc_hop_le']); r, da = lech(A, B, day); r['goc'] = {}
    for k in im: h = ho(mn(im[k])); g = {p: len(l) for p, l in hh['giao_thay'][k].items() if p not in ok}; r['goc'][k] = {'lo_px': sum(x[0] for x in h), 'so_lo': len(h), 'xuyen': sum(g.values()), 'cap': g}
    r['tam_giac'] = sum(hh['tam_giac'].values()); return r, im, A, B, da, hh
def phan_tich(d, truoc, c, mask, anh):
    r, im, A, B, da, hh = do(d, c, mask); t = do(truoc, c, mask) if truoc else None; ok = set(c['tiep_xuc_hop_le']); ref = cv2.imread(anh); mh = nen(im['tham_chieu'])
    X = (A ^ B); nhiet = cv2.GaussianBlur(X * np.minimum(da, 60) / 60 + X * .15, (0, 0), 5); N = cv2.applyColorMap((np.clip(nhiet / .8, 0, 1) * 255).astype(np.uint8), cv2.COLORMAP_JET); al = np.clip(nhiet * 4, 0, .85)[..., None]; hn = ((mh * .5 + ref * .3) * (1 - al) + N * al).astype(np.uint8)
    chong = (ref * .6 + mh * .4).astype(np.uint8)
    for m, co in ((A, VANG), (B, DO)): chong[cv2.dilate(vien(m), np.ones((2, 2), np.uint8)) > 0] = co
    n, lb, st, _ = cv2.connectedComponentsWithStats(cv2.morphologyEx(X, cv2.MORPH_OPEN, np.ones((3, 3), np.uint8))); vung = []
    for i in range(1, n):
        x, y, w, h, s = map(int, st[i]); q = lb == i
        if s > 60: vung.append({'hop': [x, y, w, h], 'dt': s, 'sau_px': round(float(da[q].max()), 1), 'kieu': 'thua' if B[q].mean() > .5 else 'thieu'})
    vung.sort(key=lambda v: -v['dt'] * v['sau_px']); r['vung'] = vung[:8]; cat = []; H, W = A.shape
    for j, v in enumerate(vung[:4]):
        x, y, w, h = v['hop']; s = int(min(330, max(w, h, 110) + 40)); x0, y0 = int(np.clip(x + w // 2 - s // 2, 0, W - s)), int(np.clip(y + h // 2 - s // 2, 0, H - s)); o = []
        for ten, I, m in (('tham chieu', ref, None), ('truoc', nen(t[1]['tham_chieu']) if t else None, t[3] if t else None), ('sau', mh, B)):
            if I is None: continue
            I = I.copy(); I[vien(A) > 0] = VANG
            if m is not None: I[vien(m) > 0] = DO
            o.append(chu(cv2.resize(I[y0:y0 + s, x0:x0 + s], (260, 260), interpolation=cv2.INTER_CUBIC), f'{j + 1} {ten}', k=.5, y=18))
        cat.append(np.hstack(o))
        for I in (hn,): cv2.rectangle(I, (x, y), (x + w, y + h), TRANG, 1); chu(I, f"{j + 1} {v['kieu']} {v['sau_px']:.0f}px", x, max(14, y - 4), k=.45)
    f = lambda q: f"IoU {q['iou']:.4f}  lech {q['lech_tb_px']:.2f}px  p95 {q['lech_p95_px']:.1f}  F6 {q['f_bien_6px']:.3f}"; chu(chong, 'vang: tham chieu / do: mo hinh'); chu(hn, 'SAU   ' + f(r)); t and chu(hn, 'TRUOC ' + f(t[0]), y=48)
    tren = cv2.resize(np.hstack([chong, hn]), (1560, 517), interpolation=cv2.INTER_AREA); rong = cat[0].shape[1] if cat else 780
    luoi = [np.hstack(cat[i:i + 2]) if len(cat[i:i + 2]) == 2 else np.hstack([cat[i], np.zeros_like(cat[i])]) for i in range(0, len(cat), 2)]; luoi = [cv2.copyMakeBorder(a, 0, 0, 0, max(0, 1560 - a.shape[1]), cv2.BORDER_CONSTANT)[:, :1560] for a in luoi]
    cv2.imwrite(d + '/chan_doan.jpg', np.vstack([tren, *luoi]), [1, 88]); cot = []
    for k in c['goc_ten']:
        o = []
        for ten, q in (('truoc', t), ('sau', (r, im, A, B, da, hh))):
            if not q: continue
            I = nen(q[1][k]); g = q[0]['goc'][k]
            for _, x, y, w, h in ho(mn(q[1][k])): cv2.rectangle(I, (x - 4, y - 4), (x + w + 4, y + h + 4), TIM, 2)
            for p, l in q[5]['giao_thay'][k].items():
                if p not in ok:
                    for z in l: cv2.circle(I, (int(z[0]), int(z[1])), 3, DO, -1)
            ys, xs = np.nonzero(mn(im[k])); I = cv2.resize(I, (600, 398), interpolation=cv2.INTER_AREA); o.append(chu(I, f"{k} {ten}: lo {g['lo_px']}px, xuyen {g['xuyen']}", k=.5, y=18))
        cot.append(np.vstack(o))
    cv2.imwrite(d + '/goc_truoc_sau.jpg', np.vstack([np.hstack(cot[:2]), np.hstack(cot[2:])]) if not t else np.hstack(cot), [1, 88])
    return r, (t[0] if t else None)
def cong(r, t):
    """Cổng số liệu: phải có tiến bộ thật, và không góc nào xấu đi rõ rệt"""
    tong = lambda q, k: sum(g[k] for g in q['goc'].values()); hong = []; tot = []
    if r['iou'] < t['iou'] - .001: hong.append('IoU giảm')
    if r['lech_tb_px'] > t['lech_tb_px'] + .1: hong.append('độ lệch viền tăng')
    for k, g in r['goc'].items():
        q = t['goc'][k]
        if g['lo_px'] > q['lo_px'] * 1.1 + 25: hong.append(f"{k}: khe hở {q['lo_px']} -> {g['lo_px']} px")
        if g['xuyen'] > q['xuyen'] * 1.1 + 5: hong.append(f"{k}: xuyên {q['xuyen']} -> {g['xuyen']} điểm")
    if r['tam_giac'] > t['tam_giac'] * 1.1: hong.append('tam giác tăng quá 10%')
    if r['iou'] >= t['iou'] + .003 and r['lech_tb_px'] < t['lech_tb_px']: tot.append('đường viền')
    for k, n in (('lo_px', 'khe hở'), ('xuyen', 'xuyên')):
        if tong(t, k) >= 10 and tong(r, k) <= tong(t, k) * .8: tot.append(n)
    return bool(tot) and not hong, tot, hong
