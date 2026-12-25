# Dựng ba hòn đảo cho các chặng hải trình (1A): DaoLon (đảo xanh có vịnh, vách đá, cổng đá), DaoNho (đảo xanh nhỏ), ConCat (cồn cát lưỡi liềm ôm vụng nước, có xác tàu gỗ).
# Sinh ra Art/Models/{DaoLon,DaoNho,ConCat}.fbx (Dat = mặt đất cả phần chìm, Co, Hoa, Da, CongDa, Xac) và Data/dao-bien-cho.json (chỗ cây, bụi, đá rêu; DaoBienBuilder.cs dựng thành prefab).
#   "<Blender>/blender.exe" -b --factory-startup -P Tools/dung-dao-bien.py [-- DaoLon DaoNho ConCat] ; thêm XEM=<thư mục> để lưu ảnh xem nhanh
# Tọa độ: x sang phải, +y là phía trước mũi ghe (người chơi tới từ -y), z lên. Đảo dựng ở bán kính 30 m, trong game co giãn theo dữ liệu chặng.
import importlib, json, os, sys
GOC = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, GOC)
import bpy, numpy as np
from khoi import Khoi, hx, nhoe
import hinh
cd = importlib.import_module('dung-co-da'); HTK = GOC + '/../Assets/HaiTrinhKy/'; pi = np.pi

def on(x, y, hat):
    """Nhiễu mềm 0..1"""
    def h(i, j): q = np.sin(i * 127.1 + j * 311.7 + hat * 74.7) * 43758.5453; return q - np.floor(q)
    i, j = np.floor(x), np.floor(y); u, v = x - i, y - j; u, v = u * u * (3 - 2 * u), v * v * (3 - 2 * v); return (h(i, j) * (1 - u) + h(i + 1, j) * u) * (1 - v) + (h(i, j + 1) * (1 - u) + h(i + 1, j + 1) * u) * v
def smin(a, b, k): t = np.clip(.5 + .5 * (b - a) / k, 0, 1); return b * (1 - t) + a * t - k * t * (1 - t)
def smax(a, b, k): return -smin(-a, -b, k)
def cach(x, y, a, b): return np.hypot(x - a, y - b)
def chuong(x, y, a, b, r): return np.exp(-((x - a) ** 2 + (y - b) ** 2) / (2 * r * r))
def bac(h, b, k):
    """Bậc thềm mềm: đồi thành nhiều tầng"""
    t = h / b; f = t - np.floor(t); return h * (1 - k) + k * b * (np.floor(t) + nhoe(.28, .72, f))
def duong_mon(ds, x, y):
    d = np.full(np.shape(x), 1e9)
    for (a, b), (c, e) in zip(ds, ds[1:]): L = (c - a) ** 2 + (e - b) ** 2; t = np.clip(((x - a) * (c - a) + (y - b) * (e - b)) / L, 0, 1); d = np.minimum(d, np.hypot(x - a - t * (c - a), y - b - t * (e - b)))
    return d
def chim(e, doc=.17, cong=.016): return np.maximum(-doc * -e - cong * e * e, -12)       # thềm dưới nước, e < 0

# ───── Hình dáng từng đảo: trả về khoảng cách tới bờ (dương = trên cạn), độ cao, lối mòn ─────
MON = {'DaoLon': [(6, -15), (8, -8), (3, -1), (6, 6), (-1, 10), (-6, 7)], 'DaoNho': [(3, -14), (0, -5), (5, 2)], 'ConCat': []}
def dao_lon(x, y):
    a = np.arctan2(y, x); r = np.hypot(x, y); e = 26.5 + 2.4 * np.sin(2 * a + .6) + 1.5 * np.sin(3 * a + 2) + .8 * np.sin(5 * a + 1) - r
    e = smax(e, 9.5 - cach(x, y, -22, -9), 5); e = smax(e, 7 - cach(x, y, 23, -11), 5); e = smin(e, cach(x, y, 5, -27) - 12.5, 6); e = e + (on(x * .22, y * .22, 3) - .5) * 2.2
    doi = 9.2 * chuong(x, y, -9, 9, 8) + 5 * chuong(x, y, 14, 9, 6) + 3 * chuong(x, y, -22, -8, 5.5) + 1.2 * on(x * .13, y * .13, 5); doi = bac(doi, 2.5, .62) * nhoe(3.5, 12, e)
    return e, np.where(e > 0, 1.25 * nhoe(0, 7.5, e) + .02 * e + doi, chim(e))
