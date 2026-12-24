# Đổi cây, bụi, hoa, đá của gói Stylized Nature MegaKit (Quaternius, CC0) sang quy ước vật liệu của game.
#   Tải gói Standard (miễn phí) ở https://quaternius.com/packs/stylizednaturemegakit.html rồi giải nén.
#   blender -b --factory-startup -P Tools/nhap-cay-co.py -- <thư mục gói>
# Sinh ra Art/Models/ThienNhien/*.fbx (Tan = cây tán rộng, Tron = cây tán tròn, Bui, DaReu) và CoHoa.fbx (cỏ, hoa, dương xỉ để rải hàng nghìn khóm),
#   Art/Textures/T_{LaTan,LaTron,VoCay,DaReu,CoHoa}.png. Màu lá nằm ở vật liệu trong Unity, màu đỉnh của lá là số liệu như Tools/dung-cay.py.
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, numpy as np
from khoi import Khoi, ghi_png, nhoe, xuat
ART = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../Assets/HaiTrinhKy/Art/'); GOI = sys.argv[sys.argv.index('--') + 1]; os.makedirs(ART + 'Models/ThienNhien', exist_ok=True)

def anh(ten, co):
    i = bpy.data.images.load(os.path.join(GOI, 'Textures', ten + '.png')); w, h = i.size
    if w != h or w % co: i.scale(co, co); w = h = co
    p = np.empty(w * h * 4, np.float32); i.pixels.foreach_get(p); p = p.reshape(h, w, 4); k = w // co
    return p.reshape(co, k, co, k, 4).mean((1, 3)) if k > 1 else p
def mem(a, k):
    for ax in (0, 1): a = np.mean([np.roll(a, d, ax) for d in range(-k, k + 1)], 0)
    return a
def la(ten, ra):
    """Ảnh lá trắng trơn: thêm khối sáng tối cho từng phiến"""
    p = anh(ten, 512); a = p[..., 3]; b = mem(mem(a, 5), 5); s = np.clip(.72 + 1.5 * (np.roll(b, 6, 0) - np.roll(b, -6, 0)) * -1 + .25 * (b - .6), .3, 1); ghi_png(ART + f'Textures/{ra}.png', np.dstack([s, s, s, a])[::-1])
la('Leaves_TwistedTree', 'T_LaTan'); la('Leaves_NormalTree', 'T_LaTron')
v = anh('Bark_TwistedTree', 512)[..., :3]; g = v.mean(2, keepdims=True); g = np.clip((g - g.min()) / (np.percentile(g, 99) - g.min()), 0, 1); ghi_png(ART + 'Textures/T_VoCay.png', (np.array([.36, .25, .2]) * (1 - g) + np.array([.83, .68, .52]) * g)[::-1])
d = anh('Rocks_Diffuse', 1024)[..., :3]; x = np.clip((d[..., 1] - d[..., 2]) * 5, 0, 1)[..., None]; g = np.clip(d.mean(2, keepdims=True) * 1.75, 0, 1); ghi_png(ART + 'Textures/T_DaReu.png', np.clip((np.array([.5, .49, .5]) * (1 - g) + np.array([.97, .93, .85]) * g) * (1 - x) + (np.array([.36, .48, .16]) * (1 - g) + np.array([.78, .9, .36]) * g) * x, 0, 1)[::-1])
f = anh('Flowers', 1024); f = np.where(f[..., 3:] > .02, f, 0); ghi_png(ART + 'Textures/T_CoHoa.png', np.concatenate([anh('Leaves', 1024), f], 1)[::-1])

def doc(ten):
    """[(vật liệu, đỉnh, pháp tuyến, uv, màu)] theo góc tam giác"""
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=os.path.join(GOI, 'glTF', ten + '.gltf')); ra = []
    for o in bpy.data.objects:
        if o.type != 'MESH': continue
        m = o.data; m.calc_loop_triangles(); n = len(m.loop_triangles); L = np.empty(n * 3, int); m.loop_triangles.foreach_get('loops', L); mi = np.empty(n, int); m.loop_triangles.foreach_get('material_index', mi); vi = np.empty(len(m.loops), int); m.loops.foreach_get('vertex_index', vi)
        co = np.empty(len(m.vertices) * 3); m.vertices.foreach_get('co', co); M = np.array(o.matrix_world); co = co.reshape(-1, 3) @ M[:3, :3].T + M[:3, 3]; no = np.empty(len(m.loops) * 3, np.float32); m.corner_normals.foreach_get('vector', no); no = no.reshape(-1, 3) @ np.linalg.inv(M[:3, :3])
        uv = np.empty(len(m.loops) * 2, np.float32); m.uv_layers[0].data.foreach_get('uv', uv); uv = uv.reshape(-1, 2); c = np.ones((len(m.loops), 4))
        if m.color_attributes: q = np.empty(len(m.loops) * 4, np.float32); m.color_attributes[0].data.foreach_get('color', q); c = q.reshape(-1, 4)
        for k in range(len(m.materials)):
            t = L.reshape(-1, 3)[mi == k]
            if len(t): l = t.ravel(); ra.append((m.materials[k].name.split('.')[0], co[vi[l]], no[l], uv[l], c[l, :3]))
    return ra
