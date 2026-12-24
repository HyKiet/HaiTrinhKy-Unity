# Dựng đồ cầm tay của chương 2: giấy bay, hộp chống nước, bảy món của nhiệm vụ cất hồ sơ, cọc giăng dây chỗ sắp dựng trạm. Mỗi món một FBX trong Art/Models, chị Linh thay từng món được.
# Chạy: blender -b --factory-startup -P Tools/dung-do-tram.py -- [--anh]     (--anh: chỉ chụp thử vào Screenshots/do_tram.png)
import os, sys, math
import bpy, bmesh
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from hinh import *
GOC = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'); anh = '--anh' in sys.argv
bpy.ops.wm.read_factory_settings(use_empty=True)
DO_, VANG, NAU, THEP = '#a33226', '#ffe2a0', '#7a5236', '#8d98a3'
def to_giay(h, w, d, cong, M=None, dong=9, dau=True, mau='#fff6df'):
    """Tờ giấy cong nhẹ, hai mặt, có dòng chữ và dấu son"""
    n = 8; z = lambda u: cong * math.sin(u * pi) ** 1.2 + cong * .35 * math.sin(u * 7); M = M or Matrix()
    for i in range(n):
        a, b = i / n, (i + 1) / n; p = [(-w / 2, d * (a - .5), z(a)), (w / 2, d * (a - .5), z(a)), (w / 2, d * (b - .5), z(b)), (-w / 2, d * (b - .5), z(b))]; h.tam(p, SON, mau, M); h.tam(p[::-1], SON, '#efdfbb', M @ T(0, 0, -.003))
    for k in range(dong):
        u = .8 - k * .068; l = w * (.36 if k not in (0, dong - 1) else .2); y, zz = d * (u - .5), z(u) + .004; e = d * .011
        z2 = lambda yy: z(yy / d + .5) + .0045
        h.tam([(-l, y - e, z2(y - e)), (l, y - e, z2(y - e)), (l, y + e, z2(y + e)), (-l, y + e, z2(y + e))], SON, '#6d5a48', M)
    if dau:
        c = (w * .24, d * (.13 - .5)); r = w * .11; h.tam([(c[0] + r * math.cos(t * pi / 5), c[1] + r * math.sin(t * pi / 5), z(.13) + .012) for t in range(10)], SON, DO_, M)
def giay_bay(): h = Hinh('GiayBay'); to_giay(h, .62, .86, .09); return h
def hop_chong_nuoc():
    h = Hinh('HopChongNuoc'); h.hop(.92, .6, .34, SON, '#3f6f6a', vat=.03)
    for x in (-.32, .32): h.hop(.07, .625, .35, SON, '#c9963f', T(x), vat=.01)
    h.hop(.95, .63, .035, SON, '#2f5450', T(0, 0, .33), vat=.012); h.hop(.8, .48, .02, SON, '#e8d6ac', T(0, 0, .352), vat=.004)
    for s in (-1, 1): h.vong(.075, .012, SON, '#c9963f', T(s * .475, 0, .2, ry=pi / 2), n=14); h.hop(.02, .07, .1, SON, '#c9963f', T(s * .462, 0, .17), vat=.004)
    return h
def nap_hop():
    h = Hinh('NapHop'); h.hop(.96, .64, .09, SON, '#4a7f79', T(0, -.32, 0), vat=.028)
    for x in (-.32, .32): h.hop(.075, .655, .098, SON, '#c9963f', T(x, -.32, -.002), vat=.01)
    h.hop(.12, .02, .12, SON, '#d8ab52', T(0, -.65, -.05), vat=.006); return h
def chau_ban():
    h = Hinh('MonChauBan'); to_giay(h, .4, .62, .02, T(0, 0, .02), dong=8, mau='#f6e2b0')
    for y in (-.33, .33): h.ong([((-.27, y, .035), .034, .034), ((.27, y, .035), .034, .034)], SON, '#e9cf95', n=12); [h.ong([((s * .27, y, .035), .02, .02), ((s * .31, y, .035), .026, .026)], SON, DO_, n=10) for s in (-1, 1)]
    return h
def nghi_dinh():
    h = Hinh('MonNghiDinh'); h.hop(.5, .66, .05, SON, '#c9a06a', vat=.01); h.hop(.46, .62, .02, SON, '#fff3d6', T(.012, .0, .042), vat=.003); h.hop(.5, .66, .012, SON, '#d3ab74', T(0, 0, .06, rz=.03), vat=.004)
    h.hop(.52, .035, .078, SON, DO_, T(0, .02), vat=.004); h.hop(.035, .68, .078, SON, DO_, T(.0), vat=.004); h.hop(.24, .13, .006, SON, '#fff6df', T(-.08, .2, .073), vat=.002); h.tien([(.05, 0), (.05, .014), (.035, .02)], SON, '#8f2318', T(0, .02, .078), n=14); return h
def so_truc():
    h = Hinh('MonSoTruc'); h.hop(.44, .6, .02, SON, '#2f4a70', vat=.006); h.hop(.41, .57, .07, SON, '#fbf0d2', T(.01, 0, .018), vat=.004); h.hop(.44, .6, .02, SON, '#37588a', T(0, 0, .086), vat=.006); h.hop(.03, .6, .106, SON, '#24395a', T(-.21), vat=.01)
    h.hop(.26, .16, .006, SON, '#fff3d6', T(.02, .1, .105), vat=.002); h.chu('48860', .06, SON, '#2f4a70', T(.02, .1, .113)); h.hop(.025, .12, .008, SON, DO_, T(.1, -.34, .06), vat=.002); return h
