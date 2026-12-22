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

def bind(key,name,officer):
 sc=bpy.data.scenes['1B • '+name];col=bpy.data.collections['HTK_'+key]
 bpy.context.window.scene=sc
 Z=1.463 if officer else 1.425
 bones={'Hips':((0,0,.818),(0,0,.965),None),'Spine':((0,0,.965),(0,0,1.33),'Hips'),'Neck':((0,0,1.33),(0,0,Z+.009),'Spine'),'Head':((0,0,Z+.009),(0,0,Z+.274),'Neck')}
 for s in [-1,1]:
  side='L' if s==1 else 'R'
  sh=(s*.222,0,1.279);el=(s*.322,-.008,1.021)
  bent=(s==1 if officer else s==-1)
  wr=(s*.195,-.261,1.014) if bent else (s*.31,-.087,.783)
  hand=(s*.132,-.296,1.049) if bent else (s*.312,-.104,.713)
  bones['Upper'+side]=(sh,el,'Spine');bones['Fore'+side]=(el,wr,'Upper'+side);bones['Hand'+side]=(wr,hand,'Fore'+side)
  x=s*(.151 if officer else .174);y=s*.038
  hip=(s*.113,0,.859);knee=(s*.143,y-.029,.463);ankle=(x,y,.089)
  bones['Thigh'+side]=(hip,knee,'Hips');bones['Shin'+side]=(knee,ankle,'Thigh'+side);bones['Foot'+side]=(ankle,(x,y-.17,.051),'Shin'+side)

 rig=col.objects.get('Rig_'+key)
 if not rig:
  ar=bpy.data.armatures.new('BoXuong_'+key);rig=bpy.data.objects.new('Rig_'+key,ar);col.objects.link(rig)
  bpy.context.view_layer.objects.active=rig;rig.select_set(True)
  modes=bpy.ops.object.mode_set.get_rna_type().properties['mode']
  bpy.ops.object.mode_set(mode=enum(modes,'EDIT'))
  for b,(a,t,p) in bones.items():
   e=ar.edit_bones.new(b);e.head=a;e.tail=t
   if p:e.parent=ar.edit_bones[p]
  bpy.ops.object.mode_set(mode=enum(modes,'OBJECT'))
 for o in col.objects:
  if o==rig:continue
  o.parent=rig
  group=o.vertex_groups.get(o['joint']) or o.vertex_groups.new(name=o['joint'])
  group.add(list(range(len(o.data.vertices))),1.,'REPLACE')
  if not len(o.modifiers):
   mod=o.modifiers.new('Rig',enum(bpy.types.Modifier.bl_rna.properties['type'],'ARMATURE'));mod.object=rig
 for o in sc.objects:o.select_set(o.name in col.objects)
 bpy.context.view_layer.objects.active=rig
 bpy.ops.export_scene.gltf(filepath=str(D/(key+'.glb')),use_selection=True,use_active_scene=True,export_yup=True,export_animations=False)
 for o in sc.objects:o.select_set(False)
 print(key,len(rig.data.bones))
bind('CaiThuyen','Cai thuyền',False)
bind('PhamHuuNhat','Phạm Hữu Nhật',True)
bpy.context.window.scene=isle
t=bpy.data.objects['Mark_Trai'].location;v=bpy.data.objects['Mark_Spawn'].location-t;v.z=0;v.normalize()
p=t+v*4;rot=math.atan2(v.x,-v.y)
for key,x,y,r in [('PhamHuuNhat',p.x,p.y,rot),('CaiThuyen',p.x-1.14,p.y+.19,.377)]:
 h=bpy.data.objects['DiaHinh'].ray_cast((x,y,14),(0,0,-1))[1].z
 o=instance(isle,bpy.data.collections['HTK_'+key],x,y,h-.006,r)
 print(o.name,o.location[:])
cam=lens(isle,'1B • Nhận chỉ dụ',(11.78,-22.63,4.04),(p.x-.47,p.y,3.053),4.1)
cam.data.type=enum(bpy.types.Camera.bl_rna.properties['type'],'PERSP');cam.data.lens=61
bpy.context.window.scene=bpy.data.scenes['1B • Hai nhân vật']
print(bpy.ops.wm.save_as_mainfile(filepath=str(D/'HoangSa_1B_NhanVat_v09.blend'),compress=True))

