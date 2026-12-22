import bpy, numpy as np, random, math, os
from math import pi,sin,cos
from mathutils import Vector as V
D='C:/Users/Admin/Documents/KLTN/HaiTrinhKy/ArtSource/'
s=bpy.data.scenes['HTK 1B | Đảo Hoàng Sa']
bpy.context.window.scene=s
t=s.objects['DiaHinh']
H=np.array([v.co.z for v in t.data.vertices],dtype='f').reshape(111,141)
def height(x,y):return t.ray_cast((x,y,20),(0,0,-1))[1].z
C=bpy.data.collections['HS36 • Gió trên cồn trắng']
def obj(name,data):
 o=bpy.data.objects.new(name,data);C.objects.link(o);return o
def mesh(name,v,f):
 m=bpy.data.meshes.new(name);m.from_pydata(v,[],f);m.update();return obj(name,m)
def uv(o,a):
 m=o.data;u=m.uv_layers.new(name='HS36 UV');u.active_render=True
 u.data.foreach_set('uv',np.asarray(a,dtype='f')[[l.vertex_index for l in m.loops]].ravel())
def rgb(k):return np.array(byteshex(k),dtype='f')/255
def byteshex(k):return list(bytes.fromhex(k))
def mat(name,k,lit=True):
 m=bpy.data.materials.new('HS36 / '+name);m.use_nodes=True;m.diffuse_color=(*rgb(k)**2.2,1)
 ns=m.node_tree.nodes;bs=next(n for n in ns if n.type=='BSDF_PRINCIPLED')
 bs.inputs['Base Color'].default_value=m.diffuse_color;bs.inputs['Roughness'].default_value=.89
 if not lit:
  out=next(n for n in ns if n.type=='OUTPUT_MATERIAL')
  bs=ns.new('ShaderNodeEmission');bs.inputs[0].default_value=m.diffuse_color;bs.inputs[1].default_value=lit if type(lit)==float else 1
  m.node_tree.links.new(bs.outputs[0],out.inputs[0])
 return m,bs
def paint(o,name,A,k,lit=True,strength=1):
 h,w=A.shape[:2];im=bpy.data.images.new(name,w,h,alpha=False)
 rgba=np.ones((h,w,4),'f');rgba[:,:,:3]=A.clip(0,1)
 im.pixels.foreach_set(rgba.ravel());im.update();im.filepath_raw=D+name+'.png';im.save();im.pack()
 m,b=mat(name,k,lit);n=m.node_tree.nodes.new('ShaderNodeTexImage');n.image=im;n.location=(-440,190)
 m.node_tree.links.new(n.outputs[0],b.inputs[0])
 if not lit:b.inputs[1].default_value=strength
 o.data.materials.append(m)
 for f in o.data.polygons:f.material_index=len(o.data.materials)-1
def sat(a):return np.clip(a,0,1)
def mix(a,b,f):return a+(b-a)*sat(f)[...,None]
def interp(z,x,y):
 i=x.astype('i');j=y.astype('i');u=x-i;v=y-j
 return ((z[j,i]*(1-u)+z[j,i+1]*u)*(1-v)+(z[j+1,i]*(1-u)+z[j+1,i+1]*u)*v).astype('f')
def N(x,y,q,r=None,seed=0):
 z=np.random.default_rng(int(101*q)+seed).uniform(-1,1,(258,258)).astype('f')
 return interp(z,x/q%256,y/(r or q)%256)
def road(x,y):
 def seg(a,b,c,d):
  u=sat(((x-a)*(c-a)+(y-b)*(d-b))/((c-a)**2+(d-b)**2))
  return np.hypot(x-a-u*(c-a),y-b-u*(d-b))
 return np.minimum.reduce([seg(6,-35,-6,3),seg(6,-30,16,-10),seg(-6,4,16,-10),seg(16,-10,49,0),seg(-6,1,-6,12)-6,np.hypot(x-16,y+10)-6])
