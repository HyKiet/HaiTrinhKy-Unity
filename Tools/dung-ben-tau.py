# Dựng cầu gỗ ở bến đảo Hoàng Sa (dùng chung cho cảnh 1B và lúc ghe cập bến cuối hải trình) và chiếc tàu buôn nước ngoài đi ngang ngoài khơi.
# Chạy: blender -b --factory-startup -P Tools/dung-ben-tau.py -- [cau|tau ...] [--anh]     (--anh: chỉ chụp thử vào Screenshots/dung_<tên>.png)
#
# Cầu gỗ: gốc ở mép cát (IslandGame.dock), chạy dọc -y (= +z trong Unity). DOC, SAN phải khớp IslandGame.CauDoc và chỗ đặt trong IslandBuilder.
# Tàu buôn: dáng chung của tàu buồm vuông ba cột châu Âu nửa đầu thế kỷ 19, mũi ở +x (= -x trong Unity). Phần sáng tác: kích thước, màu sơn. TODO(su): sử liệu cần nêu tàu nước nào thì mới được treo cờ và đặt tên;
# hiện chỉ có dải đuôi nheo trơn, không cờ, không chữ.
import os, sys, math, random
import bpy, bmesh
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from hinh import *
import to_ao
GOC = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'); ART = os.path.join(GOC, 'Assets', 'HaiTrinhKy', 'Art'); doi = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []; thu = '--anh' in doi; viec = [x for x in doi if x[0] != '-'] or ['cau', 'tau']
r = random.Random(11); GOS = ('#b98554', '#a97346', '#c79762', '#9b6a42'); DAY = '#d9c08d'; COT = '#7d5535'
def tron(t): t = max(0, min(1, t)); return t * t * (3 - 2 * t)
def noi(a, b, t): return a + (b - a) * t
def day(h, a, b, k=.014, vong=0, mau=DAY, n=4, doan=1): a, b = V(a), V(b); h.ong([(a + (b - a) * (i / doan) - V((0, 0, vong * math.sin(pi * i / doan))), k, k) for i in range(doan + 1)], SON, mau, n=n, toi=0, nap=False)
def xuat(ten, os_):
    if thu: chup(ten, os_); return
    bpy.ops.object.select_all(action='DESELECT')
    for o in os_: o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=os.path.join(ART, 'Models', ten + '.fbx'), use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', colors_type='LINEAR', bake_anim=False)
    print('[ben]', ten, {o.name: sum(len(p.vertices) - 2 for p in o.data.polygons) for o in os_})
def chup(ten, os_):
    s = bpy.context.scene; s.render.engine = 'BLENDER_EEVEE'; s.view_settings.view_transform = 'Standard'; w = bpy.data.worlds.new('w'); s.world = w; w.use_nodes = True; bg = next(n for n in w.node_tree.nodes if n.type == 'BACKGROUND'); bg.inputs[0].default_value = (.42, .56, .74, 1); bg.inputs[1].default_value = .75
    for m in bpy.data.materials:
        m.use_nodes = True; nt = m.node_tree; nt.nodes.clear(); a = nt.nodes.new('ShaderNodeVertexColor'); a.layer_name = 'Mau'; o = nt.nodes.new('ShaderNodeOutputMaterial'); b = nt.nodes.new('ShaderNodeEmission' if m.name.startswith('SANG') else 'ShaderNodeBsdfDiffuse'); g = nt.nodes.new('ShaderNodeGamma'); g.inputs[1].default_value = 2.2; nt.links.new(a.outputs[0], g.inputs[0]); nt.links.new(g.outputs[0], b.inputs[0]); nt.links.new(b.outputs[0], o.inputs[0])
    n = bpy.data.objects.new('n', bpy.data.lights.new('n', 'SUN')); s.collection.objects.link(n); n.data.energy = 3.1; n.rotation_euler = (math.radians(52), 0, math.radians(-38)); p = [o.matrix_world @ V(c) for o in os_ for c in o.bound_box]; lo, hi = V([min(q[i] for q in p) for i in range(3)]), V([max(q[i] for q in p) for i in range(3)]); c = (lo + hi) / 2
    cam = bpy.data.objects.new('m', bpy.data.cameras.new('m')); s.collection.objects.link(cam); s.camera = cam; cam.data.lens = 50; cam.data.clip_end = 400
    for k, (d, z) in enumerate((((.7, -1, .3), 1.35), ((-.9, -.8, .22), 1.35))): d = V(d).normalized(); cam.location = c + d * (hi - lo).length * z; cam.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler(); s.render.resolution_x, s.render.resolution_y = 1100, 900; s.render.filepath = os.path.join(GOC, 'Screenshots', f'dung_{ten}{k}.png'); bpy.ops.render.render(write_still=True)

