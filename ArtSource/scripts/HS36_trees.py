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
 n=7 if rock else 8;rot=U(0,6);base=12 if rock else pick([3,3,4])
 B=[P+vec(rot+i*2*pi/n,U(.93,1.07)*r,U(-.24,.09)*h) for i in range(n)]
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
 h=5.7 if big else 3.55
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
  lump(E,r,r*(.76 if big else .6))

  if i%2==0:lump(E+vec(a+.57,r*.7,-r*.12),r*.56,r*.39)
def hide(o):o.hide_render=o.hide_viewport=True
def opt(p,k):return next(i.identifier for i in p.enum_items if i.identifier==k)
def asset(name):
 o=mesh(name,v,f);m=o.data
 col=m.color_attributes.new(name='Ink',type=opt(bpy.types.Attribute.bl_rna.properties['data_type'],'BYTE_COLOR'),domain=opt(bpy.types.Attribute.bl_rna.properties['domain'],'CORNER'))
 colors=np.array([[*rgb(k)**2.2,1] for k in pal],dtype='f')
 col.data.foreach_set('color',colors[np.repeat(ci,[len(q) for q in f])].ravel())
 ma,bs=mat(name,'ffffff');node=ma.node_tree.nodes.new('ShaderNodeVertexColor');node.layer_name='Ink'
 ma.node_tree.links.new(node.outputs[0],bs.inputs[0]);m.materials.append(ma)
 v.clear();f.clear();ci.clear()
 bpy.context.view_layer.update()
 for x in bpy.context.selected_objects:x.select_set(False)
 o.select_set(True);bpy.context.view_layer.objects.active=o
 print(bpy.ops.export_scene.gltf(filepath=D+name+'.glb',use_selection=True,export_animations=False,export_cameras=False,export_lights=False))
 o.select_set(False)
 return o
pal.extend('344750 54646a 87958e c0c3a6 efdfae a97a44 286461 c25836'.split())
def slab(q,y,d,k):
 a=[(x,y,z) for x,z in q];b=[(x,y+d,z) for x,z in q]
 face(a,k);face(b[::-1],k)
 for i in range(len(q)):face([a[i],a[i-1],b[i-1],b[i]],k)
def box(w,z,h,d,k,y=None,x=0):
 slab([(x-w,z),(x+w,z),(x+w,z+h),(x-w,z+h)],-d*.5 if y is None else y,d,k)
def med(x,z,r,y,k,n=16):
 slab([(x+r*cos(i*2*pi/n),z+r*sin(i*2*pi/n)) for i in range(n)],y,.014,k)
def line(q,r,y,k):
 for (x,z),(a,b) in zip(q,q[1:]):
  t=math.atan2(b-z,a-x);u=-r*sin(t);w=r*cos(t)
  slab([(x-u,z-w),(a-u,b-w),(a+u,b+w),(x+u,z+w)],y,.013,k)
for w,z,h,d,k in [(.765,-.09,.21,.83,19),(.715,.12,.075,.74,22),(.645,.195,.15,.62,20),(.705,.345,.055,.7,23),(.66,.40,.08,.64,21),(.565,.48,.06,.52,19)]:
 box(w,z,h,d,k)
arch=[(-.51,.54),(.51,.54),(.51,1.89),(.57,1.96),(.56,2.04),(.39,2.09),(.28,2.24),(.14,2.32),(0,2.35),(-.14,2.32),(-.28,2.24),(-.39,2.09),(-.56,2.04),(-.57,1.96),(-.51,1.89)]
slab(arch,-.17,.34,20)
line(arch[1:]+arch[:1],.03,-.185,22)
box(.407,.60,1.29,.028,24,-.189);box(.383,.627,1.242,.026,19,-.197)
box(.324,.685,1.125,.018,21,-.205);box(.304,.705,1.085,.018,22,-.212)
med(0,2.092,.153,-.194,19);med(0,2.092,.122,-.206,23);med(0,2.092,.093,-.216,26)
for sign in (-1,1):
 for j in range(2):
  line([(sign*x,z-.056*j) for x,z in [(.05,1.987),(.18,2.042),(.24,2.026),(.31,1.993),(.43,2.012)]],.012,-.231,23)
 for i in range(6):
  x=sign*(.054+i*.104)
  slab([(x,.207),(x+.046,.269),(x,.334),(x-.046,.269)],-.324,.016,22)
 for j in range(3):
  line([(sign*x,z+j*.058) for x,z in [(0,.76),(.08,.8),(.16,.76),(.23,.8),(.286,.79)]],.011,-.23,25)
# Cartouche with a sailing junk, no invented inscription
box(.012,.96,.717,.02,19,-.231)
slab([(-.24,1.062),(.232,1.063),(.163,.978),(-.117,.958)],-.236,.025,19)
slab([(-.027,1.14),(-.025,1.636),(-.188,1.467),(-.237,1.14)],-.238,.02,25)
slab([(.032,1.14),(.198,1.14),(.144,1.378),(.032,1.53)],-.238,.02,26)
for i in range(3):line([(-.205+i*.028,1.20+i*.108),(-.034,1.216+i*.108)],.008,-.25,23)
bia=asset('HS36BiaDa');old=s.objects['BiaDa'];bia.location=old.location;hide(old)
for big in (False,True):
 name='CayBangVuong' if big else 'CayPhongBa'
 tree(V((0,0,0)),big);a=asset('HS36'+name)
 for i,o in enumerate([x for x in s.objects if x.instance_collection and x.instance_collection.name==name]):
  b=obj(name+' • tán tròn',a.data) if i else a
  b.matrix_world=o.matrix_world.copy()
hide(s.objects['Phong ba và bàng vuông • tán đón gió'])
# Remove blade cards from shrubs
import bmesh
m=s.objects['Bụi thấp • mép cồn'].data
bm=bmesh.new();bm.from_mesh(m)
for p in list(bm.faces):
 if p.index%57>=29:bm.faces.remove(p)
for e in list(bm.edges):
 if not e.link_faces:bm.edges.remove(e)
for pt in list(bm.verts):
 if not pt.link_edges:bm.verts.remove(pt)
bm.to_mesh(m);bm.free()

