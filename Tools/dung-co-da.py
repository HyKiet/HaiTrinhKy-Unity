# Dựng bụi cây, hoa, cỏ, đá kiểu stylized (cùng phong cách với dung-cay.py). Chỗ đứng từng vật nằm trong Tools/cho-co-cay.json. Sinh ra:
#   1B: Art/Models/{BuiThap,MuongBien,CoCat,SanHo}.fbx (SanHo = đá quanh bờ); cảnh khác: Art/Models/CoCay{DaoXanh,DungBia,TramBao}.fbx
#   "<Blender>/blender.exe" -b --factory-startup -P Tools/dung-co-da.py [-- 1B DaoXanh DungBia TramBao]   (chạy song song từng cảnh được)
# Màu bụi và cỏ sửa ở vật liệu M_LaBui, M_Co trong Unity; màu hoa và đá là màu đỉnh, sửa ở đây.
import importlib, json, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, numpy as np
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from khoi import Khoi, hx, nhoe, xuat
cay = importlib.import_module('dung-cay'); CAU = {**cay.CAU, 3: cay.cau_nho(3)}
GOC = os.path.dirname(os.path.abspath(__file__)); ART = GOC + '/../Assets/HaiTrinhKy/Art/Models/'
dv = lambda v: v / (np.linalg.norm(v, axis=-1, keepdims=True) + 1e-9)

def mat_dat(f, ten):
    """Hàm độ cao mặt đất của một cảnh, lấy từ FBX địa hình"""
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=os.path.abspath(ART + f)); o = next(o for o in bpy.data.objects if o.type == 'MESH' and o.name.startswith(ten))
    M = o.matrix_world; b = BVHTree.FromPolygons([M @ v.co for v in o.data.vertices], [tuple(p.vertices) for p in o.data.polygons])
    def cao(x, y): h = b.ray_cast(Vector((x, y, 60)), Vector((0, 0, -1)))[0]; return h.z if h else 0.
    return cao

# ---------- Đá: khối vát cạnh tròn ----------
DA_BO = [(hx('#b79a7a'), hx('#f0dcb6')), (hx('#a58b74'), hx('#e6cfae')), (hx('#9c8f88'), hx('#dcd2c4')), (hx('#b08a68'), hx('#efd0a2'))]   # (chân, đỉnh)
REU = hx('#8fb04c')
def da(k, r, tam, co, cap=2, mau=None, reu=0, sac=10):
    """Tảng đá = phần chung của nhiều mặt phẳng, cạnh bo theo sac (nhỏ = tròn). tam ở giữa khối, co = bề rộng ba chiều"""
    V, F = CAU[cap]; truc = np.array([(1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1)], float); N0 = dv(np.r_[truc + r.normal(0, .3, (6, 3)), r.normal(0, 1, (6, 3))]); d = np.r_[r.uniform(.78, 1, 6), r.uniform(.84, 1.05, 6)]
    t = np.c_[np.maximum(V @ N0.T, 0) / d, np.full(len(V), .7)]; tong = (t ** sac).sum(1); P = V * (tong ** (-1 / sac))[:, None]; N = dv((t[:, :-1] ** (sac - 1) / d) @ N0 + t[:, -1:] ** sac * V); canh = 1 - (t ** sac).max(1) / tong
    co = np.asarray(co, float) / 2; P = P * co; N = dv(N / co); a = r.random() * 6.28; X = np.array([[np.cos(a), -np.sin(a), 0], [np.sin(a), np.cos(a), 0], [0, 0, 1]]); P, N = P @ X.T, N @ X.T
    chan, dinh = mau if mau is not None else DA_BO[r.integers(len(DA_BO))]; s = np.clip(.5 + .42 * N[:, 2] + .16 * P[:, 2] / co[2], 0, 1)[:, None]; C = (chan * (1 - s) + dinh * s) * (1 + .22 * canh[:, None]) * r.uniform(.94, 1.05)
    if reu: m = (nhoe(.55, .85, N[:, 2]) * reu)[:, None]; C = C * (1 - m) + REU * m
    k.them('VC', P + np.asarray(tam, float), F, N, np.clip(C, 0, 1))
