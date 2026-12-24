# Khối mịn cho nhân vật và máy móc: tả hình bằng hàm khoảng cách (SDF) rồi trải lưới, nên mặt cong liền và chỗ nối bo tròn.
# Dùng chung cho các script trong Tools (dung-phan-bien.py). Cần numpy có sẵn trong Blender.
import math
import bpy, numpy as np
from mathutils import Vector as V

def hx(h): return np.array([int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)])
def A(*x): return np.array(x, float)
def dai(p): return np.sqrt((p * p).sum(-1))
def bau(p, c, r): q = (p - A(*c)) / A(*r); k = dai(q); return k * (k - 1) / np.maximum(dai(q / A(*r)), 1e-6)     # bầu dục
def ong(p, a, b, ra, rb=None):     # ống hai đầu tròn, bán kính đổi dần
    a, b = A(*a), A(*b); rb = ra if rb is None else rb; d = b - a; t = np.clip(((p - a) @ d) / max(d @ d, 1e-9), 0, 1); return dai(p - a - t[..., None] * d) - (ra + (rb - ra) * t)
def day(p, ds, k=0):               # chuỗi ống: [(điểm, bán kính)]
    r = None
    for (a, ra), (b, rb) in zip(ds, ds[1:]): d = ong(p, a, b, ra, rb); r = d if r is None else gop(r, d, k)
    return r
def hop(p, c, r, bo=.005): q = np.abs(p - A(*c)) - A(*r) + bo; return dai(np.maximum(q, 0)) + np.minimum(q.max(-1), 0) - bo
def gop(a, b, k=.01):              # hợp mềm
    if k <= 0: return np.minimum(a, b)
    h = np.maximum(k - np.abs(a - b), 0) / k; return np.minimum(a, b) - h * h * k * .25
def bot(a, b, k=.01): return -gop(-a, b, k)      # khoét b khỏi a
def giao(a, b, k=0): return -gop(-a, -b, k)
def doi(p): q = p.copy(); q[..., 0] = np.abs(q[..., 0]); return q      # soi gương trái phải
def vong(p, zs, dx=0):             # thân ống đứng có tiết diện bầu dục đổi theo z: [(z, rx, ry, cy)]
    z = p[..., 2]; h = [q[0] for q in zs]; rx, ry, cy = (np.interp(z, h, [q[i] for q in zs]) for i in (1, 2, 3)); x, y = p[..., 0] - dx, p[..., 1] - cy
    k = np.sqrt((x / rx) ** 2 + (y / ry) ** 2); g = np.sqrt((x / rx ** 2) ** 2 + (y / ry ** 2) ** 2); d = k * (k - 1) / np.maximum(g, 1e-6); d = np.where(k < .05, -np.minimum(rx, ry), d); return np.maximum(d, np.maximum(h[0] - z, z - h[-1]))
def da_giac(p, ds, ax=(0, 2)):     # khoảng cách tới đa giác trong một mặt phẳng
    x, y = p[..., ax[0]], p[..., ax[1]]; d = np.full(x.shape, 1e9); s = np.ones(x.shape); n = len(ds)
    for i in range(n):
        (ax_, ay), (bx, by) = ds[i], ds[i - 1]; ex, ey = bx - ax_, by - ay; wx, wy = x - ax_, y - ay; t = np.clip((wx * ex + wy * ey) / (ex * ex + ey * ey + 1e-12), 0, 1); d = np.minimum(d, (wx - ex * t) ** 2 + (wy - ey * t) ** 2)
        c1, c2, c3 = y >= ay, y < by, ex * wy > ey * wx; s = np.where((c1 & c2 & c3) | (~c1 & ~c2 & ~c3), -s, s)
    return s * np.sqrt(d)

def luoi(f, lo, hi, o):
    """Trải lưới mặt f = 0 trong hộp lo..hi, cỡ ô o. Trả về đỉnh và mặt bốn cạnh."""
    lo, hi = A(*lo), A(*hi); n = np.ceil((hi - lo) / o).astype(int) + 1; g = [lo[i] + o * np.arange(n[i]) for i in range(3)]; P = np.stack(np.meshgrid(*g, indexing='ij'), -1); F = f(P).astype(float); F[F == 0] = 1e-9
    n1 = n - 1; tong = np.zeros((*n1, 3)); dem = np.zeros(n1); G = np.stack(np.meshgrid(*[np.arange(i) for i in n1], indexing='ij'), -1).astype(float)
    goc = [(i, j, k) for i in (0, 1) for j in (0, 1) for k in (0, 1)]; lay = lambda c: F[c[0]:n1[0] + c[0], c[1]:n1[1] + c[1], c[2]:n1[2] + c[2]]
    for c in goc:
        for ax in range(3):
            if c[ax]: continue
            d = list(c); d[ax] = 1; a, b = lay(c), lay(d); m = (a < 0) != (b < 0); t = np.where(m, a / np.where(m, a - b, 1), 0); q = np.array(c, float)[None, None, None] * np.ones((*n1, 3)); q[..., ax] += t; tong += q * m[..., None]; dem += m
    co = dem > 0; ma = np.full(n1, -1); ma[co] = np.arange(co.sum()); v = lo + o * (G[co] + tong[co] / dem[co][:, None]); mat = []
    for ax in range(3):
        u, w = (ax + 1) % 3, (ax + 2) % 3; s0 = [slice(1, n1[i]) if i != ax else slice(0, n1[i]) for i in range(3)]; s1 = list(s0); s1[ax] = slice(1, n1[ax] + 1); a, b = F[tuple(s0)], F[tuple(s1)]
        def o_(du, dw): s = list(s0); s[u] = slice(1 - du, n1[u] - du); s[w] = slice(1 - dw, n1[w] - dw); return ma[tuple(s)]
        q = np.stack([o_(0, 0), o_(1, 0), o_(1, 1), o_(0, 1)], -1); m1 = (a < 0) & (b > 0); m2 = (a > 0) & (b < 0); mat += [q[m1], q[m2][:, ::-1]]
    return v, np.concatenate(mat)

