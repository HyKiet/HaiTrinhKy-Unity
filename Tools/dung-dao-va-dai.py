"""Blender -b --factory-startup -P Tools/dung-dao-va-dai.py"""
from pathlib import Path
from math import sin,cos,pi
from random import Random
from mathutils import Vector
import bpy,runpy
kit=runpy.run_path(str(Path(__file__).with_name('dung-van-kho.py')))
box,lathe,finish,export=[kit[k] for k in ('box','lathe','finish','export')]
gold,honey,red,paper,dark='E8B961','965321','BE4829','FFE8AA','342933'
rnd=Random(73)
def rock(name,p,scale,c,sub=1):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=sub,radius=1,location=p)
    o=finish(name,c,0)
    o.scale=scale
    return o
def rod(a,b,r,c):
    a,b=Vector(a),Vector(b)
    o=lathe('Canh',a,[(0,r),((b-a).length,.68*r)],c,7)
    o.rotation_euler=(b-a).to_track_quat('Z','Y').to_euler()
# A small branching reef, its upper tips just under the water surface.
rock('Nen',(0,0,.08),(1.24,.78,.27),'386863')
for i in range(9):
    p=Vector((rnd.uniform(-.87,.87),rnd.uniform(-.46,.46),.18))
    rock('Da',p,(.43,.32,.16),rnd.choice(['518379','527575','679583']))
    col=rnd.choice(['FF9269','EDBD58','CB6760','CE93BA'])
    q=p+Vector((.06,0,rnd.uniform(.23,.43)))
    rod(p,q,.058,col)
    for j in range(4):
        t=j*pi/2+i
        h=q+Vector((.14*cos(t),.14*sin(t),rnd.uniform(.025,.21)))
        rod(q,h,.034,col)
        rod(h,h+Vector((0,0,.077)),.023,'FFDEAA')
export('SanHo3','Nen')
# Two sets of files, with tabs, brass corner guards and keyhole.
box('The',(0,0,.15),(.01,.01,.01),honey,0)
for s in (-1,1):
    for j in range(5):
        x=s*.63
        box('Bia',(x,-.23+.098*j,.257),(.56,.065,.32),['926648','C49963','EBD196','618E7E','BB7444'][j],.01)
        box('Mep',(x,-.23+.098*j,.412),(.49,.055,.014),paper,.002)
        box('Tai',(x+s*(j-2)*.088,-.22+.098*j,.447),(.096,.04,.076),paper,.006)
    for z in (.154,.51):
        box('Boc',(s*.845,.433,z),(.118,.024,.083),gold,.008)
        rock('Vit',(s*.845,.449,z),(.014,.012,.014),honey)
    box('Ong',(s*.52,.441,.31),(.116,.016,.17),gold,.01)
    rock('Lo',(s*.52,.457,.328),(.028,.01,.028),dark)
    box('Khoa',(s*.52,.459,.296),(.026,.012,.05),dark,.002)
export('TepGiay3','The')
# The dial plane faces Unity +Z. Black ticks progress left to right on screen.
box('Hop',(0,0,0),(1,.042,.493),dark,.02)
box('Dong',(0,-.024,0),(.965,.023,.454),gold,.01)
box('Men',(0,-.041,0),(.923,.02,.412),paper,.01)
for j in range(31):
    a=(j-15)*.048
    z=.473*cos(a)-.294
    box('Moc',(.473*sin(a),-.057,z),(.009,.01,.048 if j%5==0 else .025),red if j>=25 else dark,.001).rotation_euler.y=a
for s in (-1,1):
    for z in (-.16,.16):rock('Oc',(s*.411,-.057,z),(.017,.009,.017),honey)
export('VuKe3','Hop')
box('Truc',(0,0,0),(.05,.045,.05),honey)
for j in range(36):
    a=j*pi/18
    box('Khia',(.231*sin(a),-.142,.231*cos(a)),(.016,.039,.028),gold if j%3==0 else honey,.002).rotation_euler.y=a
for r,c,d in [(.172,gold,.174),(.156,dark,.181),(.105,honey,.186),(.088,'603628',.197)]:
    lathe('Tay',(0,-d,0),[(0,r),(.012,r*.97)],c,40).rotation_euler.x=pi/2
box('Chi',(0,-.219,.126),(.022,.016,.164),paper,.004)
export('KhiaNum3','Truc')
# Stone plinth and a brass-tipped pole for the last camera shot.
lathe('Chan',(0,0,0),[(0,.42),(.16,.37),(.19,.3),(.27,.28),(.29,.18)],'CDA579',8)
lathe('Cot',(0,0,.29),[(0,.054),(3.73,.034)],'C59E65')
for z in (.34,.39,2.69,3.89,4.02):lathe('Nep',(0,0,z),[(0,.064),(.034,.064)],gold)
rock('Dinh',(0,0,4.1),(.079,.079,.079),gold,2)
rod((.065,0,.45),(.065,0,3.93),.009,paper)
for i in range(44):
    a=i*2.4
    d=.55+1.9*rnd.random()
    rock('Bai',(d*cos(a),d*sin(a),-.18-.18*d),(.67,.74,.27),rnd.choice(['BC8255','90634B','CA9766']))
export('CotCo3','Chan')
for i,o in enumerate(bpy.context.scene.objects):
    if o.get('exported'):o.location=(i*5,0,0)
bpy.ops.wm.save_as_mainfile(filepath=str(kit['src']/'DaoVaDai.blend'),compress=True)
