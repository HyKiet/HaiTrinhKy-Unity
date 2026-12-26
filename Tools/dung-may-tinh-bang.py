# Máy tính bảng của Phòng Lưu trữ: bao da xanh bọc góc đồng, máy kê nghiêng về phía người đọc, ống chiếu ở mép trên (nơi Đại diện phản biện hiện ra), bút cài bên phải, màn hình vẽ hải đồ.
# Xuất Art/Models/MayTinhBang.fbx và Art/Textures/T_ManHinhMay.png. Màn hình phải là vật liệu thứ hai của khối: MayChieu.cs đổi độ sáng theo số thứ tự đó.
# Chạy: blender -b --factory-startup -P Tools/dung-may-tinh-bang.py [-- --anh]
import math, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh, numpy as np
from hinh import *
from giay import Giay, nhoe, hx3
GOC = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')); W, H = 1024, 704
bpy.ops.wm.read_factory_settings(use_empty=True)

# ── Màn hình ──
g = Giay(W, H, '#0d3440', 5); r = np.random.default_rng(8); y, x = np.mgrid[0:H, 0:W].astype(float); g.a *= (1.18 - .42 * y / H)[..., None]
def bo(x0, y0, x1, y1, k, n=8): return [(cx + k * math.cos(a), cy + k * math.sin(a)) for cx, cy, q in ((x1 - k, y0 + k, -pi / 2), (x1 - k, y1 - k, 0), (x0 + k, y1 - k, pi / 2), (x0 + k, y0 + k, pi)) for a in (q + pi / 2 * i / n for i in range(n + 1))]
KEM, NGOC, VANG = '#f6efd8', '#6fe0d4', '#f3c25a'
g.to(bo(0, 0, W, 70, 1), '#0a2731', .85); g.net([(0, 70), (W, 70)], 2.5, VANG, .55); g.vong(46, 35, 17, 3.5, VANG); g.to([(46, 21), (51, 35), (46, 49), (41, 35)], VANG); g.chu(78, 47, 'PHÒNG LƯU TRỮ', 30, KEM, .95, gian=1.08)
for i in range(4): g.to(bo(842 + i * 13, 46 - 7 * (i + 1), 850 + i * 13, 48, 2), KEM, .85)
g.net(bo(918, 22, 976, 48, 6) + [bo(918, 22, 976, 48, 6)[0]], 3, KEM, .85); g.to(bo(924, 28, 960, 42, 3), NGOC, .95); g.to(bo(979, 30, 984, 40, 2), KEM, .85)
# Hải đồ: ô lưới, đường đẳng sâu quanh hai cụm đảo, tuyến đi chấm vàng, hoa gió
X0, Y0, X1, Y1 = 26, 94, 664, 676; trong = bo(X0, Y0, X1, Y1, 16); phu, a, b, c, d = g.hinh([trong]); g._to(phu * .95, '#10505c', a, b, c, d); o_ = np.zeros((H, W)); o_[a:b, c:d] = phu
do_ = sum(k * np.exp(-(((x - u) / s) ** 2 + ((y - v) / (s * e)) ** 2)) for u, v, s, e, k in ((235, 235, 88, .8, 1), (330, 262, 58, .9, .7), (430, 470, 120, .75, 1), (520, 540, 60, 1, .7), (355, 520, 55, .9, .6), (560, 210, 46, .8, .35)))
do_ += .10 * nhoe(r.normal(0, 1, (H, W)), 26) / .02 * .16; g._to(np.clip(do_ * .55, 0, .5) * o_, '#2fa6a4', 0, H, 0, W)
gy, gx = np.gradient(do_); doc = np.hypot(gx, gy) + 1e-6
for m, k in ((.16, .35), (.30, .5), (.46, .65), (.64, .8), (.84, 1)): g._to(np.clip(1.6 - np.abs(do_ - m) / doc, 0, 1) * o_ * k * .8, NGOC, 0, H, 0, W)
for i in range(1, 8): g.net([(X0 + i * 80, Y0 + 3), (X0 + i * 80, Y1 - 3)], 1.4, NGOC, .16); g.net([(X0 + 3, Y0 + i * 80), (X1 - 3, Y0 + i * 80)], 1.4, NGOC, .16) if i < 8 and Y0 + i * 80 < Y1 else None
tuyen = [(70 + 520 * t, 640 - 455 * t + 95 * math.sin(t * 5.2)) for t in np.linspace(0, .93, 25)]
for p, q in zip(tuyen[::2], tuyen[1::2]): g.net([p, q], 6, VANG, .95)
for u, v in (tuyen[0], tuyen[12], tuyen[-1]): g.to([(u, v - 17), (u + 12, v), (u, v + 17), (u - 12, v)], '#0a2731', .9); g.to([(u, v - 11), (u + 8, v), (u, v + 11), (u - 8, v)], VANG)
u, v = 590, 602
for i in range(8): q = i * pi / 4; l = 44 if i % 2 == 0 else 27; g.to([(u + l * math.sin(q), v - l * math.cos(q)), (u + 8 * math.sin(q + .8), v - 8 * math.cos(q + .8)), (u, v)], KEM, .95); g.to([(u + l * math.sin(q), v - l * math.cos(q)), (u + 8 * math.sin(q - .8), v - 8 * math.cos(q - .8)), (u, v)], VANG, .8)
g.vong(u, v, 33, 2.4, KEM, .7); g.net(trong + trong[:1], 3, VANG, .75)
# Cột phải: ba tấm hồ sơ và sóng âm
for i in range(3):
    t = Y0 + i * 140; g.to(bo(690, t, 998, t + 122, 14), '#134856', .95); g.net([(692, t + 18), (692, t + 104)], 5, (VANG, NGOC, VANG)[i], .9); g.vong(742, t + 61, 28, 3.5, KEM, .85)
    if i == 0: g.to([(735, t + 42), (749, t + 42), (749, t + 70), (742, t + 82), (735, t + 70)], VANG); [g.net([(738, t + q), (746, t + q)], 2.4, '#0a2731', .8) for q in (50, 57, 64)]      # cọc gỗ khắc chữ
    elif i == 1: g.to([(734, t + 78), (739, t + 50), (745, t + 50), (750, t + 78)], NGOC); g.vong(742, t + 44, 4, 5, NGOC)
    else: g.net(bo(728, t + 48, 756, t + 74, 3) + [(731, t + 48)], 3.2, VANG); g.net([(733, t + 66), (740, t + 57), (746, t + 64), (752, t + 55)], 3, VANG)
    for j, (l, k) in enumerate(((170, .92), (196, .42), (128, .42))): g.to(bo(790, t + 32 + j * 24, 790 + l - i * 14, t + 42 + j * 24, 5), KEM, k)
