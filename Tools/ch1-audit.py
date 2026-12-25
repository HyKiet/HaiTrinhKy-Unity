import bpy,os,json
from mathutils import Vector
root=os.path.abspath('Assets/HaiTrinhKy/Art/Models')
items=json.load(open('Assets/HaiTrinhKy/Data/Ch1B/ch1b_vitri.json',encoding='utf-8-sig'))['items']
stats={}
for name in sorted(set(x['m'] for x in items)|{'CocGo','CayPhongBa2','BiaDa','Mieu','CoCat','CaiThuyen','PhamHuuNhat','GheBau','ThuyThu','Web/HaiTrinh'}):
 f=root+'/'+name+'.fbx'
 if not os.path.exists(f):continue
 bpy.ops.wm.read_factory_settings(use_empty=True);bpy.ops.import_scene.fbx(filepath=f)
 objs=[o for o in bpy.context.scene.objects if o.type=='MESH']
 vs=[o.matrix_world@Vector(v) for o in objs for v in o.bound_box]
 info=[sum(len(o.data.loop_triangles) for o in objs),len(objs),[round(min(v[i] for v in vs),3) for i in range(3)],[round(max(v[i] for v in vs),3) for i in range(3)],[(o.name,[m.name for m in o.data.materials]) for o in objs[:2]]]
 stats[name]=info;print('MODEL',name,info)
with open('ArtSource/Ch1_Stylized/current.json','w') as report:
    json.dump(stats,report,indent=1)
