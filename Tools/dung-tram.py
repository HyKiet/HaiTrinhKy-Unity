# Dựng Trạm 48860 trên đảo Hoàng Sa (chương 2): nhà trạm kiểu Đông Dương, máy phát, cột ăng-ten, vườn khí tượng, hải đăng, cầu tàu.
# Chạy: blender -b --factory-startup -P Tools/dung-tram.py -- [--anh]     → Art/Models/Tram48860.fbx     (--anh: chỉ chụp thử vào Screenshots/tram_*.png)
# Mỗi vật là một object có tâm xoay riêng; GameBuilder.Canh("TramBao") thay vật cùng tên của bản web và thêm vật mới. Đổi chỗ đứng thì sửa CHO.
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from hinh import *
GOC = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')
GO = SON
VOI, KEM, VIEN, DAN, XANH, XANH2, NGOI, NGOI2 = '#ffd98c', '#fff4dc', '#e2c592', '#caa877', '#3f8f7c', '#2f6f66', '#e27a4a', '#cc5d3c'
DO, TRANG, THEP, THEP2, VANGD, DA, GOX, DEN = '#d6493d', '#fbf6ea', '#8fa3ad', '#56707c', '#f2c56a', '#b9ab95', '#b98552', '#ffd98a'
NHA = (-2, 10, 2.108)
CHO = {'Nen': NHA, 'Tram': NHA, 'TuongTruoc': NHA, 'Mai': NHA, 'MayPhat': (-6.6, 10.6, 2.458), 'BanhDa': (-6.6, 9.55, 3.6), 'BanDien': (-6.6, 10.6, 2.458), 'PhongVuBieu': (-.75, 13.72, 4.75), 'CotSong': (-11.8, 13.2, 2.1), 'DayDien': (0, 0, 0),
       'KhiTuong': (-15, 3.2, 2.32), 'ChenGio': (-15, 5, 9.0), 'ChongChong': (-15, 5, 8.35), 'HaiDang': (-26, 24, 1.18), 'CauTau': (10, 34, .15)}
P = lambda x, y, z=0: (x, y, z)

def hop2(h, x0, x1, y0, y1, z0, z1, slot, mau, vat=.03, **k): h.hop(x1 - x0, y1 - y0, z1 - z0, slot, mau, T((x0 + x1) / 2, (y0 + y1) / 2, z0), vat=vat, **k)
def thanh(h, a, b, r, slot, mau, n=6, **k): h.ong([(a, r, r), (b, r, r)], slot, mau, n=n, **k)
def day_vong(h, a, b, vong, r, mau, n=8):
    a, b = V(a), V(b); h.ong([(a.lerp(b, i / n) - V((0, 0, vong * 4 * (i / n) * (1 - i / n))), r, r) for i in range(n + 1)], 'VC', mau, n=4, nap=False, toi=0)

# ───────── Nhà ─────────
def cua(h, M, rong, cao, day, mo=.32, di=False):
    """Cửa vòm bằng: khung, gờ, kính sáng, hai cánh chớp mở. Gốc M ở giữa mép dưới, mặt ngoài về -Y"""
    for s in (-1, 1): h.hop(.13, day + .1, cao + .06, SON, KEM, M @ T(s * (rong / 2 + .02), 0, -.03), vat=.03)
    h.hop(rong + .42, day + .16, .16, SON, KEM, M @ T(0, 0, cao), vat=.04); h.hop(rong * .5, day + .2, .1, SON, VIEN, M @ T(0, 0, cao + .16), vat=.03)
    if not di: h.hop(rong + .44, day + .28, .12, SON, KEM, M @ T(0, 0, -.12), vat=.04)
    h.hop(rong, .03, cao, 'KINH' if not di else GO, '#ffe2a8' if not di else '#8a5a36', M @ T(0, .04, 0), vat=0, toi=0)
    h.hop(.06, .08, cao, SON, XANH2, M @ T(0, .02, 0), vat=.012)
    for z in ((.36, .7) if not di else (.62,)): h.hop(rong, .07, .06, SON, XANH2, M @ T(0, .02, cao * z), vat=.012)
    for s in (-1, 1):   # cánh chớp
        w = rong / 2 + .04; C = M @ T(s * (rong / 2 + .06), -day / 2 - .05, 0, rz=-s * mo) @ T(s * w / 2, 0, .03)
        for x in (-w / 2 + .05, w / 2 - .05): h.hop(.1, .07, cao - .06, SON, XANH, C @ T(x), vat=.018)
        for z in (0, (cao - .16) / 2, cao - .16): h.hop(w, .07, .1, SON, XANH, C @ T(0, 0, z), vat=.018)
        n = int((cao - .3) / .16)
        for i in range(n): h.hop(w - .16, .025, .13, SON, '#57ab95', C @ T(0, 0, .13 + i * (cao - .3) / n, rx=.6), vat=0, toi=.1)
def tuong(h, M, dai, cao, day, lo, mau=VOI):
    """Tường dọc theo x (gốc giữa chân tường), lo: [(x, rong, z0, cao)]"""
    x0 = -dai / 2
    def o(a, b, c, d):
        if b - a > .01 and d - c > .01: h.hop(b - a, day, d - c, SON, mau, M @ T((a + b) / 2, 0, c), vat=0, toi=.1, tran=.015)
    for x, w, z0, c in sorted(lo): o(x0, x - w / 2, 0, cao); o(x - w / 2, x + w / 2, 0, z0); o(x - w / 2, x + w / 2, z0 + c, cao); x0 = x + w / 2
    o(x0, dai / 2, 0, cao)
    h.hop(dai + .06, day + .1, .42, SON, DAN, M, vat=.04); h.hop(dai + .1, day + .16, .2, SON, KEM, M @ T(0, 0, cao - .2), vat=.05)
def cot(h, x, y, z, cao, r=.2, mau=KEM):
    M = T(x, y, z); h.hop(r * 3, r * 3, .22, SON, VIEN, M, vat=.05); h.tien([(r * 1.25, .2), (r * 1.3, .3), (r, .38), (r * 1.06, cao * .4), (r * .84, cao - .34), (r * 1.15, cao - .3), (r * 1.3, cao - .2)], SON, mau, M, n=14); h.hop(r * 3.1, r * 3.1, .2, SON, VIEN, M @ T(0, 0, cao - .2), vat=.05)
