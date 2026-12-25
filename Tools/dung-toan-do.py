# Vẽ tấm Đại Nam Nhất Thống Toàn Đồ (lược đồ minh họa của bản web, giữ nguyên hình và chữ) lên giấy cũ: màu nước, đường bờ khắc nét, núi, bãi cát chấm, thuyền.
# Ra hai ảnh: T_ToanDo (hai khoảng trống ngoài biển) và T_ToanDoXong (đã có hai cái tên). Dùng cho tấm bản đồ trải trên ghe lẫn bảng ghép.
# Chạy: blender -b --factory-startup -P Tools/dung-toan-do.py
import os, sys, math
import bpy, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from giay import *
K = 2.5; W, H = int(720 * K), int(460 * K); DAT, MUC, BIEN = '#e3bd7c', '#5e3d22', '#2f7f80'
BO = "M12 12H238l-12 14-20 3-8 9-19 5-12 15-24 10-13 18-12 6 12 15 13 4 17 26 11 1 15 17 28 7 13 13 24 6 8 14 9 3-3 9 10 30-4 11 8 9-6 12 3 15-12 10-6 19-18 8-7 12-29 6-12 13-10 2-20 25-11 1-8 19-34 20-19-5 4-27-18-4-13-14-51-4Z"
NUI = [(26, 24, 1.3), (72, 45, 1), (40, 64, .87), (67, 91, .67), (82, 113, .93), (100, 140, 1.3), (143, 155, 1), (126, 177, 1.45), (172, 194, .98), (158, 213, 1.6), (202, 239, 1.1), (152, 243, 1), (182, 266, 1.1), (142, 282, 1.3), (119, 299, .78), (195, 302, .7)]
BAI = [(334, 137, 1), (368, 118, .8), (392, 131, .54), (368, 239, .64), (390, 273, .98), (373, 300, .58), (425, 303, 1), (410, 330, .8), (452, 346, .81), (194, 408, .69), (56, 380, .65)]
g = Giay(W, H, '#efd9a6', 11); r = g.r
def P(ds, x=0, y=0, k=1, q=0):
    c, s = math.cos(math.radians(q)), math.sin(math.radians(q)); return [((x + k * (a * c - b * s)) * K, (y + k * (a * s + b * c)) * K) for a, b in ds]
def net(d, mau, day=1.6, mo=1, run=.5, **o):
    for ds, kin in duong(d): g.net(P(ds + ds[:1] if kin else ds, **o), day * K / 2, mau, mo, run)
def to(d, mau, mo=1, **o): g.to_nhieu([P(ds, **o) for ds, _ in duong(d)], mau, mo)

# Biển màu nước: đậm ở mép bờ, loãng dần ra khơi, loang theo từng vệt cọ
bo = duong(BO)[0][0]; phu, y0, y1, x0, x1 = g.hinh([P(bo)]); dat = np.zeros((H, W)); dat[y0:y1, x0:x1] = phu; bien = 1 - dat
khung = np.zeros((H, W)); khung[int(12 * K):int(448 * K), int(12 * K):int(708 * K)] = 1; khung = nhoe(khung, 3)   # ngoài khung son là giấy trơn
co = sum(a * nhoe(r.normal(0, 1, (H, W)), n) * n for a, n in ((.55, 22), (.35, 60), (.10, 6))); co = np.clip(.5 + co * .55, 0, 1); gan = nhoe(dat, 34)
def phet(k, mau): g._to(np.clip(k, 0, 1) * khung, mau, 0, H, 0, W)
phet(bien * (.42 + .22 * co), '#6fb3a8'); phet(bien * np.clip(gan * 1.5, 0, .75) * (.7 + .5 * co), BIEN); phet(bien * np.clip((co - .62) * 1.4, 0, .4), '#d8eadb')
for k, m in enumerate((.40, .27, .16)): phet(bien * np.exp(-((nhoe(dat, 9 + 7 * k) - m * .6) / (.05 - .008 * k)) ** 2) * (.42 - .1 * k), '#1d5c60')   # nét khắc chạy song song bờ
# Đất: vàng son, sẫm ở mép, xanh rêu theo dãy núi
trong = nhoe(bien, 16); phet(dat * .88, DAT); phet(dat * np.clip(trong * 1.7, 0, .6), '#b98247'); phet(dat * np.clip((co - .45) * .9, 0, .3), '#f3dca8'); rung = np.zeros((H, W))
for x, y, k in NUI: yy, xx = np.mgrid[0:H, 0:W]; rung = np.maximum(rung, np.exp(-(((xx / K - x - 24 * k) / (30 * k)) ** 2 + ((yy / K - y - 18 * k) / (22 * k)) ** 2)))
phet(dat * rung * (.35 + .25 * co), '#7f9a63'); net(BO, '#5e3d22', 3.4, .95); net("M70 35Q99 51 113 49T145 69M36 306Q98 301 108 337T153 378M118 349l-11 21-12 13m15-44-17-3-16 11m54 18-8 38", '#3c8184', 3.2, .9)
# Sóng nhỏ, chừa chỗ hai khoảng trống và các hình
trong2 = lambda x, y: (x > 470 and 100 < y < 175) or (x > 490 and 268 < y < 340) or (575 < x and 335 < y) or (300 < x < 400 and 145 < y < 240) or (x > 370 and y < 45) or (x < 240 and y > 405)
for j in range(11):
    for i in range(12):
        x, y = 246 + i * 40 + (j % 2) * 19 + r.normal(0, 3), 24 + j * 40 + r.normal(0, 3)
        if x < 690 and not trong2(x, y) and dat[min(H - 1, int(y * K)), min(W - 1, int(x * K))] == 0: net("M0 0q9-8 19 0t19 0m-26 7q6-5 13 0", '#1d5c60', 1.5, .42, .4, x=x - 19, y=y, k=.8)
