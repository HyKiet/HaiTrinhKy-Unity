# Dựng Trạm 48860 trên đảo Hoàng Sa (chương 2): nhà trạm kiểu Đông Dương, máy phát, cột ăng-ten, vườn khí tượng, hải đăng, cầu tàu.
# Chạy: blender -b --factory-startup -P Tools/dung-tram.py -- [--anh]     → Art/Models/Tram48860.fbx     (--anh: chỉ chụp thử vào Screenshots/tram_*.png)
# Mỗi vật là một object có tâm xoay riêng; GameBuilder.Canh("TramBao") thay vật cùng tên của bản web và thêm vật mới. Đổi chỗ đứng thì sửa CHO.
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from hinh import *
from tram_chitiet import bo_sung, thap
import tram_noithat as nt

class LuoiTram(Hinh):
    # Giữ vát ở cạnh nhìn rõ. Mỗi thanh mảnh bỏ vát tiết kiệm 32 tam giác.
    def hop(self, x, y, z, slot, mau='#ffffff', M=None, vat=.012, **k):
        if min(x, y, z) < .145 or vat < .025:
            vat = 0
        super().hop(x, y, z, slot, mau, M, vat=vat, **k)

GOC = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')
GO = SON
VOI, KEM, VIEN, DAN, XANH, XANH2, NGOI, NGOI2 = '#f4bb65', '#fff4dc', '#e2c592', '#caa877', '#3f8f7c', '#2f6f66', '#bf5434', '#a63d2c'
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
    # Cửa chính có bộ cánh riêng. Chỉ dùng chung khung xây với cửa sổ.
    if di:
        for s in (-1, 1):
            D = M @ T(s*.351, -.044, .017)
            h.hop(.695,.11,cao-.034,SON,'#153f48',D,vat=0)
            for z, height in ((.09,.58),(.78,1.05),(1.94,.36)):
                h.hop(.53,.04,height,SON,XANH,D@T(0,-.07,z),vat=0)
                h.hop(.443,.024,height-.083,SON,'#1c5553',D@T(0,-.1,z+.042),vat=0)
            for j in (-1,0,1):
                h.hop(.03,.026,.268,SON,'#d69b56',D@T(j*.117,-.117,1.984),vat=0)
            for z in (.24,1.99):
                h.hop(.104,.032,.125,SON,'#374344',D@T(s*.326,-.073,z),vat=0)
            H = D@T(-s*.269,-.121,.87)
            h.hop(.093,.045,.31,SON,'#b4763f',H,vat=0)
            for z in (.055,.256):
                h.hop(.042,.092,.036,SON,VANGD,H@T(0,-.064,z),vat=0)
            h.hop(.043,.046,.231,SON,VANGD,H@T(0,-.108,.058),vat=0)
        return
    h.hop(rong-.09,.019,cao,KINH,'#ffe2a8',M@T(0,.067,0),vat=0,toi=0)
    h.hop(.056,.088,cao,SON,XANH2,M,vat=0)
    for s in (-1,1):
        for z in (.34,.68):
            h.hop(rong/2-.067,.072,.05,SON,XANH2,M@T(s*(rong/4-.007),0,cao*z),vat=0)
        w = rong/2
        C = M@T(s*(rong/2+.084),-day/2-.074,.03,rz=-s*mo)@T(s*w/2)
        # Hai đố dọc chạy suốt, ba đố ngang nằm lọt lòng. Lá nghiêng có bề dày.
        for x in (-w/2+.036,w/2-.036):
            h.hop(.072,.076,cao-.06,SON,XANH2,C@T(x),vat=0)
        for z in (0,.705,1.41):
            h.hop(w-.144,.07,.08,SON,XANH,C@T(0,0,z),vat=0)
        for z in (.101,.806):
            for j in range(4):
                h.hop(w-.144,.021,.148,SON,'#55a98e',C@T(0,.037,z+j*.151,rx=.52),vat=0,toi=.28)
        for z in (.192,1.217):
            h.hop(.09,.037,.073,SON,'#bf904a',C@T(-s*(w/2-.027),-.052,z),vat=0)