def maptex(a,b,w,h,sea):
 out=np.empty((h,w,3),'f')
 for j in range(0,h,128):
  x,y=np.meshgrid((np.arange(w,dtype='f')+.5)*2*a/w-a,(np.arange(j,j+128,dtype='f')+.5)*2*b/h-b)
  z=interp(H,70+x*.5,55+y*.5)
  p=N(x,y,5)+.53*N(x,y,2.1)+.28*N(x,y,.76)+.16*N(x,y,.29)
  d=N(x,y,1.2,.27)+.5*N(x,y,.42,.11)
  if not sea:
   grass=sat((z-1.06+.24*p+.055*d)*6)*sat((road(x,y)-1.3+.6*p+.16*d)*1.65)
   A=mix(rgb('bc8b66'),rgb('ffe6b4'),(z+.02+.05*p)*2.3)
   A=mix(A,mix(rgb('dfc671'),rgb('82af51'),.54+.47*p+.25*d),grass)
   A+=((.034*p+.027*d+.027*N(x,y,.08)))[...,None]
  else:
   dep=-z;R=np.hypot(x/96,y/64)+.043*p
   reef=sat((p+.27*d+.18*N(x,y,.26)-.03)*3)*sat((R-.64)*7)*sat((1.2-R)*6)
   A=mix(rgb('b1f0db'),rgb('25d6d0'),dep*1.52+.12*p)
   A=mix(A,rgb('0688b5'),(dep-.52)*.68+.13*p)
   A=mix(A,rgb('136e87'),.72*reef)
   A=mix(A,rgb('10599a'),(dep-1.5)*.24)
   A=mix(A,rgb('16467d'),(dep-4)*.24)
   A+=((.045*d+.017*p)*sat(3-dep))[...,None]
   e=dep+.026*p+.018*d
   foam=sat((.11-e)*24)+sat(1-abs(e-.158-.025*p)*58)*sat(.4+d+p)+sat(1-abs(e-.285-.06*p)*43)*sat(.23+d)
   foam+=sat(1-abs(R-1.04+.008*d)*47)*sat(.66+d*1.4+p*.6)+sat(1-abs(R-1.085+.007*d)*92)*sat(.53+d)
   A=mix(A,rgb('ecfff7'),foam+sat((d-1.06)*3)*.53)
   A=mix(A,rgb('14518a'),np.maximum(abs(x)/a,abs(y)/b)*12-10.97)
  out[j:j+128]=A
 return out
rng=random.Random(1836);U=rng.uniform;pick=rng.choice
pal='463742 805343 af7550 21464a 286154 418456 699e48 9dc34d c8db67 91b641 d9d978 f7e6a7 8c7664 c5a784 eed6af fef3d1 984492 e585c4 ffd6df'.split()
mats=[mat('Pigment '+k,k)[0] for k in pal]
def flush(name):
 if not v:return
 o=mesh(name,v,f)
 for m in mats:o.data.materials.append(m)
 o.data.polygons.foreach_set('material_index',np.array(ci,'i'))
 v.clear();f.clear();ci.clear()
v=[];f=[];ci=[]
def face(p,k):
 i=len(v);v.extend(p);f.append(tuple(range(i,len(v))));ci.append(k)
def vec(a,r,z=0):return V((r*cos(a),r*sin(a),z))
def stem(A,B,r,q,n=6):
 Z=(B-A).normalized();X=Z.orthogonal().normalized();Y=Z.cross(X)
 h=[X*cos(i*2*pi/n)+Y*sin(i*2*pi/n) for i in range(n)]
 for i,u in enumerate(h):
  w=h[i-1];face([A+r*w,A+r*u,B+q*u,B+q*w],pick([0,1,1,2]))
def lump(P,r,h,rock=False):
 n=7 if rock else 9;rot=U(0,6);base=12 if rock else pick([3,3,4])
 B=[P+vec(rot+i*2*pi/n,U(.81,1.14)*r,U(-.24,.09)*h) for i in range(n)]
 for j,(z,rad) in enumerate([(-.81,.48),(.56,.77),(.83,.38)]):
  Q=[P+vec(rot+(i+.31)*2*pi/n,U(.8,1.16)*rad*r,(z+U(-.16,.16))*h) for i in range(n)]
  for i in range(n):
   k=base+min(3 if rock else 4,j+pick([0,1,1]))
   b=[B[i-1],B[i],Q[i],Q[i-1]]
   face(b[::-1] if j==0 else b,k)
  if j==0:face(Q[::-1],base)
  else:B=Q
 face(B,base+3)
def leaf(P,a,r,w,h,k):
 A=P+vec(a,.58*r,h*.72+.13*r);B=P+vec(a,r,h);S=vec(a+1.57,w,.035*r)
 face([P,A-S,B,A],k);face([P,A,B,A+S],k+1)
