import bpy, numpy as np, random, math, os
from math import pi,sin,cos
from mathutils import Vector as V
D='C:/Users/Admin/Documents/KLTN/HaiTrinhKy/ArtSource/'
s=bpy.data.scenes['HTK 1B | Đảo Hoàng Sa']
bpy.context.window.scene=s
t=s.objects['DiaHinh']
H=np.array([v.co.z for v in t.data.vertices],dtype='f').reshape(111,141)
def height(x,y):return t.ray_cast((x,y,20),(0,0,-1))[1].z
C=bpy.data.collections.new('HS36 • Gió trên cồn trắng')
s.collection.children.link(C)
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
uv(t,[(v.co.x/160+.5,v.co.y/128+.5) for v in t.data.vertices])
paint(t,'HS36_Sand',maptex(80,64,2048,1536,False),'f2d495')
s.objects['Biển • mặt nước mẫu'].hide_render=s.objects['Biển • mặt nước mẫu'].hide_viewport=True
def quad(a,b):return [(-a,-b,0),(a,-b,0),(a,b,0),(-a,b,0)]
sea=mesh('Thềm san hô • nước nông',quad(140,110)+quad(2600,2600),[(0,1,2,3)]+[(i,i+4,(i+1)%4+4,(i+1)%4) for i in range(4)])
uv(sea,[(.001,.001),(.999,.001),(.999,.999),(.001,.999)]*2)
paint(sea,'HS36_Reef',maptex(140,110,3072,2432,True),'17baba')
water=sea.data.materials[-1];bs=next(n for n in water.node_tree.nodes if n.type=='BSDF_PRINCIPLED')
water.node_tree.links.new(next(n for n in water.node_tree.nodes if n.type=='TEX_IMAGE').outputs[0],bs.inputs['Emission Color']);bs.inputs['Emission Strength'].default_value=.48

