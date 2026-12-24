# Vẽ mây cumulus kiểu tô tay cho bầu trời chương 2 (shader HTK/Troi) → Art/Textures/T_MayTroi.png, nối liền theo chiều ngang.
# Chạy: blender -b --factory-startup -P Tools/dung-troi.py     (chỉ cần numpy)
# R, G = độ sáng và độ đặc của lớp mây lớn sát chân trời; B, A = lớp mây nhỏ trôi trên cao. Màu nằm ở vật liệu M_Troi2 nên một ảnh dùng cho cả nắng, bão, bình minh.
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np
from khoi import ghi_png, nhoe
W, H = 4096, 1024; r = np.random.default_rng(12)
L = np.array([-.55, .62, .56]); L /= np.linalg.norm(L)

def dam_may(x, y, rong, cao, day=.0):
    """Các quả cầu của một đám mây: thân dồn ở đáy, múi con mọc quanh mép trên. Trả về mảng (x, y, z, bán kính)"""
    qua = []; n = max(5, int(rong / 46)); thap = [(r.uniform(-.55, .55), r.uniform(.13, .3), k) for k in (1, .8, .62, .5)]
    def bao(u): return cao * max(.1, max(k * np.exp(-((u - d) / w) ** 2) for d, w, k in thap)) * (1 - abs(u) ** 5)
    for i in range(n * 6):
        u = r.uniform(-1, 1) * r.uniform(.6, 1); h = bao(u); R = r.uniform(.1, .3) * h + .02 * cao + 3; qua.append((x + u * rong * .5, y + r.uniform(0, 1) ** .8 * max(0, h - R * .8), r.uniform(-.4, .4) * R, R))
    for cap, (con, tl) in enumerate(((7, .46), (6, .42), (4, .4))):
        cha = [q for q in qua if q[3] > 7][-1100:]; moi = []
        for a, b, c, R in cha:
            for _ in range(con):
                g = r.uniform(-.35, np.pi + .35); t = r.uniform(-.2, .75); k = R * tl * r.uniform(.6, 1.25)
                if k > 3.2: moi.append((a + np.cos(g) * R * .86 * np.cos(t), b + np.sin(g) * R * .86 * np.cos(t), c + R * .86 * np.sin(t) + .1 * R, k))
        qua += moi if len(moi) < 5200 else [moi[i] for i in r.choice(len(moi), 5200, replace=False)]
    return np.array(qua)
def ve(ds, W=W, H=H):
    z = np.full((H, W), -1e9, np.float32); s = np.zeros((H, W), np.float32)
    for q, y0, cao in ds:
        for a, b, c, R in q:
            i0, i1, j0, j1 = int(a - R), int(a + R) + 2, max(0, int(b - R)), min(H, int(b + R) + 2)
            if j1 <= j0: continue
            X = np.arange(i0, i1); xi = X % W; Y = np.arange(j0, j1)[:, None]; dx, dy = (X - a) / R, (Y - b) / R; t = 1 - dx * dx - dy * dy; tr = t > 0
            nz = np.sqrt(np.where(tr, t, 0)); zz = np.where(tr, c + nz * R, -1e9); cu = z[j0:j1][:, xi]; hon = zz > cu
            sang = (dx * L[0] + dy * L[1] + nz * L[2]) * .5 + .5; sang = .52 * sang + .48 * np.clip((Y - y0) / cao, 0, 1) ** .8 - .1 * (1 - nz) ** 3
            z[j0:j1][:, xi] = np.where(hon, zz, cu); s[j0:j1][:, xi] = np.where(hon, sang, s[j0:j1][:, xi])
    return s, (z > -1e8).astype(np.float32)
