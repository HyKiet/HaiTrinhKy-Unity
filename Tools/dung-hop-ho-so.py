# Dựng hộp chống nước của chương 2 (cất hồ sơ trước khi rời trạm): thân hộp có lòng thật, nắp vòm gắn bản lề, khóa gài. Ba FBX trong Art/Models: HopChongNuoc, NapHop, KhoaHop.
# Gốc thân hộp ở giữa đáy; gốc nắp ở trục bản lề (mép sau); gốc khóa ở chốt xoay. Số đo chỗ gắn nắp, gắn khóa phải khớp với Scripts/SanKhau/HopKin.cs.
# Chạy: blender -b --factory-startup -P Tools/dung-hop-ho-so.py -- [--anh]     (--anh: chỉ chụp thử vào Screenshots/hop_ho_so.png)
import os, sys, math
import bpy, bmesh
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from hinh import *
from to_ao import to
GOC = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'); anh = '--anh' in sys.argv
bpy.ops.wm.read_factory_settings(use_empty=True)
R, D, C = .98, .64, .36                    # rộng, sâu, cao của thân hộp
BAN_LE = (D / 2 + .012, C + .022)          # trục bản lề: y, z tính từ gốc thân hộp
KHOA_X = .27                               # hai khóa ở x = ±KHOA_X
XANH, XANH2, DEM, THAU, THAU2, GO_, VAI, CAOSU = '#2f6f68', '#3b8279', '#214f4b', '#f4c463', '#d49a42', '#9a6238', '#efdcb0', '#26302f'
DONG = SON      # đồ đồng cũng tô bằng nét cọ: dưới đèn vàng ảnh đồng ngả đỏ, lại đỡ được một vật liệu
def dinh(h, x, y, z, r=.0085, truc='y', dau=1):
    """Đinh tán chỏm cầu bẹt, nhô theo một trục"""
    q = {'x': (.55, 1, 1), 'y': (1, .55, 1), 'z': (1, 1, .55)}[truc]; h.cau(r * q[0], r * q[1], r * q[2], DONG, '#f3cf86', T(x, y, z), u=7, v=4)
def goc_dong(h, sx, sy, z, cao, len_):
    """Miếng đồng ôm góc: hai má đứng, có đinh"""
    x, y = sx * R / 2, sy * D / 2; a = .092
    h.hop(a, .012, cao, DONG, THAU, T(x - sx * (a / 2 - .009), y + sy * .005, z), vat=.004); h.hop(.012, a - .012, cao, DONG, THAU, T(x + sx * .005, y - sy * (a / 2 + .001), z), vat=.004)
    for k in (.024, .068):
        zz = z + (cao * .5); dinh(h, x - sx * k, y + sy * .013, zz); dinh(h, x + sx * .013, y - sy * k, zz, truc='x')
