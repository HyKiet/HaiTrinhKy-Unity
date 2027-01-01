"""Blender 5.2 -b --factory-startup -P Tools/dung-hanh-trinh-1956.py"""
import bpy
import runpy
from math import sin, cos, pi
from pathlib import Path
kit = runpy.run_path(str(Path(__file__).with_name('dung-van-kho.py')))
box, lathe, finish, export = (kit[k] for k in ('box','lathe','finish','export'))
gold, wood, teak, dark, teal, red, ivory = 'E6B35E','7B3C25','B96F40','302021','1A4947','BE4127','F6DAA1'

# The bow points down Blender Y (+Z in Unity). Inner and outer hull share stations.
stations = [(-2.65,.028,.92),(-2.05,.68,.74),(-1,.99,.61),(.42,1.04,.55),(1.7,.91,.61),(2.2,.78,.7)]
def strake(name,sign,a,b,c):
    vertices=[]
    for y,w,h in stations:
        for dx,dz in (a,b):
            vertices.append((sign*w*dx,y,h+dz))
    faces=[(i,i+1,i+3,i+2) for i in range(0,len(vertices)-2,2)]
    mesh=bpy.data.meshes.new(name)
    mesh.from_pydata(vertices,[],faces)
    obj=bpy.data.objects.new(name,mesh)
    bpy.context.scene.collection.objects.link(obj)
    bpy.context.view_layer.objects.active=obj
    finish(name,c,0)
    obj.modifiers.new('Plank','SOLIDIFY').thickness=.044
    edge=obj.modifiers.new('Rim','BEVEL')
    edge.width=.009
    edge.segments=2

box('Song',(0,0,.03),(.24,4.32,.18),wood)
for s in (-1,1):
    points=[(0,-.8),(.61,-.67),(.87,-.39),(.98,-.2),(1,-.14),(1,-.04),(1.02,.03),(.93,.03)]
    for i,color in enumerate([wood,teal,teal,ivory,red,teak,gold]):
        strake('Van',s,points[i],points[i+1],color)
    for j in range(3):
        box('San',(s*(.103+j*.206),.26,.13),(.199,3.42,.075),[teak,'AB6236',teak][j],.008)
    for y in (-1.24,.92):
        box('Chot',(s*.91,y,.65),(.074,.1,.25),gold,.012)
    box('Dam',(s*1.06,.44,.61),(.07,3.48,.07),wood,.018,s*.1)
    box('MaiCheo',(s*.91,1.9,.595),(.195,.82,.055),teak,.022,s*.1)
for y,w in ((-1.49,1.53),(.91,1.89),(1.9,1.53)):
    box('Ghe',(0,y,.51),(w,.38,.08),teak,.016)
for i in range(4):
    bpy.ops.mesh.primitive_torus_add(major_radius=.19+i*.033,minor_radius=.023,major_segments=24,minor_segments=6,location=(.31,1.91,.58+i*.018))
    finish('Day',ivory,0)
box('Hom',(0,-1.46,.75),(.75,.48,.43),teal,.04)
for x in (-.27,.27): box('Dai',(x,-1.46,.75),(.05,.49,.44),gold,.008)
export('XuongGo','Song')

lathe('ThanPhao',(0,0,0),[(-.25,.18),(.1,.48),(.36,.44),(.56,.18)],red,16)
lathe('Son',(0,0,0),[(.19,.475),(.31,.46)],ivory,16)
lathe('Cot',(0,0,0),[(.42,.048),(1.9,.048)],dark,12)
box('Co',(.395,0,1.55),(.78,.045,.55),gold,.01)
box('VienCo',(.76,0,1.55),(.065,.052,.55),red,.008)
export('PhaoCo','ThanPhao')
for j,(x,y,z,r) in enumerate([(0,0,.04,1.85),(-1.25,.64,.01,1.1),(1.1,-.5,0,.95)]):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1,radius=r,location=(x,y,z))
    o=finish('Ran'+str(j),['514541','817065','6D5B4E'][j],.04)
    o.scale=(1,.85,.77)
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
export('RanNgam','Ran0')

# Receiver cabinet, screen, speaker grilles, brass fasteners and rotary controls.
box('Vo',(0,0,0),(3.64,.65,2.03),wood,.11)
box('VienDong',(0,-.33,0),(3.51,.04,1.91),gold,.045)
box('May',(0,-.363,0),(3.45,.06,1.85),teal,.048)
box('Man',(0,-.4,.34),(2.16,.09,.865),gold,.055)
box('Kinh',(0,-.45,.34),(2.06,.04,.773),'102A2C',.04)
for s in (-1,1):
    box('Loa',(s*1.394,-.403,.34),(.45,.07,.87),dark,.024)
    for j in range(10): box('Nan',(s*1.394,-.457,.002+j*.076),(.438,.034,.038),teak,.01)
    for z in (-.82,.82):
        lathe('Oc',(s*1.61,-.405,z),[(0,.038),(.012,.038)],gold,12).rotation_euler.x=pi/2
    lathe('Vanh',(s*.94,-.407,-.46),[(0,.345),(.04,.34)],dark,48).rotation_euler.x=pi/2
    for j in range(17):
        a=(j-8)*.285
        box('Vach',(s*.94+.307*sin(a),-.453,-.46+.307*cos(a)),(.013,.014,.053 if j%4==0 else .03),ivory,.002).rotation_euler.y=a
    box('TayCam',(s*.69,0,1.09),(.082,.19,.24),gold)
box('Quai',(0,0,1.21),(1.47,.195,.105),dark)
box('BangSo',(0,-.406,-.45),(1.04,.05,.57),gold,.026)
box('MatSo',(0,-.444,-.45),(1,.036,.51),'132D2D',.018)
for i in range(12):
    box('VanGo',((i-5.5)*.73,.55,-.05),(.724,.15,4.6),[wood,'6C3420','8A4D2D'][i%3],.016)
box('Lot',(0,.42,0),(4.96,.045,2.6),'233F3B',.02)
for x in (-2.42,-2.38,2.38,2.42): box('Ne',(x,.39,0),(.012,.012,2.58),gold,.002)
export('DaiThu','Vo')
box('Tam',(0,0,0),(.04,.04,.04),dark,.003)
lathe('Num',(0,0,0),[(0,.25),(.12,.245),(.16,.213)],'49312A',36).rotation_euler.x=pi/2
lathe('Nut',(0,-.155,0),[(0,.187),(.018,.18)],teak,36).rotation_euler.x=pi/2
for i in range(24):
    a=i*pi/12
    box('Gan',(.236*sin(a),-.065,.236*cos(a)),(.024,.118,.037),gold if i%3==0 else wood,.004).rotation_euler.y=a
box('Kim',(0,-.184,.122),(.032,.023,.208),ivory,.005)
export('NumDai','Tam')
for name,x in [('PhaoCo',3),('RanNgam',6),('DaiThu',13),('NumDai',18)]:
    bpy.data.objects[name].location.x=x
bpy.ops.wm.save_as_mainfile(filepath=str(kit['src']/'HanhTrinh1956.blend'),compress=True)
