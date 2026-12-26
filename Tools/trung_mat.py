# Tìm hai mặt nằm chồng khít nhau (cùng mặt phẳng, cùng hướng, cùng nhìn thấy được): chỗ đó trong game sẽ nhấp nháy khi máy quay di chuyển.
# Dùng: from trung_mat import tim; tim(danh_sach_object) -> [(diện tích, tên vật, tên vật, điểm, hướng)]
import math
from mathutils import Vector as V
from mathutils.bvhtree import BVHTree

def _cat(p, q):
    """Giao hai đa giác lồi trong mặt phẳng, q quay ngược chiều kim đồng hồ"""
    for i in range(len(q)):
        (ax, ay), (bx, by) = q[i], q[(i + 1) % len(q)]; r = []; d = lambda c: (bx - ax) * (c[1] - ay) - (by - ay) * (c[0] - ax)
        for j in range(len(p)):
            a, b = p[j], p[(j + 1) % len(p)]; u, v = d(a), d(b)
            if u >= 0: r.append(a)
            if (u >= 0) != (v >= 0): t = u / (u - v); r.append((a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t))
        p = r
        if len(p) < 3: return []
    return p
def _dt(p): return .5 * sum(p[i][0] * p[(i + 1) % len(p)][1] - p[(i + 1) % len(p)][0] * p[i][1] for i in range(len(p)))

def tim(obs, sat=.0012, nho=.0008, thay=.25):
    """sat: hai mặt cách nhau dưới chừng này (m) là trùng; nho: bỏ qua chỗ chồng nhỏ hơn (m²); thay: phải có hướng nhìn thoáng ít nhất chừng này (m). Mặt nằm trong lòng khối khác, hoặc hai mặt cùng màu, thì bỏ qua"""
    vs, fs, ds, mau = [], [], [], []
    for o in obs:
        g = len(vs); M = o.matrix_world; vs += [M @ v.co for v in o.data.vertices]
        m = o.data.color_attributes.active_color; dv = lambda k: m.data[k].color[:3] if m else (1, 1, 1)
        for f in o.data.polygons: fs.append([g + i for i in f.vertices]); ds.append(o.name); mau.append((f.material_index, V(sum(dv(k)[c] for k in f.loop_indices) / f.loop_total for c in range(3))))
    cay = BVHTree.FromPolygons(vs, fs); nhom = {}; tin = []
    for i, f in enumerate(fs):
        p = [vs[k] for k in f]; n = V((0, 0, 0))
        for a, b in zip(p, p[1:] + p[:1]): n += a.cross(b)
        if n.length < 2e-4: tin.append(None); continue
        n.normalize(); c = sum(p, V()) / len(p); d = n.dot(c); tin.append((n, d, p)); k = tuple(round(x * 40) for x in n)
        for e in (0, 1): nhom.setdefault((*k, math.floor(d / .01) + e), []).append(i)
    xet = set(); ra = []
    def trong(p):
        """Điểm nằm trong lòng một khối kín: đi theo tia, số lần chui ra nhiều hơn số lần chui vào"""
        dem = 0
        for h in ((.31, .17, .93), (.87, -.41, .28), (-.52, .79, .33)):
            q, h, k = p.copy(), V(h).normalized(), 0
            for _ in range(60):
                c, n, i, d = cay.ray_cast(q, h, 80)
                if c is None: break
                k += 1 if n.dot(h) > 0 else -1; q = c + h * .0015
            dem += k > 0
        return dem >= 2
    for ds_ in nhom.values():
        if len(ds_) < 2: continue
        n = tin[ds_[0]][0]; X = n.orthogonal().normalized(); Y = n.cross(X); P = []
        for i in ds_: q = [(v.dot(X), v.dot(Y)) for v in tin[i][2]]; P.append((min(a for a, _ in q), max(a for a, _ in q), min(b for _, b in q), max(b for _, b in q), i, q))
        P.sort(key=lambda t: t[0])
        for a in range(len(P)):
            for b in range(a + 1, len(P)):
                if P[b][0] >= P[a][1] - .002: break
                if P[b][2] >= P[a][3] - .002 or P[a][2] >= P[b][3] - .002: continue
                i, j = P[a][4], P[b][4]
                if (min(i, j), max(i, j)) in xet or abs(tin[i][1] - tin[j][1]) > sat or tin[i][0].dot(tin[j][0]) < .9995: continue
                xet.add((min(i, j), max(i, j))); g = _cat(P[a][5], P[b][5]); s = abs(_dt(g)) if len(g) > 2 else 0
                if s < nho or mau[i][0] == mau[j][0] and (mau[i][1] - mau[j][1]).length < .06: continue     # cùng màu thì có trùng cũng không thấy nháy
                u, w = sum(t[0] for t in g) / len(g), sum(t[1] for t in g) / len(g); c = X * u + Y * w + n * max(tin[i][1], tin[j][1]); ho = False
                for x, y in ((0, 0), (.6, 0), (-.6, 0), (0, .6), (0, -.6), (1.4, .5), (-1.4, -.5), (.5, 1.4), (-.5, -1.4)):
                    h = (n + X * x + Y * y).normalized(); r = cay.ray_cast(c + n * .006, h, thay)
                    if r[0] is None: ho = True; break
                if ho and not trong(c + n * .006): ra.append((s, ds[i], ds[j], tuple(round(t, 2) for t in c), tuple(round(t, 1) for t in n)))
    return sorted(ra, reverse=True)
