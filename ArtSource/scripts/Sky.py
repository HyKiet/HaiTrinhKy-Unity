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
az=-.91;el=.165
sun=V((sin(az)*cos(el),-cos(az)*cos(el),sin(el)))
def skybox():
 v=[];f=[];a=[]
 for j in range(35):
  e=-.13+1.701*j/34
  for i in range(193):
   u=i/192;ang=(u-.5)*2*pi
   v.append((1800*sin(ang)*cos(e),-1800*cos(ang)*cos(e),1800*sin(e)))
   a.append((u,j/34));l=len(v)-1
   if i*j:f.append((l-194,l-1,l,l-193))
 o=mesh('Vòm trời • mây tích',v,f);uv(o,a);o.visible_shadow=False;o.visible_diffuse=False
 A=np.empty((1024,4096,3),'f')
 for j in range(0,1024,128):
  x,y=np.meshgrid((np.arange(4096,dtype='f')/4096-.5)*2*pi,-.13+np.arange(j,j+128,dtype='f')*1.701/1024)
  r=np.hypot(x-az,y-el)
  B=mix(rgb('ffe6bd'),rgb('6ccbee'),y*6.2)
  B=mix(B,rgb('2464b2'),(y-.15)*1.9)
  p=N(x,y,.115,.085)+.51*N(x,y,.043)+.2*N(x,y,.018)+.09*N(x,y,.007)
  for h,w in [(.042,.026),(.108,.064),(.251,.11),(.62,.24)]:
   z=(y-h)/w
   q=p*.62+.77*N(x,y,.29,.32,int(h*100))+.36-z*z-.82*sat((h-.12)*8)
   cl=mix(rgb('8398c5'),rgb('ffebd0'),.41+z*.79+.28*p)
   cl=mix(cl,rgb('fff9e3'),(z+.4)*.8-q*.9)
   B=mix(B,cl,sat(q*36)*sat((z+.56+.17*p)*13))
  B=mix(B,rgb('ffd18a'),.93*np.exp(-r*5))
  B+=np.exp(-r*21)[...,None]*.43
  A[j:j+128]=B
 paint(o,'HS36_Clouds',A,'64b8ee',False,1.32)
skybox()
def glow(n,k,power):
 m,b=mat(n,k,False);b.inputs[1].default_value=power;return m
across=V((cos(az),sin(az),0));up=sun.cross(across)
disk=mesh('Mặt trời • nắng nghiêng',[sun*1550+47*(across*cos(i*pi/32)+up*sin(i*pi/32)) for i in range(64)],[list(range(64))])
disk.visible_shadow=disk.visible_diffuse=False;disk.data.materials.append(glow('Hổ phách','fff7d0',5))
s.world.use_nodes=True
bg=next(n for n in s.world.node_tree.nodes if n.type=='BACKGROUND');bg.inputs[0].default_value=(.57,.79,1,1);bg.inputs[1].default_value=.95
l=s.objects['Nắng.001'];l.rotation_euler=(-sun).to_track_quat('-Z','Y').to_euler();l.data=l.data.copy();l.data.energy=4.6;l.data.angle=.075;l.data.color=(1,.81,.56)
s.view_settings.exposure=.27
def enum(p,k):return next(i.identifier for i in p.enum_items if i.identifier==k)
s.view_settings.look='AgX - Punchy'
rng=random.Random(36);U=rng.uniform
def streaks():
 v=[];f=[];idx=[]
 def line(x,y,a,b,k):
  if abs(x)<135 and abs(y)<108 and height(x,y)>.011:return
  i=len(v);v.extend([(x+u*cos(az)-w*sin(az),y+u*sin(az)+w*cos(az),.014) for u,w in [(-a,0),(-.23*a,-b),(a,0),(.14*a,b)]])
  f.append((i,i+1,i+2,i+3));idx.append(k)
 for _ in range(13500):
  x=U(-210,210);y=U(-180,180);a=U(.09,1.04)
  line(x,y,a,U(.022,.115),rng.choice([0,0,0,1,2]))
 for _ in range(1600):
  d=8+185*rng.random()**2;u=rng.gauss(0,1.4+d*.068)
  line(12+d*sin(az)+u*cos(az),-27-d*cos(az)+u*sin(az),U(.04,.36)*(1+d*.014),U(.017,.105),rng.choice([3,3,4]))
 o=mesh('Lăn tăn • vệt nắng trên nước',v,f);o.visible_shadow=False
 for k,p in [('388abe',.86),('7ae1e6',.93),('d5ffff',1),('ffdd9a',1.35),('fffbed',3)]:o.data.materials.append(glow('Sóng '+k,k,p))
 for b,k in zip(o.data.polygons,idx):b.material_index=k
streaks()
def camera(n,xyz,target,lens):
 o=obj(n,bpy.data.cameras.new(n));o.location=xyz;o.rotation_euler=(V(target)-o.location).to_track_quat('-Z','Y').to_euler();o.data.clip_end=4000;o.data.lens=lens;return o
wide=camera('01 • Toàn đảo',(64,-147,83),(0,0,0),36)
beach=camera('02 • Nhìn ra khơi',(12,-27,2.55),(-6,-54,4.5),26)
s.camera=wide;s.render.resolution_x=900;s.render.resolution_y=510;s.cycles.samples=3;s.render.film_transparent=False
camera('03 • Lối vào miếu',(1,-20,4),(-5,7,4.5),34)
camera('04 • Mép cồn',(-38,-19,3.3),(-10,-39,4.1),28)
def lace():
 rng=random.Random(1835);U=rng.uniform
 v=[];f=[];k=[]
 def stroke(P,D,W,r,n):
  i=len(v);v.extend([P-D*r,P-D*r*.28-W,P+D*r*.6-W*.52,P+D*r,P+D*r*.24+W])
  f.append((i,i+1,i+2,i+3,i+4));k.append(n)
 def edge(a):
  u=V((63*cos(a),41*sin(a),0));lo=.59;hi=1.38
  for j in range(13):
   r=(lo+hi)/2
   if height(u.x*r,u.y*r)>0:lo=r
   else:hi=r
  return u*hi+V((0,0,.023))
 for i in range(1900):
  a=2*pi*i/1900;A=edge(a);D=(edge(a+.008)-edge(a-.008)).normalized();B=V((D.y,-D.x,0))
  q=.45+.21*sin(a*43)+.14*sin(a*87)+.076*sin(a*140)
  stroke(A+B*q,D,B*U(.042,.14),U(.15,.36),0)
  for j in range(3):
   stroke(A+B*(q+U(-.29,.32)),D,B*U(.012,.054),U(.015,.124),rng.choice([0,1]))
  if sin(28*a)>.04:stroke(A+B*(1.26+q*1.61),D,B*U(.022,.084),U(.08,.47),1)
 for j in range(520):
  x=U(-47,38);y=U(-75,-31)
  if height(x,y)>-.11:continue
  stroke(V((x,y,.029)),across,V((sin(az),-cos(az),0))*U(.023,.095),U(.08,.66),rng.choice([0,1,1,2]))
 o=mesh('Ren sóng • mép thủy triều',v,f);o.visible_shadow=False
 for c,e in [('fffef0',1.86),('baffff',1.1),('71cdd9',.88)]:o.data.materials.append(glow('Bạc đầu '+c,c,e))
 o.data.polygons.foreach_set('material_index',np.array(k,'i'))
lace()