def toan_do():
    h = Hinh('MonToanDo'); h.ong([((-.55, 0, .075), .075, .075), ((.55, 0, .075), .075, .075)], SON, '#8a5a3a', n=14)
    for x in (-.56, -.2, .2, .56): h.ong([((x - .025, 0, .075), .083, .083), ((x + .025, 0, .075), .083, .083)], SON, '#c9963f', n=14)
    h.ong([((-.2, 0, .155), .012, .012), ((-.1, 0, .22), .012, .012), ((.1, 0, .22), .012, .012), ((.2, 0, .155), .012, .012)], SON, NAU, n=6); return h
def den_bao():
    h = Hinh('MonDenBao'); h.tien([(.13, 0), (.14, .02), (.13, .1), (.08, .13)], SON, '#b8432f', n=16); h.tien([(.07, .13), (.1, .19), (.105, .25), (.08, .32), (.06, .34)], SANG, '#ffd98a', n=14); h.tien([(.07, .33), (.1, .345), (.075, .4), (.04, .44), (.045, .46)], SON, '#b8432f', n=16)
    for s in (-1, 1): h.ong([((s * .12, 0, .06), .012, .012), ((s * .145, 0, .22), .012, .012), ((s * .08, 0, .38), .012, .012)], SON, '#8a3324', n=6)
    h.vong(.12, .008, SON, THEP, T(0, 0, .44, rx=pi / 2), n=14, cung=pi); return h
def ao_mua():
    h = Hinh('MonAoMua'); h.hop(.62, .48, .07, SON, '#d9a62e', vat=.03); h.hop(.56, .42, .06, SON, '#e8b83c', T(.01, .01, .065), vat=.028); h.hop(.34, .3, .05, SON, '#f0c654', T(-.02, -.04, .12), vat=.022); h.tien([(.1, 0), (.12, .03), (.07, .07)], SON, '#e8b83c', T(-.02, .1, .13), n=12, bet=.8)
    for x in (-.1, 0, .1): h.tien([(.016, 0), (.012, .008)], SON, '#5a4326', T(x, -.13, .17), n=8)
    return h
def am_tra():
    h = Hinh('MonAmTra'); h.tien([(.09, 0), (.1, .012), (.15, .07), (.16, .13), (.13, .19), (.075, .22), (.07, .225)], SON, '#3f7fa0', n=18); h.tien([(.078, .222), (.07, .24), (.03, .258), (.012, .262), (.022, .28), (.02, .297), (.006, .305)], SON, '#e9e2cf', n=14)
    h.ong([((.13, 0, .1), .034, .034), ((.2, 0, .14), .024, .024), ((.235, 0, .21), .016, .016)], SON, '#3f7fa0', n=8); h.vong(.075, .013, SON, '#8a5a3a', T(-.15, 0, .13, rx=pi / 2) @ T(rz=pi / 2), n=12, cung=pi); h.vong(.153, .006, SON, '#e9e2cf', T(0, 0, .09), n=22, m=5)
    for x, y in ((.3, -.16), (-.02, -.3)): h.tien([(.03, 0), (.05, .02), (.058, .07), (.05, .07), (.04, .025)], SON, '#e9e2cf', T(x, y), n=12)
    return h
def coc_moc():
    """Một cọc gỗ đầu sơn đỏ; Unity cắm quanh bãi và giăng dây"""
    h = Hinh('CocMoc'); h.hop(.13, .13, 1.35, GO, '#e0b080', T(0, 0, -.35), vat=.02); h.hop(.145, .145, .14, SON, DO_, T(0, 0, .84), vat=.018); h.vong(.085, .02, SON, '#f3e4bf', T(0, 0, .76), n=10)
    return h
def bang_go():
    h = Hinh('BangGo'); h.hop(.1, .1, 1.35, GO, '#c99868', T(0, .03, -.15), vat=.015); h.hop(.95, .06, .5, GO, '#e6b783', T(0, -.04, .72), vat=.02); h.hop(.5, .01, .34, SON, '#fff3d6', T(0, -.075, .8), vat=.002)
    for k in range(4): h.hop(.34, .004, .018, SON, '#8a7560', T(0, -.082, .86 + k * .06), vat=0)
    return h
MON = [giay_bay, hop_chong_nuoc, nap_hop, chau_ban, nghi_dinh, so_truc, toan_do, den_bao, ao_mua, am_tra, coc_moc, bang_go]
os_ = [f().xong() for f in MON]
if anh:
    s = bpy.context.scene; s.render.engine = 'BLENDER_WORKBENCH'; s.display.shading.light = 'STUDIO'; s.display.shading.color_type = 'VERTEX'; s.display.shading.show_shadows = True; s.view_settings.view_transform = 'Standard'; s.world = bpy.data.worlds.new('w'); s.world.color = (.3, .4, .45)
    for i, o in enumerate(os_): o.location = ((i % 6) * 1.35, -(i // 6) * 1.9, 0); o.scale = (1,) * 3
    cam = bpy.data.objects.new('m', bpy.data.cameras.new('m')); s.collection.objects.link(cam); s.camera = cam; cam.data.type = 'ORTHO'; cam.data.ortho_scale = 8.6; c = V((3.4, -.8, .2)); d = V((.25, -1, 1)).normalized(); cam.location = c + d * 12; cam.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler(); s.render.resolution_x, s.render.resolution_y = 1500, 720; s.render.filepath = os.path.join(GOC, 'Screenshots', 'do_tram.png'); bpy.ops.render.render(write_still=True)
else:
    for o in os_:
        bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.ops.export_scene.fbx(filepath=os.path.join(GOC, 'Assets', 'HaiTrinhKy', 'Art', 'Models', o.name + '.fbx'), use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', colors_type='LINEAR', bake_anim=False)
print('[do-tram]', {o.name: sum(len(p.vertices) - 2 for p in o.data.polygons) for o in os_})
