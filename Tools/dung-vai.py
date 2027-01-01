# Dựng người theo thời kỳ (góp ý C1 đến C4): Thủy thủ học việc và Cai thuyền của Đội Hoàng Sa theo ảnh bản chốt của chị Linh, Kỹ thuật viên khí tượng (người chơi ở chương 2), Đại diện phản biện (tóc tối, nét mặt trung tính, không gợi ra nước nào),
# và chân dung vẽ mực tô màu nước cho khung thoại. Đầu, bộ xương lấy từ dung-phan-bien.py; sơ mi, quần tây lấy từ dung-ky-thuat-vien.py.
# Chạy:  blender -b --factory-startup -P Tools/dung-vai.py -- hoc-viec [--anh thư_mục]      ghi FBX vào Art/Models (có --anh: chỉ chụp thử)
#        blender -b --factory-startup -P Tools/dung-vai.py -- hoc-viec calm --lop thư_mục    ghi các lớp ảnh chân dung cho Tools/ve-chan-dung.py
import os, sys, math
import bpy, numpy as np
D_ = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, D_); AR = sys.argv[sys.argv.index('--') + 1:]; VAI = AR[0]; VE = AR[1] if len(AR) > 1 and not AR[1].startswith('--') else 'calm'
_pb = open(os.path.join(D_, 'dung-phan-bien.py'), encoding='utf-8').read(); exec(compile(_pb.split('# ───────── Đầu ─────────')[0], 'dung-phan-bien.py', 'exec'))
V_ = {   # file trong game, da, thân, mũ, tóc, tuổi (0 trẻ, 1 đứng tuổi), màu áo, cổ tay, khăn, gấu áo, tóc mai, ria
    'hoc-viec':   dict(file='ThuyThuHocViec', da='#e2a877', than='xua', mu='non', gia=0, ao='#b09478', vien='#5a4032', khan='#5b3b2b', gau=.72, toc='#2a1c16', ria=0),
    'cai-thuyen': dict(file='CaiThuyen', da='#cf9263', than='xua', mu='non', gia=1, ao='#9a5a26', vien='#54371f', khan='#27518c', gau=.6, toc='#8d8a86', ria=0),
    'pham-huu-nhat': dict(file=None, da='#d59a6a', than='xua', mu='khan', gia=.45, ao='#2f3f63', vien='#1f2a45', khan='#b23428', gau=.66, toc='#211714', ria=0, khuat=True),   # không vẽ rõ khuôn mặt, không có ảnh thật để đối chiếu (bản thẩm định sử): chân dung nhìn từ phía sau vai
    'khi-tuong':  dict(file='KyThuatVienKhiTuong', da='#e2a877', than='nay', mu='mu-cat', gia=0, ao='#d9c79c', vien='#c6b183', quan='#a58f66', toc='#2a1c16', ria=0),
    'van-kho':    dict(file=None, da='#e2a877', than='nay', mu='chai', gia=0, ao='#e9e4d4', vien='#d8d0ba', quan='#5b5348', toc='#2a1c16', ria=0, kinh=True, cavat=True),
    'phan-bien':  dict(file='DaiDienPhanBien', da='#d6a57d', than='vest', mu='chai', gia=.3, toc='#1b1514', ria=0),
    'khao-sat':   dict(file=None, da='#e2a877', than='nay', mu='luoi-trai', gia=0, ao='#d8703a', vien='#b9582a', quan='#3f4a55', toc='#2a1c16', ria=0),
}[VAI]
P = V_; DA = P['da']; GIA = P['gia']; TRE = 1 - GIA; TO_DAU = 1.42 if P['than'] == 'xua' else 1.34 if P['than'] == 'nay' else 1.27
cuoi, may_trong, may_ngoai, ho = {'calm': (.0012, 0, 0, 0), 'proud': (.0085, .004, .003, .0045), 'worried': (-.0045, .0085, -.005, .001)}[VE]

# ───────── Đầu: sọ tròn, mắt to, mày đậm ─────────
C = A(0, -.004, 1.556); H = lambda *x: tuple(A(*x) + C)
def dau(p):
    q = doi(p); d = bau(q, H(0, .02, .036), (.1, .114, .106)); d = gop(d, bau(q, H(0, -.02, -.028), (.0845 + .002 * GIA, .083, .1)), .045); d = gop(d, bau(q, H(0, -.045, -.094), (.047 + .008 * GIA, .05, .036)), .05); d = gop(d, bau(q, H(.047, -.006, -.066), (.024, .036, .03)), .045)
    d = gop(d, bau(q, H(.05, -.068, -.036), (.03, .026, .026)), .04); d = gop(d, ong(q, H(.012, -.096, .037), H(.058, -.076, .036), .007, .007), .026); d = bot(d, bau(q, H(.041, -.112, .002), (.03, .0185, .026)), .016)
    d = gop(d, ong(q, H(0, -.097 - .002 * GIA, .008 + .004 * GIA), H(0, -.1135 - .0055 * GIA, -.0265), .005 + .001 * GIA, .0082 + .002 * GIA), .014); d = gop(d, bau(q, H(.0095, -.1065, -.0275), (.0068, .0092, .006)), .007); d = gop(d, bau(q, H(0, -.0935, -.0655), (.019, .0085, .0095)), .014)
    if GIA > .3: d = bot(d, day(q, [(H(.0205, -.1115, -.03), .0028 * GIA), (H(.034, -.1025, -.047), .0036 * GIA), (H(.041, -.09, -.064), .0015)]), .012)
    t = bau(q, H(.103, .012, .0), (.0105, .022, .031)); t = bot(t, bau(q, H(.114, .004, .003), (.007, .012, .019)), .006); d = gop(d, t, .008); return gop(d, day(p, [((0, .016, 1.3), .054), ((0, .012, 1.44), .049), ((0, .018, 1.5), .05)]), .03)
