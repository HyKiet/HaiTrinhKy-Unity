import bpy, math, random
from mathutils import Vector as V
from pathlib import Path
D=Path('C:/Users/Admin/Documents/KLTN/HaiTrinhKy/ArtSource')
studio=bpy.context.scene
hut=next(c for c in studio.collection.children if c.name.startswith('LeuLa'))
def enum(p,s):return next(i.identifier for i in p.enum_items if i.identifier==s)
def link(s,n,data=None):
 o=bpy.data.objects.new(n,data);s.collection.objects.link(o);return o
def paint(o,k):
 mat=bpy.data.materials.new(o.name);mat.use_nodes=True
 bs=next(n for n in mat.node_tree.nodes if n.type=='BSDF_PRINCIPLED')
 bs.inputs['Base Color'].default_value=(*k,1);mat.diffuse_color=(*k,1);o.data.materials.append(mat)
def ground(s,n,z,r,col):
 me=bpy.data.meshes.new(n);me.from_pydata([(-r,-r,z),(r,-r,z),(r,r,z),(-r,r,z)],[],[(0,1,2,3)])
 o=link(s,n,me);paint(o,col)
def stage(s,eye,at,ortho):
 s.world=bpy.data.worlds.new('Nắng biển');s.world.use_nodes=True
 next(n for n in s.world.node_tree.nodes if n.type=='BACKGROUND').inputs[0].default_value=(.53,.69,.86,1)
 sun=link(s,'Nắng',bpy.data.lights.new('Nắng',enum(bpy.types.Light.bl_rna.properties['type'],'SUN')))
 sun.data.energy=3.4;sun.data.angle=.17;sun.data.color=(1,.84,.64);sun.rotation_euler=V((.53,.59,-.9)).to_track_quat('-Z','Y').to_euler()
 cam=link(s,'Góc trại',bpy.data.cameras.new('Góc trại'));s.camera=cam
 cam.location=eye;cam.rotation_euler=(V(at)-V(eye)).to_track_quat('-Z','Y').to_euler()
 cam.data.type=enum(bpy.types.Camera.bl_rna.properties['type'],'ORTHO');cam.data.ortho_scale=ortho;cam.data.clip_end=600
 s.render.resolution_x=1100;s.render.resolution_y=850;s.render.resolution_percentage=100
 s.render.filepath=str(D/('LeuLa.png' if s==studio else 'Trai.png'))
 s.render.image_settings.file_format=enum(bpy.types.ImageFormatSettings.bl_rna.properties['file_format'],'PNG')
 s.render.engine=next(k for k in ['CYCLES'] if hasattr(s,'cycles'))
 s.cycles.samples=6;s.cycles.use_denoising=True
 for area in bpy.context.screen.areas:
  if area.type=='VIEW_3D':
   sp=area.spaces.active;sp.overlay.show_overlays=False
   sp.shading.type=enum(bpy.types.View3DShading.bl_rna.properties['type'],'SOLID')
   sp.shading.color_type=enum(bpy.types.View3DShading.bl_rna.properties['color_type'],'TEXTURE')
   reg=sp.region_3d;reg.view_location=at;reg.view_rotation=cam.rotation_euler.to_quaternion();reg.view_distance=ortho*1.12
for o in hut.objects:o.select_set(True)
bpy.context.view_layer.objects.active=hut.objects[0]
bpy.ops.export_scene.gltf(filepath=str(D/'LeuLa_1B.glb'),use_selection=True,export_yup=True)
for o in hut.objects:o.select_set(False)
ground(studio,'Cát mẫu',-.015,60,(.52,.38,.22))
stage(studio,(4.8,-9,4.1),(0,0,1.29),7.2)
s=bpy.data.scenes['HTK 1B | Đảo Hoàng Sa'];bpy.context.window.scene=s
s.collection.children.link(bpy.data.collections['MapHoangSa1836'])
ground(s,'Biển • mặt nước mẫu',0,360,(.018,.44,.53))
ct=enum(bpy.types.Object.bl_rna.properties['instance_type'],'COLLECTION')
def inst(col,loc,ang,scale):
 o=link(s,col.name);o.instance_type=ct;o.instance_collection=col
 o.location=loc;o.rotation_euler[2]=ang;o.scale=scale;return o
for p in bpy.data.collections['MapHoangSa1836_Spawns'].objects:
 src=p['src']
 if src.startswith('model:'):
  col=hut if src=='model:LeuLa' else bpy.data.collections[src[6:]]
  inst(col,p.location,p.rotation_euler.z,p.scale)
stage(s,(24,-26,11),(16,-10,3.4),14)
print(len(s.objects),studio.name,s.name)

