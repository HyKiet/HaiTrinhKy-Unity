# Dựng khối 3D TẠM cho những gì artist chưa làm ở Phòng Lưu trữ, và Thực tập sinh. Artist làm xong thì chép đè FBX cùng tên trong Art/Models.
# Chạy: blender -b --factory-startup -P Tools/dung-hinh-tam.py -- [--anh] [tên model...]     (bỏ trống = dựng hết)
# --anh: chỉ chụp thử vào Screenshots/hinh_<tên>.png, không ghi FBX.
# Quy ước: 1 đơn vị = 1 m, đáy ở z = 0, mặt trước quay về -Y. Tên vật liệu = tên ảnh trong Art/Textures.
import math, os, random, sys
import bpy, bmesh
from mathutils import Matrix, Vector as V

GOC = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')
pi = math.pi
def hx(h): return tuple(int(h[i:i + 2], 16) / 255 for i in (1, 3, 5))
def T(x=0, y=0, z=0, rx=0, ry=0, rz=0): return Matrix.Translation((x, y, z)) @ Matrix.Rotation(rz, 4, 'Z') @ Matrix.Rotation(ry, 4, 'Y') @ Matrix.Rotation(rx, 4, 'X')
GO, SAN, TUONG, DONG, GIAY, SON, KINH, SANG = 'T_GoToi', 'T_SanGo', 'T_TuongVoi', 'T_Dong', 'T_Giay', 'T_NetSon', 'KINH', 'SANG'
O_UV = {GO: 1.1, SAN: 2.2, TUONG: 2.6, DONG: .5, GIAY: .7, SON: .8}

DAU = Matrix.Translation((0, 0, 1.4)) @ Matrix.Diagonal((1.27, 1.25, 1.22, 1)) @ Matrix.Translation((0, 0, -1.443))   # đầu to hơn thật một chút cho ra dáng hoạt hình

class Hinh:
    """Gom nhiều khối thành một lưới: mỗi khối có vật liệu, màu đỉnh, UV theo mét và xương"""
    def __init__(s, ten): s.ten = ten; s.bm = bmesh.new(); s.mau = s.bm.loops.layers.float_color.new('Mau'); s.uv = s.bm.loops.layers.uv.new('UV'); s.dw = s.bm.verts.layers.deform.new('w'); s.slot = []; s.xuong = []; s.r = random.Random(ten)
    def _s(s, l, k):
        if k not in l: l.append(k)
        return l.index(k)
    def nhap(s, b, slot, mau, M=None, tho=None, vien=(), xuong=None, uv=None, toi=.2, tran=.05):
        """tho: trục thớ gỗ (0,1,2); vien: các mặt vát, tô sáng hơn; xuong: tên hoặc hàm(điểm) -> {tên: trọng số}"""
        vien = {f.index for f in vien} if vien else set(); mi = s._s(s.slot, slot); mau = hx(mau) if isinstance(mau, str) else mau
        zs = [v.co.z for v in b.verts]; z0, dz = min(zs), max(1e-4, max(zs) - min(zs)); du = (s.r.random(), s.r.random()); cu = O_UV.get(slot, 1)
        if tho is None: d = [max(v.co[i] for v in b.verts) - min(v.co[i] for v in b.verts) for i in range(3)]; tho = d.index(max(d))
        vs = {}
        if xuong == 'Head': M = DAU @ (M or Matrix())
        for v in b.verts:
            n = s.bm.verts.new((M @ v.co) if M else v.co); vs[v] = n
            if xuong:
                for k, w in ({xuong: 1} if isinstance(xuong, str) else xuong(v.co)).items(): n[s.dw][s._s(s.xuong, k)] = w
        for f in b.faces:
            try: g = s.bm.faces.new([vs[v] for v in f.verts])
            except ValueError: continue
            g.material_index = mi; k = s.r.uniform(1 - tran, 1 + tran) * (1.28 if f.index in vien else 1); ax = max(range(3), key=lambda i: abs(f.normal[i])); ngoai = [i for i in range(3) if i != ax]
            vv = tho if tho in ngoai else ngoai[1]; uu = [i for i in ngoai if i != vv][0]
            for l, m in zip(f.loops, g.loops):
                q = k * (1 - toi * (1 - (l.vert.co.z - z0) / dz)); m[s.mau] = (*[min(1, c * q) for c in mau], 1)
                m[s.uv].uv = uv(l.vert.co, f) if uv else (l.vert.co[uu] / cu + du[0], l.vert.co[vv] / cu + du[1])
        b.free()
    def hop(s, x, y, z, slot, mau='#ffffff', M=None, vat=.012, **k):
        """Hộp cạnh vát, đáy ở z=0"""
        b = bmesh.new(); bmesh.ops.create_cube(b, size=1); bmesh.ops.transform(b, matrix=Matrix.Translation((0, 0, z / 2)) @ Matrix.Diagonal((x, y, z, 1)), verts=b.verts); vien = ()
        vat = min(vat, min(x, y, z) * .3)
        if vat > 0: vien = [f for f in bmesh.ops.bevel(b, geom=b.edges[:], offset=vat, segments=1, affect='EDGES', profile=.5)['faces']]
        b.normal_update(); b.faces.index_update(); s.nhap(b, slot, mau, M, vien=vien, **k)
    def tien(s, ds, slot, mau='#ffffff', M=None, n=12, bet=1, **k):
        """Khối tiện: danh sách (bán kính, cao)"""
        s.ong([((0, 0, z), r, r * bet) for r, z in ds], slot, mau, M, n, phang=True, **k)
    def ong(s, ds, slot, mau='#ffffff', M=None, n=10, phang=False, nap=True, **k):
        """Ống qua các vòng (tâm, rx, ry). phang: vòng luôn nằm ngang; không thì vuông góc hướng đi"""
        b = bmesh.new(); vong = []
        for i, (c, rx, ry) in enumerate(ds):
            c = V(c); X, Y = V((1, 0, 0)), V((0, 1, 0))
            if not phang:
                h = (V(ds[min(i + 1, len(ds) - 1)][0]) - V(ds[max(i - 1, 0)][0])).normalized(); r = V((1, 0, 0)) if abs(h.x) < .9 else V((0, 0, 1)); Y = h.cross(r).normalized(); X = Y.cross(h)
            vong.append([b.verts.new(c + X * rx * math.cos(a) + Y * ry * math.sin(a)) for a in (2 * pi * (j + .5) / n for j in range(n))])
        for a, c in zip(vong, vong[1:]):
            for j in range(n): b.faces.new((a[j], a[(j + 1) % n], c[(j + 1) % n], c[j]))
        if nap: b.faces.new(vong[0][::-1]); b.faces.new(vong[-1])
        bmesh.ops.recalc_face_normals(b, faces=b.faces); b.normal_update(); b.faces.index_update(); s.nhap(b, slot, mau, M, **k)
    def cau(s, rx, ry, rz, slot, mau, M=None, u=10, v=7, meo=None, **k):
        b = bmesh.new(); bmesh.ops.create_uvsphere(b, u_segments=u, v_segments=v, radius=1)
        for p in b.verts:
            p.co = V((p.co.x * rx, p.co.y * ry, p.co.z * rz))
            if meo: p.co = V(meo(p.co))
        b.normal_update(); b.faces.index_update(); s.nhap(b, slot, mau, M, **k)
    def vong(s, R, r, slot, mau, M=None, n=20, m=6, cung=2 * pi, bet=1, **k):
        """Vòng xuyến (hoặc cung) nằm ngang; bet: bóp theo trục y"""
        kin = abs(cung) > 6.2; b = bmesh.new(); vs = []
        for i in range(n + (0 if kin else 1)): a = cung * i / n; vs.append([b.verts.new(((R + r * math.cos(t)) * math.cos(a), (R * bet + r * math.cos(t)) * math.sin(a), r * math.sin(t))) for t in (2 * pi * j / m for j in range(m))])
        for i in range(n):
            p, q = vs[i], vs[(i + 1) % len(vs)]
            for j in range(m): b.faces.new((p[j], q[j], q[(j + 1) % m], p[(j + 1) % m]))
        if not kin: b.faces.new(vs[0]); b.faces.new(vs[-1])
        bmesh.ops.recalc_face_normals(b, faces=b.faces); b.normal_update(); b.faces.index_update(); s.nhap(b, slot, mau, M, **k)
    def tam(s, ds, slot, mau='#ffffff', M=None, uv=None, **k):
        """Mặt phẳng qua các điểm"""
        b = bmesh.new(); vs = [b.verts.new(p) for p in ds]; b.faces.new(vs); b.normal_update(); b.faces.index_update(); q = {tuple(round(c, 4) for c in p): t for p, t in zip(ds, uv)} if uv else None
        s.nhap(b, slot, mau, M, uv=(lambda c, f: q[tuple(round(x, 4) for x in c)]) if q else None, toi=0, **k)
    def luoi_phang(s, x, y, nx, ny, slot, mau, M=None, do=None):
        """Tấm chia ô, do(u,v) -> độ sáng: tô bóng góc phòng vào màu đỉnh"""
        b = bmesh.new(); bmesh.ops.create_grid(b, x_segments=nx, y_segments=ny, size=.5); mi = s._s(s.slot, slot); mau = hx(mau); cu = O_UV.get(slot, 1); vs = {}
        for v in b.verts: vs[v] = s.bm.verts.new(M @ V((v.co.x * x, v.co.y * y, 0)))
        for f in b.faces:
            g = s.bm.faces.new([vs[v] for v in f.verts]); g.material_index = mi
            for l, m in zip(f.loops, g.loops): u, w = l.vert.co.x + .5, l.vert.co.y + .5; k = do(u, w) if do else 1; m[s.mau] = (*[c * k for c in mau], 1); m[s.uv].uv = (u * x / cu, w * y / cu)
        b.free()
    def chu(s, t, cao, slot, mau, M, day=.004, **k):
        c = bpy.data.curves.new('chu', 'FONT'); c.body = t; c.size = cao / .7; c.extrude = day; c.align_x = 'CENTER'; c.align_y = 'CENTER'; c.resolution_u = 2; o = bpy.data.objects.new('chu', c); bpy.context.collection.objects.link(o); bpy.context.view_layer.update()
        b = bmesh.new(); me = o.to_mesh(); b.from_mesh(me); o.to_mesh_clear(); bpy.data.objects.remove(o); b.normal_update(); b.faces.index_update(); s.nhap(b, slot, mau, M, toi=0, **k)
    def xong(s, ten=None, goc=42, khung=None):
        me = bpy.data.meshes.new(ten or s.ten)
        for m in s.slot: me.materials.append(bpy.data.materials.get(m) or bpy.data.materials.new(m))
        s.bm.to_mesh(me); s.bm.free(); me.color_attributes.active_color_index = 0; me.polygons.foreach_set('use_smooth', [True] * len(me.polygons)); me.set_sharp_from_angle(angle=math.radians(goc))
        o = bpy.data.objects.new(ten or s.ten, me); bpy.context.collection.objects.link(o)
        for x in s.xuong: o.vertex_groups.new(name=x)
        if khung: o.parent = khung; o.modifiers.new('Rig', 'ARMATURE').object = khung
        return o

