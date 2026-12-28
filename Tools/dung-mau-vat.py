"""Ba mẫu vật minh họa (đá san hô, san hô cành, ốc biển) soi kính lúp ở chương 2, góp ý G4. Mẫu vật là HƯ CẤU, không chép từ hiện vật nào của tàu De Lanessan.
Tô bóng hai mức và viền mực giống model trong game. Ra: Art/Resources/MauVat/<tên>.png, nền trong suốt.
Chạy:  blender -b --factory-startup -P Tools/dung-mau-vat.py -- [tên...]
"""
import bpy, math, os, random, sys
from mathutils import Vector, noise

RA = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'HaiTrinhKy', 'Art', 'Resources', 'MauVat')
CHON = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []

def tuyen(h): c = [int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)]; return [x / 12.92 if x <= .04045 else ((x + .055) / 1.055) ** 2.4 for x in c] + [1]
def moi(ten, mau):
    bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.engine = 'BLENDER_EEVEE'; sc.render.resolution_x = sc.render.resolution_y = 768; sc.render.film_transparent = True; sc.view_settings.view_transform = 'Standard'
    sc.render.image_settings.file_format = 'PNG'; sc.render.image_settings.color_mode = 'RGBA'; sc.render.filepath = os.path.join(RA, ten + '.png')
    w = bpy.data.worlds.new('W'); sc.world = w
    c = bpy.data.objects.new('May', bpy.data.cameras.new('May')); sc.collection.objects.link(c); c.data.type = 'ORTHO'; c.data.ortho_scale = 2.75; c.location = (0, -6, 3.6); c.rotation_euler = (Vector((0, 0, 0)) - c.location).to_track_quat('-Z', 'Y').to_euler(); sc.camera = c
    l = bpy.data.objects.new('Nang', bpy.data.lights.new('Nang', 'SUN')); sc.collection.objects.link(l); l.data.energy = 3.2; l.data.use_shadow = False; l.rotation_euler = (math.radians(38), math.radians(-34), 0)
    # Màu đỉnh nhân với dải sáng ba nấc
    m = bpy.data.materials.new('Son'); m.use_nodes = True; n = m.node_tree.nodes; k = m.node_tree.links; n.clear()
    d = n.new('ShaderNodeBsdfDiffuse'); s = n.new('ShaderNodeShaderToRGB'); r = n.new('ShaderNodeValToRGB'); v = n.new('ShaderNodeVertexColor'); v.layer_name = 'Mau'; x = n.new('ShaderNodeMix'); x.data_type = 'RGBA'; x.blend_type = 'MULTIPLY'; x.inputs[0].default_value = 1; e = n.new('ShaderNodeEmission'); o = n.new('ShaderNodeOutputMaterial')
    d.inputs[0].default_value = (1, 1, 1, 1); r.color_ramp.interpolation = 'EASE'; el = r.color_ramp.elements; el[0].position = .04; el[0].color = tuyen('#8d86a8'); el[1].position = .62; el[1].color = (1, 1, 1, 1); g = el.new(.3); g.color = tuyen('#d8cfd0')
    vao = [i for i in x.inputs if i.type == 'RGBA']; ra = [i for i in x.outputs if i.type == 'RGBA'][0]
    k.new(d.outputs[0], s.inputs[0]); k.new(s.outputs[0], r.inputs[0]); k.new(r.outputs[0], vao[0]); k.new(v.outputs[0], vao[1]); k.new(ra, e.inputs[0]); k.new(e.outputs[0], o.inputs[0])
    mu = bpy.data.materials.new('Muc'); mu.use_nodes = True; mu.node_tree.nodes.clear(); e2 = mu.node_tree.nodes.new('ShaderNodeEmission'); e2.inputs[0].default_value = tuyen(mau); o2 = mu.node_tree.nodes.new('ShaderNodeOutputMaterial'); mu.node_tree.links.new(e2.outputs[0], o2.inputs[0]); mu.use_backface_culling = True
    return m, mu