def tuong(h, M, dai, cao, day, lo, mau=VOI):
    """Tường dọc theo x (gốc giữa chân tường), lo: [(x, rong, z0, cao)]"""
    x0 = -dai / 2
    def o(a, b, c, d):
        if b - a > .01 and d - c > .01: h.hop(b - a, day, d - c, SON, mau, M @ T((a + b) / 2, 0, c), vat=0, toi=.1, tran=.015)
    for x, w, z0, c in sorted(lo):
        left, right = x-w/2, x+w/2
        o(x0, left, 0, cao)
        # Bậu dày 12 cm, đà trên dày 16 cm. Kết thúc tường trong khối
        # đá để cả hai mặt nằm ngang đều khuất, kể cả khi nhìn sát từ dưới.
        if z0 > 0:
            o(left, right, 0, z0-.10)
        o(left, right, z0+c+.14, cao)
        x0 = right
    o(x0, dai / 2, 0, cao)
    if any(z == 0 for _,_,z,_ in lo):
        for sign in (-1,1):
            h.hop(dai/2-.72,day+.1,.42,SON,DAN,M@T(sign*(dai/4+.39)),vat=.04)
    else:
        h.hop(dai+.06,day+.1,.42,SON,DAN,M,vat=.04)
    h.hop(dai + .1, day + .16, .2, SON, KEM, M @ T(0, 0, cao - .2), vat=.05)
def cot(h, x, y, z, cao, r=.2, mau=KEM):
    M = T(x, y, z); h.hop(r * 3, r * 3, .22, SON, VIEN, M, vat=.05); h.tien([(r * 1.25, .2), (r * 1.3, .3), (r, .38), (r * 1.06, cao * .4), (r * .84, cao - .34), (r * 1.15, cao - .3), (r * 1.3, cao - .2)], SON, mau, M, n=14); h.hop(r * 3.1, r * 3.1, .2, SON, VIEN, M @ T(0, 0, cao - .2), vat=.05)
F = .35; TC = 3.45   # mặt sàn, chiều cao tường
def nen():
    h = LuoiTram('Nen'); hop2(h, -7.5, 7.5, -6.7, 4.5, -1.1, F - .1, SON, DA, vat=.1); hop2(h, -7.62, 7.62, -6.82, 4.62, F - .16, F, SON, '#e9d7b4', vat=.06)
    for i in range(11):   # đá ốp chân nền
        for z in (-.62, -.3): x = -6.9 + i * 1.38 + (.4 if z > -.5 else 0); h.hop(1.2, .1, .27, SON, ('#cbbda5', '#a99b86', '#bfb09a')[(i + (z > -.5)) % 3], T(min(x, 6.7), -6.74, z), vat=.05)
    for i in range(3): hop2(h, -1.5 - i * .14, 1.5 + i * .14, -7.15 - i * .36, -6.6, -1.0, F - .13 - i * .15, SON, '#e9d7b4', vat=.05)
    r = random.Random(4)
    for i in range(15):   # lối đi lát đá ra sân
        y = -8.6 - i * .72; h.tien([(.46, -.1), (.5, 0), (.42, .05)], SON, ('#d9cbb0', '#c7b89c', '#e6d9bf')[i % 3], T(.45 * math.sin(i * 1.4) + r.uniform(-.15, .15), y, -.16 - .006 * i, rz=r.random() * 3), n=6, bet=.72)
    return h