def tree(P,big):
 h=U(4.8,6.6) if big else U(2,4.45)
 Q=P+vec(.48,h*.14,h*.29);R=Q+vec(.1,h*.16,h*.29)
 stem(P-V((0,0,.22)),Q,h*.068,h*.047,8);stem(Q,R,h*.048,h*.029)
 for i in range(5):
  a=i*1.257;stem(P+vec(a,h*.15,-.06),P+V((0,0,h*.16)),.048,h*.04,5)
 for i in range(7):
  a=i*2.4;B=Q if i<3 else R
  T=B+vec(a,h*U(.21,.37),h*.14)
  E=T+vec(a,.075*h,h*U(.12,.24))
  if i==6:E=R+V((0,0,h*.43))
  stem(B,T,h*.028,h*.019);stem(T,E,h*.02,.025)
  r=h*U(.225,.325)
  lump(E,r,r*.68)
  for j in range(18):
   u=U(0,6.28);p=E+vec(u,r*U(.56,.91),r*U(.0,.46))
   leaf(p,u,r*U(.26,.56),r*(.117 if big else .078),U(-.15,.27)*r,pick([5,6,6,7]))
  for j in range(4):
   u=U(0,6.28);leaf(E+vec(u,r*.34,r*.53),u,r*.47,r*.13,r*.24,7)
def ground(x,y):return V((x,y,height(x,y)))
for o in list(s.objects):
 if not o.instance_collection:continue
 k=o.instance_collection.name
 if not k.startswith(('Cay','grass','plant','flower','rock','stone')):continue
 o.hide_render=o.hide_viewport=True
 x,y=o.location.xy
 if k.startswith('Cay') and road(x,y)>2.6:tree(ground(x,y),k=='CayBangVuong')
flush('Phong ba và bàng vuông • tán đón gió')
for i in range(560):
 x=U(-55,55);y=U(-36,36)
 if height(x,y)>1.21 and road(x,y)>3.4:
  P=ground(x,y);r=U(.37,1.24);lump(P,r,r*.91)
  for j in range(14):
   a=U(0,6.28);leaf(P+vec(a,r*.65,r*.47),a,r*.61,r*.124,U(.03,.51)*r,pick([5,6,7]))
flush('Bụi thấp • mép cồn')
for i in range(12500):
 x=U(-59,59);y=U(-39,39);z=height(x,y)
 if z<U(.73,1.47) or road(x,y)<U(1.35,2.75):continue
 P=V((x,y,z-.037));r=U(.15,.49);k=pick([6,7,9,9,10])
 for j in range(7):
  a=U(0,6.28);A=P+vec(a,.2*r);B=A+vec(a+1.571,.116*r);E=A+vec(a,U(.3,.94)*r,U(.46,1.22)*r)+V((r*.36,0,0))
  face([A,B,E],pick([k,k,k+1]))
flush('Cỏ cát • ngọn vàng')
def vine(x,y):
 a=U(0,6.28);P=ground(x,y)
 for j in range(13):
  a+=U(-.52,.52);x+=.175*cos(a);y+=.175*sin(a);B=ground(x,y)+V((0,0,.032))
  face([P,B,B+vec(a+1.57,.028),P+vec(a+1.57,.028)],5);P=B
  u=a+(-1)**j*1.2
  for delta in [-.34,.34]:leaf(B,u+delta,.216,.087,.096,pick([5,6,7]))
  if rng.random()<.24:
   Q=B+V((0,0,.20));R=[Q+vec(i*pi/5,.107 if i%2 else .085,.018*(i%2)) for i in range(10)]
   for i in range(10):
    face([B,R[i],R[i-1]],16);face([Q-V((0,0,.056)),R[i-1],R[i]],17+i%2)
for i in range(480):
 x=U(-59,59);y=U(-39,39)
 if .51<height(x,y)<1.34 and road(x,y)>2:vine(x,y)
for x,y in [(10,-28),(14,-28),(9,-30),(15,-29),(13.7,-30)]:vine(x,y)
flush('Muống biển • dây bò hoa tím')
for i in range(2200):
 x=U(-69,69);y=U(-49,49);z=height(x,y)
 if -.47<z<1.5 and road(x,y)>1.8:
  r=U(.05,.39)
  if z<.21 and abs(x)>26:r=U(.37,1.63)
  for j in range(3):
   lump(ground(x+U(-r,r),y+U(-r,r)),r,r*.72,True);r*=.58
flush('Vụn san hô • đá vôi')
print(len(C.objects))