F = .35; TC = 3.45   # mặt sàn, chiều cao tường
def nen():
    h = Hinh('Nen'); hop2(h, -7.5, 7.5, -6.7, 4.5, -1.1, F - .1, SON, DA, vat=.1); hop2(h, -7.62, 7.62, -6.82, 4.62, F - .16, F, SON, '#e9d7b4', vat=.06)
    for i in range(11):   # đá ốp chân nền
        for z in (-.62, -.3): x = -6.9 + i * 1.38 + (.4 if z > -.5 else 0); h.hop(1.2, .1, .27, SON, ('#cbbda5', '#a99b86', '#bfb09a')[(i + (z > -.5)) % 3], T(min(x, 6.7), -6.74, z), vat=.05)
    for i in range(3): hop2(h, -1.5 - i * .14, 1.5 + i * .14, -7.15 - i * .36, -6.6, -1.0, F - .13 - i * .15, SON, '#e9d7b4', vat=.05)
    r = random.Random(4)
    for i in range(15):   # lối đi lát đá ra sân
        y = -8.6 - i * .72; h.tien([(.46, -.1), (.5, 0), (.42, .05)], SON, ('#d9cbb0', '#c7b89c', '#e6d9bf')[i % 3], T(.45 * math.sin(i * 1.4) + r.uniform(-.15, .15), y, -.16 - .006 * i, rz=r.random() * 3), n=7, bet=.72)
    return h
def nha():
    h = Hinh('Tram'); h.luoi_phang(13.8, 7.8, 14, 8, 'T_Go', '#ffdcae', T(0, 0, F + .012), do=lambda u, v: .62 + .38 * min(1, 5 * min(u, 1 - u, v, 1 - v)))
    tuong(h, T(0, 3.88, F), 14, TC, .24, [(-5.2, 1.1, 1.0, 1.55), (5.2, 1.1, 1.0, 1.55)])
    for x in (-5.2, 5.2): cua(h, T(x, 3.88, F + 1, rz=pi), 1.1, 1.55, .24)
    for s in (-1, 1):
        W = T(s * 6.88, 0, F, rz=s * pi / 2); tuong(h, W, 7.6, TC, .24, [(-1.9, 1.1, 1.0, 1.55), (1.9, 1.1, 1.0, 1.55)])
        for y in (-1.9, 1.9): cua(h, W @ T(y, 0, 1), 1.1, 1.55, .24)
        for y in (-3.9, 3.9): h.hop(.5, .5, TC, SON, KEM, T(s * 6.85, y, F), vat=.07)
    # vách ngăn thấp giữa buồng máy và buồng trực
    hop2(h, -2.35, -2.2, .9, 3.76, F, F + TC - .1, SON, VOI, vat=0); hop2(h, -2.42, -2.13, .78, .92, F, F + TC - .1, SON, KEM, vat=.04)
    # tường trong ốp gỗ chân
    hop2(h, -2.1, 6.72, 3.66, 3.75, F, F + .9, GO, '#c98d55', vat=.02); hop2(h, -2.1, 6.72, 3.6, 3.76, F + .9, F + .98, GO, '#8a5a36', vat=.02)
    # bàn điện đài
    D = T(3.3, 2.75, F)
    h.hop(3.5, 1.15, .1, GO, '#c0814a', D @ T(0, 0, .82), vat=.035)
    for x in (-1.45, 1.45):
        h.hop(.55, 1.0, .8, GO, '#9a6238', D @ T(x), vat=.03)
        for z in (.1, .33, .56): h.hop(.45, .04, .19, GO, '#c98d55', D @ T(x, -.51, z), vat=.015); h.cau(.03, .03, .03, DONG, '#ffe09a', D @ T(x, -.55, z + .09), u=6, v=4)
    R = D @ T(-.55, .2, .92)   # máy phát sóng
    h.hop(1.35, .55, .95, SON, '#4b7f78', R, vat=.06); h.hop(1.2, .03, .8, SON, '#2f5b58', R @ T(0, -.28, .075), vat=.012)
    for x in (-.36, .06): h.tien([(.17, 0), (.17, .05), (.14, .06)], DONG, '#ffe09a', R @ T(x, -.29, .62, rx=pi / 2), n=18); h.tien([(.135, 0), (.135, .012)], 'SANG', DEN, R @ T(x, -.35, .62, rx=pi / 2), n=16, toi=0); h.hop(.012, .012, .11, SON, '#3a2418', R @ T(x, -.368, .62, ry=.5), vat=0)
    for i in range(4): h.tien([(.055, 0), (.045, .06)], SON, '#2b2a2c', R @ T(-.42 + i * .2, -.29, .25, rx=pi / 2), n=10)
    for i in range(7): h.hop(.018, .02, .3, SON, '#1d3b3a', R @ T(.36 + i * .032, -.295, .18), vat=0)
    h.cau(.03, .03, .03, 'SANG', '#ff6b4a', R @ T(.46, -.3, .7), u=8, v=5)
    h.hop(.26, .16, .03, GO, '#5b3a22', D @ T(.5, -.22, .92), vat=.01); h.hop(.18, .03, .02, DONG, '#ffe09a', D @ T(.5, -.22, .97), vat=.004); h.cau(.035, .035, .02, SON, '#2b2a2c', D @ T(.42, -.22, 1.0), u=8, v=5)   # cần gõ
    h.hop(.55, .4, .05, GIAY, '#fff0cf', D @ T(1.05, -.2, .92, rz=-.15), vat=.01); h.hop(.5, .36, .012, GIAY, '#fffaf0', D @ T(1.03, -.22, .968, rz=-.12), vat=0)
    h.tien([(.16, 0), (.16, .03), (.05, .06), (.04, .34)], DONG, '#ffe09a', D @ T(1.45, .3, .92), n=14); h.tien([(.24, 0), (.2, .1), (.08, .2)], SON, '#3f8f7c', D @ T(1.45, .3, 1.22), n=16); h.cau(.09, .09, .07, 'SANG', '#fff0c0', D @ T(1.45, .3, 1.23), u=10, v=6)   # đèn bàn
    G = D @ T(-.1, -1.0)   # ghế xoay
    h.tien([(.3, .46), (.31, .52), (.28, .56)], GO, '#c98d55', G, n=16)
    for s in (-1, 1):
        for t in (-1, 1): thanh(h, (3.2 + s * .24, 1.75 + t * .24, F), (3.2 + s * .16, 1.75 + t * .16, F + .5), .028, GO, '#8a5a36')
    # bản đồ biển trên tường, khung gỗ
    B = T(4.0, 3.62, F + 1.62)
    h.hop(1.9, .05, 1.35, GO, '#8a5a36', B @ T(-.55, 0, 0), vat=.02); h.hop(1.74, .02, 1.19, 'VC', '#bfe0da', B @ T(-.55, -.03, .08), vat=0, toi=.08)
    for x, z, a, b in ((-1.25, .75, .16, .34), (-1.3, .4, .1, .22), (-.3, .82, .12, .06), (-.12, .74, .05, .05), (.0, .3, .13, .08), (.12, .42, .05, .05)): h.cau(a, .012, b, 'VC', '#e8c98a', B @ T(x, -.042, z), u=9, v=5, toi=0)
    for i in range(5): h.vong(.16 + i * .1, .006, 'VC', '#e08a5a', B @ T(-.3, -.045, .7, rx=pi / 2), n=26, m=3, cung=pi * 1.1 if i else 6.3)
    # tủ hồ sơ, kệ sách
    K = T(6.35, .1, F, rz=pi / 2); h.hop(1.7, .5, 2.1, GO, '#8f5a34', K, vat=.03)
    for i in range(3):
        h.hop(1.56, .06, .56, GO, '#5b3a22', K @ T(0, .24, .1 + i * .66), vat=0); x = -.7
        while x < .66: w = h.r.uniform(.07, .14); h.hop(w - .01, .22, h.r.uniform(.36, .5), SON, h.r.choice(('#c8563f', '#3f8f7c', '#e8c98a', '#4d6f9a', '#b98552')), K @ T(x + w / 2, .2, .14 + i * .66), vat=.01); x += w
    # buồng máy: thùng dầu, dụng cụ, xẻng, đèn tường
    for x, y, m in ((-6.2, -2.9, DO), (-5.45, -3.15, '#d98b3a')): h.tien([(.34, 0), (.36, .03), (.34, .06), (.34, .3), (.36, .33), (.34, .36), (.34, .62), (.36, .65), (.34, .68), (.34, .92), (.36, .95), (.3, .96)], SON, m, T(x, y, F), n=18)
    h.hop(1.3, .1, .8, GO, '#a86f41', T(-3.3, 3.7, F + 1.5), vat=.02)
    for i, (l, m) in enumerate(((.5, THEP), (.42, DO), (.55, THEP2), (.36, VANGD))): h.hop(.07, .05, l, SON, m, T(-3.72 + i * .28, 3.62, F + 2.2 - l), vat=.015); h.tien([(.07, 0), (.07, .04)], SON, THEP, T(-3.72 + i * .28, 3.64, F + 2.2 - l, rx=pi / 2), n=8)
    # giường xếp của người trực
    h.hop(2.0, .85, .12, GO, '#a86f41', T(5.4, -2.9, F + .34), vat=.03); h.hop(1.95, .8, .16, SON, '#fbf0d8', T(5.4, -2.9, F + .46), vat=.07); h.hop(1.2, .84, .1, SON, '#4f8f9f', T(5.05, -2.9, F + .58), vat=.045); h.hop(.42, .62, .16, SON, '#ffffff', T(6.1, -2.9, F + .6), vat=.07)
    for x in (4.5, 6.3):
        for y in (-3.2, -2.6): h.hop(.08, .08, .36, GO, '#8a5a36', T(x, y, F), vat=.015)
    # đèn chùm giữa buồng trực là vật sáng thật
    return h
