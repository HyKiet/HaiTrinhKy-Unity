# Dựng NPC Đại diện phản biện: người đàn ông trung niên, tóc hoa râm chải ngược, vest ba mảnh xám than, cà vạt đen, khăn túi trắng (theo chân dung UI/Web/ban-than/phan-bien-calm.png).
# Chạy: blender -b --factory-startup -P Tools/dung-phan-bien.py -- [--anh]     (--anh: chỉ chụp thử vào Screenshots/, không ghi FBX)
import os, sys, math
import bpy, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from khoi_min import *
GOC = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'); anh = '--anh' in sys.argv
bpy.ops.wm.read_factory_settings(use_empty=True)
# Bộ xương giống hệt Thực tập sinh (Tools/dung-hinh-tam.py) nên dùng chung được dáng của NpcPose
X = {'Hips': ((0, 0, .818), (0, 0, .965), None), 'Spine': ((0, 0, .965), (0, 0, 1.33), 'Hips'), 'Neck': ((0, 0, 1.33), (0, 0, 1.434), 'Spine'), 'Head': ((0, 0, 1.434), (0, 0, 1.7), 'Neck')}
for s, b in ((-1, 'R'), (1, 'L')):
    vai, kh, co, tay, hong, goi, mat = (s * .2, 0, 1.285), (s * .256, 0, 1.03), (s * .276, -.05, .79), (s * .28, -.07, .71), (s * .095, 0, .86), (s * .108, -.012, .47), (s * .115, .012, .085)
    X |= {'Upper' + b: (vai, kh, 'Spine'), 'Fore' + b: (kh, co, 'Upper' + b), 'Hand' + b: (co, tay, 'Fore' + b), 'Thigh' + b: (hong, goi, 'Hips'), 'Shin' + b: (goi, mat, 'Thigh' + b), 'Foot' + b: (mat, (s * .115, -.15, .04), 'Shin' + b)}
a = bpy.data.armatures.new('BoXuong'); khung = bpy.data.objects.new('BoXuong', a); bpy.context.collection.objects.link(khung); bpy.context.view_layer.objects.active = khung; bpy.ops.object.mode_set(mode='EDIT')
for n, (h, t, p) in X.items():
    e = a.edit_bones.new(n); e.head, e.tail = h, t
    if p: e.parent = a.edit_bones[p]
bpy.ops.object.mode_set(mode='OBJECT')
def chuyen(tren, duoi, z0, z1): return lambda v: (lambda k: {tren: k, duoi: 1 - k})(np.clip((v[:, 2] - z0) / (z1 - z0), 0, 1))
N = Nguoi(); VEST, VEST2, SOMI, CAVAT, GILE, DA = '#4a4b57', '#3b3c48', '#f4f0e8', '#24242b', '#6a5d50', '#dba47c'

# ───────── Đầu ─────────
C = A(0, -.004, 1.556); H = lambda *x: tuple(A(*x) + C)
def dau(p):
    q = doi(p); d = bau(q, H(0, .02, .036), (.099, .116, .108)); d = gop(d, bau(q, H(0, -.022, -.026), (.08, .084, .106)), .04); d = gop(d, bau(q, H(0, -.034, -.088), (.054, .058, .04)), .05); d = gop(d, bau(q, H(.046, -.002, -.066), (.024, .038, .032)), .04)      # hộp sọ, mặt, hàm, góc hàm
    d = gop(d, bau(q, H(0, -.084, -.121), (.027, .02, .019)), .035); d = gop(d, bau(q, H(.055, -.071, -.018), (.026, .024, .02)), .035); d = gop(d, ong(q, H(.012, -.1, .034), H(.06, -.079, .034), .009, .009), .026)       # cằm, gò má, gờ mày
    d = bot(d, bau(q, H(.036, -.112, .008), (.025, .02, .0135)), .018); d = gop(d, ong(q, H(0, -.1, .022), H(0, -.1225, -.026), .0085, .0125), .014); d = gop(d, bau(q, H(.0115, -.108, -.031), (.0085, .011, .0075)), .008); d = bot(d, bau(q, H(.0065, -.116, -.0405), (.0035, .006, .003)), .003)   # hốc mắt, mũi
    d = gop(d, ong(q, H(0, -.0995, -.064), H(.028, -.0885, -.0595), .0058, .0025), .008); d = gop(d, ong(q, H(0, -.0985, -.074), H(.022, -.09, -.0685), .0072, .003), .009);   # môi
    d = bot(d, day(q, [(H(.02, -.111, -.03), .004), (H(.034, -.101, -.046), .0045), (H(.043, -.089, -.062), .002)]), .016); d = bot(d, bau(q, H(0, -.113, -.094), (.022, .012, .006)), .014)      # nếp cười, dưới môi
    t = bau(q, H(.103, .012, .0), (.0105, .022, .033)); t = bot(t, bau(q, H(.114, .004, .004), (.007, .012, .02)), .006); d = gop(d, t, .008); return gop(d, day(p, [((0, .016, 1.3), .052), ((0, .012, 1.44), .047), ((0, .018, 1.5), .05)]), .03)
