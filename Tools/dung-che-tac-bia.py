"""Blender 5.2 -b --factory-startup -P Tools/dung-che-tac-bia.py"""
import bpy
import json
import runpy
from math import pi, sin, cos
from pathlib import Path

kit = runpy.run_path(str(Path(__file__).with_name('dung-van-kho.py')))
box, lathe, export = (kit[k] for k in ('box', 'lathe', 'export'))
game = kit['game']
rule = json.loads((game/'Data/Web/noi-dung.json').read_text('utf-8-sig'))['ch3']['RULES_1956'][0]
font = bpy.data.fonts.load(str(game/'Fonts/Lora-Bold.ttf'))
ink, brass, wood = '55332A', 'DDA656', '893E28'

# Viewed from the -Y side in Blender: X on the page goes right.
def slab(name, w, bottom, top, clip, front, back, color, bevel):
    outline = [(-w,bottom),(w,bottom),(w,top-clip),(w-clip,top),(-w+clip,top),(-w,top-clip)]
    verts = [(x,y,z) for y in (-front,back) for x,z in outline]
    faces = [tuple(range(6)),tuple(reversed(range(6,12)))]
    faces += [(i,i+6,(i+1)%6+6,(i+1)%6) for i in range(6)]
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(verts, [], faces)
    obj = bpy.data.objects.new(name,mesh)
    bpy.context.scene.collection.objects.link(obj)
    bpy.context.view_layer.objects.active = obj
    kit['finish'](name,color,bevel)

slab('Loi',.57,-.34,2.08,.16,.115,.16,'A99880',.042)
slab('Go',.548,-.31,2.055,.14,.141,-.089,'E3D3B4',.016)
slab('Chi',.518,-.28,2.018,.117,.152,-.13,'937963',.009)
export('Bia1956','Loi')

def label(title,z,w):
    bpy.ops.object.text_add(location=(0,-.162,z),rotation=(pi/2,0,0))
    obj = bpy.context.object
    text = obj.data
    text.font, text.body = font, title
    text.align_x = text.align_y = 'CENTER'
    text.resolution_u, text.extrude = 4,.005
    text.materials.append(kit['mat'](ink))
    bpy.context.view_layer.update()
    obj.scale *= w/obj.dimensions.x
    bpy.ops.object.convert(target='MESH')

label(rule['island'].upper(),1.42,.84)
label(rule['decree'],.37,.60)
for i,z in enumerate((.573,1.236,.11)):
    for sign in (-1,1):
        box('ChiKhac'+str(i)+str(sign),(.24*sign,-.163,z),(.363,.006,.009),ink,.002)
    box('Tram',(0,-.164,z),(.042,.007,.042),ink,.002).rotation_euler.y = pi/4
# Small compass rose.
for i in range(8):
    a = i*pi/4
    h = .134 if i%2 == 0 else .085
    bpy.ops.mesh.primitive_cone_add(vertices=4,radius1=.038,radius2=.001,depth=h,
        location=(h*.5*sin(a),-.164,1.755+h*.5*cos(a)))
    kit['finish']('Huong',ink if i%2 == 0 else '99613A',0).rotation_euler.y = a
bpy.ops.mesh.primitive_torus_add(major_radius=.099,minor_radius=.006,major_segments=36,
    minor_segments=6,location=(0,-.164,1.755),rotation=(pi/2,0,0))
kit['finish']('Vong',ink,0)
export('ChuBia','ChiKhac01')

lathe('MuiDuc',(0,0,0),[(0,.004),(.06,.022),(.19,.024),(.21,.035)],'626B72',8)
lathe('Chuoi',(0,0,0),[(.2,.038),(.26,.052),(.34,.044),(.43,.059),(.49,.045)],wood,12)
for z,r in ((.2,.045),(.245,.053),(.436,.06),(.475,.053)):
    lathe('Dong',(0,0,0),[(z,r),(z+.015,r)],brass,16)
lathe('Dau',(0,0,0),[(.49,.048),(.508,.046)],'494441',12)
export('DucDa','MuiDuc')

box('HatMai',(0,0,.035),(.32,.205,.07),'586066',.018)
box('Dem',(0,0,.081),(.322,.206,.036),brass,.009)
box('Nam',(0,0,.127),(.303,.192,.09),wood,.032)
for x in (-.093,.093):
    box('Nep',(x,0,.159),(.021,.17,.026),brass,.009)
export('BanMai','HatMai')

for i in range(9):
    box('Van'+str(i),((i-4)*.54,.24,.87),(.537,.15,3.68),
        ['71402A','77472F','804E34'][i%3],.014)
    for z in (-.75,2.49):
        lathe('Dinh',((i-4)*.54,.162,z),[(0,.02),(.015,.021)],brass,10).rotation_euler.x = pi/2
box('Vai',(0,.156,.87),(2.36,.016,3.28),'27534E',.007)
for x in (-1.11,-1.08,1.08,1.11):
    box('Soc',(x,.146,.87),(.012,.006,3.27),'D0B274',.001)
export('BanDuc','Van4')
# Arrange the editable source only. The game uses the exported pivots.
bpy.data.objects['BanDuc'].location.x = -3.25
bpy.data.objects['DucDa'].location = (1.08,0,.76)
bpy.data.objects['BanMai'].location = (1.08,0,.21)
bpy.ops.file.pack_all()
bpy.ops.wm.save_as_mainfile(filepath=str(kit['src']/'CheTacBia.blend'),compress=True)
