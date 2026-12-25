# Vẽ tranh trên giấy cũ bằng numpy: nền giấy loang, nét bút run tay, mảng tô, chữ theo phông của game. Dùng chung cho dung-do-ghe.py và dung-toan-do.py.
import os, math, re
import bpy, numpy as np
from math import pi
ART = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'HaiTrinhKy', 'Art')
hx3 = lambda h: np.array([int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)])
class Giay:
    def __init__(s, w, h, mau, hat):
        s.w, s.h = w, h; r = s.r = np.random.default_rng(hat); y, x = np.mgrid[0:h, 0:w] / h; n = np.zeros((h, w))
        for k, a in ((3, .05), (7, .035), (19, .02)):   # vân loang của giấy cũ
            g = r.normal(0, 1, (k + 3, int(k * w / h) + 3)); iy, ix = np.minimum(y * k, k + .999), np.minimum(x * k, g.shape[1] - 2.001); a0, b0 = iy.astype(int), ix.astype(int); f, e = iy - a0, ix - b0; f, e = f * f * (3 - 2 * f), e * e * (3 - 2 * e)
            n += a * ((g[a0, b0] * (1 - e) + g[a0, b0 + 1] * e) * (1 - f) + (g[a0 + 1, b0] * (1 - e) + g[a0 + 1, b0 + 1] * e) * f)
        mep = np.minimum(np.minimum(x * h, w - 1 - x * h), np.minimum(y * h, h - 1 - y * h)) / h; s.a = hx3(mau) * (1 + n[..., None] + r.normal(0, .012, (h, w, 1))); s.a *= 1 - (.34 * np.exp(-mep * 26))[..., None] * np.array([.7, 1, 1.35])
    def _to(s, k, mau, y0, y1, x0, x1): v = s.a[y0:y1, x0:x1]; v[:] = v * (1 - k[..., None]) + hx3(mau) * k[..., None]
    def net(s, ds, day, mau, mo=1, run=0):
        """Nét bút qua các điểm (pixel, y xuống dưới)"""
        ds = np.asarray(ds, float); ds = ds + s.r.normal(0, run, ds.shape) if run else ds
        for a, b in zip(ds, ds[1:]):
            d = day * s.r.uniform(.8, 1.15) / 2; x0, x1 = int(max(0, min(a[0], b[0]) - d - 2)), int(min(s.w, max(a[0], b[0]) + d + 3)); y0, y1 = int(max(0, min(a[1], b[1]) - d - 2)), int(min(s.h, max(a[1], b[1]) + d + 3))
            if x1 <= x0 or y1 <= y0: continue
            y, x = np.mgrid[y0:y1, x0:x1]; v = b - a; t = np.clip(((x - a[0]) * v[0] + (y - a[1]) * v[1]) / max(v @ v, 1e-6), 0, 1); s._to(np.clip(d + .7 - np.hypot(x - a[0] - t * v[0], y - a[1] - t * v[1]), 0, 1) * mo, mau, y0, y1, x0, x1)
    def hinh(s, cac, min=3):
        """Độ phủ 0..1 của một hình nhiều vòng (lỗ thủng khi hai vòng lồng nhau) và khung chứa nó; min: số mẫu mỗi cạnh pixel cho mép mịn"""
        cac = [np.asarray(d, float) for d in cac if len(d) > 2]; tat = np.concatenate(cac); x0, y0 = np.maximum(np.floor(tat.min(0)).astype(int) - 1, 0); x1, y1 = np.minimum(np.ceil(tat.max(0)).astype(int) + 2, (s.w, s.h))
        if x1 <= x0 or y1 <= y0: return None
        ys = y0 + (np.arange((y1 - y0) * min) + .5) / min - .5; xs = x0 + (np.arange((x1 - x0) * min) + .5) / min - .5; t = np.zeros((len(ys), len(xs)), bool)
        for ds in cac:
            for a, b in zip(ds, np.roll(ds, -1, 0)):
                if a[1] == b[1]: continue
                hang = (a[1] > ys) != (b[1] > ys)
                if hang.any(): t[hang] ^= xs[None] < ((b[0] - a[0]) * (ys[hang] - a[1]) / (b[1] - a[1]) + a[0])[:, None]
        return t.reshape(y1 - y0, min, x1 - x0, min).mean((1, 3)), y0, y1, x0, x1
    def to(s, ds, mau, mo=1): s.to_nhieu([ds], mau, mo)
    def to_nhieu(s, cac, mau, mo=1):
        h = s.hinh(cac)
        if h: s._to(h[0] * mo, mau, *h[1:])
    def chu(s, x, y, chu, co, mau, mo=1, phong='Lora-Bold', neo='LEFT', gian=1.0):
        """Viết chữ bằng phông của game; x, y là chân chữ (pixel), co là cỡ chữ (pixel)"""
        c = bpy.data.curves.new('chu', 'FONT'); c.body = chu; c.font = bpy.data.fonts.load(phong if os.path.isabs(phong) else os.path.join(ART, '..', 'Fonts', phong + '.ttf'), check_existing=True); c.align_x = neo; c.space_character = gian; c.size = co; c.resolution_u = 6; o = bpy.data.objects.new('chu', c); bpy.context.scene.collection.objects.link(o)
        bpy.context.view_layer.update(); m = o.to_mesh(); v = np.array([(q.co.x + x, y - q.co.y) for q in m.vertices]); t = np.zeros((0, 3, 2)) if not len(v) else np.array([[v[k] for k in p.vertices] for p in m.polygons if len(p.vertices) == 3]); lon = [[v[k] for k in p.vertices] for p in m.polygons if len(p.vertices) > 3]
        if len(v):
            x0, y0 = np.maximum(np.floor(v.min(0)).astype(int) - 1, 0); x1, y1 = np.minimum(np.ceil(v.max(0)).astype(int) + 2, (s.w, s.h)); phu = np.zeros((y1 - y0, x1 - x0))
            for tg in [*t, *lon]:
                h = s.hinh([tg], 4)
                if h: k, a, b, c0, d = h; phu[a - y0:b - y0, c0 - x0:d - x0] += k
            s._to(np.clip(phu, 0, 1) * mo, mau, y0, y1, x0, x1)
        rong = v[:, 0].max() - v[:, 0].min() if len(v) else 0; o.to_mesh_clear(); bpy.data.objects.remove(o); return rong
    def vong(s, x, y, r, day, mau, mo=1, n=48): s.net([(x + r * math.cos(k * 2 * pi / n), y + r * math.sin(k * 2 * pi / n)) for k in range(n + 1)], day, mau, mo)
    def luu(s, ten):
        im = bpy.data.images.new(ten, s.w, s.h, alpha=False); im.pixels.foreach_set(np.concatenate([np.clip(s.a[::-1], 0, 1), np.ones((s.h, s.w, 1))], 2).astype(np.float32).ravel()); im.filepath_raw = os.path.join(ART, 'Textures', ten + '.png'); im.file_format = 'PNG'; im.save(); print('[do-ghe]', ten)