def tuong_truoc():
    h = Hinh('TuongTruoc'); W = T(0, -3.88, F); lo = [(-5.2, 1.1, 1.0, 1.55), (-2.7, 1.1, 1.0, 1.55), (2.7, 1.1, 1.0, 1.55), (5.2, 1.1, 1.0, 1.55), (0, 1.5, 0, 2.45)]; tuong(h, W, 14, TC, .24, lo)
    for x, *_ in lo[:4]: cua(h, W @ T(x, 0, 1), 1.1, 1.55, .24)
    cua(h, W, 1.5, 2.45, .24, di=True)
    for x in (-6.9, -3.95, -1.35, 1.35, 3.95, 6.9): cot(h, x, -6.25, F, 2.62)
    h.hop(14.5, .34, .26, SON, KEM, T(0, -6.25, F + 2.62), vat=.06); h.hop(14.6, .4, .08, SON, VIEN, T(0, -6.25, F + 2.86), vat=.03)
    for a, b in ((-6.9, -3.95), (-3.95, -1.35), (1.35, 3.95), (3.95, 6.9)):   # lan can con tiện, vòm mảnh trên cao
        h.hop(b - a - .3, .16, .1, SON, KEM, T((a + b) / 2, -6.25, F + .8), vat=.03); n = int((b - a) / .36)
        for i in range(n): x = a + .3 + (b - a - .6) * i / (n - 1); h.tien([(.06, .02), (.035, .16), (.075, .38), (.04, .62), (.06, .8)], SON, TRANG, T(x, -6.25, F), n=7)
    h.hop(1.9, .08, .62, GO, '#7a4a2a', T(0, -6.5, F + 2.34), vat=.03)   # biển tên trạm
    x, z = .82, .24; h.tam([(-x, -6.548, F + 2.65 - z), (x, -6.548, F + 2.65 - z), (x, -6.548, F + 2.65 + z), (-x, -6.548, F + 2.65 + z)], 'T_Enamel_48860', uv=[(0, 0), (1, 0), (1, 1), (0, 1)])
    for x in (-2.05, 2.05): h.hop(.05, .2, .05, SON, '#3a3a40', T(x, -4.1, F + 2.2), vat=.01); h.tien([(.05, 0), (.13, .06), (.15, .3), (.05, .42)], 'SANG', DEN, T(x, -4.22, F + 1.86), n=10, toi=0); h.tien([(.17, 0), (.03, .14)], SON, '#3a3a40', T(x, -4.22, F + 2.26), n=10)
    for x, m in ((-6.2, '#c96a43'), (6.2, '#c96a43')): h.tien([(.2, 0), (.32, .3), (.3, .42), (.35, .5), (.28, .5)], SON, m, T(x, -5.5, F), n=14); [h.cau(.3 - .05 * i, .28 - .04 * i, .26, SON, ('#4f9a4e', '#6fb85a', '#8fd06a')[i], T(x + (.1, -.12, .02)[i], -5.5 + (.05, .02, -.06)[i], F + .66 + i * .2), u=9, v=6) for i in range(3)]
    h.hop(1.4, .42, .07, GO, '#c0814a', T(-4.0, -4.5, F + .44), vat=.02); [h.hop(.09, .36, .44, GO, '#9a6238', T(-4.0 + s * .55, -4.5, F), vat=.02) for s in (-1, 1)]
    return h