def dao_nho(x, y):
    a = np.arctan2(y, x); r = np.hypot(x * .86, y * 1.12); e = 25 + 2.6 * np.sin(2 * a + 2.2) + 2 * np.sin(3 * a + .4) + .9 * np.sin(5 * a) - r; e = smin(e, cach(x, y, 14, -26) - 9, 5) + (on(x * .22, y * .22, 8) - .5) * 2.2
    doi = 6.4 * chuong(x, y, -7, 5, 8) + 3.4 * chuong(x, y, 12, 5, 6) + on(x * .13, y * .13, 6); doi = bac(doi, 2.3, .6) * nhoe(3.5, 11, e); return e, np.where(e > 0, 1.2 * nhoe(0, 7.5, e) + .02 * e + doi, chim(e))
def con_cat(x, y):
    a = np.arctan2(y - 3, x); r = np.hypot(x, y - 3); xa = np.abs((a + 1.95 + pi) % (2 * pi) - pi); day = nhoe(.42, 1.7, xa); w = 1.5 + 8.2 * day * (.82 + .18 * np.sin(3 * a + 1)); w = np.where(xa < .42, 1.5 - (.42 - xa) * 14, w)
    e = w - np.abs(r - 18.5 - 1.2 * np.sin(2 * a)) + (on(x * .24, y * .24, 4) - .5) * 2; trong = nhoe(20, 16, r); e = smax(e, 3.2 - cach(x, y, -3, 5), 2)
    vung = np.maximum(chim(e), -1.75 - .5 * on(x * .2, y * .2, 9)); ngoai = chim(e); doi = (1.5 * nhoe(2.5, 7, e) * (.55 + .9 * on(x * .16, y * .16, 2)) + 1.5 * chuong(x, y, 13, 15, 6)) * nhoe(1.5, 6, e)
    return e, np.where(e > 0, .95 * nhoe(0, 6, e) + doi, vung * trong + ngoai * (1 - trong))
HAM = {'DaoLon': dao_lon, 'DaoNho': dao_nho, 'ConCat': con_cat}

# ───── Màu mặt đất ─────
SAU, RAN, NONG, UOT, KHO, DAM = hx('#5f8088'), hx('#a9b58a'), hx('#ecd9a6'), hx('#d9bd84'), hx('#f8e9c2'), hx('#edd59c')
CO0, CO1, CO2, CO3 = hx('#c3cf6c'), hx('#8cc152'), hx('#5fa34a'), hx('#a9d463'); DA0, DA1 = hx('#8d7a6c'), hx('#c6ab88'); SAN = [hx(c) for c in ('#d9795f', '#c9638a', '#8fae6f', '#e0a95a', '#7f93b8')]
def mau_dat(ten, x, y, e, h, nz):
    tr = lambda a, b, k: a * (1 - k[..., None]) + b * k[..., None]; n, n2 = on(x * .3, y * .3, 11), on(x * .8, y * .8, 12); co_cat = ten == 'ConCat'
    c = tr(np.broadcast_to(SAU, (*x.shape, 3)), NONG, nhoe(-7.5, -.6, h)); ran = nhoe(.52, .68, on(x * .19, y * .19, 21)) * nhoe(-.5, -1.1, h) * nhoe(-9, -5, h); loai = (on(x * .07, y * .07, 22) * 9.9).astype(int) % 5; c = tr(c, np.array(SAN)[loai], ran * .85); c = tr(c, RAN, nhoe(.55, .75, n2) * nhoe(-.6, -2, h) * .5)
    c = tr(c, UOT, nhoe(-.25, .02, h)); kho = tr(np.broadcast_to(KHO, c.shape), DAM, nhoe(.35, .75, n) * .7); c = tr(c, kho, nhoe(.18, .5, h + (n - .5) * .12))
    mep = e + (n - .5) * 4.5 + (n2 - .5) * 1.6; g = nhoe(6.2, 7.6, mep) if not co_cat else nhoe(5.2, 6.4, mep) * nhoe(.42, .56, on(x * .17, y * .17, 31))
    lam = tr(np.broadcast_to(CO1, c.shape), CO2, nhoe(.42, .72, on(x * .16, y * .16, 13))); lam = tr(lam, CO3, nhoe(4, 9, h) * .75); lam = tr(lam, CO0, nhoe(9.5, 6.4, mep) * .8); c = tr(c, lam * (.93 + .14 * n2)[..., None], g)
    if MON[ten]: d = duong_mon(MON[ten], x, y) + (n2 - .5) * .9; c = tr(c, DAM * .97, nhoe(1.35, .75, d) * nhoe(.3, 1, h))
    doc = nhoe(.80, .66, nz + (n2 - .5) * .10) * nhoe(1.4, 2.2, h); c = tr(c, tr(np.broadcast_to(DA0, c.shape), DA1, np.clip(.25 + n * .9, 0, 1)), doc); return np.clip(c * (.96 + .08 * n2)[..., None], 0, 1)

