"""Cầu tàu chương 2: sàn gỗ chạy liền từ mố đá trên bãi ra tới đầu cầu chữ L.
Gốc ở mép nước, +Y ra biển, -Y vào đảo. Mặt sàn z = 1.22, đúng cao độ hàng hóa đặt trên cầu trong Editor/TramDayDu.cs."""
import os, random, struct
from hinh import SON, SANG, T, V, pi, math

GO, GO2, GO3 = ('#cf955b', '#bd824c', '#dcaa70', '#c58a56'), '#875638', '#6d432c'
DA, DA2 = ('#d3c5ab', '#bcae96', '#cabb9f', '#ddd0b6'), '#a4957f'
SAT, DONG, NGA, NGOC, DAY = '#343e49', '#efb055', '#fff1cb', '#268478', '#ead6a6'
SAN, GOC, VAO, RA = 1.22, (10, 34, .15), -5.55, 19.0     # mặt sàn; chỗ đứng trong cảnh; sàn gỗ từ mố đá (VAO) ra đầu cầu (RA)

def mat_dat():
    """Độ cao mặt đất theo toạ độ của cầu, đọc từ số liệu của Tools/dung-dao-tram.py"""
    p = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'HaiTrinhKy', 'Data', 'dao-tram.bytes'); b = open(p, 'rb').read(); c, r, x0, y0, o = struct.unpack_from('<iifff', b)
    h = lambda i, j: struct.unpack_from('<h', b, 20 + 2 * (max(0, min(r - 1, j)) * c + max(0, min(c - 1, i))))[0] / 100
    def cao(x, y):
        u, v = (x + GOC[0] - x0) / o, (y + GOC[1] - y0) / o; i, j = math.floor(u), math.floor(v); u -= i; v -= j
        return (h(i, j) * (1 - u) + h(i + 1, j) * u) * (1 - v) + (h(i, j + 1) * (1 - u) + h(i + 1, j + 1) * u) * v - GOC[2]
    return cao

