"""Blender 5.2 -b --factory-startup -P Tools/dung-chi-tiet-ch3.py"""
import bpy,runpy
from pathlib import Path
from math import cos,sin,pi
from random import Random
from mathutils import Vector

kit=runpy.run_path(str(Path(__file__).with_name('dung-van-kho.py')))
box,lathe,finish,export=[kit[k] for k in ('box','lathe','finish','export')]
gold,wood,red,teal,paper,ink='E6B666','894931','AA3C28','215450','FAE1AC','35272A'
rnd=Random(1956)
def bar(a,b,d,c):
    a,b=Vector(a),Vector(b)
    ob=box('Go',(a+b)/2,(d,d,(a-b).length),c,d*.09)
    ob.rotation_euler=(b-a).to_track_quat('Z','Y').to_euler()
    return ob
def ball(pos,scale,c):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1,radius=1,location=pos)
    o=finish('Hat',c,0)
    o.scale=scale
    return o
def ring(pos,r,t,c,angle=0):
    bpy.ops.mesh.primitive_torus_add(location=pos,major_radius=r,minor_radius=t,major_segments=36,minor_segments=6)
    o=finish('Vong',c,0)
    o.rotation_euler.x=angle
    return o
def dot(pos,r,h,c):
    return lathe('Chot',pos,[(0,r),(h,r)],c,16)
def base(n):
    box(n,(0,0,0),(.01,.01,.01),wood,.001)
# Sea hibiscus thicket with spreading branches and gold flowers.
base('Goc')
for j in range(7):
    a=j*2.4
    h=rnd.uniform(1.6,3.0)
    u=Vector((cos(a),sin(a),0))
    mid=u*.4+Vector((0,0,h*.55))
    end=u*rnd.uniform(.65,1.5)+Vector((0,0,h))
    bar((0,0,-.2),mid,.16,'74412C')
    bar(mid,end,.11,wood)
    for k in range(5):
        v=end+Vector((rnd.uniform(-.58,.58),rnd.uniform(-.58,.58),rnd.uniform(-.26,.37)))
        ball(v,(.78,.62,.54),rnd.choice(['567937','70903A','405E35','94A43B','96AB4B']))
        if k%2==0: ball(v+u*.63,(.13,.11,.125),'FFC755')
export('PhongBa3','Goc')
base('Cat')
for j in range(26):
    a=j*2.4
    v=Vector((rnd.uniform(-.8,.8),rnd.uniform(-.5,.5),0))
    leaf=ball(v+Vector((0,0,.13)),(.09,.058,rnd.uniform(.19,.46)),rnd.choice(['87AE58','597647','ADBB55','DADB80']))
    leaf.rotation_euler=(.78,.18,a)
    if j%5==0: ball(v+Vector((0,0,.21)),(.10,.10,.07),'EFB2B2')
export('MuongBien3','Cat')
base('VoOc')
for j in range(14):
    v=(rnd.uniform(-.93,.93),rnd.uniform(-.62,.62),.015)
    ball(v,(.145,.096,.065),rnd.choice(['E3B77D','CE9974','FFEFCC','BF765F'])).rotation_euler.z=j*.8
for i in range(5):
    a=2*pi*i/5
    o=ball((.12*sin(a),.12*cos(a),.055),(.055,.17,.045),'DE6742')
    o.rotation_euler.z=-a
export('SaoBien3','VoOc')
base('May')
box('Chan',(0,0,.06),(.73,.57,.11),ink,.04)
box('Vo',(0,-.1,.15),(.7,.36,.24),teal,.04)
box('Mat',(0,.13,.119),(.636,.31,.07),'423837',.01)
box('Giay',(0,-.215,.36),(.485,.024,.35),paper,.006)
for i in range(5): box('Dong',(0,-.199,.41+.021*i),(.29+.06*sin(i),.005,.004),'937752',.001)
bar((-.43,-.105,.3),(.43,-.105,.3),.066,ink)
for i in range(9):
    for j in range(3):
        x,y=(i-4)*.065+(j%2)*.018,.07+j*.071
        dot((x,y,.15),.026,.038,gold)
        dot((x,y,.186),.021,.008,paper)