def nha():
    h = LuoiTram('Tram'); h.luoi_phang(13.8, 7.8, 14, 8, 'T_Go', '#ffdcae', T(0, 0, F + .012), do=lambda u, v: .62 + .38 * min(1, 5 * min(u, 1 - u, v, 1 - v)))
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
    nt.truc(h)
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
    h = LuoiTram('TuongTruoc'); W = T(0, -3.88, F); lo = [(-5.2, 1.1, 1.0, 1.55), (-2.7, 1.1, 1.0, 1.55), (2.7, 1.1, 1.0, 1.55), (5.2, 1.1, 1.0, 1.55), (0, 1.5, 0, 2.45)]; tuong(h, W, 14, TC, .24, lo)
    for x, *_ in lo[:4]: cua(h, W @ T(x, 0, 1), 1.1, 1.55, .24)
    cua(h, W, 1.5, 2.45, .24, di=True)
    for x in (-6.9, -3.95, -1.35, 1.35, 3.95, 6.9): cot(h, x, -6.25, F, 2.62)
    h.hop(14.5, .34, .26, SON, KEM, T(0, -6.25, F + 2.62), vat=.06); h.hop(14.6, .4, .08, SON, VIEN, T(0, -6.25, F + 2.86), vat=.03)
    for a, b in ((-6.9, -3.95), (-3.95, -1.35), (1.35, 3.95), (3.95, 6.9)):   # lan can con tiện, vòm mảnh trên cao
        h.hop(b - a - .3, .16, .1, SON, KEM, T((a + b) / 2, -6.25, F + .8), vat=.03); n = int((b - a) / .36)
        for i in range(n): x = a + .3 + (b - a - .6) * i / (n - 1); h.tien([(.06, .02), (.035, .16), (.075, .38), (.04, .62), (.06, .8)], SON, TRANG, T(x, -6.25, F), n=5)
    h.hop(2.3, .16, .76, GO, '#562f21', T(0, -6.53, 2.38), vat=.03)   # biển tên trạm
    x, z = 1.09, .33; h.tam([(-x, -6.618, 2.76 - z), (x, -6.618, 2.76 - z), (x, -6.618, 2.76 + z), (-x, -6.618, 2.76 + z)], 'T_Enamel_48860', uv=[(0, 0), (1, 0), (1, 1), (0, 1)])
    for x in (-1.21,1.21):
        L = T(x,-4.02,F+1.81)
        h.hop(.142,.074,.31,SON,'#243a40',L@T(0,0,.135),vat=0)
        h.hop(.05,.27,.046,SON,'#394a4d',L@T(0,-.137,.369),vat=0)
        B = L@T(0,-.26)
        h.tien([(.085,.052),(.122,.091),(.122,.288),(.091,.336)],SANG,DEN,B,n=8,toi=0)
        h.tien([(.035,0),(.139,.048),(.132,.087)],SON,'#354445',B,n=8)
        h.tien([(.162,.298),(.166,.33),(.071,.417),(.042,.44)],SON,'#273e41',B,n=8)
        for z in (.075,.30):
            h.tien([(.137,z),(.137,z+.018)],SON,VANGD,B,n=8,nap=False)
        for i in range(4):
            h.hop(.017,.017,.22,SON,'#465052',B@T(rz=pi/4+i*pi/2)@T(.124,0,.09),vat=0)
    for x, m in ((-6.2, '#c96a43'), (6.2, '#c96a43')): h.tien([(.2, 0), (.32, .3), (.3, .42), (.35, .5), (.28, .5)], SON, m, T(x, -5.5, F), n=14); [h.cau(.3 - .05 * i, .28 - .04 * i, .26, SON, ('#4f9a4e', '#6fb85a', '#8fd06a')[i], T(x + (.1, -.12, .02)[i], -5.5 + (.05, .02, -.06)[i], F + .66 + i * .2), u=9, v=6) for i in range(3)]
    h.hop(1.4, .42, .07, GO, '#c0814a', T(-4.0, -4.5, F + .44), vat=.02); [h.hop(.09, .36, .44, GO, '#9a6238', T(-4.0 + s * .55, -4.5, F), vat=.02) for s in (-1, 1)]
    return h
def ngoi(h, goc, len_, sang, dai, r=.21, buoc=.62):
    """Một dải ngói ống từ mép (goc) theo hướng dốc len_ dài `dai`; sang: hướng ngang"""
    len_, sang = V(len_).normalized(), V(sang).normalized(); up = sang.cross(len_); up = up if up.z > 0 else -up; goc = V(goc); n = max(1, round(dai / buoc))
    for i in range(n):
        a, b = dai * i / n, min(dai, dai * (i + 1) / n + .05); b_ = bmesh.new(); vs = []
        for t, k, nang in ((a, 1.06, .05), (b, .92, 0)): vs.append([b_.verts.new(goc + len_ * t + sang * (math.cos(g) * r * k) + up * (math.sin(g) * r * .62 * k + nang)) for g in (pi * j / 3 for j in range(4))])
        for j in range(3): b_.faces.new((vs[0][j], vs[0][j + 1], vs[1][j + 1], vs[1][j]))
        b_.faces.new(vs[0]); bmesh.ops.recalc_face_normals(b_, faces=b_.faces); b_.normal_update()
        if sum(f.normal.dot(up) for f in b_.faces) < 0: bmesh.ops.reverse_faces(b_, faces=b_.faces); b_.normal_update()
        b_.faces.index_update(); m = h.r.random(); h.nhap(b_, SON, NGOI if m < .55 else NGOI2 if m < .8 else '#da6640', toi=.22, tran=.02)
