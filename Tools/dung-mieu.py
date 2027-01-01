# Dựng miếu Hoàng Sa, bình phong, bia đá (1835) và cọc mốc, cây con, đồ xây dựng (1836) cho cảnh 1B.
# Chạy: blender -b --factory-startup -P Tools/dung-mieu.py -- [mieu|binhphong|bia|coc|coctrong|gieng|mieuco|cay|doxay ...] [--anh]     (--anh: chỉ chụp thử vào Screenshots/dung_<tên>.png)
#
# Căn cứ: Đại Nam Thực Lục chính biên đệ nhị kỷ q.154 và Hội điển sự lệ q.207 (ảnh mộc bản trong ArtSource/Ch1_Stylized): miếu một gian theo thể thức nhà đá, bia đá bên tả, bình phong phía trước.
# Kết cấu hiên, cột, cửa thượng song hạ bản, ngói âm dương, đĩa sứ, cổ diêm, trụ búp sen: theo ảnh miếu Cây Dông, Cù Lao Chàm. Cọc là bài gỗ phẳng khắc một mặt; trên mặt chỉ có vết đục (vet_khac.py), chưa có chữ Hán.
# Phần sáng tác cho game: kích thước, màu, hoa văn. Không đặt chữ chưa kiểm chứng lên hoành phi, trụ và mặt bia.
import os, sys, math, random
import bpy, bmesh, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from hinh import *
import to_ao, vet_khac
from to_ao import nhieu
GOC = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'); ART = os.path.join(GOC, 'Assets', 'HaiTrinhKy', 'Art'); doi = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []; thu = '--anh' in doi; viec = [x for x in doi if x[0] != '-'] or ['mieu', 'binhphong', 'bia', 'coc', 'cay', 'doxay']
DA, DA2, DA3, VOI, VOI2, NGOI, NGOI2, NGOI3, GOD, GOS, CHU, VANG, LAM, NGOC, SU = '#b9ae9c', '#a2998c', '#cfc4ae', '#f3e8d2', '#e2d3b6', '#c8663f', '#b4532f', '#d98a58', '#7c4a30', '#9c6440', '#b23a2c', '#e6b04c', '#2f5f8a', '#4f9c92', '#f4f2e6'
r = random.Random(7)
def moi(): bpy.ops.wm.read_factory_settings(use_empty=True)
def pha(a, b, k): a, b = hx(a), hx(b); return tuple(x + (y - x) * k for x, y in zip(a, b))
def xuat(ten, os_):
    kho = next((x[6:] for x in doi if x.startswith('--kho=')), None)   # nghiệm thu hình: lưu .blend, không đụng tới FBX trong Assets
    if kho: bpy.ops.wm.save_as_mainfile(filepath=os.path.abspath(kho), compress=True); return
    if thu: chup(ten, os_); return
    bpy.ops.object.select_all(action='DESELECT')
    for o in os_: o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=os.path.join(ART, 'Models', ten + '.fbx'), use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', colors_type='LINEAR', bake_anim=False)
    print('[mieu]', ten, {o.name: sum(len(p.vertices) - 2 for p in o.data.polygons) for o in os_})
def chup(ten, os_):
    """Ảnh nháp: màu đỉnh, nắng xiên giống trong game"""
    s = bpy.context.scene; s.render.engine = 'BLENDER_EEVEE'; s.view_settings.view_transform = 'Standard'; w = bpy.data.worlds.new('w'); s.world = w; w.use_nodes = True; bg = next(n for n in w.node_tree.nodes if n.type == 'BACKGROUND'); bg.inputs[0].default_value = (.42, .56, .74, 1); bg.inputs[1].default_value = .75
    for m in bpy.data.materials:
        m.use_nodes = True; nt = m.node_tree; nt.nodes.clear(); a = nt.nodes.new('ShaderNodeVertexColor'); a.layer_name = 'Mau'; o = nt.nodes.new('ShaderNodeOutputMaterial'); sang = m.name.startswith('SANG'); b = nt.nodes.new('ShaderNodeEmission' if sang else 'ShaderNodeBsdfDiffuse'); g = nt.nodes.new('ShaderNodeGamma'); g.inputs[1].default_value = 2.2; nt.links.new(a.outputs[0], g.inputs[0]); mau = g.outputs[0]
        f = os.path.join(ART, 'Textures', m.name.split('.')[0] + '.png')
        if os.path.exists(f):
            t = nt.nodes.new('ShaderNodeTexImage'); t.image = bpy.data.images.load(f, check_existing=True); x = nt.nodes.new('ShaderNodeMix'); x.data_type = 'RGBA'; x.blend_type = 'MULTIPLY'; x.inputs[0].default_value = 1; nt.links.new(mau, x.inputs[6]); nt.links.new(t.outputs[0], x.inputs[7]); mau = x.outputs[2]
        nt.links.new(mau, b.inputs[0]); nt.links.new(b.outputs[0], o.inputs[0])
    nang = bpy.data.objects.new('n', bpy.data.lights.new('n', 'SUN')); s.collection.objects.link(nang); nang.data.energy = 3.1; nang.data.color = (1, .93, .8); nang.rotation_euler = (math.radians(52), 0, math.radians(-38))
    p = [o.matrix_world @ V(c) for o in os_ for c in o.bound_box]; lo, hi = V([min(q[i] for q in p) for i in range(3)]), V([max(q[i] for q in p) for i in range(3)]); c = (lo + hi) / 2; cam = bpy.data.objects.new('m', bpy.data.cameras.new('m')); s.collection.objects.link(cam); s.camera = cam; cam.data.lens = 50; xa = (hi - lo).length * 1.62
    for k, d in enumerate(((.62, -1, .2), (-.75, -1, .55))):
        d = V(d).normalized(); cam.location = c + d * xa; cam.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler(); s.render.resolution_x, s.render.resolution_y = 1100, 900; s.render.filepath = os.path.join(GOC, 'Screenshots', f'dung_{ten}{k}.png'); bpy.ops.render.render(write_still=True)
    print('[mieu]', ten, 'tam giác', {o.name: sum(len(p.vertices) - 2 for p in o.data.polygons) for o in os_})
def reu_da(cao=1.1, dam=.5):
    """Rêu bám chân đá và mặt ngửa"""
    m1, m2 = hx('#7f8f55'), hx('#a9ad6a')
    def f(p, n):
        k = max(0, 1 - max(0, p.z) / cao) * .75 + max(0, n.z) * .28; k *= max(0, nhieu(p, 1.7, 3) - .34) * 2.3; q = nhieu(p, 4, 9); return min(.8, k) * dam, tuple(a + (b - a) * q for a, b in zip(m1, m2))
    return f
def hop_min(h, x, y, z, slot, mau, M, o=.34, vat=.02, meo=None, **k):
    """Hộp chia ô để màu đỉnh loang được trên mặt lớn. meo(p, n) -> hệ số sáng"""
    b = bmesh.new(); bmesh.ops.create_cube(b, size=1); bmesh.ops.transform(b, matrix=Matrix.Translation((0, 0, z / 2)) @ Matrix.Diagonal((x, y, z, 1)), verts=b.verts)
    for ax, dai in enumerate((x, y, z)):
        for i in range(1, max(1, round(dai / o))): t = -dai / 2 + dai * i / round(dai / o) + (z / 2 if ax == 2 else 0); bmesh.ops.bisect_plane(b, geom=b.verts[:] + b.edges[:] + b.faces[:], plane_co=[t if j == ax else 0 for j in range(3)], plane_no=[1 if j == ax else 0 for j in range(3)])
    b.normal_update(); b.faces.index_update(); h.nhap(b, slot, mau, M, tran=.012, **k)
def day_da(h, a, b, z, cao, day=.3, to=.62, mau=(DA, DA2, DA3), lo=.03):
    """Một hàng đá xếp từ a tới b (xy), mỗi viên mỗi cỡ"""
    a, b = V((*a, z)), V((*b, z)); d = b - a; L = d.length; g = math.atan2(d.y, d.x); x = 0
    while x < L - .05:
        w = min(L - x, to * r.uniform(.7, 1.35)); w = L - x if L - x - w < .22 else w; c = a + d * ((x + w / 2) / L)
        h.hop(w - .022, day * r.uniform(.96, 1.06), cao - .02 + r.uniform(-.008, .008), SON, r.choice(mau), T(c.x, c.y, c.z, rz=g) @ T(0, r.uniform(-lo, lo) * .5), vat=.035, tran=.08, toi=.14); x += w
def tuong_tron(h, M, ys, zs, R, day, n=40):
    """Mảng tường dày, đứng trong mặt phẳng yz, khoét lỗ tròn bán kính R ở gốc: hai mặt và lòng lỗ, chia vòng để màu đỉnh loang được"""
    g = [math.atan2(z, y) for y in ys for z in zs]; goc = sorted([2 * pi * i / n for i in range(n) if min(abs((2 * pi * i / n - x + pi) % (2 * pi) - pi) for x in g) > .07] + [x % (2 * pi) for x in g])
    def bien(a): c, s = math.cos(a), math.sin(a); return min((ys[c > 0] / c) if abs(c) > 1e-6 else 9e9, (zs[s > 0] / s) if abs(s) > 1e-6 else 9e9)
    b = bmesh.new(); mat = []
    for x in (-day / 2, day / 2): mat.append([[b.verts.new((x, math.cos(a) * d, math.sin(a) * d)) for a in goc for d in ((R + (bien(a) - R) * t),)] for t in (0, .3, .62, 1)])
    def noi(p, q):
        for i in range(len(p)): j = (i + 1) % len(p); b.faces.new((p[i], p[j], q[j], q[i]))
    for v in mat:
        for p, q in zip(v, v[1:]): noi(p, q)
    noi(mat[0][0], mat[1][0]); noi(mat[0][3], mat[1][3]); bmesh.ops.recalc_face_normals(b, faces=b.faces); b.normal_update(); b.faces.index_update(); h.nhap(b, SON, VOI, M, tran=.012)
def xoan(h, M, R, day, mau, vongs=1.35, n=14, slot=SON, dep=.8, goc=0):
    """Vân mây xoắn: ống thuôn cuộn vào trong, nằm trong mặt phẳng xz"""
    ds = []
    for i in range(n + 1): t = i / n; a = goc + t * vongs * 2 * pi; q = R * (1 - .82 * t); ds.append(((math.cos(a) * q, 0, math.sin(a) * q), day * (1 - .45 * t), day * dep * (1 - .45 * t)))
    h.ong(ds, slot, mau, M, n=6, toi=.1)
