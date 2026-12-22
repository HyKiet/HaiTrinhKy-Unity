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
   foam=0
   foam+=sat(1-abs(R-1.04+.008*d)*47)*sat(.66+d*1.4+p*.6)+sat(1-abs(R-1.085+.007*d)*92)*sat(.53+d)
   A=mix(A,rgb('ecfff7'),foam+sat((d-1.06)*3)*.53)
   A=mix(A,rgb('14518a'),np.maximum(abs(x)/a,abs(y)/b)*12-10.97)
  out[j:j+128]=A
 return out

def opt(p,k):return next(i.identifier for i in p.enum_items if i.identifier==k)
for o in list(C.objects):
 if o.name.startswith(('Ren sóng','Lăn tăn','Thềm san')):o.hide_viewport=o.hide_render=True
x,y=np.meshgrid(np.r_[-2600,-140:141,2600],np.r_[-2600,-110:111,2600])
x=x.flatten().astype('f');y=y.flatten().astype('f');w=283
z=interp(H,np.clip(70+x*.5,0,139.999),np.clip(55+y*.5,0,109.999))
p=np.stack([x,y,x*0],axis=1)
sea=mesh('Thủy triều • chu kỳ 8 giây',p.tolist(),[(i,i+1,i+w+1,i+w) for i in range(len(x)-w) if (i+1)%w])
uv(sea,np.stack([x/280+.5,y/220+.5],axis=1).clip(.001,.999))
attr=sea.data.attributes.new('Bed',opt(bpy.types.Attribute.bl_rna.properties['data_type'],'FLOAT'),opt(bpy.types.Attribute.bl_rna.properties['domain'],'POINT'))
attr.data.foreach_set('value',z)
s.frame_start=1;s.frame_end=192;s.render.fps=24;s.render.fps_base=1
def drive(sock,ex):sock.driver_add('default_value').driver.expression=ex
sea.shape_key_add(name='Mực chuẩn')
r=np.hypot(.72*x,y)
for j,(phase,amp,k) in enumerate([(r*.91,.108,3),(x*1.19+y*.68,.046,4)]):
 for i in range(2):
  key=sea.shape_key_add(name='Sóng '+str(2*j+i));key.slider_min=-1
  p[:,2]=np.sin(phase+i*pi/2)*amp*(.51+.49*sat(-z))*sat((140-abs(x))/15)*sat((110-abs(y))/15)
  key.data.foreach_set('co',p.ravel())
  key.driver_add('value').driver.expression=('sin' if i else 'cos')+f'((frame-1)*{2*pi*k/192})'
paint(sea,'HS36_Lagoon',maptex(140,110,2048,1536,True),'149ea7')
ma=sea.data.materials[0];ns=ma.node_tree.nodes;link=ma.node_tree.links.new
bs=next(n for n in ns if n.type=='BSDF_PRINCIPLED');bs.location=(1600,380)
next(n for n in ns if n.type=='OUTPUT_MATERIAL').location=(1930,380)
tex=next(n for n in ns if n.type=='TEX_IMAGE');tex.location=(650,750)
def node(typ,x,y,title):
 n=ns.new('ShaderNode'+typ);n.location=(x,y);n.label=title;return n
def put(a,b):
 if hasattr(a,'node'):link(a,b)
 else:b.default_value=a
def calc(op,a,b,x,y,label=''):
 n=node('Math',x,y,label);n.operation=opt(n.bl_rna.properties['operation'],op)
 put(a,n.inputs[0]);put(b,n.inputs[1]);return n.outputs[0]
geo=node('NewGeometry',-1540,750,'Mặt sóng')
pos=node('SeparateXYZ',-1290,750,'Cao độ');link(geo.outputs['Position'],pos.inputs[0])
bed=node('Attribute',-1290,500,'Đáy cát');bed.attribute_name='Bed'
dep=calc('SUBTRACT',pos.outputs[2],bed.outputs['Fac'],-1060,670,'Độ sâu')
phase=node('Value',-1300,100,'Nhịp 8 s').outputs[0];drive(phase,'(frame-1)*pi/96')
noise=node('TexNoise',-1020,120,'Vân cọ');noise.noise_dimensions=opt(noise.bl_rna.properties['noise_dimensions'],'4D')
link(geo.outputs[0],noise.inputs[0]);noise.inputs['Scale'].default_value=1.42;noise.inputs['Detail'].default_value=2
drive(noise.inputs['W'],'0.64*sin((frame-1)*pi/96)')
d=calc('ADD',dep,calc('MULTIPLY',noise.outputs[0],.25,-770,210),-565,620)
phase3=calc('MULTIPLY',phase,3,-770,-75)
crest=calc('ADD',calc('MULTIPLY',d,13,-335,700),phase3,-135,590)
rim=calc('MULTIPLY',calc('SINE',crest,0,70,590),.078,270,590)
foam=calc('LESS_THAN',calc('ADD',d,rim,465,480),.257,665,465,'Bọt vỗ')
ring=calc('MULTIPLY',calc('GREATER_THAN',rim,.071,470,185),calc('LESS_THAN',d,.79,280,80),690,185)
mask=calc('MAXIMUM',foam,ring,875,355)
mixN=node('MixRGB',1080,600,'Mực trắng');link(mask,mixN.inputs[0]);link(tex.outputs[0],mixN.inputs[1]);mixN.inputs[2].default_value=(.88,1,1,1)
link(mixN.outputs[0],bs.inputs[0]);link(mixN.outputs[0],bs.inputs['Emission Color'])
link(calc('ADD',mask,.45,1310,230),bs.inputs['Emission Strength'])
bump=node('Bump',1060,-120,'Gợn lăn tăn');link(noise.outputs[0],bump.inputs['Height']);bump.inputs['Strength'].default_value=.26;bump.inputs['Distance'].default_value=.13;link(bump.outputs[0],bs.inputs['Normal'])
bs.inputs['Roughness'].default_value=.215;bs.inputs['IOR'].default_value=1.333
s.frame_set(26)
print(sea.name,len(sea.data.polygons))