def on(p, c, hat): q = np.floor(p / c); return np.abs(np.sin(q @ np.array([12.99, 78.23, 37.7]) + hat) * 43758.5) % 1
def cay(ten, ti=(1, 1, 1), la='LA_TAN', hoa=False):
    k = Khoi(); ds = doc(ten); ti = np.array(ti, float); Z = np.concatenate([d[1][:, 2] * ti[2] for d in ds if d[0].startswith('Leaves')] or [np.array([0, 1.])]); z0, z1 = Z.min(), Z.max(); tam = None
    for vl, P, N, U, C in ds:
        P = P * ti; N = N / ti; N /= np.linalg.norm(N, axis=1, keepdims=True) + 1e-9; F = np.arange(len(P)).reshape(-1, 3)
        if vl.startswith('Leaves'):
            r = np.clip(.5 * nhoe(-.7, .9, N[:, 2]) + .5 * nhoe(z0, z1, P[:, 2]) ** 1.2, 0, 1) * (.75 + .25 * C.mean(1)); k.them(la, P, F, N, np.c_[r, .8 * on(P + 50, 2.6, 1.), np.clip((P[:, 2] - z0 * .5) / z1, .15, 1)], U)
        elif vl == 'Flowers': k.them('LA_HOA', P, F, N, np.c_[np.full(len(P), .95), np.full(len(P), 1.), np.full(len(P), .6)], np.c_[U[:, 0] * .5 + .5, U[:, 1]])
        else: k.them('T_VoCay' if vl.startswith('Bark') else 'T_DaReu', P, F, N, .55 + .45 * C if vl.startswith('Bark') else np.ones((len(P), 3)), U * (1, 1))
    return k
def khom(ten):
    """Khóm nhỏ rải bằng GPU: một vật liệu, ảnh lá bên trái, hoa bên phải; R = độ cao để gió lay và tối gốc"""
    k = Khoi(); ds = doc(ten); z1 = max(d[1][:, 2].max() for d in ds)
    for vl, P, N, U, C in ds: h = vl == 'Flowers'; k.them('CO_HOA', P, np.arange(len(P)).reshape(-1, 3), N * .4 + (0, 0, .9), np.c_[np.clip(P[:, 2] / z1, 0, 1), np.full(len(P), 1. * h), C.mean(1)], np.c_[U[:, 0] * .5 + (.5 if h else 0), U[:, 1]])
    return k
def co(n, hat, cao, rong, dot, toe=.32):
    """Khóm cỏ của mình: lá cong, bản rộng dần ở giữa, pháp tuyến hướng lên cho mặt cỏ mịn như ảnh vẽ"""
    r = np.random.default_rng(hat); k = Khoi(); V, F, C, m = [], [], [], 0
    for i in range(n):
        a = i * 2.4 + r.uniform(-.4, .4); xa = .15 * np.sqrt(r.random()); g = np.array([np.cos(a) * xa, np.sin(a) * xa, -.05]); b = a + r.uniform(-.7, .7); h = np.array([np.cos(b), np.sin(b), 0]); ng = np.array([-np.sin(b), np.cos(b), 0]); H = cao * r.uniform(.62, 1.1); T = toe * r.uniform(.5, 1.5); w = rong * r.uniform(.8, 1.2)
        for j in range(dot + 1):
            t = j / dot; c = g + h * (T * H * t ** 1.9) + np.array([0, 0, H * (t - .16 * t ** 2.4)]); q = w * (1 - t ** 1.8) * (.72 + .5 * t); s = r.random()
            if j == dot: V.append(c); C.append((1, i / n, s)); 
            else: V += [c - ng * q, c + ng * q]; C += [(t, i / n, s)] * 2
        for j in range(dot - 1): p = m + j * 2; F += [(p, p + 1, p + 3), (p, p + 3, p + 2)]
        p = m + (dot - 1) * 2; F.append((p, p + 1, p + 2)); m = len(V)
    k.them('CO_DAY', V, F, np.tile([0, 0, 1.], (len(V), 1)), C); return k
TN = ART + 'Models/ThienNhien/'
for i, n in enumerate(('TwistedTree_1', 'TwistedTree_3', 'TwistedTree_5')): k = cay(n, (.66, .66, .47)); xuat(TN + f'CayTan{i + 1}.fbx', {f'CayTan{i + 1}': k})
for i, n in enumerate(('CommonTree_1', 'CommonTree_3', 'CommonTree_5')): k = cay(n, (1, 1, .82), 'LA_TRON'); xuat(TN + f'CayTron{i + 1}.fbx', {f'CayTron{i + 1}': k})
k = cay('Bush_Common', (1, 1, .9)); xuat(TN + 'BuiRam.fbx', {'BuiRam': k}); k = cay('Bush_Common_Flowers', (1, 1, .9), 'LA_TRON'); xuat(TN + 'BuiHoa.fbx', {'BuiHoa': k})
for i in (1, 2, 3): k = cay(f'Rock_Medium_{i}'); xuat(TN + f'DaReu{i}.fbx', {f'DaReu{i}': k})
xuat(TN + 'CoHoa.fbx', {**{t: k for t, k in (('Co0', co(9, 1, .8, .028, 4)), ('Co1', co(5, 2, .82, .05, 2)), ('Co2', co(3, 3, .8, .1, 1)))}, **{t: khom(n) for t, n in (('HoaCanh', 'Flower_3_Group'), ('HoaChuong', 'Flower_4_Group'), ('HoaDat', 'Clover_2'), ('LaTron', 'Clover_1'), ('DuongXi', 'Fern_1'), ('LaNhon', 'Plant_1'))}})