# ───────── Nhân vật ─────────
def bo_xuong():
    """Cùng chỗ khớp với Cai thuyền, Thủy thủ nên dùng lại được dáng đi và cách cầm đồ nghề"""
    x = {'Hips': ((0, 0, .818), (0, 0, .965), None), 'Spine': ((0, 0, .965), (0, 0, 1.33), 'Hips'), 'Neck': ((0, 0, 1.33), (0, 0, 1.434), 'Spine'), 'Head': ((0, 0, 1.434), (0, 0, 1.7), 'Neck')}
    for s, b in ((-1, 'R'), (1, 'L')):
        vai, khuyu, co, tay = (s * .2, 0, 1.285), (s * .256, .0, 1.03), (s * .276, -.05, .79), (s * .28, -.07, .71); hong, goi, mat = (s * .095, 0, .86), (s * .108, -.012, .47), (s * .115, .012, .085)
        x['Upper' + b] = (vai, khuyu, 'Spine'); x['Fore' + b] = (khuyu, co, 'Upper' + b); x['Hand' + b] = (co, tay, 'Fore' + b); x['Thigh' + b] = (hong, goi, 'Hips'); x['Shin' + b] = (goi, mat, 'Thigh' + b); x['Foot' + b] = (mat, (s * .115, -.15, .04), 'Shin' + b)
    a = bpy.data.armatures.new('BoXuong'); o = bpy.data.objects.new('BoXuong', a); bpy.context.collection.objects.link(o); bpy.context.view_layer.objects.active = o; bpy.ops.object.mode_set(mode='EDIT')
    for n, (h, t, p) in x.items():
        e = a.edit_bones.new(n); e.head, e.tail = h, t
        if p: e.parent = a.edit_bones[p]
    bpy.ops.object.mode_set(mode='OBJECT'); return o, x
def chuyen(a, b, z0, z1): return lambda c: {a: max(0, min(1, (c.z - z0) / (z1 - z0))), b: 1 - max(0, min(1, (c.z - z0) / (z1 - z0)))}