def mau_da(v, n):
    q = np.abs(v[:, 0]); r = v - C; c = np.tile(hx(DA), (len(v), 1)); do = hx('#c9694f')
    def to(m, k): nonlocal c; k = np.clip(k, 0, 1)[:, None]; c = c * (1 - k) + (hx(m) if isinstance(m, str) else m) * k
    g = lambda x, y, z, s: np.exp(-((q - x) ** 2 + (r[:, 1] - y) ** 2 + (r[:, 2] - z) ** 2) / s ** 2)
    to(do, .38 * g(.058, -.08, -.03, .026)); to(do, .4 * g(0, -.128, -.028, .015)); to(do, .4 * g(.108, .01, 0, .03)); to('#b8674f', .85 * np.exp(-((q / .027) ** 4 + ((r[:, 2] + .0685 - q * .2) / .0085) ** 4)) * (r[:, 1] < -.08)); to('#a8765a', .42 * np.exp(-((r[:, 2] + .1) / .028) ** 2) * (r[:, 1] < -.03) * (q < .06)); to('#b27a5a', .5 * g(.036, -.095, .008, .022)); to('#ffd6ac', .35 * g(0, -.1, .07, .05)); return c
N.them(dau, (-.135, -.15, 1.33), (.135, .15, 1.73), .0034, mau_da, chuyen('Head', 'Neck', 1.41, 1.46), 5200, ao=.02, toi=.1)
N.them(lambda p: day(doi(p), [(H(0, -.1052, -.0692), .0017), (H(.012, -.1035, -.0689), .0016), (H(.023, -.0965, -.0664), .0014), (H(.0325, -.0868, -.0605), .0008)], .001), H(-.04, -.112, -.08), H(.04, -.08, -.05), .0012, '#6e3428', 'Head', 500, toi=0)   # đường môi, khóe hơi nhếch
for s in (-1, 1):   # mắt: lòng trắng, tròng nâu, đốm sáng, mí trên, bọng dưới
    M = lambda x, y, z: H(s * x, y, z)
    N.them(lambda p: bau(p, M(.0365, -.0865, .008), (.0165, .0135, .0118)), M(.0365 - s * .019, -.104, -.006), M(.0365 + s * .019, -.07, .022), .0019, '#fbf5ea', 'Head', 420, toi=0) if s > 0 else N.them(lambda p: bau(p, M(.0365, -.0865, .008), (.0165, .0135, .0118)), H(-.0555, -.104, -.006), H(-.0175, -.07, .022), .0019, '#fbf5ea', 'Head', 420, toi=0)
    for r, y, m in ((.0078, -.0972, '#5a3520'), (.0042, -.0995, '#170d08')): N.them(lambda p: bau(p, M(.0358, y, .0075), (r, .0034, r)), tuple(A(*M(.0358, y, .0075)) - .011), tuple(A(*M(.0358, y, .0075)) + .011), .0013, m, 'Head', 220, toi=0)
    N.them(lambda p: bau(p, M(.0358 - s * .0028, -.1032, .0105), (.0019, .0012, .0019)), tuple(A(*M(.0358 - s * .0028, -.1032, .0105)) - .0035), tuple(A(*M(.0358 - s * .0028, -.1032, .0105)) + .0035), .0007, '#ffffff', 'Head', 60, toi=0, slot='SANG')
    lo, hi = np.minimum(M(.014, 0, 0), M(.062, 0, 0)), np.maximum(M(.014, 0, 0), M(.062, 0, 0)); B = lambda z0, z1: ((lo[0], C[1] - .125, C[2] + z0), (hi[0], C[1] - .06, C[2] + z1))
    N.them(lambda p: day(p, [(M(.0195, -.0945, .0095), .0021), (M(.028, -.1, .0172), .0036), (M(.038, -.0995, .0192), .004), (M(.048, -.0925, .0155), .0034), (M(.0555, -.084, .0085), .002)], .003), *B(-.002, .03), .0017, DA, 'Head', 500, toi=.2)
    N.them(lambda p: day(p, [(M(.0205, -.0965, .0088), .0009), (M(.029, -.1022, .0148), .0015), (M(.038, -.1018, .0166), .0017), (M(.0475, -.0952, .0132), .0016), (M(.056, -.0855, .007), .001)], .001), *B(-.002, .03), .0011, '#2a1a14', 'Head', 400, toi=0)
    N.them(lambda p: day(p, [(M(.024, -.0965, .0005), .0016), (M(.036, -.0992, -.0035), .0024), (M(.049, -.0905, -.0005), .0016)], .002), *B(-.012, .008), .0015, '#cf9670', 'Head', 260, toi=0)
    N.them(lambda p: day(p, [(M(.0145, -.1105, .0365), .0036), (M(.027, -.1105, .0405), .005), (M(.043, -.1025, .0425), .0046), (M(.0605, -.0855, .0335), .002)], .004), (lo[0] - .004, C[1] - .125, C[2] + .02), (hi[0] + .004, C[1] - .07, C[2] + .055), .002, '#4b4644', 'Head', 500, toi=0)
