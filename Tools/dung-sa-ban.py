# Dựng sa bàn theo bản đồ thật: núi và bờ biển từ ô độ cao, rạn và đảo Hoàng Sa, Trường Sa từ OpenStreetMap.
#   python Tools/lay-ban-do.py
#   "<Blender>/blender.exe" -b --factory-startup -P Tools/dung-sa-ban.py
# Sinh ra: Art/Models/SaBanDat.fbx, Art/Textures/T_SaBanBien.png (khoảng cách), T_SaBanDay.png (đáy biển), Data/sa-ban.json (chỗ đứng của đảo, công trình).
# Toạ độ sa bàn: x sang đông, z xuống nam, mặt biển SEA. Vị trí theo tỉ lệ thật, trừ hai chỗ phóng cho nhìn được:
#   Hoàng Sa phóng PHONG lần quanh tâm quần đảo (nhóm Lưỡi Liềm thêm PHONG_LL lần); đảo nổi và rạn nhỏ vẽ to hơn thật.
import json, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, numpy as np
from khoi import Khoi, ghi_png, hx, nhoe, xuat
import importlib; cay = importlib.import_module('dung-cay')
GOC = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'); GIS, ART, DATA = GOC + '/Temp/gis/', GOC + '/Assets/HaiTrinhKy/Art/', GOC + '/Assets/HaiTrinhKy/Data/'
SEA, HALF, N = .1, 4., 1024; R = np.random.default_rng(1836)
PHONG, PHONG_LL, PHONG_TS = 2.6, 1.95, 2.3; HS0, HS_TAM = np.array([112.03, 16.45]), np.array([.75, -2.6]); LL0 = np.array([111.64, 16.505])
TI = np.array([.62, -.75])                       # đơn vị sa bàn cho mỗi độ (kinh, vĩ), như phép chiếu của bản web
thuong = lambda p: (np.asarray(p, float) - [111, 12.6]) * TI
def hs(p):
    p = np.asarray(p, float); g = p.copy(); ll = (p[..., 0] > 111.47) & (p[..., 0] < 111.80) & (p[..., 1] > 16.40) & (p[..., 1] < 16.63); g[ll] = LL0 + (p[ll] - LL0) * PHONG_LL; return (g - HS0) * TI * PHONG + HS_TAM

# ---------- Độ cao, độ sâu thật ----------
def doc_o():
    ra = np.zeros((5 * 256, 6 * 256))
    for x in range(6):
        for y in range(5):
            i = bpy.data.images.load(os.path.abspath(f'{GIS}t_7_{100 + x}_{57 + y}.png')); i.colorspace_settings.name = 'Non-Color'; a = np.empty(256 * 256 * 4, np.float32); i.pixels.foreach_get(a)
            a = np.round(a.reshape(256, 256, 4)[::-1] * 255); ra[y * 256:y * 256 + 256, x * 256:x * 256 + 256] = a[..., 0] * 256 + a[..., 1] + a[..., 2] / 256 - 32768
    return ra
def lam_min(a, k):
    for _ in range(k):
        for t in (0, 1): p = np.take(a, np.r_[0, range(a.shape[t] - 1)], t); s = np.take(a, np.r_[range(1, a.shape[t]), a.shape[t] - 1], t); a = (p + 2 * a + s) / 4
    return a
def mau(a, u, v):
    """Lấy mẫu song tuyến tại cột u, hàng v"""
    u, v = np.clip(u, 0, a.shape[1] - 1.001), np.clip(v, 0, a.shape[0] - 1.001); i, j = u.astype(int), v.astype(int); f, g = u - i, v - j; return (a[j, i] * (1 - f) + a[j, i + 1] * f) * (1 - g) + (a[j + 1, i] * (1 - f) + a[j + 1, i + 1] * f) * g
CAO = doc_o()
def do_cao(lon, lat, a=CAO): return mau(a, ((lon + 180) / 360 * 128 - 100) * 256 - .5, ((1 - np.arcsinh(np.tan(np.radians(lat))) / np.pi) / 2 * 128 - 57) * 256 - .5)
def nhieu(x, z, co, hat=0):
    """Nhiễu mượt 0..1"""
    b = np.random.default_rng(hat).random((64, 64)); u, v = np.asarray(x) / co % 63, np.asarray(z) / co % 63; i, j = u.astype(int), v.astype(int); f, g = nhoe(0, 1, u - i), nhoe(0, 1, v - j); return (b[j, i] * (1 - f) + b[j, (i + 1) % 63] * f) * (1 - g) + (b[(j + 1) % 63, i] * (1 - f) + b[(j + 1) % 63, (i + 1) % 63] * f) * g