def cau_tau(h):
    r = random.Random(12); cao = mat_dat(); g = lambda x, y, z, w, d, c, m, rz=0, vat=0, **k: h.hop(w, d, c, SON, m, T(x, y, z, rz=rz), vat=vat, **k)
    ong = lambda a, b, ra, m, n=6, **k: h.ong([(a, ra, ra), (b, ra, ra)], SON, m, n=n, **k)
    def day(a, b, vong, ra=.03, n=5, m=DAY): a, b = V(a), V(b); h.ong([(a.lerp(b, i / n) - V((0, 0, vong * 4 * (i / n) * (1 - i / n))), ra, ra) for i in range(n + 1)], 'VC', m, n=4, nap=False, toi=0)

    # ── Sàn: ván ngang có khe, so le đầu; đầu cầu bẻ chữ L sang phải làm bến cập mạn
    n = round((RA - VAO) / .42)
    for i in range(n):
        y = VAO + .2 + i * .42; rong = y > 15.2; x0, x1 = -1.3 - r.uniform(0, .07), (3.2 if rong else 1.3) + r.uniform(0, .07)
        g((x0 + x1) / 2, y, 1.12 + r.uniform(-.008, 0), x1 - x0, .385, .1, r.choice(GO), rz=r.uniform(-.008, .008))
    L = RA - VAO; giua = (RA + VAO) / 2
    for x in (-.95, .95): g(x, giua, .9, .2, L - .1, .215, GO2)
    g(2.85, 17.1, .9, .2, 3.5, .215, GO2)
    # Gờ chắn hai mép sàn, kê trên cục đệm để nước mưa thoát
    for x, a, b in ((-1.17, VAO + .15, RA - .1), (1.17, VAO + .15, 15.15), (3.07, 15.45, RA - .1)):
        k = round((b - a) / 3); d = (b - a) / k
        for i in range(k): g(x, a + d * (i + .5), SAN + .05, .15, d - .03, .12, GO3)
        for i in range(k): g(x, a + d * (i + .5), SAN - .005, .13, .3, .06, GO2)
    g(2.12, 15.3, SAN + .05, 1.75, .15, .12, GO3); g(1.0, RA - .02, SAN + .05, 3.9, .13, .12, GO3)

    # ── Cọc: từng cặp có đà ngang và giằng chéo, đai sẫm ở mực nước, đầu cọc bịt đồng
    def coc(x, y, dinh, mu=True):
        day_ = min(-.4, cao(x, y) - .5); h.ong([((x, y, day_), .17, .17), ((x, y, .5), .155, .155), ((x, y, dinh), .135, .135)], SON, '#9a6640', n=8)
        if cao(x, y) < .1: h.tien([(.176, -.12), (.18, .1), (.168, .34)], SON, '#4b5f55', T(x, y), n=8, nap=False)
        h.tien([(.158, dinh - .12), (.165, dinh - .05), (.15, dinh + .03), (.0, dinh + .1)], SON, DONG if mu else SAT, T(x, y), n=8)
    HANG = [-4.4, -1.6, 1.2, 4.0, 6.8, 9.6, 12.4, 15.45, 18.75]; LAN = 2.12
    for i, y in enumerate(HANG):
        phai = 3.12 if y > 15 else 1.24
        for x in (-1.24, phai): coc(x, y, LAN, mu=i % 2 == 0)
        if phai > 2: coc(1.24, y, .95, mu=False)
        g((phai - 1.24) / 2, y, .74, phai + 1.24 + .34, .17, .17, GO2)
        if i > 1:
            a = max(-.35, cao(0, y) + .25)
            for s in (-1, 1): ong((s * 1.2, y + .1 * s, a), (-s * 1.15, y + .1 * s, .72), .055, GO2, n=4)
    # Dây lan can hai tầng võng nhẹ, mối buộc quanh cọc
    for x, hang in ((-1.24, HANG), (1.24, HANG[:-1]), (3.12, HANG[-2:])):
        for a, b in zip(hang, hang[1:]):
            if x == 1.24 and b > 15: continue
            if x == -1.24 and a == 6.8: continue              # chừa lối xuống thang
            for z, v in ((2.0, .16), (1.66, .12)): day((x, a, z), (x, b, z), v)
        for y in hang:
            if x == 1.24 and y > 15: continue
            for z in (1.66, 2.0): h.vong(.152, .034, SON, DAY, T(x, y, z), n=6, m=3)
    day((1.24, 12.4, 2.0), (3.12, 15.45, 2.0), .2); day((1.24, 12.4, 1.66), (3.12, 15.45, 1.66), .16)

    # ── Mố đá: xây lên từ bãi, lưng tựa vào đất nên cầu dính liền với đảo
    R0, R1, Y0, Y1 = 1.72, 2.35, VAO + .3, -9.6          # nửa bề rộng ở đầu cầu và ở phía đảo, hai đầu mố
    nua = lambda y: R0 + (R1 - R0) * (Y0 - y) / (Y0 - Y1)
    b = [(-R0, Y0), (R0, Y0), (R1, Y1), (-R1, Y1)]; tr = lambda z, le: [(x * (1 - le), y + (le if y > -7 else -le) * -1, z) for x, y in b]
    d, t = tr(-1.0, 0), tr(1.05, .02)
    for i in range(4): j = (i + 1) % 4; h.tam([d[i], d[j], t[j], t[i]][::-1], SON, DA2)
    h.tam(tr(1.05, .02), SON, DA2)
    for hang in range(4):                                 # hàng đá hộc ba phía nhìn thấy, so mạch
        z = -.62 + hang * .43
        for s in (-1, 1):
            y = Y0 - .1 - (.32 if hang % 2 else 0)
            while y > Y1 + .3:
                w = r.uniform(.68, .98); ym = y - w / 2
                if cao(s * nua(ym), ym) < z + .42: g(s * nua(ym), ym, z, .3, w - .03, .41, r.choice(DA), rz=s * .155 + r.uniform(-.02, .02), vat=.05)
                y -= w
        x = -R0 + (.0 if hang % 2 else -.12)
        while x < R0 - .2:
            w = min(r.uniform(.7, 1.0), R0 + .1 - x); g(x + w / 2, Y0 - .02, z, w - .03, .3, .41, r.choice(DA), rz=r.uniform(-.015, .015), vat=.05); x += w
    y = Y0 + .02; i = 0                                    # mặt mố lát đá phiến to, hai mép có gờ
    while y > Y1:
        w = .86; ym = y - w / 2; q = nua(ym) - .02; k = 3 if i % 2 else 2; c = [-q + 2 * q * j / k + (r.uniform(-.12, .12) if 0 < j < k else 0) for j in range(k + 1)]
        for a, e in zip(c, c[1:]): g((a + e) / 2, ym, 1.04, e - a - .035, w - .035, .165 + r.uniform(0, .012), r.choice(DA), vat=.03)
        y -= w; i += 1
    g(0, VAO + .16, 1.1, 2.9, .34, .125, '#e9dcc2', vat=.03)         # bậu đá đỡ đầu ván
    # Hai trụ đèn đầu cầu, cùng kiểu với hiên nhà trạm
    for s in (-1, 1):
        q = T(s * 1.62, VAO - .28)
        h.hop(.62, .62, .22, SON, DA[1], q @ T(0, 0, 1.12), vat=.04); h.hop(.46, .46, 1.02, SON, NGA, q @ T(0, 0, 1.3), vat=.035); h.hop(.52, .52, .1, SON, NGOC, q @ T(0, 0, 1.56), vat=0); h.hop(.62, .62, .13, SON, '#e2c592', q @ T(0, 0, 2.3), vat=.035)
        for u, w in ((-1, -1), (1, -1), (1, 1), (-1, 1)): h.hop(.035, .035, .42, SON, SAT, q @ T(u * .15, w * .15, 2.42), vat=0)
        h.tien([(.115, 2.44), (.14, 2.58), (.1, 2.78)], SANG, '#ffd98a', q, n=8, toi=0); h.hop(.4, .4, .05, SON, SAT, q @ T(0, 0, 2.41), vat=0); h.tien([(.33, 2.82), (.3, 2.88), (.1, 3.08), (.04, 3.1), (.055, 3.17), (.0, 3.24)], SON, NGOC, q @ T(rz=pi / 4), n=4)
        day((s * 1.62, VAO - .02, 1.98), (s * 1.24, HANG[0], 2.0), .05, n=4)
        # Tường cánh thấp ôm hai mép mố
        for y in (-6.75, -7.6, -8.45): g(s * (nua(y) - .13), y, 1.19, .26, .82, .24 - .03 * (y < -8), r.choice(DA), rz=s * .155, vat=.05)
    # Đá kè chân mố và mấy tảng lấn ra mép nước
    for x, y, q in ((-2.25, -5.6, .62), (-2.75, -6.5, .5), (-3.05, -7.6, .36), (2.3, -5.5, .66), (2.85, -6.4, .5), (3.15, -7.4, .34), (-1.95, -4.75, .5), (2.0, -4.6, .46), (-2.75, -4.9, .34), (3.0, -5.1, .3)):
        z = cao(x, y); h.cau(q * r.uniform(.95, 1.25), q, q * r.uniform(.72, .9), SON, r.choice(DA[:3]), T(x, y, z + q * .12, rz=r.random() * 6), u=8, v=6, meo=lambda p, a=r.random() * 6: tuple(p * (1 + .13 * math.sin(p.x * 7 + a) * math.cos(p.y * 6 - a) + .07 * math.sin(p.z * 9 + a))), toi=.38)
    # Lối đá phiến nối mố vào đường mòn của đảo
    duong = [(.7, -9.95), (1.25, -10.75), (1.72, -11.5), (2.05, -12.3), (2.28, -13.1), (2.4, -13.95), (2.42, -14.8), (2.38, -15.7)]
    for i, (x, y) in enumerate(duong):
        for s in ((-1, 1) if i < 4 else (0,)):
            u = x + s * (.62 - .03 * i) + r.uniform(-.08, .08); w = y + s * .1; a = .5 if s else .56
            h.tien([(a, -.14), (a * 1.03, .012), (a * .93, .05)], SON, r.choice(DA), T(u, w, cao(u, w) + .02, rz=r.random() * 3), n=7, bet=.74)

    # ── Đồ trên cầu
    x = -1.42; y = 8.2                                      # thang xuống nước
    for d_ in (-.34, .34): g(x, y + d_, -.7, .07, .08, 2.55, SAT); g(-1.29, y + d_, SAN + .2, .3, .06, .06, SAT)
    for i in range(5): g(x, y, -.42 + i * .33, .062, .62, .06, DONG)
    for s, y in ((1, 5.4), (-1, 11.0)):                     # phao cứu sinh treo ở dây
        q = T(s * 1.24, y, 1.68, rx=pi / 2, rz=pi / 2); h.vong(.29, .085, SON, '#f0512a', q, n=16, m=6)
        for i in range(4): h.vong(.29, .093, SON, NGA, q @ T(rz=pi * .5 * i - .2), n=2, m=6, cung=.4)
    # Đèn đầu cầu (đúng chỗ đèn DenBen trong TramDayDu.cs)
    h.ong([((-1.24, 18.4, 1.0), .075, .075), ((-1.24, 18.4, 3.75), .055, .055), ((-1.1, 18.4, 4.03), .045, .045), ((-.8, 18.4, 4.1), .04, .04)], SON, '#3f4a55', n=6); ong((-1.24, 18.4, 3.45), (-.92, 18.4, 4.04), .022, '#3f4a55', n=4)
    h.tien([(.05, 0), (.15, .08), (.16, .32), (.05, .42)], SANG, '#ffd98a', T(-.8, 18.4, 3.6), n=8, toi=0); h.tien([(.24, 0), (.2, .05), (.04, .16)], SON, NGOC, T(-.8, 18.4, 4.0), n=8)
    # Thùng, bó hàng chờ chuyển ở bến chữ L
    for x, y, s, a, z in ((2.35, 18.1, .72, .12, SAN), (1.52, 18.22, .6, -.2, SAN), (2.3, 18.08, .5, .5, SAN + .732)):
        q = T(x, y, z + .003, rz=a); h.hop(s, s, s - .03, SON, '#d39a62', q @ T(0, 0, .015), vat=0)
        for u, w in ((-1, -1), (1, -1), (1, 1), (-1, 1)): h.hop(.08, .08, s, SON, GO2, q @ T(u * (s / 2 - .03), w * (s / 2 - .03)), vat=0)
        for k in (0, s - .075):
            for t_ in range(4): h.hop(s - .1, .05, .075, SON, GO2, q @ T(rz=t_ * pi / 2) @ T(0, -s / 2, k + .003 * (t_ % 2)), vat=0)
    q = T(2.62, 16.2, SAN + .003); h.tien([(.27, 0), (.34, .22), (.35, .4), (.34, .58), (.27, .8)], SON, '#b87c48', q, n=12); [h.vong(.33, .024, SON, SAT, q @ T(0, 0, z), n=12, m=4) for z in (.16, .64)]
    for k, (a, z) in enumerate(((.31, .05), (.25, .13), (.2, .2))): h.vong(a, .05, SON, (DAY, '#d9c08c')[k % 2], T(-.72, 17.1, SAN + z), n=14, m=5)
    for x, y in ((-1.02, 16.9), (2.86, 17.2)):              # cọc bích buộc tàu
        h.tien([(.13, 0), (.1, .08), (.085, .26), (.15, .32), (.15, .38), (.06, .43)], SON, SAT, T(x, y, SAN), n=10)
    for y in (15.9, 17.6): h.ong([((3.34, y, .25), .11, .11), ((3.34, y, 1.05), .11, .11)], SON, '#53616a', n=8); day((3.2, y, 1.3), (3.34, y, 1.05), 0, n=1)      # đệm chống va mạn tàu
