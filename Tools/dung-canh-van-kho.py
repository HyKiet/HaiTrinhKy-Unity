"""Blender -b --factory-startup -P Tools/dung-canh-van-kho.py"""
from pathlib import Path
from math import pi, sin, cos
import bpy
import random
import runpy
from mathutils import Vector

vk = runpy.run_path(str(Path(__file__).with_name('dung-van-kho.py')))
box, lathe, export = [vk[k] for k in ('box','lathe','export')]
random.seed(56)
R = random.uniform
pick = random.choice
Z = Vector((0,0,1))
O = Vector((0,0,0))

def pole(a,b,r,c,n=8):
    d=Vector(b)-Vector(a)
    ob=lathe('Cot',a,[(0,r),(d.length,r)],c,n)
    ob.rotation_euler=d.to_track_quat('Z','Y').to_euler()

def patch(name, pts, faces, c):
    m=bpy.data.meshes.new(name)
    m.from_pydata(pts,[],faces)
    m.materials.append(vk['mat'](c))
    ob=bpy.data.objects.new(name,m)
    bpy.context.scene.collection.objects.link(ob)

def pebble(p,scale,c,angle=0):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1,radius=1,location=p)
    o=bpy.context.object
    o.scale=scale
    o.rotation_euler.z=angle
    o.data.materials.append(vk['mat'](c))

def axis(a):
    return Vector((cos(a),sin(a),0))

# Slit palm leaflets with a raised central rib, broad leaves in the undergrowth.
def leaf(p,a,length,rise,arch,w,c,n):
    u=axis(a)
    v=axis(a+pi/2)
    def mid(t):return p+u*(length*t)+Z*(rise*t+arch*4*t*(1-t))
    for sign in (-1,1):
        verts=[]
        faces=[]
        for i in range(n):
            t=i/n
            q=(i+1)/n
            def edge(t):
                f=sin(pi*t)**.6
                return mid(t)+(sign*v+u*.29-Z*.48)*(w*f)
            k=len(verts)
            verts.extend([mid(t),mid(q),edge(q),edge(t+.045/n)])
            faces.append([k,k+1,k+2,k+3] if sign>0 else [k+3,k+2,k+1,k])
        patch('La',verts,faces,c)

def flower(p,r,c):
    for i in range(5):
        a=i*2*pi/5
        pebble(p+axis(a)*r*.64,(r*.64,r*.42,r*.28),c,a)
    pebble(p+Z*r*.18,(r*.4,r*.4,r*.28),'FFAF32')

greens=['42704A','5C963A','8BB948','8DA442','417565','BED55E']
sand=['CDAD87','E4CE9C','BCA47F','F7DEA9','E8C698']
box('GocBui',(0,0,-.06),(.18,.18,.12),sand[0],0)
for j in range(9):
    p=Vector((R(-1,1),R(-.48,.48),-.03))
    h=R(.38,.86)
    pebble(p,(.45,.42,h*.4),pick(greens[:3]))
    for i in range(8):
        leaf(p,i*.785+R(-.28,.28),R(.21,.6),h*R(.5,1),.13,R(.074,.17),pick(greens),3)
    if j%2:
        p+=Z*h*.8
        flower(p,.119,pick(['FFF8D7','F98C71','FFA391']))
        flower(p+Vector((.18,.1,-.08)),.083,'FFFAE5')
for i in range(9):
    r=R(.09,.4)
    pebble((R(-1.35,1.35),R(-.79,-.36),0),(r,r*.73,r*.58),pick(sand),i)
export('BuiHoa','GocBui')

box('GocDa',(0,0,-.05),(.1,.1,.12),sand[0],0)
for i in range(18):
    r=R(.11,.62)
    pebble((R(-1.2,1.2),R(-.62,.65),-.04),(r,r*.86,r*R(.4,1.18)),pick(sand),i)
for i in range(11):
    leaf(Vector((.54,-.32,-.04)),i*2.4,R(.28,.67),R(.3,.96),.095,.09,pick(greens),3)