def bai_da(k, r, ds, cao, noi=1., dao=False):
    """Đá theo chỗ cũ: tảng to giữ hết, đá con nằm lọt trong tảng to thì bỏ"""
    nhan = []; dem = 0
    for x, y, z, w, d, h in sorted(ds, key=lambda q: -max(q[3], q[4])):
        w, d, h = w * noi, d * noi, h * noi; R = max(w, d); g = cao(x, y)
        if any(abs(x - a) + abs(y - b) < c * .55 for a, b, c in nhan) or (z + h < -.35 and R < .9): continue
        nhan.append((x, y, R)); tren = g > .55
        cap = 3 if R > 3 else 2 if R > 1.35 else 1
        if dao and (R < 2.1 or R > 3): cap -= 1
        da(k, r, (x, y, z + h * .46), (w * r.uniform(.95, 1.2), d * r.uniform(.95, 1.2), h * r.uniform(.95, 1.25)), cap, reu=.75 if tren and r.random() < .4 else 0, sac=16 if R > .85 else 11); dem += 1
    print(f'[da] {dem}/{len(ds)}')

# ---------- Bụi: vài cụm lá tròn úp sát đất ----------
def bui(k, r, x, y, z, w, d, h, dao=False):
    n = r.integers(3, 6); hoa = .16 if r.random() < .3 else 0; sac = r.uniform(0, .8); goc = r.random() * 6.28
    for i in range(n):
        a = goc + i * 2.4; xa = 0 if i == 0 else r.uniform(.5, .72); q = 1 if i == 0 else r.uniform(.5, .74); R = np.array([w * .4, d * .4, h * .62]) * q
        cay.cum(k, r, (x + np.cos(a) * xa * w * .55, y + np.sin(a) * xa * d * .55, z + R[2] * .42), R, int(24 * q) + 7, .3 * (w / 1.5) ** .6, np.clip(sac + r.normal(0, .08), 0, .8), (z, z + h), .22, hoa, slot='LA_BUI', phu=1.3)

# ---------- Cỏ: khóm lá cong, gốc trùng màu đất ----------
def khom_co(k, r, x, y, z, n, cao_, sac):
    n = int(n); a = r.random(n) * 6.28; xa = r.uniform(.02, .13, n); g = np.stack([x + np.cos(a) * xa, y + np.sin(a) * xa, np.full(n, z - .03)], 1); H = cao_ * r.uniform(.6, 1.15, n); huong = np.stack([np.cos(a), np.sin(a), 0 * a], 1); ngang = np.stack([-np.sin(a), np.cos(a), 0 * a], 1); W = r.uniform(.018, .032, n)[:, None]; len_ = np.array([0, 0, 1.])
    p1 = g + huong * (H * .16)[:, None] + len_ * (H * .55)[:, None]; p2 = g + huong * (H * .55)[:, None] + len_ * H[:, None]; V = np.stack([g - ngang * W, g + ngang * W, p1 - ngang * W * .85, p1 + ngang * W * .85, p2], 1).reshape(-1, 3); i = np.arange(n)[:, None] * 5
    F = np.concatenate([i + [0, 1, 3], i + [0, 3, 2], i + [2, 3, 4]]); N = np.repeat(huong * .22 + len_, 5, 0); c = np.tile([0, 0, .55, .55, 1.], n); k.them('CO', V, F, N, np.c_[c, np.full(n * 5, sac), c * .35], np.full((n * 5, 2), .5))