# Tóc hoa râm chải ngược: một khối ôm sọ, rãnh lược chạy từ trán ra gáy, mái hơi bồng, hai bên thái dương sáng hơn
def ranh(r): g = np.arctan2(r[..., 0], r[..., 2] + .03); return g * 7.5 + .5 * np.sin(r[..., 1] * 34 + g * 3) + .35 * np.sin(g * 17)
def toc(p):
    r = p - C; q = doi(p) - C; d = bau(p, H(0, .024, .036), (.106, .124, .119)); d = gop(d, bau(p, H(.012, -.052, .118), (.076, .06, .04)), .05); d = gop(d, bau(p, H(0, .1, -.02), (.066, .034, .06)), .04)
    d = d - .0052 * np.abs(np.sin(ranh(r))) ** .7 * np.clip((r[..., 1] + .13) / .05, 0, 1); y = q[..., 1]
    chan = np.interp(y, [-.12, -.092, -.07, -.05, -.04, -.03, -.018, .036, .046, .07, .13], [.096, .09, .078, .04, -.016, -.02, .034, .036, -.02, -.075, -.09]) + .012 * np.exp(-((q[..., 0] - .058) / .02) ** 2) * (y < -.05) - .006 * np.exp(-(r[..., 0] / .02) ** 2) * (y < -.07); return giao(d, (chan - q[..., 2]) * .75, .014)
def mau_toc(v, n):
    r = v - C; k = np.abs(np.sin(ranh(r))) ** 1.2; ben = np.clip((np.abs(r[:, 0]) - .05) / .05, 0, 1) * np.clip((.075 - r[:, 2]) / .06, 0, 1); v1 = (.5 + .5 * np.sin(ranh(r) * .5 + 1.3)); m = np.clip(.1 + .62 * k * v1 + .55 * ben, 0, 1)[:, None]; return hx('#4a4543') * (1 - m) + hx('#e2ddd3') * m
N.them(toc, (-.14, -.15, 1.42), (.14, .18, 1.74), .0034, mau_toc, 'Head', 4600, ao=.008, toi=.12)

# ───────── Thân ─────────
TH = [(.74, .172, .122, .008), (.84, .168, .12, .006), (.97, .149, .108, .002), (1.1, .167, .118, -.002), (1.2, .184, .122, 0), (1.275, .178, .112, .006), (1.33, .118, .088, .012), (1.375, .066, .066, .014)]
def than(p, d=0): return gop(vong(p, TH), bau(doi(p), (.145, .006, 1.262), (.074, .064, .046)), .06) - d
mo = lambda z: np.interp(z, [1.0, 1.06, 1.2, 1.3, 1.4], [0, .02, .066, .078, .06])
def ao(p):
    q = doi(p); d = than(p, .019); d = bot(d, np.maximum(q[..., 0] - mo(p[..., 2]), np.maximum(p[..., 1] + .02, 1.0 - p[..., 2])), .006); d = bot(d, vong(p, [(1.33, .056, .06, .008), (1.45, .075, .08, .0)]), .008)
    d = bot(d, np.maximum(q[..., 0] - np.interp(p[..., 2], [.7, .8, .99, 1.0], [.05, .024, .003, 0]), np.maximum(p[..., 1] + .03, p[..., 2] - 1.0)), .006); return bot(d, np.maximum(np.abs(p[..., 0]) - .0015, np.maximum(-p[..., 1], p[..., 2] - .93)), .004)     # xẻ tà sau