def ngoi(h, goc, len_, sang, dai, r=.21, buoc=.62):
    """Một dải ngói ống từ mép (goc) theo hướng dốc len_ dài `dai`; sang: hướng ngang"""
    len_, sang = V(len_).normalized(), V(sang).normalized(); up = sang.cross(len_); up = up if up.z > 0 else -up; goc = V(goc); n = max(1, round(dai / buoc))
    for i in range(n):
        a, b = dai * i / n, min(dai, dai * (i + 1) / n + .05); b_ = bmesh.new(); vs = []
        for t, k, nang in ((a, 1.06, .05), (b, .92, 0)): vs.append([b_.verts.new(goc + len_ * t + sang * (math.cos(g) * r * k) + up * (math.sin(g) * r * .62 * k + nang)) for g in (pi * j / 4 for j in range(5))])
        for j in range(4): b_.faces.new((vs[0][j], vs[0][j + 1], vs[1][j + 1], vs[1][j]))
        b_.faces.new(vs[0]); bmesh.ops.recalc_face_normals(b_, faces=b_.faces); b_.normal_update()
        if sum(f.normal.dot(up) for f in b_.faces) < 0: bmesh.ops.reverse_faces(b_, faces=b_.faces); b_.normal_update()
        b_.faces.index_update(); m = h.r.random(); h.nhap(b_, SON, NGOI if m < .55 else NGOI2 if m < .8 else '#f0925c', toi=.22, tran=.02)
def mai():
    h = Hinh('Mai'); X, Y, Z0, Z1, S = 7.85, 4.85, F + TC - .08, F + TC + 2.95, 3.1; dY, dZ, dX = Y, Z1 - Z0, X - S
    # lót mái và diềm
    for s in (-1, 1): h.tam([(-X, s * Y, Z0), (X, s * Y, Z0), (S, 0, Z1), (-S, 0, Z1)][::-s], SON, '#a9553a'); h.tam([(s * X, -Y, Z0), (s * X, Y, Z0), (s * S, 0, Z1)][::s], SON, '#a9553a')
    h.tam([(-X, -Y, Z0), (-X, Y, Z0), (X, Y, Z0), (X, -Y, Z0)], SON, '#8a6a4c')
    for s in (-1, 1): h.hop(2 * X + .1, .1, .24, SON, KEM, T(0, s * Y, Z0 - .16), vat=.03); h.hop(.1, 2 * Y + .1, .24, SON, KEM, T(s * X, 0, Z0 - .16), vat=.03)
    n = 38
    for i in range(n):
        x = -X + (i + .5) * 2 * X / n; k = min(1, (X - abs(x)) / dX)
        for s in (-1, 1): ngoi(h, (x, s * (Y + .06), Z0 + .03), (0, -s * dY, dZ), (1, 0, 0), math.hypot(dY, dZ) * k)
    n = 23
    for i in range(n):
        y = -Y + (i + .5) * 2 * Y / n; k = 1 - abs(y) / Y
        for s in (-1, 1): ngoi(h, (s * (X + .06), y, Z0 + .03), (-s * dX, 0, dZ), (0, 1, 0), math.hypot(dX, dZ) * k)
    h.ong([((-S - .15, 0, Z1 + .1), .2, .17), ((S + .15, 0, Z1 + .1), .2, .17)], SON, KEM, n=10)
    for s in (-1, 1):
        for t in (-1, 1): h.ong([((s * (X + .05), t * (Y + .05), Z0 + .12), .15, .13), ((s * S, 0, Z1 + .1), .16, .14)], SON, KEM, n=8); h.cau(.2, .2, .2, SON, KEM, T(s * (X + .08), t * (Y + .08), Z0 + .14), u=9, v=6)
        h.tien([(.2, 0), (.26, .14), (.12, .26), (.17, .4), (.04, .75)], SON, KEM, T(s * (S + .1), 0, Z1 + .1), n=10)
    # mái hiên
    a, b, zc, zt = -7.05, -4.75, F + 2.86, F + 3.42; h.tam([(-7.5, a, zc), (7.5, a, zc), (7.5, b, zt), (-7.5, b, zt)], SON, '#a9553a'); h.tam([(-7.5, a, zc - .02), (-7.5, b, zt - .02), (7.5, b, zt - .02), (7.5, a, zc - .02)], SON, '#8a6a4c')
    for i in range(36): ngoi(h, (-7.35 + i * .42, a - .04, zc + .03), (0, b - a, zt - zc), (1, 0, 0), math.hypot(b - a, zt - zc))
    h.hop(15.1, .09, .2, SON, KEM, T(0, a, zc - .14), vat=.03)
    # ống khói buồng máy
    h.hop(.8, .8, 1.5, SON, '#d9886a', T(-5.3, 1.2, F + TC + .9), vat=.05); h.hop(1.0, 1.0, .2, SON, KEM, T(-5.3, 1.2, F + TC + 2.4), vat=.05); h.tien([(.2, 0), (.24, .4), (.18, .42)], SON, '#5a4a44', T(-5.3, 1.2, F + TC + 2.6), n=12)
    return h
