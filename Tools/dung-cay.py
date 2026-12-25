# Dựng cây kiểu stylized: thân cong chẻ nhánh, tán gồm nhiều cụm lá bông, ảnh lá vẽ bằng code. Sinh ra:
#   Art/Models/{CayPhongBa,CayPhongBa2,CayBangVuong,CayNho}.fbx, Art/Textures/T_La.png
#   "<Blender>/blender.exe" -b --factory-startup -P Tools/dung-cay.py
# Màu lá không nằm ở đây: màu đỉnh chỉ ghi R = chỗ sáng (đỉnh cụm) tới tối (đáy), G = sắc riêng từng cụm (1 = hoa), B = độ lay gió.
# Sửa màu ở vật liệu M_La, M_LaSaBan trong Unity.
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np
from khoi import Khoi, ghi_png, hx, nhoe, xuat
ART = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../Assets/HaiTrinhKy/Art/')

def cau_nho(cap):
    t = (1 + 5 ** .5) / 2; V = [np.array(v, float) / np.linalg.norm(v) for v in [(-1, t, 0), (1, t, 0), (-1, -t, 0), (1, -t, 0), (0, -1, t), (0, 1, t), (0, -1, -t), (0, 1, -t), (t, 0, -1), (t, 0, 1), (-t, 0, -1), (-t, 0, 1)]]
    F = [(0, 11, 5), (0, 5, 1), (0, 1, 7), (0, 7, 10), (0, 10, 11), (1, 5, 9), (5, 11, 4), (11, 10, 2), (10, 7, 6), (7, 1, 8), (3, 9, 4), (3, 4, 2), (3, 2, 6), (3, 6, 8), (3, 8, 9), (4, 9, 5), (2, 4, 11), (6, 2, 10), (8, 6, 7), (9, 8, 1)]
    for _ in range(cap):
        G, nho = [], {}
        def giua(a, b):
            k = (min(a, b), max(a, b))
            if k not in nho: m = V[a] + V[b]; V.append(m / np.linalg.norm(m)); nho[k] = len(V) - 1
            return nho[k]
        for a, b, c in F: x, y, z = giua(a, b), giua(b, c), giua(c, a); G += [(a, x, z), (b, y, x), (c, z, y), (x, y, z)]
        F = G
    return np.array(V), np.array(F)
CAU = {c: cau_nho(c) for c in (0, 1, 2)}

def cum(k, r, tam, ban, n, co, sac, day_cay, gio, hoa=0, slot='LA', phu=1.86):
    """Một cụm lá quanh mặt cầu dẹt: lớp trong là lá to, tối, che kín lòng cụm; lớp ngoài nhiều lá nhỏ hơn, chỗ thò chỗ thụt cho viền tơi. Không có khối đặc ở giữa.
    n = số mảnh lá lớp ngoài; day_cay = (z thấp, z cao) của cả tán; phu = phủ lá tới đâu (2 = kín cả đáy)."""
    tam, ban = np.array(tam, float), np.array(ban, float)
    def sang(P, N): t = nhoe(-.75, .95, N[:, 2]); cao = nhoe(*day_cay, P[:, 2]); return np.clip(.62 * t + .38 * cao, 0, 1)
    for so, r0, r1, to, dam, nghieng in ((max(5, round(n * .42)), .5, .68, 1.3, .5, .24), (n, .82, 1.07, .92, 1, .46)):
        i = np.arange(so) + .5; ph = np.arccos(1 - phu * i / so); th = np.pi * (1 + 5 ** .5) * i + r.random() * 6; H = np.c_[np.cos(th) * np.sin(ph), np.sin(th) * np.sin(ph), np.cos(ph)] + r.normal(0, .09, (so, 3)); H /= np.linalg.norm(H, axis=1, keepdims=True)
        for h in H:
            c = tam + h * ban * r.uniform(r0, r1); nh = h / ban; nh /= np.linalg.norm(nh); huong = nh + r.normal(0, nghieng, 3); huong /= np.linalg.norm(huong); a = np.cross(huong, r.normal(0, 1, 3)); a /= np.linalg.norm(a); b = np.cross(huong, a)
            la_hoa = dam == 1 and r.random() < hoa and h[2] > -.1; q = co * to * r.uniform(.8, 1.2) * (.65 if la_hoa else 1); P = np.array([c - a * q - b * q, c + a * q - b * q, c + a * q + b * q, c - a * q + b * q]) + huong * np.array([[-.12], [-.12], [.05], [.05]]) * q
            s = np.clip((sang(P, np.tile(nh, (4, 1))) + r.normal(0, .06)) * dam, 0, 1); k.them(slot, P, [(0, 1, 2), (0, 2, 3)], nh + (P - tam) / ban * .35, np.c_[s, np.full(4, 1 if la_hoa else sac), np.full(4, gio)], [(0, 0), (1, 0), (1, 1), (0, 1)])

