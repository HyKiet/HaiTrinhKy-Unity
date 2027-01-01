# Xuất đồ của artist cho Phòng Lưu trữ (ArtSource/*_01/*.blend) sang FBX, ảnh và bảng vật liệu của Unity. Chỉ đọc file .blend, không ghi vào.
# Chạy: blender -b --factory-startup -P Tools/xuat-phong.py [-- DenPin TuKinh ...]   (ghi tên thì chỉ xuất mấy món đó)   rồi trong Unity: Hải Trình Ký > Dựng lại cảnh > Cả game
import json, os, sys
import bpy, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); import vet_khac
from mathutils import Matrix

GOC = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')); NGUON = os.path.join(GOC, 'ArtSource'); ART = os.path.join(GOC, 'Assets', 'HaiTrinhKy', 'Art')
# FBX trong Unity: (file .blend, các bộ sưu tập). Tên theo danh sách hạng mục của artist.
DS = {
    'TuKinh': ('TuKinh_01/TuKinh', ['TuKinh_Asset']), 'CocGo1836': ('CocGo_01/CocGo_1836', ['HS_CocGo_GiaDo']), 'Bien48860': ('Tram48860_01/Bien48860', ['Tram48860_Model']), 'BanDo1838': ('BanDo1838_01/ToanDo1838_TrucV2', ['Map1838_Model']),
    'BanNghienCuu': ('BanLuuTru_01/BanVaDaoCu', ['LT_BanLuuTru']), 'SoHaiTrinh': ('BanLuuTru_01/BanVaDaoCu', ['LT_SoDa']), 'TaiLieu': ('BanLuuTru_01/BanVaDaoCu', ['LT_TaiLieu']),
    'CuonGiay': ('BanLuuTru_01/BanVaDaoCu', ['LT_CuonGiay']), 'LoMuc': ('BanLuuTru_01/BanVaDaoCu', ['LT_LoMuc']), 'But': ('BanLuuTru_01/BanVaDaoCu', ['LT_But']),
}
CHI = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
def lam(ten): return not CHI or ten in CHI
BANG = os.path.join(GOC, 'Assets', 'HaiTrinhKy', 'Data', 'vat-lieu-phong.json'); vl, anh = json.load(open(BANG, encoding='utf-8')) if CHI else {}, {}
def ten_goc(s): return s.rsplit('.', 1)[0] if s[-4:-3] == '.' and s[-3:].isdigit() else s
def srgb(c): return [round(min(1, 12.92 * x if x <= .0031308 else 1.055 * max(x, 0) ** (1 / 2.4) - .055), 4) for x in c]
def luu_anh(im, ten, doi=None, canh=2048):
    if ten in anh: return
    w, h = im.size; a = np.empty(w * h * 4, np.float32); im.pixels.foreach_get(a); a = a.reshape(h, w, 4); k = max(1, round(max(w, h) / canh))
    if k > 1: a = a[:h // k * k, :w // k * k].reshape(h // k, k, w // k, k, 4).mean((1, 3))
    if doi: a = doi(a)
    a[..., 3] = 1; h, w = a.shape[:2]; o = bpy.data.images.new(ten, w, h); o.pixels.foreach_set(np.clip(a, 0, 1).astype(np.float32).ravel()); o.file_format = 'PNG'; o.filepath_raw = os.path.join(ART, 'Textures', ten + '.png'); o.save(); anh[ten] = 1
def bo_han(a): return np.concatenate([vet_khac.bo_chu(a[::-1, :, :3].astype(float))[::-1], a[..., 3:]], 2)   # bài gỗ trong tủ: bỏ chữ Hán, chỉ để vết đục (bản thẩm định sử, mục 6)
def vat_lieu(m):
    n = ten_goc(m.name)
    if n in vl: return n
    nut = m.node_tree.nodes; p = next(x for x in nut if x.type == 'BSDF_PRINCIPLED'); mau = list(p.inputs['Base Color'].default_value)[:3]; t = None; b = p.inputs['Base Color']; ramp = next((x for x in nut if x.type == 'VALTORGB'), None)
    if b.is_linked:
        im = None; hang = [b.links[0].from_node]; nhan = [1, 1, 1]
        while hang:
            x = hang.pop()
            if x.type == 'TEX_IMAGE': im = x.image
            for i in x.inputs:
                if i.is_linked: hang += [l.from_node for l in i.links]
                elif x.type in ('MIX_RGB', 'MIX') and i.type == 'RGBA' and i.enabled: nhan = [u * v for u, v in zip(nhan, list(i.default_value)[:3])] if getattr(x, 'blend_type', '') == 'MULTIPLY' else nhan
        if im:
            t = 'T_' + ten_goc(im.name.rsplit('.jpg', 1)[0]).replace('HTK_', '').replace('Map_of_Vietnam_1834-1838', 'BanDo1838'); mau = nhan
            if ramp and 'BanDo' in t:   # bản đồ quét: nét mực trên giấy ngả vàng
                g = [round(e.position, 3) for e in ramp.color_ramp.elements]; c = np.array([srgb(list(e.color)[:3]) for e in ramp.color_ramp.elements]); luu_anh(im, t, lambda a: np.concatenate([np.stack([np.interp(a[..., :3].mean(2), g, c[:, i]) for i in range(3)], 2), a[..., 3:]], 2)); mau = [1, 1, 1]
            else: luu_anh(im, t, bo_han if t == 'T_HS_BaseColor' else None)
        elif ramp: mau = np.mean([list(e.color)[:3] for e in ramp.color_ramp.elements], 0).tolist()
    print('   ', n, 'x' if t else ' ', [round(c, 2) for c in mau], t or '')
    vl[n] = {'mau': srgb([max(0, c) for c in mau]), 'kim': round(p.inputs['Metallic'].default_value, 2), 'nham': round(p.inputs['Roughness'].default_value, 2), 'anh': t, 'trong': any(x.type == 'BSDF_TRANSPARENT' for x in nut)}
    return n
def gom(ten, chon, M=Matrix()):
    """Áp modifier, gộp các lưới được chọn thành một vật rồi xuất"""
    dg = bpy.context.evaluated_depsgraph_get(); luoi = []
    for i in dg.object_instances:
        o = i.object
        if o.type in ('MESH', 'CURVE') and chon(o): m = bpy.data.meshes.new_from_object(o, preserve_all_data_layers=True, depsgraph=dg); luoi.append((m, i.matrix_world.copy()))
    sc = bpy.data.scenes.new('xuat'); bpy.context.window.scene = sc; os_ = []
    for m, w in luoi:
        if not len(m.polygons): continue
        m.transform(M @ w)
        for i, x in enumerate(m.materials): n = vat_lieu(x); m.materials[i] = bpy.data.materials.get('X_' + n) or bpy.data.materials.new('X_' + n)
        u = next((x.name for x in m.uv_layers if x.active_render), None)
        for x in [x.name for x in m.uv_layers if x.name != u]: m.uv_layers.remove(m.uv_layers[x])
        if u: m.uv_layers[0].name = 'UV'
        else: m.uv_layers.new(name='UV')
        for x in list(m.color_attributes): m.color_attributes.remove(x)
        m.color_attributes.new('Mau', 'FLOAT_COLOR', 'CORNER').data.foreach_set('color', np.ones(len(m.loops) * 4, np.float32)); o = bpy.data.objects.new(ten, m); sc.collection.objects.link(o); os_.append(o)
    for o in os_: o.select_set(True)
    bpy.context.view_layer.objects.active = os_[0]; bpy.ops.object.join(); o = bpy.context.view_layer.objects.active; o.name = ten; tg = sum(len(p.vertices) - 2 for p in o.data.polygons)
    bpy.ops.export_scene.fbx(filepath=os.path.join(ART, 'Models', ten + '.fbx'), use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', colors_type='LINEAR', bake_anim=False, add_leaf_bones=False)
    b = np.array([v.co for v in o.data.vertices]); print('[xuat]', ten, tg, 'tg', b.min(0).round(2).tolist(), b.max(0).round(2).tolist())

def muoi_coc(c):
    """Bộ của artist có ba cọc trên giá; chuyện kể là mười cọc. Dùng lại đúng những tấm cọc và chân đế đó, xếp hai hàng năm cọc, hàng sau đứng cao hơn nên đếm được cả mười."""
    import bmesh, random
    from mathutils import Vector
    rd = random.Random(1836); dg = bpy.context.evaluated_depsgraph_get(); lay = lambda n: bpy.data.meshes.new_from_object(bpy.data.objects[n].evaluated_get(dg)); coc = [lay('HS_BaiGo_0' + str(i)) for i in (1, 2, 3)]; gia = lay('HS_GiaDo')
    def loc(m, giu):   # giữ lại những khối rời thỏa điều kiện
        b = bmesh.new(); b.from_mesh(m); con = set(b.verts); bo = []
        while con:
            v = con.pop(); nhom = [v]; hang = [v]
            while hang:
                for e in hang.pop().link_edges:
                    for w in e.verts:
                        if w in con: con.discard(w); nhom.append(w); hang.append(w)
            lo = [min(v.co[k] for v in nhom) for k in range(3)]; hi = [max(v.co[k] for v in nhom) for k in range(3)]
            if not giu(lo, hi): bo += nhom
        bmesh.ops.delete(b, geom=bo, context='VERTS'); r = m.copy(); b.to_mesh(r); b.free(); return r
    be = loc(gia, lambda lo, hi: hi[2] < .065); de = loc(gia, lambda lo, hi: lo[2] > .06 and hi[2] < .15 and max(abs(lo[0]), hi[0]) < .085)
    for o in list(c.objects): c.objects.unlink(o)
    def dat(m, ten, M): o = bpy.data.objects.new(ten, m); o.matrix_world = M; c.objects.link(o)
    dat(be, 'Be', Matrix.Diagonal((1.44, 1.42, 1, 1))); CAO = .17   # bệ rộng ra cho đủ năm cọc, hàng sau thêm một bậc
    b = bmesh.new(); bmesh.ops.create_cube(b, size=1, matrix=Matrix.Translation((0, .098, .064 + CAO / 2)) @ Matrix.Diagonal((1.0, .15, CAO, 1))); bac = bpy.data.meshes.new('Bac'); b.to_mesh(bac); b.free(); [bac.materials.append(m) for m in gia.materials]
    for f in bac.polygons: f.material_index = 2 if f.normal.z > .9 else 0
    dat(bac, 'Bac', Matrix())
    for h in range(2):
        for i in range(5):
            n = h * 5 + i; x = (i - 2) * .2 + (.05 if h else -.05); y = .098 if h else -.085; z = .01 + CAO - .01 if h else 0; k = .80 + rd.uniform(-.03, .03)
            dat(de, f'De{n}', Matrix.Translation((x, y - .033 * .8, z + .064 * .2)) @ Matrix.Diagonal((.8, .8, .8, 1)))
            m = coc[(n * 2 + h) % 3]; day = min(v.co.z for v in m.vertices)
            dat(m, f'Coc{n}', Matrix.Translation((x, y, z + .074)) @ Matrix.Rotation(rd.uniform(-.035, .035), 4, 'Y') @ Matrix.Rotation(rd.uniform(-.09, .09), 4, 'Z') @ Matrix.Diagonal((.86, .86, k, 1)) @ Matrix.Translation((0, 0, -day)))
    bpy.context.view_layer.update()

for ten, (f, bst) in DS.items():
    if not lam(ten): continue
    bpy.ops.wm.open_mainfile(filepath=os.path.join(NGUON, f + '.blend')); c = [bpy.data.collections[x] for x in bst]
    if ten == 'CocGo1836': muoi_coc(c[0])
    vat = {o.name for x in c for o in x.all_objects}
    # chỉ lấy vật gốc, không lấy bản nhân qua empty; đặt collection vào một cảnh sạch
    s = bpy.data.scenes.new('nguon'); [s.collection.children.link(x) for x in c]; bpy.context.window.scene = s; bpy.context.view_layer.update(); gom(ten, lambda o: o.name in vat)
# La bàn và bàn tách được do Tools/dung-la-ban.py xuất; ở đây chỉ ghi vật liệu của la bàn vào bảng
if lam('LaBanKy'): bpy.ops.wm.open_mainfile(filepath=os.path.join(NGUON, 'BanLuuTru_01/BanVaDaoCu.blend')); [vat_lieu(k.material) for o in bpy.data.collections['LT_LaBanDong'].all_objects for k in o.material_slots if k.material]
# Đèn pin rời để nhân vật cầm trong tay: thân chạy dọc trục nhìn (+Z của Unity), nút bật ngửa lên trên, gốc ở giữa thân
if lam('DenPin'):
    bpy.ops.wm.open_mainfile(filepath=os.path.join(NGUON, 'DenPin_01/DenPin.blend')); vat = {o.name for o in bpy.data.collections['DenPin_Model'].all_objects}; s = bpy.data.scenes.new('nguon'); s.collection.children.link(bpy.data.collections['DenPin_Model']); bpy.context.window.scene = s; bpy.context.view_layer.update(); gom('DenPin', lambda o: o.name in vat, Matrix.Rotation(np.pi / 2, 4, 'X'))
# Tay phải cầm đèn pin: đặt theo máy quay của artist, sang Unity gắn thẳng vào máy quay (nhìn về +Z)
if lam('TayCamDen'):
    bpy.ops.wm.open_mainfile(filepath=os.path.join(NGUON, 'TayPhai_01/TayPhai_FPS.blend')); vat = {o.name for x in ('DenPin_Model', 'HTK_RightHand') for o in bpy.data.collections[x].all_objects}; bpy.context.view_layer.update()
    cam = bpy.context.scene.camera; M = Matrix(((-1, 0, 0, 0), (0, 0, 1, 0), (0, 1, 0, 0), (0, 0, 0, 1))) @ cam.matrix_world.normalized().inverted(); den = [(M @ o.matrix_world).translation for o in bpy.context.scene.objects if o.type == 'LIGHT' and 'Core' in o.name]
    print('[may quay]', cam.name, 'goc doc', round(np.degrees(cam.data.angle_y), 1), cam.data.type, 'den (Unity):', [(round(-d.x, 3), round(d.z, 3), round(-d.y, 3)) for d in den]); gom('TayCamDen', lambda o: o.name in vat, M)
json.dump(vl, open(BANG, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