def bac2(a, b, c, n=14): return [tuple((1 - t) ** 2 * p + 2 * t * (1 - t) * q + t * t * r for p, q, r in zip(a, b, c)) for t in (k / n for k in range(n))]

def duong(d, n=10):
    """Đường SVG (M L H V Q T C Z, hoa hay thường) thành các vòng điểm; trả về [(điểm, khép kín)]"""
    so = re.findall(r'[MLHVQTCZmlhvqtcz]|-?\d*\.?\d+', d); ra, i, p, dau, lenh, dk = [], 0, (0, 0), (0, 0), 'M', None
    def lay(k):
        nonlocal i; v = [float(q) for q in so[i:i + k]]; i += k; return v
    while i < len(so):
        if re.match('[A-Za-z]', so[i]): lenh = so[i]; i += 1
        L, tuong = lenh.upper(), lenh.islower(); g = p if tuong else (0, 0)
        if L == 'Z': ra[-1][1] = True; p = dau; dk = None; continue
        if L == 'H': x, = lay(1); p = (x + g[0], p[1]); ra[-1][0].append(p); dk = None
        elif L == 'V': y, = lay(1); p = (p[0], y + g[1]); ra[-1][0].append(p); dk = None
        elif L == 'M': x, y = lay(2); p = dau = (x + g[0], y + g[1]); ra.append([[p], False]); lenh = 'l' if tuong else 'L'; dk = None
        elif L == 'L': x, y = lay(2); p = (x + g[0], y + g[1]); ra[-1][0].append(p); dk = None
        else:
            if L == 'T': x, y = lay(2); k = (2 * p[0] - dk[0], 2 * p[1] - dk[1]) if dk else p
            else: a, b, x, y = lay(4); k = (a + g[0], b + g[1])
            q = (x + g[0], y + g[1]); ra[-1][0] += bac2(p, k, q, n)[1:] + [q]; p, dk = q, k
    return ra
def nhoe(a, r):
    """Làm nhòe bằng ba lượt trung bình trượt, bán kính r pixel"""
    for _ in range(3):
        for ax in (0, 1): c = np.cumsum(np.pad(a, [(r + 1, r) if q == ax else (0, 0) for q in (0, 1)], mode='edge'), ax); n = a.shape[ax]; a = (np.take(c, range(2 * r + 1, 2 * r + 1 + n), ax) - np.take(c, range(0, n), ax)) / (2 * r + 1)
    return a