def dat(k, ten):
    """Lưới tròn: vòng dày ở bờ và trên đảo, thưa dần ra thềm"""
    f = HAM[ten]; vong = np.r_[np.arange(1, 34, .92), 34.5, 36.5, 39, 42, 45.5, 49.5, 54]; N = 132; a = np.arange(N) * 2 * pi / N; tam = (0, 3) if ten == 'ConCat' else (0, 0)
    X = tam[0] + vong[:, None] * np.cos(a); Y = tam[1] + vong[:, None] * np.sin(a); X = np.r_[tam[0], X.ravel()]; Y = np.r_[tam[1], Y.ravel()]; e, h = f(X, Y); q = .45; G = lambda dx, dy: f(X + dx, Y + dy)[1]
    n = np.stack([-(G(q, 0) - G(-q, 0)) / (2 * q), -(G(0, q) - G(0, -q)) / (2 * q), np.ones_like(h)], 1); n /= np.linalg.norm(n, axis=1, keepdims=True); c = mau_dat(ten, X, Y, e, h, n[:, 2]); i = np.arange(N); j = (i + 1) % N; F = [np.stack([np.zeros(N, int), 1 + i, 1 + j], 1)]
    for v in range(len(vong) - 1): p, s = 1 + v * N, 1 + (v + 1) * N; F += [np.stack([p + i, s + i, s + j], 1), np.stack([p + i, s + j, p + j], 1)]
    k.them('VC', np.stack([X, Y, h], 1), np.concatenate(F), n, c)

# ───── Chỗ cây, bụi, đá ─────
class Cho:
    def __init__(s, ten, r): s.ten, s.r, s.ds, s.nhan = ten, r, [], []
    def cao(s, x, y): e, h = HAM[s.ten](np.array([x], float), np.array([y], float)); return float(h[0])
    def bo(s, x, y): return float(HAM[s.ten](np.array([x], float), np.array([y], float))[0][0])
    def dat(s, mau, x, y, ti, chim=.06, xoay=None, bep=1.): s.ds.append({'m': mau, 'p': [round(float(x), 2), round(s.cao(x, y) - chim * ti, 2), round(float(-y), 2)], 's': [round(float(ti * s.r.uniform(.94, 1.06)), 2), round(float(ti * bep), 2), round(float(ti * s.r.uniform(.94, 1.06)), 2)], 'q': int(s.r.uniform(0, 360) if xoay is None else xoay)}); s.nhan.append((x, y, ti))
    def rai(s, maus, n, cach_, ti, dk, vung=(0, 0, 30), chim=.06):
        dem = 0
        for _ in range(5000):
            if dem >= n: break
            a, d = s.r.uniform(0, 2 * pi), vung[2] * np.sqrt(s.r.random()); x, y = vung[0] + d * np.cos(a), vung[1] + d * np.sin(a); e, h = s.bo(x, y), s.cao(x, y)
            if not dk(e, h) or (MON[s.ten] and duong_mon(MON[s.ten], np.array([x]), np.array([y]))[0] < 1.9) or any(np.hypot(x - u, y - v) < cach_ * max(.6, w ** .5) for u, v, w in s.nhan): continue
            s.dat(maus[s.r.integers(len(maus))], x, y, s.r.uniform(*ti), chim); dem += 1
