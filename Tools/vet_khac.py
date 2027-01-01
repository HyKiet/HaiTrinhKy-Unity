# Vết đục trên mặt bài gỗ: 2 cột x 14 ô, mỗi ô một khoảng đục nông có sống đục chạy xiên. Không phải chữ: bản thẩm định sử yêu cầu chưa đưa chữ Hán lên bài gỗ vì chưa đối chiếu bản gốc.
# Vị trí ô khớp shader HTK/KhacGo và IslandGame.Khac.cs: ô đầu có tâm ở 145, cách nhau 132,3 điểm ảnh trên tấm cao 2048; hai cột ở 32,6% và 67,4% bề rộng.
import numpy as np
def min_(a, n):
    for _ in range(n): a = (a + np.roll(a, 1, 0) + np.roll(a, -1, 0) + np.roll(a, 1, 1) + np.roll(a, -1, 1)) / 5
    return a
def vet(H=2048, W=384, hat=1836):
    """Độ sâu vết đục, 0 là mặt gỗ, 1 là sâu nhất; hàng đầu của mảng là đầu tấm bài"""
    q = np.random.default_rng(hat); s = H / 2048; y, x = np.mgrid[0:H, 0:W].astype(float); ra = np.zeros((H, W))
    for h in range(14):
        for c in (.326, .674):
            cy, cx = (145 + 132.3 * h + q.uniform(-4, 4)) * s, c * W + q.uniform(-.012, .012) * W; a, b = q.uniform(.115, .135) * W, q.uniform(43, 50) * s; u, v = (x - cx) / a, (y - cy) / b; g = q.uniform(.9, 1.15)
            mep = .07 * np.sin(v * 9 + h) + .05 * np.sin(u * 11 + h * 2.3); trong = np.clip((1 - np.maximum(np.abs(u + mep * .6), np.abs(v + mep))) * 7, 0, 1)   # mép đục không thẳng
            song = .5 + .5 * np.cos((v * 1.0 + u * .42 * g) * np.pi * 3.5 + h * 1.7 + c * 9); ra = np.maximum(ra, trong * (.34 + .66 * song ** 2))   # sống đục xiên, mỗi nhát một lòng máng
    return min_(ra, 1)
def khac_len(c, k, sau=(.52, .58, .62)):
    """Khắc độ sâu k lên ảnh gỗ c (HxWx3, 0..1): lòng tối, mép trên đổ bóng, mép dưới bắt sáng"""
    m = min_(k, 1); d = max(1, round(3 * k.shape[0] / 2048)); bong = np.clip(m - np.roll(m, (d, d), (0, 1)), 0, 1); sang = np.clip(np.roll(m, (d, d), (0, 1)) - m, 0, 1)
    c = c * (1 - m[..., None] * np.array(sau)) * (1 - .45 * bong[..., None]) + sang[..., None] * np.array([.24, .19, .12]); return np.clip(c * (1 - .1 * min_(k, 12))[..., None], 0, 1)
def bo_chu(a, k=None):
    """Ảnh gỗ phong hóa của artist (bốn dải dọc, ba dải đầu có chữ Hán): lấy vân của dải thứ tư, giữ màu của từng dải, rồi khắc vết đục thay chữ. a: HxWx3, hàng đầu là đầu tấm."""
    H, W = a.shape[:2]; w = W // 4; goc = a[:, 3 * w:4 * w].copy(); ra = a.copy(); y0, y1 = int(.145 * H), int(.845 * H); x0, x1 = int(.09 * w), int(.91 * w)
    hai = lambda n, a_, b_, m_: np.clip(np.minimum(np.arange(n) - a_, b_ - np.arange(n)) / m_, 0, 1); M = (hai(H, y0, y1, .025 * H)[:, None] * hai(w, x0, x1, .1 * w)[None])[..., None]
    for i in range(3):
        d = a[:, i * w:(i + 1) * w]; ngoai = np.concatenate([d[y0:y1, :x0], d[y0:y1, x1:]], 1).mean((0, 1)); g = goc[y0:y1, :].mean((0, 1)); moi = goc * (ngoai / g); ra[:, i * w:(i + 1) * w] = d * (1 - M) + moi * M
        t = vet(y1 - y0, w); ra[y0:y1, i * w:(i + 1) * w] = khac_len(ra[y0:y1, i * w:(i + 1) * w], t)
    return np.clip(ra, 0, 1)
