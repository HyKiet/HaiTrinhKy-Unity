"""Blender 5.3 -b --factory-startup -P Tools/phong-2026.py
Đơn vị mét, mặt trước là -Y. Dùng lại slot vật liệu và gốc của hai prefab.
"""
import sys,math,bpy
from pathlib import Path
from mathutils import Vector
sys.path.insert(0,str(Path(__file__).resolve().parent))
from hinh import Hinh,T,SON,GIAY,SANG,GO,DONG
base=Path(__file__).resolve().parents[1]
src=base/'ArtSource/Phong2026'
dst=base/'Assets/HaiTrinhKy/Art/Models'
ink='#212c37';slate='#435260';bone='#dfdfcf';teal='#226b68';gold='#f9d991';leather='#623832'
def tube(h,points,r,mat,col,n=8):
    h.ong([(q,r,r) for q in points],mat,col,n=n)
def desk():
    h=Hinh('BanQuet')
    def box(x,y,z,w,d,height,col,bevel=.002,mat=SON,rx=0,rz=0):
        h.hop(w,d,height,mat,col,T(x,y,z,rx=rx,rz=rz),vat=bevel)
    # Bàn gỗ và ba ngăn hồ sơ, tay kéo đồng có khe cài nhãn
    box(0,0,.751,1.6,.72,.049,'#ffdfba',.01,GO)
    box(0,0,.733,1.57,.69,.019,'#bc9377',.004,GO)
    box(0,-.353,.768,1.59,.008,.005,gold,.001,DONG)
    box(.54,0,0,.449,.63,.735,'#b48666',.007,GO)
    for i in range(3):
        z=.058+.221*i
        box(.54,-.329,z,.414,.031,.205,'#e5bf96',.006,GO)
        box(.54,-.348,z+.095,.137,.012,.055,gold,.003,DONG)
        box(.54,-.355,z+.111,.11,.002,.027,'#edd8b4',0,GIAY)
        tube(h,[(.49,-.35,z+.09),(.49,-.378,z+.085),(.59,-.378,z+.085),(.59,-.35,z+.09)],.007,DONG,gold)
    for y in [-.29,.29]:
        box(-.74,y,0,.071,.071,.735,'#f5c596',.006,GO)
        box(-.74,y,.02,.075,.075,.044,gold,.003,DONG)
    box(-.2,.286,.58,1.06,.043,.156,'#b19582',.003,GO)
    # Máy quét tài liệu mở nắp, hai bản lề, ray quét và một tờ mục lục đặt trên kính
    x=-.36
    box(x,.038,.8,.414,.437,.026,ink,.009)
    box(x,.038,.826,.432,.45,.064,bone,.009)
    box(x,.036,.89,.42,.438,.014,slate,.004)
    box(x,.054,.904,.358,.35,.003,'#57878e',0,SANG)
    box(x,.063,.907,.218,.294,.0014,'#fff3cb',0,GIAY,rz=-.061)
    for j in range(11):
        box(x-.012,.172-j*.02,.9086,.129 if j%3 else .09,.003,.0005,'#957158',0,GIAY,rz=-.061)
    box(x,-.039,.9095,.359,.006,.001,'#8ae7da',0,SANG)
    box(x,-.156,.904,.37,.035,.004,ink,0)
    for i in range(4):box(x+.128-i*.024,-.156,.908,.016,.014,.004,'#32d4cd' if not i else bone,.001,SANG if not i else SON)
    box(x-.132,-.156,.908,.075,.017,.001,'#79c7bc',0,SANG)
    for dx in [-.14,.14]:tube(h,[(x+dx-.04,.251,.905),(x+dx+.04,.251,.905)],.019,SON,ink,12)
    top=T(x,.25,.911,rx=-.145)
    for w,d,z,y,height,color in [(.422,.036,0,0,.413,bone),(.391,.008,.019,-.019,.372,slate),(.369,.006,.029,-.025,.353,'#fff6dc')]:
        h.hop(w,d,height,SON,color,top@T(0,y,z),vat=.005)
    for j in range(4):
        h.hop(.066,.003,.002,SON,slate,top@T(-.118,-.029,.339-j*.009),vat=0)
    for j in range(2):
        h.hop(.054,.004,.012,SON,ink,top@T(-.124+j*.248,-.029,.012),vat=.001)
    for d in [-1,1]:box(x+d*.177,-.016,.904,.004,.176,.001,bone,0)
    for j in range(9):box(x-.208,.13-j*.022,.842,.019,.009,.027,ink,0)
    # Máy tính, chân đế khớp trượt, màn hình và camera
    x=.177
    box(x,.172,.8,.244,.194,.019,slate,.005)
    box(x,.17,.819,.20,.15,.005,ink,.001)
    box(x,.221,.819,.061,.042,.28,ink,.004)
    box(x,.2,.884,.046,.012,.16,slate,.002)
    box(x,.167,.94,.585,.04,.347,ink,.007)
    box(x,.182,1.018,.38,.043,.19,slate,.006)
    box(x,.145,.942,.573,.004,.021,slate,.001)
    h.tam([(x-.279,.146,.968),(x+.279,.146,.968),(x+.279,.146,1.276),(x-.279,.146,1.276)],'S_T_PhongMay',uv=[(0,0),(1,0),(1,1),(0,1)],tran=0)
    box(x+.252,.142,.949,.015,.002,.004,'#54e4c5',0,SANG)
    box(x,.15,1.286,.057,.034,.018,slate,.004)
    h.tien([(.006,0),(.006,.005)],SON,ink,T(x,.134,1.296,rx=math.pi/2))
    # Máy trạm nhỏ có lưới thoáng, cổng kết nối, công tắc
    box(.635,.18,.8,.15,.268,.33,ink,.008)
    box(.635,.044,.814,.136,.011,.303,slate,.003)
    for i in range(14):box(.635,.038,.838+i*.012,.107,.004,.006,ink,0)
    for i in range(2):box(.604+i*.027,.037,1.062,.018,.003,.008,ink,0)
    for r,col,mat in [(.014,ink,SON),(.009,'#29c7d9',SANG)]:
        h.tien([(r,0),(r,.004)],mat,col,T(.675,.038 if mat==SON else .035,1.063,rx=math.pi/2))
    # Cáp nguồn, dây tín hiệu phía sau
    for xx in [.1,.21]:
        tube(h,[(xx,.206,1.05),(xx,.26,.885),(xx+.06,.265,.81),(.46,.263,.81),(.507,.264,.83),(.575,.268,.904)],.004,SON,ink)
    # Thảm da có gờ, bàn phím 5 hàng, chuột
    box(.178,-.166,.8,.643,.29,.005,leather,.001)
    box(.178,-.166,.805,.632,.28,.002,'#254340',0)
    box(.108,-.165,.807,.409,.157,.014,ink,.004)
    for row in range(5):
        widths=[[1]*13+[2],[1.5]+[1]*12+[1.5],[2]+[1]*11+[2],[2.5]+[1]*10+[2.5],[1.5,1.5,1.5,6,1.5,1.5,1.5]][row]
        left=.108-.195
        for j,w in enumerate(widths):
            color=teal if (row,j) in [(0,0),(2,12),(4,3)] else '#bec7be' if w>1 else '#f4ecdb'
            box(left+.013*w,-.108-row*.028,.821,.026*w-.0025,.024,.008,color,.0014 if w>1 else 0)
            if w==1:box(left+.013*w-.004,-.104-row*.028,.8292,.006,.002,.0004,slate,0)
            left+=w*.026
    h.cau(.037,.058,.022,SON,ink,T(.409,-.155,.819),u=12,v=6)
    box(.409,-.139,.833,.002,.04,.007,slate,0)
    h.cau(.004,.012,.007,SON,'#c7c2ac',T(.409,-.135,.84))
    # Tập hồ sơ có tai phân loại, kẹp và bút máy
    for i in range(3):
        box(.645,-.16,.8+i*.016,.225,.307,.004,[leather,teal,'#ba7952'][i],.001,rz=.035*(i-1))
        box(.645,-.16,.804+i*.016,.211,.294,.012,'#fff1d4',.002,GIAY,rz=.035*(i-1))
        box(.756,-.08-i*.056,.806+i*.016,.032,.044,.005,[teal,'#be6c37','#922c25'][i],.001)
    for i in range(13):box(.64,-.092-i*.014,.8485,.119 if i%4 else .155,.002,.0006,'#947557',0)
    box(.642,-.026,.849,.057,.032,.009,ink,.002)
    tube(h,[(.513,-.29,.804),(.522,-.127,.804)],.006,SON,teal)
    tube(h,[(.517,-.229,.804),(.518,-.223,.804)],.0066,DONG,gold)
    return h.xong()
