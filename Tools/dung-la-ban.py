# La bàn và cái bàn của chị Linh, tách thành từng phần chuyển động được. Trong phòng lưu trữ và lúc mở sa bàn dùng chung đúng một la bàn, một cái bàn này.
#   LaBanKy.fbx    thân, vành sóng, kim, triện, ba bánh răng (mỗi thứ một object có tâm xoay riêng)
#   LaBanKhe.fbx, LaBanManh.fbx   ba khe và ba mảnh đồng đã đặt vào khe, bản nhẹ để nhìn từ xa trong phòng
#   BanSaBan.fbx   bàn nghiên cứu xẻ theo khe ván: NuaTruoc, NuaSau trượt ra hai phía, LongBan là lòng bàn nối giữa (dài 1 m, game kéo theo khoảng hở)
# Chỉ đọc ArtSource/BanLuuTru_01/BanVaDaoCu.blend, không ghi vào. Vật liệu tên X_... như Tools/xuat-phong.py.
# Chạy: blender -b --factory-startup -P Tools/dung-la-ban.py -- [--anh]
import math, os, sys
import bpy, bmesh
from mathutils import Matrix, Vector as V
GOC = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')); MODEL = os.path.join(GOC, 'Assets', 'HaiTrinhKy', 'Art', 'Models'); XE = -.092   # khe giữa hai tấm ván, xẻ ở đây thì không thấy vết cắt
bpy.ops.wm.open_mainfile(filepath=os.path.join(GOC, 'ArtSource', 'BanLuuTru_01', 'BanVaDaoCu.blend')); dg = bpy.context.evaluated_depsgraph_get(); sc = bpy.data.scenes.new('xuat')
def ten_goc(s): return s.rsplit('.', 1)[0] if s[-4:-3] == '.' and s[-3:].isdigit() else s
def vl(n): return bpy.data.materials.get('X_' + n) or bpy.data.materials.new('X_' + n)