hong = chuyen('Spine', 'Hips', .9, 1.02)
def mau_vest(v, n): k = .5 + .5 * np.sin(v[:, 0] * 520); c = np.tile(hx(VEST), (len(v), 1)); return c * (1 + .035 * k)[:, None]
N.them(ao, (-.25, -.16, .72), (.25, .16, 1.42), .0065, mau_vest, hong, 4200, ao=.03, toi=.2)
than_y = lambda z: float(np.interp(z, [t[0] for t in TH], [t[3] - t[2] for t in TH]))
def lop(f, day_, ds, bo=.006): return lambda p: giao(giao(f(p, day_), -f(p, day_ - .02), .002), da_giac(doi(p), ds) , bo)
truoc = lambda g: lambda p: np.maximum(g(p), p[..., 1] - .0)
VE = [(.004, 1.005), (.03, 1.05), (.1, 1.18), (.128, 1.236), (.092, 1.248), (.104, 1.272), (.086, 1.335), (.068, 1.352), (.06, 1.33), (.062, 1.2), (.018, 1.06)]     # ve áo có khuyết
N.them(truoc(lop(than, .0285, VE)), (-.15, -.17, .98), (.15, .01, 1.34), .0042, VEST2, 'Spine', 1500, ao=.012, toi=.1)
N.them(lambda p: gop(giao(vong(p, [(1.285, .1, .094, .016), (1.33, .083, .083, .014), (1.385, .066, .068, .012)]) - .006, np.maximum(-(vong(p, [(1.2, .09, .084, .016), (1.33, .073, .073, .014), (1.42, .058, .06, .012)])), -(p[..., 1] + .052)), .006), 9 + 0 * p[..., 0], 0), (-.13, -.09, 1.27), (.13, .13, 1.4), .0045, VEST2, 'Spine', 700, ao=.012, toi=.1)     # cổ sau
N.them(truoc(lambda p: giao(than(p, .002), da_giac(doi(p), [(0, .98), (.03, 1.0), (.09, 1.2), (.1, 1.33), (0, 1.37)]), .004)), (-.12, -.15, .97), (.12, .01, 1.38), .006, SOMI, 'Spine', 900, toi=.12)
GL = [(0, .86), (.1, .86), (.105, 1.2), (.078, 1.3), (.062, 1.27), (0, 1.085)]
N.them(truoc(lambda p: giao(giao(than(p, .0135), -than(p, .001), .001), da_giac(doi(p), GL), .004)), (-.12, -.16, .85), (.12, .01, 1.31), .005, GILE, 'Spine', 900, ao=.012, toi=.1)     # áo gi-lê
for z in (1.055, 1.01): N.them(lambda p: bau(p, (0, than_y(z) - .0145, z), (.006, .004, .006)), (-.009, than_y(z) - .022, z - .009), (.009, than_y(z) - .006, z + .009), .0018, '#1c1b22', 'Spine', 120, toi=0)
CO = [(.001, 1.342), (.046, 1.388), (.068, 1.352), (.056, 1.277), (.012, 1.325)]
N.them(lambda p: np.maximum(gop(giao(vong(p, [(1.33, .066, .064, .008), (1.398, .059, .059, .005)]), -vong(p, [(1.3, .058, .056, .008), (1.44, .05, .05, .004)]), .003), 9 + 0 * p[..., 0], 0), -(ong(p, (0, -.09, 1.42), (0, -.09, 1.33), .016))), (-.09, -.09, 1.32), (.09, .09, 1.42), .004, SOMI, 'Neck', 600, ao=.01, toi=.08)
def canh(p): q = doi(p); y = np.interp(q[..., 2], [1.26, 1.32, 1.36, 1.4], [-.138, -.114, -.082, -.066]) + q[..., 0] ** 2 * 6; return giao(np.abs(q[..., 1] - y) - .0055, da_giac(q, CO), .004)
N.them(canh, (-.08, -.15, 1.25), (.08, -.02, 1.4), .0036, SOMI, 'Spine', 800, ao=.012, toi=.06)
CV = [(0, .99), (.03, 1.02), (.0275, 1.1), (.013, 1.3), (0, 1.31)]
def cv(p): y = than(p, 0); q = doi(p); return giao(np.maximum(y - .0095, -(y + .004)), da_giac(q, CV), .006)
def mau_cv(v, n): k = ((v[:, 0] * .8 + v[:, 2]) * 46) % 1; return np.where((k < .2)[:, None], hx('#5a5a66'), hx(CAVAT))
N.them(truoc(cv), (-.05, -.16, .98), (.05, .0, 1.33), .0034, mau_cv, 'Spine', 900, ao=.012, toi=.1)
N.them(lambda p: gop(hop(p, (0, -.108, 1.318), (.0165, .013, .02), .008), bau(p, (0, -.11, 1.329), (.021, .012, .012)), .012), (-.03, -.135, 1.29), (.03, -.09, 1.355), .003, '#2e2e37', 'Spine', 500, ao=.01, toi=.15)
for z in (1.0, .925): N.them(lambda p: bau(p, (.012, -.131 if z > .95 else -.137, z), (.0085, .006, .0085)), (.0, -.147, z - .012), (.024, -.112, z + .012), .0022, '#1c1b22', hong, 180, toi=0)
N.them(truoc(lambda p: giao(giao(than(p, .026), -than(p, .0), .001), np.minimum(da_giac(doi(p), [(.07, .895), (.155, .905), (.155, .872), (.07, .862)]), 9), .006)), (-.17, -.16, .85), (.17, .01, .92), .004, VEST2, 'Hips', 900, ao=.01, toi=.1)
N.them(truoc(lambda p: giao(giao(than(p, .023), -than(p, .0), .001), da_giac(p, [(.093, 1.158), (.148, 1.168), (.148, 1.153), (.093, 1.143)]), .003)), (.08, -.16, 1.13), (.16, .01, 1.18), .003, VEST2, 'Spine', 300, ao=.01, toi=.1)
N.them(truoc(lambda p: giao(giao(than(p, .028), -than(p, .0), .001), da_giac(p, [(.1, 1.155), (.107, 1.187), (.118, 1.171), (.127, 1.193), (.137, 1.172), (.143, 1.164)]), .003)), (.09, -.16, 1.14), (.155, .01, 1.2), .0026, '#f6f3ec', 'Spine', 400, ao=.008, toi=.1)