def dia(h, M, R=.13, mau=LAM):
    """Đĩa sứ men lam gắn vữa: mặt quay về -Y của M"""
    Q = M @ T(rx=pi / 2); h.tien([(R, 0), (R * .86, .028)], SON, SU, Q, n=12, toi=0); h.tien([(R * .74, .026), (R * .72, .034)], SON, mau, Q, n=12, toi=0); h.tien([(R * .52, .032), (R * .5, .038)], SON, SU, Q, n=10, toi=0)
    for k in range(6): a = k * pi / 3; h.tam([(R * u, R * v, 0) for u, v in ((.06, 0), (.24, -.1), (.44, 0), (.24, .1))], SON, mau, Q @ T(0, 0, .041, rz=a))
def sen(h, M, R, cao, mau, n=10, mau2=None):
    """Vành cánh sen úp"""
    for lop, (k, ma) in enumerate(((1, mau), (.86, mau2 or mau))):
        for i in range(n): a = (i + lop * .5) * 2 * pi / n; h.cau(R * 2.6 / n, R * .16, cao * .62, SON, ma, M @ T(rz=a) @ T(0, -R * k, cao * (.42 + .22 * lop), rx=-.5), u=7, v=5, toi=.3)

# ---------- Mái: một mặt dốc cong lõm, bốn góc hất lên ----------
class Doc:
    def __init__(s, M, W, w, D, H, hat, mu=2.6): s.M, s.W, s.w, s.D, s.H, s.hat, s.mu = M, W, w, D, H, hat, mu
    def P(s, u, t):   # u: ngang (m), t: 0 diềm .. 1 đỉnh; trong hệ riêng: diềm ở y=-D, đỉnh ở y=0
        return V((u, -s.D * (1 - t), s.H * t * (.52 + .48 * t) + s.hat * min(1.15, abs(u) / s.W) ** s.mu * max(0, 1 - t) ** 1.6))
    def het(s, u): return 1 if abs(u) <= s.w else max(0, (s.W - abs(u)) / (s.W - s.w))
    def phap(s, u, t): e = .01; return (s.P(u + e, t) - s.P(u - e, t)).cross(s.P(u, t + e) - s.P(u, t - e)).normalized()
def lop_ngoi(h, d, tu, den, hang, buoc=.29, R=.088):
    """Ngói âm dương từ hàng tu tới den (không kể den) trong tổng số hang"""
    n = int(2 * d.W / buoc); b = bmesh.new(); ma = []
    # Ngói âm: mặt nền, mỗi hàng gối lên hàng dưới một chút
    for j in range(tu, den):
        t0, t1 = j / hang, min(1, (j + 1.12) / hang); m = 26
        for i in range(m):
            u0, u1 = -d.W + 2 * d.W * i / m, -d.W + 2 * d.W * (i + 1) / m; q = []
            for u, t in ((u0, t0), (u1, t0), (u1, t1), (u0, t1)):
                tt = min(t, d.het(u)); q.append(d.P(u, tt) + d.phap(u, tt) * (.03 if t == t0 else .004))
            if (q[0] - q[3]).length < .01 and (q[1] - q[2]).length < .01: continue
            vs = [b.verts.new(p) for p in q]; f = b.faces.new(vs); ma.append(NGOI2)
    # Ngói dương: ống úp, đầu dưới hơi loe
    for i in range(n + 1):
        u = (i - n / 2) * buoc; het = d.het(u)
        for j in range(tu, den):
            t0, t1 = j / hang, (j + 1.15) / hang
            if t0 > het - .03: break
            t1 = min(t1, het); mau = r.choice((NGOI, NGOI, NGOI, NGOI2, NGOI2, NGOI3)); mau = '#a79c80' if r.random() < .05 else mau; vong = []
            for t, k, nh in ((t0, 1.12, .035), (t1, .92, .008)):
                p, nn = d.P(u, t), d.phap(u, t); X = (d.P(u + .01, t) - d.P(u - .01, t)).normalized(); vong.append([b.verts.new(p + X * math.cos(a) * R * k + nn * (math.sin(a) * R * k + nh - .02)) for a in (pi * q / 4 for q in range(5))])
            for q in range(4): b.faces.new((vong[0][q], vong[0][q + 1], vong[1][q + 1], vong[1][q])); ma.append(mau)
            b.faces.new(vong[0][::-1]); ma.append('#6d3a26' if j else NGOI2)
    b.normal_update(); b.faces.index_update()
    for f in b.faces:
        if f.normal.dot(V((0, -.5, 1))) < 0 and len(f.verts) == 4: f.normal_flip()
    # nhap() tô một màu cho cả khối: tách theo màu
    for m in dict.fromkeys(ma):
        c = bmesh.new(); vs = {}
        for f, x in zip(b.faces, ma):
            if x != m: continue
            for v in f.verts: vs.setdefault(v, None)
            for v in f.verts: vs[v] = vs[v] or c.verts.new(v.co)
            c.faces.new([vs[v] for v in f.verts])
        c.normal_update(); c.faces.index_update(); h.nhap(c, SON, m, d.M, toi=0, tran=.1)
    b.free()
def diem(h, d, n=26):
    """Ván diềm gỗ và trần mái dưới diềm"""
    for i in range(n):
        u0, u1 = -d.W + 2 * d.W * i / n, -d.W + 2 * d.W * (i + 1) / n; a, b_ = d.P(u0, 0), d.P(u1, 0); m = (a + b_) / 2; e = b_ - a
        h.hop(e.length + .012, .07, .15, GO, GOD, d.M @ T(m.x, m.y + .03, m.z - .145, ry=-math.atan2(e.z, e.x)), vat=0, tho=0); h.hop(e.length + .012, .085, .03, SON, VANG, d.M @ T(m.x, m.y + .025, m.z - .165, ry=-math.atan2(e.z, e.x)), vat=0)
    b = bmesh.new(); L = [[b.verts.new(d.P(u, t) - V((0, 0, .07))) for t in (0, .35 * d.het(u), min(1, d.het(u)) * .96)] for u in (-d.W + 2 * d.W * i / n for i in range(n + 1))]
    for p, q in zip(L, L[1:]):
        for j in range(2):
            if len({tuple(round(c, 4) for c in v.co) for v in (p[j], q[j], q[j + 1], p[j + 1])}) == 4: b.faces.new((p[j], p[j + 1], q[j + 1], q[j]))
    b.normal_update(); b.faces.index_update(); h.nhap(b, GO, '#5f3825', d.M, toi=0)
def min_(ds, k=3):
    """Nội suy Catmull-Rom cho đường gồm (điểm, hệ số)"""
    q = [(*V(p), w) for p, w in ds]; q = [q[0]] + q + [q[-1]]; ra = []
    for a, b, c, d in zip(q, q[1:], q[2:], q[3:]): ra += [tuple(.5 * (2 * b[i] + (c[i] - a[i]) * t + (2 * a[i] - 5 * b[i] + 4 * c[i] - d[i]) * t * t + (3 * b[i] - a[i] - 3 * c[i] + d[i]) * t ** 3) for i in range(4)) for t in (j / k for j in range(k))]
    return [(V(p[:3]), p[3]) for p in ra + [q[-1]]]
def bo(h, ds, rx, rz, mau=VOI2, M=None, n=8, k=2):
    """Bờ mái đắp vữa chạy qua các điểm"""
    ds = min_(ds, k)
    h.ong([(p, rx * k, rz * k) for p, k in ds], SON, mau, M, n=n, toi=.12)

