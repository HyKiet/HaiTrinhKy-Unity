import bpy,math
from math import sin,cos,pi
from pathlib import Path
D=Path(__file__).parent
v=[];faces=[];colors=[]
def point(a,r,h):return (cos(a)*r,sin(a)*r,h)
def panel(k,*pts):
 i=len(v);v.extend(pts);faces.append(tuple(range(i,len(v))));colors.extend([k]*len(pts))
for i in range(144):
 a=i*pi/72;b=(i+1)*pi/72
 for lo,hi,h,j,c in [(.858,.883,.027,.062,'a56332'),(.883,.904,.062,.064,'ffda80'),(.904,1.052,.064,.064,'134249'),(1.052,1.07,.064,.072,'f9cc74'),(1.07,1.093,.072,.042,'a85e32'),(1.093,1.096,.042,0,'74452a')]:
  panel(c,point(a,lo,h),point(a,hi,j),point(b,hi,j),point(b,lo,h))
 q=1.025 if i%6 else .966
 panel('ffdc89',point(a,q,.066),point(a,1.047,.066),point(a+.012,1.047,.066),point(a+.012,q,.066))
 def wave(t):return .942+.018*sin(t*24)
 panel('dda653',point(a,wave(a),.067),point(a,wave(a)+.009,.067),point(b,wave(b)+.009,.067),point(b,wave(b),.067))
 if i%6==3:
  panel('fff0ab',point(a,.96,.068),point(a+.028,.992,.068),point(a,1.023,.068),point(a-.028,.992,.068))
 if i%18==0:
  for k in range(12):
   def pin(j,r,z):return (cos(a)*.993+r*cos(j*pi/6),sin(a)*.993+r*sin(j*pi/6),z)
   panel('f1bb59',pin(k,0,.104),pin(k,.059,.069),pin(k+1,.059,.069))
   panel('ba4022',pin(k,0,.111),pin(k,.034,.087),pin(k+1,.034,.087))
m=bpy.data.meshes.new('HaiVan');m.from_pydata(v,[],faces);m.update()
o=bpy.data.objects.new('HaiVan',m);bpy.context.collection.objects.link(o)
def enum(p,x):return next(i.identifier for i in p.enum_items if i.identifier==x)
col=m.color_attributes.new(name='Ink',type=enum(bpy.types.Attribute.bl_rna.properties['data_type'],'BYTE_COLOR'),domain=enum(bpy.types.Attribute.bl_rna.properties['domain'],'POINT'))
for item,k in zip(col.data,colors):item.color_srgb=(*[x/255 for x in bytes.fromhex(k)],1)
mat=bpy.data.materials.new('Dong kham');mat.use_nodes=True
bs=next(n for n in mat.node_tree.nodes if n.type=='BSDF_PRINCIPLED')
ink=mat.node_tree.nodes.new('ShaderNodeVertexColor');ink.layer_name='Ink';mat.node_tree.links.new(ink.outputs[0],bs.inputs[0]);m.materials.append(mat)
o.select_set(True);bpy.context.view_layer.objects.active=o
bpy.ops.export_scene.gltf(filepath=str(D.parent/'hai-trinh-ky/public/models/HaiVan.glb'),use_selection=True,export_animations=False)
bpy.ops.wm.save_as_mainfile(filepath=str(D/'HaiVan_LaBan.blend'),compress=True)
