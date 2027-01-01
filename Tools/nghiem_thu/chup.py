# Blender: chụp mô hình từ các máy quay đã khóa và dò chỗ hai bộ phận cắt nhau nhìn thấy được.
# Chạy: blender -b file.blend -P Tools/nghiem_thu/chup.py -- khoa.json thu_muc_ra
import bpy, sys, os, json, math
import numpy as np
from mathutils import Matrix, Vector as V
from mathutils.bvhtree import BVHTree
from mathutils.geometry import intersect_ray_tri
fk, ra = sys.argv[sys.argv.index('--') + 1:][:2]; K = json.load(open(fk, encoding='utf8')); ra = os.path.abspath(ra); os.makedirs(ra, exist_ok=True)
S = bpy.context.scene; os_ = [o for o in S.objects if o.type == 'MESH']; W, H = K['kho']
TEX = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Assets', 'HaiTrinhKy', 'Art', 'Textures')
for m in bpy.data.materials:
    nt = m.node_tree; nt.nodes.clear(); N = nt.nodes.new; L = nt.links.new; a = N('ShaderNodeVertexColor'); a.layer_name = 'Mau'; g = N('ShaderNodeGamma'); g.inputs[1].default_value = 2.2; L(a.outputs[0], g.inputs[0]); c = g.outputs[0]; f = os.path.join(TEX, m.name.split('.')[0] + '.png')
    if os.path.exists(f): t = N('ShaderNodeTexImage'); t.image = bpy.data.images.load(f, check_existing=True); x = N('ShaderNodeMix'); x.data_type = 'RGBA'; x.blend_type = 'MULTIPLY'; x.inputs[0].default_value = 1; L(c, x.inputs[6]); L(t.outputs[0], x.inputs[7]); c = x.outputs[2]
    b = N('ShaderNodeEmission' if m.name.startswith('SANG') else 'ShaderNodeBsdfDiffuse'); o = N('ShaderNodeOutputMaterial'); L(c, b.inputs[0]); L(b.outputs[0], o.inputs[0])
D = K['den']; w = bpy.data.worlds.new('nt'); S.world = w; bg = next((n for n in w.node_tree.nodes if n.type == 'BACKGROUND'), None) if w.node_tree else None
if bg is None: w.use_nodes = True; bg = next(n for n in w.node_tree.nodes if n.type == 'BACKGROUND')
bg.inputs[0].default_value = (*D['troi'][:3], 1); bg.inputs[1].default_value = D['troi'][3]
n = bpy.data.objects.new('nang', bpy.data.lights.new('nang', 'SUN')); S.collection.objects.link(n); n.data.energy = D['nang']; n.data.color = D['mau']; n.rotation_euler = [math.radians(x) for x in D['goc_do']]
S.render.engine = 'BLENDER_EEVEE'; S.view_settings.view_transform = 'Standard'; S.render.film_transparent = True; S.render.resolution_x, S.render.resolution_y, S.render.resolution_percentage = W, H, 100; S.render.image_settings.color_mode = 'RGBA'; S.eevee.taa_render_samples = 16
p = [o.matrix_world @ V(c) for o in os_ for c in o.bound_box]; lo, hi = [V([f(q[i] for q in p) for i in range(3)]) for f in (min, max)]
if 'khung' not in K:   # chỉ tính ở lần chụp mốc, sau đó khóa
    K['khung'] = {'tam': list((lo + hi) / 2), 'xa': (hi - lo).length * 1.55, 'f_px': W * 50 / 36}; json.dump(K, open(fk, 'w', encoding='utf8'), indent=1)
cam = bpy.data.objects.new('may', bpy.data.cameras.new('may')); S.collection.objects.link(cam); S.camera = cam; cam.data.sensor_fit = 'HORIZONTAL'; cam.data.sensor_width = 36; cam.data.clip_end = 200
may = {}; T = K['tham_chieu']; may['tham_chieu'] = (V(T['vi_tri']), Matrix([T['phai'], T['len'], [-x for x in T['truoc']]]).transposed(), T['f_px'])
for k, d in K['goc'].items(): d = V(d).normalized(); may[k] = (V(K['khung']['tam']) + d * K['khung']['xa'], (-d).to_track_quat('-Z', 'Y').to_matrix(), K['khung']['f_px'])
for k, (c, R, f) in may.items(): cam.matrix_world = Matrix.Translation(c) @ R.to_4x4(); cam.data.lens = f * 36 / W; S.render.filepath = os.path.join(ra, k + '.png'); bpy.ops.render.render(write_still=True)
# --- cắt nhau giữa các bộ phận
luoi = {}
for o in os_:
    M = o.matrix_world; vs = [M @ v.co for v in o.data.vertices]; o.data.calc_loop_triangles(); ts = [tuple(t.vertices) for t in o.data.loop_triangles]; luoi[o.name] = (vs, ts, BVHTree.FromPolygons(vs, ts))
vs = []; ts = []
for a, b, _ in luoi.values(): g = len(vs); vs += a; ts += [tuple(i + g for i in t) for t in b]
ca = BVHTree.FromPolygons(vs, ts); ten = list(luoi); diem = {}
def giao(A, B):
    r = []
    for P, Q in ((A, B), (B, A)):
        for i in range(3):
            a, b = P[i], P[(i + 1) % 3]; d = b - a; L = d.length
            if L < 1e-6: continue
            h = intersect_ray_tri(*Q, d / L, a, True)
            if h and 0 <= (h - a).dot(d / L) <= L: r.append(h)
    return r
for i, x in enumerate(ten):
    for y in ten[i + 1:]:
        va, ta, ba = luoi[x]; vb, tb, bb = luoi[y]; q = []
        for a, b in ba.overlap(bb): q += giao([va[j] for j in ta[a]], [vb[j] for j in tb[b]])
        q = list({tuple(round(c / .03) for c in z): z for z in q}.values())
        if q: diem[x + '+' + y] = q
kq = {k: {} for k in may}
for k, (c, R, f) in may.items():
    Rt = R.transposed()
    for cap, q in diem.items():
        l = []
        for z in q:
            v = Rt @ (z - c); L = (z - c).length; h = ca.ray_cast(c, (z - c) / L)
            if h[0] is not None and h[3] > L - .02: l.append([round(W / 2 - f * v.x / v.z, 1), round(H / 2 + f * v.y / v.z, 1), *[round(t, 3) for t in z]])
        if l: kq[k][cap] = l
json.dump({'tam_giac': {x: len(luoi[x][1]) for x in ten}, 'hop': [list(lo), list(hi)], 'giao_tong': {k: len(v) for k, v in diem.items()}, 'giao_thay': kq}, open(os.path.join(ra, 'hinh_hoc.json'), 'w'), indent=0)
print('[chup] xong', {k: {a: len(b) for a, b in v.items()} for k, v in kq.items()})