def mai():
    h = LuoiTram('Mai'); X, Y, Z0, Z1, S = 7.85, 4.85, F + TC - .08, F + TC + 2.95, 3.1; dY, dZ, dX = Y, Z1 - Z0, X - S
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
    h = LuoiTram('MayPhat')
    nt.engine(h)
    return h


def ban_dien():
    h = LuoiTram('BanDien')
    nt.dai_dien(h)
    return h


def banh_da():
    h = LuoiTram('BanhDa')
    nt.flywheel(h)
    return h


def phong_vu_bieu():
    h = LuoiTram('PhongVuBieu')
    nt.barometer(h)
    return h


# ───────── Ngoài sân ─────────
def cot_song():
    """Cột ăng-ten giàn thép sơn đỏ trắng, tâm ở chân cột (để ngả được)"""
    h = LuoiTram('CotSong'); H = 14.5; h.hop(1.7, 1.7, .45, SON, DA, T(0, 0, -.25), vat=.08); w = lambda z: .55 * (1 - z / H) + .09; n = 9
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
    h = LuoiTram('DayDien'); A = V(NHA)
    for y in (0, .35): day_vong(h, (-9.3, 11.4 + y, 6.1), (-11.6, 13.0 + y, 14.4), .4, .022, '#3d4650')
    for x, y, z in ((-11.2, 6.3, 2.25),): h.ong([((x, y, z - .3), .1, .1), ((x, y, z + 4.2), .075, .075)], GO, '#a86f41', n=8); h.hop(1.0, .09, .1, GO, '#8a5a36', T(x, y, z + 3.9), vat=.02); [h.tien([(.045, 0), (.06, .05), (.035, .14)], SON, TRANG, T(x + s * .4, y, z + 4.0), n=7) for s in (-1, 1)]
    for s in (-1, 1): day_vong(h, (-9.6, 7.4 + s * .2, 5.45), (-11.2 + s * .4, 6.3, 6.35), .2, .02, '#3d4650', 5); day_vong(h, (-11.2 + s * .4, 6.3, 6.35), (-14.95, 5 + s * .05, 7.7), .35, .02, '#3d4650')
    return h
def khi_tuong():
    """Vườn khí tượng rào trắng: lều Stevenson, thùng đo mưa, cột gió"""
    h = LuoiTram('KhiTuong'); W, D = 6.4, 5.4; h.hop(W + .3, D + .3, .3, SON, '#e3d3ae', T(0, 0, -.24), vat=.05); h.hop(W - .1, D - .1, .1, SON, '#a7c66c', T(0, 0, 0), vat=.03, toi=0)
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
    h = LuoiTram('ChenGio'); h.tien([(.07, -.05), (.09, .05), (.03, .14)], DONG, '#ffe09a', n=10)
    for i in range(4):
        g = i * pi / 2; c, s = math.cos(g), math.sin(g); thanh(h, (0, 0, .04), (c * .72, s * .72, .04), .022, SON, THEP); h.cau(.19, .19, .19, SON, DO if i % 2 == 0 else TRANG, T(c * .76, s * .76, .04, rz=g), u=12, v=7, meo=lambda p: (p.x, min(p.y, .03), p.z))
    return h
