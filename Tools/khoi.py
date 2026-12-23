# Hàm dùng chung cho các công cụ dựng hình bằng Blender (dung-cay.py, dung-sa-ban.py): ghi PNG, gom lưới, xuất FBX.
# Toạ độ ở đây theo Blender (z lên). Màu đỉnh ghi nguyên số, shader Unity tự đổi.
import struct, zlib
import bpy, numpy as np

hx = lambda h: np.array([int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)])
def nhoe(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def ghi_png(f, a):
    a = np.clip(np.round(a * 255), 0, 255).astype(np.uint8); h, w, k = a.shape
    d = zlib.compress(np.c_[np.zeros((h, 1), np.uint8), a.reshape(h, -1)].tobytes(), 9); o = lambda t, b: struct.pack('>I', len(b)) + t + b + struct.pack('>I', zlib.crc32(t + b))
    open(f, 'wb').write(b'\x89PNG\r\n\x1a\n' + o(b'IHDR', struct.pack('>IIBBBBB', w, h, 8, {3: 2, 4: 6}[k], 0, 0, 0)) + o(b'IDAT', d) + o(b'IEND', b''))

class Khoi:
    """Gom nhiều mảnh (đỉnh, mặt, pháp tuyến, màu, uv) theo từng ô vật liệu thành một lưới"""
    def __init__(s): s.m = []
    def them(s, slot, V, F, N, C, U=None):
        V = np.asarray(V, float); C = np.asarray(C, float)
        if C.ndim == 1: C = np.tile(C, (len(V), 1))
        s.m.append((slot, V, np.asarray(F, int), np.asarray(N, float), C[:, :3], np.zeros((len(V), 2)) if U is None else np.asarray(U, float)))
    def gop(s, k, M=None, R=None, dich=(0, 0, 0), ti=1, slot=None, mau=None):
        for sl, V, F, N, C, U in k.m:
            R = np.eye(3) if R is None else R; s.m.append(((slot or {}).get(sl, sl), V @ R.T * ti + np.array(dich), F, N @ R.T, mau(sl, C) if mau else C, U))
    def luoi(s, ten):
        vl = sorted({m[0] for m in s.m}); V, F, N, C, U, I, n = [], [], [], [], [], [], 0
        for sl, v, f, nn, c, u in s.m: V.append(v); F.append(f + n); N.append(nn); C.append(c); U.append(u); I.append(np.full(len(f), vl.index(sl))); n += len(v)
        V, F, N, C, U, I = map(np.concatenate, (V, F, N, C, U, I)); N /= np.linalg.norm(N, axis=1, keepdims=True) + 1e-9
        g = bpy.data.meshes.new(ten); g.from_pydata(V.tolist(), [], F.tolist())
        for x in vl: g.materials.append(bpy.data.materials.get(x) or bpy.data.materials.new(x))
        L = F.ravel(); g.polygons.foreach_set('material_index', I.astype(np.int32)); g.polygons.foreach_set('use_smooth', np.ones(len(F), bool))
        g.color_attributes.new('Mau', 'FLOAT_COLOR', 'CORNER').data.foreach_set('color', np.c_[C[L], np.ones(len(L))].astype(np.float32).ravel())
        g.uv_layers.new(name='UV').data.foreach_set('uv', U[L].astype(np.float32).ravel()); g.update(); g.normals_split_custom_set(N[L].tolist())
        o = bpy.data.objects.new(ten, g); bpy.context.collection.objects.link(o); return o, len(F)
def xuat(ra, vat):
    bpy.ops.wm.read_factory_settings(use_empty=True); dem = {t: k.luoi(t)[1] for t, k in vat.items()}
    bpy.ops.export_scene.fbx(filepath=ra, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', colors_type='LINEAR', bake_anim=False, add_leaf_bones=False)
    print('[xuat]', ra, dem)
