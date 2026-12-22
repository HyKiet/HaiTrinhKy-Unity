import bpy, math, random, numpy as np
from mathutils import Vector as V
from math import pi,cos,sin
from pathlib import Path
D=Path('C:/Users/Admin/Documents/KLTN/HaiTrinhKy/ArtSource')
rng=random.Random(1836)
def enum(prop,key):return next(i.identifier for i in prop.enum_items if i.identifier==key)
def coll(n,scene):
 c=bpy.data.collections.new(n);scene.collection.children.link(c);return c
island=bpy.data.scenes['HTK 1B | Đảo Hoàng Sa']
studio=bpy.data.scenes['1B • Miếu đá | 1835']
bpy.context.window.scene=studio
c=temple=bpy.data.collections['HS35 • Miếu một gian']
pal='32313d 504845 6b6461 90887a b6ac94 e5d6b0 502622 863529 b04830 c75f39 de8449 f7b654 144350 236471 458c89 88c6ad eec072 fff0c9 512b24 753421 98432b b95a34 d16d3e eaa25a 7c3928 a86037 c07f47 e3a650 f3cb78 ffe3a1 18202c 3b302a 5e3424 946238 ca9249 e8bc64'.split()
N=128
a=np.ones((N*6,N*6,4),dtype='f')
gen=np.random.default_rng(35)
y,x=np.mgrid[0:N,0:N]/N
for j,h in enumerate(pal):
 value=.89+.1*y+.03*sin(j)+.042*np.sin(7*x+3*y)+gen.normal(0,.008,x.shape)
 for k in range(133):
  u=x-gen.random();v=y-gen.random()
  if j in [2,3,4,5,14,15,27,28,29]:
   u,v=v+.32*u,u
  u+=.022*np.sin(7*v+k)
  stroke=np.clip(1-(u/gen.uniform(.008,.11))**2-(v/gen.uniform(.03,.38))**2,0,1)
  value+=gen.uniform(-.081,.081)*np.minimum(stroke*2,1)
 if 19<=j<=23:
  value+=.055*np.cos(6.28*x)
  v=(y-.05)/.9*10%1;value+=.12*(v>.89)-.33*(v<.085)-.105*(v<.17)
 if j in (27,28,29):value-=.14*(1-y)**5
 a[N*(j//6):N*(j//6+1),N*(j%6):N*(j%6+1),:3]=np.clip(value[:,:,None]*np.array(list(bytes.fromhex(h)))/255,0,1)
img=bpy.data.images.new('HS35 • Vôi, ngói, đá',768,768)
img.pixels.foreach_set(a.ravel());img.filepath_raw=str(D/'HS35_MauCo.png');img.save();img.pack()
mat=bpy.data.materials.new('HS35 • Nét cọ');mat.use_nodes=True
ns=mat.node_tree.nodes;bs=next(n for n in ns if n.type=='BSDF_PRINCIPLED')
tex=ns.new('ShaderNodeTexImage');tex.image=img;tex.location=(-400,260)
mat.node_tree.links.new(tex.outputs[0],bs.inputs['Base Color']);bs.inputs['Roughness'].default_value=.91
verts=[];faces=[];uv=[]
def face(points,col):
 n=len(points);faces.append(tuple(range(len(verts),len(verts)+n)));verts.extend(points)
 q=[(0,0),(1,0),(1,1),(0,1)] if n==4 else [(.5+.5*cos(i*2*pi/n),.5+.5*sin(i*2*pi/n)) for i in range(n)]
 uv.extend([((col%6+.05+.90*u)/6,(col//6+.05+.90*v)/6) for u,v in q])
def finish(name):
 m=bpy.data.meshes.new(name);m.from_pydata(verts,[],faces);m.materials.append(mat)
 layer=m.uv_layers.new();layer.data.foreach_set('uv',np.array(uv,dtype='f').ravel());m.update()
 import bmesh
 b=bmesh.new();b.from_mesh(m);bmesh.ops.remove_doubles(b,verts=list(b.verts),dist=.00001);b.to_mesh(m);b.free();m.update()
 o=c.objects.get(name)
 if o:o.data=m
 else:o=bpy.data.objects.new(name,m);c.objects.link(o)
 verts.clear();faces.clear();uv.clear()
def rod(p,q,r,col,n=6,top=None):
 p,q=V(p),V(q);v=(q-p).normalized();u=v.orthogonal().normalized();w=v.cross(u)
 ring=[u*cos(i*2*pi/n)+w*sin(i*2*pi/n) for i in range(n)]
 b=[p+r*t for t in ring];t=[q+(top if top!=None else r)*i for i in ring]
 for i in range(n):face([b[i-1],b[i],t[i],t[i-1]],col)
 face(b[::-1],col);face(t,col)
def box(x,y,z,l,d,h,k):
 b=[(x+i*l/2,y+j*d/2,z-h/2) for i,j in [(-1,-1),(1,-1),(1,1),(-1,1)]]
 t=[(i,j,z+h/2) for i,j,_ in b]
 for i in range(4):face([b[i-1],b[i],t[i],t[i-1]],k)
 face(b[::-1],k);face(t,k)

def profile(pts,y,d,k):
 if sum(x*v-u*z for (x,z),(u,v) in zip(pts,pts[1:]+pts[:1]))<0:pts=pts[::-1]
 front=[(x,y-d/2,z) for x,z in pts];back=[(x,y+d/2,z) for x,z in pts]
 face(front,k);face(back[::-1],k)
 for i in range(len(pts)):face([front[i-1],back[i-1],back[i],front[i]],k)
def line(pts,y,r,k,d=None):
 offsets=[]
 for (x,z),(u,v) in zip(pts,pts[1:]):
  dx,dz=u-x,v-z;l=math.hypot(dx,dz)
  offsets.append(V((dz/l,-dx/l)))
 left=[];right=[]
 for i,p in enumerate(pts):
  a=offsets[max(i-1,0)];b=offsets[min(i,len(offsets)-1)]
  offset=(a+b)*r/max(.72,1+a.dot(b))
  left.append(tuple(V(p)+offset));right.append(tuple(V(p)-offset))
 profile(left+right[::-1],y,d or r*1.6,k)
def disk(x,y,z,r,k,depth=.045,n=24):rod((x,y-depth/2,z),(x,y+depth/2,z),r,k,n)
def post(x,y,a,b,r,k,n=10,t=None):rod((x,y,a),(x,y,b),r,k,n,t)
def mirror(p,s):return [(x*s,z) for x,z in p]
def lotus(x,y,z,r):
 for h,t,u,k in [(0,.16,.47,13),(.16,.33,.75,14),(.33,.54,.88,15),(.54,.88,.70,16),(.88,1.5,.09,17)]:
  post(x,y,z+h*r,z+t*r,u*r,k,8,([.75,.88,.7,.09,0][[0,.16,.33,.54,.88].index(h)])*r)
 for i in range(8):
  d=V((cos(i*pi/4),sin(i*pi/4),0));e=V((-d.y,d.x,0));a=V((x,y,z));w=V((0,0,1))
  p=[a+r*(d*.48+w*.17),a+r*(d*.73+e*.31+w*.55),a+r*(d*.85+w*1.06),a+r*(d*.73-e*.31+w*.55)]
  for j in range(4):face([p[j-1],p[j],a+r*(d*.96+w*.65)],28 if j<2 else 17)
# Three courses of stone, limewashed single bay, deep porch towards -Y
box(0,0,.16,5.8,6.06,.58,2)
for i in range(3):
 for s in [-1,1]:
  for j in range(7):
   box((j-3)*.82,s*3.04,.075+i*.162,.805,.103,.156,rng.choice([2,3,3,4]))
   box(s*2.89,(j-3)*.858,.075+i*.162,.098,.85,.156,rng.choice([2,3,3,4]))
box(0,0,.51,5.99,6.26,.11,4);box(0,0,.58,5.79,6.06,.05,3)
for i in range(3):
 box(0,-3.2-.31*i,.265-.1*i,2.44,.36,.51-.2*i,3)
 box(0,-3.2-.31*i,.535-.2*i,2.48,.38,.095,4)
for s in [-1,1]:
 for j in range(3):box(1.32*s,-3.21-.31*j,.34-.07*j,.218,.334,.88-.15*j,3)
 rod((1.32*s,-3.05,.83),(1.32*s,-4.02,.42),.124,4,8)
 rod((1.32*s-.125,-3.91,.49),(1.32*s+.125,-3.91,.49),.151,4,10)
for j in range(3):
 for i in range(8):box((i-3.5)*.62,-2.66+.6*j,.614,.611,.593,.026,rng.choice([25,26,25]))
finish('M01_DaTamCap')
box(0,2.32,1.86,4.43,.37,2.54,28)
for s in [-1,1]:
 x=s*2.04
 box(x,.64,1.91,.39,3.62,2.61,28)
 box(x,-1.84,.88,.4,1.4,.56,27)
 for y in [-2.46,-1.15,2.29]:
  box(x,y,1.89,.45,.46,2.56,29)
  for z,r,h,k in [(.77,.55,.29,3),(.97,.5,.112,4),(2.91,.51,.1,27),(3.05,.55,.16,5)]:box(x,y,z,r,r,h,k)
  if y<0:
   box(x,y-.237,1.95,.258,.035,1.63,27);box(x,y-.26,1.95,.193,.018,1.53,29)
   for z in (1.43,1.95,2.47):profile([(x-.08,z),(x,z+.12),(x+.08,z),(x,z-.12)],y-.28,.024,14)
 for z,w,h,k in [(.78,.49,.31,3),(.99,.473,.095,4),(2.92,.46,.078,27),(3.075,.53,.16,5)]:box(x,.65,z,w,3.77,h,k)
 box(x,-1.8,1.17,.49,1.32,.097,4)
 # moon grille on gable wall
 def roundel(dx,r,k):rod((s*dx,.45,1.98),(s*(dx+.045),.45,1.98),r,k,24)
 roundel(2.238,.573,27);roundel(2.28,.508,17);roundel(2.311,.431,12)
 for j in range(-2,3):
  h=2*math.sqrt(.43**2-(.15*j)**2)
  box(s*2.365,.45+.15*j,1.98,.044,.04,h,14)
 for j in [-1,1]:box(s*2.375,.45,1.98+j*.185,.035,.81,.045,15)
 # masonry gable
 for yy in (-1,1):
  for j in range(3):
   t=j*.918;u=t+.918
   p=[(2.219*s,yy*t,3.121),(2.219*s,yy*u,3.121),(2.219*s,yy*u,4.6-.552*u+.022*u*u),(2.219*s,yy*t,4.6-.552*t+.022*t*t)]
   face(p if s*yy>0 else p[::-1],28)
 
finish('M02_TuongVoi')
# timber screen, timber ties, two round posts
box(0,-1.115,1.87,3.79,.22,2.5,31)
for i in range(4):
 x=(i-1.5)*.838
 box(x,-1.25,1.74,.821,.084,2.18,7)
 box(x,-1.307,1.201,.72,.042,.827,6)
 box(x,-1.337,1.201,.614,.03,.717,7)
 box(x,-1.303,2.15,.69,.037,.836,30)
 for j in range(-3,4):box(x+.096*j,-1.338,2.15,.026,.04,.822,25)
 for z in [1.74,1.93,2.38,2.56]:box(x,-1.36,z,.721,.03,.032,26)
 for z in [.745,1.684,2.636]:box(x,-1.322,z,.794,.062,.048,25)
for s in [-1,1]:
 x=1.5*s
 for a,b,r,k in [(.62,.79,.235,3),(.79,.874,.196,4),(.874,3,.125,7),(.88,.943,.147,33),(2.72,2.794,.143,34),(2.92,3.117,.17,6)]:
  post(x,-2.39,a,b,r,k,12)
 for z in [1.1,2.68]:post(x,-2.39,z,z+.023,.129,16)
 box(x,-.03,3.04,.169,5.58,.215,6)
 for sign in [-1,1]:
  profile([(x,2.98),(x+sign*.54,2.98),(x+sign*.31,2.925),(x+sign*.18,2.78),(x,2.74)],-2.39,.17,8)
for z,d,h,k in [(3.1,.23,.185,6),(3.006,.26,.037,16),(2.955,.177,.067,8)]:box(0,-2.39,z,4.16,d,h,k)
box(0,-2.53,2.946,1.27,.096,.39,34);box(0,-2.589,2.946,1.17,.036,.309,12)
# carved lotus instead of unverified inscriptions
for j in range(-2,3):
 x=.154*j
 profile([(0,2.84),(x-.071,2.914),(x,3.047-.027*abs(j)),(x+.068,2.914)],-2.621,.016,16)
finish('M03_CuaBucBan')
# squat incense bowl, pointed ears
box(0,-2.42,.746,.84,.6,.241,3);box(0,-2.42,.905,.95,.686,.086,4)
for z,h,r,t,k in [(.95,.1,.24,.17,12),(1.05,.18,.18,.321,13),(1.23,.107,.321,.258,13),(1.337,.052,.288,.29,34),(1.39,.009,.239,.23,31)]:
 post(0,-2.42,z,z+h,r,k,12,t)
for s in [-1,1]:
 line(mirror([(.29,1.18),(.407,1.31),(.41,1.47),(.33,1.424)],s),-2.42,.033,13,.071)
for i in range(-1,2):rod((i*.035,-2.42,1.38),(i*.076,-2.42,1.69+.055*(i==0)),.008,8,5)
finish('M04_LuHuong')
# Interlocking tiles, raised end caps and ridge bands
for s in (-1,1):
 def roof(x,t,d):return (x,s*t,4.59-.552*t+.022*t*t+d)
 for j in range(3):
  u,v=j*.97,(j+1)*.97
  p=[roof(-2.48,u,0),roof(2.48,u,0),roof(2.48,v,0),roof(-2.48,v,0)]
  face(p if s>0 else p[::-1],19)
 box(0,s*2.88,3.124,4.94,.152,.131,6)
 box(0,s*2.934,3.056,4.93,.08,.048,26)
 for i in range(25):
  x=(i-12)*.196
  col=rng.choice([20,21,21,22])
  for j in range(5):
   a,b=j*pi/5,(j+1)*pi/5
   def pt(t,ang):return roof(x-.086*cos(ang),t,.016+.077*sin(ang))
   # slight convexity at midpoint keeps rows above the dark sheathing
   p=[pt(0,a),pt(0,b),pt(2.962,b),pt(2.962,a)]
   face(p if s>0 else p[::-1],col)
  disk(x,s*2.96,3.171,.085,col,.074,10)
  if i%2==0:disk(x,s*3.004,3.171,.042,23,.022,8)
 for k in (-1,1):
  x=k*2.453
  for j in range(4):
   a,b=.742*j,.742*(j+1)
   for z,w,h,col in [(.08,.123,.124,5),(.194,.071,.062,14)]:
    def P(t,d):return roof(x+d,t,z+.21*(t/3)**6)
    rod(P(a,0),P(b,0),w,col,4)
  for d in [-.024,.024]:
   rod((x+d,s*2.87,3.46),(x+d,s*3.15,3.71),.065,14,6,.009)
finish('M05_NgoiAmDuong')
# lime ridge, sea green glazed foliage, sun
for z,w,h,k in [(4.645,5.07,.194,5),(4.81,4.93,.194,13),(4.935,5.06,.074,17)]:box(0,0,z,w,.277,h,k)
for s in (-1,1):
 profile(mirror([(1.65,4.91),(2.2,4.925),(2.43,4.76),(2.65,4.8),(2.74,4.97),(2.69,5.22),(2.82,5.45),(2.48,5.33),(2.31,5.114),(2,5.04)],s),0,.258,5)
 for side in (-1,1):
  y=.155*side
  profile(mirror([(1.7,4.96),(2.27,4.98),(2.48,4.89),(2.632,4.986),(2.62,5.22),(2.74,5.39),(2.46,5.242),(2.29,5.061)],s),y,.056,13)
  profile(mirror([(.29,4.97),(.472,5.218),(.69,5.308),(.93,5.199),(1.31,5.127),(1.58,5.228),(1.41,5.032),(.97,4.96)],s),side*.036,.108,14)
  line(mirror([(.38,5.016),(.619,5.156),(.737,5.177),(1.002,5.077),(1.34,5.07)],s),side*.109,.023,17)
  for j in range(4):
   x=.7+.367*j
   profile(mirror([(x-.112,4.81),(x,4.876),(x+.112,4.81),(x,4.746)],s),side*.148,.029,16)
disk(0,0,5.175,.344,5,.21)
for s in [-1,1]:
 disk(0,s*.119,5.175,.283,34,.04);disk(0,s*.148,5.175,.237,9,.039)
finish('M06_BoNocGiaoLa')
# independent scroll-shaped wind screen. One shallow relief per face
screen=bpy.data.scenes['1B • Bình phong | 1835']
bpy.context.window.scene=screen
c=wall=bpy.data.collections['HS35 • Bình phong cuốn thư']
for z,w,d,h,k in [(.043,3.78,.976,.234,2),(.21,3.59,.768,.141,3),(.338,3.72,.83,.12,4),(.468,3.32,.49,.167,27),(.54,3.353,.59,.073,5)]:box(0,0,z,w,d,h,k)
for s in [-1,1]:
 x=s*1.602
 for z,w,h,k in [(1.17,.341,1.6,29),(.58,.41,.086,27),(1.85,.377,.061,27),(1.964,.439,.158,5),(2.094,.336,.117,13)]:box(x,0,z,w,w,h,k)
 for f in [-1,1]:
  box(x,.182*f,1.227,.224,.032,1.096,14)
  box(x,.206*f,1.227,.166,.019,1.03,12)
  for j in [-1,0,1]:
   z=1.22+j*.255
   profile([(x-.074,z),(x,z+.106),(x+.074,z),(x,z-.106)],f*.228,.021,16)
 lotus(x,0,2.147,.206)
finish('B01_DeVaTruSen')
edge=[(-1.446,1.698),(-1.278,1.663),(-1.118,1.692),(-.899,1.821),(-.805,2.046),(-.624,2.153),(-.333,2.177),(0,2.27)]
edge=edge+[(-x,z) for x,z in edge[-2::-1]]
profile([(-1.45,.537),(1.45,.537)]+edge[::-1],0,.262,28)
for i,((x,z),(u,v)) in enumerate(zip(edge,edge[1:])):
 for offset,r,k in [(0,.077,5),(.08,.044,13)]:
  rod((x,0,z+offset),(u,0,v+offset),r,k,8)
for f in [-1,1]:
 for lift,col,d in [(.087,13,.147),(.144,17,.162),(.181,14,.18)]:
  profile([(-1.325,.54+lift),(1.325,.54+lift)]+[(x*.909,z-lift) for x,z in edge[::-1]],d*f,.039,col)
finish('B02_CuonThu')
for f in [-1,1]:
 # sun disc / moon disc, cloud scrolls
 for dep,r,k in [(.212,.392,12),(.232,.348,17),(.249,.304,16 if f<0 else 15),(.268,.269,9 if f<0 else 17)]:
  disk(0,dep*f,1.53,r,k,.035,32)
 for s in [-1,1]:
  for i in range(3):
   x=.558+.137*i;z=1.384+.202*i
   profile(mirror([(x-.084,z),(x,z+.026),(x+.197,z),(x,z-.035)],s),.238*f,.027,17)
  # breaker and foam
  pts=[(.0,.756),(1.28,.756),(1.28,1.194),(1.114,1.136),(.99,1.184),(.879,1.313),(.76,1.356),(.651,1.315),(.596,1.21),(.691,1.238),(.736,1.166),(.599,1.056),(.38,1.034)]
  profile(mirror(pts,s),.231*f,.048,13)
  line(mirror(pts[2:]+[(.18,.951)],s),f*.271,.023,17)
  line(mirror([(1.248,.932),(1.046,.987),(.891,1.088),(.798,1.083),(.661,.963),(.444,.906)],s),f*.28,.019,15)
  for x,z,r in [(.534,1.286,.031),(.48,1.175,.025),(1.083,1.324,.031)]:disk(s*x,.269*f,z,r,17,.028,8)
 # crest at center
 profile([(-.45,.751),(-.261,.92),(-.187,1.045),(-.075,1.137),(.065,1.16),(.23,1.11),(.308,.993),(.145,1.04),(.097,.946),(.236,.861),(.44,.751)],.288*f,.04,12)
 line([(-.438,.765),(-.251,.94),(-.18,1.047),(-.075,1.137),(.065,1.16),(.23,1.11),(.308,.993)],.321*f,.019,17)
finish('B03_NhatNguyetSongNuoc')
for sc,key in [(temple,'MieuHoangSa'),(wall,'BinhPhong')]:
 bpy.context.window.scene=studio if sc==temple else screen
 for o in bpy.context.scene.objects:o.select_set(o.name in sc.objects)
 bpy.ops.export_scene.gltf(filepath=str(D/(key+'_1835.glb')),use_selection=True,use_active_scene=True)
 for o in bpy.context.scene.objects:o.select_set(False)
 print(key,sum(len(o.data.loop_triangles) for o in sc.objects))
bpy.context.window.scene=island
print(bpy.ops.wm.save_as_mainfile(filepath=str(D/'HoangSa_1B_Mieu_v04.blend'),compress=True))

