# Cỏ dày rải bằng GPU (Scripts/SanKhau/DongCo.cs), dùng chung cho đảo 1B và đảo chương 2. Sinh ra:
#   Art/Models/ThienNhien/CoDay.fbx: khóm cỏ ba mức Co0 (gần), Co1 (vừa), Co2 (xa). Ba mức chung một bộ cánh nên đổi mức không thấy nhảy
#   Data/Ch1B/dong-co-1b.bytes: độ cao và mặt nạ của đảo 1B, cùng khuôn với Data/dao-tram.bytes (chương 2 do dung-dao-tram.py sinh)
#   "<Blender>/blender.exe" -b --factory-startup -P Tools/dung-dong-co.py
# Mặt nạ 1B: R = cỏ (theo vạt xanh vẽ trên T_Cat), G = lối đi, B = vạt hoa, A = bóng cây. Đổi chỗ cỏ thì vẽ lại T_Cat rồi chạy lại.
import importlib, json, os, struct, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np
from khoi import Khoi, nhoe, xuat
GOC = os.path.dirname(os.path.abspath(__file__)); HTK = GOC + '/../Assets/HaiTrinhKy/'
CANH = 9    # số cánh của khóm gần; Co1 giữ 5 cánh đầu, Co2 giữ 3 cánh đầu (HTKCoDay.shader dựa vào hai số này)

def khom(n, dot, cao=.8, rong=.034, toe=.27):
    """n cánh đầu của khóm chuẩn, mỗi cánh dot đốt; màu đỉnh R = cao thấp, G = thứ tự cánh / CANH, B = sáng tối"""
    k = Khoi(); V, F, C = [], [], []
    for i in range(n):
        r = np.random.default_rng(100 + i); a = i * 2.4 + r.uniform(-.4, .4); xa = .15 * np.sqrt(r.random()) * (.5 + .5 * i / CANH); b = a + r.uniform(-.7, .7); H = cao * r.uniform(.66, 1.1); T = toe * r.uniform(.5, 1.5); w = rong * r.uniform(.85, 1.2); s = r.random()
        g = np.array([np.cos(a) * xa, np.sin(a) * xa, -.05]); h = np.array([np.cos(b), np.sin(b), 0]); ng = np.array([-np.sin(b), np.cos(b), 0]); m = len(V)
        for j in range(dot + 1):
            t = j / dot; c = g + h * (T * H * t ** 1.9) + np.array([0, 0, H * (t - .16 * t ** 2.4)]); q = w * (1 - t ** 1.8) * (.72 + .5 * t)
            if j == dot: V.append(c); C.append((1, i / CANH, s))
            else: V += [c - ng * q, c + ng * q]; C += [(t, i / CANH, s)] * 2
        for j in range(dot - 1): p = m + j * 2; F += [(p, p + 1, p + 3), (p, p + 3, p + 2)]
        p = m + (dot - 1) * 2; F.append((p, p + 1, p + 2))
    k.them('CO_DAY', V, F, np.tile([0, 0, 1.], (len(V), 1)), C); return k

def vat_xanh(X, Y):
    """Độ phủ cỏ 0..1 đọc từ T_Cat (cỏ vàng có kênh lam thấp như cỏ xanh, khác cát khô và cát ướt), chừa sân miếu như HTKStylized"""
    import bpy
    t = bpy.data.images.load(os.path.abspath(HTK + 'Art/Textures/T_Cat.png')); t.colorspace_settings.name = 'Non-Color'; w, h = t.size; p = np.empty(w * h * 4, np.float32); t.pixels.foreach_get(p); p = p.reshape(h, w, 4)
    ok = ((p[..., 2] < .467) & (p[..., 1] > .63)).astype(float); n = max(2, round(w / 160 * .55))
    for truc in (0, 1): s = np.cumsum(np.insert(np.pad(ok, [(n, n) if a == truc else (0, 0) for a in (0, 1)], mode='edge'), 0, 0, truc), truc); d = 2 * n + 1; ok = (np.take(s, range(d, s.shape[truc]), truc) - np.take(s, range(s.shape[truc] - d), truc)) / d
    u = np.clip(((X / 160 + .5) * w).astype(int), 0, w - 1); v = np.clip(((Y / 128 + .5) * h).astype(int), 0, h - 1); return ok[v, u] * nhoe(2.0, 2.7, np.sqrt((X * .68) ** 2 + (Y + 3.18) ** 2))

def ban_do_1b():
    cd = importlib.import_module('dung-co-da'); cao = cd.mat_dat('DiaHinh.fbx', 'DiaHinh'); buoc = .5; x0, y0, cot, hang = -62., -46., 249, 185
    X, Y = np.meshgrid(x0 + np.arange(cot) * buoc, y0 + np.arange(hang) * buoc); Z = np.array([[cao(x, y) for x in X[0]] for y in Y[:, 0]]); co = vat_xanh(X, Y); r = np.random.default_rng(12)
    M = np.zeros((hang, cot, 4)); M[..., 0] = co * nhoe(.35, .8, Z); M[..., 1] = (1 - co) * .2    # đất cát không phải lối mòn: để dưới ngưỡng chừa của DongCo
    # Vạt hoa đỏ: quanh các chỗ hoa cũ (toạ độ Blender, cùng danh sách dung-co-da.py dùng)
    for x, y, _, w, d, _ in json.load(open(GOC + '/cho-co-cay.json'))['1B']['hoa'][::3]: M[..., 2] = np.maximum(M[..., 2], .85 * (1 - nhoe(.5, 2.1, np.hypot(X - x, Y - y) * r.uniform(.8, 1.4))))
    M[..., 2] *= M[..., 0]
    for v in json.load(open(HTK + 'Data/Ch1B/ch1b_vitri.json', encoding='utf-8'))['items']:
        if v['m'].startswith('Cay'): M[..., 3] = np.maximum(M[..., 3], .7 * (1 - nhoe(1.4, 3.6, np.hypot(X + v['p'][0], Y + v['p'][2]))))
        # Cỏ không mọc xuyên đồ vật
        elif v['m'] in ('Mieu', 'BiaDa', 'BinhPhong', 'LeuTiepTe', 'LeuChiDu', 'ChumNuoc', 'DongGo', 'BepDa', 'ThungGo'): M[..., 0] *= nhoe(.9, 1.6, np.hypot(X + v['p'][0], Y + v['p'][2]) / (2.6 if v['m'].startswith(('Mieu', 'Leu')) else 1.))
    open(HTK + 'Data/Ch1B/dong-co-1b.bytes', 'wb').write(struct.pack('<iifff', cot, hang, x0, y0, buoc) + np.round(Z * 100).astype('<i2').tobytes() + np.round(np.clip(M, 0, 1) * 255).astype(np.uint8).tobytes()); print('[co 1B]', cot, 'x', hang, 'vùng cỏ', int((M[..., 0] > .3).sum() * buoc * buoc), 'm2')

if __name__ == '__main__':
    ban_do_1b(); xuat(HTK + 'Art/Models/ThienNhien/CoDay.fbx', {'Co0': khom(9, 4), 'Co1': khom(5, 2), 'Co2': khom(3, 1)})
