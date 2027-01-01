"""Đo ánh sáng bằng OpenCV: so hai bộ ảnh do chup.sh chụp, in bảng số và ghép ảnh trước | sau.

  ../.venv/Scripts/python.exe Tools/anh_sang/do.py truoc sau [lọc tên, cách bằng phẩy] [cột]

Số đo (trên ảnh đã qua hậu kỳ):
  toi%   phần ảnh đen kịt mất chi tiết (độ sáng < 6/255)      chay%  phần ảnh cháy trắng (cả ba kênh > 250)
  p50    độ sáng giữa (L* 0..100)                             dai    khoảng sáng tối dùng được: L* ở mức 98% trừ mức 2%
  khoi   tương phản khối: lệch chuẩn của L* sau khi làm mờ rất rộng (mảng sáng, mảng tối có tách nhau không)
  net    tương phản nhỏ tại chỗ (khe, mép bóng)               am-lanh  b* vùng sáng trừ b* vùng tối: dương là sáng ấm, tối lạnh
  sac    độ rực trung bình                                    soc%   phần ảnh bị sọc màu do dải chuyển quá thô
  ms     thời gian card vẽ một khung
Dấu (!) là số rơi ngoài ngưỡng nên xem lại bằng mắt; không lấy số thay cho mắt.
"""
import sys, os, glob, csv
import cv2, numpy as np
G = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Temp', 'anh_sang')
DEM = ('phongToi', 'tramBao', 'saBanBao')  # cảnh tối có chủ ý

def doc(p): return cv2.imdecode(np.fromfile(p, np.uint8), cv2.IMREAD_COLOR)
def do(a):
    lab = cv2.cvtColor(a.astype(np.float32) / 255, cv2.COLOR_BGR2Lab); L, A, B = cv2.split(lab); y = cv2.cvtColor(a, cv2.COLOR_BGR2GRAY)
    p2, p50, p98 = np.percentile(L, (2, 50, 98)); lo, hi = np.percentile(L, (30, 70)); w = a.shape[1]
    mo = cv2.GaussianBlur(cv2.resize(L, None, fx=.25, fy=.25, interpolation=cv2.INTER_AREA), (0, 0), w * .25 * .03); gan = L - cv2.GaussianBlur(L, (0, 0), w * .006)
    gx = np.abs(np.diff(y.astype(np.int16), axis=1)); phang = cv2.blur((gx <= 2).astype(np.float32), (31, 31)) > .97; buoc = cv2.blur((gx == 2).astype(np.float32), (31, 31)) > .02
    return dict(toi=100 * (y < 6).mean(), chay=100 * (a.min(2) > 250).mean(), p50=p50, dai=p98 - p2, khoi=mo.std(), net=gan.std(), amlanh=B[L >= hi].mean() - B[L <= lo].mean(), sac=np.hypot(A, B).mean(), soc=100 * (phang & buoc).mean())
def nguong(ten, k, v):
    dem = ten.startswith(DEM)
    return {'toi': v > (25 if dem else 3), 'chay': v > 1.5, 'p50': not ((8 if dem else 25) <= v <= 78), 'dai': v < (30 if dem else 55), 'amlanh': not dem and v < -6}.get(k, False)
def giay(t):
    p = os.path.join(G, t, 'thoi_gian.csv'); return {r['goc']: float(r['gpu']) for r in csv.DictReader(open(p))} if os.path.exists(p) else {}

if __name__ == '__main__':
    a, b = sys.argv[1:3]; loc = [x for x in (sys.argv[3] if len(sys.argv) > 3 else '').split(',') if x]; cot = int(sys.argv[4]) if len(sys.argv) > 4 else 1
    ten = [os.path.basename(f)[:-4] for f in sorted(glob.glob(os.path.join(G, b, '*.png')))]; ten = [t for t in ten if (not loc or any(t.startswith(x) for x in loc)) and os.path.exists(os.path.join(G, a, t + '.png'))]; ta, tb = giay(a), giay(b); hang = []; khoa = None
    for t in ten:
        x, y = (doc(os.path.join(G, k, t + '.png')) for k in (a, b)); u, v = do(x), do(y)
        if not khoa: khoa = list(u); print(f"{'goc':20}" + ''.join(f'{k:>15}' for k in khoa) + f"{'ms':>14}")
        print(f'{t:20}' + ''.join(f"{u[k]:6.1f}>{v[k]:5.1f}{'(!)' if nguong(t, k, v[k]) else '   '}" for k in khoa) + f'{ta.get(t, 0):7.2f}>{tb.get(t, 0):5.2f}')
        r = 960 if cot == 1 else 480 * 2 // cot; h = int(x.shape[0] * r / x.shape[1]); o = np.hstack([cv2.resize(i, (r, h), interpolation=cv2.INTER_AREA) for i in (x, y)]); cv2.putText(o, f'{t}: {a} | {b}', (8, h - 10), 0, .55, (0, 0, 0), 3, cv2.LINE_AA); cv2.putText(o, f'{t}: {a} | {b}', (8, h - 10), 0, .55, (255, 255, 255), 1, cv2.LINE_AA); hang.append(o)
    while len(hang) % cot: hang.append(np.zeros_like(hang[0]))
    ra = os.path.join(G, f'so_{a}_{b}.jpg'); cv2.imencode('.jpg', np.vstack([np.hstack(hang[i:i + cot]) for i in range(0, len(hang), cot)]), [1, 86])[1].tofile(ra); print('Ảnh ghép:', os.path.relpath(ra))