# ---------- Cầu gỗ ----------
DOC, SAN, DAI = 5.0, .88, 17.2   # dốc lên dài 5 m, mặt cầu cao hơn gốc 0,88 m, đầu cầu cách gốc 17,2 m
def cau():
    h = Hinh('CauGo'); W = 2.1
    def cao(d): return SAN * tron(d / DOC) if d < DOC else SAN
    def van(c, dai, rong, goc, doc=0): h.hop(dai, rong, .07, GO, r.choice(GOS), T(c[0], c[1], c[2] - .07, rz=goc, rx=doc) @ T(r.uniform(-.045, .045), 0, r.uniform(-.008, .008), rz=r.uniform(-.014, .014)), vat=.014, tho=0, toi=.1, tran=.09)
    d = .16
    while d < DAI - 2.7: b = r.uniform(.25, .31); k = (cao(d + .1) - cao(d - .1)) / .2; van((0, -d, cao(d)), W + r.uniform(-.06, .08), b - .022, 0, -math.atan(k)); d += b
    x = -2.55   # đầu cầu chữ T: ván lát dọc hướng cầu
    while x < 2.6: b = r.uniform(.27, .33); van((x, -DAI + 1.32, SAN + .012), 2.62 + r.uniform(-.05, .05), b - .022, pi / 2); x += b
    for s in (-.72, 0, .72): h.ong([((s, -t, cao(t) - .17), .075, .085) for t in (0, 1.2, 2.5, 3.8, DOC, 8, 11, DAI - .2)], GO, '#8a5d3a', n=6, tho=1, toi=.2)
    for y in (-DAI + .35, -DAI + 2.3): h.ong([((-2.6, y, SAN - .16), .085, .085), ((2.6, y, SAN - .16), .085, .085)], GO, '#8a5d3a', n=6, tho=0)
    # Cọc từng cặp: đầu cọc nhô cao, buộc dây thừng, giằng chéo bên dưới
    def coc(x, y, dinh, R=.115): z = -4.6; e = r.uniform(-.03, .03); h.ong([((x, y, z), R * 1.12, R * 1.12), ((x + e, y, 0), R * 1.05, R * 1.05), ((x + e * .5, y + e, dinh - .06), R, R), ((x + e * .5, y + e, dinh), R * .72, R * .72)], GO, COT, n=8, tho=2, toi=.35); return V((x + e * .5, y + e, dinh))
    cap = [(d, cao(d) + 1.02) for d in (.5, 3.1, 5.9, 8.7, 11.5)]; dau = {-1: [], 1: []}
    for d, z in cap:
        for s in (-1, 1):
            p = coc(s * (W / 2 + .1), -d, z); dau[s].append(p)
            for q in (.16, .2, .24, .28): h.vong(.125, .021, SON, DAY, T(p.x, p.y, z - q), n=12, m=5)
            for q in (.0, .045): h.vong(.128, .022, SON, DAY, T(p.x, p.y, cao(d) - .2 + q), n=12, m=5)
        h.ong([((-W / 2 - .3, -d, cao(d) - .3), .07, .07), ((W / 2 + .3, -d, cao(d) - .3), .07, .07)], GO, '#8a5d3a', n=6, tho=0)
        if d > 3: h.ong([((-W / 2 - .1, -d, -1.5), .045, .045), ((W / 2 + .1, -d, cao(d) - .42), .045, .045)], GO, '#7a5233', n=6, tho=0); h.ong([((W / 2 + .1, -d + .1, -1.5), .045, .045), ((-W / 2 - .1, -d + .1, cao(d) - .42), .045, .045)], GO, '#7a5233', n=6, tho=0)
    goc = [coc(s * 2.55, y, SAN + (1.05 if y > -DAI + 1 else .62), .13) for s in (-1, 1) for y in (-DAI + 2.45, -DAI + .3)]
    for i, p in enumerate(goc):
        for q in (.16, .205, .25): h.vong(.142, .023, SON, DAY, T(p.x, p.y, p.z - q), n=12, m=5)
    for s in (-1, 1):   # tay vịn dây thừng võng giữa các cọc
        ds = dau[s] + [goc[0 if s < 0 else 2]]
        for a, b in zip(ds, ds[1:]): day(h, a - V((0, 0, .22)), b - V((0, 0, .22)), .02, .13, n=5, doan=7)
    for i in range(4): h.hop(.27, 1.75, .05, GO, r.choice(GOS), T((i - 1.5) * .285, -DAI - .42, SAN + .13, rx=-.12), vat=.012, tho=1)   # ván bắc từ đầu cầu sang mạn ghe
    for q in (-.5, .3): h.hop(1.12, .09, .06, GO, '#8a5d3a', T(0, -DAI - .42 + q, SAN + .085 - q * .12, rx=-.12), vat=.012)
    # Đồ trên cầu: cuộn dây, thúng, sào dài, đèn lồng treo đầu cầu
    for i in range(4): h.vong(.27 - .02 * i, .034, SON, r.choice((DAY, '#c9a86c')), T(1.95, -DAI + 1.9, SAN + .04 + i * .055), n=18, m=6)
    h.tien([(.2, 0), (.29, .12), (.31, .26), (.285, .27), (.26, .1), (.02, .07)], SON, '#c99f62', T(-1.95, -DAI + 1.75, SAN + .012), n=16)
    for i in range(9): a = i * 2.4; h.cau(.07, .07, .06, SON, r.choice(('#8fae62', '#a9c07a', '#d8b45c')), T(-1.95 + .13 * math.cos(a), -DAI + 1.75 + .13 * math.sin(a), SAN + .24), u=7, v=5)
    h.ong([((-2.5, -DAI + 2.3, SAN + .06), .03, .03), ((2.2, -DAI + 2.55, SAN + .07), .024, .024)], SON, '#cfae62', n=6)
    p = goc[0]; h.ong([(p - V((0, 0, .05)), .03, .03), (p + V((0, 0, .7)), .028, .028), (p + V((.12, 0, .86)), .024, .024), (p + V((.42, 0, .84)), .02, .02)], GO, COT, n=6); Q = T(p.x + .4, p.y, p.z + .42)
    h.ong([((0, 0, .42), .006, .006), ((0, 0, .3), .006, .006)], SON, COT, Q, n=4); h.tien([(.06, .02), (.13, .08), (.15, .16), (.13, .24), (.06, .3)], SANG, '#f0a04a', Q, n=10, toi=.25); h.tien([(.07, -.01), (.07, .03)], SON, '#8a5230', Q, n=10); h.tien([(.07, .29), (.075, .33)], SON, '#8a5230', Q, n=10)
    o = h.xong('CauGo'); to_ao.to([o], tam=.7, so=16, dam=.55); xuat('CauGo', [o])