def nguoi(ten, da, toc, ao, ao2, trong, quan, giay, vest=False):
    k, x = bo_xuong(); h = Hinh(ten); S = SON
    for s, b in ((-1, 'R'), (1, 'L')):
        th, sh, ft, up, fo, ha = (n + b for n in ('Thigh', 'Shin', 'Foot', 'Upper', 'Fore', 'Hand'))
        # Quần: ống liền, gập ở gối; gấu lật
        g = chuyen(th, sh, .43, .51); h.ong([((s * .09, .0, .9), .098, .112), ((s * .1, 0, .74), .096, .108), ((s * .106, -.008, .54), .077, .086), ((s * .108, -.01, .47), .073, .08), ((s * .112, .004, .3), .07, .078), ((s * .115, .01, .13), .066 if not vest else .07, .078)], S, quan, n=10, xuong=g)
        h.ong([((s * .115, .01, .1), .073, .085), ((s * .115, .01, .145), .075, .087)], S, ao2 if not vest else quan, n=10, xuong=sh)
        # Giày: đế sáng, mũi tròn
        h.cau(.058, .135, .062, S, giay, T(s * .118, -.05, .055), u=10, v=6, meo=lambda c: (c.x, c.y, max(c.z, -.03) + (.03 if c.y > .02 else 0)), xuong=ft)
        h.hop(.098, .235, .026, S, '#e9e2d0' if not vest else '#17120f', T(s * .118, -.05, .0), vat=.012, xuong=ft)
        if not vest: h.hop(.05, .09, .012, S, '#f2ead6', T(s * .118, -.1, .108, rx=.35), vat=.004, xuong=ft)
        # Tay áo
        vai, kh, co, _ = V(x[up][0]), V(x[up][1]), V(x[fo][1]), 0; g = chuyen(up, fo, .99, 1.07)
        h.ong([(vai + V((-s * .085, 0, .035)), .055, .075), (vai + V((-s * .03, 0, .022)), .076, .09), (vai + V((s * .008, 0, -.03)), .08, .088), (vai.lerp(kh, .5), .07, .076), (kh, .06, .066), (kh.lerp(co, .5), .057, .062), (kh.lerp(co, .86), .052, .056)], S, ao, n=9, xuong=g)
        h.ong([(kh.lerp(co, .84), .056, .06), (kh.lerp(co, .97), .054, .058)], S, ao2, n=9, xuong=fo)
        # Bàn tay: lòng, ngón gập, ngón cái
        c = co.lerp(V(x[ha][1]), .55); h.cau(.034, .046, .06, S, da, T(*c, rx=.2), u=8, v=6, xuong=ha); h.hop(.045, .055, .06, S, da, T(c.x, c.y - .012, c.z - .085, rx=.35), vat=.018, xuong=ha); h.ong([(c + V((-s * .012, -.035, .02)), .016, .016), (c + V((-s * .024, -.062, -.03)), .013, .013)], S, da, n=6, xuong=ha)
    # Thân áo khoác
    hv = chuyen('Spine', 'Hips', .93, 1.02); d = 0 if not vest else .06
    h.ong([((0, .004, .8 - d), .168, .125), ((0, .004, .84 - d), .175, .13), ((0, 0, .97), .163, .118), ((0, -.002, 1.12), .19, .132), ((0, 0, 1.23), .212, .134), ((0, .002, 1.3), .2, .124), ((0, .006, 1.35), .13, .1), ((0, .008, 1.385), .08, .076)], S, ao, n=14, phang=True, xuong=hv, toi=.28)
    if not vest: h.ong([((0, .004, .785), .172, .128), ((0, .004, .835), .18, .135)], S, ao2, n=14, phang=True, xuong='Hips')
    # Vạt mở thấy áo trong, khóa, cổ áo, túi
    h.tam([(-.045, -.128, .86), (.045, -.128, .86), (.062, -.137, 1.12), (.058, -.139, 1.24), (.05, -.108, 1.345), (-.05, -.108, 1.345), (-.058, -.139, 1.24), (-.062, -.137, 1.12)], S, trong, xuong='Spine')
    for s in (-1, 1):
        h.ong([((s * .047, -.132, .83), .011, .008), ((s * .064, -.14, 1.12), .011, .008), ((s * .06, -.141, 1.24), .011, .008), ((s * .052, -.11, 1.34), .01, .008)], S, '#d9b265' if not vest else ao2, n=5, xuong='Spine')
        h.hop(.05, .022, .15, S, ao2, T(s * .07, -.105, 1.26, rx=-.32, ry=s * .3, rz=s * .5), vat=.008, xuong='Spine')
        if not vest: h.hop(.085, .016, .1, S, ao2, T(s * .12, -.112, .9, rz=s * .45), vat=.008, xuong='Hips'); h.hop(.07, .014, .07, S, ao2, T(s * .118, -.118, 1.13, rz=s * .4), vat=.006, xuong='Spine')
    if vest: h.hop(.03, .012, .3, S, '#7a1d1d', T(0, -.142, 1.0, rx=-.02), vat=.005, xuong='Spine')
    h.vong(.082, .02, S, ao2, T(0, .012, 1.375, rx=-.22), n=12, m=6, bet=.95, xuong='Spine')
    # Cổ, đầu: gò má, cằm
    h.ong([((0, .008, 1.34), .05, .052), ((0, .004, 1.46), .046, .048)], S, da, n=8, xuong='Neck')
    def mat(c):
        z = c.z / .135; f = 1 - .34 * max(0, -z) ** 1.6; y = c.y * (1 - .1 * max(0, -z)); return (c.x * f, y - (.012 * max(0, -z) if c.y < 0 else -.0), c.z)
    D = 1.565; h.cau(.108, .118, .135, S, da, T(0, -.004, D), u=14, v=10, meo=mat, xuong='Head', toi=.12)
    for s in (-1, 1):
        h.cau(.02, .012, .024, S, '#fbf6ec', T(s * .043, -.11, D + .004, rz=s * .3), u=8, v=6, xuong='Head'); h.cau(.0125, .007, .017, S, '#24140d', T(s * .042, -.1195, D + .002, rz=s * .3), u=8, v=6, xuong='Head'); h.cau(.004, .003, .005, SANG, '#ffffff', T(s * .042 - .004, -.126, D + .009), u=6, v=4, xuong='Head')
        h.hop(.046, .012, .011, S, toc, T(s * .045, -.114, D + .036, ry=s * (.12 if not vest else .42), rz=s * .3), vat=.004, xuong='Head'); h.cau(.014, .02, .03, S, da, T(s * .106, .004, D - .004), u=6, v=5, xuong='Head')
        h.cau(.02, .006, .012, S, tuple(a * b for a, b in zip(hx(da), (1, .78, .74))), T(s * .06, -.1, D - .037, rz=s * .5), u=8, v=5, xuong='Head')
    h.ong([((0, -.113, D + .012), .008, .006), ((0, -.128, D - .022), .015, .012), ((0, -.112, D - .034), .011, .006)], S, da, n=6, xuong='Head')
    h.hop(.036, .008, .0065, S, '#8e3f33', T(0, -.108, D - .064, ry=0 if vest else -.06), vat=.002, xuong='Head')
    # Tóc: mũ tóc và các lọn
    def mu(c): return (c.x, c.y, max(c.z, (.028 if c.y < -.03 else -.045 if c.y < .03 else -.1)))
    h.cau(.12, .128, .14, S, toc, T(0, .008, D + .012), u=14, v=10, meo=mu, xuong='Head', toi=.35)
    r = random.Random(7)
    if not vest:
        for i in range(30):
            a = r.uniform(-pi, pi) if i > 11 else -pi / 2 + (i - 5.5) * .19; e = r.uniform(.35, 1.3) if i > 11 else .42; p = V((.112 * math.cos(a) * math.cos(e), .008 + .12 * math.sin(a) * math.cos(e), D + .015 + .134 * math.sin(e))); n = V((p.x, p.y, (p.z - D) * .7)).normalized()
            rủ = V((r.uniform(-.03, .03), -.012, -.05)) if i <= 11 else V((r.uniform(-.03, .03), r.uniform(-.02, .035), .012)); h.ong([(p - n * .02, .03, .024), (p + n * .02 + rủ * .4, .024, .017), (p + n * .028 + rủ, .004, .004)], S, tuple(c * r.uniform(.85, 1.5) for c in hx(toc)), n=5, xuong='Head')
        # Tai nghe vàng
        h.vong(.137, .013, S, '#e8b020', T(0, .012, D + .012, rx=pi / 2), n=14, m=6, cung=pi, bet=1.12, xuong='Head')
        for s in (-1, 1): h.ong([((s * .112, .008, D), .044, .05), ((s * .142, .008, D), .042, .048)], S, '#e8b020', n=10, xuong='Head'); h.ong([((s * .1, .008, D), .04, .046), ((s * .114, .008, D), .048, .054)], S, '#2a2522', n=10, xuong='Head')
    h.xong(khung=k); return k