def mieu():
    y0, HX, HY, ZN, ZM = .05, 2.35, 2.05, .42, 3.1; ph = []
    # 1. Nền đá san hô hai tầng, bậc tam cấp, thành bậc cuốn mây
    h = Hinh('Nen'); hop_min(h, 5.5, 4.6, .5, SON, DA2, T(0, y0, -.12), o=.6)
    for z, c, ra in ((-.12, .28, .06), (.13, .22, 0)):
        x, y = 2.9 + ra, 2.45 + ra; day_da(h, (-x, y0 - y), (x, y0 - y), z, c, lo=.05); day_da(h, (x, y0 - y), (x, y0 + y), z, c, lo=.05); day_da(h, (x, y0 + y), (-x, y0 + y), z, c, lo=.05); day_da(h, (-x, y0 + y), (-x, y0 - y), z, c, lo=.05)
    for a, b, q in (((-3, y0 - 2.5), (3, y0 - 2.5), 0), ((3, y0 - 2.5), (3, y0 + 2.5), 0), ((3, y0 + 2.5), (-3, y0 + 2.5), 0), ((-3, y0 + 2.5), (-3, y0 - 2.5), 0)): day_da(h, a, b, .33, .11, day=.42, to=1.1, mau=(DA3, '#d8cdb8'), lo=.01)
    for i in range(9):   # gạch lát
        for j in range(8): h.hop(.585, .56, .03, SON, r.choice(('#c98a62', '#bd7c56', '#d49a70')), T(-2.4 + i * .6, y0 - 2.02 + j * .575, ZN - .02), vat=.01, toi=0)
    for k in range(3): day_da(h, (-1.12, -2.66 - k * .33), (1.12, -2.66 - k * .33), -.12, .43 - k * .125, day=.4, to=.8, mau=(DA3, '#d8cdb8'), lo=.008)
    for s in (-1, 1):
        b = bmesh.new(); pr = [(-2.45, .62), (-2.62, .62), (-2.95, .42), (-3.3, .22), (-3.52, .2), (-3.62, .1), (-3.62, -.12), (-2.45, -.12)]; vs = [[b.verts.new((s * x, y, z)) for y, z in pr] for x in (1.14, 1.4)]
        for a in vs: b.faces.new(a)
        for i in range(8): b.faces.new((vs[0][i], vs[0][(i + 1) % 8], vs[1][(i + 1) % 8], vs[1][i]))
        bmesh.ops.recalc_face_normals(b, faces=b.faces); ve = [f for f in bmesh.ops.bevel(b, geom=b.edges[:], offset=.025, segments=1, affect='EDGES', profile=.5)['faces']]; b.normal_update(); b.faces.index_update(); h.nhap(b, SON, DA3, vien=ve)
        h.tien([(.2, -.16), (.215, -.12), (.215, .12), (.2, .16)], SON, DA3, T(s * 1.27, -3.5, .22, ry=pi / 2), n=18, toi=.1); xoan(h, T(s * 1.45, -3.5, .22, rz=s * pi / 2), .17, .026, VOI, goc=pi * .5)
        h.tien([(.2, 0), (.22, .06), (.17, .1), (.12, .2), (.16, .26), (.1, .3)], SON, DA2, T(s * 2.35, -2.72, 0) @ T(0, -.5, -.02), n=14); sen(h, T(s * 2.35, -3.22, .16), .15, .2, '#e9a7a0', 8, '#f4c9bd'); h.cau(.1, .1, .14, SON, '#f2d9b0', T(s * 2.35, -3.22, .38), u=10, v=7)
    ph.append(h.xong('Nen'))

    # 2. Khung: trụ vuông góc hiên, cột gỗ chân sen, xà, kẻ
    h = Hinh('Khung')
    for s in (-1, 1):
        x = s * HX; h.hop(.56, .56, .3, SON, DA, T(x, -1.95, ZN), vat=.04); hop_min(h, .44, .44, 2.32, SON, VOI, T(x, -1.95, ZN + .3), o=.5); h.hop(.54, .54, .12, SON, DA3, T(x, -1.95, ZN + 2.56), vat=.03)
        for f, (dx, dy, rz) in enumerate(((0, -.222, 0), (s * .222, 0, s * pi / 2))):   # ô son ở hai mặt trụ, viền vàng, không chữ
            Q = T(x + dx, -1.95 + dy, 0, rz=rz); h.hop(.3, .02, 1.94, SON, VANG, Q @ T(0, 0, ZN + .48), vat=.006); h.hop(.25, .03, 1.88, SON, CHU, Q @ T(0, 0, ZN + .51), vat=.006, toi=.35)
            for z in (.68, 2.2): h.hop(.12, .04, .12, SON, VANG, Q @ T(0, 0, ZN + z) @ T(0, 0, .06, ry=pi / 4) @ T(0, 0, -.06), vat=.01)
            h.cau(.045, .03, .32, SON, '#d8693f', Q @ T(0, -.012, ZN + 1.45), u=6, v=6)
        x = s * 1.02; h.tien([(.27, 0), (.28, .08), (.22, .12)], SON, DA, T(x, -1.95, ZN), n=16); sen(h, T(x, -1.95, ZN + .08), .21, .17, DA3, 10); h.tien([(.15, .2), (.165, .8), (.16, 1.6), (.14, 2.62)], GO, '#a14a34', T(x, -1.95, ZN), n=14, toi=.3, tho=2)
        for z in (.36, 2.42): h.tien([(.168, z), (.172, z + .02), (.172, z + .07), (.165, z + .09)], SON, VANG, T(x, -1.95, ZN), n=14, toi=0)
        for q in (-1, 1):   # kẻ cong đỡ xà
            h.ong([((x + q * .12, -1.95, ZN + 2.1), .05, .05), ((x + q * .2, -1.95, ZN + 2.36), .06, .06), ((x + q * .42, -1.95, ZN + 2.52), .055, .06), ((x + q * .6, -1.95, ZN + 2.55), .02, .04)], GO, GOS, n=6)
        h.hop(.16, 1.3, .2, GO, GOD, T(x, -1.35, ZN + 2.56), vat=.02); h.hop(.2, 1.3, .22, GO, GOD, T(s * HX, -1.35, ZN + 2.62), vat=.02)
        h.ong([((x, -2.02, ZN + 2.5), .06, .06), ((x, -2.28, ZN + 2.58), .06, .065), ((x, -2.46, ZN + 2.69), .03, .035)], GO, GOS, n=6)
    h.hop(4.9, .22, .22, GO, GOS, T(0, -1.95, ZN + 2.62), vat=.025); h.hop(4.84, .24, .05, SON, NGOC, T(0, -1.95, ZN + 2.58), vat=.01); h.hop(1.56, .1, .42, GO, GOD, T(0, -2.1, ZN + 2.2, rx=.16), vat=.02); h.hop(1.42, .1, .3, SON, CHU, T(0, -2.13, ZN + 2.255, rx=.16), vat=.012)   # hoành phi để trống
    for x in (-.71, .71): h.hop(.035, .11, .3, SON, VANG, T(x, -2.135, ZN + 2.255, rx=.16), vat=.006)
    for z in (0, .28): h.hop(1.42, .11, .03, SON, VANG, T(0, -2.135, ZN + 2.25, rx=.16) @ T(0, 0, z), vat=.006)
    dia(h, T(0, -2.21, ZN + 2.41, rx=.16), .1)
    for s in (-1, 1): xoan(h, T(s * .36, -2.205, ZN + 2.41, rx=.16) @ Matrix.Diagonal((s, 1, 1, 1)), .1, .016, VANG, goc=pi)
    for s in (-1, 1):
        for y in (.6, 1.6): h.hop(.18, .18, .2, GO, GOD, T(s * 1.02, y, ZN + 2.62), vat=.02)
    h.hop(5, .2, .2, GO, GOD, T(0, 1.95, ZN + 2.62), vat=.02); ph.append(h.xong('Khung'))

    # 3. Tường đá quét vôi: chân tường và góc để lộ đá, cửa tròn hoa sen
    h = Hinh('Tuong'); loang = '#e9dabd'
    for s in (-1, 1):
        for z in (0, .27, .54): day_da(h, (s * HX, -.95), (s * HX, 2.2), ZN + z, .27, day=.4, to=.5)
        # cửa sổ tròn: một mảng tường liền khoét lỗ tròn thật, khung đá nổi ra ngoài, trong lòng là nan hoa sen
        tuong_tron(h, T(s * HX, .8, ZN + 1.77), (-1.73, 1.4), (-.96, .96), .6, .3)
        for m in (-1, 1): Q = T(s * HX + m * .145, .8, ZN + 1.77, ry=pi / 2); h.vong(.645, .075, SON, DA3, Q, n=32, m=6); h.vong(.565, .034, SON, NGOC, Q, n=32, m=5)
        Q = T(s * HX, .8, ZN + 1.77, ry=pi / 2); h.vong(.27, .034, GO, GOS, Q, n=20, m=5); h.vong(.585, .04, GO, GOD, Q, n=32, m=5)
        for k in range(8): a = k * pi / 4; h.ong([((math.cos(a) * .27, math.sin(a) * .27, 0), .026, .026), ((math.cos(a + .2) * .43, math.sin(a + .2) * .43, 0), .036, .026), ((math.cos(a) * .585, math.sin(a) * .585, 0), .024, .024)], GO, GOS, Q, n=5)
        for m in (-1, 1): sen(h, Q @ T(0, 0, m * .02) @ Matrix.Diagonal((1, 1, m, 1)), .12, .06, '#d98f78', 8, '#efc2a6')
        h.cau(.092, .092, .062, SON, '#e9c56c', Q, u=14, v=7)   # đài sen bịt giữa bông, nhìn từ bên nào cũng kín
        for z, y in ((.9, -.8), (1.2, -.75), (2.2, 2.04), (1.86, 2.1), (1.1, 1.98), (2.42, -.78)): h.hop(.36, r.uniform(.24, .42), .24, SON, r.choice((DA, DA3, DA2)), T(s * HX, y, ZN + z), vat=.04)
        hop_min(h, .33, 3.1, .07, SON, LAM, T(s * HX, .64, ZN + 2.5), o=.5, vat=.01)
    for z in (0, .27, .54): day_da(h, (-HX, 2.1), (HX, 2.1), ZN + z, .27, day=.4, to=.55)
    hop_min(h, 4.7, .3, 1.92, SON, VOI, T(0, 2.1, ZN + .81), o=.32)
    for x, z in ((-2.2, 1), (-1.9, 2.3), (2.15, 1.4), (2.0, 2.35), (.4, .95), (-.7, 2.42)): h.hop(r.uniform(.3, .46), .36, .24, SON, r.choice((DA, DA3, DA2)), T(x, 2.1, ZN + z), vat=.04)
    for s in (-1, 1): h.hop(.62, .26, 2.72, SON, VOI, T(s * 2.02, -.9, ZN), vat=.02)   # má tường hai bên cửa
    ph.append(h.xong('Tuong'))

    # 4. Cửa thượng song hạ bản, bàn thờ
    h = Hinh('Cua'); h.hop(3.5, .16, .14, GO, GOD, T(0, -.9, ZN), vat=.02); h.hop(3.5, .18, .16, GO, GOD, T(0, -.9, ZN + 2.12), vat=.02)
    for x in (-1.72, -.84, .84, 1.72): h.hop(.12, .18, 2.3, GO, GOD, T(x, -.9, ZN), vat=.02)
    for k in range(17): h.hop(.045, .05, .34, GO, GOS, T(-1.6 + k * .2, -.9, ZN + 2.28), vat=.008)
    h.hop(3.5, .16, .12, GO, GOD, T(0, -.9, ZN + 2.6), vat=.02)
    def canh(M):
        W = .78
        for x in (-W / 2 + .045, W / 2 - .045): h.hop(.09, .075, 1.98, GO, GOS, M @ T(x, 0, .13), vat=.012)
        for z in (.13, .5, .98, 2.02): h.hop(W, .075, .09, GO, GOS, M @ T(0, 0, z), vat=.012)
        h.hop(W - .1, .035, .4, GO, '#8a4b33', M @ T(0, 0, .2), vat=.006); h.hop(W - .1, .035, .42, GO, '#8a4b33', M @ T(0, 0, .57), vat=.006); h.hop(.26, .05, .26, GO, GOS, M @ T(0, 0, .78) @ T(ry=pi / 4) @ T(0, 0, -.13), vat=.012)
        for k in range(5): h.tien([(.022, 1.05), (.022, 2.04)], GO, GOS, M @ T(-W / 2 + .15 + k * .12, 0, 0), n=6, toi=0)
    for s in (-1, 1): canh(T(s * 1.28, -.9, ZN)); canh(T(s * .84, -.9, ZN, rz=-s * 1.75) @ T(.41, 0, 0))
    h.hop(2, .72, .8, SON, DA3, T(0, 1.4, ZN), vat=.04); h.hop(2.14, .84, .1, SON, '#8d5236', T(0, 1.4, ZN + .8), vat=.02); h.hop(1.7, .05, .6, SON, CHU, T(0, 1.02, ZN + .16), vat=.012); h.hop(1.7, .06, .07, SON, VANG, T(0, 1.015, ZN + .74), vat=.01); h.hop(1.7, .06, .04, SON, VANG, T(0, 1.015, ZN + .14), vat=.01); dia(h, T(0, .99, ZN + .46), .17, NGOC)
    for s in (-1, 1): xoan(h, T(s * .5, .985, ZN + .46) @ Matrix.Diagonal((s, 1, 1, 1)), .16, .022, VANG, goc=pi)
    h.hop(1.5, .06, 1.35, SON, '#8f2f26', T(0, 1.86, ZN + .95), vat=.02); h.vong(.75, .05, SON, VANG, T(0, 1.83, ZN + 1.75, rx=pi / 2), n=18, cung=pi); h.tien([(.32, 0), (.3, .02)], SANG, '#ffcf7a', T(0, 1.8, ZN + 1.72, rx=pi / 2), n=24, toi=0); h.vong(.34, .03, SON, VANG, T(0, 1.79, ZN + 1.72, rx=pi / 2), n=24)
    h.tien([(.09, 0), (.15, .05), (.17, .13), (.15, .17), (.155, .19)], SON, SU, T(0, 1.32, ZN + .9), n=14); h.tien([(.172, .09), (.172, .12)], SON, LAM, T(0, 1.32, ZN + .9), n=14)
    for x, y, g in ((-.03, 0, -.08), (.02, .02, .02), (.05, -.02, .12)): h.ong([((x, 1.32 + y, ZN + 1.05), .006, .006), ((x + g * .3, 1.32 + y, ZN + 1.42), .006, .006)], SON, '#8d5236', n=4); h.cau(.014, .014, .018, SANG, '#ff8a3c', T(x + g * .3, 1.32 + y, ZN + 1.43), u=5, v=4, toi=0)
    for s in (-1, 1):
        h.tien([(.07, 0), (.03, .04), (.03, .16), (.06, .2), (.02, .22), (.032, .23), (.032, .42)], SON, VANG, T(s * .62, 1.34, ZN + .9), n=10); h.tien([(.034, .42), (.034, .52)], SON, '#f4ead2', T(s * .62, 1.34, ZN + .9), n=8); h.cau(.026, .026, .07, SANG, '#ffd27a', T(s * .62, 1.34, ZN + 1.49), u=6, v=5, toi=0)
        h.tien([(.05, 0), (.09, .1), (.06, .22), (.035, .28), (.05, .32)], SON, SU, T(s * .34, 1.42, ZN + .9), n=12)
    # đèn lồng hai bên hiên
    for s in (-1, 1): Q = T(s * 1.7, -1.95, ZN + 1.95); h.ong([((0, 0, .38), .008, .008), ((0, 0, .7), .008, .008)], SON, '#5e3a24', Q, n=4); h.tien([(.07, .06), (.15, .12), (.18, .22), (.15, .32), (.07, .38)], SANG, '#e8543a', Q, n=10, toi=.3); h.tien([(.08, .03), (.08, .07)], SON, VANG, Q, n=10); h.tien([(.08, .37), (.08, .41)], SON, VANG, Q, n=10); h.tien([(.012, -.14), (.03, .03)], SON, CHU, Q, n=6)
    ph.append(h.xong('Cua'))

    # 5. Mái dưới bốn mặt dốc, lợp dần từ diềm lên
    X, Y, x1, y1, H, hat = 2.76, 2.85, 1.78, .78, 1.12, .28; tam = T(0, y0 - .1, ZM); mat = []
    for k in range(4): dai, rong = (X, x1), (Y, y1); (W, w), (E, e) = (dai, rong) if k % 2 == 0 else (rong, dai); mat.append(Doc(tam @ T(rz=k * pi / 2) @ T(0, -e, 0), W, w, E - e, H, hat))
    hang = 8
    for m, (a, b) in enumerate(((0, 2), (2, 5), (5, 8))):
        h = Hinh(f'Mai{m}')
        for d in mat:
            lop_ngoi(h, d, a, b, hang)
            if m == 0: diem(h, d)
        if m == 0:
            for d, n in ((mat[0], 8), (mat[2], 8), (mat[1], 6), (mat[3], 6)):
                for i in range(n): u = (i - (n - 1) / 2) * (2 * d.W - .7) / (n - 1); p = d.P(u, .01); h.hop(.26, .1, .27, SON, VOI2, d.M @ T(p.x, p.y - .01, p.z - .02), vat=.03); dia(h, d.M @ T(p.x, p.y - .062, p.z + .115), .105, LAM if i % 2 else NGOC)
        if m == 2:
            for d in mat:   # bốn bờ quyết, đầu cuộn lên
                p = [d.P(d.W - (d.W - d.w) * t, t) for t in (1, .8, .6, .4, .22, .08, 0)]; ds = [(q + V((0, 0, .1)), 1 + .18 * i / 6) for i, q in enumerate(p)]; ra = (p[-1] - p[-3]); ra.z = 0; ra.normalize(); g = p[-1]
                ds += [(g + ra * a + V((0, 0, b)), k) for a, b, k in ((.06, .1, 1.02), (.11, .2, .86), (.11, .32, .7), (.04, .39, .56), (-.04, .36, .43), (-.05, .29, .32), (0, .26, .2))]; bo(h, ds, .1, .13, M=d.M)
                for q, t in enumerate((.3, .55)): c = d.P(d.W - (d.W - d.w) * t, t) + V((0, 0, .24)); xoan(h, d.M @ T(c.x, c.y, c.z + .06, rz=math.atan2(-ra.y, -ra.x) + pi), .16 - q * .02, .045, NGOC if q else VOI, goc=-pi / 2, vongs=1.1)
        ph.append(h.xong(f'Mai{m}'))

    # 6. Cổ diêm và mái trên
    h = Hinh('MaiTren'); zc = ZM + H - .1; hop_min(h, 2.4, 1.56, .7, SON, VOI, T(0, y0 - .1, zc), o=.4)
    for s in (-1, 1): hop_min(h, .64, 1.5, .4, SON, VOI, T(s * 1.5, y0 - .1, zc), o=.4); h.hop(.7, 1.6, .08, SON, DA3, T(s * 1.51, y0 - .1, zc + .38), vat=.02)   # bờ nóc dưới, hai bên cổ diêm
    for s in (-1, 1):
        Q = T(0, y0 - .1, zc) @ T(rz=0 if s < 0 else pi) @ T(0, -.785, 0); h.hop(2.46, .06, .07, SON, VANG, Q @ T(0, 0, .16), vat=.01); h.hop(2.46, .06, .07, SON, VANG, Q @ T(0, 0, .57), vat=.01)
        for x in (-1.16, -.42, .42, 1.16): h.hop(.11, .09, .5, SON, VANG, Q @ T(x, 0, .14), vat=.02)
        for x, w, m in ((-.79, .64, NGOC), (0, .74, CHU), (.79, .64, NGOC)): h.hop(w, .04, .34, SON, m, Q @ T(x, -.005, .23), vat=.01, toi=.3)
        dia(h, Q @ T(0, -.03, .4), .13)
        for q in (-1, 1): xoan(h, Q @ T(q * .25, -.03, .4) @ Matrix.Diagonal((q, 1, 1, 1)), .09, .016, VANG, goc=pi); xoan(h, Q @ T(q * .88, -.03, .39) @ Matrix.Diagonal((q, 1, 1, 1)), .13, .022, SU, goc=pi * .9); xoan(h, Q @ T(q * .69, -.03, .39) @ Matrix.Diagonal((-q, 1, 1, 1)), .1, .018, SU, goc=pi * .9)
    zt = zc + .66; tren = [Doc(T(0, y0 - .1, zt) @ T(rz=k * pi), 1.5, 1.5, 1.08, .52, .24) for k in (0, 1)]
    for d in tren:
        lop_ngoi(h, d, 0, 5, 5); diem(h, d, 16)
        for i in range(6): u = (i - 2.5) * .5; p = d.P(u, .01); h.hop(.22, .09, .23, SON, VOI2, d.M @ T(p.x, p.y - .01, p.z - .02), vat=.03); dia(h, d.M @ T(p.x, p.y - .055, p.z + .095), .088, NGOC if i % 2 else LAM)
        for s in (-1, 1):
            p = [d.P(s * 1.45, t) + V((0, 0, .1)) for t in (1, .75, .5, .25, 0)]; g = p[-1]; ds = [(q, 1) for q in p] + [(g + V((s * a, -b, c)), k) for a, b, c, k in ((.03, .1, .09, .95), (.05, .17, .2, .8), (.05, .14, .33, .62), (.03, .05, .38, .45), (.02, .01, .31, .3))]; bo(h, ds, .085, .11, M=d.M)
    for s in (-1, 1):   # hồi mái
        b = bmesh.new(); vs = [b.verts.new((s * 1.36, y0 - .1 + y, zt + z)) for y, z in ((-.94, .05), (.94, .05), (.46, .26), (0, .53), (-.46, .26))]; b.faces.new(vs if s > 0 else vs[::-1]); b.normal_update(); b.faces.index_update(); h.nhap(b, SON, VOI, toi=.2); dia(h, T(s * 1.38, y0 - .1, zt + .21, rz=s * pi / 2), .11)
    ph.append(h.xong('MaiTren'))

    # 7. Bờ nóc: đôi giao lá chầu mặt trời
    h = Hinh('Noc'); zz = zt + .54; yc = y0 - .1; cong = lambda x: .1 * (abs(x) / 1.5) ** 2.2 * 2.2
    n = 14
    for i in range(n):
        x0, x1_ = -1.53 + 3.06 * i / n, -1.53 + 3.06 * (i + 1) / n; xm = (x0 + x1_) / 2; a = math.atan2(cong(x1_) - cong(x0), x1_ - x0); Q = T(xm, yc, zz + cong(xm), ry=-a)
        h.hop(.226, .24, .32 + cong(xm), SON, VOI2, Q @ T(0, 0, -.12 - cong(xm)), vat=.012, toi=.1); h.hop(.226, .3, .07, SON, DA3, Q @ T(0, 0, .19), vat=.02)
        for s in (-1, 1): h.hop(.15, .02, .15, SON, (LAM, SU, NGOC, VANG)[i % 4], Q @ T(0, s * .125, -.02), vat=.02, toi=0)
    for s in (-1, 1):   # đầu kìm cuốn lá
        g = V((s * 1.53, yc, zz + cong(1.53) + .1)); bo(h, [(g + V((s * a, 0, b)), k) for a, b, k in ((-.15, 0, 1.1), (.06, .05, 1.05), (.18, .18, .92), (.2, .37, .78), (.1, .5, .64), (-.03, .47, .5), (-.06, .37, .38), (0, .31, .28), (.05, .34, .18))], .13, .12); xoan(h, T(s * 1.5, yc, zz + .41 + cong(1.5)) @ Matrix.Diagonal((-s, 1, 1, 1)), .09, .032, NGOC, goc=-pi / 2)
        # giao lá: thân uốn sóng, vây lá dọc lưng
        T0 = lambda t: V((s * (1.27 - .67 * t), yc + .03 * math.sin(t * 9), zz + .42 + cong(1.25 - .67 * t) + .12 * math.sin(t * 2 * pi + .3) + .1 * t)); m = 26
        h.ong([(T0(i / m), .03 + .075 * math.sin(min(1, .12 + i / m * .95) * pi) ** .7, .03 + .085 * math.sin(min(1, .12 + i / m * .95) * pi) ** .7) for i in range(m + 1)], SON, NGOC, n=8, toi=.25)
        for i in range(3, m, 2): p = T0(i / m); h.cau(.03, .025, .085, SON, VANG if i % 4 == 1 else SU, T(p.x + s * .03, p.y, p.z + .11, ry=s * .6), u=6, v=5, toi=0)
        for t, q in ((.22, -1), (.5, 1), (.72, -1)): p = T0(t); xoan(h, T(p.x, p.y, p.z - .1) @ Matrix.Diagonal((s, 1, 1, 1)), .11, .03, SU, goc=pi / 2, vongs=1.1)
        p = T0(1); Q = T(p.x, p.y, p.z) @ Matrix.Diagonal((s, 1, 1, 1)); h.cau(.15, .1, .11, SON, NGOC, Q @ T(-.06, 0, .05, ry=.25), u=10, v=8); h.cau(.1, .075, .05, SON, NGOC, Q @ T(-.19, 0, .07, ry=.35), u=8, v=6); h.cau(.09, .06, .03, SON, CHU, Q @ T(-.16, 0, -.0, ry=-.15), u=8, v=5)
        for y in (-1, 1): h.cau(.03, .02, .03, SON, SU, Q @ T(-.1, y * .085, .11), u=7, v=5, toi=0); h.cau(.014, .012, .014, SON, '#26313a', Q @ T(-.112, y * .102, .112), u=6, v=4, toi=0); h.ong([((.0, y * .06, .13), .025, .025), ((.12, y * .1, .26), .02, .02), ((.26, y * .1, .3), .006, .006)], SON, VANG, Q, n=5); h.ong([((.02, y * .07, .02), .03, .02), ((.14, y * .15, .08), .03, .015), ((.26, y * .16, .02), .006, .006)], SON, VANG, Q, n=5)
    Q = T(0, yc, zz + .66)   # mặt trời trên mây
    h.tien([(.24, -.05), (.27, -.03), (.27, .03), (.24, .05)], SON, '#f0a13c', Q @ T(rx=pi / 2), n=24, toi=.2)
    for y in (-1, 1): h.tien([(.2, 0), (.17, .02)], SANG, '#ffb347', Q @ T(0, y * .05, 0, rx=-y * pi / 2), n=22, toi=0)
    for k in range(13):
        a = pi * (-.12 + 1.24 * k / 12); h.ong([((math.cos(a) * .26, 0, math.sin(a) * .26), .05, .035), ((math.cos(a + .16) * .36, 0, math.sin(a + .16) * .36), .035, .025), ((math.cos(a + .05) * (.5 if k % 2 else .43), 0, math.sin(a + .05) * (.5 if k % 2 else .43)), .005, .005)], SON, CHU if k % 2 else VANG, Q, n=5, toi=0)
    for s in (-1, 1):
        for x, z, R in ((.2, -.3, .15), (.38, -.36, .11)): xoan(h, Q @ T(s * x, 0, z) @ Matrix.Diagonal((s, 1, 1, 1)), R, .05, SU, goc=pi * .8)
    h.hop(.5, .26, .16, SON, VOI2, Q @ T(0, 0, -.5), vat=.04); ph.append(h.xong('Noc'))
    to_ao.to(ph, reu=reu_da(1.3, .55), so=18); xuat('Mieu', ph)

