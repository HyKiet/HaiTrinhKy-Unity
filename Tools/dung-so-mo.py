# Cuốn Sổ Hải Trình mở được, cho cảnh bước vào ký ức (Scripts/SanKhau/MoKyUc.cs).
# Cắt SoHaiTrinh.fbx thành SoMoThan (thân sổ) và SoMoBia (bìa trước, gốc nằm ở bản lề), vẽ T_TrangSo.png:
# nửa trái là trang chữ viết tay (nét nguệch ngoạc, không phải chữ đọc được), nửa phải là tranh mực ghe bầu trên biển; kênh A là phần biển sẽ chuyển động.
# T_TrangSo2.png là trang của chương 2: nửa trái là lời nhật ký đánh máy (lấy nguyên từ noi-dung.json), nửa phải là trạm và hải đăng trong đêm bão.
# Chạy: blender -b --factory-startup -P Tools/dung-so-mo.py [-- trang2]   (trang2: chỉ vẽ lại T_TrangSo2.png)
import bpy, bmesh, os, sys, json, math, numpy as np
from mathutils import Vector as V, Matrix
GOC = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); ART = os.path.join(GOC, 'Assets', 'HaiTrinhKy', 'Art'); BAN_LE = V((-.143, 0, .054))

def moi(): bpy.ops.wm.read_factory_settings(use_empty=True)
def tach():
    for ten, bia in (('SoMoThan', False), ('SoMoBia', True)):
        moi(); bpy.ops.import_scene.fbx(filepath=os.path.join(ART, 'Models', 'SoHaiTrinh.fbx')); o = next(x for x in bpy.data.objects if x.type == 'MESH'); bm = bmesh.new(); bm.from_mesh(o.data)
        goc = bmesh.new(); goc.from_mesh(o.data); goc.faces.ensure_lookup_table()
        # Gom theo mảnh rời: đỉnh trùng vị trí thì coi như dính nhau
        khoa = lambda v: tuple(round(c, 4) for c in v.co); cha = {}
        def tim(a):
            while cha.setdefault(a, a) != a: cha[a] = cha[cha[a]]; a = cha[a]
            return a
        for f in bm.faces:
            k = [khoa(v) for v in f.verts]
            for x in k[1:]: cha[tim(x)] = tim(k[0])
        thap = {}
        for v in bm.verts: r = tim(khoa(v)); thap[r] = min(thap.get(r, 9), v.co.z)
        giay = {i for i, m in enumerate(o.data.materials) if m.name in ('X_LT_Giay', 'X_LT_Trang')}
        la_bia = lambda f: f.material_index not in giay and thap[tim(khoa(f.verts[0]))] > .0505
        bmesh.ops.delete(bm, geom=[f for f in bm.faces if la_bia(f) != bia], context='FACES')
        if bia: bmesh.ops.translate(bm, verts=bm.verts, vec=-BAN_LE)
        bm.to_mesh(o.data); bm.free(); goc.free(); o.name = o.data.name = ten; bpy.ops.object.select_all(action='DESELECT')
        bpy.ops.export_scene.fbx(filepath=os.path.join(ART, 'Models', ten + '.fbx'), object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', mesh_smooth_type='OFF', colors_type='LINEAR', bake_anim=False, add_leaf_bones=False)
        print('[so]', ten, len(o.data.polygons))

W, H = 512, 672; rng = np.random.default_rng(1836); yy, xx = np.mgrid[0:H, 0:W].astype(np.float64)  # y từ trên xuống
def doc(p):
    i = bpy.data.images.load(p); w, h = i.size; a = np.empty(w * h * 4, np.float32); i.pixels.foreach_get(a); return a.reshape(h, w, 4)[::-1].astype(np.float64)
def co(a, w, h):  # đổi cỡ, nội suy hai chiều
    H0, W0 = a.shape[:2]; y = np.linspace(0, H0 - 1.001, h); x = np.linspace(0, W0 - 1.001, w); y0, x0 = y.astype(int), x.astype(int); v, u = (y - y0)[:, None, None], (x - x0)[None, :, None]
    return (a[y0][:, x0] * (1 - u) + a[y0][:, x0 + 1] * u) * (1 - v) + (a[y0 + 1][:, x0] * (1 - u) + a[y0 + 1][:, x0 + 1] * u) * v
def nhieu(o):  # nhiễu mềm 0..1
    g = rng.random((H // o + 3, W // o + 3)); y, x = yy / o, xx / o; i, j = y.astype(int), x.astype(int); v, u = y - i, x - j; v, u = v * v * (3 - 2 * v), u * u * (3 - 2 * u)
    return (g[i, j] * (1 - u) + g[i, j + 1] * u) * (1 - v) + (g[i + 1, j] * (1 - u) + g[i + 1, j + 1] * u) * v
def net(muc, pts, day):  # nét bút: chấm mực nối nhau
    for (x, y), d in zip(pts, day):
        a, b, r = int(x), int(y), int(d) + 3
        if a < r or b < r or a >= W - r or b >= H - r: continue
        s = np.s_[b - r:b + r + 1, a - r:a + r + 1]; muc[s] = np.maximum(muc[s], np.clip(d + .6 - np.hypot(xx[s] - x, yy[s] - y), 0, 1))

def trang_chu(giay):
    muc = np.zeros((H, W))
    for h in range(15):
        y = 92 + h * 33 + rng.normal(0, 1.2); x = 62 + (26 if h in (0, 6, 11) else 0) + rng.normal(0, 2); het = W - 62 - (rng.uniform(90, 230) if h in (5, 10, 14) else rng.uniform(0, 26))
        while x < het:
            n = rng.integers(2, 6); f = rng.uniform(.75, 1.05); p1, p2 = rng.uniform(0, 6.28, 2); t = np.linspace(0, n * 2 * np.pi, n * 40); cao = np.where(np.sin(t * .5 + p1) > .72, 13, 6.2)
            px = x + t * 2.1 * f + 2.8 * np.cos(t + p2); py = y - cao * .5 * (1 + np.sin(t)) + 2.2 * np.sin(t * .37 + p1); net(muc, zip(px, py), 1.05 + .55 * np.sin(t + .8)); x = px.max() + rng.uniform(9, 15)
    m = (muc * (.62 + .38 * nhieu(26)))[..., None]; return giay * (1 - m) + np.array([.20, .125, .075]) * m

def ghe_muc():  # chụp ghe bầu nhìn ngang rồi đổi thành tranh mực
    moi(); bpy.ops.import_scene.fbx(filepath=os.path.join(ART, 'Models', 'GheBau.fbx')); s = bpy.context.scene; b = [o.matrix_world @ V(c) for o in s.objects if o.type == 'MESH' for c in o.bound_box]; lo, hi = (V([f(p[i] for p in b) for i in range(3)]) for f in (min, max)); c = (lo + hi) / 2
    cam = bpy.data.objects.new('m', bpy.data.cameras.new('m')); s.collection.objects.link(cam); s.camera = cam; cam.data.type = 'ORTHO'; cam.data.clip_end = 500; dai = hi - lo; ngang = max(dai.x, dai.y); cam.data.ortho_scale = max(ngang, dai.z) * 1.02
    huong = V((0, -1, .10)) if dai.x > dai.y else V((1, 0, .10)); cam.location = c + huong.normalized() * 150; cam.rotation_euler = (c - cam.location).to_track_quat('-Z', 'Y').to_euler()
    s.render.engine = 'BLENDER_WORKBENCH'; s.display.shading.light = 'STUDIO'; s.display.shading.color_type = 'SINGLE'; s.display.shading.single_color = (.8, .8, .8); s.display.shading.show_cavity = True; s.display.shading.cavity_type = 'BOTH'; s.display.shading.show_object_outline = True; s.display.shading.object_outline_color = (0, 0, 0)
    s.view_settings.view_transform = 'Standard'; s.render.film_transparent = True; s.render.resolution_x = s.render.resolution_y = 420; p = os.path.join(bpy.app.tempdir, 'ghe.png'); s.render.filepath = p; s.render.image_settings.file_format = 'PNG'; s.render.image_settings.color_mode = 'RGBA'; bpy.ops.render.render(write_still=True); return doc(p)

def trang_tranh(giay):
    ghe = ghe_muc(); g = ghe[..., 0] * ghe[..., 3]; a = ghe[..., 3]; hang = np.where(a.max(1) > .1)[0]; ghe, g, a = ghe[hang[0]:hang[-1] + 1], g[hang[0]:hang[-1] + 1], a[hang[0]:hang[-1] + 1]; bien = 392  # mặt biển
    ra = giay.copy(); mau = lambda h: np.array([int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)])
    # Trời: vài dải mây và mặt trời vàng đất
    may = np.clip(nhieu(120) * .6 + nhieu(46) * .4 - .52, 0, 1) * np.clip((bien - 20 - yy) / 200, 0, 1) * np.clip(yy / 90, 0, 1) * 1.5; ra = ra * (1 - may[..., None] * .5) + mau('#8f9c97') * may[..., None] * .5
    d = np.hypot(xx - 382, yy - 150); mt = np.clip(42 - d, 0, 1) * (.74 + .2 * nhieu(30)); ra = ra * (1 - mt[..., None]) + mau('#d39a35') * mt[..., None]
    # Biển: lớp màu loang rồi nét sóng vảy
    song = np.clip((yy - bien - 7 * np.sin(xx / 38) - 4 * np.sin(xx / 15 + 1)) / 8, 0, 1) * np.clip((W - 26 - xx) / 40, 0, 1) * np.clip((xx - 22) / 40, 0, 1) * np.clip((H - 46 - yy) / 90, 0, 1); loang = song * (.50 + .34 * nhieu(70) + .12 * nhieu(18)); ra = ra * (1 - loang[..., None]) + mau('#2f7f86') * loang[..., None]
    muc = np.zeros((H, W))
    for h in range(9):
        y0 = bien + 10 + h * h * 1.5 + h * 14; b = 26 + h * 5.5; x = 22 - (h % 2) * b / 2 + rng.uniform(-6, 6)
        while x < W - 30:
            for k in range(3): r = b * (.52 - .14 * k); t = np.linspace(.16 * np.pi, .84 * np.pi, 60); net(muc, zip(x + b / 2 + np.cos(t) * r, y0 + b * .30 - np.sin(t) * r * .74), (1.15 - .25 * k + h * .05) * np.sin(np.linspace(.25, 2.9, 60)) ** .6)
            x += b
    m = (muc * song * (.75 + .25 * nhieu(20)))[..., None]; ra = ra * (1 - m) + mau('#173f4a') * m
    # Ghe: mảng mực đậm nhạt, viền nét
    k = 330 / g.shape[1]; gh, gw = int(g.shape[0] * k), 330; g, a = co(g[..., None], gw, gh)[..., 0], co(a[..., None], gw, gh)[..., 0]; Y, X = bien + 24 - gh, 78; dam = np.clip(1.10 - g * 1.25, .16, .94) * a; o = np.zeros((H, W)); o[Y:Y + gh, X:X + gw] = dam; nen = np.zeros((H, W)); nen[Y:Y + gh, X:X + gw] = a
    che = np.clip((bien + 16 + 5 * np.sin(xx / 21) - yy) / 6, 0, 1); nen, o = nen * che, o * che; ra = ra * (1 - nen[..., None] * .55) + mau('#e2c79a') * nen[..., None] * .55; ra = ra * (1 - o[..., None]) + mau('#2b1a12') * o[..., None]; return ra, song * (1 - np.clip(nen * 1.4, 0, 1))

def chup_muc(ten, bo=(), rong=None):  # chụp nhìn ngang một model rồi trả về ảnh có nền trong
    moi(); bpy.ops.import_scene.fbx(filepath=os.path.join(ART, 'Models', ten + '.fbx')); s = bpy.context.scene
    for o in [o for o in s.objects if o.name in bo]: bpy.data.objects.remove(o)
    b = [o.matrix_world @ V(c) for o in s.objects if o.type == 'MESH' for c in o.bound_box]; lo, hi = (V([f(p[i] for p in b) for i in range(3)]) for f in (min, max)); c = (lo + hi) / 2; cam = bpy.data.objects.new('m', bpy.data.cameras.new('m')); s.collection.objects.link(cam); s.camera = cam; cam.data.type = 'ORTHO'; cam.data.clip_end = 900
    cam.data.ortho_scale = (hi.x - lo.x) * 1.02; cam.location = c + V((0, -1, .10)).normalized() * 300; cam.rotation_euler = (c - cam.location).to_track_quat('-Z', 'Y').to_euler(); d = s.display.shading; s.render.engine = 'BLENDER_WORKBENCH'; d.light = 'STUDIO'; d.color_type = 'SINGLE'; d.single_color = (.8, .8, .8); d.show_cavity = True; d.cavity_type = 'BOTH'; d.show_object_outline = True; d.object_outline_color = (0, 0, 0)
    s.view_settings.view_transform = 'Standard'; s.render.film_transparent = True; s.render.resolution_x, s.render.resolution_y = 900, 620; p = os.path.join(bpy.app.tempdir, 'muc.png'); s.render.filepath = p; s.render.image_settings.file_format = 'PNG'; s.render.image_settings.color_mode = 'RGBA'; bpy.ops.render.render(write_still=True); return doc(p)

DONG = ['Đêm nay sóng cao hơn', 'mái trạm.', '', 'Máy phát mà tắt,', 'tàu ngoài khơi', 'sẽ mù đường.', '', 'Ta giữ máy.', '', 'Còn cuốn sổ trực này,', 'con giữ giùm.']
def trang_may(giay):  # lời nhật ký chương 2 gõ bằng máy chữ: mỗi con chữ lệch nhau một chút, mực đậm nhạt
    from giay import Giay
    goc = json.load(open(os.path.join(ART, '..', 'Data', 'Web', 'noi-dung.json'), encoding='utf-8')); loi = next(m for m in goc['scenes']['SCENES'] if m['id'] == 'ch2')['diary']['text']; assert ' '.join(x for x in DONG if x) == loi, 'Lời nhật ký chương 2 đã đổi, sửa DONG cho khớp'
    moi(); g = Giay(W, H, '#f0dcb4', 48); g.a[:] = giay; phong = 'C:/Windows/Fonts/courbd.ttf'  # Courier New có đủ dấu tiếng Việt, chỉ dùng để vẽ ảnh nên không kèm phông vào game
    r = g.r; co, buoc = 33, 17.2; y = 128
    for d in DONG:
        for i, k in enumerate(d):
            if k != ' ': g.chu(72 + i * buoc + r.normal(0, .5), y + r.normal(0, .8), k, co, '#2a2320', r.uniform(.70, .96), phong)
        y += 40 if d else 22
    for x in range(72, 72 + 18 * 20, 18): g.net([(x, 92), (x + 9, 92)], 1.6, '#2a2320', .7)
    return g.a

def trang_bao(giay):  # trạm và hải đăng trên đảo, mây dông, mưa xiên, tia chớp, biển động
    anh = chup_muc('Tram48860', ('CauTau',)); g, a = anh[..., 0] * anh[..., 3], anh[..., 3]; h, c = np.where(a.max(1) > .1)[0], np.where(a.max(0) > .1)[0]; g, a = g[h[0]:h[-1] + 1, c[0]:c[-1] + 1], a[h[0]:h[-1] + 1, c[0]:c[-1] + 1]; bien = 420; ra = giay.copy(); mau = lambda h: np.array([int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)])
    vien = np.clip((xx - 14) / 40, 0, 1) * np.clip((W - 20 - xx) / 40, 0, 1) * np.clip((yy - 14) / 40, 0, 1); pha = lambda m, k: ra * (1 - k[..., None]) + mau(m) * k[..., None]
    # Mây dông: ba lớp mực loang, dày ở trên
    may = np.clip(nhieu(150) * .55 + nhieu(60) * .32 + nhieu(24) * .16 - .10 - np.clip((yy - 60) / 420, 0, 1) * .55, 0, 1) * 2.1; ra = pha('#5d7078', np.clip(may, 0, 1) * vien * .62 + .34 * vien * np.clip((bien + 20 - yy) / 60, 0, 1)); ra = pha('#2c3a45', np.clip(may - .55, 0, 1) * vien * .95)
    # Luồng sáng hải đăng quét ngang trời
    den = (74, 196); u, v = xx - den[0], yy - den[1]; goc = np.arctan2(v, np.maximum(u, .01)); ra = pha('#ffe9b0', np.clip(1 - np.abs(goc + .16) / .085, 0, 1) * (u > 0) * np.exp(-u / 420) * .80 * vien)
    # Tia chớp
    muc = np.zeros((H, W)); x, y = 418., 60.; diem = [(x, y)]
    while y < bien - 6: x += rng.uniform(-17, 13); y += rng.uniform(13, 27); diem.append((x, y))
    def tia(ds, day):
        for (x0, y0), (x1, y1) in zip(ds, ds[1:]): n = 26; net(muc, zip(np.linspace(x0, x1, n), np.linspace(y0, y1, n)), [day] * n)
    tia(diem, 2.4); k = diem[len(diem) // 3]; tia([k] + [(k[0] + 13 * j + rng.uniform(-5, 5), k[1] + 17 * j) for j in range(1, 6)], 1.3); quang = sum(np.exp(-np.hypot(xx - p, yy - q) / 26) for p, q in diem) / 3; ra = pha('#fff3cf', np.clip(quang, 0, 1) * .62 * vien); ra = pha('#fffaf0', muc)
    # Biển động: loang sẫm, vảy sóng lớn và bọt
    song = np.clip((yy - bien - 13 * np.sin(xx / 47) - 7 * np.sin(xx / 19 + 1)) / 8, 0, 1) * np.clip((W - 26 - xx) / 40, 0, 1) * np.clip((xx - 22) / 40, 0, 1) * np.clip((H - 40 - yy) / 80, 0, 1); loang = song * (.66 + .30 * nhieu(70) + .12 * nhieu(18)); ra = pha('#27566b', np.clip(loang, 0, 1)); muc = np.zeros((H, W)); bot = np.zeros((H, W))
    for h in range(8):
        y0 = bien + 14 + h * h * 1.8 + h * 17; b = 40 + h * 7; x = 20 - (h % 2) * b / 2 + rng.uniform(-6, 6)
        while x < W - 30:
            for k in range(3): r = b * (.56 - .15 * k); t = np.linspace(.10 * np.pi, .80 * np.pi, 80); net(bot if k == 0 and h % 2 else muc, zip(x + b / 2 + np.cos(t) * r + 5 * (1 - k), y0 + b * .30 - np.sin(t) * r * .92), (1.5 - .3 * k + h * .06) * np.sin(np.linspace(.25, 2.9, 80)) ** .6)
            x += b
    ra = pha('#0e2a3a', muc * song * (.75 + .25 * nhieu(20))); ra = pha('#e8efe6', bot * song * .85)
    # Đảo: gò cát mực, trạm và hải đăng đậm nhạt
    dat = np.clip((yy - (bien - 22 + 26 * ((xx - 262) / 235) ** 8 + 3 * np.sin(xx / 13))) / 4, 0, 1) * np.clip((bien + 12 + 9 * np.sin(xx / 47) + 4 * np.sin(xx / 11) - yy) / 5, 0, 1) * np.clip((492 - xx) / 20, 0, 1) * np.clip((xx - 26) / 20, 0, 1); ra = pha('#8d7a5a', dat * .9); ra = pha('#3c3328', dat * np.clip(nhieu(14) - .35, 0, 1) * .9)
    gw = 408; gh = int(g.shape[0] * gw / g.shape[1]); g, a = co(g[..., None], gw, gh)[..., 0], co(a[..., None], gw, gh)[..., 0]; Y, X = bien - 8 - gh, 46; dam = np.clip(1.16 - g * 1.2, .22, .95) * a; o, nen = np.zeros((H, W)), np.zeros((H, W)); o[Y:Y + gh, X:X + gw] = dam; nen[Y:Y + gh, X:X + gw] = a; ra = pha('#cdbb95', nen * .75); ra = pha('#1c1a1e', o)
    # Mưa xiên
    mua = np.zeros((H, W))
    for _ in range(170): x, y, d = rng.uniform(30, W + 60), rng.uniform(20, bien + 60), rng.uniform(16, 44); n = int(d * 1.6); net(mua, zip(np.linspace(x, x - d * .42, n), np.linspace(y, y + d, n)), [.35] * n)
    ra = pha('#e9efe9', mua * vien * .42); return ra, song * (1 - np.clip(nen + dat, 0, 1))

nen = doc(os.path.join(ART, '..', 'UI', 'Web', 'so', 'trang-doi.png'))[..., :3]; h0, w0 = nen.shape[:2]; cat = lambda x0, x1: co(nen[int(.052 * h0):int(.925 * h0), int(x0 * w0):int(x1 * w0)], W, H)
def luu(ten, trai, phai, bien):
    anh = np.ones((H, W * 2, 4)); anh[:, :W, :3] = trai; anh[:, W:, :3] = phai; anh[:, :W, 3] = 0; anh[:, W:, 3] = bien
    i = bpy.data.images.new(ten, W * 2, H, alpha=True); i.alpha_mode = 'CHANNEL_PACKED'; i.pixels.foreach_set(np.clip(anh[::-1], 0, 1).astype(np.float32).ravel()); i.filepath_raw = os.path.join(ART, 'Textures', ten + '.png'); i.file_format = 'PNG'; i.save(); print('[so]', ten, anh.shape)
trai, phai = cat(.058, .496), cat(.506, .938); sys.path.insert(0, os.path.join(GOC, 'Tools'))
if 'trang2' not in sys.argv: tach(); luu('T_TrangSo', trang_chu(trai), *trang_tranh(phai))
rng = np.random.default_rng(48860); luu('T_TrangSo2', trang_may(trai), *trang_bao(phai))