# ---------- Hoa ----------
XANH, GAN = hx('#4f9a45'), hx('#b4dc72')
def khung(huong): u = dv(np.cross(huong, (.3, 1, .2))); return u, np.cross(huong, u)
def dia_hoa(k, c, huong, R, canh, vien, giua, nhuy, xoe=.45, ranh=.12, detail=3):
    """Một bông: vành cánh lượn sóng, loe sâu xoe lần bán kính; canh = số cánh"""
    m = canh * detail; a = np.arange(m) * 2 * np.pi / m; huong = dv(np.asarray(huong, float)); u, v = khung(huong); vong = np.cos(a)[:, None] * u + np.sin(a)[:, None] * v; q = 1 - ranh + ranh * np.abs(np.cos(a * canh / 2)) ** .6 * 2; V, C, N = [], [], []
    for t, h, mau in ((1, 0, vien), (.62, -.22, giua), (.2, -.75, nhuy)): V.append(c + vong * (R * t * (q if t > .3 else 1))[:, None] if t > .3 else c + vong * R * t); V[-1] = V[-1] + huong * R * xoe * h; C.append(np.tile(mau, (m, 1))); N.append(huong - vong * .35 * xoe)
    V.append((c + huong * R * xoe * -.7)[None]); C.append(nhuy[None]); N.append(huong[None]); i = np.arange(m); j = (i + 1) % m; F = []
    for s in (0, m): F += [np.stack([i + s, j + s, j + s + m], 1), np.stack([i + s, j + s + m, i + s + m], 1)]
    F.append(np.stack([i + 2 * m, j + 2 * m, np.full(m, 3 * m)], 1)); k.them('VC', np.concatenate(V), np.concatenate(F), np.concatenate(N), np.concatenate(C))
def la(k, c, huong, dai, sang):
    """Lá muống biển: tròn, khía ở ngọn, gân giữa sáng, hai nửa hơi gập"""
    h = dv(np.asarray(huong, float)); w = dv(np.cross((0, 0, 1), h)); n = dv(np.cross(h, w)); P = [(0, 0, 0), (.3, .34, .1), (.72, .46, .16), (1.0, .26, .1), (.9, 0, 0), (1.0, -.26, .1), (.72, -.46, .16), (.3, -.34, .1), (.5, 0, -.02)]
    V = np.array([c + (h * a + w * b + n * d) * dai for a, b, d in P]); F = [(8, i, (i + 1) % 8) for i in range(8)]; F = [f[::-1] for f in F] if np.dot(np.cross(V[0] - V[8], V[1] - V[8]), n) < 0 else F; m = np.array([.75, .1, 0, .1, .7, .1, 0, .1, 1])[:, None]; k.them('VC', V, F, np.tile(n + [0, 0, .5], (9, 1)) + w * np.array([p[1] for p in P])[:, None], (XANH * (1 - m * .7) + GAN * m * .7) * sang)
HOA_BIEN = [(hx('#f7a3d4'), hx('#d860b4'), hx('#fff0c0')), (hx('#e79bea'), hx('#b45fd0'), hx('#ffeeb8')), (hx('#ffb3cf'), hx('#ee6fa6'), hx('#fff3c4'))]
def muong_bien(k, r, x, y, w, d, cao):
    """Dây muống biển bò trên cát: vài dây toả ra, lá hai bên, hoa loe"""
    m = HOA_BIEN[r.integers(3)]; g0 = r.random() * 6.28; hoa = []
    for i in range(r.integers(3, 5)):
        g = g0 + i * 2.1 + r.normal(0, .25); L = max(w, d) * r.uniform(.42, .62); n = 7; t = np.linspace(0, 1, n); a = g + (t - .3) * r.uniform(-.9, .9); D = np.stack([x + np.cos(a) * t * L, y + np.sin(a) * t * L], 1); D = np.c_[D, [cao(*p) + .035 for p in D]]
        cay.ong(k, D, np.full(n, .011), 4, hx('#7a6a3a'), hx('#6f8f42'), r)
        for j in range(1, n):
            for ben in (-1, 1):
                if r.random() < .12: continue
                h = np.array([np.cos(a[j] + ben * 1.05), np.sin(a[j] + ben * 1.05), r.uniform(.25, .6)]); la(k, D[j] + [0, 0, .01], h, r.uniform(.15, .23), r.uniform(.88, 1.1))
            if r.random() < .34: hoa.append(D[j])
    for p in hoa[:7]: h = np.array([r.normal(0, .35), r.normal(0, .35), 1]); c = p + dv(h) * r.uniform(.16, .24); cay.ong(k, [p, (p + c) / 2, c - dv(h) * .05], [.012, .012, .02], 4, XANH, hx('#d9c98a'), r); dia_hoa(k, c, h, r.uniform(.08, .108), 5, *m, ranh=.17)