# ---------- Bình phong cuốn thư ----------
def thuy_ba(h, M, w, z0, hang, R, mau):
    """Vảy sóng nước xếp lớp: mỗi vảy là ba nửa đĩa chồng nhau"""
    for j in range(hang):
        n = int(w / (R * 1.5)); y = -.012 * (hang - j)
        for i in range(n + 1 - j % 2):
            x = (i - (n - j % 2) / 2) * R * 1.5
            if abs(x) > w / 2 - R * .5: continue
            for k, (q, m) in enumerate(((1, SU), (.8, mau[(i + j) % len(mau)]), (.52, SU), (.34, mau[(i + j + 1) % len(mau)]))):
                b = bmesh.new(); a = [(math.cos(pi * t / 10) * R * q, math.sin(pi * t / 10) * R * q) for t in range(11)]; d0, d1 = y, y - .016 * (k + 1); f1 = [b.verts.new((x + u, d1, z0 + j * R * .62 + v)) for u, v in a]; f0 = [b.verts.new((x + u, d0, z0 + j * R * .62 + v)) for u, v in a]; b.faces.new(f1)
                for t in range(10): b.faces.new((f1[t], f0[t], f0[t + 1], f1[t + 1]))
                bmesh.ops.recalc_face_normals(b, faces=b.faces); b.normal_update(); b.faces.index_update()
                if b.faces[0].normal.y > 0: bmesh.ops.reverse_faces(b, faces=b.faces)
                b.normal_update(); h.nhap(b, SON, m, M, toi=.12, tran=.03)
