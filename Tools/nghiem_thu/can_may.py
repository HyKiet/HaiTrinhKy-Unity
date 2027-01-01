# Giải ngược máy quay từ mốc trên ảnh tham chiếu (một lần duy nhất), ghi khoa.json. Sau đó máy quay, tiêu cự, khổ ảnh, đèn bị khóa.
# Chạy: .venv python Tools/nghiem_thu/can_may.py ArtSource/NghiemThu/<Tên>
import json, sys, os, numpy as np
d = sys.argv[1]; c = json.load(open(d + '/cau_hinh.json', encoding='utf8')); W, H = c['kho_anh']; out = d + '/khoa.json'
if os.path.exists(out): sys.exit('khoa.json đã có: máy quay đang khóa, không căn lại.')
def R(y, p, r):
    cy, sy, cp, sp, cr, sr = np.cos(y), np.sin(y), np.cos(p), np.sin(p), np.cos(r), np.sin(r)
    f = np.array([sy * cp, cy * cp, sp]); x = np.array([cy, -sy, 0]); u = np.cross(x, f); return np.array([cr * x + sr * u, -sr * x + cr * u, f])   # phải, lên, trước
def chieu(q, P): v = R(*q[3:6]) @ (np.array(P, float) - q[:3]); return np.array([W / 2 + q[6] * v[0] / v[2], H / 2 - q[6] * v[1] / v[2]])
def sai(q):
    e = []
    for P, uv in c['moc_diem']: e += list(chieu(q, P) - uv)
    for A, B, ds in c['moc_duong']:
        a, b = chieu(q, A), chieu(q, B)
        for x, y in ds: e.append(a[0] + (b[0] - a[0]) * (y - a[1]) / (b[1] - a[1]) - x)
    return np.array(e)
q = np.array(c['doan_dau'], float); mu = 1.
for _ in range(400):
    e = sai(q); J = np.array([(sai(q + dq) - e) / 1e-5 for dq in np.eye(7) * 1e-5]).T; A = J.T @ J; n = q - np.linalg.solve(A + mu * np.diag(np.diag(A) + 1e-9), J.T @ e)
    if (sai(n) ** 2).sum() < (e ** 2).sum(): q, mu = n, mu / 3
    else: mu *= 4
    if mu > 1e12: break
e = sai(q); rms = float(np.sqrt((e ** 2).mean())); M = R(*q[3:6])
json.dump({'kho': [W, H], 'tham_chieu': {'vi_tri': q[:3].tolist(), 'phai': M[0].tolist(), 'len': M[1].tolist(), 'truoc': M[2].tolist(), 'f_px': float(q[6])}, 'sai_so_can_px': rms, 'den': c['den'], 'goc': c['goc']}, open(out, 'w', encoding='utf8'), indent=1)
print('vị trí', q[:3].round(2), 'góc', np.degrees(q[3:6]).round(2), 'f', round(q[6]), 'px; sai số căn', round(rms, 2), 'px; từng mốc', e.round(1))