# ───────── Tay, chân ─────────
for s, b in ((-1, 'R'), (1, 'L')):
    q = lambda x, y, z: (s * x, y, z); lo = lambda x0, x1, y0, y1, z0, z1: ((min(s * x0, s * x1), y0, z0), (max(s * x0, s * x1), y1, z1))
    def tay_ao(p):
        d = day(p, [(q(.176, .004, 1.256), .055), (q(.2, .003, 1.21), .058), (q(.224, .002, 1.13), .054), (q(.247, .0, 1.04), .049), (q(.262, -.02, .93), .046), (q(.273, -.044, .835), .044)]); d = np.maximum(d, -((p - A(*q(.274, -.046, .822))) @ (A(s * .07, -.2, -.96) * -1)))
        for z, x in ((1.045, .25), (1.01, .254), (.93, .262)): d = bot(d, ong(p, q(x + .06, -.05, z + .012), q(x - .05, -.06, z - .012), .008), .02)      # nếp gấp ở khuỷu và cổ tay
        return d
    N.them(tay_ao, *lo(.1, .34, -.11, .08, .81, 1.35), .006, mau_vest, chuyen('Upper' + b, 'Fore' + b, .99, 1.07), 1500, ao=.02, toi=.2)
    N.them(lambda p: giao(ong(p, q(.272, -.042, .84), q(.2765, -.052, .806), .0385), ((p - A(*q(.2765, -.052, .806))) @ A(s * .05, -.2, -.96)), .004), *lo(.22, .33, -.1, .01, .78, .88), .004, SOMI, 'Fore' + b, 500, ao=.01, toi=.05)
    def ban(p):
        d = gop(day(p, [(q(.275, -.05, .82), .021), (q(.277, -.056, .79), .021)]), bau(p, q(.279, -.062, .757), (.019, .035, .04)), .02)
        for i, (y, z, r) in enumerate(((-.09, .008, .0092), (-.072, .0, .0098), (-.053, .002, .0094), (-.036, .009, .0084))): d = gop(d, day(p, [(q(.279, y, .735 + z * .5), r + .001), (q(.274, y - .006, .705 + z), r), (q(.262, y - .008, .682 + z), r * .92), (q(.25, y - .006, .669 + z), r * .8)], .004), .008)
        return gop(d, day(p, [(q(.272, -.085, .775), .0115), (q(.262, -.108, .752), .0108), (q(.254, -.117, .726), .0088)], .004), .014)
    N.them(ban, *lo(.225, .315, -.14, -.01, .65, .83), .0032, lambda v, n: hx(DA) * (1 - .12 * np.clip((.7 - v[:, 2]) / .04, 0, 1))[:, None] * np.ones((len(v), 3)), 'Hand' + b, 1500, ao=.012, toi=.1)
    def quan(p):
        d = day(p, [(q(.082, .004, .86), .098), (q(.094, .0, .7), .088), (q(.106, -.008, .5), .074), (q(.112, .004, .28), .068), (q(.115, .008, .075), .064)]); d = gop(d, day(p, [(q(.1, -.088, .7), .002), (q(.108, -.077, .5), .002), (q(.114, -.055, .1), .002)]), .014); d = np.maximum(d, .062 - p[..., 2])
        for z in (.505, .47, .1): d = bot(d, ong(p, q(.03, .075 if z > .2 else -.075, z), q(.2, .07 if z > .2 else -.07, z + .02), .01), .025)
        return d
    N.them(quan, *lo(-.03, .21, -.12, .12, .05, .92), .0075, VEST2, chuyen('Thigh' + b, 'Shin' + b, .43, .52), 1300, ao=.03, toi=.25)
    def giay(p): d = gop(bau(p, q(.118, -.045, .038), (.047, .115, .04)), bau(p, q(.116, .035, .055), (.042, .05, .052)), .04); d = gop(d, bau(p, q(.119, -.115, .034), (.041, .058, .03)), .03); return np.maximum(d, .012 - p[..., 2])
    N.them(giay, *lo(.06, .175, -.19, .1, .0, .12), .005, lambda v, n: np.where((np.abs(v[:, 1] + .085) < .004)[:, None], hx('#1a100c'), hx('#3d231a')), 'Foot' + b, 800, ao=.02, toi=.2)
    N.them(lambda p: np.maximum(np.maximum(gop(bau(p, q(.118, -.06, .02), (.053, .12, .06)), bau(p, q(.116, .03, .02), (.046, .062, .06)), .04), p[..., 2] - .017), -p[..., 2]), *lo(.05, .185, -.195, .11, -.006, .03), .005, '#15100e', 'Foot' + b, 400, toi=0)