def ong(k, diem, bk, m, mau_duoi, mau_tren, r, xoe=0):
    """Thân, cành: ống theo đường cong, gốc xoè rễ"""
    D = np.array(diem, float); n = len(D); T = np.gradient(D, axis=0); T /= np.linalg.norm(T, axis=1, keepdims=True); V, N, C = [], [], []; u0 = np.cross(T[0], (.3, 1, .1)); lech = r.random() * 6
    for i in range(n):
        u0 = u0 - T[i] * u0.dot(T[i]); u0 /= np.linalg.norm(u0); v0 = np.cross(T[i], u0); t = i / (n - 1)
        for j in range(m):
            a = j * 2 * np.pi / m; d = u0 * np.cos(a) + v0 * np.sin(a); q = bk[i] * (1 + .13 * np.sin(a * 3 + lech + t * 3) + (xoe * max(0, 1 - i / 1.6) * (.55 + .45 * np.cos(a * 5 + lech)) if xoe else 0))
            V.append(D[i] + d * q); N.append(d); C.append((mau_duoi * (1 - t) + mau_tren * t) * (.86 + .22 * (np.cos(a * 3 + lech + t * 3) * .5 + .5)))
    F = [f for i in range(n - 1) for j in range(m) for a, b, c, d in [(i * m + j, i * m + (j + 1) % m, (i + 1) * m + (j + 1) % m, (i + 1) * m + j)] for f in ((a, b, c), (a, c, d))]; k.them('VC', V, F, N, np.array(C))

def cong(a, b, vong, n):
    """Đường cong từ a tới b, phình về phía vong"""
    a, b, vong = (np.array(x, float) for x in (a, b, vong)); t = np.linspace(0, 1, n)[:, None]; g = (a + b) / 2 + vong; return a * (1 - t) ** 2 + g * 2 * t * (1 - t) + b * t * t
NAU, NAU2 = hx('#6b4429'), hx('#a8784a')

def cay(hat, cum_la, than, goc_chac, r_than, co, n_la, hoa=0, tham=1):
    """cum_la: [(x, y, z, rộng, cao)]; than: danh sách điểm gãy của thân; cành tự nối từ thân tới từng cụm"""
    r = np.random.default_rng(hat); k = Khoi(); T = np.array(than, float); n = 9; u = np.linspace(0, len(T) - 1, n); D = np.stack([np.interp(u, range(len(T)), T[:, j]) for j in range(3)], 1)
    for _ in range(2): D[1:-1] = (D[:-2] + D[1:-1] * 2 + D[2:]) / 4
    bk = r_than * (1 - .52 * np.linspace(0, 1, n) ** .8); ong(k, D, bk, 9, NAU * .92, NAU2 * .95, r, xoe=goc_chac)
    lo, hi = min(c[2] - c[4] for c in cum_la), max(c[2] + c[4] for c in cum_la)
    # Rễ bám cát, ngọn tán vươn lệch theo gió. Dùng chung hai vật liệu thân và lá.
    for theta in np.arange(5)*1.257+r.uniform(0,1):
        side = np.array([np.cos(theta),np.sin(theta),0])
        end = side*r.uniform(.68,.98) - [0,0,.14]
        ong(k,[D[2],side*.33+[0,0,.14],end], [.137,.126,.028],5,NAU2*.72,NAU*.76,r)
    for i, (x, y, z, R, H) in enumerate(cum_la):
        j = min(n-2,max(3,np.searchsorted(D[:,2],z-H*1.6)-1))
        a = D[j]
        g = np.array([x,y,z-.15*H])
        d = g-a
        lateral = np.array([-d[1],d[0],0])
        lateral /= max(.25,np.linalg.norm(lateral))
        branch = cong(a,g,d*[.17,.17,0]+lateral*.19-[0,0,.31],5)
        ong(k,branch,bk[j]*np.array([.79,.65,.52,.35,.14]),6,NAU*.84,NAU2,r)
        tone = r.uniform(.03,.73)
        gust = nhoe(0,hi,z)*.83+.09
        scale = co*(R/1.2)**.5
        # Cụm chính hình đĩa rộng, hai cụm phụ thấp hơn ở hai bên.
        cum(k,r,(x,y,z),(R*1.16,R*1.09,H*.95),int(.74*n_la*R),scale,
            tone,(lo,hi),gust,hoa*.8)
        for side in (-1,1):
            off = lateral*side*.89*R + np.array([.31*R,.07,r.uniform(-.57,-.16)*H])
            center = np.array([x,y,z])+off
            fork = cong(branch[2],center,(.06,0,-.26),3)
            ong(k,fork,[.073,.053,.017],5,NAU,NAU2*.84,r)
            cum(k,r,center,(R*.76,R*.68,H*.62),24,scale*.8,
                np.clip(tone+r.uniform(-.21,.21),0,.8),(lo,hi),gust,hoa)
    return k

