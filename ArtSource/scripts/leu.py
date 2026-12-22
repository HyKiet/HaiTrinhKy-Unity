import bpy, math, random, numpy as np
from mathutils import Vector as V
from math import pi,cos,sin
from pathlib import Path
D=Path('C:/Users/Admin/Documents/KLTN/HaiTrinhKy/ArtSource')
rng=random.Random(1836)
def enum(prop,key):return next(i.identifier for i in prop.enum_items if i.identifier==key)
def coll(n,scene):
 c=bpy.data.collections.new(n);scene.collection.children.link(c);return c
studio=bpy.data.scenes.new('HTK 1B | Trại nhận chỉ dụ')
bpy.context.window.scene=studio
c=coll('LeuLa | 01 • Trại nhận chỉ dụ',studio)
# Palette cells run vertically. Soft directional strokes follow local UV grain.
pal='593424 78402a a45c32 ce8843 e8b764 f6d68b 87532d a97239 bc8748 cd9b51 deb660 eecb76 203553 345679 588290 993f2b c75639 fff1c6 27232b 533533 834236 a9613e d68d51 607772 392b28'.split()
a=np.ones((640,640,4),dtype='f')
gen=np.random.default_rng(1836)
for j,h in enumerate(pal):
 y,x=np.mgrid[0:128,0:128]/128
 value=.91+.07*y+.045*np.sin(18*x+3*y)+gen.normal(0,.012,x.shape)
 for k in range(105):
  dx=x-gen.random()+.014*np.sin(6*y+k);dy=y-gen.random()
  value+=gen.uniform(-.12,.14)*np.clip(1-(dx/gen.uniform(.004,.04))**2-(dy/gen.uniform(.05,.53))**2,0,1)
 a[128*(j//5):128*(j//5+1),128*(j%5):128*(j%5+1),:3]=np.clip(value[:,:,None]*np.array(list(bytes.fromhex(h)))/255,0,1)
img=bpy.data.images.new('HTK_NetCo',640,640)
img.pixels.foreach_set(a.ravel());img.filepath_raw=str(D/'NetCo.png');img.save();img.pack()
mat=bpy.data.materials.new('HTK | Tre, lá và vải');mat.use_nodes=True
ns=mat.node_tree.nodes;bs=next(n for n in ns if n.type=='BSDF_PRINCIPLED')
tex=ns.new('ShaderNodeTexImage');tex.image=img;tex.location=(-400,260)
mat.node_tree.links.new(tex.outputs[0],bs.inputs['Base Color']);bs.inputs['Roughness'].default_value=.91
verts=[];faces=[];uv=[]
def face(points,col):
 n=len(points);faces.append(tuple(range(len(verts),len(verts)+n)));verts.extend(points)
 q=[(0,0),(1,0),(1,1),(0,1)] if n==4 else [(.5+.5*cos(i*2*pi/n),.5+.5*sin(i*2*pi/n)) for i in range(n)]
 uv.extend([((col%5+.07+.86*u)/5,(col//5+.07+.86*v)/5) for u,v in q])
def finish(name):
 m=bpy.data.meshes.new(name);m.from_pydata(verts,[],faces);m.materials.append(mat)
 layer=m.uv_layers.new();layer.data.foreach_set('uv',np.array(uv,dtype='f').ravel());m.update()
 o=bpy.data.objects.new(name,m);c.objects.link(o)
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
def hoop(x,y,z,r,a,k,n=12):
 for i in range(n):
  def pt(j):return (x+r*cos(2*pi*j/n),y+r*sin(2*pi*j/n),z)
  rod(pt(i),pt(i+1),a,k,4)
for s in [-1,1]:
 x=s*1.4
 for y in [-1.6,1.6]:
  rod((x,y,-.1),(x,y,1.98),.077,8,8,.067)
  for z in [.16,.53,.93,1.31,1.68]:rod((x,y,z),(x,y,z+.026),.081,6)
  for z in [1.72,1.77,1.82]:rod((x,y,z),(x,y,z+.045),.095,2)
  rod((x,y,1.29),(x*.69,y,1.86),.04,7)
  rod((x,y,1.44),(x,y*.73,1.86),.037,7)
 rod((x,-1.94,1.86),(x,1.97,1.86),.07,6)
 rod((-1.75,s*1.6,1.86),(1.75,s*1.6,1.86),.069,7)
 rod((0,s*1.6,1.86),(0,s*1.6,2.89),.057,7)
 for y in [-1.91,-.75,.75,1.91]:rod((0,y,2.9),(s*1.83,y,1.69),.045,6)
rod((0,-2.16,2.91),(0,2.16,2.91),.075,7)
finish('01_KhungTre')
for s in [-1,1]:
 def slope(x,y,z=0):return (s*x,y,2.985-.66*x+.033*x*x+z)
 def panel(p,k):
  if s<0:p=p[::-1]
  face(p,k)
 panel([slope(.0,-2),slope(1.84,-2),slope(1.84,2),slope(.0,2)],6)
 for row in range(5):
  x0=.36*row;x1=x0+.46
  for i in range(24):
   y=-2.02+i*.169;z=.105-.014*row+rng.uniform(-.011,.011);e=x1+rng.uniform(-.05,.04)
   p=[slope(x0,y,z),slope(e-.024,y-.012,z-.019),slope(e,y+.08,z-.022),slope(e-.047,y+.174,z-.014),slope(x0,y+.174,z)]
   k=rng.choice([8,9,9,10,10,11])
   panel([p[0],p[1],p[2],p[4]],k);panel([p[4],p[2],p[3]],k)
   if i%3==0:panel([slope(x0,y+.035,z+.009),slope(e-.06,y+.061,z-.002),slope(x0,y+.065,z+.009)],11)
 for y in [-2.04,2.04]:rod((0,y,3.062),(s*1.91,y,1.86),.04,3)
 for y in [-1.53,0,1.53]:rod(slope(.05,y,.129),slope(1.86,y,.038),.028,6)
rod((0,-2.13,3.082),(0,2.13,3.082),.098,7,8)
for y in [-1.93,-1.5,0,1.5,1.93]:rod((0,y,3.082),(0,y+.06,3.082),.108,4)
finish('02_MaiLaDua')
# Rear split bamboo wall, slatted side and rolled front blind
for i in range(22):
 x=-1.32+i*.126
 box(x,1.61,.98,.123,.034,1.68, rng.choice([6,7,8]))
for z in [.25,.88,1.65]:box(0,1.57,z,2.8,.065,.056,3)
for i in range(14):box(-1.41,1.48-i*.144,.83,.05,.139,1.42,rng.choice([7,8,9]))
for z in [.2,1.36]:box(-1.44,.5,z,.06,2.16,.06,6)
for z in [1.71,1.66,1.61,1.56]:box(-.88,-1.67,z,.96,.045,.049,9)
rod((-1.41,-1.69,1.48),(-.35,-1.69,1.48),.083,8,10)
for x in [-1.25,-.52]:
 box(x,-1.7,1.67,.032,.04,.38,2);rod((x,-1.69,1.48),(x+.044,-1.69,1.48),.094,2)
# Indigo cloth folded over rail and ochre woven border
for i in range(10):
 x=.35+i*.094
 def drape(j,t):return (.35+j*.094,1.42+.04*sin(j*1.9)-.09*(1-t)**3,.48+1.27*t+.045*sin(j*.7)*(1-t))
 for t,f,k in [(0,.04,12),(.04,.065,4),(.065,.105,13),(.105,.12,4),(.12,1,13 if i%3 else 12)]:
  face([drape(i,t),drape(i+1,t),drape(i+1,f),drape(i,f)],k)
rod((.24,1.43,1.75),(1.37,1.43,1.75),.04,3)
finish('03_PhenVaManh')
# Low trestle desk and bamboo scroll
for x in [-.69,.69]:
 for y in [-.28,.35]:box(x,y,.4,.09,.093,.76,1)
 box(x,.04,.22,.06,.76,.075,2)
for y in [-.29,.36]:box(0,y,.66,1.53,.07,.121,1)
for i in range(5):box(0,-.345+.187*i,.78,1.82,.182,.075,2 if i%2 else 6)
box(-.16,.0,.824,.87,.49,.011,17)
for x in [-.6,.28]:
 rod((x,-.32,.864),(x,.32,.864),.021,1)
 rod((x,-.256,.864),(x,.256,.864),.048,17,10)
 for y in [-.269,.255]:rod((x,y,.864),(x,y+.014,.864),.042,4)
box(.141,-.163,.832,.072,.072,.004,15)
box(.56,.056,.847,.245,.16,.055,18)
rod((.4,-.25,.848),(.716,-.115,.848),.015,4)
rod((.4,-.25,.848),(.335,-.274,.848),.019,18,6,.003)
# Field chest
box(-.8,.99,.283,.81,.48,.50,1)
box(-.8,.99,.56,.86,.53,.105,2)
for x in [-1.09,-.51]:box(x,.99,.33,.057,.541,.594,24)
box(-.8,.714,.484,.087,.03,.112,3)
finish('04_BanChiDu')
def pot(x,y,s):
 levels=[(0,.18),(.08,.22),(.42,.303),(.55,.275),(.61,.159),(.66,.153),(.684,.18),(.707,.182),(.716,.13),(.57,.12)]
 def ring(z,r):return [(x+s*r*cos(i*pi/6),y+s*r*sin(i*pi/6),z*s) for i in range(12)]
 for j,(a,b) in enumerate(zip(levels,levels[1:])):
  u,v=ring(*a),ring(*b)
  for i in range(12):face([u[i-1],u[i],v[i],v[i-1]],[19,20,21,20,19,21,19,20,18][j])
 face(v,18)
pot(1.02,.89,1.13);pot(.58,1.14,.68)
# Tapered woven basket with a rolled chàm cloth
x,y=-1.02,-.97
rod((x,y,.015),(x,y,.43),.233,8,12,.338)
rod((x,y,.431),(x,y,.436),.32,0,12)
for z in [.052,.09,.34,.39,.432]:rod((x,y,z),(x,y,z+.022),.25+z*.24,6 if z<.4 else 4,12)
for i in range(12):
 u,v=cos(i*pi/6),sin(i*pi/6)
 rod((x+.242*u,y+.242*v,.03),(x+.35*u,y+.35*v,.44),.012,10,4)
rod((-1.26,-.955,.454),(-.81,-1.06,.46),.095,13,8)
for x in [-1.16,-.94]:rod((x,-.955-(x+1.26)*.23,.46),(x+.03,-.955-(x+1.26)*.23,.46),.101,4,8)
finish('05_GioMayVaChum')
# Bamboo lamp 
x,y=.96,-1.61
rod((x,y,1.89),(x,y,1.53),.012,0)
for z,r,t,k in [(1.16,.097,.039,1),(1.199,.094,.219,5),(1.42,.114,.045,2),(1.465,.077,.055,6)]:
 rod((x,y,z),(x,y,z+t),r,k,8)
for i in range(4):
 u,v=.092*cos(i*pi/2),.092*sin(i*pi/2)
 rod((x+u,y+v,1.196),(x+u,y+v,1.426),.01,1,4)
finish('06_DenTre')
print(sum(len(o.data.loop_triangles) for o in c.objects),len(c.objects))

