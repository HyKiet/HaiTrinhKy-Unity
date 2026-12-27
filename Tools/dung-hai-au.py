# Dựng hải âu cho đảo 1B: thân, hai cánh dang (gốc ở vai để vỗ), hai cánh gập (lúc đậu), chân. Một FBX Art/Models/HaiAu.fbx, SanKhau/HaiAu.cs lo bay, đậu.
# Gốc ở mặt đất giữa hai chân, mỏ quay về -Y. Dài khoảng 0,55 m, sải cánh khoảng 1,3 m.
# Chạy: blender -b --factory-startup -P Tools/dung-hai-au.py -- [--anh]     (--anh: chỉ chụp thử vào Screenshots/hai_au.png)
import os, sys, math
import bpy, bmesh
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from hinh import *
GOC = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'); anh = '--anh' in sys.argv
bpy.ops.wm.read_factory_settings(use_empty=True)
TRANG, XAM, DEN, MO, CHAN = '#fbf7ec', '#a9b8c2', '#39434d', '#f0a53a', '#e8894a'
CAO = .15; VAI = (.05, -.045, CAO + .075)          # đáy bụng; khớp vai (x là nửa bề ngang)
def than():
    h = Hinh('Than'); z = CAO + .06
    # Mình thon như giọt nước, ức đầy ở phía trước, đuôi vểnh nhẹ
    h.ong([((0, -.19, z + .075), .028, .030), ((0, -.15, z + .055), .052, .054), ((0, -.08, z + .02), .073, .072), ((0, .01, z + .008), .076, .070), ((0, .10, z + .018), .056, .048), ((0, .18, z + .034), .030, .022), ((0, .22, z + .040), .016, .010)], SON, TRANG, n=12, toi=.22)
    h.ong([((0, -.165, z + .05), .040, .042), ((0, -.19, z + .09), .041, .043), ((0, -.205, z + .125), .045, .046)], SON, TRANG, n=12, toi=0)          # cổ
    h.cau(.052, .058, .050, SON, TRANG, T(0, -.218, z + .150), u=12, v=9, toi=.08)                                                                 # đầu
    h.ong([((0, -.262, z + .147), .017, .018), ((0, -.305, z + .142), .012, .013), ((0, -.338, z + .130), .004, .006)], SON, MO, n=7, toi=.1)     # mỏ
    for s in (-1, 1): h.cau(.0085, .0095, .0105, SON, '#20262c', T(s * .042, -.243, z + .163), u=8, v=6, toi=0)
    for k, x in enumerate((-.028, 0, .028)): h.hop(.034, .13, .008, SON, (XAM, TRANG, XAM)[k], T(x, .245, z + .034 + (.004 if k == 1 else 0), rx=.14, rz=-x * 5), vat=.003, toi=0)
    h.hop(.09, .028, .009, SON, DEN, T(0, .305, z + .0425, rx=.14), vat=.003, toi=0)
    return h
def canh(s):
    """Cánh dang: hai khúc, đầu cánh đen. Lưới dựng quanh khớp vai rồi đặt vật thể vào vai"""
    h = Hinh('CanhT' if s < 0 else 'CanhP')
    def manh(ds, mau, day=.012):
        b = bmesh.new(); t = [b.verts.new((s * x, y, z + day)) for x, y, z in ds]; d = [b.verts.new((s * x, y, z)) for x, y, z in ds]; n = len(ds)
        b.faces.new(t); b.faces.new(d[::-1])
        for i in range(n): b.faces.new((t[i], t[(i + 1) % n], d[(i + 1) % n], d[i]))
        bmesh.ops.recalc_face_normals(b, faces=b.faces); b.normal_update(); b.faces.index_update(); h.nhap(b, SON, mau, toi=0)
    manh([(-.01, -.05, 0), (.27, -.085, .055), (.27, .055, .055), (.12, .10, .025), (-.01, .10, 0)], XAM)
    manh([(.27, -.085, .055), (.45, -.035, .045), (.44, .055, .045), (.27, .055, .055)], XAM)
    manh([(.27, .055, .054), (.12, .10, .024), (.13, .125, .024), (.28, .08, .053)], TRANG); manh([(.27, .055, .054), (.44, .055, .044), (.43, .078, .044), (.28, .08, .053)], TRANG)
    manh([(.45, -.035, .045), (.61, .045, .022), (.56, .075, .025), (.44, .055, .045)], DEN)
    o = h.xong(goc=30); o.location = (s * VAI[0], VAI[1], VAI[2]); return o
def gap():
    h = Hinh('Gap'); z = CAO + .085
    for s in (-1, 1):
        h.cau(.026, .135, .048, SON, XAM, T(s * .062, .02, z, rx=.10, rz=s * .10), u=10, v=7, toi=.12)
        h.ong([((s * .052, .11, z + .004), .016, .024), ((s * .036, .20, z + .018), .010, .016), ((s * .018, .275, z + .028), .004, .006)], SON, DEN, n=7, toi=0)
    return h
def chan():
    h = Hinh('Chan')
    for s in (-1, 1):
        x = s * .028; h.ong([((x, .015, CAO + .015), .0085, .0085), ((x, .02, .012), .007, .007)], SON, CHAN, n=6, toi=.1)
        h.tam([(x, .028, .006), (x - .026, -.036, .004), (x, -.044, .006), (x + .026, -.036, .004)], SON, CHAN); h.tam([(x + .026, -.036, .003), (x, -.044, .005), (x - .026, -.036, .003), (x, .028, .005)], SON, CHAN)
    return h
os_ = [than().xong(goc=60), canh(-1), canh(1), gap().xong(goc=60), chan().xong(goc=60)]
print('[hai-au]', {o.name: sum(len(p.vertices) - 2 for p in o.data.polygons) for o in os_})
if anh:
    s = bpy.context.scene; s.render.engine = 'BLENDER_WORKBENCH'; s.display.shading.light = 'STUDIO'; s.display.shading.color_type = 'VERTEX'; s.display.shading.show_shadows = True; s.view_settings.view_transform = 'Standard'; s.world = bpy.data.worlds.new('w'); s.world.color = (.45, .62, .66)
    for i in range(3):
        for o in os_:
            if (i == 0) == (o.name.startswith('Canh')) or (i and o.name == 'Gap') or (i and o.name == 'Chan'): continue
            c = o.copy(); s.collection.objects.link(c); c.matrix_world = Matrix.Translation((i * 1.0 - (.35 if i == 0 else 0), 0, 0)) @ (Matrix.Rotation(-.9 if i == 2 else 0, 4, 'Z')) @ o.matrix_world
    for o in os_: s.collection.objects.unlink(o)
    cam = bpy.data.objects.new('m', bpy.data.cameras.new('m')); s.collection.objects.link(cam); s.camera = cam; cam.data.type = 'ORTHO'; cam.data.ortho_scale = 3.4; c = V((.95, 0, .2)); d = V((-.55, -1, .55)).normalized(); cam.location = c + d * 8; cam.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler()
    s.render.resolution_x, s.render.resolution_y = 1500, 600; s.render.filepath = os.path.join(GOC, 'Screenshots', 'hai_au.png'); bpy.ops.render.render(write_still=True)
else:
    for o in os_: o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=os.path.join(GOC, 'Assets', 'HaiTrinhKy', 'Art', 'Models', 'HaiAu.fbx'), use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', colors_type='LINEAR', bake_anim=False)