def chong_chong():
    """Mũi tên gió: đầu nhọn chỉ -Y khi góc xoay bằng 0 (chỉ về phía gió thổi tới)"""
    h = LuoiTram('ChongChong'); h.tien([(.07, -.12), (.09, 0), (.06, .12)], DONG, '#ffe09a', n=10); thanh(h, (0, -1.0, 0), (0, .8, 0), .035, SON, '#3a3a40')
    h.ong([((0, -1.42, 0), .005, .005), ((0, -.98, 0), .17, .17)], SON, DO, n=8); z = .34
    for y0, y1 in ((.5, 1.25),): b = bmesh.new(); vs = [b.verts.new((x, y, zz)) for x in (-.025, .025) for y, zz in ((y0, -z * .4), (y0, z * .4), (y1, z), (y1 - .2, 0), (y1, -z))]; b.faces.new(vs[:5]); b.faces.new(vs[5:][::-1]); [b.faces.new((vs[i], vs[(i + 1) % 5], vs[5 + (i + 1) % 5], vs[5 + i])) for i in range(5)]; bmesh.ops.recalc_face_normals(b, faces=b.faces); b.normal_update(); b.faces.index_update(); h.nhap(b, SON, DO)
    return h
def hai_dang():
    h = LuoiTram('HaiDang')
    thap(h)
    h.tien([(1.4, 14.7), (1.55, 14.9), (2.15, 15.3), (2.25, 15.36), (2.25, 15.52), (1.3, 15.54)], SON, KEM, n=28)
    for i in range(20): g = i * pi / 10; thanh(h, (2.1 * math.cos(g), 2.1 * math.sin(g), 15.5), (2.1 * math.cos(g), 2.1 * math.sin(g), 16.45), .035, SON, '#3f4a55', n=5)
    for z in (16.0, 16.45): h.vong(2.1, .045, SON, '#3f4a55', T(0, 0, z), n=20, m=4)
    h.tien([(1.3, 15.5), (1.3, 16.1), (1.36, 16.16)], SON, DO, n=24); h.tien([(1.16, 16.1), (1.16, 18.0)], 'KINH', '#ffe9b0', n=16, toi=0)
    for i in range(8): g = i * pi / 4; thanh(h, (1.2 * math.cos(g), 1.2 * math.sin(g), 16.1), (1.2 * math.cos(g), 1.2 * math.sin(g), 18.05), .05, SON, '#3f4a55', n=5)
    h.cau(.55, .55, .68, 'SANG', '#fff0b4', T(0, 0, 17.1), u=14, v=9); h.tien([(.3, 16.1), (.36, 16.42)], DONG, '#ffe09a', n=12)
    h.tien([(1.55, 18.0), (1.6, 18.12), (1.35, 18.6), (.85, 19.05), (.3, 19.3), (.22, 19.5)], SON, DO, n=24); h.cau(.24, .24, .24, DONG, '#ffe09a', T(0, 0, 19.62), u=10, v=7); thanh(h, (0, 0, 19.8), (0, 0, 21.0), .03, SON, THEP)
    return h
def cau_tau():
    """Cầu tàu gỗ, tâm ở mép bờ, vươn ra +Y"""
    h = LuoiTram('CauTau'); L = 19; r = random.Random(3)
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

