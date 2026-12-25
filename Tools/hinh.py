# Bộ dựng khối vát cạnh, tô màu đỉnh dùng chung cho dung-hinh-tam.py và dung-tram.py. 1 đơn vị = 1 m, z lên, mặt trước quay về -Y. Tên vật liệu = tên ảnh trong Art/Textures.
import math, random
import bpy, bmesh
from mathutils import Matrix, Vector as V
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
        dao = M is not None and M.determinant() < 0   # ma trận lật gương: đảo chiều mặt, không thì mặt quay vào trong
        for f in b.faces:
            try: g = s.bm.faces.new([vs[v] for v in (f.verts[:][::-1] if dao else f.verts)])
            except ValueError: continue
            g.material_index = mi; k = s.r.uniform(1 - tran, 1 + tran) * (1.28 if f.index in vien else 1); ax = max(range(3), key=lambda i: abs(f.normal[i])); ngoai = [i for i in range(3) if i != ax]
            vv = tho if tho in ngoai else ngoai[1]; uu = [i for i in ngoai if i != vv][0]
            for l, m in zip(f.loops[:][::-1] if dao else f.loops, g.loops):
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