N.them(lambda p: vong(p, [(.78, .15, .108, .006), (.95, .14, .1, .003)]), (-.17, -.12, .76), (.17, .13, .97), .01, VEST2, 'Hips', 600, toi=.1)
o = N.xong('DaiDienPhanBien', khung); print('[phan-bien]', sum(len(p.vertices) - 2 for p in o.data.polygons), 'tam giác')

if anh:
    s = bpy.context.scene; s.render.engine = 'BLENDER_WORKBENCH'; s.display.shading.light = 'STUDIO'; s.display.shading.color_type = 'VERTEX'; s.display.shading.show_shadows = True; s.view_settings.view_transform = 'Standard'; s.world = bpy.data.worlds.new('w'); s.world.color = (.25, .35, .4)
    cam = bpy.data.objects.new('m', bpy.data.cameras.new('m')); s.collection.objects.link(cam); s.camera = cam; cam.data.type = 'ORTHO'; cam.data.clip_end = 100
    for i, (goc, tam, to, w, h) in enumerate(((0, .87, 1.85, 420, 760), (35, .87, 1.85, 420, 760), (0, 1.5, .56, 760, 760), (38, 1.5, .56, 760, 760), (90, 1.5, .56, 760, 760))):
        g = math.radians(goc); d = V((math.sin(g), -math.cos(g), .06)); c = V((0, 0, tam)); cam.location = c + d * 5; cam.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler(); cam.data.ortho_scale = to; s.render.resolution_x, s.render.resolution_y = w, h; s.render.filepath = os.path.join(GOC, 'Screenshots', f'phan_bien_{i}.png'); bpy.ops.render.render(write_still=True)
else: bpy.ops.export_scene.fbx(filepath=os.path.join(GOC, 'Assets', 'HaiTrinhKy', 'Art', 'Models', 'DaiDienPhanBien.fbx'), object_types={'MESH', 'ARMATURE'}, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', colors_type='LINEAR', bake_anim=False, add_leaf_bones=False)