box('Cach',(0,.261,.18),(.32,.044,.026),teal,.007)
for s in [-1,1]:
    dot((s*.247,-.044,.26),.062,.03,ink)
    dot((s*.247,-.044,.29),.031,.01,gold)
export('MayChu3','May')
base('Quat')
dot((0,0,0),.235,.066,teal)
bar((0,0,.04),(0,0,.57),.069,gold)
for d,r in [(0,.36),(.09,.33),(.14,.26),(.16,.17)]:
    ring((0,d,.59),r,.011,gold,pi/2)
for j in range(12):
    a=j*pi/6
    bar((0,.17,.59),(.356*sin(a),.015,.59+.356*cos(a)),.009,'AB7840')
ball((0,-.05,.59),(.135,.15,.135),teal)
ball((0,.17,.59),(.055,.037,.055),red)
export('Quat3','Quat')
base('Truc')
for j in range(4):
    a=j*pi/2
    ball((.17*sin(a),0,.17*cos(a)),(.1,.039,.17),'398783').rotation_euler.y=a+.26
export('CanhQuat3','Truc')
base('DongHo')
lathe('So',(0,0,0),[(0,.468),(.07,.468)],paper,48).rotation_euler.x=-pi/2
ring((0,.054,0),.479,.043,wood,pi/2)
for j in range(12):
    a=j*pi/6
    box('Vach',(.396*sin(a),.082,.396*cos(a)),(.022,.01,.076),ink,.003).rotation_euler.y=a
bar((0,.101,0),(-.238,.101,.067),.032,ink)
bar((0,.11,0),(.22,.11,.28),.017,red)
export('DongHo3','DongHo')
base('Cheo')
bar((-.52,0,0),(1.8,0,0),.068,wood)
for x in [0,.08,1.46,1.53]:box('Nep',(x,0,0),(.046,.084,.084),gold,.008)
box('Ban',(1.87,0,0),(.78,.245,.074),'B9693C',.035)
box('Vien',(2.126,0,0),(.09,.25,.08),teal,.009)
export('MaiCheo3','Cheo')
base('Choi')
box('Can',(0,0,.16),(.36,.12,.085),wood,.016)
box('Vien',(0,0,.117),(.37,.126,.026),gold,.003)
for j in range(21):
    x=(j-10)*.016
    bar((x*1.16,0,.017),(x,0,.12),.016,rnd.choice(['B38247','E4B868','F0D190']))
export('ChoiDa3','Choi')
# Work table viewed from above. Red felt edging, brass fasteners and paper stacks.
box('Ban',(0,0,-.15),(8,5,.235),wood,.06)
for j in range(13):
    box('Dam',((j-6)*.6,0,-.052),(.594,4.9,.08),['81432D','6A311E','864D35'][j%3],.011)
box('Dong',(0,0,-.004),(4.97,2.62,.036),gold,.045)
box('Ni',(0,0,.011),(4.90,2.56,.025),'25514A',.025)
for s in [-1,1]:
    for q in [-1,1]:dot((s*2.38,q*1.202,.03),.031,.013,gold)
    for i in range(6):
        box('Tap',(s*2.91,s*.65,.03+.042*i),(.62,.91,.04),paper if i<5 else red,.01,.03*i*s)
    for j in range(3):box('But',(s*(2.57+.07*j),-s*.6,.058),(.044,.82,.046),[gold,teal,red][j],.009,.07)
    for j in range(3):ring((s*2.93,s*.65,.29+j*.018),.17,.014,paper)
export('BanChungCu3','Ban')
base('Dinh')
dot((0,0,0),.025,.055,gold)
ball((0,0,.065),(.046,.046,.037),red)
export('Ghim3','Dinh')
for i,o in enumerate(bpy.context.scene.objects):
    if o.get('exported'):o.location=(i%4*9,i//4*7,0)
bpy.ops.wm.save_as_mainfile(filepath=str(kit['src']/'ChiTietCh3.blend'),compress=True)