def xong(ob, vl, to_mau, vien=.022):
    me = ob.data; me.materials.clear(); me.materials.append(vl[0]); me.materials.append(vl[1]); a = me.color_attributes.new('Mau', 'FLOAT_COLOR', 'POINT')
    a.data.foreach_set('color', [x for v in me.vertices for x in to_mau(v.co.copy(), v.normal.copy())])
    me.shade_smooth()
    s = ob.modifiers.new('Vien', 'SOLIDIFY'); s.thickness = vien; s.offset = 1; s.use_flip_normals = True; s.use_rim = False; s.material_offset = 1
    # Đặt vừa khung hình
    R = ob.rotation_euler.to_matrix(); M = bpy.context.scene.camera.rotation_euler.to_matrix().transposed(); b = [M @ R @ v.co for v in me.vertices]; lo, hi = [Vector([f(c[i] for c in b) for i in range(3)]) for f in (min, max)]; g = M.transposed() @ ((lo + hi) / 2); to = max((hi - lo)[:2]) * 2.15 / 2.4; ob.location = -g * (2.15 / to); ob.scale = [2.15 / to] * 3
    bpy.ops.render.render(write_still=True); print('[mẫu]', bpy.context.scene.render.filepath)
def tron(a, b, t): t = max(0, min(1, t)); return [a[i] + (b[i] - a[i]) * t for i in range(4)]
def vat(ten, dinh, mat): me = bpy.data.meshes.new(ten); me.from_pydata(dinh, [], mat); me.update(); o = bpy.data.objects.new(ten, me); bpy.context.scene.collection.objects.link(o); bpy.context.view_layer.objects.active = o; return o

def da():
    vl = moi('da', '#4a3a34'); bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=7, radius=1); o = bpy.context.object; lo = {}
    for i, v in enumerate(o.data.vertices):
        p = v.co.copy(); n = p.normalized(); q = p * 1.15 + Vector((3, 1, 7)); f = 1 + .34 * noise.noise(q) + .13 * noise.noise(q * 2.7)
        # Lỗ rỗ: hố tròn quanh các tâm Voronoi
        d1 = noise.voronoi(p * 5.2 + Vector((.3, 2, 5)))[0][0]; d2 = noise.voronoi(p * 11)[0][0]; h = (lambda a, c: a * a * (3 - 2 * a) * .07 + c * c * (3 - 2 * c) * .022)(min(1, max(0, 1.35 - d1 / .24)), min(1, max(0, 1.2 - d2 / .22))); lo[i] = h; v.co = Vector((n.x * 1.18, n.y, n.z * .78)) * (f - h)
    o.data.update(); t, s, r = tuyen('#e9dcc0'), tuyen('#c9b492'), tuyen('#8b6f58'); it = iter(range(len(o.data.vertices)))
    xong(o, vl, lambda c, n: tron(tron(t, s, .5 + 1.6 * noise.noise(c * 1.7)), r, lo[next(it)] * 13))

def san_ho():
    vl = moi('san-ho', '#6b2f33'); rng = random.Random(9); ngon = []; cu = bpy.data.curves.new('Canh', 'CURVE'); cu.dimensions = '3D'; cu.bevel_depth = 1; cu.bevel_resolution = 5; cu.use_fill_caps = True
    def canh(p, h, r, cap):
        s = cu.splines.new('POLY'); s.points.add(4); q = p.copy(); hh = h.copy()
        for i in range(5):
            s.points[i].co = (*q, 1); s.points[i].radius = r * (1 - .09 * i); q = q + hh * (.13 + .035 * (4 - cap)); hh = (hh + Vector((rng.uniform(-.16, .16), rng.uniform(-.12, .12), .1))).normalized()
        cuoi = Vector(s.points[4].co[:3])
        if cap == 0: ngon.append(cuoi); return
        k0 = rng.uniform(0, 6.28)
        for j in range(3 if cap > 1 else 2): a = k0 + j * 6.28 / (3 if cap > 1 else 2); canh(cuoi - hh * .04, (hh + Vector((math.cos(a) * .85, math.sin(a) * .5, .12))).normalized(), r * .74, cap - 1)
    for a in (0, 2.1, 4.2): canh(Vector((0, 0, 0)), Vector((math.cos(a) * .8, math.sin(a) * .45, .9)).normalized(), .17, 2)
    o = bpy.data.objects.new('SanHo', cu); bpy.context.scene.collection.objects.link(o); bpy.context.view_layer.objects.active = o; o.select_set(True); bpy.ops.object.convert(target='MESH'); o = bpy.context.object
    o.data.remesh_voxel_size = .022; bpy.ops.object.voxel_remesh(); print('[lưới]', len(o.data.vertices), flush=True)
    w = o.modifiers.new('Min', 'SMOOTH'); w.iterations = 5; bpy.ops.object.modifier_apply(modifier='Min')
    num = []
    for v in o.data.vertices:
        d = noise.voronoi(v.co * 13)[0][0]; k = max(0, 1 - d / .34); num.append(k); v.co += v.normal * (.022 * math.sin(min(1, k) * math.pi) - .012 * max(0, k - .6))
    o.data.update(); g, d, t = tuyen('#e0705f'), tuyen('#b9454b'), tuyen('#ffe6cf'); it = iter(range(len(num))); xa = lambda c: min((c - n).length for n in ngon)
    def mau(c, n): k = num[next(it)]; m = tron(d, g, c.z * 1.1); m = tron(m, t, 1 - xa(c) / .2); return tron(m, t, (k - .35) * .9)
    xong(o, vl, mau, .016)