# ---------- Đường viền ----------
def cach(x, z, S):
    """Khoảng cách có dấu tới các đoạn S (n,4): dương là ở trong (đếm chẵn lẻ nên vành có lỗ vẫn đúng)"""
    P = np.stack([x.ravel(), z.ravel()], 1); ra = np.empty(len(P)); k = max(1, 4_000_000 // len(S))
    for i in range(0, len(P), k):
        p = P[i:i + k, None]; a, b = S[None, :, :2], S[None, :, 2:]; d = b - a; t = np.clip(((p - a) * d).sum(2) / ((d * d).sum(2) + 1e-18), 0, 1); m = np.sqrt((((a + d * t[..., None]) - p) ** 2).sum(2).min(1))
        cat = (a[..., 1] > p[..., 1]) != (b[..., 1] > p[..., 1]); xx = a[..., 0] + (p[..., 1] - a[..., 1]) * d[..., 0] / np.where(d[..., 1] == 0, 1e-18, d[..., 1]); ra[i:i + k] = m * np.where((cat & (p[..., 0] < xx)).sum(1) % 2, 1, -1)
    return ra.reshape(x.shape)
def doan(vong): v = np.asarray(vong); return np.c_[v, np.roll(v, -1, 0)]
def thua(v, eps):
    """Bỏ bớt điểm gần thẳng hàng (Douglas–Peucker)"""
    giu = np.zeros(len(v), bool); giu[[0, -1]] = True; ng = [(0, len(v) - 1)]
    while ng:
        a, b = ng.pop()
        if b - a < 2: continue
        d = v[b] - v[a]; q = v[a + 1:b] - v[a]; t = np.clip((q @ d) / (d @ d + 1e-18), 0, 1); e = np.linalg.norm(q - t[:, None] * d, axis=1); i = e.argmax()
        if e[i] > eps: giu[a + 1 + i] = True; ng += [(a, a + 1 + i), (a + 1 + i, b)]
    return v[giu]

def bo_bien():
    """Đường bờ đất liền từ độ cao, đi từ mép bắc xuống Cà Mau rồi vòng lên mép tây"""
    b = .02; gx, gz = np.arange(-4.3, -.5, b), np.arange(-4.3, 3.6, b); X, Z = np.meshgrid(gx, gz); D = lam_min(CAO, 2); dat = do_cao(X / TI[0] + 111, Z / TI[1] + 12.6, D) > .6
    dat[(X < -3.2) & (Z > 1.9) & (X < -3.9)] = False; mang = np.zeros_like(dat); mang[0, 0] = True
    while True:
        m = mang.copy(); m[1:] |= mang[:-1]; m[:-1] |= mang[1:]; m[:, 1:] |= mang[:, :-1]; m[:, :-1] |= mang[:, 1:]; m &= dat
        if (m == mang).all(): break
        mang = m
    ke, vao = {}, {}
    for j, i in np.argwhere(mang):
        for dj, di, p, q in ((-1, 0, (i, j), (i + 1, j)), (0, 1, (i + 1, j), (i + 1, j + 1)), (1, 0, (i + 1, j + 1), (i, j + 1)), (0, -1, (i, j + 1), (i, j))):
            J, I = j + dj, i + di
            if 0 <= J < mang.shape[0] and 0 <= I < mang.shape[1] and not mang[J, I]: ke.setdefault(p, []).append(q); vao[q] = vao.get(q, 0) + 1
    dau = [p for p in ke if len(ke[p]) > vao.get(p, 0)]; tot = []
    for d in dau:
        v = [d]
        while ke.get(v[-1]): v.append(ke[v[-1]].pop())
        if len(v) > len(tot): tot = v
    v = np.array(tot, float) * b + [gx[0] - b / 2, gz[0] - b / 2]
    for _ in range(5): v[1:-1] = (v[:-2] + 2 * v[1:-1] + v[2:]) / 4
    v = thua(v, .006); return v if v[0, 1] < v[-1, 1] else v[::-1]
BO = bo_bien(); DAT = np.r_[BO, [[-4.3, BO[-1, 1]], [-4.3, -4.3], [BO[0, 0], -4.3]]]
print(f'[bo] {len(BO)} điểm, từ {BO[0].round(2)} tới {BO[-1].round(2)}, Cà Mau {BO[BO[:, 1].argmax()].round(2)}')

def doc_osm(ten):
    ra = []
    for e in json.load(open(GIS + ten + '.json', encoding='utf-8'))['elements']:
        if e['type'] == 'node': continue
        t = e.get('tags', {}); w = [e] if e['type'] == 'way' else [m for m in e['members'] if m['type'] == 'way' and m.get('geometry')]; S = []
        for m in w:
            v = np.array([(p['lon'], p['lat']) for p in m['geometry'] if p])
            if len(v) > 2: v = thua(v, .0004) if not np.allclose(v[0], v[-1]) else np.r_[thua(v[:len(v) // 2 + 1], .0004), thua(v[len(v) // 2:], .0004)[1:]]
            if len(v) > 1: S.append(np.c_[v[:-1], v[1:]])
        if S: ra.append(dict(id=e['type'][0] + str(e['id']), con={'w' + str(m.get('ref')) for m in w}, ten=next((t[k] for k in ('name:vi', 'name:en', 'name') if k in t), ''), ran=t.get('natural') == 'reef', S=np.concatenate(S)))
    return ra
OSM = {t: doc_osm(t) for t in ('hs', 'ts')}
# Rạn nhô lên mặt nước lúc triều xuống; còn lại là bãi ngầm, chỉ vẽ mảng nước nông
NOI = {'hs': {'w181126483', 'w39459320', 'w39459203', 'w159002361', 'r19969371', 'r4812934', 'r11169306', 'r11516599', 'r16610828', 'r14548917', 'r18103445', 'r19122386', 'r19110786'}, 'ts': {'r8007976', 'r8007973', 'r5220687', 'r8007970', 'r20034307', 'r10745031', 'r20053632', 'r14339564', 'r4681493', 'r8007978', 'w1021966631', 'w159002379', 'r4680473'}}
def la_noi(t, f): n = f['ten'].lower(); return f['id'] in NOI[t] or (n.startswith(('đá ', 'đảo ', 'rạn ')) and f['ran'])
def tam_cua(S): return (S[:, :2].min(0) + S[:, :2].max(0)) / 2
ran, bai = [], []
for t in OSM:
    con = set().union(*[f['con'] for f in OSM[t] if f['ran'] and f['id'][0] == 'r'])
    for f in OSM[t]:
        if not f['ran'] or f['id'] in con and f['id'] not in NOI[t]: continue
        S, c = f['S'], tam_cua(f['S']); noi = la_noi(t, f)
        if t == 'hs': B = np.c_[hs(S[:, :2]), hs(S[:, 2:])]
        else: k = PHONG_TS if noi and np.ptp(S[:, :2], 0).max() < .2 else 1; B = np.c_[thuong(c + (S[:, :2] - c) * k), thuong(c + (S[:, 2:] - c) * k)]
        (ran if noi else bai).append(B)
print(f'[ran] {len(ran)} rạn nổi, {len(bai)} bãi ngầm')

# ---------- Đảo nổi: (mã, kinh, vĩ, bán kính vẽ, mã OSM lấy dáng, nhích thêm) ----------
DAO = [('hoang-sa', 111.607, 16.533, .108, 'w50548010', (0, 0)), ('huu-nhat', 111.586, 16.506, .038, 'w50548004', (-.05, .035)), ('quang-anh', 111.507, 16.447, .046, 'r19123019', (0, 0)), ('duy-mong', 111.742, 16.463, .04, 'w50548005', (.02, 0)), ('quang-hoa', 111.708, 16.453, .044, 'r7250845', (-.01, .01)),
       ('phu-lam', 112.341, 16.834, .1, 'r7434587', (0, 0)), ('dao-cay', 112.27, 16.978, .042, 'w14235277', (-.02, 0)), ('dao-bac', 112.318, 16.958, .036, 'r11201625', (0, 0)), ('tri-ton', 111.203, 15.785, .042, 'w14235138', (0, 0)),
       ('', 112.334, 16.942, .024, 'r11201627', (.03, .01)), ('', 111.673, 16.575, .03, 'w795081113', (0, 0)), ('', 111.705, 16.58, .02, 'w50548012', (0, 0)), ('', 112.73, 16.667, .056, 'r4812933', (0, 0)), ('', 112.212, 16.978, .024, 'w759111371', (0, 0)), ('', 111.762, 16.056, .024, 'w14235204', (0, 0)),
       ('song-tu-tay', 114.331, 11.429, .058, 'w238275873', (-.01, .02)), ('', 114.355, 11.453, .036, 'w332539799', (.045, -.035)), ('son-ca', 114.48, 10.376, .044, 'w1190948449', (.03, 0)), ('nam-yet', 114.359, 10.181, .054, 'r16219385', (0, .01)), ('sinh-ton', 114.329, 9.886, .054, None, (0, 0)), ('truong-sa-lon', 111.92, 8.645, .108, 'r7910282', (0, 0)),
       ('', 114.365, 10.376, .042, 'r6262405', (-.03, -.01)), ('', 114.284, 11.053, .046, 'r12651740', (0, 0)), ('', 114.423, 10.667, .034, 'w525384185', (0, 0)), ('', 115.02, 10.734, .034, None, (0, 0)), ('', 112.925, 7.892, .034, None, (0, 0)), ('', 114.564, 9.904, .03, 'w1489841497', (0, 0)), ('', 112.35, 8.93, .036, 'w244139917', (0, 0)), ('', 113.703, 8.972, .034, None, (0, 0))]
VEN = [('ly-son', 109.12, 15.38, .085, (0, 0)), ('con-dao', 106.6, 8.68, .1, (0, 0)), ('', 108.94, 10.52, .045, (0, 0))]
def dang(ma, hat, r):
    """Viền đảo quanh gốc 0, bán kính trung bình r. Có dáng thật thì dùng (không cho dẹt quá 1,5 lần để đủ chỗ đặt vật)"""
    g = np.random.default_rng(hat); a = np.arange(40) * 2 * np.pi / 40
    if ma:
        S = next(f['S'] for t in OSM for f in OSM[t] if f['id'] == ma); P = np.r_[S[:, :2], S[:, 2:]] * TI; P = P - (P.min(0) + P.max(0)) / 2; w, V = np.linalg.eigh(np.cov(P.T)); Q = P @ V; k = np.ptp(Q, 0); Q *= [max(1, k[1] / 1.5 / max(k[0], 1e-9)), 1]; P = Q @ V.T
        g2 = np.arctan2(P[:, 1], P[:, 0]); q = np.linalg.norm(P, axis=1); b = np.array([q[np.abs((g2 - x + np.pi) % (2 * np.pi) - np.pi) < .3].max(initial=0) for x in a]); b = np.where(b > 0, b, b[b > 0].mean()); b = (np.roll(b, 1) + 2 * b + np.roll(b, -1)) / 4
    else: b = 1 + .16 * np.sin(2 * a + g.random() * 6) + .1 * np.sin(3 * a + g.random() * 6) + .05 * np.sin(5 * a + g.random() * 6)
    b = b / np.sqrt((b * b).mean()) * r; return np.c_[np.cos(a) * b, np.sin(a) * b]
dao = []
for i, (id, lon, lat, r, ma, nh) in enumerate(DAO): c = (hs if lat > 14 else thuong)([lon, lat]) + nh; dao.append(dict(id=id, c=c, r=r, V=dang(ma, i, r) + c, cao=.017 + r * .15, ven=False))
for i, (id, lon, lat, r, nh) in enumerate(VEN): c = thuong([lon, lat]) + nh; dao.append(dict(id=id, c=c, r=r, V=dang(None, 90 + i, r) + c, cao=.05 + r * .5, ven=True))
D = {d['id']: d for d in dao if d['id']}

# ---------- Ảnh số liệu cho mặt nước ----------
g = (np.arange(N) + .5) / N * 8 - 4; X, Z = np.meshgrid(g, g); dBo = -cach(X, Z, doan(DAT)); dBo = np.maximum(dBo, 0)
bo = np.c_[BO[:-1], BO[1:]]; trong = dBo <= 0; k4 = 4; dc = np.abs(cach(X[::k4, ::k4], Z[::k4, ::k4], bo)); dCoast = np.where(trong, 0, np.minimum(9, mau(dc, (np.arange(N) / k4)[None].repeat(N, 0), (np.arange(N) / k4)[:, None].repeat(N, 1)))); dCoast = np.where(trong, 0, np.minimum(dCoast, np.where(dBo < .3, dBo, 9)))
def gop(ds, F, le, dau):
    """Lấy khoảng cách có dấu lớn nhất của nhiều hình, chỉ tính quanh từng hình"""
    for S in ds:
        a, b = np.minimum(S[:, :2], S[:, 2:]).min(0) - le, np.maximum(S[:, :2], S[:, 2:]).max(0) + le; i0, j0 = np.clip(((a + 4) / 8 * N).astype(int), 0, N); i1, j1 = np.clip(((b + 4) / 8 * N).astype(int) + 1, 0, N)
        if i1 > i0 and j1 > j0: w = np.s_[j0:j1, i0:i1]; F[w] = np.maximum(F[w], cach(X[w], Z[w], S))
    return F
sRan = gop(ran, np.full((N, N), -.36), .3, 1); sBai = gop(bai, np.full((N, N), -.5), .2, 1); sDao = gop([doan(d['V']) for d in dao], np.full((N, N), -.62), .6, 1)
dLand = np.minimum(dBo, np.maximum(-sDao, 0)); dReef = np.minimum(np.maximum(-sRan, 0), dLand)
# Đáy biển: độ sâu thật, vùng Hoàng Sa lấy theo phép phóng; rồi nâng lên quanh bờ, đảo, rạn, bãi ngầm
Y = lam_min(CAO, 9); e1 = do_cao(X / TI[0] + 111, Z / TI[1] + 12.6, Y); q = (np.stack([X, Z], 2) - HS_TAM) / (TI * PHONG) + HS0; e2 = do_cao(q[..., 0], q[..., 1], Y)
tr = nhoe(1.75, 1.2, np.hypot((X - HS_TAM[0]) * .9, Z - HS_TAM[1])); e = e1 * (1 - tr) + e2 * tr; sau = np.clip(-e, 0, 4500) / 4500; day = .16 + .84 * nhoe(0, .26, sau) ** .42
day = np.minimum(day, .06 + 1.5 * dBo); day = np.minimum(day, np.where(sBai > 0, .40, .40 + .6 * nhoe(0, .11, -sBai)))
day = np.minimum(day, .12 + .88 * nhoe(0, .19, dReef) ** .7); day = np.minimum(day, .02 + .98 * nhoe(-.01, .17, np.maximum(-sDao, 0)) ** .85)
def doc_nang(e): a, b = np.gradient(lam_min(-e, 5) / 4500, 8 / N); return (b * .75 + a * .5)
noi = np.clip(.5 - (doc_nang(e1) * (1 - tr) + doc_nang(e2) * tr) * .24, 0, 1)     # sườn dốc đáy biển sáng tối theo hướng nắng
phu = nhoe(-.012, .008, sRan) * (1 - .62 * nhoe(.03, .1, sRan))                               # rạn: đậm ở vành, lòng hồ nhạt
anh = lambda *k: np.stack(k, 2)
ghi_png(ART + 'Textures/T_SaBanBien.png', anh(np.clip(dLand / .6, 0, 1), np.clip(dCoast / 4.5, 0, 1), np.clip(dReef / .35, 0, 1), nhoe(.03, .1, sRan)))
ghi_png(ART + 'Textures/T_SaBanDay.png', anh(day, noi, phu, np.ones((N, N))))
print('[anh] xong')

# ---------- Lưới ----------
K = Khoi(); mix = lambda a, b, t: a + (b - a) * np.asarray(t)[..., None]
def luoi_cao(X, Z, H, C, giu, chu=None):
    """Lưới ô vuông theo độ cao H; giu = đỉnh được giữ (ô nào có đỉnh giữ thì vẽ)"""
    h, w = H.shape; b = X[0, 1] - X[0, 0]; hz, hx_ = np.gradient(H, b); Nn = np.stack([-hx_, hz, np.ones_like(H)], 2).reshape(-1, 3); i = np.arange(h * w).reshape(h, w); a, b_, c, d = i[:-1, :-1], i[:-1, 1:], i[1:, 1:], i[1:, :-1]
    o = giu[:-1, :-1] | giu[:-1, 1:] | giu[1:, 1:] | giu[1:, :-1]; ch = np.abs(H[:-1, :-1] - H[1:, 1:]) < np.abs(H[:-1, 1:] - H[1:, :-1]); F = []
    for m, t in ((o & ch, ((a, c, b_), (a, d, c))), (o & ~ch, ((a, d, b_), (b_, d, c)))): F += [np.stack([x[m] for x in y], 1) for y in t]
    F = np.concatenate(F); dung, G = np.unique(F, return_inverse=True); V = np.stack([X, -Z, H], 2).reshape(-1, 3); K.them('VC', V[dung], G.reshape(-1, 3), Nn[dung], np.clip(C.reshape(-1, 3), 0, 1)[dung])
def o_luoi(a, b, buoc): return np.meshgrid(np.arange(a[0], b[0] + buoc / 2, buoc), np.arange(a[1], b[1] + buoc / 2, buoc))
CAT, CAT_UOT = hx('#f7e6b8'), hx('#d9b981')

# Đất liền
X1, Z1 = o_luoi((-4, -4), (BO[:, 0].max() + .06, BO[:, 1].max() + .08), .025); d1 = cach(X1, Z1, doan(DAT)); m1 = np.maximum(do_cao(X1 / TI[0] + 111, Z1 / TI[1] + 12.6, lam_min(CAO, 4)), 0)
nui = .47 * (m1 / 2400) ** .82; H1 = SEA + np.where(d1 < 0, np.maximum(d1 * 1.6, -.07), .034 * nhoe(0, .035, d1) + nui * nhoe(.005, .09, d1) + .004 * nhieu(X1, Z1, .05, 3) * nhoe(.03, .06, d1)); H1[d1 < -.045] = SEA - .07
hz, hxx = np.gradient(H1, .025); doc = np.hypot(hz, hxx); n1, n2 = nhieu(X1, Z1, .11, 1), nhieu(X1, Z1, .032, 2); lom = H1 - lam_min(H1, 6)
ruong = np.where((np.floor(X1 / .062 + n1 * 2.4) + np.floor(Z1 / .045 + n1 * 3)) % 3 == 0, .0, np.where((np.floor(X1 / .062 + n1 * 2.4) + 2 * np.floor(Z1 / .045 + n1 * 3)) % 3 == 1, 1., .5))
C1 = mix(hx('#a8c257'), hx('#dccb62'), ruong * .75 + .15 * n2); C1 = mix(C1, mix(hx('#6fa04c'), hx('#8db555'), n2), nhoe(18, 120, m1 + 60 * (n1 - .5))); C1 = mix(C1, mix(hx('#2f7a4d'), hx('#559a52'), n2), nhoe(130, 420, m1 + 160 * (n1 - .5)))
C1 = mix(C1, mix(hx('#2c6b58'), hx('#438a68'), n2), nhoe(700, 1200, m1)); C1 = mix(C1, hx('#b9b48e'), nhoe(1500, 2100, m1 + 300 * n2) * .75); C1 = mix(C1, hx('#8d7a58'), nhoe(.75, 1.5, doc) * .55); C1 = C1 * (1 + np.clip(lom * 9, -.28, .3))[..., None]
C1 = mix(C1, CAT, nhoe(.04, .016, d1)); C1 = mix(C1, CAT_UOT, nhoe(.012, -.004, d1)); luoi_cao(X1, Z1, H1, C1, d1 > -.05)
# Vách đất và nước ở mép khung
def vach(ds, ht, mau_, n):
    ds = np.asarray(ds, float); m = len(ds); V = np.r_[np.c_[ds[:, 0], -ds[:, 1], ht], np.c_[ds[:, 0], -ds[:, 1], np.full(m, SEA - .17)]]; F = [f for i in range(m - 1) for f in ((i, i + m, i + 1), (i + 1, i + m, i + m + 1))]; K.them('VC', V, F, np.tile(n, (2 * m, 1)), np.r_[np.tile(mau_, (m, 1)), np.tile(mau_ * .62, (m, 1))])
for canh, x, z, h, d, n in (('t', X1[:, 0], Z1[:, 0], H1[:, 0], d1[:, 0], (-1, 0, 0)), ('b', X1[0], Z1[0], H1[0], d1[0], (0, 1, 0))):
    o = np.flatnonzero(d > -.012); vach(np.c_[x[o], z[o]] if canh == 't' else np.c_[x[o], z[o]][::-1], h[o] if canh == 't' else h[o][::-1], hx('#b97b4f'), n)
    if canh == 't': w = z[o].max(); vach([(-4, w), (-4, max(w, 2.06))], [SEA, SEA], hx('#2b8f96'), n)

# Đảo
P_DAO = {}
for i, d in enumerate(dao):
    r, c = d['r'], d['c']; b = min(.0075, r / 7); le = .035 + r * .25; a, e_ = d['V'].min(0) - le, d['V'].max(0) + le; x, z = o_luoi(a, e_, b); s = cach(x, z, doan(d['V'])); n1, n2 = nhieu(x, z, .035, i), nhieu(x, z, .012, i + 50); t = s / r; ct = d['cao']
    m = .22 + .1 * (n1 - .5); H = SEA + np.where(s < 0, np.maximum(s * .9, -.06), .02 * nhoe(0, .02, s) + (ct - .02) * nhoe(m, m + .3, t))
    if d['ven']: H = H + nhoe(.3, 1, t) * r * (.9 + .5 * n1)          # Lý Sơn, Côn Đảo có núi
    else: H = H + .003 * (n2 - .5) * nhoe(0, .1, t)
    co = mix(hx('#6fa53f'), hx('#b9cf5e'), n1 * .6 + n2 * .4); C = mix(CAT * (.96 + .06 * n2[..., None]), hx('#4c8a45'), nhoe(m - .02, m + .06, t)); C = mix(C, co, nhoe(m + .1, m + .22, t)); C = mix(C, CAT_UOT, nhoe(.008, -.006, s)); C = mix(C, hx('#9fd9c4'), nhoe(-.008, -.03, s))
    luoi_cao(x, z, H, C, s > -.034); P_DAO[d['id'] or i] = SEA + ct
# Rạn: vành san hô nhô lên từng mảng
gb = .0095; gx_ = np.arange(-1, 4, gb); xr, zr = np.meshgrid(gx_, np.arange(-4, 4, gb)); lay = lambda F: mau(F, (xr + 4) / 8 * N - .5, (zr + 4) / 8 * N - .5); s, sd = lay(sRan), lay(sDao); n1, n2 = nhieu(xr, zr, .045, 7), nhieu(xr, zr, .016, 8)
vanh = nhoe(-.006, .009, s) * nhoe(.075, .03, s); H = SEA - .03 + vanh * (.016 + .034 * n1 * .6 + .034 * n2 * .5); H = np.where(s > .06, np.maximum(H, SEA - .03 + .036 * nhoe(.62, .85, n1) * n2), H); H = np.where(sd > -.012, SEA - .03, H)
C = mix(hx('#efd9a6'), hx('#d99a72'), nhoe(.45, .8, n2)); C = mix(C, hx('#c66d63'), nhoe(.72, .9, nhieu(xr, zr, .02, 9)) * .8); C = mix(hx('#79cfc0'), C, nhoe(SEA - .004, SEA + .006, H)); giu = H > SEA - .006; giu[:, [0, -1]] = False; giu[[0, -1]] = False; luoi_cao(xr, zr, H, C, giu)

# Cây: vài kiểu nhỏ nhân lên
MAU = [cay.cay_nho(i) for i in range(5)]; so_cay = 0
def trong(x, z, y, co):
    global so_cay; so_cay += 1; a = R.random() * 6.28; K.gop(MAU[R.integers(5)], R=np.array([[np.cos(a), -np.sin(a), 0], [np.sin(a), np.cos(a), 0], [0, 0, 1]]), dich=(x, -z, y), ti=co)
TRONG_CHO = {'hoang-sa': [(-.078, -.03), (-.055, .058)], 'truong-sa-lon': [(-.07, .05), (.0, .075), (-.02, -.07), (.045, -.045)]}   # chừa chỗ cho công trình
for i, d in enumerate(dao):
    if d['id'] in TRONG_CHO:
        for x, z in TRONG_CHO[d['id']]: trong(d['c'][0] + x, d['c'][1] + z, P_DAO[d['id']] - .002, R.uniform(.034, .046))
        continue
    n, dem = int(d['r'] * 190) + 1, 0
    while dem < n:
        a, q = R.random() * 6.28, d['r'] * .6 * np.sqrt(R.random()); x, z = d['c'] + [np.cos(a) * q, np.sin(a) * q]; dem += 1; s = cach(np.array([x]), np.array([z]), doan(d['V']))[0] / d['r']
        if s > .36 and (d['id'] not in ('song-tu-tay', 'son-ca', 'nam-yet', 'sinh-ton') or np.hypot(x - d['c'][0], z - d['c'][1]) > .016): trong(x, z, P_DAO[d['id'] or i] + (0 if not d['ven'] else nhoe(.3, 1, s) * d['r'] * .95) - .002, R.uniform(.026, .04) * (1 if d['r'] > .03 else .75))
dem = 0
while dem < 460:
    x, z = R.uniform(-3.95, -.95), R.uniform(-3.95, 3); u, v = (x + 4) / .025, (z + 4) / .025
    if v >= H1.shape[0] - 1 or u >= H1.shape[1] - 1: continue
    j, i = int(v), int(u); m, dd, dc_ = m1[j, i], d1[j, i], doc[j, i]
    if dd < .07 or m > 1300 or dc_ > 1.3 or R.random() > (.12 if m < 30 else .55 if m < 150 else 1) * nhoe(.25, .6, nhieu(x, z, .3, 31)): continue
    trong(x, z, mau(H1, np.array(u), np.array(v)) - .004, R.uniform(.05, .085)); dem += 1
print(f'[cay] {so_cay} cây')

# ---------- Chỗ đứng cho game ----------
web = json.load(open(DATA + 'Web/noi-dung.json', encoding='utf-8')); f = lambda x: round(float(x), 4)
kh = {'ly-son': 'ly-son', 'con-dao': 'con-dao'}; ds = []
for i in web['archipelago']['ISLANDS']:
    id = i['id']
    if id in D: ds.append(dict(id=id, x=f(D[id]['c'][0]), z=f(D[id]['c'][1]), r=D[id]['r'])); continue
    lon_lat = {'gac-ma': (114.28, 9.72), 'co-lin': (114.258, 9.771), 'len-dao': (114.376, 9.781)}.get(id)
    if lon_lat: x, z = thuong(lon_lat); ds.append(dict(id=id, x=f(x), z=f(z), r=.03))
    elif id == 'luoi-liem': x, z = hs(LL0); ds.append(dict(id=id, x=f(x), z=f(z), r=.4))
    else: ds.append(dict(id=id, _bo=True))
# Vành rạn Lưỡi Liềm: mỗi hướng lấy chỗ giữa vành, chỗ hở nối mượt. Phía 50–162° là cửa vành và một rạn khác nằm ngoài, không lấy
c = hs(LL0); a = np.radians(np.arange(0, 360, 3)); q = np.arange(.16, .62, .004); gx2, gz2 = c[0] + np.cos(a)[:, None] * q, c[1] + np.sin(a)[:, None] * q; w = mau(sRan, (gx2 + 4) / 8 * N - .5, (gz2 + 4) / 8 * N - .5) > .004
b = np.where(w.any(1), (w * q).sum(1) / np.maximum(w.sum(1), 1), np.nan); b[(np.degrees(a) > 50) & (np.degrees(a) < 162)] = np.nan; co = np.flatnonzero(~np.isnan(b)); b = np.interp(np.arange(120), np.r_[co - 120, co, co + 120], np.tile(b[co], 3))
for _ in range(6): b = (np.roll(b, 1) + 2 * b + np.roll(b, -1)) / 4
print('[vanh]', b.min().round(3), b.max().round(3), 'có rạn', len(co), '/120 hướng')
ct = []; goc = {'hoang-sa': np.array([.3, -2.7]), 'truong-sa-lon': np.array([.65, 2.95])}
for s in web['structures']['STRUCTURES']:
    p = np.array([s['x'], s['z']]); id = s['id']; m = next((k for k in goc if np.linalg.norm(p - goc[k]) < .24), None)
    if id == 'dk1': ct.append(dict(id=id, s=.8)); continue
    if id == 'tau-de-lanessan': q = D['hoang-sa']['c'] + [.09, -.2]; ct.append(dict(id=id, x=f(q[0]), z=f(q[1]), s=.6)); continue
    if m:
        d = p - goc[m]; ti = .5; d = d * ti
        if id.startswith('coc-'): i = int(id[4:]); g_ = np.radians(-62 + (i - 1) * 124 / 9); e_ = np.array([np.cos(g_), np.sin(g_)]); L = np.arange(.03, .2, .001); s_ = cach(D[m]['c'][0] + e_[0] * L, D[m]['c'][1] + e_[1] * L, doan(D[m]['V'])); k = L[np.flatnonzero(s_ > .0135)[-1]]; q = D[m]['c'] + e_ * k; y = SEA + .013
        else: q = D[m]['c'] + d; y = P_DAO[m]
        ct.append(dict(id=id, x=f(q[0]), z=f(q[1]), y=f(y), s=.55)); continue
    k = id[3:]; ct.append(dict(id=id, x=f(D[k]['c'][0]), z=f(D[k]['c'][1]), y=f(P_DAO[k]), s=.5))
h0, t0 = D['hoang-sa']['c'], D['truong-sa-lon']['c']
ra = {'_ghiChu': 'Tools/dung-sa-ban.py sinh ra từ bản đồ thật, không sửa tay. Gộp đè lên Data/Web lúc chạy; s là cỡ công trình.',
      'archipelago': {'ISLANDS': ds, 'COAST': [[f(x), f(z)] for x, z in BO], 'MAINLAND': [[f(x), f(z)] for x, z in DAT], 'GROUP_LABELS': [dict(id='hoang-sa', x=.95, z=-3.35), dict(id='truong-sa', x=1.75, z=.95)],
                      'VANH': [[f(c[0] + np.cos(x) * y), f(c[1] + np.sin(x) * y)] for x, y in zip(a, b)],
                      'FOCUS': {'hoang-sa': dict(x=.7, z=-2.5, dist=4.4), 'dao-hoang-sa': dict(x=f(h0[0]), z=f(h0[1]), dist=1.5), 'truong-sa-lon': dict(x=1.35, z=2.3, dist=4.6), 'ran-luoi-liem': dict(x=f(c[0]), z=f(c[1] + .1), dist=2.6)}}, 'structures': {'STRUCTURES': ct}}
open(DATA + 'sa-ban.json', 'w', encoding='utf-8', newline='\n').write(json.dumps(ra, ensure_ascii=False).replace('{"id"', '\n  {"id"').replace('"COAST"', '\n "COAST"').replace('"MAINLAND"', '\n "MAINLAND"').replace('"VANH"', '\n "VANH"').replace('"FOCUS"', '\n "FOCUS"') + '\n')
xuat(ART + 'Models/SaBanDat.fbx', {'SaBanDat': K})
