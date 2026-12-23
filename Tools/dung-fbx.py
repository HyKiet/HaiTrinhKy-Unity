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

# Cây trong cảnh cận: bỏ khối của bản web, chỉ giữ chỗ đứng để Unity trồng prefab cây (Tools/dung-cay.py)
CAY = {(.45, .32, .2): ('CayBangVuong', 108, 6.3), (.49, .42, .35): ('CayPhongBa', 60, 5.2)}; TAN = {(.31, .47, .36): 120, (.48, .6, .49): 120}
def nhat_cay(slots):
    s = slots['VC']; p, c = so(s['p'], 3).reshape(-1, 3, 3), np.round(so(s['c'], 3).reshape(-1, 3, 3)[:, 0], 2); cay = []; tan = [p[(np.abs(c - m) < .006).all(1)].reshape(-1, n * 3, 3) for m, n in TAN.items()]
    for (m, (ten, n, cao)), t in zip(CAY.items(), tan):
        for g, u in zip(p[(np.abs(c - m) < .006).all(1)].reshape(-1, n * 3, 3), t): y = g[:, 1].min(); d = g[g[:, 1] < y + .15].mean(0); cay.append(dict(m=ten, x=round(float(d[0]), 3), y=round(float(y), 3), z=round(float(d[2]), 3), s=round(float((u[:, 1].max() - y) / cao), 3)))
    giu = np.ones(len(p), bool)
    for m in [*CAY, *TAN]: giu &= ~(np.abs(c - m) < .006).all(1)
    for k, w in (('p', 3), ('n', 3), ('c', 3), ('u', 2)): s[k] = base64.b64encode(so(s[k], w).reshape(-1, 3, w)[giu].astype(np.float32).tobytes())
    f = os.path.join(os.path.dirname(ra), '../../../Data/Web', os.path.basename(ra).replace('.fbx', '.cay.json')); open(f, 'w', encoding='utf-8', newline='\n').write(json.dumps({'cay': cay}).replace('{"m"', '\n{"m"') + '\n'); print(f'[cay] {len(cay)}')

dem = 0
for p in json.load(open(vao)):
    if p['ten'] == 'DatDao': continue   # đất, đảo của sa bàn: Tools/dung-sa-ban.py
    if p['ten'] == 'Cay': nhat_cay(p['slots'])
    for ten, o in ((p['ten'], [x for x in p['slots'].items() if x[0] != 'MUC']),):   # bỏ viền mực của bản web
        if not o: continue
        ob = bpy.data.objects.new(ten, luoi(ten, [(k.replace(':', '_'), s) for k, s in o])); bpy.context.collection.objects.link(ob)
        x, y, z = p['pos']; qx, qy, qz, qw = p['quat']; ob.location = (x, -z, y); ob.rotation_mode = 'QUATERNION'; ob.rotation_quaternion = Quaternion((qw, qx, -qz, qy)); dem += 1
os.makedirs(os.path.dirname(goc), exist_ok=True); bpy.context.preferences.filepaths.save_version = 0
bpy.ops.wm.save_as_mainfile(filepath=goc, compress=True)
bpy.ops.export_scene.fbx(filepath=ra, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', colors_type='LINEAR', bake_anim=False, add_leaf_bones=False)
print(f'[fbx] {os.path.basename(ra)}: {dem} vật, {os.path.getsize(ra) // 1024} KB')