def thuc_tap_sinh():
    k = nguoi('ThucTapSinh', '#e8b48c', '#1b1513', '#8a5a34', '#5d3a22', '#f3ecdc', '#33475a', '#b8452e')
    # Cuộn dây thừng đeo chéo vai: vật rời để bật tắt theo cảnh
    d = Hinh('DayThung')
    for i in range(3): d.vong(.265 + i * .006, .018, SON, ['#cda463', '#b98d4d', '#d9b577'][i], T(-.012 + i * .012, .0, 1.105 + i * .022, ry=.86 + i * .03), n=30, m=6, bet=.6, xuong='Spine')
    for i in range(4): d.vong(.034, .01, SON, '#8a5a2c', T(-.12, -.158, 1.0 + i * .016, ry=.8), n=10, m=5, xuong='Spine')
    d.xong(khung=k)
def dai_dien_phan_bien(): nguoi('DaiDienPhanBien', '#c9a68c', '#2a2422', '#2b2833', '#1d1b24', '#e6e2da', '#23212a', '#1a1614', vest=True)

# ───────── Đồ trong phòng ─────────
def nut_dong(h, x, y, z, r=.018): h.cau(r, r, r, DONG, '#ffe2a0', T(x, y, z), u=8, v=6)
def ke_ho_so():
    h = Hinh('KeHoSo'); w, d, c = 1.7, .42, 2.5; r = h.r
    for s in (-1, 1): h.hop(.07, d, c, GO, '#d2ad8e', T(s * w / 2, 0, 0))
    h.hop(w + .16, d + .06, .08, GO, '#fff0dc', T(0, 0, c)); h.hop(w, .03, c, GO, '#6a4a3b', T(0, d / 2 - .015, 0))
    for i, z in enumerate((.1, .62, 1.1, 1.56, 2.02)):
        h.hop(w, d, .045, GO, '#e6c6a8', T(0, 0, z)); x = -w / 2 + .06
        while x < w / 2 - .12:
            k = r.random(); cao = r.uniform(.24, .36)
            if k < .1: x += r.uniform(.08, .2); continue
            if k < .3:
                b = r.uniform(.2, .3)
                if x + b > w / 2 - .05: break
                for j in range(r.randint(2, 4)): h.hop(b, .3, .055, SON, r.choice(['#c9a468', '#e4cf9d', '#a5583a', '#6d8a80', '#b98d4d']), T(x + b / 2, -.02 + r.uniform(-.02, .02), z + .045 + j * .057, rz=r.uniform(-.06, .06)), vat=.01)
                h.hop(b * .16, .31, .058 * (j + 1), SON, '#7c3424', T(x + b / 2, -.022, z + .046), vat=.004); x += b + .02; continue
            b = r.uniform(.045, .085); m = r.choice(['#8e3b28', '#2f625e', '#b18645', '#4d3860', '#6b7c42', '#d5b67c', '#2b4666', '#9b5529']); ng = r.uniform(-.05, .05) if k > .85 else 0
            h.hop(b, .27, cao, SON, m, T(x + b / 2, -.05, z + .045, ry=ng), vat=.01); h.hop(b * .7, .01, .07, GIAY, '#fff4d6', T(x + b / 2, -.187, z + .045 + cao * .55, ry=ng), vat=.002); h.hop(b * 1.03, .272, .012, DONG, '#ffd98a', T(x + b / 2, -.052, z + .075, ry=ng), vat=.002); x += b + .006
    h.xong()
def cuon_day_thung():
    h = Hinh('CuonDayThung')
    for i in range(7): h.vong(.17 + h.r.uniform(-.012, .012), .019, SON, h.r.choice(['#cda463', '#b98d4d', '#d9b577']), T(h.r.uniform(-.01, .01), 0, .02 + i * .03, rx=h.r.uniform(-.06, .06)), n=22, m=6)
    for a in (0, 2.1, 4.2): h.vong(.05, .012, SON, '#8a5a2c', T(.17 * math.cos(a), .17 * math.sin(a), .11, rz=a, rx=pi / 2), n=12, m=5, bet=2.1)
    h.xong()
def may_tinh_bang():
    h = Hinh('MayTinhBang'); h.hop(.25, .18, .014, SON, '#2a2d33', vat=.005); h.hop(.262, .192, .009, SON, '#c8792e', T(0, 0, -.002), vat=.004); h.tam([(-.112, -.077, .0145), (.112, -.077, .0145), (.112, .077, .0145), (-.112, .077, .0145)], SANG, '#7fd3cf')
    for i in range(4): h.hop(.16 - i * .025, .008, .001, SANG, '#eafffb', T(-.015, .045 - i * .028, .0148), vat=0)
    h.xong()
def den_ban():
    h = Hinh('DenBan'); h.tien([(.11, 0), (.115, .015), (.06, .035), (.022, .06), (.028, .2), (.018, .24), (.018, .36)], DONG, '#ffe2a0', n=14); h.ong([((-.17, 0, .4), .06, .03), ((-.14, 0, .4), .085, .05), ((.14, 0, .4), .085, .05), ((.17, 0, .4), .06, .03)], SON, '#1f6e58', n=10); h.ong([((-.14, -.0, .358), .05, .022), ((.14, 0, .358), .05, .022)], SANG, '#ffd890', n=8); h.xong()