def than():
    h = Hinh('HopChongNuoc'); d = .036
    h.hop(R - .02, D - .02, .03, GO, '#7a4e2e', T(0, 0, .012))
    # Bốn vách ghép ván ngang, mỗi ván một sắc
    for i, (z, cao) in enumerate(((.03, .108), (.139, .108), (.248, .108))):
        mau = (XANH, XANH2, XANH)[i]
        for s in (-1, 1): h.hop(R, d, cao, SON, mau, T(0, s * (D / 2 - d / 2), z), vat=.007, tran=.07); h.hop(d, D - 2 * d - .001, cao, SON, mau, T(s * (R / 2 - d / 2), 0, z), vat=.007, tran=.07)
    # Đế gỗ và nẹp miệng hộp
    for s in (-1, 1): h.hop(R + .03, .03, .05, GO, GO_, T(0, s * (D / 2 + .004), 0), vat=.008); h.hop(.03, D - .023, .05, GO, GO_, T(s * (R / 2 + .004), 0, 0), vat=.008)
    for s in (-1, 1): h.hop(R + .012, d + .008, .016, DONG, THAU2, T(0, s * (D / 2 - d / 2 + .001), C - .005), vat=.004); h.hop(d + .008, D - 2 * d - .012, .016, DONG, THAU2, T(s * (R / 2 - d / 2 + .001), 0, C - .005), vat=.004)
    # Gioăng cao su: nắp ép lên đây thì nước không vào
    for s in (-1, 1): h.hop(R - .012, .017, .014, SON, CAOSU, T(0, s * (D / 2 - d / 2), C + .008), vat=.005, toi=0); h.hop(.017, D - .062, .014, SON, CAOSU, T(s * (R / 2 - d / 2), 0, C + .008), vat=.005, toi=0)
    # Đai đồng ôm trước, sau
    for x in (-KHOA_X, KHOA_X):
        for s in (-1, 1):
            h.hop(.062, .012, C - .055, DONG, THAU, T(x, s * (D / 2 + .004), .048), vat=.004)
            for z in (.085, .155, .225): dinh(h, x, s * (D / 2 + .012), z)
        h.hop(.05, .02, .05, DONG, THAU2, T(x, -D / 2 - .016, .262), vat=.005); h.ong([((x - .02, -D / 2 - .03, .276), .007, .007), ((x + .02, -D / 2 - .03, .276), .007, .007)], DONG, '#f3cf86', n=8)    # móc cho khóa ngoạm vào
        h.ong([((x - .045, BAN_LE[0] + .006, BAN_LE[1] - .004), .012, .012), ((x + .045, BAN_LE[0] + .006, BAN_LE[1] - .004), .012, .012)], DONG, THAU2, n=9)                                             # bản lề
        h.hop(.07, .01, .075, DONG, THAU, T(x, D / 2 + .012, C - .068), vat=.003)
    for sx in (-1, 1):
        for sy in (-1, 1): goc_dong(h, sx, sy, .044, .07, 1); goc_dong(h, sx, sy, C - .083, .075, 1)
        # Quai xách bằng dây thừng luồn qua hai tai đồng
        x = sx * (R / 2 + .006)
        for y in (-.105, .105): h.hop(.014, .055, .065, DONG, THAU, T(x, y, .2), vat=.004); h.vong(.017, .006, DONG, '#f3cf86', T(x + sx * .012, y, .228, ry=pi / 2), n=10, m=5); dinh(h, x + sx * .008, y, .255, truc='x')
        ds = [((x + sx * (.014 + .034 * math.sin(pi * k / 10)), -.105 + .021 * k, .226 - .075 * math.sin(pi * k / 10)), .0125, .0125) for k in range(11)]; h.ong(ds, SON, '#d9b67c', n=8)
        for k in (3, 5, 7): c = ds[k][0]; h.vong(.0125, .004, SON, '#b58a4e', T(*c, rx=pi / 2), n=8, m=4)
    # Lòng hộp lót vải dầu, có gân may
    t = .008; tr, sa = R - 2 * d, D - 2 * d; h.hop(tr - .004, sa - .004, .1, SON, VAI, T(0, 0, .042), vat=.012, toi=0)      # đệm bông kê cao, đồ nằm gần miệng hộp cho dễ thấy
    for x in (-.15, .15): h.hop(.01, sa - .03, .004, SON, '#c9a869', T(x, 0, .1405), vat=0, toi=0)
    h.hop(tr - .03, .01, .004, SON, '#c9a869', T(0, 0, .1408), vat=0, toi=0)
    for s in (-1, 1):
        h.hop(tr, t, C - .062, SON, VAI, T(0, s * (sa / 2 - t / 2), .049), vat=.002, toi=.25); h.hop(t, sa - 2 * t, C - .062, SON, '#e5cf9e', T(s * (tr / 2 - t / 2), 0, .049), vat=.002, toi=.25)
        for x in (-.3, 0, .3): h.hop(.012, .004, C - .075, SON, '#c9a869', T(x, s * (sa / 2 - t - .001), .055), vat=0, toi=0)
    # Biển tên trạm ở mặt trước
    h.hop(.3, .012, .1, DONG, THAU2, T(0, -D / 2 - .004, .15), vat=.005); h.hop(.27, .012, .074, SON, '#f6e7c2', T(0, -D / 2 - .008, .163), vat=.003, toi=0); [h.hop(w_, .003, .007, SON, '#7c2a1f', T(0, -D / 2 - .0155, z_), vat=0) for w_, z_ in ((.19, .208), (.12, .188))]
    for x in (-.139, .139): dinh(h, x, -D / 2 - .012, .2, .006)
    return h