# ───────── Máy phát: động cơ một xi-lanh, bánh đà lớn, dây cu-roa kéo đi-na-mô ─────────
def may_phat():
    h = Hinh('MayPhat'); h.hop(3.6, 2.4, .2, SON, '#9a8f80', T(.7, 0, 0), vat=.05); h.hop(1.5, 1.7, .5, SON, XANH2, T(0, .15, .2), vat=.1)
    h.hop(1.15, 1.35, .95, SON, XANH, T(0, .2, .65), vat=.16); h.tien([(.5, 0), (.5, .08), (.4, .14), (.4, .62), (.47, .66), (.47, .76), (.3, .86), (.12, .9)], SON, XANH, T(0, .25, 1.55), n=20)
    for i in range(5): h.vong(.42, .035, SON, '#57ab95', T(0, .25, 1.72 + i * .1), n=20, m=5)
    for a in range(6): g = a * pi / 3; h.tien([(.035, 0), (.035, .06), (.02, .08)], DONG, '#ffe09a', T(.36 * math.cos(g), .25 + .36 * math.sin(g), 2.31), n=6)
    h.ong([((0, -1.12, 1.142), .1, .1), ((0, .9, 1.142), .1, .1)], SON, THEP, n=12)
    h.ong([((.38, .3, 1.95), .085, .085), ((.8, .3, 1.98), .085, .085), ((.98, .45, 2.2), .085, .085), ((1.0, .8, 3.2), .085, .085)], DONG, '#e79a62', n=10)
    h.ong([((-.4, .2, 1.95), .04, .04), ((-.75, .2, 1.9), .04, .04), ((-.86, .1, 1.5), .04, .04), ((-.72, 0, 1.0), .04, .04)], DONG, '#ffc27a', n=8)
    h.tien([(.24, 0), (.27, .05), (.27, .42), (.2, .5), (.06, .52)], SON, DO, T(-.86, .55, 1.35), n=14); h.hop(.1, .1, 1.15, SON, THEP2, T(-.86, .55, .2), vat=.02)
    for x, z, r in ((-.28, 1.25, .13), (.28, 1.25, .13)): h.tien([(r, 0), (r, .05)], DONG, '#ffe09a', T(x, -.47, z, rx=pi / 2), n=16); h.tien([(r * .8, 0), (r * .8, .012)], 'SANG', '#fff0c8', T(x, -.52, z, rx=pi / 2), n=14, toi=0)
    # đi-na-mô
    O = T(2.0, 0, .2); h.hop(1.0, 1.35, .16, SON, THEP2, O, vat=.04); h.ong([((2.0, .62, .78), .4, .4), ((2.0, .55, .78), .46, .46), ((2.0, -.42, .78), .46, .46), ((2.0, -.5, .78), .38, .38)], SON, '#e0a03c', n=20)
    for i in range(6): h.vong(.465, .02, SON, '#b97a26', T(2.0, -.32 + i * .15, .78, rx=pi / 2), n=20, m=4)
    h.ong([((2.0, -1.12, .78), .07, .07), ((2.0, -.4, .78), .07, .07)], SON, THEP, n=10); h.ong([((2.0, -.88, .78), .27, .27), ((2.0, -.66, .78), .27, .27)], SON, DO, n=16)
    # cu-roa
    for s in (-1, 1): h.tam([(0, -.86, 1.142 + s * .5), (0, -.68, 1.142 + s * .5), (2.0, -.68, .78 + s * .275), (2.0, -.86, .78 + s * .275)][::s], SON, '#4a3226'); h.tam([(0, -.86, 1.142 + s * .5), (0, -.68, 1.142 + s * .5), (2.0, -.68, .78 + s * .275), (2.0, -.86, .78 + s * .275)][::-s], SON, '#4a3226')
    return h
def ban_dien():
    """Bảng điện: đồng hồ và cầu dao, đứng cạnh máy"""
    h = Hinh('BanDien'); O = T(3.55, 1.6, 0); h.hop(1.5, .3, 2.2, SON, '#6d5a4a', O, vat=.05); h.hop(1.36, .05, 1.5, SON, '#e9dcc2', O @ T(0, -.16, .6), vat=.02)
    for x in (-.4, 0, .4): h.tien([(.17, 0), (.17, .05)], DONG, '#ffe09a', O @ T(x, -.18, 1.78, rx=pi / 2), n=18); h.tien([(.14, 0), (.14, .012)], 'SANG', '#fff0c8', O @ T(x, -.23, 1.78, rx=pi / 2), n=16, toi=0); h.hop(.012, .012, .12, SON, DO, O @ T(x, -.246, 1.76, ry=.5 - x), vat=0)
    for x in (-.4, 0, .4): h.hop(.2, .05, .36, SON, '#4a4a52', O @ T(x, -.18, .95), vat=.015); h.hop(.05, .2, .05, DONG, '#ffc27a', O @ T(x, -.26, 1.2, rx=.5), vat=.01); h.cau(.05, .05, .05, SON, DO, O @ T(x, -.37, 1.27), u=8, v=5)
    for i, m in enumerate(('#7dff9a', DEN, '#ff6b4a')): h.cau(.04, .03, .04, 'SANG', m, O @ T(-.4 + i * .4, -.2, 1.5), u=8, v=5)
    return h
def banh_da():
    """Tâm xoay ở giữa trục, xoay quanh trục Y (trục Z của web)"""
    h = Hinh('BanhDa'); Q = T(rx=pi / 2); h.vong(.86, .12, SON, DO, Q, n=36, m=8, bet=1); h.vong(.86, .075, SON, '#f08a6a', Q @ T(0, 0, .09), n=36, m=5)
    h.ong([((0, -.17, 0), .2, .2), ((0, .17, 0), .2, .2)], SON, VANGD, n=16); h.ong([((0, .06, 0), .48, .48), ((0, .3, 0), .48, .48)], SON, THEP2, n=24)
    for i in range(6): g = i * pi / 3; h.ong([((.16 * math.cos(g), 0, .16 * math.sin(g)), .075, .06), ((.8 * math.cos(g), 0, .8 * math.sin(g)), .055, .045)], SON, DO, n=8)
    h.ong([((.62, -.1, 0), .05, .05), ((.62, -.42, 0), .05, .05)], SON, THEP, n=8); h.ong([((.62, -.16, 0), .075, .075), ((.62, -.44, 0), .065, .065)], GO, '#c98d55', n=10)
    return h