def den_treo():
    h = Hinh('DenTreo'); h.tien([(.012, 0), (.012, .9)], DONG, '#a87a40', T(0, 0, .3), n=6); h.tien([(.27, 0), (.255, .03), (.12, .17), (.06, .24), (.04, .32)], DONG, '#ffe2a0', n=16, nap=False); h.tien([(.25, .012), (.1, .15), (.05, .2)], SON, '#fff2d0', n=16, nap=False); h.cau(.07, .07, .08, SANG, '#ffe2a6', T(0, 0, .06), u=10, v=8); h.xong()
def ghe_go():
    h = Hinh('GheGo')
    for x in (-1, 1): h.hop(.045, .045, .46, GO, '#caa587', T(x * .19, -.18, 0)); h.hop(.045, .045, 1.02, GO, '#caa587', T(x * .19, .19, 0, rx=-.06))
    h.hop(.46, .44, .045, GO, '#fff0dc', T(0, 0, .45), vat=.015); h.hop(.38, .36, .03, SON, '#7c2f22', T(0, -.01, .488), vat=.013); h.hop(.42, .03, .12, GO, '#fff0dc', T(0, .235, .9, rx=-.06), vat=.012, tho=0)
    for x in (-.1, 0, .1): h.hop(.035, .02, .4, GO, '#d2ad8e', T(x, .215, .5, rx=-.06))
    h.hop(.34, .03, .03, GO, '#a88468', T(0, -.18, .2), tho=0); h.xong()
def ban_quet():
    # Bàn quét tài liệu: máy quét, màn hình, chồng giấy
    h = Hinh('BanQuet'); w, d, c = 1.6, .72, .8; h.hop(w, d, .05, GO, '#f0d2b4', T(0, 0, c - .05), vat=.016, tho=0); h.hop(.45, d - .08, c - .05, GO, '#c79f80', T(w / 2 - .26, 0, 0))
    for i in range(3): h.hop(.39, .02, .2, GO, '#fff0dc', T(w / 2 - .26, -d / 2 + .035, .06 + i * .23), tho=0); nut_dong(h, w / 2 - .26, -d / 2 + .02, .16 + i * .23)
    for y in (-1, 1): h.hop(.06, .06, c - .05, GO, '#a88468', T(-w / 2 + .06, y * (d / 2 - .07), 0))
    h.hop(.52, .4, .09, SON, '#c9c4b8', T(-.42, .05, c), vat=.02); h.hop(.46, .34, .01, SANG, '#6fc9c4', T(-.42, .05, c + .086), vat=0); h.hop(.52, .03, .36, SON, '#aaa498', T(-.42, .26, c + .08, rx=-.25), vat=.012)
    h.hop(.24, .16, .02, SON, '#3a3d44', T(.3, .16, c)); h.hop(.04, .03, .16, SON, '#3a3d44', T(.3, .18, c)); h.hop(.56, .035, .36, SON, '#2a2d33', T(.3, .16, c + .13), vat=.012); h.tam([(.05, .141, c + .16), (.55, .141, c + .16), (.55, .141, c + .46), (.05, .141, c + .46)], SANG, '#1d5a60')
    for i in range(5): h.hop(.08 + .3 * h.r.random(), .002, .014, SANG, '#9fe6dc', T(.22, .139, c + .4 - i * .045), vat=0)
    for i in range(6): h.hop(.3, .21, .012, GIAY, '#fff4d6', T(.62 + h.r.uniform(-.02, .02), -.17, c + i * .012, rz=h.r.uniform(-.15, .15)), vat=.002)
    h.xong()
def hop_tai_lieu():
    h = Hinh('HopTaiLieu')
    for x, y, z, w, m, a in ((0, 0, 0, .5, '#b98d5a', .05), (.03, .02, .32, .46, '#a87a48', -.12), (.5, .06, 0, .4, '#c29a66', .25)): M = T(x, y, z, rz=a); h.hop(w, .36, .26, SON, m, M, vat=.012); h.hop(w + .03, .39, .07, SON, m, M @ T(0, 0, .25), vat=.012); h.hop(.16, .01, .08, GIAY, '#fff4d6', M @ T(0, -.184, .1), vat=.002)
    for i in range(3): h.hop(.3, .22, .03, SON, ['#8e3b28', '#2f625e', '#d5b67c'][i], T(.5, .05, .33 + i * .032, rz=.2 + i * .2), vat=.006)
    h.xong()
def cuon_ban_do():
    h = Hinh('CuonBanDo'); h.tien([(.13, 0), (.17, .04), (.2, .2), (.17, .36), (.12, .43), (.145, .47), (.13, .47), (.1, .43)], SON, '#2a6a70', n=14)
    h.tien([(.202, .19), (.204, .21), (.202, .23)], DONG, '#ffd98a', n=14, nap=False)
    for i in range(6): a = i * 1.05; M = T(.05 * math.cos(a), .05 * math.sin(a), .12, rx=-.13 * math.sin(a), ry=.13 * math.cos(a)); L = h.r.uniform(.65, .95); h.tien([(.032, 0), (.032, L), (.018, L), (.018, L - .03)], GIAY, h.r.choice(['#fff4d6', '#ecd6a6', '#f7e3b6']), M, n=9, tho=2); h.tien([(.0345, L * .72), (.0345, L * .75)], SON, '#a1271c', M, n=9, nap=False)
    h.xong()
def qua_dia_cau():
    h = Hinh('QuaDiaCau'); h.tien([(.16, 0), (.17, .02), (.06, .05), (.03, .1), (.04, .16), (.02, .2)], GO, '#d2ad8e', n=12); C = T(0, 0, .42, ry=.41); h.cau(.19, .19, .19, SON, '#2f7f8a', C, u=18, v=12)
    for i in range(14): a, e = h.r.uniform(0, 6.3), h.r.uniform(-.9, 1); n = V((math.cos(a) * math.cos(e), math.sin(a) * math.cos(e), math.sin(e))); h.cau(h.r.uniform(.03, .07), h.r.uniform(.03, .06), .008, SON, h.r.choice(['#c9a75f', '#8fa05a', '#d9b577']), C @ Matrix.Translation(n * .187) @ n.to_track_quat('Z', 'Y').to_matrix().to_4x4(), u=7, v=4)
    h.vong(.215, .01, DONG, '#ffe2a0', T(0, 0, .42, rx=pi / 2) @ T(rz=-1.9), n=18, m=6, cung=4.6); h.xong()