# ---------- Tàu buôn ----------
def tau():
    L, B = 27., 3.5; N = 26; DEN, KEM, VANG, DONG_, NAU = '#2b3442', '#ecdcb6', '#d9a648', '#a9623f', '#8a5a38'
    def b_mep(t): return B * (noi(.74, 1, tron(t / .35)) if t < .35 else 1 if t < .6 else max(.03, 1 - ((t - .6) / .4) ** 2.3))
    def b_nuoc(t): return B * .97 * (noi(.22, 1, tron(t / .4)) if t < .4 else 1 if t < .55 else max(.02, 1 - ((t - .55) / .45) ** 1.6))
    def mep(t): q = 2 * t - 1; return 3.0 + (1.55 if q < 0 else 1.15) * abs(q) ** 2.2
    def P(t, k):   # k: 0 sống đáy, 1 mặt nước, 2 mép mạn
        zm = mep(t)
        if k <= 1: z = noi(-2.1, .1, k); y = b_nuoc(t) * (noi(.12, 1, math.sin(k * pi / 2) ** .8))
        else: q = k - 1; z = noi(.1, zm, q); y = noi(b_nuoc(t), b_mep(t), tron(q * 1.15)) * (1 + .05 * math.sin(q * pi))
        x = noi(-L / 2, L / 2, t); x += max(0, z) * .42 * tron((t - .8) / .2) - max(0, z - 1.1) * .5 * tron((.14 - t) / .14) - max(0, -z) * .7 * tron((t - .85) / .15); return V((x, y, z))
    h = Hinh('Than')
    dai = [(0, .5, DONG_), (.5, 1, '#b56c46'), (1, 1.05, KEM), (1.05, 1.34, DEN), (1.34, 1.42, DEN), (1.42, 1.62, KEM), (1.62, 1.68, VANG), (1.68, 1.86, DEN), (1.86, 1.93, '#394557'), (1.93, 2, VANG)]
    for a, b, m in dai:
        for s in (-1, 1):
            bm = bmesh.new(); v = [[bm.verts.new((p.x, p.y * s, p.z)) for p in (P(i / N, a), P(i / N, b))] for i in range(N + 1)]
            for p, q in zip(v, v[1:]): bm.faces.new((p[0], q[0], q[1], p[1]) if s < 0 else (p[1], q[1], q[0], p[0]))
            bm.normal_update(); bm.faces.index_update(); h.nhap(bm, SON, m, toi=.12, tran=.02, tho=0)
    k = [i * 2 / 10 for i in range(11)]; ds = [P(0, q) for q in k]; bm = bmesh.new(); vs = [bm.verts.new((p.x, p.y, p.z)) for p in ds] + [bm.verts.new((p.x, -p.y, p.z)) for p in ds[::-1]]; bm.faces.new(vs); bm.normal_update(); bm.faces.index_update(); h.nhap(bm, SON, DEN, toi=.2)   # vách đuôi
    # Đuôi tàu: hàng cửa sổ khoang thuyền trưởng, phào vàng, đèn đuôi
    zd = mep(0); xd = P(0, 1.7).x
    for i in range(5): y = (i - 2) * .92; h.hop(.12, .68, .74, SON, KEM, T(xd - .16, y, zd - 1.36), vat=.02); h.hop(.1, .5, .56, SANG, '#ffcf7a', T(xd - .2, y, zd - 1.27), vat=.01, toi=.3); h.hop(.12, .04, .6, SON, KEM, T(xd - .22, y, zd - 1.29), vat=0); h.hop(.12, .52, .04, SON, KEM, T(xd - .22, y, zd - 1.01), vat=0)
    for z, w, d in ((-1.5, 5.0, .34), (-.5, 5.1, .36)): h.hop(d, w, .1, SON, VANG, T(xd - .12, 0, zd + z), vat=.03)
    h.hop(.22, 1.5, .34, SON, VANG, T(xd - .3, 0, zd - 2.05), vat=.08); h.tien([(.03, 0), (.03, .5), (.16, .55), (.19, .75), (.16, .98), (.05, 1.08), (.02, 1.2)], SON, VANG, T(xd - .1, 0, zd), n=8); h.tien([(.15, .6), (.165, .76), (.15, .93)], SANG, '#ffcf7a', T(xd - .1, 0, zd), n=8, toi=0)
    # Mép mạn, sàn: boong giữa thấp, boong lái và mũi cao
    for s in (-1, 1): h.ong([(V((p.x, p.y * s, p.z + .05)), .13, .09) for p in (P(i / N, 2) for i in range(N + 1))], GO, NAU, n=6, tho=0, toi=0)
    def san(t0, t1, ha, n=10):
        bm = bmesh.new(); v = []
        for i in range(n + 1): t = noi(t0, t1, i / n); p = P(t, 2); z = mep(t) - ha; v.append([bm.verts.new((p.x if .02 < t < .98 else p.x * .985, y * (p.y - .06), z)) for y in (-1, -.5, 0, .5, 1)])
        for p, q in zip(v, v[1:]):
            for j in range(4): bm.faces.new((p[j], q[j], q[j + 1], p[j + 1]))
        bm.normal_update(); bm.faces.index_update(); h.nhap(bm, SAN_, '#d9b483', toi=0, tho=0)
    SAN_ = GO; san(.0, .3, .55); san(.3, .8, 1.05); san(.8, .985, .5)
    for t, a, b in ((.3, .55, 1.05), (.8, .5, 1.05)): p = P(t, 2); z = mep(t); h.hop(.1, 2 * p.y - .1, b - a + .05, GO, NAU, T(p.x, 0, z - b), vat=.01)
    p = P(.3, 2); z = mep(.3) - .55; h.ong([((p.x, -p.y + .1, z + .75), .05, .05), ((p.x, p.y - .1, z + .75), .05, .05)], SON, KEM, n=6)
    for i in range(11): y = noi(-p.y + .2, p.y - .2, i / 10); h.tien([(.05, 0), (.03, .1), (.055, .3), (.03, .5), (.045, .75)], SON, KEM, T(p.x, y, z), n=6)
    X = lambda t: noi(-L / 2, L / 2, t); z1 = mep(.5) - 1.05
    h.hop(3.2, 2.3, 1.25, SON, KEM, T(X(.13), 0, mep(.13) - .55), vat=.05); h.hop(3.5, 2.6, .12, GO, NAU, T(X(.13), 0, mep(.13) + .7), vat=.03)   # nhà lái
    for y in (-1.16, 1.16):
        for q in (-.95, 0, .95): h.hop(.5, .06, .5, SANG, '#ffcf7a', T(X(.13) + q, y, mep(.13) - .12), vat=.01, toi=.2)
    Q = T(X(.255), 0, mep(.25) - .55); h.hop(.12, .5, .8, GO, NAU, Q, vat=.02); h.vong(.5, .04, GO, NAU, Q @ T(-.14, 0, .85, ry=pi / 2), n=16, m=5)
    for k_ in range(8): a = k_ * pi / 4; h.ong([(Q @ V((-.14, 0, .85)), .025, .025), (Q @ V((-.14, .66 * math.cos(a), .85 + .66 * math.sin(a))), .02, .02)], GO, '#a87548', n=5)
    h.hop(2.6, 1.9, .3, GO, NAU, T(X(.5), 0, z1), vat=.04); h.hop(2.3, 1.6, .06, SON, '#5b6470', T(X(.5), 0, z1 + .3), vat=.01); h.hop(1.5, 1.3, .28, GO, NAU, T(X(.7), 0, z1), vat=.04)   # nắp hầm hàng
    for q, y in ((.42, -1.9), (.45, -2.2), (.44, 2.1), (.6, 2.2), (.62, -2.1)): h.hop(.75, .7, .62, GO, r.choice(('#b98554', '#a97346')), T(X(q), y, z1, rz=r.uniform(-.2, .2)), vat=.04)
    for q, y in ((.57, -2.2), (.585, -1.75), (.39, 2.1)): h.tien([(.24, 0), (.31, .22), (.32, .4), (.31, .58), (.24, .8)], GO, '#9b6a42', T(X(q), y, z1), n=10, tho=2)
    h.ong([((X(.6) + 1.7 * q, 0, z1 + .95 + .25 * abs(q) ** 2.5), .06 + .55 * (1 - abs(q) ** 2.6), .42 * (1 - abs(q) ** 3) + .04) for q in (-1, -.8, -.45, 0, .45, .8, 1)], SON, KEM, n=10, tho=0)   # xuồng úp trên giá
    for q in (-.9, .9): h.hop(.12, 1.2, .6, GO, NAU, T(X(.6) + q, 0, z1), vat=.02)
    # Mũi: xà mũi, hình cuộn mạ vàng, neo
    m0 = P(1, 2); x0 = V((m0.x - 1.4, 0, m0.z - .1)); x1 = V((m0.x + 6.2, 0, m0.z + 2.5)); h.ong([(x0, .26, .26), (noi(x0, x1, .55), .2, .2), (x1, .08, .08)], GO, NAU, n=8, tho=0)
    h.ong([((m0.x - .5, 0, m0.z - 1.6), .16, .2), ((m0.x + .25, 0, m0.z - .95), .2, .2), ((m0.x + .8, 0, m0.z - .35), .2, .22), ((m0.x + 1.05, 0, m0.z + .1), .1, .12)], SON, VANG, n=8); h.vong(.2, .08, SON, VANG, T(m0.x + .9, 0, m0.z + .12, rx=pi / 2), n=12, m=6)
    for s in (-1, 1): p = P(.9, 1.72); Q = T(p.x, (p.y + .12) * s, p.z - .1); h.ong([((0, 0, .75), .05, .05), ((0, 0, -.6), .06, .06)], SON, '#59606a', Q, n=6); h.ong([((-.5, 0, -.3), .02, .03), ((-.3, 0, -.58), .06, .05), ((0, 0, -.68), .07, .06), ((.3, 0, -.58), .06, .05), ((.5, 0, -.3), .02, .03)], SON, '#59606a', Q, n=6)
    than = h.xong('Than', goc=38)

    # Cột, xà, buồm, dây
    c = Hinh('Cot'); b_ = Hinh('Buom')
    def buom(x, z, wt, wb, H, no):
        nx, nz = 9, 6; bm = bmesh.new(); g = []
        for i in range(nz + 1):
            v = i / nz; f = math.sin(pi * (.08 + .8 * v ** .85)); g.append([bm.verts.new((x + no * f * (1 - (u * .92) ** 2) + .1, noi(wt, wb, v) / 2 * u, z - H * v + .11 * H * (1 - u * u) * v ** 3)) for u in (2 * j / nx - 1 for j in range(nx + 1))])
        for p, q in zip(g, g[1:]):
            for j in range(nx): bm.faces.new((p[j], p[j + 1], q[j + 1], q[j]))
        bm.normal_update(); bm.faces.index_update(); b_.nhap(bm, SON, '#f6ecd2', toi=.2, tran=.03, tho=2)
        day(b_, (x + .1, -wt / 2, z), (x + .12, -wb / 2, z - H), .03, n=4); day(b_, (x + .1, wt / 2, z), (x + .12, wb / 2, z - H), .03, n=4)
    def xa(x, z, w): c.ong([((x, -w / 2 - .25, z), .035, .035), ((x, -w / 4, z), .1, .1), ((x, 0, z), .13, .13), ((x, w / 4, z), .1, .1), ((x, w / 2 + .25, z), .035, .035)], GO, NAU, n=6, tho=1, toi=0)
    cot = {'mui': (X(.785), 21.5, 1.), 'giua': (X(.51), 24, 1.1), 'lai': (X(.235), 18.5, .78)}
    for ten, (x, H, w) in cot.items():
        z0 = mep((x + L / 2) / L) - 1; c.ong([((x, 0, z0 - .3), .27 * w, .27 * w), ((x - .05, 0, z0 + H * .42), .22 * w, .22 * w), ((x - .15, 0, z0 + H * .74), .13 * w, .13 * w), ((x - .3, 0, z0 + H), .05, .05)], GO, '#a87548', n=8, tho=2, toi=.12)
        for q in (.42, .72): c.tien([(.5 * w, 0), (.85 * w, .16), (.85 * w, .24)], GO, NAU, T(x - .08, 0, z0 + H * q), n=10, bet=.9)
        for q, wt, wb, hs, no in ((.4, 8.6, 9.6, 5.6, 1.5), (.67, 7, 8.7, 5.9, 1.35), (.86, 5, 6.7, 4.1, .95), (.965, 3.5, 4.8, 2.4, .6)):
            if ten == 'lai' and q == .4: continue
            z = z0 + H * q; xt = x + .3 * w; xa(xt, z + .06, wt * w); hs *= H / 24; buom(xt, z, wt * w * .97, wb * w * .97, hs, no * w)
        for s in (-1, 1):   # dây chằng hai bên mạn, có thang dây
            t = (x + L / 2) / L; dinh = V((x - .08, s * .3 * w, z0 + H * .42)); chan = [P(t - .035 + k_ * .024, 1.95) for k_ in range(4)]; chan = [V((p.x, (p.y + .1) * s, p.z)) for p in chan]
            for p in chan: day(c, p, dinh, .028, mau='#4a4038', n=3)
            for i in range(1, 11): u = i / 12; day(c, noi(chan[0], dinh, u), noi(chan[-1], dinh, u), .016, mau='#4a4038', n=3)
            day(c, V((x - 1.7, s * (P(t - .06, 2).y), mep(t))), V((x - .15, 0, z0 + H * .74)), .02, mau='#4a4038', n=3)
        cot[ten] = (x, H, w, z0)
    # Buồm lái hình thang và ba buồm tam giác trước mũi
    def tam_giac(ds, no):
        a, b, d = map(V, ds); n = 6; bm = bmesh.new(); g = []
        for i in range(n + 1): u = i / n; p, q = noi(a, b, u), noi(a, d, u); g.append([bm.verts.new(noi(p, q, j / max(1, i)) + V((0, no * math.sin(pi * u) * math.sin(pi * j / max(1, i)) if i else 0, 0))) for j in range(i + 1)])
        for i in range(n):
            for j in range(i + 1):
                bm.faces.new((g[i][j], g[i + 1][j], g[i + 1][j + 1]))
                if j < i: bm.faces.new((g[i][j], g[i + 1][j + 1], g[i][j + 1]))
        bm.normal_update(); bm.faces.index_update(); b_.nhap(bm, SON, '#f6ecd2', toi=.15, tran=.03, tho=2)
    xm, Hm, wm, zm = cot['mui']; dinh = V((xm - .1, 0, zm + Hm * .72))
    for q, cao, lui in ((1, .93, 3.6), (.72, .8, 3.2), (.42, .62, 2.8)): a = noi(x0, x1, q); b2 = noi(a, dinh, cao); day(c, a, dinh + V((0, 0, (q - .4) * 2)), .025, mau='#4a4038', n=3); tam_giac((b2, a + (dinh - a) * .06, V((noi(a, dinh, .06).x - lui, .25, a.z + .5))), .55)
    xl, Hl, wl, zl = cot['lai']; g0, g1, g2, g3 = V((xl - .3, 0, zl + 7.6)), V((xl - 4.6, .5, zl + 9.9)), V((xl - .3, 0, zl + 2.2)), V((xl - 6.4, .7, zl + 2.5)); bm = bmesh.new(); g = [[bm.verts.new(noi(noi(g0, g1, i / 6), noi(g2, g3, i / 6), j / 6) + V((0, .8 * math.sin(pi * i / 6) * math.sin(pi * j / 6), 0))) for i in range(7)] for j in range(7)]
    for p, q in zip(g, g[1:]):
        for j in range(6): bm.faces.new((p[j], p[j + 1], q[j + 1], q[j]))
    bm.normal_update(); bm.faces.index_update(); b_.nhap(bm, SON, '#f6ecd2', toi=.15, tran=.03, tho=2)
    for a, b in ((g0 + V((.4, 0, -.2)), g1 + V((-.5, .06, .28))), (g2 + V((.4, 0, -.1)), g3 + V((-.6, .06, -.12)))): c.ong([(a, .1, .1), (noi(a, b, .5), .1, .1), (b, .05, .05)], GO, NAU, n=6, tho=0)
    for a, b in ((('giua', .72), ('mui', .42)), (('lai', .72), ('giua', .42)), (('giua', .42), ('mui', .03)), (('lai', .42), ('giua', .03))): (xa_, Ha, _, za), (xb, Hb, _, zb) = cot[a[0]], cot[b[0]]; day(c, (xa_, 0, za + Ha * a[1]), (xb + .2, 0, zb + Hb * b[1]), .026, mau='#4a4038', n=3)
    xg, Hg, _, zg = cot['giua']; p = V((xg - .3, 0, zg + Hg)); c.ong([(p - V((.1 + i * .62, .22 * math.sin(i * 1.1) * i / 5, .12 + .05 * i)), .012, .16 * (1 - i / 7.5)) for i in range(7)], SON, '#c8573a', n=4, toi=0)   # đuôi nheo trơn
    cb = c.xong('Cot', goc=50); bb = b_.xong('Buom', goc=70); to_ao.to([than], tam=1.6, so=16, dam=.6, dat=-9); to_ao.to([bb], tam=2.6, so=12, dam=.38, khac=[cb], dat=-9); xuat('TauNuocNgoai', [than, cb, bb])

for x in viec: bpy.ops.wm.read_factory_settings(use_empty=True); r.seed(11); {'cau': cau, 'tau': tau}[x]()