TAN, TRON, PB, DA = ['CayTan1', 'CayTan2', 'CayTan3'], ['CayTron1', 'CayTron2', 'CayTron3'], ['CayPhongBa', 'CayPhongBa2', 'CayBangVuong'], ['DaReu1', 'DaReu2', 'DaReu3']

def co_hoa(k, h, c, ten, n, hat, dk):
    """Cỏ khóm và hoa dại, gộp thành hai lưới"""
    r = np.random.default_rng(hat); dem = 0; cao = lambda x, y: c.cao(x, y)
    while dem < n:
        a, d = r.uniform(0, 2 * pi), 28 * np.sqrt(r.random()); x, y = d * np.cos(a), d * np.sin(a)
        if not dk(c.bo(x, y), c.cao(x, y), x, y) or (MON[ten] and duong_mon(MON[ten], np.array([x]), np.array([y]))[0] < 1.5): continue
        dem += 1; cd.khom_co(k, r, x, y, cao(x, y), r.integers(6, 10), r.uniform(.45, .85), r.uniform(0, .8))
        if r.random() < .16: hoa_to(h, r, x + .3, y + .2, cao)
def hoa_to(h, r, x, y, cao):
    """Khóm hoa đủ to để thấy từ trên ghe"""
    m = cd.HOA_DAI[r.choice(3, p=[.5, .3, .2])] if r.random() < .55 else cd.HOA_BIEN[r.integers(3)]
    for _ in range(r.integers(4, 8)): u, v = x + r.normal(0, .45), y + r.normal(0, .45); cd.dia_hoa(h, np.array([u, v, cao(u, v) + r.uniform(.35, .6)]), (r.normal(0, .3), r.normal(-.35, .3), 1), r.uniform(.13, .2), 5, *m, xoe=.25, ranh=.2, detail=2)

# ───── Cổng đá: hai trụ bắc cầu, rêu ở trên, chân sẫm vì ngập nước ─────
def cong_da(k, x0, y0, goc, ti, r):
    import khoi_min as km
    def f(p):
        q = km.day(p, [((-5.2, 0, -3), 3.0), ((-4.6, .3, 2.6), 2.3), ((-2.2, .2, 6.2), 1.9), ((1.6, -.2, 6.6), 1.7), ((4.4, 0, 3.4), 1.8), ((5.0, .2, -3), 2.7)], .7); q = km.gop(q, km.bau(p, (-5.4, .2, 3.2), (3.0, 2.6, 3.4)), 1.); q = km.gop(q, km.bau(p, (7.4, -1.2, -.6), (1.7, 1.6, 2.2)), .5)
        for a, b, c, w, z in ((1.3, .4, .3, .95, .0), (-.7, 1.1, .5, .8, 1.3), (.4, -1.2, .9, .7, 2.4), (.2, .3, 1.7, .55, .7), (2.6, 1.1, -1.4, .28, .2)): q = q + w * np.abs(((p[..., 0] * a + p[..., 1] * b + p[..., 2] * c) * .22 + z) % 1 - .5)    # mặt vạt phẳng
        return q - .85
    v, q = km.luoi(f, (-10, -5, -3.4), (10.5, 5, 10), .52); e = .25; D = lambda i: f(v + np.eye(3)[i] * e) - f(v - np.eye(3)[i] * e); n = np.stack([D(0), D(1), D(2)], 1); n /= np.linalg.norm(n, axis=1, keepdims=True) + 1e-9
    z = v[:, 2]; s = np.clip(.45 + .4 * n[:, 2] + .035 * z, 0, 1)[:, None]; c = hx('#80705f') * (1 - s) + hx('#d8c09a') * s; vach = nhoe(.35, .5, np.abs((z * .55 + on(v[:, 0] * .3, v[:, 1] * .3, 2) * 1.2) % 1 - .5))[:, None]; c = c * (.86 + .14 * vach); m = (nhoe(.45, .8, n[:, 2]) * nhoe(2, 4.5, z))[:, None]; c = c * (1 - m) + (hx('#7fb24a') * (.85 + .3 * on(v[:, 0], v[:, 1], 6)[:, None])) * m; c = c * (.62 + .38 * nhoe(-.4, 1.1, z))[:, None]
    a = goc; R = np.array([[np.cos(a), -np.sin(a), 0], [np.sin(a), np.cos(a), 0], [0, 0, 1]]); F = np.concatenate([q[:, [0, 1, 2]], q[:, [0, 2, 3]]]); k.them('VC', v @ R.T * ti + (x0, y0, 0), F, n @ R.T, np.clip(c, 0, 1))