def tham():
    h = Hinh('Tham'); x, y = 2.0, 1.6; h.hop(2 * x, 2 * y, .012, SON, '#5a1f18', vat=.004); h.tam([(-x, -y, .0125), (x, -y, .0125), (x, y, .0125), (-x, y, .0125)], 'T_Tham', '#ffffff', uv=[(0, 0), (1, 0), (1, 1), (0, 1)])
    for s in (-1, 1):
        for i in range(44): h.hop(.02, .09, .006, SON, '#d9b577', T(s * (x + .045), -y + .04 + i * .0735, 0, rz=pi / 2 + h.r.uniform(-.15, .15)), vat=0)
    h.xong()
def khung_tranh():
    # Khung đồ gỗ thếp đồng; ruột ảnh do Unity đặt
    h = Hinh('KhungTranh'); w, c = 1.2, .84; h.hop(w, .02, c, GIAY, '#e9d6a6', T(0, 0, -c / 2), vat=0)
    for s in (-1, 1): h.hop(w + .16, .06, .08, GO, '#fff0dc', T(0, -.01, s * (c / 2 + .035) - .04), vat=.02, tho=0); h.hop(.08, .06, c + .1, GO, '#e6c6a8', T(s * (w / 2 + .035), -.01, -c / 2 - .05), vat=.02); h.hop(w, .01, .012, DONG, '#ffe2a0', T(0, -.035, s * (c / 2 - .008) - .006), vat=0); h.hop(.012, .01, c, DONG, '#ffe2a0', T(s * (w / 2 - .008), -.035, -c / 2), vat=0)
    h.xong()

# ───────── Vỏ phòng: 11 × 8 × 3,6 m ─────────
def phong():
    X, Y, Z = 5.5, 4.0, 3.6; h = Hinh('PhongLuuTru'); goc = lambda u, w: .62 + .38 * min(1, 5 * min(u, 1 - u)) * min(1, .55 + w * 1.1) * min(1, 1.35 - w * .45)
    h.luoi_phang(2 * X, 2 * Y, 22, 16, SAN, '#ffffff', T(), do=lambda u, w: .6 + .4 * min(1, 7 * min(u, 1 - u, w, 1 - w)))
    h.luoi_phang(2 * X, 2 * Y, 8, 8, SAN, '#8a7466', T(0, 0, Z, rx=pi))
    W = 1.5; wz0, wz1 = 1.0, 2.9   # cửa sổ ở tường x = -X (Unity: bên phải)
    h.luoi_phang(2 * X, Z, 22, 10, TUONG, '#ffffff', T(0, Y, Z / 2, rx=pi / 2), goc); h.luoi_phang(2 * X, Z, 22, 10, TUONG, '#ffffff', T(0, -Y, Z / 2, rx=pi / 2, rz=pi), goc); h.luoi_phang(2 * Y, Z, 16, 10, TUONG, '#ffffff', T(X, 0, Z / 2, rx=pi / 2, rz=-pi / 2), goc)
    for y0, y1, z0, z1 in ((-Y, -W, 0, Z), (W, Y, 0, Z), (-W, W, 0, wz0), (-W, W, wz1, Z)): h.luoi_phang(y1 - y0, z1 - z0, 6, 6, TUONG, '#e6e6e6', T(-X, (y0 + y1) / 2, (z0 + z1) / 2, rx=pi / 2, rz=pi / 2))
    # Ốp gỗ chân tường, nẹp, xà trần, cột
    def op(L, M):
        n = round(L / .62); b = L / n
        h.hop(L, .05, .16, GO, '#a88468', M, tho=0); h.hop(L, .07, .055, GO, '#fff0dc', M @ T(0, 0, .98), tho=0, vat=.016); h.hop(L, .02, .9, GO, '#a07c64', M @ T(0, 0, .1), vat=0, tho=2)
        for i in range(n): h.hop(b - .14, .03, .6, GO, '#e2c0a2', M @ T(-L / 2 + b * (i + .5), -.012, .27), vat=.022, tho=2)
        h.hop(L, .1, .12, GO, '#d2ad8e', M @ T(0, 0, Z - .12), tho=0, vat=.03)
    op(2 * X, T(0, Y - .02, 0)); op(2 * X, T(0, -Y + .02, 0, rz=pi)); op(2 * Y, T(X - .02, 0, 0, rz=-pi / 2)); op(2 * Y, T(-X + .02, 0, 0, rz=pi / 2))
    for x in (-3.67, -1.22, 1.22, 3.67): h.hop(.2, 2 * Y, .22, GO, '#c79f80', T(x, 0, Z - .22), vat=.025, tho=1)
    for x in (-1, 1):
        for y in (-1, 1): h.hop(.2, .2, Z, GO, '#d2ad8e', T(x * (X - .09), y * (Y - .09), 0), vat=.025)
    # Cửa sổ lớn nhìn ra biển đêm
    M = T(-X, 0, 0)
    for s in (-1, 1): h.hop(.2, .12, wz1 - wz0 + .24, GO, '#fff0dc', M @ T(0, s * (W + .02), wz0 - .12), vat=.02, tho=2); h.hop(.22, 2 * W + .3, .12, GO, '#fff0dc', M @ T(0, 0, (wz1 if s > 0 else wz0 - .12)), vat=.02, tho=1)
    for y in (-.75, 0, .75): h.hop(.07, .06, wz1 - wz0, GO, '#d2ad8e', M @ T(0, y, wz0), tho=2)
    h.hop(.07, 2 * W, .05, GO, '#d2ad8e', M @ T(0, 0, 2.2), tho=1); h.hop(.34, 2 * W + .4, .05, GO, '#fff0dc', M @ T(.1, 0, wz0 - .05), vat=.015, tho=1); h.tam([(-X, W, wz0), (-X, -W, wz0), (-X, -W, wz1), (-X, W, wz1)], KINH, '#9fd0dc')
    for s in (-1, 1):   # rèm
        for i in range(7): h.ong([((-X + .16, s * (W + .02 + i * .075), .25), .05, .045), ((-X + .15, s * (W + .0 + i * .07), 1.5), .04, .04), ((-X + .16, s * (W - .04 + i * .078), 3.05), .045, .045)], SON, '#8a3020' if i % 2 else '#74261a', n=7, toi=.35)
    h.ong([((-X + .16, -W - .7, 3.07), .025, .025), ((-X + .16, W + .7, 3.07), .025, .025)], DONG, '#ffe2a0', n=8)
    # Cửa ra vào ở tường x = +X
    M = T(X - .03, 1.6, 0, rz=-pi / 2); h.hop(1.5, .1, 2.5, GO, '#a88468', M, vat=.02); h.hop(.62, .13, 2.3, GO, '#f0d2b4', M @ T(-.32, 0, .04), vat=.02); h.hop(.62, .13, 2.3, GO, '#f0d2b4', M @ T(.32, 0, .04), vat=.02)
    for s in (-1, 1):
        for z, c in ((.2, .8), (1.15, 1.0)): h.hop(.42, .15, c, GO, '#c79f80', M @ T(s * .32, 0, z), vat=.03)
        h.cau(.03, .03, .03, DONG, '#ffe2a0', M @ T(s * .06, -.09, 1.08), u=8, v=6)
    h.xong(goc=30)

