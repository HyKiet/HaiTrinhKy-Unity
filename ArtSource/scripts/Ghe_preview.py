import bpy,math,random
from mathutils import Vector as V
from math import pi,cos,sin
from pathlib import Path
D=Path('C:/Users/Admin/Documents/KLTN/HaiTrinhKy/ArtSource')
isle=bpy.data.scenes['HTK 1B | Đảo Hoàng Sa']
def enum(p,k):return next(i.identifier for i in p.enum_items if i.identifier==k)
def water(sc,cau):
 rng=random.Random(1802)
 verts=[];faces=[];colors=[]
 def seaFace(p,k):
  faces.append(tuple(range(len(verts),len(verts)+len(p))));verts.extend(p);colors.append(k)
 # warm shallows and brush strokes, presentation only
 seaFace([(-220,-220,-.028),(220,-220,-.028),(220,220,-.028),(-220,220,-.028)],0)
 for i in range(670):
  x=rng.uniform(-23,23);y=rng.uniform(-18,22);l=rng.uniform(.045,.94);w=rng.uniform(.012,.067);z=-.015+i*.000016
  seaFace([(x-l,y-w,z),(x+.089,y-w,z),(x+l,y+.051,z),(x+.13,y+w,z)],rng.choice([1,1,1,2,2,3]))
 # broken reflected crests at waterline
 L,W=(5.8,1.25) if cau else (7.5,2)
 for side in [-1,1]:
  for j in range(5):
   for i in range(52):
    def pt(t,e):
     u=-.982+1.964*t/52
     return (L*u,side*(W*(1-abs(u)**2.18)**.73*.916+.13+.214*j+.088*sin(t*.53+j)+e),.006+.003*j)
    if rng.random()<.67-.106*j:seaFace([pt(i,0),pt(i+1,0),pt(i+1,.026),pt(i,rng.uniform(.043,.153))],3 if j==0 else 2)
 m=bpy.data.meshes.new('Sóng mẫu');m.from_pydata(verts,[],faces);m.update()
 for j,color in enumerate([(.027,.305,.371),(.048,.399,.441),(.151,.594,.603),(.69,.92,.85)]):
  mat=bpy.data.materials.new('Sóng '+str(j));mat.use_nodes=True
  bs=next(n for n in mat.node_tree.nodes if n.type=='BSDF_PRINCIPLED')
  bs.inputs['Base Color'].default_value=(*color,1);bs.inputs['Roughness'].default_value=.678
  if j==0:
   nodes=mat.node_tree.nodes;link=mat.node_tree.links.new
   uv=nodes.new('ShaderNodeTexCoord');noise=nodes.new('ShaderNodeTexNoise');noise.inputs['Scale'].default_value=.145
   noise.inputs['Detail'].default_value=3
   ramp=nodes.new('ShaderNodeValToRGB');ramp.color_ramp.elements[0].position=.29;ramp.color_ramp.elements[0].color=(.01,.16,.252,1);ramp.color_ramp.elements[1].position=.74;ramp.color_ramp.elements[1].color=(.056,.46,.492,1)
   link(uv.outputs['Object'],noise.inputs[0]);link(noise.outputs[0],ramp.inputs[0]);link(ramp.outputs[0],bs.inputs[0])
  m.materials.append(mat)
 for p,k in zip(m.polygons,colors):p.material_index=k
 sc.collection.objects.link(bpy.data.objects.new('Biển • chỉ dùng xem thử',m))
def lens(sc,name,pos,target,w):
 cam=isle.camera.copy();cam.data=isle.camera.data.copy();cam.name=name;sc.collection.objects.link(cam)
 cam.location=pos;cam.rotation_euler=(V(target)-V(pos)).to_track_quat('-Z','Y').to_euler()
 cam.data.ortho_scale=w
 return cam
for key in ['GheCau','GheBau']:
 sc=bpy.data.scenes['1A • '+key+' | Lý Sơn'];cau=key=='GheCau'
 bpy.context.window.scene=sc
 col=bpy.data.collections['HTK_'+key]
 for o in sc.objects:o.select_set(o.name in col.objects)
 bpy.context.view_layer.objects.active=col.objects[0]
 bpy.ops.export_scene.gltf(filepath=str(D/(key+'_LySon.glb')),use_selection=True,use_active_scene=True,export_yup=True)
 for o in sc.objects:o.select_set(False)
 water(sc,cau)
 sun=next(o for o in isle.objects if o.type=='LIGHT').copy();sun.data=sun.data.copy();sc.collection.objects.link(sun)
 sun.rotation_euler=V((-.64,.9,-1.16)).to_track_quat('-Z','Y').to_euler();sun.data.energy=4.5
 sc.world=isle.world
 sc.render.resolution_x=1280;sc.render.resolution_y=1060;sc.render.resolution_percentage=100
 sc.render.filepath=str(D/(key+'.png'));sc.render.engine=isle.render.engine;sc.cycles.samples=6;sc.cycles.use_denoising=True;sc.view_settings.exposure=.22
 target=(-.7,0,4.46 if cau else 5.24)
 cam=lens(sc,key+' | Phối cảnh',(13,-25,13.25),target,15.95 if cau else 19.52);sc.camera=cam
 lens(sc,key+' | Mắt ghe',(14,-10,4.23),(4.32 if cau else 5.45,0,1.401),6.92 if cau else 8.721)
 aft=lens(sc,key+' | Sau lái',(-10 if cau else -13,2.36 if cau else 3.37,5.02 if cau else 5.89),(2.4,0,2.1),12)
 aft.data.type=enum(bpy.types.Camera.bl_rna.properties['type'],'PERSP');aft.data.lens=26
 for area in bpy.context.screen.areas:
  if area.type=='VIEW_3D':
   sp=area.spaces.active;sp.region_3d.view_location=target;sp.region_3d.view_distance=18.4;sp.region_3d.view_rotation=cam.rotation_euler.to_quaternion()
for o in isle.objects:
 if o.instance_collection and o.instance_collection.name=='GheBau':o.instance_collection=bpy.data.collections['HTK_GheBau']
print(bpy.ops.wm.save_as_mainfile(filepath=str(D/'HoangSa_1B_Ghe_v05.blend'),compress=True))