g.to(bo(690, 514, 998, 676, 14), '#0a2b36', .95)
for i in range(26): l = 10 + 46 * abs(math.sin(i * .9) * math.sin(i * .37 + .6)); g.to(bo(710 + i * 10.6, 588 - l, 716 + i * 10.6, 588 + l, 3), NGOC, .92)
g.to(bo(710, 654, 978, 661, 3), KEM, .25); g.to(bo(710, 654, 850, 661, 3), VANG, .95); g.vong(850, 657, 6, 7, VANG)
if '--anh' not in sys.argv: g.luu('T_ManHinhMay')

# ── Khối máy ──
h = Hinh('MayTinhBang'); MAN = 'S_T_ManHinhMay'
def tam_bo(rx, ry, k, z0, z1, slot, mau, M=None, vat=.0016, n=5, **o):
    """Tấm bo góc, mép trên vát"""
    b = bmesh.new(); ds = bo(-rx / 2, -ry / 2, rx / 2, ry / 2, k, n); f = b.faces.new([b.verts.new((p, q, z0)) for p, q in ds]); f.normal_update()
    if f.normal.z > 0: f.normal_flip()
    e = bmesh.ops.extrude_face_region(b, geom=[f]); bmesh.ops.translate(b, verts=[v for v in e['geom'] if isinstance(v, bmesh.types.BMVert)], vec=(0, 0, z1 - z0)); tren = [q for q in b.edges if all(abs(v.co.z - z1) < 1e-6 for v in q.verts)]
    bmesh.ops.recalc_face_normals(b, faces=b.faces); vien = bmesh.ops.bevel(b, geom=tren, offset=vat, segments=1, affect='EDGES', profile=.5)['faces'] if vat else (); b.normal_update(); b.faces.index_update(); h.nhap(b, slot, mau, M, vien=vien, toi=0, **o)
NG = math.radians(8); K = T(0, 0, .0085, rx=NG); RX, RY = .264, .192                      # kê nghiêng: mép dưới sát bao da, mép trên gối lên gáy bao
tam_bo(.300, .232, .016, 0, .0065, SON, '#24546a'); h.hop(.001, .001, .001, MAN, '#ffffff', T(0, 0, .002), vat=0)      # khối tí hon giữ cho màn hình là vật liệu thứ hai
for i in (-1, 1): h.hop(.262, .0011, .0008, GIAY, '#e8cf94', T(0, i * .1075, .0062), vat=0)                             # đường chỉ khâu mép bao
for i in (-1, 1): h.hop(.0011, .196, .0008, GIAY, '#e8cf94', T(i * .1425, 0, .0062), vat=0)
for i in (-1, 1):
    for j in (-1, 1): tam_bo(.036, .030, .012, .0004, .0082, DONG, '#ffe2a0', T(i * .134, j * .103, 0), vat=.0022, n=4); h.cau(.0026, .0026, .002, DONG, '#fff2c8', T(i * .140, j * .108, .0082), u=8, v=5)