def phong_vu_bieu():
    h = Hinh('PhongVuBieu'); h.hop(.72, .07, 1.5, GO, '#8a5a36', T(0, .02, -.95), vat=.05); Q = T(0, -.03, 0, rx=pi / 2)
    h.tien([(.5, 0), (.52, .05), (.46, .1), (.44, .1)], DONG, '#ffe09a', Q, n=28); h.tien([(.43, .09), (.43, .108)], 'VC', '#fff6e0', Q, n=26, toi=0)
    for i in range(13): g = -.75 * pi + i * 1.5 * pi / 12; h.hop(.014, .012, .07 if i % 3 else .12, 'VC', '#6b4a30', T(.36 * math.sin(g), -.145, .36 * math.cos(g), ry=g) @ T(0, 0, -.05), vat=0)
    h.hop(.026, .014, .34, 'VC', DO, T(0, -.15, 0, ry=-1.9) @ T(0, 0, -.06), vat=0); h.cau(.04, .02, .04, DONG, '#ffe09a', T(0, -.155, 0), u=8, v=5); h.tien([(.05, 0), (.05, .5), (.09, .55), (.09, .62)], DONG, '#ffc27a', T(0, -.05, -.9), n=8)
    return h
# ───────── Ngoài sân ─────────
def cot_song():
    """Cột ăng-ten giàn thép sơn đỏ trắng, tâm ở chân cột (để ngả được)"""
    h = Hinh('CotSong'); H = 14.5; h.hop(1.7, 1.7, .45, SON, DA, T(0, 0, -.25), vat=.08); w = lambda z: .55 * (1 - z / H) + .09; n = 9
    for i in range(n):
        z0, z1 = .2 + (H - .2) * i / n, .2 + (H - .2) * (i + 1) / n; m = DO if i % 2 == 0 else TRANG; a, b = w(z0), w(z1)
        for sx, sy in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
            thanh(h, (sx * a, sy * a, z0), (sx * b, sy * b, z1), .05, SON, m, n=5); tx, ty = (-sy, sx); thanh(h, (sx * a, sy * a, z0), (tx * b, ty * b, z1), .026, SON, m, n=4); thanh(h, (sx * b, sy * b, z1), (tx * b, ty * b, z1), .026, SON, m, n=4)
    thanh(h, (0, 0, H), (0, 0, H + 1.8), .035, SON, THEP); h.cau(.12, .12, .14, 'SANG', '#ff5a44', T(0, 0, H + .12), u=8, v=6)
    for z in (H - .6, H - 2.4): thanh(h, (-1.2, 0, z), (1.2, 0, z), .045, GO, '#a86f41'); [h.tien([(.05, 0), (.07, .05), (.04, .16)], SON, TRANG, T(s * 1.1, 0, z), n=7) for s in (-1, 1)]
    for x, y in ((-4.2, -2.6), (1.5, -4.6), (.4, 4.6)): thanh(h, (0, 0, H * .72), (x, y, .1), .016, 'VC', '#5d6873', n=3); h.hop(.3, .3, .35, SON, DA, T(x, y, -.15), vat=.05)
    return h
def day_dien():
    """Dây từ nhà ra cột ăng-ten và vườn khí tượng, tọa độ thế giới"""
    h = Hinh('DayDien'); A = V(NHA)
    for y in (0, .35): day_vong(h, (-9.3, 11.4 + y, 6.1), (-11.6, 13.0 + y, 14.4), .4, .022, '#3d4650')
    for x, y, z in ((-11.2, 6.3, 2.25),): h.ong([((x, y, z - .3), .1, .1), ((x, y, z + 4.2), .075, .075)], GO, '#a86f41', n=8); h.hop(1.0, .09, .1, GO, '#8a5a36', T(x, y, z + 3.9), vat=.02); [h.tien([(.045, 0), (.06, .05), (.035, .14)], SON, TRANG, T(x + s * .4, y, z + 4.0), n=7) for s in (-1, 1)]
    for s in (-1, 1): day_vong(h, (-9.6, 7.4 + s * .2, 5.45), (-11.2 + s * .4, 6.3, 6.35), .2, .02, '#3d4650', 5); day_vong(h, (-11.2 + s * .4, 6.3, 6.35), (-14.95, 5 + s * .05, 7.7), .35, .02, '#3d4650')
    return h
def khi_tuong():
    """Vườn khí tượng rào trắng: lều Stevenson, thùng đo mưa, cột gió"""
    h = Hinh('KhiTuong'); W, D = 6.4, 5.4; h.hop(W + .3, D + .3, .3, SON, '#e3d3ae', T(0, 0, -.24), vat=.05); h.hop(W - .1, D - .1, .1, SON, '#a7c66c', T(0, 0, 0), vat=.03, toi=0)
    def rao(x0, y0, x1, y1):
        d = math.hypot(x1 - x0, y1 - y0); n = max(2, round(d / .42)); g = math.atan2(y1 - y0, x1 - x0)
        for z in (.3, .68): h.hop(d, .05, .09, SON, TRANG, T((x0 + x1) / 2, (y0 + y1) / 2, z, rz=g), vat=.012)
        for i in range(n + 1): x, y = x0 + (x1 - x0) * i / n, y0 + (y1 - y0) * i / n; h.hop(.13, .07, .88, SON, TRANG, T(x, y, .04, rz=g), vat=.02); h.tien([(.085, 0), (0.005, .12)], SON, TRANG, T(x, y, .92, rz=g + pi / 4), n=4)
    a, b = W / 2 - .1, D / 2 - .1; rao(-a, -b, -.6, -b); rao(.6, -b, a, -b); rao(-a, b, a, b); rao(-a, -b, -a, b); rao(a, -b, a, b)
    S = T(-1.7, -.6, .08)   # lều Stevenson
    for x in (-.42, .42):
        for y in (-.34, .34): h.hop(.09, .09, 1.2, SON, TRANG, S @ T(x, y), vat=.015)
    h.hop(1.12, .92, .08, SON, KEM, S @ T(0, 0, 1.18), vat=.02); h.hop(.86, .66, .8, SON, '#d9d2c0', S @ T(0, 0, 1.26), vat=0)
    for i in range(8):
        for s in (-1, 1): h.hop(1.0, .03, .11, SON, TRANG, S @ T(0, s * .41, 1.28 + i * .097, rx=s * .55), vat=0); h.hop(.03, .8, .11, SON, TRANG, S @ T(s * .5, 0, 1.28 + i * .097, ry=-s * .55), vat=0)
    for x in (-.5, .5):
        for y in (-.4, .4): h.hop(.08, .08, .86, SON, TRANG, S @ T(x, y, 1.24), vat=.015)
    h.hop(1.34, 1.1, .08, SON, KEM, S @ T(0, 0, 2.1, ry=.1), vat=.025); h.hop(1.4, 1.16, .06, SON, XANH, S @ T(0, 0, 2.2, ry=.1), vat=.02)
    h.tien([(.2, 0), (.2, .55), (.24, .6), (.24, .7), (.18, .7)], DONG, '#ffcf8a', T(1.9, -1.3, .08), n=16); h.tien([(.3, 0), (.3, .06)], SON, DA, T(1.9, -1.3, .04), n=14)   # đo mưa
    h.hop(.1, .1, 1.1, GO, '#a86f41', T(.5, -1.7, .05), vat=.02); h.tien([(.3, 0), (.3, .05), (.05, .06)], SON, KEM, T(.5, -1.7, 1.12), n=14); h.tam([(.5, -1.95, 1.18), (.5, -1.55, 1.18), (.5, -1.55, 1.42)], DONG, '#ffcf8a'); h.tam([(.5, -1.55, 1.42), (.5, -1.55, 1.18), (.5, -1.95, 1.18)], DONG, '#ffcf8a')   # đồng hồ nắng
    # cột gió ở (0, 1.8)
    h.hop(.7, .7, .3, SON, DA, T(0, 1.8, 0), vat=.06); h.ong([((0, 1.8, .2), .13, .13), ((0, 1.8, 3.2), .1, .1), ((0, 1.8, 3.25), .075, .075), ((0, 1.8, 6.62), .055, .055)], SON, TRANG, n=10); [h.ong([((0, 1.8, z), .115 - .004 * z, .115 - .004 * z), ((0, 1.8, z + .5), .113 - .004 * z, .113 - .004 * z)], SON, DO, n=10, nap=False) for z in (1.2, 2.6)]
    for i in range(12): h.hop(.42, .035, .035, SON, THEP, T(0, 1.68, .7 + i * .34), vat=0)
    for x, y in ((-2.6, 2.3), (2.6, 2.3), (0, -.9)): thanh(h, (0, 1.8, 5.0), (x, y, .1), .013, 'VC', '#5d6873', n=3)
    return h