class Bo:
    """Gom nhiều lưới thành một object, giữ vật liệu và UV"""
    def __init__(s): s.bm = bmesh.new(); s.uv = s.bm.loops.layers.uv.new('UV'); s.vl = []
    def _m(s, n):
        if n not in s.vl: s.vl.append(n)
        return s.vl.index(n)
    def them(s, ten, cat=0):
        """cat: -1 giữ phần trước vết xẻ, 1 giữ phần sau; mặt cắt được bịt lại"""
        o = bpy.data.objects[ten]; m = bpy.data.meshes.new_from_object(o.evaluated_get(dg), depsgraph=dg); b = bmesh.new(); b.from_mesh(m); b.transform(o.matrix_world)
        if cat:
            r = bmesh.ops.bisect_plane(b, geom=b.verts[:] + b.edges[:] + b.faces[:], plane_co=(0, XE, 0), plane_no=(0, 1, 0), clear_outer=cat < 0, clear_inner=cat > 0); c = [e for e in r['geom_cut'] if isinstance(e, bmesh.types.BMEdge)]
            if c: bmesh.ops.edgenet_fill(b, edges=c)
            bmesh.ops.recalc_face_normals(b, faces=b.faces)
        u = b.loops.layers.uv.active; q = {v: s.bm.verts.new(v.co) for v in b.verts}
        for f in b.faces:
            try: g = s.bm.faces.new([q[v] for v in f.verts])
            except ValueError: continue
            g.smooth = f.smooth; g.material_index = s._m(ten_goc(m.materials[f.material_index].name))
            for l, k in zip(f.loops, g.loops): k[s.uv].uv = l[u].uv if u else (l.vert.co.x * .5, l.vert.co.y * .5)
        b.free(); return s
    def hop(s, x0, x1, y0, y1, z0, z1, mau, vat=.004):
        b = bmesh.new(); bmesh.ops.create_cube(b, size=1); bmesh.ops.transform(b, matrix=Matrix.Translation(((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2)) @ Matrix.Diagonal((x1 - x0, y1 - y0, z1 - z0, 1)), verts=b.verts)
        if vat: bmesh.ops.bevel(b, geom=[e for e in b.edges if abs((e.verts[0].co - e.verts[1].co).normalized().y) > .9], offset=vat, segments=1, affect='EDGES', profile=.5)     # chỉ vát cạnh dọc, vì khối này bị kéo dài theo trục y
        q = {v: s.bm.verts.new(v.co) for v in b.verts}
        for f in b.faces:
            g = s.bm.faces.new([q[v] for v in f.verts]); g.material_index = s._m(mau)
            for l in g.loops: c = l.vert.co; l[s.uv].uv = (c.y * .45 + .13, (c.x if abs(f.normal.z) > .5 else c.z) * .53 + .4)
        b.free(); return s
    def xong(s, ten, tam=(0, 0, 0)):
        s.bm.transform(Matrix.Translation(-V(tam))); m = bpy.data.meshes.new(ten); s.bm.to_mesh(m); s.bm.free(); [m.materials.append(vl(n)) for n in s.vl]
        for c in list(m.color_attributes): m.color_attributes.remove(c)
        m.color_attributes.new('Mau', 'FLOAT_COLOR', 'CORNER').data.foreach_set('color', [1.0] * (len(m.loops) * 4)); m.set_sharp_from_angle(angle=math.radians(40)); cu = bpy.data.objects.get(ten)
        if cu: cu.name = ten + '_goc'
        o = bpy.data.objects.new(ten, m); o.location = tam; sc.collection.objects.link(o); return o
def tam(ten): b = [bpy.data.objects[ten].matrix_world @ V(p) for p in bpy.data.objects[ten].bound_box]; return (sum(p.x for p in b) / 8, sum(p.y for p in b) / 8, 0)

# ── La bàn ──
KHE = [tam(f'LaBan_Khe{i}') for i in range(3)]; RANG = [tam(f'LaBan_Rang{i}') for i in range(3)]
laban = [Bo().them('LaBan').them('HoaGio.001').xong('LaBan'), Bo().them('HaiVan').xong('LaBan_Vanh'), Bo().them('LaBan_Kim').xong('LaBan_Kim'), Bo().them('LaBan_Trien').xong('LaBan_Trien')] + [Bo().them(f'LaBan_Rang{i}').xong(f'LaBan_Rang{i}', RANG[i]) for i in range(3)]
print('[la-ban] khe', [[round(c, 4) for c in k[:2]] for k in KHE])

# ── Bàn ──
truoc, sau = Bo(), Bo()
for n in ('Ban_Khung', 'Ban_Vien', 'NapTrai', 'NapPhai'): truoc.them(n, -1); sau.them(n, 1)
for b, y in ((truoc, (-.114, -.098)), (sau, (-.086, -.070))): b.hop(-.856, .856, *y, .505, .728, 'TK_Ebony', 0)      # vách trong, nhìn thấy khi hai nửa bàn tách ra
giua = Bo()
for s in (-1, 1):
    for a, b, z0, z1, m, v in ((.892, 1.059, .734, .780, 'TK_Walnut', .003), (1.013, 1.017, .7795, .782, 'LT_Dong', 0), (.884, .892, .690, .7815, 'TK_Brass', 0), (.935, 1.025, .670, .708, 'TK_Ebony', .003), (.954, 1.044, .706, .723, 'TK_Honey', .003), (.964, 1.054, .724, .736, 'TK_Brass', .002), (.856, .966, .501, .670, 'TK_Walnut', .004)):
        giua.hop(min(s * a, s * b), max(s * a, s * b), -.5, .5, z0, z1, m, v)
giua.hop(-.87, .87, -.5, .5, .497, .512, 'TK_Ebony', 0)
ban = [truoc.xong('NuaTruoc'), sau.xong('NuaSau'), giua.xong('LongBan')]

# ── Khe và mảnh đồng gắn sẵn trên la bàn, bản nhẹ cho cảnh phòng ──
CO = .185                                                                     # cỡ khe đồng trên la bàn: khớp SanKhau.LaBan (GameBuilder.LapLaBan)
def gan_san(ten, nguon, z, giu):
    os_ = []
    for i in range(3):
        truoc_ = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=os.path.join(MODEL, f'{nguon}{i}.fbx')); moi = [o for o in bpy.data.objects if o not in truoc_ and o.type == 'MESH']
        for o in moi:
            m = o.data.copy(); m.transform(Matrix.Translation((KHE[i][0], KHE[i][1], z)) @ Matrix.Scale(CO, 4) @ o.matrix_world); q = bpy.data.objects.new(ten, m); sc.collection.objects.link(q); os_.append(q)
        for o in [o for o in bpy.data.objects if o not in truoc_ and o not in os_]: bpy.data.objects.remove(o)
    bpy.ops.object.select_all(action='DESELECT'); [o.select_set(True) for o in os_]; bpy.context.view_layer.objects.active = os_[0]; bpy.ops.object.join(); o = bpy.context.view_layer.objects.active; o.name = ten
    d = o.modifiers.new('d', 'DECIMATE'); d.ratio = giu; bpy.ops.object.modifier_apply(modifier='d')
    b = bmesh.new(); b.from_mesh(o.data); ten_ = [ten_goc(x.name) for x in o.data.materials]; rieng = list(dict.fromkeys(ten_))          # gộp các ô vật liệu trùng tên sau khi nối ba khối
    for f in b.faces: f.material_index = rieng.index(ten_[f.material_index])
    o.data.materials.clear(); [o.data.materials.append(bpy.data.materials.get(n) or bpy.data.materials.new(n)) for n in rieng]; b.to_mesh(o.data); b.free()
    return o
bpy.context.window.scene = sc; bpy.context.view_layer.update()
khe = gan_san('LaBanKhe', 'KheDong', .0752, .22); manh = gan_san('LaBanManh', 'ManhDong', .0795, .22)

def xuat(ten, os_):
    bpy.ops.object.select_all(action='DESELECT'); [o.select_set(True) for o in os_]
    bpy.ops.export_scene.fbx(filepath=os.path.join(MODEL, ten + '.fbx'), use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', colors_type='LINEAR', bake_anim=False, add_leaf_bones=False)
    print('[la-ban]', ten, {o.name: (sum(len(p.vertices) - 2 for p in o.data.polygons), [x.name for x in o.data.materials]) for o in os_})
if '--anh' not in sys.argv:
    xuat('LaBanKy', laban); xuat('BanSaBan', ban); xuat('LaBanKhe', [khe]); xuat('LaBanManh', [manh])
