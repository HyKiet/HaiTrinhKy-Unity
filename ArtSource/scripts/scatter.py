import bpy,os
from mathutils import Vector
s=bpy.context.scene
for o in s.objects:
 if o.type=='EMPTY' and not o.instance_collection:o.hide_viewport=True;o.hide_render=True
assets={}
for p in list(s.objects):
 src=p.get('src','')
 if not src.startswith('lib:'):continue
 if src not in assets:
  path='C:/Users/Admin/Documents/KLTN/hai-trinh-ky/public/library/'+src[4:]+'.glb'
  if not os.path.exists(path):print('missing',path);continue
  before=set(bpy.data.objects)
  bpy.ops.import_scene.gltf(filepath=path)
  new=set(bpy.data.objects)-before
  bpy.context.view_layer.update()
  zs=[(o.matrix_world@Vector(c)).z for o in new if o.type=='MESH' for c in o.bound_box]
  if not zs:continue
  c=bpy.data.collections.new(src.split('/')[-1])
  for o in new:
   c.objects.link(o)
   for old in list(o.users_collection):
    if old!=c:old.objects.unlink(o)
  c.instance_offset.z=min(zs)
  assets[src]=(c,max(zs)-min(zs))
 c,height=assets[src]
 e=bpy.data.objects.new(c.name,None);s.collection.objects.link(e);e.location=p.location;e.rotation_euler=p.rotation_euler
 e.instance_type=next(i.identifier for i in bpy.types.Object.bl_rna.properties['instance_type'].enum_items if i.identifier=='COLLECTION')
 e.instance_collection=c;e.scale=(p.get('h',1)/height,)*3
print('Assets',len(assets))