def khoi_vien(h, ds, day, slot, mau, M, vat=.03, **k):
    """Tấm dày theo đường bao (x, z), giữa ở y=0"""
    b = bmesh.new(); a = [b.verts.new((x, -day / 2, z)) for x, z in ds]; c = [b.verts.new((x, day / 2, z)) for x, z in ds]; n = len(ds); f0 = b.faces.new(a); f1 = b.faces.new(c[::-1])
    for i in range(n): b.faces.new((a[i], c[i], c[(i + 1) % n], a[(i + 1) % n]))
    bmesh.ops.recalc_face_normals(b, faces=b.faces); e = [x for x in b.edges if (x.verts[0].co.y - x.verts[1].co.y) == 0]; ve = bmesh.ops.bevel(b, geom=e, offset=vat, segments=1, affect='EDGES', profile=.5)['faces']; b.normal_update(); b.faces.index_update(); h.nhap(b, slot, mau, M, vien=ve, **k)
def binh_phong():
    h = Hinh('BinhPhong'); day_da(h, (-1.95, -.2), (1.95, -.2), -.12, .32, day=.42, to=.6); day_da(h, (-1.95, .2), (1.95, .2), -.12, .32, day=.42, to=.6); h.hop(3.75, .7, .14, SON, DA3, T(0, 0, .19), vat=.035)
    bao = lambda w, z0, z1, e=0: [(-w, z0), (w, z0), (w, z1 - .3)] + [(w * (1 - .16 * math.sin(t * pi / 2) if t < 1 else .84), z1 - .3 + .16 * t) for t in (.5, 1)] + [(w * .74 * math.cos(pi * t / 14) + 0, z1 - .14 + (.3 + e) * math.sin(pi * t / 14) ** 1.3) for t in range(1, 14)] + [(-w * (1 - .16 * math.sin(t * pi / 2) if t < 1 else .84), z1 - .3 + .16 * t) for t in (1, .5)] + [(-w, z1 - .3)]
    khoi_vien(h, bao(1.24, .33, 2.18), .3, SON, VOI, T(), vat=.04, toi=.12); khoi_vien(h, bao(1.12, .45, 2.06), .36, SON, VANG, T(), vat=.015, toi=.1); khoi_vien(h, bao(1.05, .52, 1.99), .372, SON, '#a8cfc8', T(), vat=.012, toi=0)
    for s in (0, 1):
        M = T(rz=s * pi) @ T(0, -.19, 0); thuy_ba(h, M, 2.06, .53, 4, .21, (LAM, NGOC, '#6fb3b5')); Q = M @ T(0, -.005, 1.42)
        h.tien([(.27, 0), (.27, .03), (.24, .045)], SON, '#e8823a' if s == 0 else '#f1e3b4', Q @ T(rx=pi / 2), n=26, toi=0); h.vong(.3, .02, SON, VANG, Q @ T(0, -.02, 0, rx=pi / 2), n=28, m=5)
        for k in range(12): a = k * pi / 6; h.ong([((math.cos(a) * .33, -.01, math.sin(a) * .33), .03, .02), ((math.cos(a + .1) * .41, -.01, math.sin(a + .1) * .41), .02, .016), ((math.cos(a) * .48, -.01, math.sin(a) * .48), .004, .004)], SON, CHU if s == 0 else SU, Q, n=5, toi=0)
        for q in (-1, 1):
            for x, z, R in ((.6, .06, .14), (.8, -.06, .1), (.5, .28, .1), (.76, .25, .08)): xoan(h, Q @ T(q * x, -.015, z) @ Matrix.Diagonal((q, 1, 1, 1)), R, .026, SU, goc=pi * .85, vongs=1.2)
    for s in (-1, 1):   # hai cuộn thư rồi tới trụ búp sen
        h.tien([(.13, .33), (.15, .38), (.15, 1.86), (.13, 1.92)], SON, VOI2, T(s * 1.3, 0, 0), n=16, toi=.15)
        for z in (.42, 1.1, 1.78): h.tien([(.155, z), (.163, z + .015), (.163, z + .055), (.155, z + .07)], SON, NGOC, T(s * 1.3, 0, 0), n=16, toi=0)
        h.tien([(.1, 1.92), (.12, 1.98), (.06, 2.05), (.02, 2.12)], SON, VANG, T(s * 1.3, 0, 0), n=14); x = s * 1.66
        hop_min(h, .4, .4, 1.9, SON, VOI, T(x, 0, .33), o=.5); h.hop(.5, .5, .1, SON, DA3, T(x, 0, .33), vat=.03); h.hop(.5, .5, .07, SON, DA3, T(x, 0, 2.2), vat=.02); h.hop(.58, .58, .07, SON, VOI2, T(x, 0, 2.27), vat=.025); h.hop(.42, .42, .06, SON, NGOC, T(x, 0, 2.34), vat=.02)
        for k in range(4): Q = T(x, 0, 0, rz=k * pi / 2) @ T(0, -.203, 0); h.hop(.26, .02, 1.46, SON, VANG, Q @ T(0, 0, .55), vat=.006); h.hop(.21, .03, 1.4, SON, CHU, Q @ T(0, 0, .58), vat=.006, toi=.3)
        sen(h, T(x, 0, 2.38), .15, .14, '#e9a7a0', 8, '#f4c9bd'); h.tien([(.08, 2.4), (.135, 2.5), (.13, 2.6), (.07, 2.72), (.012, 2.82)], SON, '#f3cdb2', T(x, 0, 0), n=14, toi=.25)
    o = [h.xong('BinhPhong')]; to_ao.to(o, tam=.8, reu=reu_da(.8, .5)); xuat('BinhPhong', o)