for x, y, k in NUI:
    o = dict(x=x, y=y, k=k); to("M0 28Q8 24 15 10L20 8 24 1 33 9 35 16 49 28Z", '#6d9068', .95, **o); to("M2 28L16 14 21 13 24 3 24 18 20 16 18 22 11 24 9 28Z", '#cfd0a0', .9, **o); to("M30 12L33 9 35 16 49 28 38 28 32 20Z", '#46664c', .55, **o)
    net("M0 28Q8 24 15 10L20 8 24 1 33 9 35 16 49 28", '#34503d', 2, .95, .4, **o); net("M25 10l4 8 6 6m-10-6 3 6m3-11 4 7m-26 10h21m-8 3h24", '#34503d', 1.5, .8, .3, **o)
for x, y, k in BAI:   # cồn cát: nền cát, chấm cát, vành sóng
    o = dict(x=x, y=y, k=k); to("M0 6Q6-3 13 2L21 7 5 9Z M29 13l7-4 8 5-9 2Z", '#f7d791', 1, **o); net("M0 6Q6-3 13 2L21 7 5 9Z M29 13l7-4 8 5-9 2Z", '#2b5f5a', 1.7, .95, .3, **o); net("M-7 10q13 10 28 2m5 7q8 6 19 0", '#1d5c60', 1.7, .8, .3, **o)
    for _ in range(14): a = r.uniform(0, 6.28); d = r.uniform(.7, 1.2); q = P([(18 + 27 * d * math.cos(a), 7 + 13 * d * math.sin(a))], **o)[0]; g.vong(*q, r.uniform(1, 2), 1.6, '#8a5a2c', .55, 6)
for x, y, a, b, q in ((373, 136, 53, 32, -22), (418, 306, 49, 78, -43)):
    for i in range(44): t = [k * math.pi * 2 / 44 for k in (i, i + .28, i + .55)]; g.net(P([(math.cos(k) * a, math.sin(k) * b) for k in t], x, y, 1, q), 4.2, '#8d3524', .8, .3)
