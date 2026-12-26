"""Chạy bằng Blender ở chế độ nền, giữ nguyên thư viện bản gốc của artist."""
import bpy
from pathlib import Path
from mathutils import Vector
folder = Path(__file__).resolve().parents[1] / "ArtSource/BanDo1838_01"
bpy.ops.wm.open_mainfile(filepath=str(folder / 'DaiNamNhatThongToanDo.blend'))
col=bpy.data.collections['Map1838_Model']
mesh=col.all_objects['TrucCuon'].data
# Hai lõi gỗ chạy hết chiều dài trục, trước đây trùng mặt với bốn ống sơn.
n=0
for start in (0,576):
    ring=[mesh.vertices[j] for j in range(start,start+32)]
    center=sum((v.co for v in ring),Vector())/len(ring)
    assert max(v.co.x for v in ring)>.405 and min(v.co.x for v in ring)<-.405
    for v in ring:
        v.co.y=center.y+(v.co.y-center.y)*.86
        v.co.z=center.z+(v.co.z-center.z)*.86
        n+=1
    print('Core radius after',max(Vector(((v.co-center).y,(v.co-center).z)).length for v in ring))
mesh.update()
scene=bpy.context.scene
if col not in list(scene.collection.children_recursive): scene.collection.children.link(col)
bpy.ops.wm.save_as_mainfile(filepath=str(folder/'ToanDo1838_TrucV2.blend'),compress=True)
