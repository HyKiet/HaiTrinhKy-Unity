import bpy,random,math
from mathutils import Vector as V
s=bpy.context.scene
group=bpy.data.collections.new('1B • Bãi trại • cảnh trí')
s.collection.children.link(group)
objects=[o for o in s.objects if o.instance_collection]
def place(key,x,y,z,ratio,ang):
 base=next(o for o in objects if o.instance_collection.name==key)
 o=base.copy();group.objects.link(o);o.location=(x,y,z);o.rotation_euler.z=ang;o.scale*=ratio;return o
supply=bpy.data.collections.new('LeuLa | 02 • Tiếp tế')
back=next(o for o in objects if o.name.startswith('LeuLa') and o.location.x<15)
for o in back.instance_collection.objects:
 if not o.name.startswith(('04','06')):supply.objects.link(o)
back.instance_collection=supply
for o in objects:
 if o.instance_collection.name=='campfire_stones':o.scale*=.48
 if o.instance_collection.name=='crate':o.scale*=.77
 if o.instance_collection.name=='log_stack':o.scale*=.76
for x,y in [(13,-8),(14,-8.5),(14.5,-7.8)]:
 place('crate',x,y,2.08,.85,.35)
place('log_stack',13.75,-9.05,2.08,.7,.31)
place('log_stack',17.5,-14.5,2.08,.48,.48)
rng=random.Random(28)
terrain=bpy.data.objects['DiaHinh']
for x,y in [(11,-9.35),(10.7,-12.7),(12.7,-13.5),(15.1,-9.6),(16.45,-8.3),(18.8,-8.57),(21.6,-10.44),(21.28,-12.84),(20,-14.9),(15,-15.3),(13.62,-6.14),(22.3,-9.0),(17.4,-7)]:
 for i in range(8):
  ax=x+rng.uniform(-.52,.52);ay=y+rng.uniform(-.42,.42)
  loc=terrain.ray_cast((ax,ay,15),(0,0,-1))[1]
  key=rng.choice(['grass','grass_leafsLarge','plant_flatShort','flower_purpleB','rock_smallFlatA','grass_large'])
  place(key,ax,ay,loc.z-.033,rng.uniform(.36,.82),rng.random()*6.28)
for x,y in [(10.55,-7.2),(18,-5.85),(22.7,-10.1)]:
 z=terrain.ray_cast((x,y,15),(0,0,-1))[1].z
 place('CayPhongBa',x,y,z-.06,1.1,rng.random()*6)
cam=s.camera;cam.location=(23,-26,10.1);target=V((16.4,-10.9,3.22))
cam.rotation_euler=(target-cam.location).to_track_quat('-Z','Y').to_euler()
cam.data.ortho_scale=14.4
for area in bpy.context.screen.areas:
 if area.type=='VIEW_3D':
  space=area.spaces.active
  space.region_3d.view_location=target;space.region_3d.view_distance=15;space.region_3d.view_rotation=cam.rotation_euler.to_quaternion()
  space.shading.type=next(i.identifier for i in bpy.types.View3DShading.bl_rna.properties['type'].enum_items if i.identifier=='MATERIAL')
for i in bpy.data.images:
 if i.filepath and not i.packed_file and i.has_data:i.pack()
print(bpy.ops.wm.save_as_mainfile(filepath='C:/Users/Admin/Documents/KLTN/HaiTrinhKy/ArtSource/DaoHoangSa_1B_v01.blend',copy=True,compress=True))
print(bpy.ops.render.render(write_still=True))

