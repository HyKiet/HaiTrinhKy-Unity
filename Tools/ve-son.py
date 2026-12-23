# Vẽ texture kiểu cọ sơn cho bản tạm (artist thay bằng ảnh cùng tên trong Art/Textures).
# Chạy: blender -b --factory-startup -P Tools/ve-son.py -- [tên ảnh...]     (bỏ trống = vẽ hết)
import os, sys
import bpy, numpy as np

RA = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'HaiTrinhKy', 'Art', 'Textures')
hex3 = lambda h: np.array([int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)])

def co(anh, x, y, goc, dai, rong, mau, dam, rng):
    """Một nét cọ: đầu tròn, thân có vệt lông cọ. Tràn mép thì nối sang bên kia để ảnh lặp được."""
    H, W = anh.shape[:2]; r = int(dai / 2 + rong) + 2
    yy, xx = np.mgrid[-r:r + 1, -r:r + 1]; c, s = np.cos(goc), np.sin(goc)
    u = (xx * c + yy * s) / (dai / 2); v = (-xx * s + yy * c) / (rong / 2) + .25 * u * u * rng.uniform(-1, 1)
    long = np.interp(v, np.linspace(-1, 1, 15), rng.uniform(.35, 1, 15))
    a = np.clip((1 - np.abs(v) ** 3) * 3, 0, 1) * np.clip((1 - np.abs(u)) * 5, 0, 1) * long * np.clip(1.25 - .5 * (u + 1) * rng.uniform(.2, 1), 0, 1) * dam
    iy, ix = (yy + int(y)) % H, (xx + int(x)) % W; a = a[..., None]
    anh[iy, ix] = anh[iy, ix] * (1 - a) + mau * a

def nen(W, H, mau): return np.ones((H, W, 3)) * mau
def quet(anh, bang, n, dai, rong, goc, lech, dam, hat, vung=None):
    rng = np.random.default_rng(hat); H, W = anh.shape[:2]; bang = [hex3(b) for b in bang]
    for _ in range(n):
        x, y = rng.uniform(0, W), rng.uniform(0, H); k = rng.integers(len(bang)); m = bang[k] * (1 + rng.uniform(-.05, .05))
        if vung is not None: m = vung(x / W, y / H, m, rng)
        co(anh, x, y, goc + rng.normal(0, lech), dai * rng.uniform(.6, 1.4), rong * rng.uniform(.6, 1.4), m, dam * rng.uniform(.6, 1), rng)
    return anh
def luu(ten, anh):
    H, W = anh.shape[:2]; im = bpy.data.images.new(ten, W, H, alpha=False); im.colorspace_settings.name = 'Non-Color' if ten == 'T_NetCo' else 'sRGB'
    im.pixels.foreach_set(np.concatenate([np.clip(anh, 0, 1), np.ones((H, W, 1))], 2).astype(np.float32).ravel()); im.filepath_raw = os.path.join(RA, ten + '.png'); im.file_format = 'PNG'; im.save(); print('[son]', ten, W, H)

DOC = np.pi / 2
def van(ten, bang, hat, tam=4, khe='#1d0e09'):
    """Gỗ ván: nét dọc theo thớ, mỗi tấm một sắc, khe tối giữa hai tấm"""
    a = nen(1024, 1024, hex3(bang[0])); rng = np.random.default_rng(hat); sac = rng.uniform(.78, 1.2, tam); vung = lambda x, y, m, r: m * sac[int(x * tam) % tam]
    quet(a, bang, 700, 420, 46, DOC, .03, .8, hat, vung); quet(a, bang, 1100, 260, 14, DOC, .04, .7, hat + 1, vung)
    for i in range(tam):
        for y in range(0, 1024, 90): co(a, i * 1024 / tam + rng.normal(0, 2), y, DOC + rng.normal(0, .02), 150, 13, hex3(khe), .85, rng); co(a, i * 1024 / tam + 11, y + 30, DOC, 120, 5, hex3(bang[-1]) * 1.15, .5, rng)
    return a
def lem(ten, bang, hat, n=900, dai=170, rong=52, goc=.5, lech=1.2): return quet(quet(nen(1024, 1024, hex3(bang[0])), bang, n, dai, rong, goc, lech, .6, hat), bang, n, dai * .5, rong * .4, goc, lech, .5, hat + 1)

def trung_tinh():
    a = quet(nen(1024, 1024, np.ones(3) * .92), ['#ffffff', '#e9e6e2', '#d9d4cf', '#f6f1ea'], 1100, 190, 46, .9, .5, .55, 11); return quet(a, ['#ffffff', '#cfc8c2', '#f4efe8'], 900, 110, 12, .9, .5, .5, 12)
def net_co():
    # R: nét cọ to làm loang màu; G: nét nhỏ; B: nét to khác hướng để bẻ mép sáng tối
    k = []
    for i, (n, d, r, g) in enumerate([(700, 150, 40, .4), (1500, 70, 12, 1.1), (600, 130, 34, -.7)]):
        a = quet(nen(512, 512, np.ones(3) * .5), ['#ffffff', '#000000', '#c0c0c0', '#404040'], n, d, r, g, .45, .5, 30 + i)[..., 0]; k.append(np.clip((a - a.mean()) / (a.std() * 5) + .5, 0, 1))
    return np.stack(k, 2)