# ───── Xác tàu gỗ gác trên cồn: sống tàu, sườn cong, ván còn sót, cột gãy ─────
def xac_tau():
    H = hinh.Hinh('Xac'); T = hinh.T; r = H.r; L = 15.; G1, G2, G3 = '#e2cfb2', '#ffeed2', '#b89f84'
    def mat(t, u):     # t dọc thân 0..1, u từ sống tàu 0 tới be 1
        b = 2.35 * np.sin(pi * min(1, .10 + t * .86)) ** .62 * (1 - .35 * t ** 6); z0 = .9 * abs(2 * t - 1) ** 3.2; z1 = 2.5 + 1.5 * abs(2 * t - .92) ** 2.4; return (t - .5) * L, b * np.sin(u * pi / 2) ** .72, z0 + (z1 - z0) * u ** 1.55
    H.ong([(mat(t, 0), .16, .2) for t in np.linspace(0, 1, 15)], hinh.GO, G3, n=6)
    x, _, z = mat(1, 0); H.ong([((x - .2, 0, z), .17, .2), ((x + .7, 0, z + 1.6), .16, .18), ((x + 1.1, 0, z + 3.4), .12, .14)], hinh.GO, G3, n=6)
    for i in range(17):
        t = .05 + i * .056
        for s in (-1, 1):
            het = r.uniform(.45, 1.06) if not (s < 0 and 5 < i < 12) else r.uniform(.9, 1.12); ds = []
            for u in np.linspace(0, het, 7): a, b, c = mat(t, u); ds.append(((a, s * (b + .03), c), .085 - .02 * u, .11 - .03 * u))
            H.ong(ds, hinh.GO, G2 if r.random() < .5 else G1, n=5)
    for s in (-1, 1):
        for j in range(8):
            u0, u1 = .06 + j * .115, .06 + j * .115 + .104; t = 0.03
            while t < .95:
                dai = r.uniform(.12, .3); bo = .62 if j > 4 else .30 if j > 2 else .12
                if s < 0: bo *= .5
                if r.random() > bo:
                    tt = np.linspace(t, min(.97, t + dai), 4); tren, duoi = [mat(q, u1) for q in tt], [mat(q, u0) for q in tt]; c = r.choice((G1, G2, '#fff3dc', '#c9b294'))
                    for a in range(3): p = [duoi[a], duoi[a + 1], tren[a + 1], tren[a]]; w = [(x, s * (y + .11), z) for x, y, z in p]; H.tam(w if s < 0 else w[::-1], hinh.SAN, c); w = [(x, s * (y + .05), z) for x, y, z in p]; H.tam(w[::-1] if s < 0 else w, hinh.SAN, '#a08a70')
                t += dai + .008
    for t in (.24, .43, .6): a, b, c = mat(t, .72); H.hop(.2, 2 * b + .3, .17, hinh.GO, G1, T(a, 0, c, rx=r.uniform(-.03, .03)))
    for i in range(5): a, b, c = mat(.66 + i * .052, .74); H.hop(.72, 2 * b * .92, .06, hinh.SAN, G2 if i % 2 else '#fff3dc', T(a, 0, c + .2, rz=r.uniform(-.04, .04)))
    H.ong([((-.8, 0, .3), .26, .26), ((-1.3, -.15, 3.2), .23, .23), ((-1.5, -.2, 5.0), .19, .19)], hinh.GO, G1, n=8); H.ong([((-1.9, -1.9, 4.2), .18, .18), ((-3.2, -6.3, .55), .13, .13), ((-3.9, -8.6, -.1), .09, .09)], hinh.GO, G2, n=7); H.ong([((-1.5, -3.4, 3.0), .06, .06), ((-4.4, -4.6, 2.2), .05, .05)], hinh.GO, G1, n=5)
    for x, y, z, a in ((2.4, .7, .75, .3), (3.3, -.5, .7, 1.2)): H.tien([(.26, 0), (.34, .22), (.36, .42), (.34, .62), (.26, .84)], hinh.GO, '#e0b080', T(x, y, z, rx=pi / 2 * .9, rz=a), n=10)
    return H