# ---------- Bia đá: bệ và thân bia rời nhau để dựng lên được ----------
def bia():
    h = Hinh('Be'); day_da(h, (-.85, 0), (.85, 0), -.12, .26, day=.86, to=.7, lo=.01); h.hop(1.56, .74, .1, SON, DA3, T(0, 0, .13), vat=.03)
    for k in range(4):
        w, d = (1.44, .31) if k % 2 == 0 else (.64, .67); n = 9 if k % 2 == 0 else 4
        for i in range(n): h.cau(w / n * .58, .055, .1, SON, DA3 if i % 2 else '#ddd2bb', T(rz=k * pi / 2) @ T((i - (n - 1) / 2) * w / n, -d, .3, rx=-.35), u=8, v=7, toi=.35, meo=lambda p: (p.x * (1 - .75 * max(0, p.z / .1) ** 1.6), p.y, p.z))
    h.hop(1.36, .56, .12, SON, DA, T(0, 0, .22), vat=.03); h.hop(1.28, .48, .08, SON, DA3, T(0, 0, .34), vat=.02); be = h.xong('Be')
    h = Hinh('Bia'); w = .57; vai = lambda w, z0, z1: [(-w, z0), (w, z0), (w, z1 - .26)] + [(w * math.cos(pi * t / 16), z1 - .26 + .26 * math.sin(pi * t / 16) ** .8) for t in range(1, 16)] + [(-w, z1 - .26)]
    khoi_vien(h, vai(.6, 0, 1.5), .24, SON, DA2, T(), vat=.035, toi=.2, tran=.03); khoi_vien(h, vai(.56, .05, 1.455), .262, SON, DA3, T(), vat=.012, toi=.1)
    for s in (0, 1):
        M = T(rz=s * pi) @ T(0, -.131, 0); hop_min(h, .84, .012, .86, SON, '#8f887c', M @ T(0, 0, .17), o=.2, toi=.1)   # lòng bia mài phẳng, để trống
        for x in (-.44, .44): h.hop(.05, .03, .92, SON, '#ddd2bb', M @ T(x, -.004, .14), vat=.012, toi=.1)
        for z in (.12, 1.04): h.hop(.93, .03, .05, SON, '#ddd2bb', M @ T(0, -.004, z), vat=.012, toi=0)
        for q in (-1, 1):
            for z in (.24, .5, .76): xoan(h, M @ T(q * .503, -.006, z) @ Matrix.Diagonal((q, 1, 1, 1)), .05, .012, DA3, goc=pi / 2, vongs=1.1, n=10)
            for x, z, R in ((.22, 1.18, .085), (.36, 1.15, .06), (.16, 1.31, .055)): xoan(h, M @ T(q * x, -.006, z) @ Matrix.Diagonal((q, 1, 1, 1)), R, .018, '#ddd2bb', goc=pi * .85, vongs=1.2, n=12)
        h.tien([(.095, 0), (.095, .02), (.075, .032)], SON, '#e3d3a8', M @ T(0, 0, 1.24, rx=pi / 2), n=18, toi=0)
    b = h.xong('Bia'); b.location.z = .42; bpy.context.view_layer.update(); to_ao.to([be, b], tam=.6, reu=reu_da(.9, .55)); xuat('BiaDa', [be, b])

# ---------- Bài gỗ: tấm phẳng dài 4-5 thước, rộng 5 tấc, dày 1 tấc, khắc một mặt (bản thẩm định sử C1.9) nên dài : rộng : dày = 9 : 1 : 0,2 ----------
def anh_coc(trong=False):
    """trong: cùng vân gỗ ấy nhưng chưa có chữ, để cảnh khắc cọc hiện chữ dần"""
    W, H = 384, 2048; khac = np.zeros((H, W)) if trong else vet_khac.vet(H, W); ten = 'T_CocGoTrong' if trong else 'T_CocGo1836'   # vết đục, không phải chữ: chưa đưa chữ Hán lên bài gỗ vì chưa đối chiếu bản gốc
    q = np.random.default_rng(5); y, x = np.mgrid[0:H, 0:W].astype(float); tho = np.zeros((H, W))
    def on(ky, kx, bien):
        g = q.normal(0, 1, (ky + 2, kx + 2)); v, u = y / H * ky, x / W * kx; i, j = v.astype(int), u.astype(int); f, e = v - i, u - j; f, e = f * f * (3 - 2 * f), e * e * (3 - 2 * e); return bien * ((g[i, j] * (1 - e) + g[i, j + 1] * e) * (1 - f) + (g[i + 1, j] * (1 - e) + g[i + 1, j + 1] * e) * f)
    tho = on(3, 9, .07) + on(6, 26, .06) + on(10, 60, .035); vet = np.clip(on(5, 34, 1) - .9, 0, 1) * .3   # thớ gỗ chạy dọc, vài vệt nứt
    c = np.array([.80, .60, .39])[None, None] * (1 + tho[..., None] * np.array([1, 1.1, 1.25])) - vet[..., None]; mep = np.minimum(x, W - 1 - x) / W; c *= (1 + .16 * np.exp(-mep * 40) - .1 * np.exp(-((mep - .07) * 30) ** 2))[..., None]
    for cy, cx, R in ((300, 60, 26), (1180, 320, 34), (1700, 90, 22)): d = np.hypot((x - cx) * 1.6, (y - cy) * .75); c *= (1 - .32 * np.exp(-(d / R) ** 2) - .12 * np.exp(-((d - R * 1.6) / 7) ** 2))[..., None]
    c = vet_khac.khac_len(c, khac)
    a = np.concatenate([np.clip(c[::-1], 0, 1), np.ones((H, W, 1))], 2).astype(np.float32); o = bpy.data.images.new(ten, W, H, alpha=False); o.pixels.foreach_set(a.ravel()); o.filepath_raw = os.path.join(ART, 'Textures', ten + '.png'); o.file_format = 'PNG'; o.save()
def coc():
    if not thu or not os.path.exists(os.path.join(ART, 'Textures', 'T_CocGo1836.png')): anh_coc()
    h = Hinh('CocGo'); w, d, z1, zc = .11, .022, 1.36, .13; O_UV['T_CocGo1836'] = 1
    ds = [(-w, 0), (w, 0), (w, z1 - .03), (w - .012, z1 - .004), (.02, z1 + .004), (-w + .02, z1 - .002), (-w, z1 - .022)]   # đầu tấm cưa ngang, mòn góc
    khoi_vien(h, ds, d * 2, GO, '#d59a66', T(), vat=.006, toi=.32)
    for s in (0,):   # chỉ khắc một mặt, mặt kia để gỗ trơn
        M = T(0, -d - .0015, 0); n = 8; cao = z1 - .07 - zc
        for i in range(n):   # mặt khắc chữ, chia đốt để màu chân cọc sẫm dần
            a, b = zc + cao * i / n, zc + cao * (i + 1) / n; q = [(-w + .008, a), (w - .008, a), (w - .008, b), (-w + .008, b)]; bm = bmesh.new(); vs = [bm.verts.new((x, 0, z)) for x, z in q]; bm.faces.new(vs); bm.normal_update(); bm.faces.index_update(); t = i / n; toi = pha('#8d765c', '#ffffff', min(1, t * 2.4 + .1))
            h.nhap(bm, 'T_CocGo1836', toi, M, toi=0, tran=0, uv=lambda c, f: ((c.x + w - .008) / (2 * w - .016), (c.z - zc) / cao))
    b = bmesh.new(); vs = [[b.verts.new((x * (1 - .16 * max(0, t - .8) / .2), y * d * (1 - .6 * max(0, t - .8) / .2), -.62 * t)) for x, y in ((-w, -1), (w, -1), (w, 1), (-w, 1))] for t in (0, .45, .8, 1)]   # phần chôn xuống cát: vẫn là tấm phẳng, chỉ vát nhẹ ở mép dưới
    for p, q in zip(vs, vs[1:]):
        for i in range(4): b.faces.new((p[i], q[i], q[(i + 1) % 4], p[(i + 1) % 4]))
    b.faces.new(vs[-1]); bmesh.ops.recalc_face_normals(b, faces=b.faces); b.normal_update(); b.faces.index_update(); h.nhap(b, GO, '#b98052', toi=.3)
    for z in (.07, .1): h.ong([((math.cos(a) * (w + .012) if abs(math.cos(a)) < .7 else math.copysign(w + .012, math.cos(a)), math.sin(a) * (d + .016), z + .008 * math.sin(a * 2)), .013, .013) for a in (2 * pi * i / 14 for i in range(15))], SON, '#d9bd85', n=5, toi=0)
    c = h.xong('CocGo'); h = Hinh('DaKe')   # đá kê chân, chỉ hiện khi đã đóng xong
    for i in range(9): a = i * 2 * pi / 9 + r.uniform(-.1, .1); k = r.uniform(.8, 1.25); h.cau(.1 * k, .075 * k, .062 * k, SON, r.choice((DA, DA2, DA3, '#d8cdb8')), T(math.cos(a) * .2, math.sin(a) * .105, .02, rz=a + r.uniform(-.5, .5), rx=r.uniform(-.2, .2)), u=8, v=6, toi=.35, meo=lambda p: p * (1 + .14 * math.sin(p.x * 31 + p.y * 17)))
    for i in range(6): a = r.uniform(0, 6.28); h.cau(.035, .03, .025, SON, DA3, T(math.cos(a) * .34, math.sin(a) * .25, .005), u=6, v=5)
    h.ong([((math.copysign(min(w, abs(math.cos(q)) * w * 1.5), math.cos(q)) * 1.05, math.sin(q) * (d + .014), z1 - .115 + .006 * math.sin(q * 3)), .012, .03) for q in (2 * pi * i / 12 for i in range(13))], SON, CHU, n=6, toi=.2)   # dải vải điều buộc sau khi đóng xong
    for y, g, L in ((-.02, .25, .34), (.02, -.12, .27)): h.ong([((w + .02, y, z1 - .11), .012, .03), ((w + .05, y + g * .08, z1 - .11 - L * .35), .006, .034), ((w + .035, y + g * .2, z1 - .11 - L * .7), .006, .036), ((w + .055, y + g * .42, z1 - .11 - L), .003, .04)], SON, CHU, n=6, toi=.35)
    h.cau(.025, .03, .03, SON, '#c9483a', T(w + .022, 0, z1 - .11), u=8, v=6)
    k = h.xong('DaKe'); to_ao.to([c, k], tam=.4, dat=-.001, reu=None); xuat('CocGo', [c, k])