def on(cx, cy, hat):
    """Nhiễu mượt nối liền theo x"""
    q = np.random.default_rng(hat); g = q.standard_normal((cy + 2, cx)); X = np.arange(W) / W * cx; Y = np.arange(H) / H * cy; i, j = X.astype(int), Y.astype(int); f, h = X - i, (Y - j)[:, None]; f = f * f * (3 - 2 * f); h = h * h * (3 - 2 * h)
    a, b, c, d = g[j][:, i % cx], g[j][:, (i + 1) % cx], g[j + 1][:, i % cx], g[j + 1][:, (i + 1) % cx]; return (a * (1 - f) + b * f) * (1 - h) + (c * (1 - f) + d * f) * h
def mem(a, k):
    for ax in (0, 1):
        c = np.cumsum(np.pad(a, [(k + 1, k) if i == ax else (0, 0) for i in (0, 1)], mode='wrap' if ax else 'edge'), axis=ax, dtype=np.float64); n = a.shape[ax]
        a = ((np.take(c, range(2 * k + 1, 2 * k + 1 + n), ax) - np.take(c, range(0, n), ax)) / (2 * k + 1)).astype(np.float32)
    return a
def hoan(s, a, day):
    """Méo mép như nét cọ, làm mềm, cho chân mây tan vào chân trời"""
    dx = on(180, 46, 1) * 5 + on(420, 110, 2) * 2.4; dy = on(180, 46, 3) * 4 + on(420, 110, 4) * 2; j, i = np.mgrid[0:H, 0:W]; J, I = np.clip(j + dy, 0, H - 1).astype(int), (i + dx).astype(int) % W
    s, a = s[J, I], a[J, I]; day_s = mem(np.where(a > 0, s, 0), 14) / np.maximum(mem(a, 14), .02); s = np.where(a > .5, s, day_s); s = .5 * mem(s, 1) + .3 * mem(s, 4) + .2 * mem(s, 11)
    # Bóng khối lớn: phía nắng càng nhiều mây chắn thì càng tối
    che = sum(np.roll(np.roll(mem(a, k), k, 1), -k, 0) for k in (16, 40, 80)) / 3; s = s * 1.28 - .5 * che + .1 + .035 * on(60, 16, 5)
    toi = on(300, 80, 6) * .5 + on(700, 180, 7) * .35; a = nhoe(.2, .85, mem(a, 1) - .5 * np.clip(toi, 0, 1) * (1 - mem(a, 7))); return np.clip(s, 0, 1), a
def lop(ds): s, a = ve(ds); return s, a
# lớp 1: dãy mây đồ sộ, cụm cao cụm thấp, chừa khoảng trời hở
A = []; x = 0
for rong, cao in ((980, 560), (640, 210), (1150, 760), (460, 150), (860, 440), (600, 200)): x += rong * .42; A.append((dam_may(x, -50, rong * 1.12, cao), -50, cao)); x += rong * .42 + 22
print('bề ngang', x); 
# lớp 2: mây nhỏ rời
B = []
for x, y, rong, cao in ((300, 420, 420, 150), (980, 640, 300, 90), (1500, 300, 520, 190), (2150, 560, 360, 110), (2700, 380, 300, 100), (3200, 690, 420, 120), (3700, 330, 460, 170)): B.append((dam_may(x, y, rong, cao), y, cao))
s1, a1 = hoan(*lop(A), 0); s2, a2 = hoan(*lop(B), 0); Y = np.arange(H)[:, None]
a1 = a1 * nhoe(-20, 90, Y)
for q, y0, cao in B: pass
ghi_png(os.path.join(os.path.dirname(os.path.abspath(__file__)), '../Assets/HaiTrinhKy/Art/Textures/T_MayTroi.png'), np.stack([s1, a1, s2, a2], 2)[::-1])
if '--xem' in sys.argv:
    v = np.linspace(0, 1, H)[:, None, None]; c = np.array([.42, .72, .95]) * (1 - v) + np.array([.1, .36, .78]) * v
    for s, a in ((s2, a2), (s1, a1)): m = np.array([.62, .74, .9]) * (1 - s[..., None]) + np.array([1, .99, .95]) * s[..., None]; c = c * (1 - a[..., None]) + m * a[..., None]
    ghi_png(sys.argv[-1], np.clip(c[::-1][::2, ::2], 0, 1))
