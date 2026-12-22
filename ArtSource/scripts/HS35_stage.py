import bpy,math
from mathutils import Vector as V
from pathlib import Path
D=Path('C:/Users/Admin/Documents/KLTN/HaiTrinhKy/ArtSource')
s=bpy.data.scenes['HTK 1B | Đảo Hoàng Sa']
temple=bpy.data.scenes['1B • Miếu đá | 1835']
screen=bpy.data.scenes['1B • Bình phong | 1835']
def lens(sc,pos,target,w):
 cam=sc.camera
 cam.location=pos;cam.rotation_euler=(V(target)-V(pos)).to_track_quat('-Z','Y').to_euler()
 cam.data.ortho_scale=w
def save(sc,key,w,h):
 sc.render.resolution_x=w;sc.render.resolution_y=h;sc.render.resolution_percentage=100
 sc.render.filepath=str(D/(key+'.png'))
 sc.render.engine=s.render.engine;sc.cycles.samples=7;sc.cycles.use_denoising=True;sc.view_settings.exposure=.32
for sc,key,pos,target,w in [(temple,'MieuHoangSa',(6.65,-14,6.67),(0,-.36,2.42),10.9),(screen,'BinhPhong',(2.8,-11,3.7),(0,0,1.22),5.6)]:
 bpy.context.window.scene=sc
 assets=sc.collection.children[0]
 for o in sc.objects:o.select_set(o.name in assets.objects)
 bpy.context.view_layer.objects.active=assets.objects[0]
 bpy.ops.export_scene.gltf(filepath=str(D/(key+'_1835.glb')),use_selection=True,use_active_scene=True,export_yup=True)
 for o in sc.objects:o.select_set(False)
 s.objects[key].instance_collection=assets
 cam=s.camera.copy();cam.data=s.camera.data.copy();sc.collection.objects.link(cam);sc.camera=cam
 sun=next(o for o in s.objects if o.type=='LIGHT').copy();sc.collection.objects.link(sun)
 sun.rotation_euler=V((-.56,.8,-1.18)).to_track_quat('-Z','Y').to_euler()
 sc.world=s.world
 floor=next(o for o in bpy.data.scenes['HTK 1B | Trại nhận chỉ dụ'].objects if 'Cát mẫu' in o.name).copy()
 sc.collection.objects.link(floor);floor.location.z=.019
 lens(sc,pos,target,w);save(sc,key,1080,850 if sc==temple else 680)
bpy.context.window.scene=s
cam=s.camera.copy();cam.data=s.camera.data.copy();cam.name='1B • Sân miếu';s.collection.objects.link(cam);s.camera=cam
lens(s,(2.5,-12,12.4),(-5.4,5.8,3.64),17.3);save(s,'SanMieu',1280,940)
for area in bpy.context.screen.areas:
 if area.type=='VIEW_3D':
  sp=area.spaces.active;sp.region_3d.view_location=(-5.4,5.8,3.64);sp.region_3d.view_distance=18.2;sp.region_3d.view_rotation=cam.rotation_euler.to_quaternion()
print(bpy.ops.wm.save_as_mainfile(filepath=str(D/'HoangSa_1B_Mieu_v03.blend'),compress=True))

