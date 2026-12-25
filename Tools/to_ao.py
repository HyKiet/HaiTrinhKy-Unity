# Tô bóng khuất và rêu vào màu đỉnh (tính một lần lúc dựng, lúc chơi không tốn gì). Dùng chung cho các script dựng công trình: dung-mieu.py.
import math, random
import bpy, numpy as np
from mathutils import Vector as V, noise
from mathutils.bvhtree import BVHTree

def tia(n, hat=3):
    r = random.Random(hat); ds = []
    for i in range(n): z = (i + .5) / n; a = i * 2.399963 + r.random() * .3; q = math.sqrt(1 - z * z); ds.append(V((q * math.cos(a), q * math.sin(a), z)))
    return ds
def to(objs, tam=1.1, so=20, dam=.62, lanh=(.86, .93, 1.12), reu=None, dat=0, khac=()):
    """objs: các vật cần tô; khac: vật chỉ để che bóng. tam: tầm dò (m); dam: đậm tối đa; reu(p, n) -> (độ phủ, màu) hoặc None; dat: cao độ mặt đất"""
    vs, fs = [], []
    for o in list(objs) + list(khac):
        g = len(vs); vs += [o.matrix_world @ v.co for v in o.data.vertices]; fs += [[g + i for i in p.vertices] for p in o.data.polygons]
    g = len(vs); vs += [V((x * 40, y * 40, dat)) for x, y in ((-1, -1), (1, -1), (1, 1), (-1, 1))]; fs.append([g, g + 1, g + 2, g + 3]); cay = BVHTree.FromPolygons(vs, fs); ds = tia(so)
    for o in objs:
        me = o.data; a = me.color_attributes['Mau']; n = len(me.loops); c = np.empty(n * 4, np.float32); a.data.foreach_get('color', c); c = c.reshape(-1, 4); nho = {}; M = o.matrix_world; R = M.to_3x3().normalized(); cn = me.corner_normals; sang = {i for i, m in enumerate(me.materials) if m.name.startswith('SANG')}
        for p in me.polygons:
            if p.material_index in sang: continue
            for li in p.loop_indices:
                q = M @ me.vertices[me.loops[li].vertex_index].co; k = (R @ cn[li].vector).normalized(); key = (round(q.x, 3), round(q.y, 3), round(q.z, 3), round(k.x, 1), round(k.y, 1), round(k.z, 1))
                if key not in nho:
                    t = V((0, 0, 1)) if abs(k.z) < .9 else V((1, 0, 0)); X = k.cross(t).normalized(); Y = k.cross(X); g0 = q + k * .012; che = 0
                    for d in ds:
                        h = cay.ray_cast(g0, X * d.x + Y * d.y + k * d.z, tam)
                        if h[0] is not None: che += 1 - .7 * h[3] / tam
                    nho[key] = che / so, (reu(q, k) if reu else None)
                che, r = nho[key]; s = 1 - dam * min(1, che * 1.15); m = c[li, :3]
                if r and r[0] > 0: m = m * (1 - r[0]) + np.array(r[1]) * r[0]
                c[li, :3] = np.clip(m * (s + (1 - s) * (np.array(lanh) - .62) * .55), 0, 1)
        a.data.foreach_set('color', c.ravel())
def nhieu(p, k=1., g=0): return noise.noise(V((p[0] * k + g, p[1] * k, p[2] * k))) * .5 + .5