h.ong([((-.125, .086, .0175), .0125, .0125), ((.125, .086, .0175), .0125, .0125)], SON, '#1d4558', n=10, toi=.1); [h.vong(.0128, .0014, DONG, '#ffe2a0', T(i * .118, .086, .0175, ry=pi / 2), n=12, m=5) for i in (-1, 1)]      # gáy bao cuộn tròn làm gối
tam_bo(RX, RY, .015, 0, .0095, DONG, '#d9a75a', K, vat=.002); tam_bo(RX - .007, RY - .007, .012, .0090, .0104, SON, '#141d26', K, vat=.0008)                                                                                       # khung đồng, mặt kính đen
sx, sy, sz = .1115, .0767, .01052; h.tam([K @ V(p) for p in ((-sx, -sy, sz), (sx, -sy, sz), (sx, sy, sz), (-sx, sy, sz))], MAN, uv=[(0, 0), (1, 0), (1, 1), (0, 1)])
h.vong(.0046, .0011, DONG, '#ffe2a0', K @ T(.1212, 0, .0106), n=14, m=5); h.hop(.0028, .0028, .0006, SANG, '#9ff0e6', K @ T(.1212, 0, .0104, rz=pi / 4), vat=0)                                                                   # nút hình la bàn
C = K @ T(0, RY / 2 + .002, .0085); h.ong([(C @ V((-.066, 0, 0)), .0078, .0078), (C @ V((.066, 0, 0)), .0078, .0078)], DONG, '#c98f45', n=12, toi=.1)                                                                            # ống chiếu
for i in (-1, 1): h.ong([(C @ V((i * .064, 0, 0)), .0092, .0092), (C @ V((i * .072, 0, 0)), .0092, .0092)], DONG, '#ffe2a0', n=12, toi=.1)
for i in (-1, 0, 1): L = C @ T(i * .036, 0, .0062); h.vong(.0066, .0017, DONG, '#ffe2a0', L, n=14, m=5); h.cau(.0056, .0056, .0036, SANG, '#5fd8e6', L, u=12, v=6); h.cau(.0017, .0012, .0012, SANG, '#f2ffff', L @ T(-.0016, .0014, .0030), u=6, v=4)
B = T(.1412, -.006, .0118); h.ong([(B @ V((0, p, 0)), q, q) for p, q in ((-.084, .0006), (-.074, .0030), (-.070, .0040), (.062, .0040), (.070, .0034))], SON, '#7c2f22', n=10, toi=.1); [h.vong(.0042, .0009, DONG, '#ffe2a0', B @ T(0, p, 0, rx=pi / 2), n=10, m=5) for p in (-.069, .040, .060)]; h.cau(.0036, .0046, .0036, DONG, '#ffe2a0', B @ T(0, .071, 0), u=8, v=5); h.hop(.013, .016, .0045, SON, '#1d4558', T(.1412, .012, .0060), vat=.001)      # bút cài trong đai da
o = h.xong(); print('[may]', sum(len(p.vertices) - 2 for p in o.data.polygons), 'tam giác', [m.name for m in o.data.materials], [round(v, 3) for v in o.dimensions])
if '--anh' in sys.argv:
    s = bpy.context.scene; s.render.engine = 'BLENDER_WORKBENCH'; s.display.shading.light = 'STUDIO'; s.display.shading.color_type = 'VERTEX'; s.view_settings.view_transform = 'Standard'; cam = bpy.data.objects.new('m', bpy.data.cameras.new('m')); s.collection.objects.link(cam); s.camera = cam
    for i, v in enumerate(((.05, -.36, .34), (-.30, -.22, .16))): cam.location = v; cam.rotation_euler = (V((0, 0, .01)) - V(v)).to_track_quat('-Z', 'Y').to_euler(); s.render.resolution_x, s.render.resolution_y = 900, 620; s.render.filepath = os.path.join(GOC, 'Screenshots', f'may_{i}.png'); bpy.ops.render.render(write_still=True)
    im = bpy.data.images.new('mh', W, H); im.pixels.foreach_set(np.concatenate([np.clip(g.a[::-1], 0, 1), np.ones((H, W, 1))], 2).astype(np.float32).ravel()); im.filepath_raw = os.path.join(GOC, 'Screenshots', 'may_man.png'); im.file_format = 'PNG'; im.save()
else: bpy.ops.export_scene.fbx(filepath=os.path.join(GOC, 'Assets', 'HaiTrinhKy', 'Art', 'Models', 'MayTinhBang.fbx'), object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', colors_type='LINEAR', bake_anim=False, add_leaf_bones=False)