def chen_gio():
    h = Hinh('ChenGio'); h.tien([(.07, -.05), (.09, .05), (.03, .14)], DONG, '#ffe09a', n=10)
    for i in range(4):
        g = i * pi / 2; c, s = math.cos(g), math.sin(g); thanh(h, (0, 0, .04), (c * .72, s * .72, .04), .022, SON, THEP); h.cau(.19, .19, .19, SON, DO if i % 2 == 0 else TRANG, T(c * .76, s * .76, .04, rz=g), u=12, v=7, meo=lambda p: (p.x, min(p.y, .03), p.z))
    return h
def chong_chong():
    """Mũi tên gió: đầu nhọn chỉ -Y khi góc xoay bằng 0 (chỉ về phía gió thổi tới)"""
    h = Hinh('ChongChong'); h.tien([(.07, -.12), (.09, 0), (.06, .12)], DONG, '#ffe09a', n=10); thanh(h, (0, -1.0, 0), (0, .8, 0), .035, SON, '#3a3a40')
    h.ong([((0, -1.42, 0), .005, .005), ((0, -.98, 0), .17, .17)], SON, DO, n=8); z = .34
    for y0, y1 in ((.5, 1.25),): b = bmesh.new(); vs = [b.verts.new((x, y, zz)) for x in (-.025, .025) for y, zz in ((y0, -z * .4), (y0, z * .4), (y1, z), (y1 - .2, 0), (y1, -z))]; b.faces.new(vs[:5]); b.faces.new(vs[5:][::-1]); [b.faces.new((vs[i], vs[(i + 1) % 5], vs[5 + (i + 1) % 5], vs[5 + i])) for i in range(5)]; bmesh.ops.recalc_face_normals(b, faces=b.faces); b.normal_update(); b.faces.index_update(); h.nhap(b, SON, DO)
    return h
def hai_dang():
    h = Hinh('HaiDang'); h.tien([(3.3, -1.2), (3.3, .3), (3.1, .42)], SON, DA, n=28); h.tien([(2.75, .42), (2.75, .9), (2.5, 1.02)], SON, '#e9d7b4', n=28); R = lambda z: 1.35 + 1.0 * (1 - z / 15) ** 1.35
    zs = [1.0, 4.3, 7.0, 9.8, 12.3, 14.9]
    for i, (a, b) in enumerate(zip(zs, zs[1:])): h.tien([(R(a + (b - a) * t / 3), a + (b - a) * t / 3) for t in range(4)], SON, TRANG if i % 2 == 0 else DO, n=28, nap=False, toi=.12)
    h.tien([(1.4, 14.7), (1.55, 14.9), (2.15, 15.3), (2.25, 15.36), (2.25, 15.52), (1.3, 15.54)], SON, KEM, n=28)
    for i in range(20): g = i * pi / 10; thanh(h, (2.1 * math.cos(g), 2.1 * math.sin(g), 15.5), (2.1 * math.cos(g), 2.1 * math.sin(g), 16.45), .035, SON, '#3f4a55', n=5)
    for z in (16.0, 16.45): h.vong(2.1, .045, SON, '#3f4a55', T(0, 0, z), n=30, m=5)
    h.tien([(1.3, 15.5), (1.3, 16.1), (1.36, 16.16)], SON, DO, n=24); h.tien([(1.16, 16.1), (1.16, 18.0)], 'KINH', '#ffe9b0', n=16, toi=0)
    for i in range(8): g = i * pi / 4; thanh(h, (1.2 * math.cos(g), 1.2 * math.sin(g), 16.1), (1.2 * math.cos(g), 1.2 * math.sin(g), 18.05), .05, SON, '#3f4a55', n=5)
    h.cau(.55, .55, .68, 'SANG', '#fff0b4', T(0, 0, 17.1), u=14, v=9); h.tien([(.3, 16.1), (.36, 16.42)], DONG, '#ffe09a', n=12)
    h.tien([(1.55, 18.0), (1.6, 18.12), (1.35, 18.6), (.85, 19.05), (.3, 19.3), (.22, 19.5)], SON, DO, n=24); h.cau(.24, .24, .24, DONG, '#ffe09a', T(0, 0, 19.62), u=10, v=7); thanh(h, (0, 0, 19.8), (0, 0, 21.0), .03, SON, THEP)
    h.hop(1.3, .5, 2.3, SON, KEM, T(0, -2.45, .9), vat=.08); h.hop(.95, .2, 1.95, GO, '#8a5a36', T(0, -2.68, .92), vat=.03); h.cau(.05, .05, .05, DONG, '#ffe09a', T(.32, -2.82, 1.8), u=8, v=5); [h.hop(1.7 + .3 * i, .5, .24, SON, '#e9d7b4', T(0, -3.0 - .35 * i, .66 - .24 * i), vat=.04) for i in range(3)]
    for z, g in ((5.6, -.35), (8.4, .5), (11.2, -.35)): q = T(0, 0, z, rz=g) @ T(0, -R(z) + .06); h.hop(.62, .3, .95, SON, KEM, q, vat=.06); h.hop(.4, .3, .7, 'SANG', DEN, q @ T(0, -.03, .12), vat=.03, toi=0)
    return h