class Nguoi:
    """Gom các mảnh thành một lưới có màu đỉnh, UV và xương"""
    def __init__(s, slot='T_NetSon'): s.v, s.f, s.c, s.w, s.n, s.slot, s.mi = [], [], [], [], 0, [slot], []
    def them(s, f, lo, hi, o, mau, xuong, tam=None, ao=.03, toi=.25, slot=None):
        """mau: '#hex' hoặc hàm(đỉnh, pháp tuyến) -> màu; xuong: tên hoặc hàm(đỉnh) -> {tên: trọng số}; tam: số tam giác giữ lại; ao: tầm tối ở kẽ"""
        v, q = luoi(f, lo, hi, o); me = bpy.data.meshes.new('t'); me.from_pydata(v.tolist(), [], q.tolist()); ob = bpy.data.objects.new('t', me); bpy.context.collection.objects.link(ob)
        if tam and tam < 2 * len(q): m = ob.modifiers.new('d', 'DECIMATE'); m.ratio = tam / (2 * len(q)); dg = bpy.context.evaluated_depsgraph_get(); me = bpy.data.meshes.new_from_object(ob.evaluated_get(dg))
        v = np.array([x.co[:] for x in me.vertices]); fs = [list(p.vertices) for p in me.polygons]
        # Kéo đỉnh về đúng mặt cho mịn, rồi lấy pháp tuyến từ hàm
        e = 1e-4; D = lambda p: np.stack([f(p + A(*[e if i == j else 0 for j in range(3)])) - f(p - A(*[e if i == j else 0 for j in range(3)])) for i in range(3)], -1) / (2 * e); n = D(v); n /= np.maximum(dai(n), 1e-6)[:, None]; v = v - n * np.clip(f(v), -o * .5, o * .5)[:, None]
        c = np.tile(hx(mau), (len(v), 1)) if isinstance(mau, str) else mau(v, n); k = np.clip(f(v + n * ao) / ao, 0, 1); z = (v[:, 2] - v[:, 2].min()) / max(1e-6, np.ptp(v[:, 2])); c = c * (.62 + .38 * k)[:, None] * (1 - toi * (1 - z))[:, None]
        w = {xuong: np.ones(len(v))} if isinstance(xuong, str) else xuong(v); s.v.append(v); s.f += [[i + s.n for i in p] for p in fs]; s.c.append(np.clip(c, 0, 1)); s.w.append((s.n, w)); s.n += len(v)
        if slot and slot not in s.slot: s.slot.append(slot)
        s.mi += [s.slot.index(slot) if slot else 0] * len(fs); bpy.data.objects.remove(ob); return len(fs)
    def xong(s, ten, khung=None):
        v = np.concatenate(s.v); c = np.concatenate(s.c); me = bpy.data.meshes.new(ten); me.from_pydata(v.tolist(), [], s.f)
        for x in s.slot: me.materials.append(bpy.data.materials.new(x))
        me.polygons.foreach_set('material_index', s.mi); me.polygons.foreach_set('use_smooth', [True] * len(me.polygons)); li = np.empty(len(me.loops), int); me.loops.foreach_get('vertex_index', li)
        a = me.color_attributes.new('Mau', 'FLOAT_COLOR', 'CORNER'); a.data.foreach_set('color', np.hstack([c[li], np.ones((len(li), 1))]).ravel()); me.color_attributes.active_color_index = 0; u = me.uv_layers.new(name='UV'); u.data.foreach_set('uv', np.stack([(v[li, 0] + v[li, 1] * .7) / .8, v[li, 2] / .8], -1).ravel())
        o = bpy.data.objects.new(ten, me); bpy.context.collection.objects.link(o)
        for g, w in s.w:
            for k, x in w.items():
                vg = o.vertex_groups.get(k) or o.vertex_groups.new(name=k); b = np.round(x * 20) / 20
                for m in np.unique(b):
                    if m > 0: vg.add((np.where(b == m)[0] + g).tolist(), float(m), 'REPLACE')
        if khung: o.parent = khung; o.modifiers.new('Rig', 'ARMATURE').object = khung
        return o
