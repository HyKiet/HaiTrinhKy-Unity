# Dựng vật từ Temp/canh/<cảnh>.json rồi xuất FBX (và .blend cho artist). Gọi bởi xuat-canh-3d.mjs.
import base64, json, os, sys
import bpy, numpy as np
from mathutils import Quaternion

vao, ra, goc = sys.argv[sys.argv.index('--') + 1:]
bpy.ops.wm.read_factory_settings(use_empty=True)
so = lambda s, n: np.frombuffer(base64.b64decode(s), np.float32).reshape(-1, n)
doi = lambda a: np.stack([a[:, 0], -a[:, 2], a[:, 1]], 1)  # three.js (y lên) -> Blender (z lên)
vl = {}
def vat_lieu(ten):
    if ten not in vl: vl[ten] = bpy.data.materials.new(ten)
    return vl[ten]

def luoi(ten, cac_o):
    P, N, C, U, M, mats = [], [], [], [], [], []
    for ten_o, s in cac_o:
        p, n, c, u = doi(so(s['p'], 3)), doi(so(s['n'], 3)), so(s['c'], 3), so(s['u'], 2)
        P.append(p); N.append(n); C.append(c); U.append(u); M.append(np.full(len(p) // 3, len(mats))); mats.append(vat_lieu(ten_o))
    P, N, C, U, M = map(np.concatenate, (P, N, C, U, M))
    v, idx = np.unique(np.round(P, 5), axis=0, return_inverse=True); t = idx.reshape(-1, 3)
    ok = (t[:, 0] != t[:, 1]) & (t[:, 1] != t[:, 2]) & (t[:, 0] != t[:, 2])
    t, M, goc3 = t[ok], M[ok], np.repeat(ok, 3)
    m = bpy.data.meshes.new(ten); m.from_pydata(v.tolist(), [], t.tolist())
    for x in mats: m.materials.append(x)
    m.polygons.foreach_set('material_index', M.astype(np.int32)); m.polygons.foreach_set('use_smooth', np.ones(len(t), bool))
    # số sRGB để nguyên trong FBX (shader Unity tự đổi)
    a = m.color_attributes.new('Mau', 'FLOAT_COLOR', 'CORNER'); a.data.foreach_set('color', np.c_[C[goc3], np.ones(goc3.sum())].astype(np.float32).ravel())
    m.uv_layers.new(name='UV').data.foreach_set('uv', U[goc3].astype(np.float32).ravel())
    m.update(); m.normals_split_custom_set(N[goc3].tolist()); return m

dem = 0
for p in json.load(open(vao)):
    for ten, o in ((p['ten'], [x for x in p['slots'].items() if x[0] != 'MUC']), (p['ten'] + '__muc', [x for x in p['slots'].items() if x[0] == 'MUC'])):
        if not o: continue
        ob = bpy.data.objects.new(ten, luoi(ten, [(k.replace(':', '_'), s) for k, s in o])); bpy.context.collection.objects.link(ob)
        x, y, z = p['pos']; qx, qy, qz, qw = p['quat']; ob.location = (x, -z, y); ob.rotation_mode = 'QUATERNION'; ob.rotation_quaternion = Quaternion((qw, qx, -qz, qy)); dem += 1
os.makedirs(os.path.dirname(goc), exist_ok=True); bpy.context.preferences.filepaths.save_version = 0
bpy.ops.wm.save_as_mainfile(filepath=goc, compress=True)
bpy.ops.export_scene.fbx(filepath=ra, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', colors_type='LINEAR', bake_anim=False, add_leaf_bones=False)
print(f'[fbx] {os.path.basename(ra)}: {dem} vật, {os.path.getsize(ra) // 1024} KB')
