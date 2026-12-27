# Dựng ba hòn đảo cho các chặng hải trình (1A): DaoLon (đảo cát san hô có vịnh), DaoNho (đảo cát nhỏ), ConCat (cồn cát lưỡi liềm ôm vụng nước, có xác tàu gỗ).
# Sinh ra Art/Models/{DaoLon,DaoNho,ConCat}.fbx (Dat = mặt đất cả phần chìm, Co, Da, Xac) và Data/dao-bien-cho.json (chỗ cây, bụi, đá rêu; DaoBienBuilder.cs dựng thành prefab).
#   "<Blender>/blender.exe" -b --factory-startup -P Tools/dung-dao-bien.py [-- DaoLon DaoNho ConCat] ; thêm XEM=<thư mục> để lưu ảnh xem nhanh
# Cả ba là đảo san hô thấp như Hoàng Sa năm 1836: cát trắng ngà, cỏ thưa, bụi thấp, không đồi, không cây to, không hoa.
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
    doi = (1.1 * chuong(x, y, -9, 9, 9) + .7 * chuong(x, y, 14, 9, 7) + .9 * on(x * .13, y * .13, 5)) * nhoe(3.5, 12, e)
    return e, np.where(e > 0, 1.25 * nhoe(0, 7.5, e) + .02 * e + doi, chim(e))
def dao_nho(x, y):
    a = np.arctan2(y, x); r = np.hypot(x * .86, y * 1.12); e = 25 + 2.6 * np.sin(2 * a + 2.2) + 2 * np.sin(3 * a + .4) + .9 * np.sin(5 * a) - r; e = smin(e, cach(x, y, 14, -26) - 9, 5) + (on(x * .22, y * .22, 8) - .5) * 2.2
    doi = (.9 * chuong(x, y, -7, 5, 9) + .6 * chuong(x, y, 12, 5, 7) + .8 * on(x * .13, y * .13, 6)) * nhoe(3.5, 11, e); return e, np.where(e > 0, 1.2 * nhoe(0, 7.5, e) + .02 * e + doi, chim(e))
def con_cat(x, y):
    a = np.arctan2(y - 3, x); r = np.hypot(x, y - 3); xa = np.abs((a + 1.95 + pi) % (2 * pi) - pi); day = nhoe(.42, 1.7, xa); w = 1.5 + 8.2 * day * (.82 + .18 * np.sin(3 * a + 1)); w = np.where(xa < .42, 1.5 - (.42 - xa) * 14, w)
    e = w - np.abs(r - 18.5 - 1.2 * np.sin(2 * a)) + (on(x * .24, y * .24, 4) - .5) * 2; trong = nhoe(20, 16, r); e = smax(e, 3.2 - cach(x, y, -3, 5), 2)
    vung = np.maximum(chim(e), -1.75 - .5 * on(x * .2, y * .2, 9)); ngoai = chim(e); doi = (1.5 * nhoe(2.5, 7, e) * (.55 + .9 * on(x * .16, y * .16, 2)) + .8 * chuong(x, y, 13, 15, 6)) * nhoe(1.5, 6, e)
    return e, np.where(e > 0, .95 * nhoe(0, 6, e) + doi, vung * trong + ngoai * (1 - trong))
HAM = {'DaoLon': dao_lon, 'DaoNho': dao_nho, 'ConCat': con_cat}

# ───── Màu mặt đất ─────
SAU, RAN, NONG, UOT, KHO, DAM = hx('#5f8088'), hx('#a9b58a'), hx('#ecd9a6'), hx('#d0ba9b'), hx('#f7ecd2'), hx('#ecdcb9')
CO0, CO1, CO2 = hx('#cdb863'), hx('#a5ba62'), hx('#8aa852'); SAN = [hx(c) for c in ('#d9795f', '#c9638a', '#8fae6f', '#e0a95a', '#7f93b8')]
def mau_dat(ten, x, y, e, h, nz):
    tr = lambda a, b, k: a * (1 - k[..., None]) + b * k[..., None]; n, n2 = on(x * .3, y * .3, 11), on(x * .8, y * .8, 12)
    c = tr(np.broadcast_to(SAU, (*x.shape, 3)), NONG, nhoe(-7.5, -.6, h)); ran = nhoe(.52, .68, on(x * .19, y * .19, 21)) * nhoe(-.5, -1.1, h) * nhoe(-9, -5, h); loai = (on(x * .07, y * .07, 22) * 9.9).astype(int) % 5; c = tr(c, np.array(SAN)[loai], ran * .85); c = tr(c, RAN, nhoe(.55, .75, n2) * nhoe(-.6, -2, h) * .5)
    c = tr(c, UOT, nhoe(-.25, .02, h)); kho = tr(np.broadcast_to(KHO, c.shape), DAM, nhoe(.35, .75, n) * .7); c = tr(c, kho, nhoe(.18, .5, h + (n - .5) * .12))
    mep = e + (n - .5) * 4.5 + (n2 - .5) * 1.6; g = nhoe(5.2, 6.4, mep) * nhoe(*((.42, .56) if ten == 'ConCat' else (.60, .70)), on(x * .17, y * .17, 31))
    lam = tr(np.broadcast_to(CO1, c.shape), CO2, nhoe(.42, .72, on(x * .16, y * .16, 13))); lam = tr(lam, CO0, nhoe(9.5, 6.4, mep) * .8); c = tr(c, lam * (.93 + .14 * n2)[..., None], g)
    if MON[ten]: d = duong_mon(MON[ten], x, y) + (n2 - .5) * .9; c = tr(c, DAM * .97, nhoe(1.35, .75, d) * nhoe(.3, 1, h))
    return np.clip(c * (.96 + .08 * n2)[..., None], 0, 1)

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
PB, DA = ['CayPhongBa', 'CayPhongBa2'], ['DaReu1', 'DaReu2', 'DaReu3']