def lamp():
    h=Hinh('DenBan')
    gold='#be924d'
    # Đèn thủ thư, chao men xanh và khớp đồng
    h.tien([(.081,0),(.092,.008),(.092,.019),(.083,.028),(.079,.031),(.069,.041),(.048,.049),(.041,.069),(.021,.08),(.016,.102),(.014,.308),(.022,.317),(.022,.337),(.018,.344)],DONG,gold,n=24)
    for z,r in [(.02,.091),(.05,.049),(.09,.021),(.116,.016),(.278,.016),(.32,.022)]:
        h.vong(r,.003,SON,leather,T(0,0,z),n=16,m=5)
    for side in [-1,1]:
        tube(h,[(0,0,.332),(.06*side,0,.32),(.137*side,0,.337),(.164*side,0,.374),(.164*side,0,.422)],.007,DONG,gold)
        tube(h,[(.138*side,0,.422),(.175*side,0,.422)],.014,DONG,gold,12)
        h.cau(.013,.017,.017,DONG,gold,T(.17*side,0,.422))
    # Hai lớp chao úp, môi chao bằng đồng
    def arc(x,t,r): return (x,math.cos(t)*r, .409+math.sin(t)*r*.93)
    lip=-.28
    for i in range(14):
        a=lip+(math.pi-2*lip)*i/14;b=lip+(math.pi-2*lip)*(i+1)/14
        for r,col in [(.086,'#159571'),(.081,'#fff0c3')]:
            v=[arc(-.145,a,r),arc(.145,a,r),arc(.145,b,r),arc(-.145,b,r)]
            h.tam(v if r>.085 else v[::-1],SON,col,tran=.02)
        for sign in [-1,1]:
            x=sign*.145
            h.tam([(x,0,.4),arc(x,a,.086),arc(x,b,.086)],SON,'#13745d')
    for sign in [-1,1]:
        tube(h,[arc(sign*.145,lip+(math.pi-2*lip)*i/16,.086) for i in range(17)],.003,DONG,gold)
        tube(h,[(-.146,.083*sign,.388),(.146,.083*sign,.388)],.003,DONG,gold)
    tube(h,[(-.126,0,.391),(.126,0,.391)],.017,SANG,'#ffedba',12)
    tube(h,[(.11,-.025,.41),(.11,-.025,.253)],.0016,DONG,gold,6)
    for j in range(13):h.cau(.0027,.0027,.003,DONG,gold,T(.11,-.025,.265+.01*j),u=6,v=4)
    h.tien([(.004,0),(.009,.013),(.004,.022)],DONG,gold,T(.11,-.025,.237),n=8)
    return h.xong()

