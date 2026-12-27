"""Chân dung khung thoại kiểu nét mực tàu, tô màu nước trên giấy dó (góp ý C1, C2, C4). Mọi người trong bộ này cùng một cách vẽ, cùng khung và cùng hướng nắng.
Vào: ba lớp ảnh (màu gốc, pháp tuyến, nắng) do Tools/dung-vai.py --lop dựng. Ra: PNG vuông 512.
Chạy:  uv run --with numpy --with pillow --with scipy python Tools/ve-chan-dung.py <thư mục lớp> <vai>_<vẻ mặt> <ảnh ra.png> [màu nền loang | trong]      (trong: nền trong suốt, cho tranh bán thân)
"""
import sys
import numpy as np
from PIL import Image
from scipy import ndimage as nd

D, TEN, RA = sys.argv[1:4]; NEN = sys.argv[4] if len(sys.argv) > 4 else '#7d9a97'; TRONG = NEN == 'trong'; NEN = '#7d9a97' if TRONG else NEN
hx = lambda h: np.array([int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)])
def doc(n): a = np.asarray(Image.open(f'{D}/{TEN}_{n}.png').convert('RGBA')).astype(float) / 255; return a[..., :3], a[..., 3]
def nhoe(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
mau, al = doc('mau'); phap, _ = doc('phap'); nang, _ = doc('nang'); n = al.shape[0]; rng = np.random.default_rng(1836)
def nhieu(s, hat=0):
    r = np.random.default_rng(hat).standard_normal((n, n)); r = nd.gaussian_filter(r, s, mode='wrap'); return r / r.std()
def kuwahara(a, r):
    """Gộp màu thành mảng cọ, giữ cạnh"""
    l = a.mean(-1); k = r + 1; tb = [nd.uniform_filter(a, (k, k, 1), origin=(oy, ox, 0)) for oy in (-(k // 2), k // 2 - (k % 2 == 0)) for ox in (-(k // 2), k // 2 - (k % 2 == 0))]
    ps = [nd.uniform_filter(l * l, k, origin=o) - nd.uniform_filter(l, k, origin=o) ** 2 for o in [(oy, ox) for oy in (-(k // 2), k // 2 - (k % 2 == 0)) for ox in (-(k // 2), k // 2 - (k % 2 == 0))]]
    i = np.argmin(ps, 0); return np.take_along_axis(np.stack(tb), i[None, ..., None], 0)[0]

# Giấy dó: nền ngà, xơ dó dài mảnh
giay = np.tile(hx('#ecdfc2'), (n, n, 1)) * (1 + .018 * nhieu(1.2, 1) + .025 * nhieu(40, 2))[..., None]; xo = np.zeros((n, n))
for _ in range(150):
    x, y, g, d = rng.uniform(0, n), rng.uniform(0, n), rng.uniform(0, 6.3), rng.uniform(14, 60); c = rng.uniform(-.03, .03)
    for t in np.arange(0, d, .6): xi, yi = int(x) % n, int(y) % n; xo[yi, xi] = 1; x += np.cos(g) * .6; y += np.sin(g) * .6; g += c
giay = np.clip(giay * (1 - .13 * nd.gaussian_filter(xo, .8))[..., None], 0, 1)

# Mép run nhẹ như tay vẽ
gy, gx = np.mgrid[0:n, 0:n]; lech = lambda a, k, hat: np.stack([nd.map_coordinates(a[..., i] if a.ndim == 3 else a, [gy + nhieu(16, hat) * k, gx + nhieu(16, hat + 1) * k], order=1, mode='nearest') for i in range(a.shape[-1] if a.ndim == 3 else 1)], -1).squeeze()
m0 = np.where(al[..., None] > 0, mau / np.maximum(al, 1e-3)[..., None], 0); trong = al > .5
# màu lan ra ngoài mép để lúc nhòe không dính nền đen
ix = nd.distance_transform_edt(~trong, return_distances=False, return_indices=True); m0 = m0[ix[0], ix[1]]; sang = nang.mean(-1)[ix[0], ix[1]]
nen_mau = kuwahara(np.clip(m0 ** .82, 0, 1), 7); nen_mau = nen_mau * .8 + nd.gaussian_filter(nen_mau, (3, 3, 0)) * .2
b = nd.gaussian_filter(sang, 2.2) + .05 * nhieu(9, 5); t1, t2 = nhoe(.3, .4, b), nhoe(.62, .74, b)     # hai lớp loang: bóng đậm, bóng nhạt
bong1, bong2 = np.array([.68, .59, .62]), np.array([.88, .82, .83]); he = (bong1 * (1 - t1)[..., None] + t1[..., None] * (bong2 * (1 - t2)[..., None] + t2[..., None] * np.array([1.06, 1.03, .97])))
to = np.clip(nen_mau * he, 0, 1); xam = to.mean(-1, keepdims=True); to = np.clip(xam + (to - xam) * 1.12, 0, 1)
def mep_dam(x, k=3): return np.clip(nd.gaussian_filter(np.abs(x - nd.gaussian_filter(x, k)), 1.2) * 4, 0, 1)     # màu dồn ở mép vệt loang
dam = 1 + .022 * nhieu(3, 7) + .05 * nhieu(26, 8); to = 1 - (1 - to) * np.clip(dam, .72, 1.3)[..., None] * .93; to = to * (1 - .3 * (mep_dam(t1) + mep_dam(t2) * .7))[..., None]; to = np.clip(to, 0, 1)

# Nét mực: đường viền, nếp áo, đường mặt. Đậm nhạt, dày mỏng theo tay
def canh(a): return np.sqrt(sum(nd.gaussian_filter(nd.sobel(a[..., i], 0), .6) ** 2 + nd.gaussian_filter(nd.sobel(a[..., i], 1), .6) ** 2 for i in range(a.shape[-1])))
vien = nhoe(.35, .9, canh(np.repeat(al[..., None], 3, -1))); gap = nhoe(1.25, 2.4, canh(nd.gaussian_filter(phap, (.7, .7, 0)))) * al; mang = nhoe(.6, 1.15, canh(nd.gaussian_filter(m0, (.9, .9, 0)))) * al
muc = np.clip(np.maximum(np.maximum(vien, gap * .85), mang * .9), 0, 1); day_ = nhoe(-.8, 1.3, nhieu(22, 9)); muc = np.maximum(muc * (.55 + .45 * day_), nd.grey_dilation(nd.gaussian_filter(muc, .7), size=(3, 3)) * day_ * .95); muc = lech(nd.gaussian_filter(muc, .7), .9, 20); muc = np.clip(muc * 1.35 * (1 + .1 * nhieu(1, 10)), 0, 1)
toi = nhoe(.33, .12, to.mean(-1)) * al; khoi = np.clip(muc, 0, 1)

# Vệt loang sau lưng rồi tới người
r = np.hypot((gx - n * .5) / n, (gy - n * .46) / n) + .035 * nhieu(30, 11) + .012 * nhieu(6, 12); loang = nhoe(.5, .4, r); vet = loang * (.62 + .14 * nhieu(34, 13) + .3 * mep_dam(loang, 5)) * nhoe(-.1, .5, 1 - gy / n * .55)
anh = giay * (1 - np.clip(vet, 0, .85)[..., None] * (1 - hx(NEN))); a2 = lech(nd.gaussian_filter(al, 1.1), 1.6, 30); a2 = np.clip(a2, 0, 1) * (1 - .5 * nhoe(.95, 1.05, gy / n + .018 * nhieu(18, 14)))
anh = anh * (1 - a2[..., None]) + (giay * .12 + .88 * to * (giay / giay.mean((0, 1)))) * a2[..., None]; anh = anh * (1 - khoi[..., None] * .9) + hx('#241711') * khoi[..., None] * .9
if TRONG: anh = np.concatenate([anh, np.clip(np.maximum(lech(nd.gaussian_filter(al, 1.1), 1.6, 30), khoi), 0, 1)[..., None]], -1)
Image.fromarray((np.clip(anh, 0, 1) * 255).round().astype(np.uint8)).resize((512, 512), Image.LANCZOS).save(RA); 