def nap():
    """Nắp vòm: gốc ở trục bản lề, thân nắp chạy về phía trước (-Y), mặt dưới ở z = -0.0"""
    h = Hinh('NapHop'); L = D + .012; day = .062; cong = .085; rr = ((L / 2) ** 2 + cong ** 2) / (2 * cong); a0 = math.asin(L / 2 / rr); yg = -BAN_LE[0]; zt = day + cong - rr; n = 9
    P = lambda a, r=0: (yg + (rr + r) * math.sin(a), zt + (rr + r) * math.cos(a))
    # Vành nắp
    for s in (-1, 1): h.hop(R + .006, .04, day, SON, XANH, T(0, yg + s * (L / 2 - .02), 0), vat=.007); h.hop(.04, L - .081, day, SON, XANH, T(s * (R / 2 - .017), yg, 0), vat=.007)
    for s in (-1, 1): h.hop(R + .02, .012, .02, DONG, THAU2, T(0, yg + s * (L / 2 + .001), .002), vat=.004); h.hop(.012, L - .012, .02, DONG, THAU2, T(s * (R / 2 + .004), yg, .002), vat=.004)
    # Vòm ghép thanh gỗ sơn, hai đầu bịt ván
    for i in range(n):
        a = a0 * (-1 + (2 * i + 1) / n); y, z = P(a, -.024); h.hop(R - .004, 2 * rr * math.sin(a0 / n) + .001, .024, SON, (XANH2, '#357870')[i % 2], T(0, y, z, rx=-a), vat=.005, tran=.05, tho=0)
    for s in (-1, 1):
        b = bmesh.new(); vs = [[b.verts.new((s * (R / 2 - .006) - s * k, *p)) for p in [P(a0 * (-1 + 2 * i / 12), -.026) for i in range(13)] + [(yg + L / 2 - .01, day - .012), (yg - L / 2 + .01, day - .012)]] for k in (0, .024)]
        b.faces.new(vs[0]); b.faces.new(vs[1][::-1]); m = len(vs[0]); [b.faces.new((vs[0][i], vs[1][i], vs[1][(i + 1) % m], vs[0][(i + 1) % m])) for i in range(m)]; bmesh.ops.recalc_face_normals(b, faces=b.faces); b.normal_update(); b.faces.index_update(); h.nhap(b, SON, XANH)
    # Đai đồng vắt qua vòm, trùng hàng với đai trên thân; hai mép vòm viền đồng
    for x, w in ((-KHOA_X, .062), (KHOA_X, .062), (-R / 2 + .016, .04), (R / 2 - .016, .04)):
        k = 10; h.ong([((x, *P(a0 * (-1 + 2 * i / k), .003)), w / 2, .0065) for i in range(k + 1)], DONG, THAU, n=6)
        for i in (1, 3, 5, 7, 9): a = a0 * (-1 + 2 * i / k); y, z = P(a, .010); h.cau(.0085, .0085, .0055, DONG, '#f3cf86', T(x, y, z, rx=-a), u=7, v=4)
    for x in (-KHOA_X, KHOA_X):
        for s in (-1, 1): h.hop(.062, .012, day - .012, DONG, THAU, T(x, yg + s * (L / 2 + .004), .01), vat=.004)
        h.hop(.078, .02, .04, DONG, THAU2, T(x, yg - L / 2 - .012, .016), vat=.005)     # bệ khóa
    # Quai nắp
    y, z = P(0, 0)
    for x in (-.1, .1): h.tien([(.024, 0), (.024, .01), (.014, .016)], DONG, THAU, T(x, y, z - .002), n=10)
    h.ong([((-.1, y, z + .008), .011, .011), ((-.088, y, z + .042), .012, .012), ((-.05, y, z + .056), .015, .015), ((.05, y, z + .056), .015, .015), ((.088, y, z + .042), .012, .012), ((.1, y, z + .008), .011, .011)], GO, '#8a4a2a', n=8)
    # Mặt trong nắp: lót vải, túi vải, hai dây da có khóa
    h.hop(R - .078, L - .078, .008, SON, VAI, T(0, yg, .03), vat=.002, toi=0)
    h.hop(R - .15, .27, .008, SON, '#d8b983', T(0, yg - .12 + .245, .0225), vat=.003, toi=0); h.hop(R - .15, .022, .01, SON, '#8a5a3a', T(0, yg - .12 + .11, .020), vat=.003, toi=0)     # túi vải đựng giấy
    for x in (-.2, .2): h.hop(.034, L - .1, .006, SON, '#8a5a3a', T(x, yg, .0165), vat=.002, toi=0); h.hop(.052, .04, .006, DONG, '#f3cf86', T(x, yg - .06, .0125), vat=.002); h.hop(.03, .018, .007, SON, '#6d4329', T(x, yg - .06, .0118), vat=0, toi=0)
    return h
