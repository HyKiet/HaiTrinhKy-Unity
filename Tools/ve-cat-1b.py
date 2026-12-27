# Vẽ mặt đất đảo Hoàng Sa năm 1836: Art/Textures/T_Cat.png, cồn cát san hô trắng ngà, vài mảng cỏ thấp thưa, lối đi là cát nện sẫm hơn.
#   uv run --with numpy --with pillow --with scipy python Tools/ve-cat-1b.py
# Chạy xong thì chạy Tools/dung-dong-co.py (mặt nạ cỏ đọc từ ảnh này), rồi dựng lại cảnh 1B và menu "Prefab đảo của hải trình".
# Tọa độ Blender: x sang phải, y lên trên, ảnh phủ 160 x 128 m quanh tâm đảo. Độ cao lấy từ Data/Ch1B/dong-co-1b.bytes.
import os, struct
import numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter, map_coordinates
HTK = os.path.dirname(os.path.abspath(__file__)) + '/../Assets/HaiTrinhKy/'; W, H = 2048, 1536
hx = lambda s: np.array([int(s[i:i + 2], 16) for i in (1, 3, 5)]) / 255
nhoe = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(np.clip((x - a) / (b - a), 0, 1))
tr = lambda a, b, k: a * (1 - k[..., None]) + b * k[..., None]
SAN = [((-6.1, 6.9), (7.9, 13.4)), ((16, -10), (7.8, 7.8))]    # sân miếu, trại
LOI = [((.8, -.8), (9.6, -6.4)), ((23, -8), (48, -.8)), ((-3.2, -5.6), (5.3, -30.5)), ((12.8, -16.8), (5.6, -30.5))]

def nhieu(co, hat, bac=4):
    """Nhiễu mềm 0..1, co = cỡ mảng (m)"""
    r = np.random.default_rng(hat); ra = np.zeros((H, W)); m = 1.
    for b in range(bac):
        s = co / 2 ** b * W / 160; a = r.random((int(H / s) + 4, int(W / s) + 4)); j, i = np.mgrid[0:H, 0:W]; ra += m * map_coordinates(a, [j / s + 1, i / s + 1], order=3, mode='nearest'); m *= .5
    return np.clip((ra / (2 - m * 2) - .5) * 1.5 + .5, 0, 1)

def ve():
    X, Y = np.meshgrid((np.arange(W) + .5) / W * 160 - 80, 64 - (np.arange(H) + .5) / H * 128); b = open(HTK + 'Data/Ch1B/dong-co-1b.bytes', 'rb').read(); cot, hang, x0, y0, buoc = struct.unpack('<iifff', b[:20])
    Z = np.frombuffer(b, '<i2', cot * hang, 20).reshape(hang, cot) / 100; Z = map_coordinates(Z, [(Y - y0) / buoc, (X - x0) / buoc], order=1, mode='nearest'); n1, n2, n3 = nhieu(9, 1), nhieu(2.2, 2), nhieu(7.5, 8, 3)
    soi = np.random.default_rng(4).normal(0, 1, (H, W)); soi = gaussian_filter(soi, (.6, 4)); soi /= soi.std()
    kho = tr(np.broadcast_to(hx('#f7ecd2'), (H, W, 3)), hx('#ecdcb9'), nhoe(.45, .8, n1)); c = tr(np.broadcast_to(hx('#d0ba9b'), (H, W, 3)), kho, nhoe(.22, .62, Z + (n2 - .5) * .3))
    # Vệt rong và vụn san hô sóng đánh lên, chỉ thấy lờ mờ
    c = tr(c, hx('#d8c5a3'), np.exp(-((Z - .78 - (n1 - .5) * .35) / .05) ** 2) * nhoe(.35, .6, n2) * .55)
    d = np.full((H, W), 1e9)
    for (a, e), (f, g) in LOI: L = (f - a) ** 2 + (g - e) ** 2; t = np.clip(((X - a) * (f - a) + (Y - e) * (g - e)) / L, 0, 1); d = np.minimum(d, np.hypot(X - a - t * (f - a), Y - e - t * (g - e)) - 1.5)
    for (a, e), (f, g) in SAN: d = np.minimum(d, (np.hypot((X - a) / f, (Y - e) / g) - 1) * min(f, g))
    d += (n2 - .5) * .9; mon = nhoe(.35, -.35, d) * nhoe(.3, .7, Z); c = tr(c, tr(np.broadcast_to(hx('#dcc496'), (H, W, 3)), hx('#cfb384'), n2), mon * .85)
    # Cỏ: vài mảng nhỏ ở chỗ cao, không chạm lối đi; thêm viền cỏ lưa thưa dọc lối để người chơi vẫn nhận ra đường
    co = nhoe(.665, .685, n3 * .8 + n2 * .2 + .10 * np.exp(-((d - 1.4) / .8) ** 2)) * (d > .55) * nhoe(1.0, 1.15, Z + (n2 - .5) * .2); la = tr(np.broadcast_to(hx('#a5ba62'), (H, W, 3)), hx('#cdb863'), nhoe(.35, .7, n1)); c = tr(c, la, co)
    print('cỏ', round(float((co > .5).sum() * 160 * 128 / W / H)), 'm2 trên', round(float((Z > .4).sum() * 160 * 128 / W / H)), 'm2 đất'); Image.fromarray((np.clip(c * (1 + .012 * soi)[..., None], 0, 1) * 255).round().astype('uint8')).save(HTK + 'Art/Textures/T_Cat.png')
ve()