def tham():
    # Thảm: khung hoa văn hồi kiểu gạch, nền đỏ sẫm, vẽ bằng nét cọ
    W, H = 1024, 1024; a = quet(nen(W, H, hex3('#6e2219')), ['#7a281c', '#5d1b17', '#8a3020', '#6e2219'], 1200, 120, 30, 0, .2, .7, 41); rng = np.random.default_rng(42)
    def khung(d, mau, r):
        for t in np.arange(d, W - d, 26):
            for x, y, g in ((t, d, 0), (t, H - d, 0), (d, t, DOC), (W - d, t, DOC)): co(a, x, y, g + rng.normal(0, .03), 44, r, hex3(mau), .9, rng)
    khung(28, '#173c3a', 46); khung(62, '#c8963f', 9); khung(150, '#c8963f', 9); khung(106, '#143230', 62)
    for t in np.arange(106, W - 90, 90):
        for x, y in ((t, 106), (t, H - 106), (106, t), (W - 106, t)):
            for g, r, m in ((.785, 52, '#c8963f'), (-.785, 52, '#c8963f'), (.785, 20, '#8a3020')): co(a, x, y, g, r, 12, hex3(m), .95, rng)
    for k in range(3):
        R = 110 + 75 * k
        for i in range(12 + 12 * k): g = i * 2 * np.pi / (12 + 12 * k); co(a, 512 + R * np.cos(g), 512 + R * np.sin(g), g + (DOC if k % 2 else 0), 64, 15, hex3(['#c8963f', '#2d6b66', '#d9b06a'][k]), .95, rng)
    return a
def gay_sach():
    # Dãy gáy sách và cặp hồ sơ: 16 ô ngang, mỗi ô một cuốn
    W, H = 1024, 512; a = nen(W, H, hex3('#1a0f0a')); rng = np.random.default_rng(51); mau = ['#7d3423', '#28514f', '#9b7440', '#3c2a4a', '#5b6b3a', '#c0a06a', '#22384f', '#8b4a22']
    for i in range(16):
        x0, m = i * 64, hex3(mau[rng.integers(8)]) * rng.uniform(.75, 1.1)
        for _ in range(46): co(a, x0 + rng.uniform(9, 55), rng.uniform(0, H), DOC + rng.normal(0, .04), 150, 20, m * rng.uniform(.82, 1.2), .8, rng)
        for y in (70, 96, 410): co(a, x0 + 32, y, 0, 50, 8, hex3('#d9b265'), .85, rng)
        if rng.random() < .6: co(a, x0 + 32, 230, DOC, 150, 30, hex3('#e6d3a4'), .9, rng); [co(a, x0 + 32, y, 0, 22, 4, hex3('#5a3a22'), .8, rng) for y in range(180, 290, 20)]
        for y in range(0, H, 60): co(a, x0, y, DOC, 90, 9, hex3('#120a07'), .9, rng)
    return a
def may_ve():
    # Mây vẽ cọ, lớp phủ cho vòm trời: xám = độ đậm của mây
    a = nen(2048, 512, np.zeros(3)); rng = np.random.default_rng(61)
    for _ in range(26):
        cx, cy, w = rng.uniform(0, 2048), rng.uniform(60, 330), rng.uniform(90, 260)
        for _ in range(70): dx = rng.normal(0, .45); co(a, cx + dx * w, cy + rng.normal(0, .16) * w * (1 - min(1, abs(dx))) + 10, rng.normal(0, .22), rng.uniform(50, 130), rng.uniform(12, 34), np.ones(3) * rng.uniform(.55, 1), .6, rng)
    return a

BO = {
    'T_GoToi': lambda: van('T_GoToi', ['#5a2f1b', '#6b3a20', '#4a2415', '#7c4727', '#8d5730'], 1),
    'T_SanGo': lambda: van('T_SanGo', ['#43271b', '#533021', '#372017', '#5f3a27', '#74492f'], 5, 5),
    'T_TuongVoi': lambda: lem('T_TuongVoi', ['#2f5552', '#36605c', '#284a49', '#3f6c66', '#4a7a70'], 7),
    'T_Dong': lambda: lem('T_Dong', ['#a86f2a', '#c08a3a', '#8b5722', '#d9a850', '#edc573'], 9, 700, 150, 34, .6, .5),
    'T_Giay': lambda: lem('T_Giay', ['#e6d2a3', '#efe0b8', '#d9c08c', '#f4e9c9', '#cbb07c'], 13, 700, 190, 46, .2, .5),
    'T_NetSon': trung_tinh, 'T_NetCo': net_co, 'T_Tham': tham, 'T_GaySach': gay_sach, 'T_MayVe': may_ve,
}
for t in (sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []) or BO: luu(t, BO[t]())
