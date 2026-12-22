import bpy,math
from mathutils import Vector as V
from pathlib import Path
D=Path('C:/Users/Admin/Documents/KLTN/HaiTrinhKy/ArtSource')
isle=bpy.data.scenes['HTK 1B | Đảo Hoàng Sa']
def enum(p,k):return next(i.identifier for i in p.enum_items if i.identifier==k)
def add(s,name,data=None):
 o=bpy.data.objects.new(name,data);s.collection.objects.link(o);return o
def instance(sc,col,x,y,z,rot):
 o=add(sc,col.name);o.instance_type=enum(bpy.types.Object.bl_rna.properties['instance_type'],'COLLECTION')
 o.instance_collection=col;o.location=(x,y,z);o.rotation_euler.z=rot;return o
def lens(sc,name,eye,tar,width):
 cam=add(sc,name,bpy.data.cameras.new(name))
 cam.location=eye;cam.rotation_euler=(V(tar)-V(eye)).to_track_quat('-Z','Y').to_euler()
 cam.data.type=enum(bpy.types.Camera.bl_rna.properties['type'],'ORTHO');cam.data.ortho_scale=width;return cam
def stage(s,duo):
 s.world=bpy.data.worlds.new('Ánh biển')
 s.world.use_nodes=True
 next(n for n in s.world.node_tree.nodes if n.type=='BACKGROUND').inputs[0].default_value=(.57,.65,.76,1)
 def light(pos,power,colour,size):
  l=add(s,'Hắt sáng',bpy.data.lights.new('Ánh sáng',enum(bpy.types.Light.bl_rna.properties['type'],'AREA')))
  l.data.energy=power;l.data.color=colour;l.data.size=size;l.location=pos;l.rotation_euler=(V((0,0,1.3))-V(pos)).to_track_quat('-Z','Y').to_euler()
 light((2.6,-3.4,3.19),292,(1,.794,.569),2.4)
 light((-3,-1.8,1.54),104,(.63,.816,1),3)
 light((1.1,1.21,2.96),260,(1,.65,.35),1.6)
 m=bpy.data.meshes.new('Phông nền');m.from_pydata([(-8,-5,0),(8,-5,0),(8,2,0),(-8,2,0),(8,2,7),(-8,2,7)],[],[(0,1,2,3),(3,2,4,5)])
 mat=bpy.data.materials.new('Lam khói');mat.use_nodes=True
 bs=next(n for n in mat.node_tree.nodes if n.type=='BSDF_PRINCIPLED');bs.inputs[0].default_value=(.062,.125,.16,1);bs.inputs['Roughness'].default_value=.96
 m.materials.append(mat);add(s,'Phông mẫu',m)
 s.render.engine=isle.render.engine;s.cycles.samples=9;s.cycles.use_denoising=True
 s.render.resolution_x=1120 if duo else 780;s.render.resolution_y=1040 if duo else 780;s.render.resolution_percentage=100
 s.view_settings.exposure=.22
for key,name in [('CaiThuyen','Cai thuyền'),('PhamHuuNhat','Phạm Hữu Nhật')]:
 sc=bpy.data.scenes['1B • '+name];stage(sc,False)
 h=1.552 if key=='CaiThuyen' else 1.586
 sc.camera=lens(sc,name+' • Chân dung',(-1.53,-3.2,h-.18),(0,-.029,h),.619)
 sc.render.filepath=str(D/(key+'.png'))
s=bpy.data.scenes.new('1B • Hai nhân vật');stage(s,True)
instance(s,bpy.data.collections['HTK_CaiThuyen'],-.495,0,0,.318)
instance(s,bpy.data.collections['HTK_PhamHuuNhat'],.495,.009,0,-.25)
s.camera=lens(s,'Hai nhân vật',(0,-5.8,1.97),(0,0,.948),2.339)
s.render.filepath=str(D/'HaiNhanVat.png')
bpy.context.window.scene=s
for area in bpy.context.screen.areas:
 if area.type=='VIEW_3D':
  sp=area.spaces.active;sp.region_3d.view_location=(0,0,.948);sp.region_3d.view_distance=2.75;sp.region_3d.view_rotation=s.camera.rotation_euler.to_quaternion();sp.overlay.show_overlays=False
print(bpy.ops.wm.save_as_mainfile(filepath=str(D/'HoangSa_1B_NhanVat_v08.blend'),compress=True))