def mat_y(x, z, lui=0):
    """y của da mặt ngay trước điểm (x, z), theo toạ độ đầu"""
    y = np.linspace(-.16, .0, 1601); f = dau(np.stack([np.full(1601, x), y + C[1], np.full(1601, z + C[2])], -1)); return float(y[np.argmax(f < 0)]) + lui
def net(ds, mau, o=.0012, tam=500, noi=.0, **k):
    """Nét vẽ nằm trên da mặt: [(x, z, bán kính)]; noi: nhô ra khỏi da"""
    p3 = [(H(x, mat_y(x, z) - noi, z), r) for x, z, r in ds]; v = A(*[p[0] for p in p3]); r = max(r for *_, r in ds) + .004; N.them(lambda p: day(p, p3, .001), tuple(v.min(0) - r), tuple(v.max(0) + r), o, mau, 'Head', tam, toi=0, **k)
def mau_da(v, n):
    q = np.abs(v[:, 0]); r = v - C; c = np.tile(hx(DA), (len(v), 1))
    def to(m, k): nonlocal c; k = np.clip(k, 0, 1)[:, None]; c = c * (1 - k) + hx(m) * k
    g = lambda x, y, z, s: np.exp(-((q - x) ** 2 + (r[:, 1] - y) ** 2 + (r[:, 2] - z) ** 2) / s ** 2)
    to('#d56f52', .42 * g(.056, -.08, -.034, .024)); to('#cf6d50', .35 * g(0, -.125, -.026, .013)); to('#cc6a50', .4 * g(.108, .01, 0, .03)); to('#c06a52', (.55 - .2 * GIA) * np.exp(-((q / .02) ** 4 + ((r[:, 2] + .066) / .0085) ** 4)) * (r[:, 1] < -.08)); to('#ffdcb4', .3 * g(0, -.1, .07, .05))
    if P['ria'] or GIA > .8: to('#8f6b58', .3 * np.exp(-((r[:, 2] + .098) / .03) ** 2) * (r[:, 1] < -.02) * (q < .07))
    return c
N.them(dau, (-.135, -.15, 1.33), (.135, .15, 1.73), .0034, mau_da, chuyen('Head', 'Neck', 1.405, 1.45), 5200, ao=.02, toi=.08)
MAY = '#2a1a12' if GIA < .8 else '#3b332e'
for s in (-1, 1) if not P.get('khuat') else ():
    M = lambda x, y, z: H(s * x, y, z); K = lambda c, r: (tuple(A(*c) - r), tuple(A(*c) + r)); mx, mz = .041, .001; e = A(.0242 - .003 * GIA, .0185, .0245 - .0085 * GIA - ho * .5); y0 = mat_y(mx, mz) - .0035; cy = y0 + e[1]
    N.them(lambda p: bau(p, M(mx, cy, mz), e), *K(M(mx, cy, mz), e.max() + .003), .0019, '#fdf8ee', 'Head', 520, toi=0)
    for r, day_, m in ((.0158 - .0035 * GIA, .0012, '#5b351d'), (.0098 - .0025 * GIA, .0026, '#170d08')): c = M(mx - .003, y0 + .004 - day_, mz); N.them(lambda p: bau(p, c, (r, .0045, min(r * 1.16, e[2] * .95))), *K(c, r * 1.16 + .003), .0013, m, 'Head', 260, toi=0)
    c = M(mx - .003 - s * .005, y0 - .0016, mz + .0066); N.them(lambda p: bau(p, c, (.0041, .0016, .0044)), *K(c, .007), .0008, '#ffffff', 'Head', 80, toi=0, slot='SANG')
    zt = mz + e[2]; mi = [(M(.0175, y0 + .0075, mz + .003), .0014), (M(.0265, y0 + .0018, zt - .0045), .003), (M(.041, y0 + .0002, zt + .0004), .0037), (M(.055, y0 + .007, zt - .0055), .0034), (M(.0665, y0 + .0195, mz + .004), .0016)]
    N.them(lambda p: day(p, mi, .001), tuple(np.minimum(M(.012, 0, 0), M(.074, 0, 0)) + A(0, y0 - .006, mz - .004)), tuple(np.maximum(M(.012, 0, 0), M(.074, 0, 0)) + A(0, y0 + .028, zt + .008)), .0012, '#1d110c', 'Head', 460, toi=0)
    dz = .003 * TRE; net([(s * .015, .036 + dz * 1.6 + may_trong, .0042), (s * .03, .0435 + dz * 1.6 + may_trong * .7, .0066), (s * .05, .0465 + dz * 1.6 + may_ngoai, .0058), (s * .0665, .038 + dz * 1.6 + may_ngoai, .0022)], MAY, .0017, 560, .0008)
    if GIA > .8: net([(s * .066, .004, .0008), (s * .076, .009, .0014), (s * .083, .012, .0006)], '#8f5d3e', noi=-.0004); net([(s * .018, .066, .0006), (s * .035, .069, .0013), (s * .05, .066, .0006)], '#a06a45', noi=-.0004)
    net([(s * .0225, -.031, .0006), (s * .0335, -.047, .0012 * (.5 + GIA)), (s * .0385, -.06 + cuoi * .5, .0006)], '#a5653f', noi=-.0004) if GIA > .3 or VE == 'proud' else None
    if P['ria']: net([(s * .002, -.05, .0016), (s * .013, -.0505, .0028), (s * .025, -.055 + cuoi * .3, .002), (s * .031, -.0605 + cuoi * .3, .0007)], '#2a1d18')
