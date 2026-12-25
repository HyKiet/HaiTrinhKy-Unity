# Vẽ T_SongNuoc.png: ảnh sóng lặp được, dùng chung cho mọi mặt biển (Shaders/HTKNuoc.hlsl).
# R, G: độ dốc theo hai trục; B: độ cao; A: mạng bọt (sáng ở sợi, tối ở lòng ô, để đặt ngưỡng cho bọt tan dần).
# Chạy: blender -b --factory-startup -P Tools/ve-song.py
import bpy, os, numpy as np
N = 512; rng = np.random.default_rng(48860); goc = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
y, x = np.mgrid[0:N, 0:N].astype(np.float64) / N * 2 * np.pi

# ---- Sóng: phổ sóng gió ngẫu nhiên, rồi dồn mặt nước về phía đỉnh cho đỉnh nhọn, lòng thoải ----
f = np.fft.fftfreq(N, 1 / N); KX, KY = np.meshgrid(f, f); K = np.hypot(KX, KY); K[0, 0] = 1; huong = np.arctan2(KY, KX) - .4
pho = np.exp(-(6.5 / K) ** 2) * K ** -2.25 * (.16 + np.cos(huong) ** 4) * np.exp(-(K / 74) ** 2); pho[0, 0] = 0
H = pho * (rng.normal(size=(N, N)) + 1j * rng.normal(size=(N, N))); cao = np.fft.ifft2(H).real; to = cao.std(); H /= to; cao /= to
DX, DY = np.fft.ifft2(-1j * KX / K * H).real, np.fft.ifft2(-1j * KY / K * H).real
def lay(a, X, Y):
    X0, Y0 = np.floor(X).astype(int), np.floor(Y).astype(int); u, v = X - X0, Y - Y0; g = lambda i, j: a[(Y0 + j) % N, (X0 + i) % N]
    return (g(0, 0) * (1 - u) + g(1, 0) * u) * (1 - v) + (g(0, 1) * (1 - u) + g(1, 1) * u) * v
J, I = np.mgrid[0:N, 0:N].astype(float); X, Y = I.copy(), J.copy(); don = -4.4
for _ in range(12): X, Y = .5 * X + .5 * (I - don * lay(DX, X, Y)), .5 * Y + .5 * (J - don * lay(DY, X, Y))
cao = lay(cao, X, Y); a, c = np.percentile(cao, .1), np.percentile(cao, 99.9); cao = np.clip((cao - a) / (c - a), 0, 1)
dx = (np.roll(cao, -1, 1) - np.roll(cao, 1, 1)) * N / 2; dy = (np.roll(cao, -1, 0) - np.roll(cao, 1, 0)) * N / 2; lon = np.percentile(np.hypot(dx, dy), 98.5)
dx, dy = np.clip(dx / lon, -1, 1), np.clip(dy / lon, -1, 1)

# ---- Mạng bọt: ô Voronoi hai cỡ, mép ô là sợi bọt, thêm bong bóng nhỏ ----
def o_mang(so, hat, lech):
    r = np.random.default_rng(hat); m = r.uniform(0, 1, (so, so, 2)); X, Y = (x / (2 * np.pi) + lech[0]) % 1 * so, (y / (2 * np.pi) + lech[1]) % 1 * so; ix, iy = np.floor(X).astype(int), np.floor(Y).astype(int); f1 = np.full((N, N), 9.); f2 = np.full((N, N), 9.)
    for a in range(-2, 3):
        for b in range(-2, 3):
            q = m[(iy + b) % so, (ix + a) % so]; d = np.hypot(ix + a + q[..., 0] - X, iy + b + q[..., 1] - Y); nho = d < f1; f2 = np.where(nho, f1, np.minimum(f2, d)); f1 = np.where(nho, d, f1)
    return f1, f2
def mem(so, hat):
    r = np.random.default_rng(hat); f = np.zeros((N, N))
    for _ in range(10): f += np.sin(x * r.integers(-so, so + 1) + y * r.integers(-so, so + 1) + r.uniform(0, 6.28))
    return f / 10
le = (mem(4, 1) * .055 + mem(9, 2) * .022, mem(4, 3) * .055 + mem(9, 4) * .022)
a1, b1 = o_mang(9, 11, le); a2, b2 = o_mang(23, 12, le); to, nho = 1 - np.clip((b1 - a1) / .62, 0, 1), 1 - np.clip((b2 - a2) / .75, 0, 1)
bot = np.clip(to ** 1.5 * .74 + nho ** 1.7 * .34 + mem(6, 5) * .16, 0, 1); bot = (bot - bot.min()) / (bot.max() - bot.min())

anh = np.stack([dx * .5 + .5, dy * .5 + .5, cao, bot], -1).astype(np.float32)
im = bpy.data.images.new('T_SongNuoc', N, N, alpha=True, float_buffer=False); im.colorspace_settings.name = 'Non-Color'; im.alpha_mode = 'CHANNEL_PACKED'; im.pixels.foreach_set(anh.ravel()); im.filepath_raw = os.path.join(goc, 'Assets/HaiTrinhKy/Art/Textures/T_SongNuoc.png'); im.file_format = 'PNG'; im.save(); print('XONG', lon, cao.mean(), bot.mean())
xem = bpy.data.images.new('xem', N * 2, N * 2); g = np.ones((N * 2, N * 2, 4), np.float32)
nx, ny, nz = -dx * .5, -dy * .5, np.ones_like(dx); l = np.sqrt(nx ** 2 + ny ** 2 + 1); sang = np.clip((nx * .5 + ny * .3 + nz * .8) / l, 0, 1)
for (r, c), v in {(0, 0): cao, (0, 1): sang, (1, 0): bot, (1, 1): (bot > .62) * 1.}.items(): g[r * N:(r + 1) * N, c * N:(c + 1) * N, :3] = v[..., None]
if os.environ.get('XEM'): xem.pixels.foreach_set(g.ravel()); xem.filepath_raw = os.environ['XEM']; xem.file_format = 'PNG'; xem.save()
