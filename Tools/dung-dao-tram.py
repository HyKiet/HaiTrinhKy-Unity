# Dựng đảo của chương 2 (Trạm 48860): đồng cỏ, đồi thoai thoải, lối mòn cát từ bãi phía nam lên trạm. Vị trí các công trình khớp với CHO trong dung-tram.py.
# Chạy: blender -b --factory-startup -P Tools/dung-dao-tram.py -- [--xem ảnh.png]
#   → Art/Models/DaoTram.fbx (mặt đất), Art/Textures/T_DaoTram.png (mặt nạ cho shader HTK/DatDao), Data/dao-tram.bytes (độ cao và mặt nạ cho code), Data/dao-tram-cho.json (chỗ cây, đá)
# Mặt nạ: R = cỏ dày thưa, G = lối mòn, B = vạt hoa, A = bóng dưới tán cây. Toạ độ Blender: x = web x, y = -web z.
import json, os, struct, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np
from khoi import Khoi, ghi_png, hx, nhoe, xuat
HTK = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../Assets/HaiTrinhKy/'); r = np.random.default_rng(48860)
X0, X1, Y0, Y1 = -84, 100, -88, 56

def on(x, y, c, hat):
    g = np.random.default_rng(hat).standard_normal((257, 257)); x, y = x / c + 100, y / c + 100; i, j = np.floor(x).astype(int), np.floor(y).astype(int); f, h = x - i, y - j; f = f * f * (3 - 2 * f); h = h * h * (3 - 2 * h); q = lambda a, b: g[b % 257, a % 257]
    return (q(i, j) * (1 - f) + q(i + 1, j) * f) * (1 - h) + (q(i, j + 1) * (1 - f) + q(i + 1, j + 1) * f) * h
def cong(ds, buoc=.4):
    """Đường cong trơn qua các điểm (Catmull-Rom)"""
    P = np.array([2 * np.array(ds[0]) - ds[1], *ds, 2 * np.array(ds[-1]) - ds[-2]], float); ra = []
    for a, b, c, d in zip(P, P[1:], P[2:], P[3:]):
        t = np.arange(0, 1, buoc / max(.5, np.linalg.norm(c - b)))[:, None]; ra.append(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t ** 2 + (3 * b - a - 3 * c + d) * t ** 3))
    return np.concatenate(ra + [P[-2:-1]])
# (điểm, nửa bề rộng)
LOI = [([(5, -64), (7, -56), (2, -47), (-8, -39), (-9, -30), (-1, -22), (4, -13), (1, -5), (-2, 1)], 1.35), ([(1, -5), (-6, -3.5), (-13, -2.2), (-15, .2)], 1.0), ([(-9, -3), (-10.4, 3), (-10.6, 9), (-13.4, 12), (-19, 16), (-25.5, 20)], .85), ([(2, -5), (8, 0), (10.5, 9), (12.4, 20), (10.4, 30), (10, 35)], 1.0), ([(3.5, -15), (14, -18), (26, -17), (37, -11), (44, -9)], .7)]
DUONG = [(cong(d), w) for d, w in LOI]
NEN = [(-10.2, 6.2, -.8, 15.2, 2.1, 5), (-18.6, -11.4, .2, 6.4, 2.12, 3), (-14.4, -9.4, 11, 15.4, 2.08, 3)]   # x0, x1, y0, y1, cao, viền thoải