def dung(ten):
    """Các lưới của một đảo và chỗ cây"""
    r = np.random.default_rng({'DaoLon': 5, 'DaoNho': 9, 'ConCat': 14}[ten]); c = Cho(ten, r); K = {t: Khoi() for t in ('Dat', 'Co', 'Hoa', 'Da')}; dat(K['Dat'], ten); xac = None; bo = lambda e, h: -3 < e < 2.2 and h > -.75
    if ten == 'DaoLon':
        for x, y, t, b in ((-20, 4, 3.6, 1.25), (-17.5, 11, 4.2, 1.35), (-22.5, -4, 2.8, 1.1), (-13, 17.5, 3.4, 1.1), (-15.2, 5, 2.6, 1.3), (-24.5, -12, 2.6, 1), (-20, -17, 2.0, .9), (-27, -7, 2.1, .9), (17, 16, 2.7, 1.1), (21.5, 8, 2.4, 1), (-5, -14.6, 1.5, .9), (15.5, -14.5, 1.7, 1)): c.dat(DA[r.integers(3)], x, y, t, .22, bep=b)
        cong_da(K['Da'], 28.5, -14.5, .5, .92, r)
        for x, y, t in ((36.5, -20, 1.5), (38, -13.5, 1.0), (-31, -17, 1.3)): cd.da(K['Da'], r, (x, y, .5 * t), (3.4 * t, 3.0 * t, 3.6 * t), 2, sac=14, reu=.7)
        c.rai(TAN, 6, 4.4, (.92, 1.18), lambda e, h: e > 9 and h > 4.2, (-8, 9, 11)); c.rai(TRON, 5, 4.2, (.8, 1.02), lambda e, h: e > 8 and h > 2.6, (14, 8, 9)); c.rai(TAN + TRON, 5, 5, (.7, .95), lambda e, h: e > 8.5 and h > 1.7); c.rai(PB, 7, 4.6, (.62, .84), lambda e, h: 4.5 < e < 8.5)
        c.rai(['BuiHoa', 'BuiRam', 'BuiHoa'], 26, 2.1, (1.0, 1.75), lambda e, h: e > 6.2); c.rai(DA, 15, 2.2, (.28, .75), bo, chim=.2); n = 330
    elif ten == 'DaoNho':
        for x, y, t, b in ((-16, -8, 2.4, 1), (-19, -1, 2.9, 1.2), (-15, 10, 3.1, 1.2), (19, 9, 2.5, 1.1), (22, 0, 1.8, .9), (5, 17, 2.2, 1), (-8, -15, 1.5, .9)): c.dat(DA[r.integers(3)], x, y, t, .22, bep=b)
        for x, y, t in ((-27, -13, 1.4), (29, -8, 1.2), (-24, -19, .8)): cd.da(K['Da'], r, (x, y, .5 * t), (3.4 * t, 3.0 * t, 3.4 * t), 2, sac=14, reu=.7)
        c.rai(TAN + TRON[:1], 6, 4.4, (.95, 1.25), lambda e, h: e > 8 and h > 2.4, (-4, 4, 15)); c.rai(TRON, 3, 4.4, (.8, 1.1), lambda e, h: e > 7 and h > 2, (12, 5, 9)); c.rai(PB, 5, 4.6, (.7, .95), lambda e, h: 4.5 < e < 8)
        c.rai(['BuiHoa', 'BuiRam'], 20, 2.1, (1.1, 1.9), lambda e, h: e > 6); c.rai(DA, 10, 2.2, (.3, .8), bo, chim=.2); n = 240
    else:
        SH = [(hx('#c9584f'), hx('#f39a7c')), (hx('#b04f86'), hx('#f09ac0')), (hx('#c98a3f'), hx('#f6cf86'))]
        for x, y, t, m in ((-17, -10, 1.0, 0), (-19.5, -8, .6, 1), (13.5, -14.5, 1.1, None), (16, -13, .65, 0), (10.5, -16, .55, 1), (-27, 6, 1.0, None), (-26, 2.5, .6, 2), (27.5, 12, 1.1, None), (25.5, 17, .7, 0), (3, 29, .9, None), (-6, -3, .5, 1), (4.5, -2, .55, 2), (7, 1, .4, 0)): cd.da(K['Da'], r, (x, y, c.cao(x, y) + .62 * t), (3.2 * t, 2.8 * t, 2.7 * t), 2, mau=None if m is None else SH[m], sac=12)
        c.dat('DaReu1', 22.5, 14, 1.5, .25); c.dat('DaReu3', -22, 9.5, 1.3, .25)
        c.rai(PB, 5, 4.2, (.66, .95), lambda e, h: e > 4.6, (12, 15, 9)); c.rai(PB, 2, 4.2, (.6, .8), lambda e, h: e > 4.4, (-16, 11, 8)); c.rai(['BuiHoa', 'BuiRam'], 17, 2.0, (.9, 1.5), lambda e, h: e > 4.2); c.dat('ThuyenThung', -13.6, 14.2, 1.25, 0, 40); xac = xac_tau(); n = 210
    co_hoa(K['Co'], K['Hoa'], c, ten, n, 3, (lambda e, h, x, y: e > 4.6 and on(np.array([x * .17]), np.array([y * .17]), 31)[0] > .45) if ten == 'ConCat' else (lambda e, h, x, y: e > 7)); return K, c, xac