if not P.get('khuat'): net([(-.0265, -.0655 + cuoi, .0008), (-.0145, -.0668 + cuoi * .2, .0016), (0, -.0672 - cuoi * .22, .0018), (.0145, -.0668 + cuoi * .2, .0016), (.0265, -.0655 + cuoi, .0008)], '#7a3527', noi=.0002)

# ───────── Tóc, khăn, mũ ─────────
def toc_ngan(p):
    r = p - C; q = doi(p) - C; d = bau(p, H(0, .022, .024), (.106, .122, .112)) - .0032 * np.abs(np.sin(r[..., 0] * 90 + r[..., 1] * 60)); y = q[..., 1]
    chan = np.interp(y, [-.12, -.07, -.052, -.04, -.022, .036, .046, .07, .13], [.09, .075, .03, -.03, .02, .03, -.035, -.082, -.092]); return giao(d, (chan - q[..., 2]) * .75, .012)
def bang_khan(z0, z1, day_=.012, nghieng=.18):
    def f(p): r = p - C; zz = r[..., 2] + nghieng * r[..., 1]; d = bau(p, H(0, .02, .036), (.1, .114, .106)) - day_; d = d - .0022 * np.sin(zz * 330 + r[..., 0] * 9); return giao(giao(d, -(d + day_ * 1.6), .003), np.maximum(zz - z1, z0 - zz), .008)
    return f
def duoi_khan(x0, dx, dai_): return lambda p: giao(np.abs((p - C)[..., 1] - .148 - .012 * np.sin((p - C)[..., 2] * 30)) - .0042, da_giac(p - C, [(x0 - .012, .03), (x0 + .012, .03), (x0 + dx + .021, -dai_), (x0 + dx, -dai_ - .014), (x0 + dx - .019, -dai_ + .004)]), .004)
def tien_tron(ds, tam_, n, mau, xuong, nghieng=0):
    """Khối tiện tròn quanh trục đứng: [(bán kính, cao)] đi từ đỉnh ngoài ra mép rồi vào mặt trong"""
    a = np.arange(n) * 2 * math.pi / n; v = np.concatenate([np.stack([r * np.cos(a), r * np.sin(a), z + nghieng * r * np.sin(a)], -1) for r, z in ds]) + tam_; d = np.gradient(A(*ds), axis=0); k = np.stack([-d[:, 1], d[:, 0]], -1); k /= np.maximum(dai(k), 1e-9)[:, None]
    nn = np.concatenate([np.stack([x * np.cos(a), x * np.sin(a), np.full(n, z)], -1) for x, z in k]); f = [[i * n + j + N.n, (i + 1) * n + j + N.n, (i + 1) * n + (j + 1) % n + N.n, i * n + (j + 1) % n + N.n] for i in range(len(ds) - 1) for j in range(n)]
    N.v.append(v); N.f += f; N.c.append(np.clip(mau(v, nn), 0, 1)); N.w.append((N.n, {xuong: np.ones(len(v))})); N.n += len(v); N.mi += [0] * len(f)