# ---------- Giếng và miếu cổ ở xa (cảnh đảo 1836 trong bản thẩm định sử) ----------
def da_xep(h, R, z, n, to, mau=(DA, DA2, DA3)):
    """Một vòng đá cuội xếp quanh miệng giếng"""
    for i in range(n): a = (i + r.uniform(-.12, .12)) * 2 * pi / n; k = r.uniform(.86, 1.14); h.cau(to * 1.25 * k, to * .95, to * .78 * k, SON, r.choice(mau), T(math.cos(a) * R, math.sin(a) * R, z, rz=a + pi / 2 + r.uniform(-.2, .2), rx=r.uniform(-.15, .15)), u=8, v=6, toi=.35, meo=lambda p, s=r.uniform(0, 9): p * (1 + .1 * math.sin(p.x * 17 + s) + .08 * math.sin(p.y * 23 + s * 2)))
def gieng():
    """Giếng đá thấp: ba vòng đá san hô xếp khan, nước tối bên trong, thùng gỗ và dây múc để cạnh"""
    h = Hinh('GiengDa'); R = .74; h.tien([(R + .1, -.15), (R + .06, .46)], SON, '#8d8474', n=18, nap=False, toi=.5); h.tien([(R - .12, .47), (R - .12, .06)], SON, '#4b473f', n=18, nap=False, toi=.75); h.tien([(R - .11, .05), (R - .11, .07)], SON, '#2e5660', n=18, toi=0)
    for z, n, to in ((.08, 15, .17), (.27, 14, .165), (.45, 13, .16)): da_xep(h, R, z, n, to)
    for i in range(5): a = r.uniform(0, 6.28); h.cau(.1, .085, .05, SON, DA3, T(math.cos(a) * 1.15, math.sin(a) * 1.1, .01), u=7, v=5)
    g = h.xong('GiengDa'); h = Hinh('ThungMuc'); M = T(1.12, -.42, 0, rz=.4); h.tien([(.15, 0), (.175, .15), (.19, .3)], GO, '#a8743f', M, n=12, nap=True, toi=.3); h.tien([(.165, .285), (.16, .305)], SON, '#2e5660', M, n=12, toi=0)
    for z, R2 in ((.06, .161), (.23, .188)): h.vong(R2, .01, SON, '#5f4a30', M @ T(0, 0, z), n=14, m=5, toi=0)
    h.ong([((math.cos(a) * .18, 0, .3 + math.sin(a) * .17), .009, .009) for a in (pi * i / 8 for i in range(9))], SON, '#d9bd85', M, n=5, toi=0)
    for k in range(3): h.vong(.15 - .012 * k, .014, SON, '#d9bd85', T(.72 + .012 * k, -1.02, .015 + .024 * k), n=16, m=5, bet=.9, toi=.1)
    t = h.xong('ThungMuc'); to_ao.to([g, t], tam=.4, dat=-.001, reu=reu_da(.5, .5)); xuat('GiengDa', [g, t])
def mieu_co():
    """Miếu cổ nhỏ nhìn từ xa: ba mặt tường đá xếp, mái ngói cũ hai dốc, trước để trống. Không có chữ trên miếu. Hình dáng là phỏng dựng."""
    h = Hinh('TuongCo'); W, D, H = 1.55, 1.2, 1.75; h.hop(2 * W + .7, 2 * D + .8, .34, SON, DA2, T(0, 0, -.2), vat=.06, toi=.3); h.hop(1.5, .5, .2, SON, DA, T(0, -D - .55, -.16), vat=.05)
    for k in range(5):
        z = .14 + k * H / 5; c = H / 5
        for a, b in (((-W, -D), (-W, D)), ((W, -D), (W, D)), ((-W, D), (W, D))): day_da(h, a, b, z, c, day=.34, to=.5)
        for s in (-1, 1): day_da(h, (s * (W + .1), -D), (s * .62, -D), z, c, day=.34, to=.45) if s < 0 else day_da(h, (.62, -D), (W + .1, -D), z, c, day=.34, to=.45)
    h.hop(1.75, .3, .2, GO, '#6d4b30', T(0, -D, .14 + H - .22), vat=.02); h.hop(2 * W - .2, .06, H - .1, SON, '#3a342c', T(0, D - .25, .16), vat=0, toi=.5); h.hop(1.1, .5, .62, SON, DA2, T(0, .5, .14), vat=.04, toi=.3); h.tien([(.09, 0), (.12, .08), (.1, .15)], SON, '#8a5a3c', T(0, .42, .76), n=10)
    for s in (-1, 1):   # đầu hồi
        b = bmesh.new(); q = [(0, -D - .1, 0), (0, D + .1, 0), (0, 0, .92)]; vs = [[b.verts.new((x, p[1], p[2])) for p in q] for x in (-.13, .13)]; b.faces.new(vs[0][::-1]); b.faces.new(vs[1]); [b.faces.new((vs[0][i], vs[0][(i + 1) % 3], vs[1][(i + 1) % 3], vs[1][i])) for i in range(3)]; bmesh.ops.recalc_face_normals(b, faces=b.faces); b.normal_update(); b.faces.index_update(); h.nhap(b, SON, VOI2, T(s * W, 0, .14 + H), toi=.25)
    t = h.xong('TuongCo'); h = Hinh('MaiCo'); doc = math.atan2(.92, D + .1); L = (D + .5) / math.cos(doc); dinh = .14 + H + .99
    for s in (0, 1):
        M = T(rz=s * pi) @ T(0, 0, dinh) @ T(rx=doc)   # mái đổ về phía -Y
        h.hop(2 * W + .8, L, .07, SON, '#8f4a30', M @ T(0, -L / 2, -.05), vat=.01, toi=.1); n = 19
        for i in range(n):
            x = -(W + .36) + i * 2 * (W + .36) / (n - 1)
            for j in range(4): a = L * j / 4; h.ong([((x + r.uniform(-.008, .008), -a + .02, .03), .075, .05), ((x, -a - L / 4 - .03, .045), .083, .058)], SON, r.choice((NGOI2, NGOI, '#a5563a', '#8c6a50', '#9c7a5c')), M, n=7, toi=.1, tran=.1)
    h.ong([((-W - .48, 0, dinh + .1), .1, .1), ((-W * .5, 0, dinh + .06), .1, .1), ((W * .5, 0, dinh + .06), .1, .1), ((W + .48, 0, dinh + .1), .1, .1)], SON, VOI2, n=8, toi=.1)
    m = h.xong('MaiCo'); to_ao.to([t, m], tam=.6, reu=reu_da(1.6, .7)); xuat('MieuCo', [t, m])

