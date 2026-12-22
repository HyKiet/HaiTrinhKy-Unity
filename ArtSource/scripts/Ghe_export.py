import bpy
from mathutils import Vector as V
from pathlib import Path
D=Path('C:/Users/Admin/Documents/KLTN/HaiTrinhKy/ArtSource')
for key in ['GheCau','GheBau']:
 sc=bpy.data.scenes['1A • '+key+' | Lý Sơn'];cau=key=='GheCau'
 bpy.context.window.scene=sc
 col=bpy.data.collections['HTK_'+key]
 for o in sc.objects:o.select_set(o.name in col.objects)
 bpy.context.view_layer.objects.active=col.objects[0]
 bpy.ops.export_scene.gltf(filepath=str(D/(key+'_LySon.glb')),use_selection=True,use_active_scene=True,export_yup=True)
 for o in sc.objects:o.select_set(False)
 aft=bpy.data.objects[key+' | Sau lái'];aft.location=(-11.6 if cau else -14,2.92 if cau else 4.05,5.22 if cau else 6.29)
 aft.rotation_euler=(V((3.1,2.45 if cau else 3.1,1.6))-aft.location).to_track_quat('-Z','Y').to_euler()
 aft.data.lens=27
 sc.camera.location=(10,-26,14.6)
 sc.camera.rotation_euler=(V((-.68,0,4.46 if cau else 5.24))-sc.camera.location).to_track_quat('-Z','Y').to_euler()
 sc.camera.data.ortho_scale=16.42 if cau else 20.26
print(bpy.ops.wm.save_as_mainfile(filepath=str(D/'HoangSa_1B_Ghe_v06.blend'),compress=True))