def luu_nguon(folder):
    """Lưu bản làm việc có viewport màu đỉnh. Không xuất bản sao vào FBX."""
    from mathutils import Vector
    scene = bpy.context.scene
    scene.view_settings.view_transform = 'Standard'
    scene.display.shading.color_type = 'VERTEX'
    bpy.context.preferences.filepaths.save_version = 0
    groups = {
        'Tram48860': list(CHO),
        'MayPhat': ['MayPhat','BanhDa'],
        'BanDien': ['BanDien'],
        'PhongVuBieu': ['PhongVuBieu'],
        'HaiDang': ['HaiDang'],
        'CauTau': ['CauTau'],
        'VuonKhiTuong': ['KhiTuong','ChenGio','ChongChong'],
        'NhaTram': ['Tram','Mai','Nen','TuongTruoc','MayPhat','BanhDa','BanDien','PhongVuBieu'],
    }
    # Bàn và bản đồ được gộp vào Tram trong game, tách thành bản làm việc cho artist.
    desk = LuoiTram('BanTruc')
    desk.slot.extend(['T_Go', SON, KINH])
    nt.truc(desk)
    model = desk.xong('BanTruc',40)
    positions = dict(CHO, BanTruc=NHA)
    groups['BanTruc'] = ['BanTruc']
    objects = {obj.name:obj for obj in scene.objects}
    for name,names in groups.items():
        origin = Vector((0,0,0)) if name == 'Tram48860' else Vector(positions[names[0]])
        if name == 'BanTruc': origin += Vector((3.16,2.789,.362))
        for key,obj in objects.items():
            if key in names:
                obj.location = Vector(positions[key])-origin
            else:
                scene.collection.objects.unlink(obj)
        bpy.context.view_layer.update()
        pts=[obj.matrix_world@Vector(p) for obj in scene.objects for p in obj.bound_box]
        lo=Vector(map(min,zip(*pts)))
        hi=Vector(map(max,zip(*pts)))
        for area in bpy.context.screen.areas:
            if area.type == 'VIEW_3D':
                space=area.spaces.active
                space.shading.type='SOLID'
                space.shading.color_type='VERTEX'
                space.shading.show_cavity=True
                space.overlay.show_overlays=False
                view=space.region_3d
                view.view_location=(lo+hi)*.5
                view.view_distance=(hi-lo).length*1.28
                view.view_rotation=Vector((.44,1,-.38)).to_track_quat('-Z','Y')
        bpy.ops.wm.save_as_mainfile(filepath=os.path.join(folder,name+'.blend'),copy=True,compress=True)
        for key,obj in objects.items():
            if key not in names:
                scene.collection.objects.link(obj)
            obj.location=positions[key]
        bpy.context.view_layer.update()
    bpy.data.objects.remove(model,do_unlink=True)

bpy.ops.wm.read_factory_settings(use_empty=True); a = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []; tong = 0
for t, f in VAT.items():
    h = f()
    bo_sung(h)
    o = h.xong(t, 40); o.location = CHO[t]; n = sum(len(p.vertices) - 2 for p in o.data.polygons); tong += n; print('[tram]', t, n, len(o.data.materials))
print('[tram] tổng', tong)
if '--anh' in a:
    s = bpy.context.scene; s.render.engine = 'BLENDER_WORKBENCH'; s.display.shading.light = 'STUDIO'; s.display.shading.color_type = 'VERTEX'; s.display.shading.show_cavity = True; s.display.shading.show_shadows = True; s.view_settings.view_transform = 'Standard'; s.render.resolution_x, s.render.resolution_y = 900, 620
    cam = bpy.data.objects.new('m', bpy.data.cameras.new('m')); s.collection.objects.link(cam); s.camera = cam; cam.data.clip_end = 500; cam.data.lens = 40
    for i, (c, n, an) in enumerate((((12, -14, 12), (-3, 9, 4), ()), ((4, -6, 14), (-2.5, 10.5, 3), ('Mai', 'TuongTruoc')), ((-5.6, 5.2, 5.6), (-5.6, 10.5, 3.6), ('Mai', 'TuongTruoc')), ((4, 6, 5.2), (1, 13, 4), ('Mai', 'TuongTruoc')), ((-9, -8, 9), (-16, 6, 4), ()), ((-8, 2, 14), (-26, 24, 9), ()), ((24, 28, 9), (8, 43, 1), ()))):
        for o in bpy.data.objects: o.hide_render = o.name in an
        cam.location = c; cam.rotation_euler = (V(n) - V(c)).to_track_quat('-Z', 'Y').to_euler(); s.render.filepath = os.path.join(GOC, 'Screenshots', f'tram_{i}.png'); bpy.ops.render.render(write_still=True)
else:
    folder = os.path.abspath(os.path.join(GOC, 'ArtSource', 'Ch2', 'Buildings'))
    os.makedirs(folder, exist_ok=True)
    luu_nguon(folder)
    if '--nguon' not in a:
        bpy.ops.export_scene.fbx(filepath=os.path.join(GOC, 'Assets', 'HaiTrinhKy', 'Art', 'Models', 'Tram48860.fbx'), object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', colors_type='LINEAR', bake_anim=False, add_leaf_bones=False)