HOA_DAI = [(hx('#ffffff'), hx('#fff6dc'), hx('#ffc93c')), (hx('#ffe27a'), hx('#ffc53d'), hx('#e88a1a')), (hx('#cfe0ff'), hx('#9db8ff'), hx('#fff0a8'))]
def hoa_dai(k, r, x, y, cao, mask=None):
    """Khóm hoa dại nhỏ trong cỏ"""
    m = HOA_DAI[r.choice(3, p=[.5, .3, .2])]
    for _ in range(r.integers(3, 7)):
        before = len(k.m)
        q = np.array([x + r.normal(0, .17), y + r.normal(0, .17)]); p = np.r_[q, cao(*q) - .02]; h = np.array([r.normal(0, .3), r.normal(0, .3), 1]); c = p + dv(h) * r.uniform(.2, .36); cay.ong(k, [p, (p + c) / 2, c], [.008, .007, .007], 3, XANH, XANH, r); dia_hoa(k, c, h, r.uniform(.05, .075), 5, *m, xoe=.25, ranh=.2, detail=2 if mask else 3)
        if mask and not mask(c[0],c[1]): del k.m[before:]

def dung(d, cao, hat, co_da):
    r = np.random.default_rng(hat); B, H, C, D = Khoi(), Khoi(), Khoi(), Khoi()
    for x, y, z, w, dd, h in d['bui']: bui(B, r, x, y, min(z, cao(x, y)) - .05, max(w, .9), max(dd, .9), max(h, .75), co_da)
    for x, y, z, w, dd, h in d['hoa'][::1 if co_da else 3]: muong_bien(H, r, x, y, w, dd, cao)
    mask = None
    if co_da:
        from co_cat_1b import meadow
        mask = meadow()
    for x, y, z, n in d['co']:
        if not co_da:
            khom_co(C, r, x, y, cao(x, y), 9, r.uniform(.24, .44), r.uniform(0, .8))
        if r.random() < (.05 if co_da else .16): hoa_dai(H, r, x + .1, y + .1, cao, mask)
    if co_da:
        from co_cat_1b import dong_co
        dong_co(C, d['co'], cao)
    bai_da(D, r, d['da'], cao, dao=co_da); return B, H, C, D
if __name__ == '__main__':
    CHO = json.load(open(GOC + '/cho-co-cay.json')); chon = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else CHO
    for s in chon:
        if s == '1B':
            B, H, C, D = dung(CHO[s], mat_dat('DiaHinh.fbx', 'DiaHinh'), 7, True)
            for ten, k in (('BuiThap', B), ('MuongBien', H), ('CoCat', C), ('SanHo', D)):
                if os.getenv('HTK_GRASS_ONLY') and ten not in ('MuongBien','CoCat'): continue
                xuat(ART + ten + '.fbx', {ten: k})
            continue
        cao = mat_dat(f'Web/{s}.fbx', 'Dat'); B, H, C, D = dung(CHO[s], cao, 9, False); B.m += D.m; xuat(ART + f'CoCay{s}.fbx', {'BuiDa': B, 'Hoa': H, 'Co': C})