# ---------- La bàn: ba hốc đồng, ba mảnh đồng; và ba con số khối nổi trong tủ kính ----------
VANG, DONGTOI, REU, NGA, SON_DO = '#ffd98a', '#8a5a2a', '#123f42', '#fff1cf', '#b8372a'
def tam_noi(h, ds, day, slot, mau, M=None, **k):
    """Hình phẳng (điểm x, y) đùn dày lên theo z"""
    b = bmesh.new(); vs = [b.verts.new((x, y, 0)) for x, y in ds]; f = b.faces.new(vs); r = bmesh.ops.extrude_face_region(b, geom=[f]); bmesh.ops.translate(b, vec=(0, 0, day), verts=[v for v in r['geom'] if isinstance(v, bmesh.types.BMVert)])
    bmesh.ops.recalc_face_normals(b, faces=b.faces); b.normal_update(); b.faces.index_update(); h.nhap(b, slot, mau, M, toi=.35, tran=.03, **k)
def chu_noi(h, chu, cao, rong, day, slot, mau, M=None, vat=.1, uv01=False):
    """Chữ khối Lora Bold, giữa gốc; cao tới đa và rộng tối đa theo mét"""
    c = bpy.data.curves.new('chu', 'FONT'); c.body = chu; c.font = bpy.data.fonts.load(os.path.abspath(os.path.join(GOC, 'Assets', 'HaiTrinhKy', 'Fonts', 'Lora-Bold.ttf'))); c.extrude = .5; c.bevel_depth = 0; c.resolution_u = 5; c.fill_mode = 'BOTH'
    o = bpy.data.objects.new('chu', c); bpy.context.scene.collection.objects.link(o); bpy.context.view_layer.update(); m = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); b = bmesh.new(); b.from_mesh(m); bpy.data.objects.remove(o)
    x0, x1 = min(v.co.x for v in b.verts), max(v.co.x for v in b.verts); y0, y1 = min(v.co.y for v in b.verts), max(v.co.y for v in b.verts); k = min(cao / (y1 - y0), rong / (x1 - x0)); W, H = (x1 - x0) * k, (y1 - y0) * k
    for v in b.verts: v.co = V(((v.co.x - (x0 + x1) / 2) * k, (v.co.y - (y0 + y1) / 2) * k, (v.co.z + .5) * day))
    bmesh.ops.remove_doubles(b, verts=b.verts, dist=1e-5)
    canh = [e for e in b.edges if len(e.link_faces) == 2 and e.calc_face_angle(0) > 1.2 and all(v.co.z > day * .9 for v in e.verts)]
    if vat: bmesh.ops.bevel(b, geom=canh, offset=vat * min(day, H * .06), segments=1, affect='EDGES', profile=.5, clamp_overlap=True)
    b.normal_update(); b.faces.index_update(); h.nhap(b, slot, mau, M, toi=0 if uv01 else .3, tran=0, uv=(lambda p, f: ((p.x + W / 2) / W, (p.y + H / 2) / H)) if uv01 else None)
def khe_dong(i):
    def dung():
        h = Hinh(f'KheDong{i}'); Z = T(0, 0, -.012)
        h.tien([(.192, 0), (.196, .012), (.19, .02), (.174, .024), (.17, .02), (.166, .0015)], DONG, '#d99a4e', Z, n=48)
        for j in range(24):   # cánh sen quanh miệng hốc, xen hạt châu
            a = 2 * pi * j / 24; h.cau(.0125, .0195, .0085, DONG, VANG if j % 2 else '#e8ab5a', Z @ T(math.cos(a) * .1815, math.sin(a) * .1815, .022, rz=a - pi / 2), u=8, v=6, meo=lambda c: (c.x * (1 - .55 * max(0, c.y / .0195)), c.y, c.z)); a += pi / 24; h.cau(.0045, .0045, .0045, DONG, NGA, Z @ T(math.cos(a) * .167, math.sin(a) * .167, .025), u=6, v=5)
        h.vong(.156, .0072, DONG, VANG, Z @ T(0, 0, .021), n=48, m=6)
        for j in range(48): a = 2 * pi * j / 48; h.cau(.0085, .0032, .0032, DONG, '#fff0c0', Z @ T(math.cos(a) * .156, math.sin(a) * .156, .0275, rz=a + .75), u=6, v=4)   # vân dây thừng
        h.tien([(.15, .002), (.15, .0045)], 'VC', REU, Z, n=48); h.vong(.139, .0022, DONG, VANG, Z @ T(0, 0, .0055), n=48, m=5); h.tien([(.1335, .004), (.1335, .0062)], 'VC', '#2f8f88', Z, n=48)
        for j in range(12): a = 2 * pi * j / 12; h.hop(.0022, .011, .0025, DONG, VANG, Z @ T(math.cos(a) * .1255, math.sin(a) * .1255, .006, rz=a - pi / 2), vat=0)
        M = Z @ T(0, 0, .006); D = .0085
        if i == 0:   # ba cọc gỗ cắm trên cồn cát
            for x, c, ng in ((-.043, .098, .1), (0, .128, 0), (.043, .098, -.1)):
                N = M @ T(x, -.052, 0, rz=ng); tam_noi(h, [(-.0135, 0), (.0135, 0), (.0135, c - .016), (.004, c), (-.0135, c - .01)], D, 'VC', '#e9b46a', N)
                for k in range(3): h.hop(.013, .0042, .002, 'VC', '#6a3a1c', N @ T(0, .034 + k * .018, D), vat=0)
                h.hop(.03, .006, .0025, DONG, VANG, N @ T(0, .022, D - .001), vat=0)
            tam_noi(h, [(-.086, -.05), (-.05, -.036), (0, -.03), (.05, -.036), (.086, -.05), (.06, -.062), (-.06, -.062)], D + .001, DONG, VANG, M)
        elif i == 1:   # hải đăng tỏa sáng trên mỏm đá
            tam_noi(h, [(-.024, -.05), (.024, -.05), (.0135, .042), (-.0135, .042)], D, 'VC', NGA, M)
            for y, w in ((-.036, .0225), (-.006, .0185), (.024, .0155)): h.hop(w * 2, .013, .0022, 'VC', SON_DO, M @ T(0, y, D - .0006), vat=0)
            h.hop(.042, .007, D + .002, DONG, VANG, M @ T(0, .045, 0), vat=0); h.hop(.02, .02, D, 'VC', '#ffe9a0', M @ T(0, .058, 0), vat=0); tam_noi(h, [(-.017, .068), (.017, .068), (0, .087)], D + .001, 'VC', SON_DO, M)
            for s in (-1, 1):
                for g in (-.3, .02, .34): tam_noi(h, [(0, -.0016), (.062, -.0085), (.062, .0085), (0, .0016)], .0035, DONG, VANG, M @ T(s * .02, .058, 0, rz=(g if s > 0 else pi - g)))
            tam_noi(h, [(-.062, -.07), (.062, -.07), (.044, -.05), (.018, -.044), (-.02, -.046), (-.046, -.054)], D + .001, 'VC', '#7a5a42', M)
        else:   # cuộn bản đồ mở, có đường bờ và dấu chỗ
            tam_noi(h, [(-.066, -.044), (.066, -.044), (.066, .046), (-.066, .046)], D - .003, 'VC', '#f3dcaa', M)
            for y in (-.05, .052):
                h.ong([((-.078, y, .006), .0115, .0115), ((.078, y, .006), .0115, .0115)], 'VC', '#e2bd7c', M, n=10)
                for x in (-.084, .084): h.cau(.0085, .0085, .0085, DONG, VANG, M @ T(x, y, .006), u=8, v=6)
            bo = [(-.03, .036), (-.04, .022), (-.022, .008), (-.012, -.008), (-.02, -.024), (-.036, -.034)]; h.ong([((x, y, D - .002), .0028, .0022) for x, y in bo], 'VC', '#5b2f16', M, n=5)
            for x, y in ((.018, .012), (.03, .004), (.022, -.004)): h.cau(.0042, .0042, .003, 'VC', SON_DO, M @ T(x, y, D - .002), u=7, v=5)
            for x, y in ((.024, -.026), (.034, -.031)): h.cau(.0036, .0036, .003, 'VC', SON_DO, M @ T(x, y, D - .002), u=7, v=5)
        if i < 2:
            for k, y in enumerate((-.086, -.098)):
                for j in range(7 - 2 * k): h.vong(.0088, .0015, DONG, VANG, Z @ T((j - 3 + k) * .0185, y, .0072), n=7, m=4, cung=pi)
        h.xong(goc=35)
    return dung