def cay_nho(hat, n=14):
    """Cây cho sa bàn: cao 1 đơn vị, ba cụm lá, vài chục mặt"""
    r = np.random.default_rng(hat); k = Khoi(); ong(k, cong((0, 0, -.05), (.05, .02, .55), (.08, 0, 0), 4), [.075, .05, .042, .03], 5, NAU, NAU2, r); s = r.uniform(0, .8)
    for x, y, z, R, H in ((0, .02, .74, .34, .27), (.24, -.08, .52, .25, .19), (-.24, .1, .5, .24, .18)): cum(k, r, (x, y, z), (R, R, H), n, .17, min(.8, s + r.uniform(0, .1)), (.3, 1), 0, slot='LA_NHO')
    return k

def anh_la(n=512):
    """Một chùm lá: trắng đen là độ sáng từng lá, kênh trong suốt là dáng lá"""
    r = np.random.default_rng(5); q = 2; N = n * q; y, x = np.mgrid[0:N, 0:N] / N * 2 - 1; mau = np.full((N, N), .8); al = np.zeros((N, N))
    ds = [(a + r.normal(0, .16), d) for d, m in ((.70, 19), (.50, 14), (.29, 9), (.08, 4)) for a in np.arange(m) * 2 * np.pi / m + r.random() * 6]
    for a, d in ds:
        L, W = r.uniform(.17, .23), r.uniform(.082, .108); cx, cy = np.cos(a) * d, np.sin(a) * d; h = a + r.normal(0, .6); X, Y = x - cx, y - cy; u = (X * np.cos(h) + Y * np.sin(h)) / L; v = (-X * np.sin(h) + Y * np.cos(h)) / W
        be = np.where(np.abs(u) < 1, (1 - np.abs(u) ** 1.7) * (1 - .22 * u), -1); m = np.abs(v) < be; s = r.uniform(.74, 1); g = s * (1 + .1 * np.sign(v) * nhoe(0, .1, np.abs(v)) + .07 * u); g = np.where(np.abs(v) < .07, g * 1.06, g); vien = nhoe(0, .3, be - np.abs(v)); mau = np.where(m, g * (.84 + .16 * vien), mau); al = np.maximum(al, m)
    gop = lambda a: a.reshape(n, q, n, q).mean((1, 3)); m, a = gop(mau * al), gop(al); m = np.where(a > .01, m / np.maximum(a, .01), .8); return np.clip(np.stack([m, m, m, a], 2)[::-1], 0, 1)

if __name__ == '__main__':
    if "1B" not in sys.argv: ghi_png(ART + 'Textures/T_La.png', anh_la())
    # Cụm: (x, y, cao, rộng, dày). Thân: các điểm gãy từ gốc lên
    # Phong ba: tán xoè rộng như ô, thân cong ngả theo gió
    xuat(ART + 'Models/CayPhongBa.fbx', {'CayPhongBa': cay(11, [(.55, 0, 4.45, 1.3, .92), (2.15, .5, 3.55, 1.05, .7), (-1.15, .95, 3.75, 1.1, .74), (.5, -1.65, 3.4, 1.05, .68), (-1.75, -.75, 2.85, .9, .56), (1.5, 1.85, 2.8, .85, .55)], [(0, 0, -.35), (-.08, 0, .4), (.5, .1, 1.3), (.2, .05, 2.4), (.55, 0, 3.7)], .7, .27, .33, 92)})
    xuat(ART + 'Models/CayPhongBa2.fbx', {'CayPhongBa2': cay(23, [(-1.0, .1, 4.0, 1.2, .88), (.85, -.4, 3.4, 1.1, .72), (-2.45, -.35, 2.95, .95, .6), (.0, 1.45, 2.85, .95, .6), (2.1, .35, 2.4, .75, .5)], [(0, 0, -.35), (.08, 0, .4), (-.65, .05, 1.2), (-.3, .1, 2.2), (-.95, .1, 3.2)], .75, .29, .33, 92)})
    # Bàng vuông: cao hơn, tán xếp tầng, lấm tấm hoa hồng nhạt
    xuat(ART + 'Models/CayBangVuong.fbx', {'CayBangVuong': cay(37, [(.1, .05, 5.65, 1.15, .92), (1.5, .4, 4.65, 1.1, .76), (-1.35, -.45, 4.55, 1.1, .76), (.2, 1.55, 3.95, 1.0, .66), (.1, -1.65, 3.75, 1.0, .68), (2.0, -.9, 3.2, .82, .54), (-1.95, .85, 3.05, .82, .54)], [(0, 0, -.35), (.1, 0, .8), (-.28, .05, 2.0), (.22, 0, 3.3), (.1, .05, 4.9)], .8, .3, .33, 88, hoa=.12)})
    if "1B" not in sys.argv: xuat(ART + 'Models/CayNho.fbx', {'CayNho': cay_nho(3)})     # công trình trồng cây trên sa bàn