if __name__=='__main__':
    bpy.ops.wm.read_factory_settings(use_empty=True)
    for part in [desk(),lamp()]:
        bpy.context.view_layer.objects.active=part
        part.select_set(True)
        bpy.ops.export_scene.fbx(filepath=str(dst/(part.name+'.fbx')),use_selection=True,apply_scale_options='FBX_SCALE_ALL',mesh_smooth_type='OFF',colors_type='LINEAR',bake_anim=False,add_leaf_bones=False)
        print(part.name, sum(len(f.vertices)-2 for f in part.data.polygons),'tris')
        part.select_set(False)
    light=bpy.data.objects['DenBan']
    light.location=(-.68,.12,.8)
    light.rotation_euler.z=-math.pi/6
    for m in bpy.data.materials:
        m.use_nodes=True
        nodes=m.node_tree.nodes
        bs=next(n for n in nodes if n.type=='BSDF_PRINCIPLED')
        c=nodes.new('ShaderNodeVertexColor');c.layer_name='Mau'
        gamma=nodes.new('ShaderNodeGamma');gamma.inputs[1].default_value=2.2
        m.node_tree.links.new(c.outputs[0],gamma.inputs[0])
        color=gamma.outputs[0]
        if m.name=='S_T_PhongMay':
            img=nodes.new('ShaderNodeTexImage');img.image=bpy.data.images.load(str(dst.parent/'Textures/T_PhongMay.png'));img.image.pack();color=img.outputs[0]
        m.node_tree.links.new(color,bs.inputs['Base Color'])
        if m.name==DONG:bs.inputs['Metallic'].default_value=.65
        if m.name in [SANG,'S_T_PhongMay']:
            m.node_tree.links.new(color,bs.inputs['Emission Color']);bs.inputs['Emission Strength'].default_value=.8
    bpy.context.scene.name='Phong 2026'
    bpy.context.preferences.filepaths.save_version=0
    bpy.ops.wm.save_as_mainfile(filepath=str(src/'BanSoHoa.blend'),compress=True)