def deo_khan(mau, z0, z1):
    dam = lambda v, n: hx(mau) * (1 - .16 * (.5 + .5 * np.sin((v[:, 2] + .18 * v[:, 1]) * 330)))[:, None]
    N.them(bang_khan(z0, z1), (-.13, -.13, 1.5), (.13, .16, 1.72), .0036, dam, 'Head', 1700, ao=.01, toi=.05); N.them(lambda p: gop(bau(p, H(0, .147, .035), (.02, .015, .017)), gop(bau(p, H(.024, .147, .042), (.02, .009, .013)), bau(p, H(-.024, .147, .038), (.02, .009, .013)), .005), .006), H(-.055, .12, .008), H(.055, .172, .068), .0032, dam, 'Head', 500, ao=.01, toi=.1)
    for x, dx, L_ in ((.012, .03, .085), (-.012, -.022, .062)): N.them(duoi_khan(x, dx, L_), H(-.07, .125, -.11), H(.075, .172, .045), .0036, dam, 'Head', 260, toi=.2)
if P['mu'] in ('non', 'khan'):
    N.them(toc_ngan, (-.13, -.13, 1.42), (.13, .17, 1.7), .0038, P['toc'], 'Head', 1700, ao=.008, toi=.15)
    if P['mu'] == 'khan':   # khăn vấn quanh đầu, búi tóc sau gáy
        N.them(lambda p: bau(p, H(0, .02, .05), (.104, .118, .098)), (-.12, -.12, 1.6), (.12, .15, 1.72), .0042, P['toc'], 'Head', 900, toi=.1); deo_khan(P['khan'], .048, .112); N.them(lambda p: bau(p, H(0, .128, .1), (.036, .034, .034)) - .002 * np.abs(np.sin((p - C)[..., 0] * 160)), H(-.05, .08, .055), H(.05, .175, .145), .004, P['toc'], 'Head', 400, toi=.2)
    else:
        deo_khan(P['khan'], .052, .1); R, HN, Z0 = .232, .15, .066
        cone = lambda r: Z0 + HN * (1 - r / R) ** .86
        def mau_non(v, n): q = v - C - A(0, .012, 0); r = np.sqrt(q[:, 0] ** 2 + q[:, 1] ** 2); a = np.arctan2(q[:, 1], q[:, 0]); k = .9 + .1 * np.clip(np.sin(r * 2 * pi_ / .021) * 2, -1, 1) - .05 * np.abs(np.sin(a * 24)) - .1 * (r > R - .009); return np.clip(hx('#dcae62') * k[:, None] * np.where(n[:, 2] < 0, .62, 1)[:, None], 0, 1)
        pi_ = math.pi; rs = np.r_[np.linspace(.004, R - .004, 26), R]; ho_so = [(r, cone(min(r, R - 1e-4))) for r in rs] + [(R - .001, cone(R - 1e-4) - .007)] + [(r, cone(min(r, R - 1e-4)) - .008) for r in rs[::-1][2::3]]
        tien_tron(ho_so, C + A(0, .012, 0), 44, mau_non, 'Head', .06)
        N.them(lambda p: gop(bau(p, H(0, .012, .222), (.013, .013, .013)), ong(p, H(0, .012, .2), H(0, .012, .214), .008), .006), H(-.02, -.008, .19), H(.02, .032, .24), .003, '#b98a45', 'Head', 200, toi=.1)
        for s in (-1, 1): N.them(lambda p: day(p, [(H(s * .13, -.02, .078), .0024), (H(s * .101, -.05, -.03), .0024), (H(s * .07, -.075, -.092), .0024), (H(0, -.076, -.139), .0024)], .002), H(min(0, s * .138), -.1, -.15), H(max(0, s * .138), .0, .086), .0024, '#efe2c4', 'Head', 420, toi=0)
elif P['mu'] == 'mu-cat':   # mũ cát: chỏm tròn, vành rộng cụp xuống, dải vải quanh chân chỏm
    N.them(toc_ngan, (-.13, -.13, 1.42), (.13, .17, 1.7), .0038, P['toc'], 'Head', 1700, ao=.008, toi=.15)
    def mu(p):
        r = p - C - A(0, .012, .072); z = r[..., 2] + .05 * r[..., 1]; rr = np.sqrt((r[..., 0] / .92) ** 2 + r[..., 1] ** 2); chom = bau(r, (0, 0, .004), (.117, .131, .122)); chom = giao(chom, .0 - z, .004); vanh = giao(np.abs(z + .012 + ((rr - .11) * .42)) * .9 - .0055, np.maximum(rr - .196, .085 - rr), .006); return gop(chom, vanh, .016)
    dai_mu = lambda v, n: hx('#efe4c8') * np.where((n[:, 2] < -.3), .7, 1)[:, None]
    N.them(mu, (-.2, -.2, 1.57), (.2, .225, 1.77), .0044, dai_mu, 'Head', 4200, ao=.02, toi=.05); N.them(lambda p: (lambda r: giao(np.maximum(bau(r, (0, 0, .004), (.1185, .1325, .1235)), -bau(r, (0, 0, .004), (.112, .126, .117))), np.abs(r[..., 2] + .05 * r[..., 1] - .024) - .011, .003))(p - C - A(0, .012, .072)), (-.14, -.14, 1.62), (.14, .165, 1.7), .0034, '#b59a68', 'Head', 900, toi=0); N.them(lambda p: bau(p, H(0, .012, .199), (.013, .013, .007)), H(-.018, -.006, .187), H(.018, .03, .211), .003, '#d9c79c', 'Head', 120, toi=0)