def cau_tau():
    """Cầu tàu gỗ, tâm ở mép bờ, vươn ra +Y"""
    h = Hinh('CauTau'); L = 19; r = random.Random(3)
    for i in range(int(L / .42)): h.hop(2.5 + r.uniform(-.1, .1), .38, .1, GO, ('#c98d55', '#b87c48', '#d79f66')[r.randrange(3)], T(r.uniform(-.04, .04), i * .42, 1.12 + r.uniform(-.012, .012), rz=r.uniform(-.015, .015)), vat=.025)
    for x in (-1.0, 1.0): h.hop(.18, L, .2, GO, '#8a5a36', T(x, L / 2 - .2, .92), vat=.03)
    for i in range(7):
        y = .4 + i * 3.0
        for x in (-1.22, 1.22): top = 2.0 if i % 2 == 0 else 1.5; h.ong([((x, y, -2.4), .16, .16), ((x, y, top), .14, .14)], GO, '#94603a', n=9); h.ong([((x, y, top - .02), .17, .17), ((x, y, top + .07), .15, .15)], SON, TRANG, n=9)
        h.hop(2.7, .14, .16, GO, '#8a5a36', T(0, y, .78), vat=.02)
    for i in range(3):
        for x in (-1.22, 1.22): day_vong(h, (x, .4 + i * 6, 1.85), (x, 6.4 + i * 6, 1.85), .32, .035, '#e6cf9c')
    h.ong([((-1.22, 18.4, 1.9), .07, .07), ((-1.22, 18.4, 3.9), .055, .055), ((-.8, 18.4, 4.05), .045, .045)], SON, '#3f4a55', n=8); h.tien([(.05, 0), (.15, .08), (.16, .32), (.05, .42)], 'SANG', DEN, T(-.8, 18.4, 3.6), n=10, toi=0); h.tien([(.2, 0), (.04, .16)], SON, '#3f4a55', T(-.8, 18.4, 4.0), n=10)
    for x, y, s, g in ((.7, 15.6, .7, .2), (.75, 14.7, .6, -.3), (.72, 15.3, .5, .6)): z = 1.22 if s > .55 else 1.92; h.hop(s, s, s, GO, '#d0985e', T(x, y, z, rz=g), vat=.03); [h.hop(s + .03, s + .03, .07, GO, '#8a5a36', T(x, y, z + k * (s - .07), rz=g), vat=.012) for k in (0, 1)]
    h.tien([(.3, 0), (.36, .25), (.36, .5), (.3, .75)], GO, '#b87c48', T(-.65, 13.6, 1.22), n=14); [h.vong(.345, .025, SON, THEP2, T(-.65, 13.6, 1.22 + z), n=16, m=4) for z in (.14, .6)]
    h.vong(.3, .05, SON, '#e6cf9c', T(.4, 17.6, 1.27), n=16, m=5); h.vong(.24, .05, SON, '#d8bd86', T(.42, 17.6, 1.35), n=14, m=5)
    return h
VAT = {'Nen': nen, 'Tram': nha, 'TuongTruoc': tuong_truoc, 'Mai': mai, 'MayPhat': may_phat, 'BanDien': ban_dien, 'BanhDa': banh_da, 'PhongVuBieu': phong_vu_bieu, 'CotSong': cot_song, 'DayDien': day_dien, 'KhiTuong': khi_tuong, 'ChenGio': chen_gio, 'ChongChong': chong_chong, 'HaiDang': hai_dang, 'CauTau': cau_tau}

bpy.ops.wm.read_factory_settings(use_empty=True); a = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []; tong = 0
for t, f in VAT.items():
    o = f().xong(t, 40); o.location = CHO[t]; n = sum(len(p.vertices) - 2 for p in o.data.polygons); tong += n; print('[tram]', t, n, len(o.data.materials))
print('[tram] tổng', tong)
if '--anh' in a:
    s = bpy.context.scene; s.render.engine = 'BLENDER_WORKBENCH'; s.display.shading.light = 'STUDIO'; s.display.shading.color_type = 'VERTEX'; s.display.shading.show_cavity = True; s.display.shading.show_shadows = True; s.view_settings.view_transform = 'Standard'; s.render.resolution_x, s.render.resolution_y = 900, 620
    cam = bpy.data.objects.new('m', bpy.data.cameras.new('m')); s.collection.objects.link(cam); s.camera = cam; cam.data.clip_end = 500; cam.data.lens = 40
    for i, (c, n, an) in enumerate((((12, -14, 12), (-3, 9, 4), ()), ((4, -6, 14), (-2.5, 10.5, 3), ('Mai', 'TuongTruoc')), ((-5.6, 5.2, 5.6), (-5.6, 10.5, 3.6), ('Mai', 'TuongTruoc')), ((4, 6, 5.2), (1, 13, 4), ('Mai', 'TuongTruoc')), ((-9, -8, 9), (-16, 6, 4), ()), ((-8, 2, 14), (-26, 24, 9), ()), ((24, 28, 9), (8, 43, 1), ()))):
        for o in bpy.data.objects: o.hide_render = o.name in an
        cam.location = c; cam.rotation_euler = (V(n) - V(c)).to_track_quat('-Z', 'Y').to_euler(); s.render.filepath = os.path.join(GOC, 'Screenshots', f'tram_{i}.png'); bpy.ops.render.render(write_still=True)
else: bpy.ops.export_scene.fbx(filepath=os.path.join(GOC, 'Assets', 'HaiTrinhKy', 'Art', 'Models', 'Tram48860.fbx'), object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', colors_type='LINEAR', bake_anim=False, add_leaf_bones=False)