net("M418 135h55m-18 169h62", '#8d3524', 2.4, .9)
hoa = dict(x=630, y=387); g.vong(630 * K, 387 * K, 32 * K, 4, '#75432d', .9); g.vong(630 * K, 387 * K, 27 * K, 2, '#75432d', .6)
for i in range(8): o = dict(hoa, k=1 if i % 2 == 0 else .7, q=45 * i); to("M0-40L6-6 0 0-6-6Z", '#a5472d', 1, **o); to("M0-40L0 0-6-6Z", '#f6da9f', 1, **o); net("M0-40L6-6 0 0-6-6Z", '#6b2d1a', 1.2, .8, .2, **o)
g.to(P([(4 * math.cos(k * .4), 4 * math.sin(k * .4)) for k in range(16)], 630, 387), '#59361d')
t = dict(x=316, y=198); to("M0 21q38 9 80-4L65 30 16 32Z", '#9c5835', 1, **t); to("M16 32L65 30 68 27 12 29Z", '#6e3b22', .8, **t); net("M0 21q38 9 80-4L65 30 16 32Z", '#4e301c', 2, 1, .3, **t); net("M31 23v-58m21 56v-42", '#4e301c', 2.2, 1, .2, **t)
for d in ("M30-32Q13-20 9 15L30 13ZM52-20Q40-10 36 15L52 12Z",): to(d, '#fbe3ae', 1, **t); net(d, '#4e301c', 1.8, 1, .3, **t)
net("M27-24Q17-14 15 14M24-18L29-16M50-12Q43-4 41 14", '#b98247', 1.3, .7, .2, **t); to("M31-35l-17 3 17 4Z", '#b83a26', 1, **t); net("M10 37h52m-20 4h33m-60 4h22", '#f3efd6', 2.4, .85, .3, **t); g.to(P([(5.5 * math.cos(k * .4), 5.5 * math.sin(k * .4)) for k in range(16)], 253, 195), '#a22b1a'); g.vong(253 * K, 195 * K, 5.5 * K, 2, '#4e1a10', .9)
# Khung son hai nét, góc gấp hoa
for d, m in ((10, 7), (17, 2.6)): g.net(P([(d, d), (720 - d, d), (720 - d, 460 - d), (d, 460 - d), (d, d)]), m, '#8b3b22', .92, .5)
for x, y, q in ((17, 17, 0), (703, 17, 90), (703, 443, 180), (17, 443, 270)): net("M0 22Q10 20 11 11Q20 10 22 0M0 13Q5 12 6 6Q12 5 13 0", '#8b3b22', 2, .85, .2, x=x, y=y, q=q)
# Chữ
g.chu(549 * K, 47 * K, 'Đại Nam Nhất Thống Toàn Đồ', 23.5 * K, '#6b2413', .96, neo='CENTER')
for i, c in enumerate(('Đ', 'Ạ', 'I', '', 'N', 'A', 'M')): g.chu(36.5 * K, (152 + i * 13.5) * K, c, 14 * K, '#6b2413', .92, neo='CENTER')
def nhan(x, y, ten, w):
    g.to(P([(-3, -11), (w, -11), (w + 3, -8), (w + 3, 2), (w, 5), (-3, 5), (-6, 2), (-6, -8)], x, y), '#f6e3b4', .9); g.net(P([(-3, -11), (w, -11), (w + 3, -8), (w + 3, 2), (w, 5), (-3, 5), (-6, 2), (-6, -8), (-3, -11)], x, y), 1.8, '#8b3b22', .7, .3); g.chu(x * K, y * K, ten, 12.5 * K, '#4e301c')
nhan(214, 198, 'Huế', 26); nhan(146, 329, 'Gia Định', 52)
g.chu(37 * K, 432 * K, 'Lược đồ minh họa · Khoảng năm 1838', 9.4 * K, '#4e301c', .9, phong='Lora-Regular')
# Nếp gấp, vệt ố
for x in (180, 360, 540): g.net(P([(x, 0), (x, 460)]), 9, '#fff3cf', .22); g.net(P([(x + 2.4, 0), (x + 2.4, 460)]), 6, '#7a552c', .22)
g.net(P([(0, 231), (720, 231)]), 9, '#fff3cf', .2); g.net(P([(0, 233), (720, 233)]), 6, '#7a552c', .2); g.vong(520 * K, 214 * K, 24 * K, 7, '#a9763d', .16)
g.luu('T_ToanDo')
# Hai cái tên: thẻ giấy sáng viền son dán lên khoảng trống, đúng chỗ ô ghép (phần trăm theo khung bản đồ)
for ten, x, y in (('Hoàng Sa', .76, .30), ('Vạn Lý Trường Sa', .80, .66)):
    x, y = x * 720, y * 460; w, h = 81, 23; hop = lambda a, m=0: P([(-w + a, -h + m), (w - a, -h + m), (w - m, -h + a), (w - m, h - a), (w - a, h - m), (-w + a, h - m), (-w + m, h - a), (-w + m, -h + a)], x, y)
    g.to([(a + 5, b + 7) for a, b in hop(5)], '#4a2d17', .28); g.to(hop(5), '#fbeabb'); g.net((q := hop(5)) + q[:1], 6, '#9d2f1c', 1, .3); g.net((q := hop(6, 4)) + q[:1], 2, '#9d2f1c', .8, .2); g.chu(x * K, (y + 7.6) * K, ten, 21 * K if len(ten) < 10 else 17.4 * K, '#8a2313', 1, neo='CENTER')
g.luu('T_ToanDoXong'); print('[toan-do]', W, H)