elif P['mu'] == 'chai': exec(compile(_pb.split('# Tóc hoa râm')[1].split('\n', 1)[1].split('# ───────── Thân')[0].replace("'#4a4543'", "'#1b1210'").replace("'#e2ddd3'", "'#4a372c'"), 'toc', 'exec'))
if P['than'] == 'vest': exec(compile(_pb.split('# ───────── Thân ─────────')[1].split('\no = N.xong')[0].replace("'#5a5a66'", "'#3a3a44'"), 'vest', 'exec'))
elif P['than'] == 'nay':
    _kt = open(os.path.join(D_, 'dung-ky-thuat-vien.py'), encoding='utf-8').read(); VEST = SOMI = CAVAT = None; AO, AO2, MU, MU2, QUAN, THAT = P['ao'], P['vien'], '#46606a', '#36505a', P['quan'], '#4b3221'
    mu_kt, than_kt = _kt.split('# ───────── Tóc ngắn và mũ ─────────')[1].split('# ───────── Thân: sơ mi bỏ trong quần ─────────'); than_kt = '\n'.join(x for x in than_kt.split('\n') if not x.startswith('exec('))
    if P['mu'] == 'luoi-trai': exec(compile(mu_kt, 'mu', 'exec'))
    exec(compile(than_kt, 'than', 'exec'))
    if P.get('cavat'): N.them(truoc(lambda p: giao(np.maximum(than(p, .027), -than(p, .01)), da_giac(doi(p), [(0, .99), (.03, 1.02), (.027, 1.1), (.013, 1.3), (0, 1.31)]), .005)), (-.05, -.18, .98), (.05, .0, 1.33), .0036, '#5a2f2a', 'Spine', 800, ao=.012, toi=.1); N.them(lambda p: hop(p, (0, -.124, 1.318), (.018, .013, .019), .008), (-.03, -.145, 1.29), (.03, -.1, 1.35), .003, '#4c2723', 'Spine', 300, toi=.1)
    if P.get('kinh'):
        for s in (-1, 1):
            y = mat_y(.0385, .003) - .0095; N.them(lambda p: (lambda q: np.sqrt((np.sqrt(q[..., 0] ** 2 + q[..., 2] ** 2) - .0265) ** 2 + (q[..., 1] - 6 * q[..., 0] ** 2) ** 2) - .0021)(p - A(*H(s * .0385, y, .002))), H(s * .0385 - .032, y - .006, -.03), H(s * .0385 + .032, y + .014, .034), .0016, '#2b1c14', 'Head', 700, toi=0)
            N.them(lambda p: day(p, [(H(s * .0655, y + .004, .006), .002), (H(s * .098, -.045, .01), .002), (H(s * .108, .01, .012), .002)], .001), H(min(s * .06, s * .115), y - .004, 0), H(max(s * .06, s * .115), .016, .018), .0018, '#2b1c14', 'Head', 200, toi=0)
        N.them(lambda p: day(p, [(H(-.0125, y, .006), .0018), (H(0, y - .0045, .01), .0018), (H(.0125, y, .006), .0018)], .001), H(-.018, y - .01, 0), H(.018, y + .006, .016), .0014, '#2b1c14', 'Head', 160, toi=0)