def khoa():
    """Khóa gài lúc đang đóng: treo xuống từ chốt, móc ở dưới"""
    h = Hinh('KhoaHop'); h.ong([((-.036, 0, 0), .0085, .0085), ((.036, 0, 0), .0085, .0085)], DONG, THAU2, n=8)
    for x in (-.022, .022): h.hop(.011, .009, .085, DONG, THAU, T(x, 0, -.088), vat=.003)
    h.hop(.056, .012, .04, DONG, '#f0c46a', T(0, -.004, -.075), vat=.004); h.hop(.056, .02, .012, DONG, THAU, T(0, -.012, -.1), vat=.004); h.cau(.007, .005, .007, DONG, '#fff0c2', T(0, -.012, -.055), u=7, v=4)
    return h
os_ = [f().xong() for f in (than, nap, khoa)]; to(os_[:1], tam=.32, so=28, dam=.55, dat=-.001); to(os_[1:2], tam=.2, so=20, dam=.45, dat=-5)
print('[hop-ho-so]', {o.name: (sum(len(p.vertices) - 2 for p in o.data.polygons), [m.name for m in o.data.materials]) for o in os_})
if anh:
    s = bpy.context.scene; s.render.engine = 'BLENDER_WORKBENCH'; s.display.shading.light = 'STUDIO'; s.display.shading.color_type = 'VERTEX'; s.display.shading.show_shadows = True; s.display.shading.show_cavity = True; s.view_settings.view_transform = 'Standard'; s.world = bpy.data.worlds.new('w')
    hop_, nap_, k_ = os_; ds = []
    for i, goc in enumerate((-1.95, -.5, 0)):
        for o in os_:
            c = o.copy(); s.collection.objects.link(c); M = Matrix.Translation((i * 1.35, 0, 0))
            if o is nap_: M = M @ Matrix.Translation((0, *BAN_LE)) @ Matrix.Rotation(goc, 4, 'X')
            if o is k_:
                for x in (-KHOA_X, KHOA_X): e = c if x < 0 else c.copy(); (x > 0 and s.collection.objects.link(e)); e.matrix_world = M @ Matrix.Translation((0, *BAN_LE)) @ Matrix.Rotation(goc, 4, 'X') @ Matrix.Translation((x, -2 * BAN_LE[0] - .02, .03)) @ Matrix.Rotation(-1.9 if goc else 0, 4, 'X')
            else: c.matrix_world = M
    for o in os_: s.collection.objects.unlink(o)
    cam = bpy.data.objects.new('m', bpy.data.cameras.new('m')); s.collection.objects.link(cam); s.camera = cam; cam.data.type = 'ORTHO'; cam.data.ortho_scale = 4.3; c = V((1.35, 0, .4)); d = V((-.25, -1, .62)).normalized(); cam.location = c + d * 8; cam.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler()
    s.render.resolution_x, s.render.resolution_y = 1600, 760; s.render.filepath = os.path.join(GOC, 'Screenshots', 'hop_ho_so.png'); bpy.ops.render.render(write_still=True)
else:
    for o in os_:
        bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.ops.export_scene.fbx(filepath=os.path.join(GOC, 'Assets', 'HaiTrinhKy', 'Art', 'Models', o.name + '.fbx'), use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', colors_type='LINEAR', bake_anim=False)