if __name__ == '__main__':
    chon = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else list(HAM); f = HTK + 'Data/dao-bien-cho.json'; ra = json.load(open(f, encoding='utf-8')) if os.path.exists(f) else {}; ra['_ghiChu'] = 'Chỗ cây, bụi, đá rêu trên các đảo của ba chặng hải trình, tọa độ web quanh tâm đảo. Do Tools/dung-dao-bien.py sinh, không sửa tay.'
    for ten in chon:
        bpy.ops.wm.read_factory_settings(use_empty=True); K, c, xac = dung(ten); dem = {t: k.luoi(t)[1] for t, k in K.items() if k.m}
        if xac: o = xac.xong('Xac'); o.matrix_world = hinh.T(-11.5, -3.2, -.75, rx=.30, ry=-.09, rz=1.12); bpy.context.view_layer.update(); o.data.transform(o.matrix_world); o.matrix_world.identity(); dem['Xac'] = sum(len(p.vertices) - 2 for p in o.data.polygons)
        bpy.ops.export_scene.fbx(filepath=HTK + f'Art/Models/{ten}.fbx', object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', colors_type='LINEAR', bake_anim=False, add_leaf_bones=False); ra[ten] = c.ds; print('[dao]', ten, dem, len(c.ds), 'vật')
    json.dump(ra, open(f, 'w', encoding='utf-8', newline='\n'), ensure_ascii=False, indent=0)