else:
    # ───────── Áo ngắn vải mộc cài lệch, đai vải, quần ống bó ─────────
    GAU = P['gau']; TH = [(.55, .212, .162, .004), (.7, .194, .146, .005), (.86, .172, .125, .005), (.97, .16, .114, .002), (1.1, .172, .12, -.002), (1.2, .187, .124, 0), (1.275, .18, .114, .006), (1.33, .12, .09, .012), (1.375, .068, .068, .014)]
    def than(p, d=0): return gop(vong(p, TH), bau(doi(p), (.145, .006, 1.262), (.074, .064, .046)), .06) - d
    than_y = lambda z: float(np.interp(z, [t[0] for t in TH], [t[3] - t[2] for t in TH])); truoc = lambda g: lambda p: np.maximum(g(p), p[..., 1])
    NEP = [(.0, 1.345), (-.022, 1.3), (-.09, 1.225), (-.135, 1.1), (-.15, .95), (-.165, GAU - .05)]     # đường cài lệch sang bên phải người mặc
    def ao(p):
        g = np.arctan2(p[..., 1], p[..., 0]); d = than(p, .02) - .0055 * np.sin(g * 15 + 1) * np.clip((.93 - p[..., 2]) / .22, 0, 1) - .003 * np.sin(p[..., 2] * 55 + p[..., 0] * 20) * np.clip((1.1 - p[..., 2]) / .1, 0, 1) * (p[..., 2] > .95)
        d = giao(d, GAU - p[..., 2], .006); d = bot(d, np.maximum(than(p, .006), p[..., 2] - .86), .004); d = bot(d, hop(doi(p), (.2, .0, GAU), (.09, .007, .15), .004), .006); return bot(d, vong(p, [(1.33, .05, .058, .004), (1.45, .072, .08, .0)]), .008)
    def mau_ao(v, n):
        k = np.abs(da_giac(v, NEP + NEP[::-1])) if False else np.min([np.abs(ong(np.stack([v[:, 0], np.zeros(len(v)), v[:, 2]], -1), (a[0], 0, a[1]), (b[0], 0, b[1]), 0)) for a, b in zip(NEP, NEP[1:])], 0); soi = 1 + .035 * np.sin(v[:, 2] * 700) * np.sin(v[:, 0] * 640 + v[:, 1] * 500); gau = np.abs(v[:, 2] - GAU) < .02
        c = hx(P['ao']) * soi[:, None]; c = np.where(((k < .0042) & (v[:, 1] < 0))[:, None], hx(P['vien']), c); return np.clip(c * np.where(gau, .86, 1)[:, None], 0, 1)
    def x_vat(v):   # vạt áo dưới đai đi theo đùi một phần cho khỏi lòi chân khi bước
        k = np.clip((.88 - v[:, 2]) / .3, 0, 1) * .6; ph = np.clip(.5 + v[:, 0] / .12, 0, 1); s = np.clip((v[:, 2] - .9) / .12, 0, 1); return {'Spine': s, 'Hips': (1 - s) * (1 - k), 'ThighL': (1 - s) * k * ph, 'ThighR': (1 - s) * k * (1 - ph)}
    N.them(ao, (-.27, -.2, GAU - .02), (.27, .2, 1.42), .0068, mau_ao, x_vat, 4600, ao=.03, toi=.16)
    for x, z in ((-.012, 1.318), (-.052, 1.262), (-.113, 1.17), (-.141, 1.04)): y = than_y(z) * math.sqrt(max(.05, 1 - (x / .19) ** 2)) - .021; N.them(lambda p: bau(p, (x, y, z), (.0085, .0065, .0085)), (x - .013, y - .012, z - .013), (x + .013, y + .012, z + .013), .0024, '#2f2018', 'Spine', 130, toi=0)
    N.them(lambda p: giao(vong(p, [(1.325, .088, .086, .012), (1.405, .067, .07, .01)]), np.maximum(-vong(p, [(1.28, .078, .076, .012), (1.44, .055, .058, .01)]), -(ong(p, (0, -.1, 1.43), (0, -.1, 1.35), .013))), .005), (-.12, -.1, 1.31), (.12, .12, 1.42), .0042, P['vien'], chuyen('Neck', 'Spine', 1.34, 1.42), 900, ao=.012, toi=.05)
    NGA = '#e9dcc0'; dai_mau = lambda v, n: hx(NGA) * (1 - .13 * (np.sin(v[:, 2] * 330 + v[:, 0] * 8) > .4))[:, None]; ZD = .955
    N.them(lambda p: giao(np.maximum(than(p, .036) - .003 * np.sin(p[..., 2] * 230), -than(p, .008)), np.abs(p[..., 2] - ZD) - .034, .012), (-.24, -.19, .9), (.24, .18, 1.01), .005, dai_mau, 'Hips', 1300, ao=.012, toi=.06)
    yb = than_y(ZD) - .042; N.them(lambda p: gop(hop(p, (0, yb, ZD), (.028, .018, .026), .014), bau(p, (.01, yb - .004, ZD - .02), (.02, .016, .018)), .008), (-.045, yb - .035, ZD - .055), (.045, yb + .03, ZD + .04), .0038, NGA, 'Hips', 420, ao=.012, toi=.15)
    for x0, x1, zz in ((-.012, -.034, .2), (.016, .042, .165)):
        N.them(lambda p: giao(np.abs(p[..., 1] - (np.interp(p[..., 2], [.6, .74, .86, .94], [than_y(.6) - .035, than_y(.74) - .034, than_y(.86) - .034, yb - .004]))) - .0055, da_giac(p, [(x0 - .012, ZD - .01), (x0 + .012, ZD - .01), (x1 + .026, ZD - zz), (x1 - .026, ZD - zz - .008)]), .005), (-.08, -.24, ZD - zz - .02), (.085, -.1, ZD + .01), .0044, NGA, lambda v: (lambda k: {'Hips': 1 - k, ('ThighR' if x0 < 0 else 'ThighL'): k})(np.clip((.88 - v[:, 2]) / .3, 0, 1) * .5), 420, ao=.012, toi=.16)
    for s, b in ((-1, 'R'), (1, 'L')):
        q = lambda x, y, z: (s * x, y, z); lo = lambda x0, x1, y0, y1, z0, z1: ((min(s * x0, s * x1), y0, z0), (max(s * x0, s * x1), y1, z1))
        def tay_ao(p):
            d = day(p, [(q(.17, .004, 1.256), .058), (q(.2, .003, 1.21), .062), (q(.224, .002, 1.13), .06), (q(.247, .0, 1.04), .057), (q(.262, -.02, .93), .053), (q(.272, -.042, .845), .046)], .02); d = d - .0045 * np.sin(p[..., 2] * 95 + s * p[..., 0] * 14) * np.clip((1.12 - p[..., 2]) / .1, 0, 1); return np.maximum(d, -((p - A(*q(.272, -.042, .838))) @ A(s * -.07, .2, .96)))
        N.them(tay_ao, *lo(.09, .345, -.12, .09, .81, 1.35), .0062, mau_ao if False else (lambda v, n: hx(P['ao']) * (1 + .035 * np.sin(v[:, 2] * 700) * np.sin(v[:, 0] * 640))[:, None]), chuyen('Upper' + b, 'Fore' + b, .99, 1.07), 1500, ao=.02, toi=.14)
        N.them(lambda p: giao(ong(p, q(.27, -.038, .87), q(.2765, -.052, .8), .0465), np.maximum((p - A(*q(.2765, -.052, .806))) @ A(s * .05, -.2, -.96), (p - A(*q(.27, -.038, .856))) @ A(s * -.05, .2, .96)), .006), *lo(.2, .345, -.12, .03, .77, .89), .0042, P['vien'], 'Fore' + b, 600, ao=.012, toi=.05)
        def ban(p):
            d = gop(day(p, [(q(.275, -.05, .82), .0225), (q(.277, -.056, .79), .0225)]), bau(p, q(.279, -.062, .757), (.021, .037, .042)), .02)
            for y, z, r in ((-.09, .008, .0103), (-.071, .0, .0108), (-.051, .002, .0104), (-.033, .009, .0094)): d = gop(d, day(p, [(q(.279, y, .735 + z * .5), r + .001), (q(.274, y - .006, .705 + z), r), (q(.262, y - .008, .682 + z), r * .94), (q(.25, y - .006, .669 + z), r * .85)], .004), .007)
            return gop(d, day(p, [(q(.272, -.085, .775), .0125), (q(.262, -.108, .752), .0118), (q(.254, -.117, .726), .0098)], .004), .014)
        N.them(ban, *lo(.225, .32, -.14, -.005, .645, .83), .0034, DA, 'Hand' + b, 1400, ao=.012, toi=.08)
        def quan(p):
            d = day(p, [(q(.082, .004, .88), .1), (q(.094, .0, .7), .098), (q(.108, -.006, .5), .094), (q(.113, .004, .34), .09), (q(.115, .01, .24), .07), (q(.115, .012, .18), .054)], .02); z = p[..., 2]; k = np.clip((.52 - z) / .05, 0, 1) * np.clip((z - .19) / .03, 0, 1); d = d - .0095 * np.abs(np.sin((z - .19) * math.pi / .066)) ** .6 * k + .004 * k; return np.maximum(d, .185 - z)
        N.them(quan, *lo(-.03, .225, -.13, .13, .17, .93), .0074, lambda v, n: hx(NGA) * np.where((v[:, 2] < .5) & (np.abs(np.sin((v[:, 2] - .19) * math.pi / .066)) < .22), .74, 1)[:, None], chuyen('Thigh' + b, 'Shin' + b, .43, .52), 1700, ao=.03, toi=.12)
        def chan(p):
            d = day(p, [(q(.115, .014, .26), .043), (q(.115, .014, .15), .034), (q(.115, .018, .075), .037)], .02); d = gop(d, bau(p, q(.116, .034, .036), (.034, .042, .037)), .03); d = gop(d, day(p, [(q(.116, -.01, .05), .034), (q(.119, -.085, .03), .03)], .02), .03); d = gop(d, bau(p, q(.12, -.095, .024), (.046, .042, .024)), .025)
            for i, (x, y, r) in enumerate(((.092, -.148, .0155), (.112, -.152, .0125), (.129, -.145, .0118), (.144, -.134, .011), (.157, -.12, .0102))): d = gop(d, day(p, [(q(x + .002, y + .035, .02), r), (q(x, y, .0145), r * .98)], .004), .006)
            return np.maximum(d, .001 - p[..., 2])
        N.them(chan, *lo(.06, .185, -.18, .09, -.002, .26), .0046, DA, chuyen('Shin' + b, 'Foot' + b, .07, .13), 1500, ao=.015, toi=.1)
    N.them(lambda p: vong(p, [(.8, .15, .108, .006), (.96, .14, .1, .003)]), (-.17, -.12, .78), (.17, .13, .98), .01, NGA, 'Hips', 400, toi=.1)

