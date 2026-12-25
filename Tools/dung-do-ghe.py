# Dựng đồ trên ghe của Cai thuyền (chương 1): cái rương gỗ mở nắp được, ảnh tấm hải đồ chép tay và ảnh hai trang ghi chép.
# Nét chữ trên ảnh chỉ là nét nguệch ngoạc, không đọc được: chữ thật nằm trên bảng giao diện.
# Chạy: blender -b --factory-startup -P Tools/dung-do-ghe.py -- [--anh]     (--anh: chỉ chụp thử vào Screenshots/do_ghe.png)
import os, sys, math
import bpy, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from hinh import *
from giay import *
GOC = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'); thu = '--anh' in sys.argv
bpy.ops.wm.read_factory_settings(use_empty=True)

# ---------- Rương: dài 1,5 m, sâu 0,9 m, cao 0,62 m; mặt trước quay về -Y ----------
W, S, C, NAU, DAM = 1.5, .9, .56, '#b9794a', '#8a5532'
def ruong():
    h = Hinh('RuongGo')
    for k in range(3):   # ba tấm ván mỗi mặt, hở khe cho ra dáng đóng tay
        z = .05 + k * .168
        for y in (-S / 2 + .03, S / 2 - .03): h.hop(W - .02, .055, .16, GO, NAU if k % 2 else DAM, T(0, y, z), vat=.012)
        for x in (-W / 2 + .03, W / 2 - .03): h.hop(.055, S - .1, .16, GO, DAM if k % 2 else NAU, T(x, 0, z), vat=.012)
    h.hop(W - .06, S - .06, .04, GO, '#5e3a24', T(0, 0, .05), vat=.004)
    for x in (-1, 1):
        for y in (-1, 1): h.hop(.09, .09, C + .01, GO, '#75452a', T(x * (W / 2 - .03), y * (S / 2 - .03), 0), vat=.015)
        h.hop(.07, S + .015, .05, DONG, '#d9a656', T(x * .46, 0, .02), vat=.008); h.hop(.07, .012, C - .03, DONG, '#d9a656', T(x * .46, -S / 2 - .002, .03), vat=.004)
        h.vong(.085, .014, DONG, '#c08d44', T(x * (W / 2 + .03), 0, .3, ry=pi / 2), n=14); h.hop(.03, .07, .1, DONG, '#c08d44', T(x * (W / 2 + .008), 0, .33), vat=.006)
    h.hop(.16, .02, .16, DONG, '#e2b566', T(0, -S / 2 - .004, C - .2), vat=.008); h.tien([(.03, 0), (.03, .02), (.02, .03)], DONG, '#8a5f28', T(0, -S / 2 - .012, C - .14, rx=pi / 2), n=12)
    # Trong lòng rương: vải gấp, cuộn giấy, bọc vải dầu
    h.hop(.62, .6, .14, SON, '#3f6f78', T(-.34, 0, .1), vat=.05); h.hop(.52, .5, .1, SON, '#d8c49a', T(-.32, .02, .24), vat=.04)
    for k, (y, r, m) in enumerate(((-.2, .055, '#efdcae'), (-.06, .06, '#e6cd98'), (.09, .05, '#f3e3bb'), (.0, .05, '#ecd8a8'))): h.ong([((.06, y, .15 + (.1 if k == 3 else 0)), r, r), ((.62, y + .03, .15 + (.1 if k == 3 else 0)), r, r)], SON, m, n=12)
    return h
def nap():
    """Nắp rương: gốc ở bản lề phía sau, mặt trên phẳng để trải bản đồ"""
    h = Hinh('NapRuong')
    for k in range(4): h.hop(W + .05, S / 4 + .008, .075, GO, NAU if k % 2 else DAM, T(0, -S / 8 - k * S / 4, 0), vat=.014)
    for x in (-1, 1): h.hop(.075, S + .03, .09, DONG, '#d9a656', T(x * .46, -S / 2, -.006), vat=.01)
    h.hop(.13, .022, .17, DONG, '#e2b566', T(0, -S - .016, -.1), vat=.008); return h
def con_chan():
    """Hòn chặn giấy bằng đồng, đè góc tấm hải đồ cho khỏi bay"""
    h = Hinh('ConChan'); h.tien([(.062, 0), (.066, .012), (.05, .03), (.022, .04), (.018, .055), (.03, .07), (.03, .082), (.012, .094)], DONG, '#e6bb6c', n=16); return h
os_ = [ruong().xong(), nap().xong(), con_chan().xong()]