# ---------- Cây con và ụ đất ----------
def cay():
    h = Hinh('CayCon'); xanh = ('#9fc46a', '#86b45c', '#b4d07a'); than = [((0, 0, -.05), .02, .02), ((.015, .01, .2), .017, .017), ((-.01, .015, .42), .014, .014), ((.02, 0, .6), .01, .01)]; h.ong(than, 'VC', '#8d6b48', n=6)
    def chum(p, k, n, ng):
        for i in range(n):   # lá phong ba: thuôn, đầu tròn, gập nhẹ theo gân giữa
            a = i * 2.4 + r.uniform(-.2, .2); do = ng + (i / n) * .75; L = k * r.uniform(.8, 1.1); W = L * .27; b = bmesh.new(); g = [(0, .12, 0), (.35, .8, .05), (.72, 1, .03), (.94, .55, -.05), (1, 0, -.09)]; giua = [b.verts.new((t * L, 0, z * L)) for t, _, z in g]
            for s in (-1, 1):
                m = [b.verts.new((t * L, s * w * W, (z + .1 * w) * L)) for t, w, z in g[:-1]]
                for j in range(3): b.faces.new((giua[j], giua[j + 1], m[j + 1], m[j])[::s])
                b.faces.new((giua[3], giua[4], m[3])[::s])
            b.normal_update(); b.faces.index_update(); h.nhap(b, 'VC', r.choice(xanh), T(*p, rz=a) @ T(ry=-do), toi=.0, tran=.09)
    chum((.02, 0, .6), .23, 11, .15); chum((.1, .05, .44), .17, 7, .1); chum((-.1, -.04, .34), .16, 7, .05); chum((.05, -.09, .26), .13, 5, 0)
    for a, b in (((0, .015, .34), (.1, .05, .44)), ((-.005, .01, .24), (-.1, -.04, .34)), ((.01, 0, .16), (.05, -.09, .26))): h.ong([(a, .011, .011), (b, .008, .008)], 'VC', '#8d6b48', n=5)
    h.ong([((-.1, .07, -.08), .013, .013), ((-.07, .06, .55), .012, .012)], 'VC', '#d6b877', n=6)   # que tre chống, buộc lạt
    for z in (.3, .315): h.ong([((-.09, .07, z), .006, .006), ((-.04, -.03, z), .006, .006), ((.03, .02, z), .006, .006), ((-.09, .07, z), .006, .006)], 'VC', '#e8d5a2', n=4)
    c = h.xong('CayCon', goc=70); h = Hinh('MoDat'); b = bmesh.new(); vong = []; n = 18
    for t, z in ((1, -.02), (.86, .045), (.62, .115), (.4, .14), (.24, .105), (.12, .08)): vong.append([b.verts.new((math.cos(a) * .5 * t * (1 + .1 * math.sin(a * 3 + 1) + .05 * math.sin(a * 7)), math.sin(a) * .5 * t * (1 + .08 * math.sin(a * 2 + 2)), z + (.018 * math.sin(a * 5 + t * 9) if t < 1 else 0))) for a in (2 * pi * i / n for i in range(n))])
    for p, q in zip(vong, vong[1:]):
        for i in range(n): b.faces.new((p[i], p[(i + 1) % n], q[(i + 1) % n], q[i]))
    b.faces.new(vong[-1]); b.normal_update(); b.faces.index_update(); h.nhap(b, SON, '#8a5f3e', toi=-.15, tran=.09)
    for i in range(15): a, d = r.uniform(0, 6.28), r.uniform(.3, .62); k = r.uniform(.025, .055); h.cau(k, k * .9, k * .7, SON, r.choice(('#7c5436', '#9a6c47', '#6d4a30')), T(math.cos(a) * d, math.sin(a) * d, max(0, .13 - abs(d - .3) * .5), rz=a), u=6, v=5)
    for i in range(8): a = i * 2 * pi / 8 + .2; k = r.uniform(.85, 1.2); h.cau(.075 * k, .055 * k, .05 * k, SON, r.choice((DA, DA3, '#d8cdb8')), T(math.cos(a) * .52, math.sin(a) * .5, .012, rz=a + 1.5), u=8, v=6, toi=.35)
    for i in range(16):
        a = r.uniform(0, 6.28); d = r.uniform(.5, .62); x, y = math.cos(a) * d, math.sin(a) * d; L = r.uniform(.09, .17); g = r.uniform(0, 6.28); b = bmesh.new(); v = [b.verts.new(p) for p in ((-.012, 0, 0), (.012, 0, 0), (.03 * math.cos(g), .05 * math.sin(g), L))]; b.faces.new(v); b.normal_update(); b.faces.index_update(); h.nhap(b, SON, '#9cc05a', T(x, y, 0, rz=g), toi=.4)
    m = h.xong('MoDat', goc=60); to_ao.to([m], tam=.35, khac=[c], dat=-.001); xuat('CayCon', [c, m])

# ---------- Đồ xây dựng ----------
def do_xay():
    os_ = []; h = Hinh('XaGo'); h.hop(3.2, .2, .2, GO, '#b98052', T(0, 0, -.1), vat=.025)
    for x in (-1.1, 1.1):
        for k in range(3): h.hop(.03, .225, .225, SON, '#d9bd85', T(x + k * .035, 0, -.112), vat=.02, toi=0)
    os_.append(h.xong('XaGo')); h = Hinh('NgoiRoi'); b = bmesh.new(); vs = [[b.verts.new((math.cos(a) * .1 * k, y, math.sin(a) * .1 * k)) for a in (pi * q / 5 for q in range(6))] for y, k in ((-.19, 1.1), (.19, .9))]
    for q in range(5): b.faces.new((vs[0][q], vs[0][q + 1], vs[1][q + 1], vs[1][q]))
    b.normal_update(); b.faces.index_update(); h.nhap(b, SON, NGOI, toi=0); os_.append(h.xong('NgoiRoi'))
    h = Hinh('DongNgoi')
    for j in range(3):
        for i in range(6 - j): h.hop(.09, .4, .24, SON, r.choice((NGOI, NGOI2, NGOI3)), T(-.42 + i * .16 + j * .08, r.uniform(-.02, .02), j * .22, ry=.18), vat=.025)
    os_.append(h.xong('DongNgoi')); h = Hinh('DongDa')
    for j, n in enumerate((4, 3, 1)):
        for i in range(n): h.hop(.5, .36, .27, SON, r.choice((DA, DA2, DA3)), T((i - (n - 1) / 2) * .54, r.uniform(-.05, .05), j * .27, rz=r.uniform(-.1, .1)), vat=.04)
    os_.append(h.xong('DongDa')); h = Hinh('ConLan')   # con lăn kê dưới bia
    for x in (-.42, 0, .42): h.tien([(.055, -.75), (.06, 0), (.055, .75)], GO, '#b98052', T(0, x, .06, ry=pi / 2), n=9, tho=2, toi=0)
    os_.append(h.xong('ConLan')); h = Hinh('GianGiao'); TRE = '#cfae62'   # giàn giáo tre hai bên miếu
    def tre(a, b, R=.045):
        a, b = V(a), V(b); n = max(2, int((b - a).length / .55)); h.ong([(a + (b - a) * (i / n), R, R) for i in range(n + 1)], SON, TRE, n=6, toi=0)
        for i in range(1, n): p = a + (b - a) * (i / n); q = (b - a).normalized() * .018; h.ong([(p - q, R * 1.18, R * 1.18), (p + q, R * 1.18, R * 1.18)], SON, '#a98743', n=6, toi=0)
    for s in (-1, 1):
        x = s * 3.55
        for y in (-2.2, 0, 2.2): tre((x, y, -.1), (x + s * .02, y, 4.2)); tre((x + s * .8, y, -.1), (x + s * .75, y, 4.1)); tre((x - .1 * s, y, 2.35), (x + s * .95, y, 2.35), .035)
        for z in (1.2, 2.4, 3.7): tre((x, -2.6, z), (x, 2.6, z + .03), .038); tre((x + s * .78, -2.6, z), (x + s * .78, 2.6, z), .038)
        tre((x, -2.2, .1), (x, 0, 2.35), .035)
        for k in range(4): h.hop(.2, 4.7, .035, GO, '#c99a62', T(x + s * (.1 + k * .2), 0, 2.4), vat=.008, tho=1)
    os_.append(h.xong('GianGiao')); h = Hinh('Duc')   # đục: mũi thép chạm gốc, cán hướng lên
    h.ong([((0, 0, 0), .017, .003), ((0, 0, .05), .017, .007), ((0, 0, .13), .011, .011)], SON, '#aab4ba', n=8, toi=.25); h.tien([(.018, .12), (.021, .13), (.018, .15)], SON, '#d8a94c', n=10); h.tien([(.017, .15), (.024, .2), (.019, .26), (.024, .29), (.017, .305)], GO, '#a8683c', n=10, tho=2)
    os_.append(h.xong('Duc')); h = Hinh('VoNho')   # vồ đục: tay cầm ở gốc, cán dọc trục z, đầu vồ ở 0,26
    h.tien([(.014, -.09), (.019, -.07), (.015, 0), (.015, .27)], GO, '#c08a56', n=8, tho=2); h.tien([(.043, -.085), (.052, -.07), (.047, 0), (.052, .07), (.043, .085)], GO, '#8a5230', T(0, 0, .26, rx=pi / 2), n=12, tho=2)
    for q in (-.055, .055): h.tien([(.051, -.008), (.0535, 0), (.051, .008)], SON, '#d9bd85', T(0, q, .26, rx=pi / 2), n=12)
    os_.append(h.xong('VoNho')); h = Hinh('GiaKe')   # một cái giá chữ X, mặt kê cao 0,42, thanh ngang dọc trục x
    for x in (-.24, .24):
        for q in (-1, 1): h.ong([((x, q * .24, 0), .032, .032), ((x, 0, .3), .03, .03), ((x, -q * .15, .5), .026, .026)], GO, '#a87548', n=7, tho=2)
        h.vong(.045, .014, SON, '#d9bd85', T(x, 0, .3, ry=pi / 2), n=12, m=5)
    h.ong([((-.36, 0, .385), .034, .034), ((.36, 0, .385), .034, .034)], GO, '#b98052', n=8, tho=0)
    os_.append(h.xong('GiaKe')); h = Hinh('DonKhieng')   # đòn tre khiêng cọc, gốc ở giữa đòn, dọc trục y; hai vòng dây ôm bó cọc treo bên dưới
    n = 9; h.ong([((0, -1.75 + 3.5 * i / n, -.03 * math.sin(pi * i / n)), .036, .036) for i in range(n + 1)], SON, TRE, n=8, toi=0)
    for i in range(1, n): y = -1.75 + 3.5 * i / n; h.ong([((0, y - .012, -.03 * math.sin(pi * i / n)), .043, .043), ((0, y + .012, -.03 * math.sin(pi * i / n)), .043, .043)], SON, '#a98743', n=8, toi=0)
    for y in (-.52, .52): h.ong([((0, y, .045), .015, .015), ((-.05, y, -.02), .015, .015), ((-.34, y, -.52), .015, .015), ((-.345, y, -1.02), .015, .015), ((0, y, -1.055), .015, .015), ((.345, y, -1.02), .015, .015), ((.34, y, -.52), .015, .015), ((.05, y, -.02), .015, .015), ((0, y, .045), .015, .015)], SON, '#d9bd85', n=6, toi=.1); h.vong(.05, .018, SON, '#c9a86c', T(0, y, -.01, rx=pi / 2), n=12, m=5)
    os_.append(h.xong('DonKhieng')); to_ao.to(os_[2:4], tam=.4); xuat('DoXay', os_)

for x in viec: moi(); r.seed(7); {'mieu': mieu, 'binhphong': binh_phong, 'bia': bia, 'coc': coc, 'cay': cay, 'doxay': do_xay, 'coctrong': lambda: anh_coc(True), 'gieng': gieng, 'mieuco': mieu_co}[x]()