# Đầu to hơn người thật cho ra dáng hoạt hình
for i, (n0, w) in enumerate(N.w):
    if 'Head' in w: k = np.asarray(w['Head'])[:, None]; N.v[i] = N.v[i] + (N.v[i] - A(0, 0, 1.43)) * (TO_DAU - 1) * k
o = N.xong(P['file'] or VAI, khung); tg = sum(len(p.vertices) - 2 for p in o.data.polygons); print('[vai]', VAI, tg, 'tam giác', o.dimensions[:])

s = bpy.context.scene; s.view_settings.view_transform = 'Standard'
def may(goc, cao, tam, to, w, h):
    cam = bpy.data.objects.get('m') or bpy.data.objects.new('m', bpy.data.cameras.new('m'))
    if cam.name not in s.collection.objects: s.collection.objects.link(cam)
    s.camera = cam; cam.data.type = 'ORTHO'; g = math.radians(goc); d = V((math.sin(g), -math.cos(g), cao)); cam.location = V(tam) + d * 5; cam.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler(); cam.data.ortho_scale = to; s.render.resolution_x, s.render.resolution_y = w, h
if '--anh' in AR:
    ra = AR[AR.index('--anh') + 1]; s.render.engine = 'BLENDER_WORKBENCH'; sh = s.display.shading; sh.light = 'STUDIO'; sh.color_type = 'VERTEX'; sh.show_shadows = False; s.world = bpy.data.worlds.new('w'); s.world.color = (.25, .35, .4)
    for i, (g, z, to, w, h) in enumerate(((0, .97, 2.1, 460, 700), (90, .97, 2.1, 460, 700), (180, .97, 2.1, 460, 700), (18, 1.63, .72, 700, 700))): may(g, .06, (0, 0, z), to, w, h); s.render.filepath = os.path.join(ra, f'vai_{VAI}_{i}.png'); bpy.ops.render.render(write_still=True)