# ---------- Ảnh ----------
def hai_do():
    """Khung 160 x 100. Dùng cho cả tấm bản đồ trải trên ghe lẫn bảng ghép; chỗ các ô ghép tính theo khung này"""
    k = 7; g = Giay(160 * k, 100 * k, '#f1dcaa', 4); P = lambda ds: [(x * k, y * k) for x, y in ds]; MUC = '#5b3d24'
    bo = bac2((28, 0), (27, 14), (28.5, 26)) + bac2((28.5, 26), (30, 38), (27, 40)) + bac2((27, 40), (23, 48), (25, 60)) + bac2((25, 60), (27, 72), (26, 82)) + bac2((26, 82), (25, 92), (24, 100)) + [(24, 100)]
    g.to(P([(0, 0)] + bo + [(0, 100)]), '#cfae74', .85); g.net(P(bo), 5, MUC, .9, .8)
    for i in range(1, 5): g.net([(x + i * 9, y) for x, y in P(bo)], 1.6, MUC, .42 - i * .08, .6)
    for x, y in ((8, 12), (15, 22), (7, 34), (14, 66), (8, 78), (17, 88), (12, 5), (5, 55)):   # núi vẽ kiểu xưa
        g.net(P([(x - 4, y + 2.6), (x - 1.6, y - 1.5), (x, y - 3), (x + 1.7, y - .8), (x + 4.4, y + 2.6)]), 3, MUC, .8, 1); g.net(P([(x + .3, y - 2.4), (x + .8, y), (x + .4, y + 2)]), 1.8, MUC, .5, .8)
    for a, b in (((0, 47), (26, 50)), ((0, 74), (25, 66))): g.net(P(bac2(a, ((a[0] + b[0]) / 2, a[1] - 5), b)), 3.4, '#6f8f8a', .7, 1.2)
    for j in range(5):
        for i in range(6):
            x, y = 40 + i * 20 + (j % 2) * 9, 10 + j * 19
            if x < 150 and not (x > 126 and y > 66): g.net(P(bac2((x, y), (x + 2, y - 2), (x + 4, y), 6) + bac2((x + 4, y), (x + 6, y + 2), (x + 8, y), 6)), 2, MUC, .33, .5)
    g.to(P([(36 + 2.6 * math.cos(t) * (1 + .15 * math.sin(3 * t)), 44 + 2.3 * math.sin(t)) for t in (q * pi / 12 for q in range(24))]), '#cfae74'); g.vong(36 * k, 44 * k, 2.6 * k, 3, MUC, .8)
    for q in range(70):   # dải cát lấm tấm ngoài khơi
        t = g.r.uniform(0, 1); x, y = 110 + t * 22 + g.r.normal(0, 2), 20 + t * 26 + g.r.normal(0, 3.2); g.vong(x * k, y * k, g.r.uniform(1.5, 4), 2.4, MUC, .5, 8)
    c = (142, 82); g.vong(c[0] * k, c[1] * k, 9 * k, 3, MUC, .8); g.vong(c[0] * k, c[1] * k, 7.6 * k, 1.5, MUC, .6)
    for q in range(8):
        a, d = q * pi / 4, 9 if q % 2 == 0 else 5.4
        for s_, m in ((-1, '#c2563c'), (1, '#8d3524')): g.to(P([c, (c[0] + d * math.sin(a), c[1] - d * math.cos(a)), (c[0] + 2 * math.sin(a + s_ * pi / 8), c[1] - 2 * math.cos(a + s_ * pi / 8))]), m, .85)
    for x in (54, 107): g.net(P([(x, 0), (x, 100)]), 7, '#c9ab72', .35)   # nếp gấp
    m = 2.2; g.net(P([(m, m), (160 - m, m), (160 - m, 100 - m), (m, 100 - m), (m, m)]), 2.4, '#a24a30', .7); return g
def hai_trang():
    """Hai trang nằm cạnh nhau trong một ảnh: trái là lá thư, phải là trang ghi chép có gạch lề"""
    g = Giay(1024, 720, '#f0dfb8', 9); r = g.r
    for t, (x0, muc, ngh) in enumerate(((0, '#4a3222', .42), (512, '#2f3140', .2))):
        g.net([(x0 + 1, 0), (x0 + 1, 720)], 10, '#b9945a', .5); g.net([(x0 + 511, 0), (x0 + 511, 720)], 10, '#b9945a', .5); y = 74
        if t == 1: g.net([(x0 + 92, 30), (x0 + 90, 690)], 2, '#a24a30', .6)
        dau = True
        while y < 640:
            x = x0 + (118 if t else 64) + (90 if dau else 0); het = x0 + 462 - (r.uniform(120, 240) if y > 560 else r.uniform(0, 30)); dau = False
            while x < het:   # mỗi từ là một dây nét móc nghiêng, không thành chữ
                n = r.integers(2, 7); ds = []
                for c in range(n):
                    cao = r.choice([9, 9, 9, 19, -14]); ds += [(x, y), (x + 4 + cao * ngh * .5, y - abs(cao) if cao > 0 else y + 13), (x + 7, y - 2)]; x += 10
                g.net(ds, 2.5, muc, .85, .6); x += 13
            y += 31 if y > 74 else 50
        g.net(bac2((x0 + 250, 668), (x0 + 330, 640), (x0 + 380, 676)) + bac2((x0 + 380, 676), (x0 + 420, 690), (x0 + 450, 655)), 3, muc, .8)
    for x, y, q in ((150, 610, 34), (900, 90, 26)): g.vong(x, y, q, 5, '#b98a4e', .35)
    return g

if thu:
    s = bpy.context.scene; s.render.engine = 'BLENDER_WORKBENCH'; s.display.shading.light = 'STUDIO'; s.display.shading.color_type = 'VERTEX'; s.display.shading.show_shadows = True; s.view_settings.view_transform = 'Standard'
    os_[1].location = (0, S / 2, C); os_[1].rotation_euler = (-1.7, 0, 0); os_[2].location = (1.1, -.3, 0); cam = bpy.data.objects.new('m', bpy.data.cameras.new('m')); s.collection.objects.link(cam); s.camera = cam; cam.data.type = 'ORTHO'; cam.data.ortho_scale = 3; d = V((.35, -1, .8)).normalized(); cam.location = V((.1, 0, .5)) + d * 9; cam.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler(); s.render.resolution_x, s.render.resolution_y = 1000, 800; s.render.filepath = os.path.join(GOC, 'Screenshots', 'do_ghe.png'); bpy.ops.render.render(write_still=True)
else:
    hai_do().luu('T_HaiDo'); hai_trang().luu('T_TrangGhi')
    for o in os_:
        bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.ops.export_scene.fbx(filepath=os.path.join(ART, 'Models', o.name + '.fbx'), use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', colors_type='LINEAR', bake_anim=False)
print('[do-ghe]', {o.name: sum(len(p.vertices) - 2 for p in o.data.polygons) for o in os_})