def co_thua(k, c, ten, n, hat, dk):
    """Khóm cỏ thấp trên mảng cỏ thưa"""
    r = np.random.default_rng(hat); dem = 0; cao = lambda x, y: c.cao(x, y)
    while dem < n:
        a, d = r.uniform(0, 2 * pi), 28 * np.sqrt(r.random()); x, y = d * np.cos(a), d * np.sin(a)
        if not dk(c.bo(x, y), c.cao(x, y), x, y) or (MON[ten] and duong_mon(MON[ten], np.array([x]), np.array([y]))[0] < 1.5): continue
        dem += 1; cd.khom_co(k, r, x, y, cao(x, y), r.integers(6, 10), r.uniform(.3, .55), r.uniform(.3, 1))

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
    r = np.random.default_rng({'DaoLon': 5, 'DaoNho': 9, 'ConCat': 14}[ten]); c = Cho(ten, r); K = {t: Khoi() for t in ('Dat', 'Co', 'Da')}; dat(K['Dat'], ten); xac = None; bo = lambda e, h: -3 < e < 2.2 and h > -.75
    if ten in ('DaoLon', 'DaoNho'):
        # Tảng san hô chết ở mép nước, bụi thấp mọc cụm trên chỗ cao
        for x, y, t in ((-22, -4, .8), (-24.5, -12, .7), (21.5, 8, .8), (15.5, -14.5, .6)) if ten == 'DaoLon' else ((-19, -4, .8), (21, 2, .7), (5, 19, .6)): c.dat(DA[r.integers(3)], x, y, t, .3)
        c.rai(DA, 9, 2.2, (.22, .5), bo, chim=.25); c.rai(['BuiRam'], 20 if ten == 'DaoLon' else 14, 1.7, (.7, 1.25), lambda e, h: e > 6.2); c.rai(PB, 3, 5, (.24, .34), lambda e, h: e > 7); n = 150 if ten == 'DaoLon' else 110
    else:
        SH = [(hx('#c9584f'), hx('#f39a7c')), (hx('#b04f86'), hx('#f09ac0')), (hx('#c98a3f'), hx('#f6cf86'))]
        for x, y, t, m in ((-17, -10, 1.0, 0), (-19.5, -8, .6, 1), (13.5, -14.5, 1.1, None), (16, -13, .65, 0), (10.5, -16, .55, 1), (-27, 6, 1.0, None), (-26, 2.5, .6, 2), (27.5, 12, 1.1, None), (25.5, 17, .7, 0), (3, 29, .9, None), (-6, -3, .5, 1), (4.5, -2, .55, 2), (7, 1, .4, 0)): cd.da(K['Da'], r, (x, y, c.cao(x, y) + .62 * t), (3.2 * t, 2.8 * t, 2.7 * t), 2, mau=None if m is None else SH[m], sac=12)
        c.dat('DaReu1', 22.5, 14, 1.5, .25); c.dat('DaReu3', -22, 9.5, 1.3, .25)
        c.rai(PB, 2, 4.2, (.24, .34), lambda e, h: e > 4.6, (12, 15, 9)); c.rai(['BuiRam'], 14, 2.0, (.7, 1.2), lambda e, h: e > 4.2); c.dat('ThuyenThung', -13.6, 14.2, 1.25, 0, 40); xac = xac_tau(); n = 210
    co_thua(K['Co'], c, ten, n, 3, lambda e, h, x, y: e > 4.6 and on(np.array([x * .17]), np.array([y * .17]), 31)[0] > (.45 if ten == 'ConCat' else .64)); return K, c, xac

if __name__ == '__main__':
    chon = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else list(HAM); f = HTK + 'Data/dao-bien-cho.json'; ra = json.load(open(f, encoding='utf-8')) if os.path.exists(f) else {}; ra['_ghiChu'] = 'Chỗ cây, bụi, đá rêu trên các đảo của ba chặng hải trình, tọa độ web quanh tâm đảo. Do Tools/dung-dao-bien.py sinh, không sửa tay.'
    for ten in chon:
        bpy.ops.wm.read_factory_settings(use_empty=True); K, c, xac = dung(ten); dem = {t: k.luoi(t)[1] for t, k in K.items() if k.m}
        if xac: o = xac.xong('Xac'); o.matrix_world = hinh.T(-11.5, -3.2, -.75, rx=.30, ry=-.09, rz=1.12); bpy.context.view_layer.update(); o.data.transform(o.matrix_world); o.matrix_world.identity(); dem['Xac'] = sum(len(p.vertices) - 2 for p in o.data.polygons)
        bpy.ops.export_scene.fbx(filepath=HTK + f'Art/Models/{ten}.fbx', object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', colors_type='LINEAR', bake_anim=False, add_leaf_bones=False); ra[ten] = c.ds; print('[dao]', ten, dem, len(c.ds), 'vật')
    json.dump(ra, open(f, 'w', encoding='utf-8', newline='\n'), ensure_ascii=False, indent=0)