def oc():
    vl = moi('oc-bien', '#54342c'); V, N = 6.2, 1100; M = 72; dinh, mat, uv = [], [], []
    for i in range(N + 1):
        t = i / N; a = t * V * 2 * math.pi; r = math.exp(.105 * (a - V * 2 * math.pi)); tam = Vector((math.cos(a) * r * .5, math.sin(a) * r * .5, -r * 2.3)); go = 1 + .05 * max(0, math.sin(a * 9)) ** 2
        for j in range(M): b = j / M * 2 * math.pi; R = r * .56 * go * (1 + .02 * math.cos(b * 14)); ngoai = Vector((math.cos(a), math.sin(a), 0)); dinh.append(tam + ngoai * math.cos(b) * R + Vector((0, 0, 1)) * math.sin(b) * R * 1.12); uv.append((t, b, a))
    for i in range(N):
        for j in range(M): k = (j + 1) % M; mat.append((i * M + j, (i + 1) * M + j, (i + 1) * M + k, i * M + k))
    # Miệng ốc loe ra rồi lõm vào
    cuoi = N * M; c = sum((dinh[cuoi + j] for j in range(M)), Vector()) / M; truoc = len(dinh); huong = Vector((-math.sin(V * 2 * math.pi), math.cos(V * 2 * math.pi), 0))
    for vong, (loe, sau) in enumerate(((1.1, .03), (1.06, .05), (.9, .0), (.72, -.1), (.3, -.34))):
        for j in range(M): dinh.append(c + (dinh[cuoi + j] - c) * loe + huong * sau); uv.append((2 + vong, 0, 0))
        d0 = cuoi if vong == 0 else truoc + (vong - 1) * M; d1 = truoc + vong * M
        for j in range(M): k = (j + 1) % M; mat.append((d0 + j, d1 + j, d1 + k, d0 + k))
    o = vat('Oc', dinh, mat); bpy.context.view_layer.objects.active = o; bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.mesh.normals_make_consistent(inside=False); bpy.ops.object.mode_set(mode='OBJECT')
    o.rotation_euler = (math.radians(28), math.radians(34), math.radians(-60)); bpy.context.view_layer.update()
    kem, nau, hong, cam = tuyen('#f6e7c8'), tuyen('#a8623c'), tuyen('#f3b79f'), tuyen('#d98d5a'); it = iter(range(len(uv)))
    def mau(co, n):
        t, b, a = uv[next(it)]
        if t >= 2: return tron(kem, hong, (t - 2) / 2.2)
        return tron(tron(kem, cam, .5 + .5 * math.sin(b * 2 + 1)), nau, (math.sin(b * 5 + .5 * math.sin(a * 6)) - .35) * 2.4)
    xong(o, vl, mau)

for ten, f in (('da', da), ('san-ho', san_ho), ('oc-bien', oc)):
    if not CHON or ten in CHON: f()
