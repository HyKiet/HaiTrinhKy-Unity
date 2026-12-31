"""Blender 5.2 -b --factory-startup -P Tools/dung-be-bia.py"""
# Reuse the stamp's mesh helpers and vertex colour export.
from pathlib import Path
import runpy
import bpy
import random
from math import pi, sin, cos
from mathutils import Vector

vk = runpy.run_path(str(Path(__file__).with_name('dung-van-kho.py')),run_name='dung_be_bia')
box, disc, lathe, export = [vk[x] for x in ('box','disc','lathe','export')]
gold, red = vk['gold'], vk['red']
random.seed(1838)
wood, edge, dark, rope = 'AB6236','CC8A51','52342A','E6BB75'
# Origin matches the top of the sand. Keep the two interaction heights at .45 and .95.
box('Mong',(0,0,.01),(2.86,2.24,.28),'847A6D',.065)
box('Chan',(0,0,.24),(2.57,1.98,.24),'AA9783',.034)
box('Gio',(0,0,.29),(2.59,2,.045),'79695F',.012)
box('Mat',(0,0,.399),(2.7,2.08,.102),'D3C1A2',.032)
for z,w,d,h,c in [(.5,1.82,1.04,.1,'82766E'),(.693,1.62,.88,.29,'B6A690'),(.84,1.68,.94,.06,'8E7E72'),(.91,1.8,1,.08,'DCCAB0')]:
    box('Bac',(0,.35,z),(w,d,h),c,.024)
for i in (-1,1):
    for j in (-1,1):
        disc('Tan dong',(i*1.16,j*.82,.45),.055,.016,gold)
    for j in (-1,0,1):
        box('Ranh',(i*.82,.35+j*.23,.698),(.026,.07,.21),'928477',.01)
for x in [-.67,.67]:
    box('Nep da',(x,-.1,.7),(.1,.045,.24),'DCCAB0',.014)
export('BeDa', 'Mong')

# Packing planks, coil, peg lines and a caulking mallet.
def bar(name, a, b, r, c, n=10):
    a,b = Vector(a),Vector(b)
    o=lathe(name,a,[(0,r),((b-a).length,r)],c,n)
    o.rotation_euler=(b-a).to_track_quat('Z','Y').to_euler()
    return o

for i in range(5):
    box('Van',(0,i*.34-.68,.028),(2.5,.328,.118),[wood,edge,'B97643'][i%3],.019)
    for x in [-1.09,1.09]:
        disc('Dinh',(x,i*.34-.68,.087),.022,.008,dark)
for z in [.148,.242,.336]:
    for r in ([.34,.44,.54] if z<.3 else [.39,.49]):
        bpy.ops.mesh.primitive_torus_add(major_radius=r,minor_radius=.053,
            major_segments=32,minor_segments=6,location=(-.44,.075,z))
        bpy.context.object.data.materials.append(vk['mat'](rope if r<.5 else 'CB9350'))
for x in [-.44-.44,-.44+.44]:
    for off in [-.05,.05]:
        bpy.ops.mesh.primitive_torus_add(major_radius=.163,minor_radius=.024,
            major_segments=14,minor_segments=5,location=(x,off+.075,.246),rotation=(pi/2,0,0))
        bpy.context.object.data.materials.append(vk['mat']('86492E'))
export('DoNghe','Van')

# Head at the origin, handle along local +X in Unity.
bar('Can',(-1.34,0,0),(.08,0,0),.073,'E0A75E')
bar('Nam',(-1.41,0,0),(-.96,0,0),.091,dark)
for i in range(6):
    x=-1.39+i*.073
    bar('Quan',(x,0,0),(x+.026,0,0),.095,'BC7442')
bar('Vo',(0,-.44,0),(0,.44,0),.205,'793C25',16)
for i in [-1,1]:
    bar('Dai',(0,i*.29,0),(0,i*.35,0),.214,gold,16)
    bar('Mat',(0,i*.44,0),(0,i*.448,0),.175,edge,16)
export('VoGo','Vo')

for i in range(4):
    x=i*1.5
    bar('Coc',(x,0,-.2),(x,0,.84),.067,wood)
    for z in [.54,.61,.68]:disc('Buoc',(x,0,z),.083,.062,rope)
    disc('Son',(x,0,.76),.069,.09,red)
    if i:
        def point(u):
            return (x-1.5+1.5*u,0,.63-.19*sin(pi*u))
        for j in range(8):bar('Day',point(j/8),point((j+1)/8),.028,rope,6)
    for k in range(7):
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1,radius=1,location=(x+random.uniform(-.46,.46),random.uniform(-.28,.28),.002))
        o=bpy.context.object
        r=random.uniform(.068,.175)
        o.scale=(r,r*.82,r*.64)
        o.data.materials.append(vk['mat'](random.choice(['A59073','C6B18F','E0C9A8'])))
export('DayCoc','Coc')
for i,name in enumerate(['BeDa','DoNghe','DayCoc','VoGo']):
    bpy.data.objects[name].location.x=i*5
bpy.ops.wm.save_as_mainfile(filepath=str(vk['src']/'DungBia.blend'),compress=True)