export('DaCat','GocDa')

box('GocDua',(0,0,-.14),(.1,.1,.1),sand[0],0)
def trunk(t):return Vector((1.3*t*t,.46*t,5.6*t-.24))
for i in range(17):
    t=i/17
    a,b=trunk(t),trunk(t+1/17)
    r=.245-.11*t
    ob=lathe('Dot',a,[(-.03,r),(.01,r*1.14),(.09,r),( (b-a).length,r*.98)],pick(['915635','A46844','BD8652']),12)
    ob.rotation_euler=(b-a).to_track_quat('Z','Y').to_euler()
for i in range(16):
    a=i*2.4
    leaf(trunk(1),a,R(2.2,3.5) if i<10 else R(1.3,2.4),-1.4+i*.17,R(.45,.78),.42,pick(greens[:5]),11)
for i in range(6):
    pebble(trunk(1)+axis(i)*.28-Z*.17,(.2,.18,.25),pick(['91913A','BA8E3D']))
export('DuaBien','GocDua')

# Low field shelter, scalloped sailcloth, colour edging, guy lines, wooden supply case.
wood='955334'
cord='DBBA7F'
box('Neo',(0,0,-.1),(.08,.08,.08),wood,0)
for i in [-1,1]:
    for j in [-1,1]:
        pole((i*2,j*1.22,-.45),(i*2,j*1.22,2.6),.07,wood)
        pole((i*2,j*1.22,2.42),(i*2.85,j*1.7,.1),.018,cord)
        pole((i*2.85,j*1.7,-.36),(i*2.85,j*1.7,.28),.048,wood)
    pole((i*2,0,-.34),(i*2,0,3.41),.082,wood)
    pole((i*2,-1.22,2.45),(i*2,1.22,2.45),.065,wood)
    for j in range(10):
        x=j*.44-2.2
        for k in range(4):
            def roof(x,t):
                return (x,i*t*1.47,3.32-.96*t-.12*sin(pi*t)-.12*(1-(x/2.2)**2))
            a,b=k/4,(k+1)/4
            patch('Bat',[roof(x,a),roof(x+.44,a),roof(x+.44,b),roof(x,b)],
                [(0,1,2,3),(3,2,1,0)],'26645D' if j in (0,9) else ['E6B967','F1D59B'][j%2])
        p=Vector(roof(x,1))
        q=Vector(roof(x+.44,1))
        patch('Vien',[p,q,q-Z*.115,(p+q)*.5-Z*.19,p-Z*.115],[(0,1,2,3,4),(4,3,2,1,0)],'26645D')
pole((-2.28,0,3.3),(2.28,0,3.3),.07,wood)
for x,y,z in [(-1.13,0,.31),(.04,0,.31),(-.86,0,1.04)]:
    box('Hom',(x,y,z),(1.08,1,.68),'AA663A',.035)
    for k in [-.39,.39]:
        box('Nep',(x+k,y,z),(.1,1.05,.714),'58382A',.014)
    box('Khoa',(x,y-.51,z+.1),(.22,.05,.16),'E5B350',.016)
lathe('Thung',(1.07,-.2,-.16),[(0,.4),(.58,.49),(1.18,.4)],'A75933',14)
for z,r in [(.16,.465),(.77,.464)]:
    lathe('Dai',(1.07,-.2,z),[(0,r),(.08,r)],'42494B',14)
export('MaiBat','Neo')

box('GocCat',(0,0,-.07),(.1,.1,.1),sand[0],0)
for i in range(38):
    r=R(.025,.108)
    pebble((R(-1.55,1.55),R(-.8,.8),-.009),(r*1.35,r,r*.5),pick(sand),i)
export('Soi','GocCat')
for i,name in enumerate(['BuiHoa','DaCat','DuaBien','MaiBat','Soi']):
    bpy.data.objects[name].location.x=i*6
bpy.ops.wm.save_as_mainfile(filepath=str(vk['src']/'CanhDao.blend'),compress=True)