def manh_dong(i):
    def dung():
        h = Hinh(f'ManhDong{i}'); so = ('10', '48860', '1838')[i]; Z = T(0, 0, -.025)
        h.tien([(.121, 0), (.127, .005), (.127, .029), (.121, .036), (.109, .037), (.1065, .031)], DONG, '#dc9d52', Z, n=48)
        for j in range(48): a = 2 * pi * j / 48; h.hop(.0055, .005, .02, DONG, VANG if j % 2 else DONGTOI, Z @ T(math.cos(a) * .1275, math.sin(a) * .1275, .007, rz=a - pi / 2), vat=0)
        h.tien([(.107, .03), (.107, .0315)], 'VC', '#17494a', Z, n=48); h.vong(.115, .004, DONG, '#fff0c0', Z @ T(0, 0, .0375), n=48, m=5); h.vong(.088, .0016, DONG, VANG, Z @ T(0, 0, .0318), n=40, m=4)
        for j in range(20):   # vành sóng vảy cá
            a = 2 * pi * j / 20; N = Z @ T(math.cos(a) * .0975, math.sin(a) * .0975, .0312, rz=a - pi / 2); h.vong(.0088, .0014, DONG, VANG, N, n=7, m=4, cung=pi); h.vong(.0045, .0011, DONG, '#e8ab5a', N, n=5, m=4, cung=pi)
        chu_noi(h, so, .082, .152 if i else .12, .0105, DONG, '#fff0c0', Z @ T(0, .002, .031))
        for y in (.058, -.056):   # hoa văn thoi trên dưới con số
            for x in (-.02, 0, .02): k = .0062 if x == 0 else .004; tam_noi(h, [(-k, 0), (0, -k), (k, 0), (0, k)], .004, 'VC' if x == 0 else DONG, SON_DO if x == 0 else VANG, Z @ T(x, y, .031))
        h.xong(goc=35)
    return dung
def so_noi(i):
    def dung(): h = Hinh(f'SoNoi{i}'); chu_noi(h, ('10', '48860', '1838')[i], .21, .74, .035, 'SO', '#ffffff', T(rx=pi / 2), vat=.16, uv01=True); h.xong(goc=30)
    return dung

DS = {'ThucTapSinh': thuc_tap_sinh, 'DaiDienPhanBien': dai_dien_phan_bien, 'KeHoSo': ke_ho_so, 'CuonDayThung': cuon_day_thung, 'MayTinhBang': may_tinh_bang,
      'DenBan': den_ban, 'DenTreo': den_treo, 'GheGo': ghe_go, 'BanQuet': ban_quet, 'HopTaiLieu': hop_tai_lieu, 'CuonBanDo': cuon_ban_do, 'QuaDiaCau': qua_dia_cau, 'Tham': tham, 'KhungTranh': khung_tranh, 'PhongLuuTru': phong,
      **{f'KheDong{i}': khe_dong(i) for i in range(3)}, **{f'ManhDong{i}': manh_dong(i) for i in range(3)}, **{f'SoNoi{i}': so_noi(i) for i in range(3)}}

def chup(ten):
    s = bpy.context.scene; s.render.engine = 'BLENDER_WORKBENCH'; s.display.shading.light = 'STUDIO'; s.display.shading.color_type = 'VERTEX'; s.display.shading.show_cavity = True; s.view_settings.view_transform = 'Standard'
    b = [o.matrix_world @ V(c) for o in s.objects if o.type == 'MESH' for c in o.bound_box]; lo, hi = (V([f(p[i] for p in b) for i in range(3)]) for f in (min, max)); c, R = (lo + hi) / 2, (hi - lo).length
    cam = bpy.data.objects.new('m', bpy.data.cameras.new('m')); s.collection.objects.link(cam); s.camera = cam; cam.data.type = 'ORTHO'; cam.data.ortho_scale = R * .95; cam.data.clip_end = 100; cam.location = c + V((-.55, -1, .45)).normalized() * R * 2; cam.rotation_euler = (c - cam.location).to_track_quat('-Z', 'Y').to_euler()
    s.render.resolution_x = s.render.resolution_y = 420; s.render.filepath = os.path.join(GOC, 'Screenshots', f'hinh_{ten}.png'); bpy.ops.render.render(write_still=True)

a = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []; anh = '--anh' in a
for ten in [x for x in a if x != '--anh'] or DS:
    bpy.ops.wm.read_factory_settings(use_empty=True); DS[ten](); tg = sum(len(p.vertices) - 2 for o in bpy.data.objects if o.type == 'MESH' for p in o.data.polygons)
    if anh: chup(ten)
    else: bpy.ops.export_scene.fbx(filepath=os.path.join(GOC, 'Assets', 'HaiTrinhKy', 'Art', 'Models', ten + '.fbx'), object_types={'MESH', 'ARMATURE'}, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', colors_type='LINEAR', bake_anim=False, add_leaf_bones=False)
    print('[hinh]', ten, tg, 'tam giác')