elif '--lop' in AR:
    # Chân dung: đầu quay nửa mặt về phía phải khung, nắng từ phải trên như chân dung cũ của Cai thuyền. Ba lớp: màu gốc, pháp tuyến, bóng nắng
    VE = AR[1]; ra = AR[AR.index('--lop') + 1]; s.render.engine = 'CYCLES'; s.cycles.samples = 24; s.cycles.use_denoising = False; s.cycles.max_bounces = 1; s.render.film_transparent = True; s.render.threads_mode = 'FIXED'; s.render.threads = 6
    GOC_ = -33 - 112 * bool(P.get('khuat')); may(GOC_, .0, (.0, 0, 1.565 if P['mu'] in ('non', 'mu-cat') else 1.55), .62 if P['mu'] in ('non', 'mu-cat') else .58, 768, 768); vl = o.data.materials[:]
    sun = bpy.data.objects.new('n', bpy.data.lights.new('n', 'SUN')); s.collection.objects.link(sun); sun.data.energy = 3.1416; sun.data.angle = .02; g = math.radians(GOC_); phai_, trc = V((math.cos(g), math.sin(g), 0)), V((math.sin(g), -math.cos(g), 0)); sun.rotation_euler = (-(trc * .75 + phai_ * .62 + V((0, 0, .3)))).to_track_quat('-Z', 'Y').to_euler()
    for ten in ('mau', 'phap', 'nang'):
        for m in vl:
            m.use_nodes = True; nt = m.node_tree; nt.nodes.clear(); ra_ = nt.nodes.new('ShaderNodeOutputMaterial')
            if ten == 'nang': x = nt.nodes.new('ShaderNodeBsdfDiffuse'); x.inputs[0].default_value = (1, 1, 1, 1)
            else:
                x = nt.nodes.new('ShaderNodeEmission')
                if ten == 'mau': a = nt.nodes.new('ShaderNodeVertexColor'); a.layer_name = 'Mau'; nt.links.new(a.outputs[0], x.inputs[0])
                else: a = nt.nodes.new('ShaderNodeNewGeometry'); b = nt.nodes.new('ShaderNodeVectorMath'); b.operation = 'MULTIPLY_ADD'; b.inputs[1].default_value = (.5,) * 3; b.inputs[2].default_value = (.5,) * 3; nt.links.new(a.outputs['Normal'], b.inputs[0]); nt.links.new(b.outputs[0], x.inputs[0])
            nt.links.new(x.outputs[0], ra_.inputs[0])
        s.view_settings.view_transform = 'Raw'; s.render.image_settings.color_depth = '16'; s.render.filepath = os.path.join(ra, f'{VAI}_{VE}_{ten}.png'); bpy.ops.render.render(write_still=True)
elif P['file']: bpy.ops.export_scene.fbx(filepath=os.path.join(GOC, 'Assets', 'HaiTrinhKy', 'Art', 'Models', P['file'] + '.fbx'), object_types={'MESH', 'ARMATURE'}, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', colors_type='LINEAR', bake_anim=False, add_leaf_bones=False)