def xa_duong(x, y):
    ra = np.full(x.shape, 1e9)
    for D, w in DUONG:
        for k in range(0, len(D), 400):
            for c in np.array_split(D[k:k + 400], max(1, len(D[k:k + 400]) // 60)):
                m = (x > c[:, 0].min() - 9) & (x < c[:, 0].max() + 9) & (y > c[:, 1].min() - 9) & (y < c[:, 1].max() + 9)
                if m.any(): ra[m] = np.minimum(ra[m], np.sqrt((x[m][:, None] - c[:, 0]) ** 2 + (y[m][:, None] - c[:, 1]) ** 2).min(1) - w)
    return ra
def ven(x, y):
    """Khoảng cách gần đúng từ bờ vào trong đảo (âm = ngoài biển)"""
    dx, dy = x - 8, y + 14; g = np.arctan2(dy / 49, dx / 70); R = np.sqrt((dx / 70) ** 2 + (dy / 49) ** 2)
    meo = .055 * np.sin(3 * g + .6) + .045 * np.sin(5 * g + 2.1) + .025 * np.sin(9 * g) + .035 * on(x, y, 17, 3) + .012 * on(x, y, 5, 4)
    return (1 - R + meo) * 52 + 5 * np.exp(-((x + 25) ** 2 + (y - 22) ** 2) / 90) + 5 * np.exp(-((x + 14) ** 2 + (y - 12) ** 2) / 160)
DOI = [(44, -10, 5.4, 15, 12), (-38, -20, 4.4, 14, 13), (-20, -44, 2.2, 10, 8), (23, -44, 2.6, 12, 9), (30, 12, 1.8, 12, 9), (2, -49, 1.0, 13, 5)]
def cao(x, y):
    e = ven(x, y); h = np.interp(e, [-60, -30, -20, -12, -5, -1.2, 0, 2.5, 6, 10, 15, 60], [-10, -9, -5, -1.7, -.85, -.22, .05, .6, 1.25, 1.75, 2.1, 2.1])
    trong = nhoe(8, 22, e); h = h + sum(a * np.exp(-((x - cx) / rx) ** 2 - ((y - cy) / ry) ** 2) for cx, cy, a, rx, ry in DOI) * trong + (.2 * on(x, y, 9, 5) + .06 * on(x, y, 3, 6)) * nhoe(5, 14, e)
    d = xa_duong(x, y); h = h - .1 * (1 - nhoe(-.3, .7, d)) * nhoe(.3, 1, h)
    for x0, x1, y0, y1, z, w in NEN: k = np.hypot(np.maximum(np.maximum(x0 - x, x - x1), 0), np.maximum(np.maximum(y0 - y, y - y1), 0)); t = 1 - nhoe(0, w, k); h = h * (1 - t) + z * t
    k = np.hypot(x + 26, y - 24); t = 1 - nhoe(3.2, 7, k); h = h * (1 - t) + 1.42 * t
    return h, e, d

# ───── Cây, đá: vài cây đặt tay cho bố cục, còn lại rải ngẫu nhiên tránh lối đi và công trình ─────
CAM = [(-2, 7, 13, 13), (-15, 3, 6, 6), (-12, 13, 5, 5), (-26, 24, 7, 7), (10, 34, 5, 12), (5, -62, 11, 9)]
def trong_cam(x, y, le=0): return any(abs(x - a) < c + le and abs(y - b) < d + le for a, b, c, d in CAM)
CAY = [('CayTan1', 45, -9, 1.12), ('CayTan3', -39, -19, 1.02), ('CayTan2', -21, -38, .74), ('CayTan1', 20, -33, .78), ('CayTan3', 27, 8, .8), ('CayTan2', 62, -26, .86), ('CayTan2', -46, -2, .72), ('CayTan1', 52, 9, .7), ('CayTan3', -52, -26, .66), ('CayTan1', -29, -52, .6), ('CayTan3', 40, -44, .72)]
nhan = [(x, y, 6) for _, x, y, _ in CAY]
def dat(ten, x, y, s, R): CAY.append((ten, x, y, s)); nhan.append((x, y, R))
def rai(n, cach, le, chon, thu=6000, loc=lambda e, d, h: (e > 9) & (d > 1.6)):
    xs, ys = r.uniform(-66, 82, thu), r.uniform(-66, 38, thu); h, e, d = cao(xs, ys); ok = loc(e, d, h); dem = 0
    for x, y, g in zip(xs, ys, ok):
        if dem >= n: break
        if not g or trong_cam(x, y, le) or any((x - a) ** 2 + (y - b) ** 2 < ((c + cach) * .62) ** 2 for a, b, c in nhan): continue
        chon(x, y); dem += 1
    return dem
def cum_tron(x, y):
    for _ in range(r.integers(1, 4)): dat(f'CayTron{r.integers(1, 4)}', x + r.normal(0, 2), y + r.normal(0, 2), r.uniform(.62, .95), 3)
rai(13, 14, 2, cum_tron, loc=lambda e, d, h: (e > 10) & (d > 3))
rai(9, 9, 1, lambda x, y: dat('CayBangVuong', x, y, r.uniform(.8, 1.15), 3), loc=lambda e, d, h: (e > 4.5) & (e < 12) & (d > 3))
rai(46, 4, 0, lambda x, y: dat('BuiHoa' if r.random() < .45 else 'BuiRam', x, y, r.uniform(.7, 1.5), 1.2), loc=lambda e, d, h: (e > 6) & (d > .9))
rai(20, 5, 0, lambda x, y: dat(f'DaReu{r.integers(1, 4)}', x, y, r.uniform(.5, 1.15), 1.5), loc=lambda e, d, h: (e > 7) & (d > .8) & (d < 6))
rai(12, 7, 0, lambda x, y: dat(f'DaReu{r.integers(1, 4)}', x, y, r.uniform(.8, 1.7), 2), loc=lambda e, d, h: (e > 7) & (d > 6))
for g in np.linspace(-.3, 3.4, 15): dat(f'DaReu{r.integers(1, 4)}', -26 + np.cos(g) * r.uniform(6.2, 9), 24 + np.sin(g) * r.uniform(5.6, 8), r.uniform(.6, 1.35), 1)     # bờ đá quanh chân hải đăng
rai(26, 3, -3, lambda x, y: dat(f'DaReu{r.integers(1, 4)}', x, y, r.uniform(.35, 1.1), 1), loc=lambda e, d, h: (e > -5) & (e < 1.5) & (d > 5))

# ───── Lưới số liệu ─────
B = .5; gx, gy = np.arange(X0, X1 + .01, B), np.arange(Y0, Y1 + .01, B); GX, GY = np.meshgrid(gx, gy); h, e, d = cao(GX, GY)
def mat_na(GX, GY, h, e, d):
    co = nhoe(6.2, 10.5, e + 1.6 * on(GX, GY, 4, 8)) * nhoe(-.1, .9, d + .28 * on(GX, GY, 1.3, 9)); co *= .62 + .38 * nhoe(-1.1, .9, on(GX, GY, 11, 10)); lo = 1 - nhoe(-.75, .55, d + .3 * on(GX, GY, 1.1, 11) + .16 * on(GX, GY, .45, 12)); lo = lo * nhoe(1.5, 6, e)
    for x0, x1, y0, y1, z, w in ((-9.9, 5.9, -.4, 14.9, 0, .8), (-18.4, -11.6, .2, 6.2, 0, .5), (-12.9, -10.7, 12, 14.4, 0, .6)): k = np.hypot(np.maximum(np.maximum(x0 - GX, GX - x1), 0), np.maximum(np.maximum(y0 - GY, GY - y1), 0)); co *= nhoe(0, w, k)
    co *= nhoe(3.6, 5, np.hypot(GX + 26, GY - 24)); hoa = nhoe(.35, 1.2, on(GX, GY, 7, 13) + .5 * nhoe(7, 2, d) * 1.0) * co; bong = np.zeros_like(GX)
    for t, x, y, s in CAY:
        R = {'CayTan': 6.4, 'CayTro': 2.5, 'CayBan': 2.4, 'BuiHoa': 1.2, 'BuiRam': 1.2, 'DaReu1': 1.4, 'DaReu2': 1.4, 'DaReu3': 1.4}[t if t.startswith(('Bui', 'Da')) else t[:6]] * s; q = np.hypot(GX - x, GY - y) / R; bong = np.maximum(bong, (1 - nhoe(.35, 1.15, q)) * (.75 if R > 2 else .6)); co = co * nhoe(.0, .55 if not t.startswith('Cay') else .12, q)
    return np.clip(np.stack([co, lo, hoa, bong], 2), 0, 1)
M = mat_na(GX, GY, h, e, d)
with open(HTK + 'Data/dao-tram.bytes', 'wb') as f: f.write(struct.pack('<iifff', len(gx), len(gy), X0, Y0, B)); f.write(np.round(h * 100).clip(-32000, 32000).astype('<i2').tobytes()); f.write(np.round(M * 255).astype(np.uint8).tobytes())
bx = X0 + (np.arange(1024) + .5) * (X1 - X0) / 1024; by = Y0 + (np.arange(800) + .5) * (Y1 - Y0) / 800; TX, TY = np.meshgrid(bx, by); th, te, td = cao(TX, TY); MT = mat_na(TX, TY, th, te, td); ghi_png(HTK + 'Art/Textures/T_DaoTram.png', MT[::-1])
def cao1(x, y): return float(cao(np.array([x], float), np.array([y], float))[0][0])
vat = []
for t, x, y, s in CAY:
    dg = r.uniform(.9, 1.12); g = float(r.uniform(0, 360)); vat.append({'m': t, 'p': [round(float(x), 2), round(cao1(x, y) - (.05 if t.startswith('Cay') else .12 * s), 2), round(float(-y), 2)], 's': [round(s * dg, 2), round(s * (1.0 if not t.startswith('Da') else r.uniform(.6, 1)), 2), round(s / dg, 2)], 'q': round(g)})
json.dump({'_ghiChu': 'Chỗ cây và đá trên đảo của Trạm 48860, toạ độ web. Do Tools/dung-dao-tram.py sinh, không sửa tay.', 'vat': vat, 'duong': [[round(float(x), 1), round(float(-y), 1)] for x, y in DUONG[0][0][::5]]}, open(HTK + 'Data/dao-tram-cho.json', 'w', encoding='utf-8', newline='\n'), ensure_ascii=False, indent=0)

# ───── Lưới 3D: dày trên đảo, thưa ngoài biển ─────
def truc(a, b, c, d): return np.unique(np.round(np.r_[np.arange(a, b, 4), np.arange(b, c, .9), np.arange(c, d + .1, 4)], 2))
vx, vy = truc(X0, -68, 86, X1), truc(Y0, -70, 42, Y1); VX, VY = np.meshgrid(vx, vy); vh = cao(VX, VY)[0]; q = .25; N = np.stack([-(cao(VX + q, VY)[0] - cao(VX - q, VY)[0]) / (2 * q), -(cao(VX, VY + q)[0] - cao(VX, VY - q)[0]) / (2 * q), np.ones_like(vh)], 2).reshape(-1, 3)
m, n = VX.shape; i = (np.arange(m - 1)[:, None] * n + np.arange(n - 1)).ravel(); F = np.concatenate([np.c_[i, i + 1, i + n + 1], np.c_[i, i + n + 1, i + n]]); k = Khoi(); V = np.stack([VX, VY, vh], 2).reshape(-1, 3); k.them('DAT_DAO', V, F, N, np.ones((len(V), 3)), np.c_[(V[:, 0] - X0) / (X1 - X0), (V[:, 1] - Y0) / (Y1 - Y0)])
xuat(HTK + 'Art/Models/DaoTram.fbx', {'DaoTram': k}); print('[dao]', len(CAY), 'cây đá; cao nhất', round(float(h.max()), 1), 'cỏ', int((M[..., 0] > .3).sum() * B * B), 'm2')
if '--xem' in sys.argv:
    c = np.where((th > 0)[..., None], hx('#f1ddb0'), hx('#3fb6b8')); c = c * (1 - MT[..., :1]) + hx('#8fc04a') * MT[..., :1]; c = c * (1 - .6 * MT[..., 1:2]) + hx('#e9d2a0') * .6 * MT[..., 1:2]; c[MT[..., 2] > .4] = hx('#e58aa0'); c *= 1 - .5 * MT[..., 3:]; c *= (.8 + .06 * th.clip(-3, 7))[..., None]; ghi_png(sys.argv[sys.argv.index('--xem') + 1], np.clip(c, 0, 1)[::-1])
