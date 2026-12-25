"""Blender 5.3 -b --factory-startup -P Tools/ch1-kien-truc.py (from project root).
Build in ArtSource first, then copy the selected FBXs into Assets with their original meta.
"""
import bpy,bmesh,os,random,math,sys
from mathutils import Vector, Matrix
from math import pi,sin,cos
D=bpy.data
out=os.path.abspath('ArtSource/Ch1_Stylized')+'/'
def start(name):
    global bm,rng,key,colors
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bm=bmesh.new()
    rng=random.Random(1835)
    colors=[]
    key=name

def paint(vs,c):
    if c not in colors: colors.append(c)
    for v in vs:
        for f in v.link_faces:f.material_index=colors.index(c)

def p(x,y,z,w,d,h,c,n=0,t=1,rx=0,ry=0,rz=0):
    vs=(bmesh.ops.create_cone(bm,cap_ends=True,segments=n,radius1=.5,radius2=.5*t,depth=1) if n else bmesh.ops.create_cube(bm,size=1))['verts']
    R=Matrix.Rotation(rz,3,'Z')@Matrix.Rotation(ry,3,'Y')@Matrix.Rotation(rx,3,'X')
    for v in vs:
        a,b,l=v.co
        v.co=Vector((x,y,z))+R@Vector((a*w,b*d,l*h))
    paint(vs,c)

def line(a,b,r,c,n=7,t=1):
    a,b=Vector(a),Vector(b)
    vs=bmesh.ops.create_cone(bm,cap_ends=True,segments=n,radius1=r,radius2=r*t,depth=(a-b).length)['verts']
    R=(b-a).to_track_quat('Z','Y')
    for v in vs:v.co=(a+b)*.5+R@v.co
    paint(vs,c)

def finish(slot='VC',bevel=0):
    bm.normal_update()
    if bevel:
        edges=[e for e in bm.edges if e.calc_length()>.16 and e.is_manifold and e.calc_face_angle()>.95]
        bmesh.ops.bevel(bm,geom=edges,offset=bevel,segments=1,affect='EDGES',clamp_overlap=True)
    bmesh.ops.triangulate(bm,faces=list(bm.faces))
    bm.normal_update()
    uv=bm.loops.layers.uv.new('UV')
    vc=bm.loops.layers.float_color.new('Mau')
    for f in bm.faces:
        color=colors[f.material_index]
        c=[int(color[i:i+2],16)/255 for i in (0,2,4)]
        f.material_index=0
        axis=max(range(3),key=lambda a:abs(f.normal[a]))
        a,b=[i for i in range(3) if i!=axis]
        m=f.calc_center_median()
        jitter=rng.uniform(.95,1.035)
        for l in f.loops:
            x,y,z=l.vert.co
            stain=.93+.07*sin(x*4+z*3+y)+.04*sin(y*13-z*7+x*2)
            k=jitter*(.86+.14*min(1,max(0,z)*1.6))
            if key=='BiaDa':k*=stain
            l[vc]=(*(min(1,q*k) for q in c),1)
            if slot=='T_Mieu':
                l[uv].uv=(.917+.065*math.tanh((l.vert.co[a]-m[a])*.76),.414+.065*math.tanh((l.vert.co[b]-m[b])*.85))
            elif slot=='T_Thung':l[uv].uv=(.03,.437)
            else:l[uv].uv=(x,z)
    me=D.meshes.new(key);bm.to_mesh(me);bm.free()
    ob=D.objects.new(key,me);bpy.context.collection.objects.link(ob)
    mat=D.materials.new(slot);me.materials.append(mat);mat.use_nodes=True
    nt=mat.node_tree;bs=next(v for v in nt.nodes if v.type=='BSDF_PRINCIPLED')
    col=nt.nodes.new('ShaderNodeVertexColor');col.layer_name='Mau';col.location=(-400,180)
    nt.links.new(col.outputs[0],bs.inputs[0])
    print(key,len(me.loop_triangles))
    D.libraries.write(out+key+'.blend',{bpy.context.scene},fake_user=True,compress=True)
    bpy.ops.export_scene.fbx(filepath=out+key+'.fbx',object_types={'MESH'},apply_scale_options='FBX_SCALE_ALL',colors_type='LINEAR',bake_anim=False)

limestone='E4DFCF'; shade='939699'; stone='B2B6B5'; edge='F6EDD4'
red='BB5341';ochre='EBB559';blue='477393';wood='895945';deep='493C3A'
jade='277879'; navy='274660'; gold='FFC96A'; vermilion='D0472A'
def disc(x,y,z,r,c):
    p(x,y,z,2*r,2*r,.026,c,12,rx=pi/2)

def blossom(x,y,z,r):
    disc(x,y,z,r,edge)
    disc(x,y-.018,z,r*.86,navy)
    for a in range(6):
        phi=a*pi/3
        p(x+.47*r*sin(phi),y-.039,z+.47*r*cos(phi),r*.28,.025,r*.48,edge,ry=phi)
    disc(x,y-.054,z,.205*r,gold)

def cord(points,r,c):
    for a,b in zip(points,points[1:]):line(a,b,r,c,6,.93)

def roof():
    # Mái ngói âm dương, diềm hất nhẹ, ghép bờ nóc đắp vữa.
    for s in (-1,1):
        for i in range(-16,17):
            x=i*.182
            lift=.34*(abs(i)/16)**4
            p(x,1.48*s,3.879+lift,.19,3.17,.163,'8D4631',rx=-s*.30)
            line((x,0,4.412+lift),(x,s*3.008,3.49+lift),.087,rng.choice(['E38351','BD603B','D97944','C86740']),7)
            for row in range(1,6):
                t=row/6
                p(x,s*3*t,4.49-.92*t+lift,.158,.038,.035,'8C4536',rx=-s*.30)
            line((x,s*2.965,3.49+lift),(x,s*3.05,3.466+lift),.09,'A2462F',8,.91)
        for i in range(-4,4):
            a,b=i*.756,(i+1)*.756
            for y,z,r,c in [(3,3.35,.104,deep),(3.045,3.39,.045,gold),(.01,4.56,.148,stone),(.124,4.57,.058,jade)]:
                cord([(x,y*s,z+.34*(x/2.912)**4) for x in [a,b]],r,c)
        # Diềm gốm lam, đĩa hoa sáu cánh.
        for x in [-2.86,-1.92,-1,-.34,.34,1,1.92,2.86]:
            z=3.601+.34*(x/2.912)**4
            p(x,2.95*s,z,.319,.26,.337,limestone)
            if s==-1: blossom(x,-3.093,z+.019,.174)
        for i in [-1,1]:
            x=i*2.95
            line((x,0,4.86),(x,3.05*s,3.927),.16,limestone,8)
            line((x,0,4.972),(x,3.05*s,4.03),.068,jade,7)
            # Đầu đao đắp mây cuộn, điểm men xanh ngọc.
            pts=[(i*(2.66+t),s*(2.63+t*.62),3.925+z) for t,z in [(0,0),(.24,.11),(.44,.28),(.54,.56),(.5,.73)]]
            cord(pts,.08,edge)
            cord([(x,y+.067*s,z-.029) for x,y,z in pts],.037,jade)
            line(pts[-1],(3.03*i,3.1*s,4.807),.076,gold,6,.03)
    # Hộp nóc và hai nhánh hồi văn ôm mặt nhật.
    p(0,0,4.90,1.84,.36,.59,navy)
    p(0,-.196,4.91,1.70,.047,.454,vermilion)
    for s in [-1,1]:
        p(0,0,4.91+s*.296,1.99,.46,.067,gold)
        p(.883*s,-.207,4.91,.067,.062,.624,ochre)
        blossom(.68*s,-.226,4.902,.131)
        for k in range(3):
            x=(.26+k*.149)*s
            p(x,-.243,4.905,.101,.043,.101,gold,ry=.785)
        for a,r in [(1.06,.85),(1.92,1.0)]:
            pts=[(s*(a+t*r),-.025,4.64+z+(a-1)*.15) for t,z in [(0,.016),(.10,.244),(.33,.35),(.55,.30),(.74,.32),(.94,.57),(.89,.78)]]
            cord(pts,.076,limestone)
            cord([(x,y-.074,z) for x,y,z in pts],.031,jade)
            line(pts[-1],(s*(a+.77*r),0,pts[-1][2]+.105),.073,ochre,6,.04)
            blossom(s*(a+.36*r),-.075,4.834+(a-1)*.15,.119)
        cord([(0,0,5.201),(.63*s,0,5.272),(.942*s,0,5.435),(.997*s,0,5.62)],.061,edge)
        line((.44*s,0,5.25),(.6*s,0,5.59),.102,jade,7,.045)
    blossom(0,-.238,4.91,.24)
    disc(0,0,5.485,.279,navy)
    disc(0,-.02,5.485,.234,gold)
    disc(0,-.039,5.485,.173,vermilion)
    for j in range(-3,4):
        a=j*.433
        line((sin(a)*.24,0,5.485+cos(a)*.24),(sin(a)*.408,0,5.485+cos(a)*.408),.044,ochre,5,.04)

def detail():
    # Xà ngang, bẩy, ô thoáng và đèn lục giác.
    for z,w,d,h,c in [(3.21,5.72,.42,.18,jade),(3.11,5.38,.39,.043,gold),(3.36,5.84,.65,.135,red)]:
        p(0,-2.546,z,w,d,h,c)
    p(0,-2.793,3.085,1.74,.095,.326,navy)
    for z in [2.92,3.244]:p(0,-2.855,z,1.785,.059,.036,gold)
    blossom(0,-2.851,3.083,.147)
    for s in (-1,1):
        for k in range(4):
            p(s*(.264+.15*k),-2.862,3.082,.087,.053,.087,gold,ry=.785)
        x=2.4*s
        for dx in [-.155,.155]:p(x+dx,-2.715,1.937,.025,.049,2.12,ochre)
        for z in [1.11,1.927,2.756]:
            p(x,-2.724,z,.169,.033,.169,navy,ry=.785)
            p(x,-2.754,z,.116,.033,.116,gold,ry=.785)
        for z,w,c in [(.938,.558,jade),(1.006,.52,ochre),(2.91,.532,ochre),(3.024,.584,navy)]:
            p(x,-2.421,z,w,.673,.082,c)
        for z,r,c in [(.81,.359,gold),(.90,.336,vermilion),(2.78,.32,ochre),(2.887,.401,jade),(3.001,.488,ochre)]:
            p(1.05*s,-2.38,z,r,r,.082,c,10)
        for j in range(2):
            a=s*(1.26+.582*j)
            for z in [1.266,2.595]:
                for t in [-1,1]:
                    for u in [-1,1]:
                        line((a,-2.25,z+.315*u),(a+.202*t,-2.25,z),.024,ochre,5)
            blossom(a,-2.254,1.266,.092)
        # Đèn đỏ có nan, đế, chụp và tua.
        x=1.61*s
        line((x,-2.845,3.263),(x,-2.845,2.884),.021,deep)
        for z,d,t in [(2.523,.243,1.54),(2.67,.374,1),(2.817,.374,.65)]:
            p(x,-2.845,z,d,d,.147,'F14826',8,t)
        for z in [2.442,2.898]:
            p(x,-2.845,z,.253,.253,.056,navy,8)
            p(x,-2.845,z+.025,.274,.274,.025,gold,8)
        for k in range(8):
            phi=k*pi/4
            cord([(x+r*cos(phi),-2.845+r*sin(phi),z) for r,z in [(.12,2.453),(.19,2.59),(.19,2.75),(.12,2.89)]],.01,gold)
        p(x,-2.845,2.285,.076,.076,.269,vermilion,7,.35)
        p(x,-2.845,2.374,.072,.072,.061,gold,7)
        # Bệ thờ, chân đèn, mảng sơn son.
        p(.985*s,1.925,2.094,.124,.15,1.702,jade)
        p(.985*s,1.832,2.109,.041,.049,1.666,gold)
        for z in [1.89,2.96]:p(.488*s,1.874,z,1.055,.121,.064,ochre)
        p(.89*s,1.046,.929,.118,.11,.759,ochre)
        p(.431*s,1.08,.943,.711,.161,.531,red)
        blossom(.431*s,.988,.944,.166)
        p(.648*s,1.289,1.681,.153,.153,.449,navy,8,.63)
        p(.648*s,1.289,1.941,.241,.241,.074,gold,10)
        p(.648*s,1.289,2.056,.077,.077,.152,'FFE595',7,.22)
        # Tường hồi kín dưới mái, gờ đá và ô cửa gió tròn có song hình học.
        # Mặt hồi tam giác đặc, không có bậc và khe hở giữa các hàng.
        verts=[bm.verts.new((s*x,y,z)) for x in (2.219,2.591)
               for y,z in [(-2.53,3.389),(2.59,3.389),(0,4.723)]]
        for face in [(0,1,2),(5,4,3),(1,0,3,4),(2,1,4,5),(0,2,5,3)]:
            bm.faces.new([verts[i] for i in (face[::-1] if s==1 else face)])
        paint(verts,limestone)
        p(2.592*s,.04,3.398,.149,5.29,.099,wood)
        p(2.606*s,0,3.905,.119,.15,1.06,wood)
        for k in [-1,1]:
            line((2.597*s,k*.06,3.484),(2.597*s,k*.98,4.085),.064,wood,5)
        line((2.4*s,-2.39,2.763),(2.781*s,-2.601,3.308),.099,wood,6)
        p(2.75*s,-2.54,3.119,.16,.457,.08,gold)
        p(2.763*s,-2.54,3.245,.19,.457,.187,jade)
        for side in [-1,1]:
            line((2.631*s,.08,4.46),(2.631*s,2.56*side,3.59),.085,navy,6)
        for yy in [-.965,1.19]:
            p(2.598*s,yy,1.974,.059,1.596,1.714,'C79667')
            p(2.639*s,yy,1.974,.048,1.502,1.61,limestone)
            for rr,xx,c in [(.637,2.67,jade),(.558,2.7,edge),(.511,2.721,navy)]:
                p(s*xx,yy,1.974,rr*2,rr*2,.054,c,16,ry=pi/2)
            for j in range(-2,3):
                length=2*math.sqrt(.505**2-(j*.19)**2)
                p(2.759*s,yy+j*.19,1.974,.056,.039,length,ochre)
                p(2.76*s,yy,1.974+j*.19,.056,length,.039,ochre)
            p(2.81*s,yy,1.974,.089,.277,.277,jade,rx=.785)
        for k in range(7):
            p(s*2.84,-2.491+k*.826,.18,.22,.798,.239,rng.choice([shade,stone,'99988B']))
        p(s*1.48,-3.961,.231,.322,.319,.43,stone)
        for z,w,c in [(.452,.367,limestone),(.527,.31,jade),(.602,.214,ochre)]:
            p(s*1.48,-3.961,z,w,w,.094,c,8,.87)
    for j in [-1,0,1]:
        line((0,1.57,1.68),(j*.102,1.563,2.107),.013,vermilion,5)

def temple():
    start('Mieu')
    # One bay, raised masonry and a clear front opening. No invented inscriptions.
    for z,w,d,h,c in [(.085,5.87,6,.41,shade),(.31,5.93,6.05,.1,stone),(.43,5.68,5.86,.16,limestone)]:
        p(0,0,z,w,d,h,c)
    for i in range(3):
        p(0,-3.83+.38*i,.075+.161*i,2.75,.47,.154,stone)
        p(0,-4.05+.38*i,.132+.161*i,2.77,.053,.048,limestone)
    p(0,2.48,1.96,5.1,.31,2.94,limestone)
    p(0,2.27,1.87,2.82,.16,2.2,red)
    p(0,2.15,1.91,2.49,.14,2.06,deep)
    p(0,2.04,1.9,1.85,.12,1.9,red)
    for j in [-1,1]:
        p(.69*j,1.96,2.05,.071,.071,1.36,ochre)
        for k in range(6):
            theta=k*pi/6
            p(.3*cos(theta)*j,1.95,2.2+.3*sin(theta)*j,.098,.045,.155,ochre,ry=theta)
    p(0,1.59,1.56,.41,.41,.19,blue,12,1.25)
    p(0,1.59,1.665,.54,.54,.034,ochre,12)
    for z,w,h,c in [(.87,2.39,.78,wood),(1.30,2.6,.13,ochre),(1.41,2.65,.095,deep)]:
        p(0,1.61,z,w,.92,h,c)
    for i in [-1,1]:
        x=i*2.4
        p(x,.12,1.965,.36,4.96,2.94,limestone)
        for z,h,c in [(.68,.33,shade),(.91,.13,stone),(3.24,.18,stone)]:
            p(x,.13,z,.45,5.04,h,c)
        p(x,-2.40,1.95,.43,.54,2.9,limestone)
        p(x,-2.68,1.91,.288,.032,2.30,red)
        for z,h,w,c in [(.63,.31,.55,shade),(.835,.11,.51,stone),(3.15,.079,.49,ochre),(3.29,.20,.60,stone)]:
            p(x,-2.41,z,w,.61,h,c)
        p(i*1.05,-2.38,1.94,.30,.30,2.87,wood,12)
        for z in [.64,3.18]:p(i*1.05,-2.38,z,.36,.36,.18,shade,12)
        for j in range(2):
            a=i*(1.26+.582*j)
            p(a,-2.1,1.31,.578,.137,1.59,wood)
            p(a,-2.18,1.27,.435,.035,1.02,deep)
            p(a,-2.21,1.27,.38,.032,.94,'A07256')
            for k in [-1,0,1]:p(a+k*.192,-2.105,2.688,.066,.129,1.16,wood)
            for z in [.692,1.86,2.118,3.13]:p(a,-2.12,z,.58,.19,.079,deep)
        for y in [-1.95,.04,2.28]:
            p(i*2.58,y,1.99,.13,.27,2.8,stone)
        p(i*.84,1.61,1.72,.177,.177,.52,ochre,10)
        p(i*.84,1.61,2.01,.23,.23,.08,edge,10)
        p(i*1.48,-3.37,.34,.19,1.37,.25,stone,rx=.37)
    p(0,-2.31,3.33,5.21,.46,.21,deep)
    detail()
    roof()
    finish('T_Mieu')

def bia():
    start('BiaDa')
    # Khâm định Đại Nam hội điển sự lệ quyển 207: cao 15 tấc, mặt 12 tấc.
    # Giữ tỷ lệ phần nổi 5:4, phóng lớn để nhận ra ở camera chơi.
    rings=[(-.09,.38,.331),(.04,.375,.323),(.35,.368,.32),(.91,.361,.32),(1.55,.36,.319),(1.81,.354,.317),(1.864,.33,.301)]
    rows=[]
    for k,(z,w,d) in enumerate(rings):
        rows.append([bm.verts.new((x,y,z+(.027*cos(x*8+y*6)-.018 if k==6 else 0))) for x,y in [(-w+.041,-d),(0,-d),(w-.041,-d),(w,-d+.043),(w,d-.039),(w-.04,d),(0,d),(-w+.035,d),(-w,d-.04),(-w,-d+.04)]])
    colors.extend(['AAA392','A8A28F','AAA697','AEA799','9E9C8D','BCB6A4'])
    for r,(a,b) in enumerate(zip(rows,rows[1:])):
        for i in range(10):
            j=(i+1)%10
            bm.faces.new((a[i],a[j],b[j],b[i])).material_index=(4 if r<2 else rng.randrange(4))
    bm.faces.new(rows[-1]).material_index=5
    bm.faces.new(rows[0][::-1])
    for i in [-1,1]:
        p(.272*i,-.327,.93,.059,.045,1.628,'C1BDA7')
    p(0,-.329,1.724,.55,.048,.056,'C5BEAE')
    p(0,-.338,.13,.555,.055,.059,'B5AE98')
    for v in bm.verts:
        v.co.x*=1.2/.76
        v.co.z*=1.5/1.868
        v.co.y*=.69
    bmesh.ops.subdivide_edges(bm,edges=list(bm.edges),cuts=2,use_grid_fill=True)
    for v in bm.verts:
        x,y,z=v.co
        if z>1.46: v.co.z+=.021*sin(13*x+4*y)-.009*cos(6*x)
    finish('VC',.008)

def screen():
    start('BinhPhong')
    p(0,0,.17,3.73,.84,.47,shade)
    p(0,0,.43,3.71,.79,.1,stone)
    for i in [-1,1]:
        p(1.51*i,0,1.18,.47,.62,1.64,stone)
        for z,w,c in [(1.98,.53,shade),(2.07,.59,limestone)]:p(i*1.51,0,z,w,.65,.095,c)
        p(i*1.51,0,2.21,.29,.29,.26,stone,10,t=.73)
        p(i*1.51,0,2.38,.216,.216,.16,stone,10,t=.12)
    p(0,0,1.12,2.72,.313,1.45,limestone)
    p(0,0,1.92,2.22,.313,.28,limestone)
    for i in [-1,1]:
        line((i*1.05,0,2.013),(i*1.32,0,1.78),.107,shade)
        p(0,i*.17,1.27,2.16,.05,1.31,stone)
        for a in range(12):
            u=a*pi/6
            p(.384*cos(u),i*.21,1.28+.384*sin(u),.189,.071,.049,edge,ry=-u-pi/2)
        for a in range(8):
            u=a*pi/4
            line((0,i*.235,1.28),(.305*cos(u),i*.235,1.28+.305*sin(u)),.101,blue,7,.09)
        p(0,i*.24,1.28,.23,.07,.23,ochre,12,rx=pi/2)
    p(0,0,2.079,2.14,.366,.11,shade)
    finish('T_Mieu',.017)

def camp():
    start('ChumNuoc')
    for a,b,w,t,c in [(0,.051,.46,.51,'804432'),(.051,.28,.51,.74,'B86542'),(.28,.442,.74,.752,'C47A50'),(.442,.6,.752,.598,'A85B3B'),(.6,.665,.598,.415,'9D5038'),(.665,.709,.415,.42,'844A35'),(.71,.75,.48,.48,'B96F43')]:
        p(0,0,(a+b)/2,w,w,b-a,c,20,t=t/w)
    for z,w,c in [(.206,.686,ochre),(.444,.763,deep),(.469,.74,ochre),(.481,.731,deep)]:
        p(0,0,z,w,w,.013,c,20)
    p(0,0,.752,.398,.398,.006,'472F2B',20)
    p(0,0,.757,.337,.337,.004,'396770',20)
    finish()
    start('DongGo')
    for j in range(3):
        for i in range(4-j):
            x=(i-(3-j)/2)*.111;z=.04+j*.102;y=rng.uniform(.255,.329)
            line((x,-y,z),(x,y,z),.061,rng.choice(['975B37','7A4431','A36946']),9)
            for s in [-1,1]:
                line((x,s*y,z),(x,s*(y+.004),z),.049,'E4BB7C',9)
                line((x,s*(y+.004),z),(x,s*(y+.006),z),.029,'BE8051',9)
    finish()
    start('BepDa')
    for j in range(13):
        a=j*2*pi/13
        p(.197*cos(a),.197*sin(a),-.019,.12,.108,.112,rng.choice(['988A7E','AB9988','887F7C']),7,.78,ry=.13,rz=a)
    p(0,0,-.012,.33,.33,.019,'544443',16)
    for i in range(4):p(0,0,.011+i*.009,.267,.033,.026,'674738',rz=.86*i)
    finish('VC',.009)
    start('ThungGo')
    p(0,0,.05,1.02,1.24,.097,deep)
    for i in [-1,1]:
        for j in [-1,1]:
            x,y=.476*i,.593*j
            p(x,y,.385,.121,.118,.77,wood)
            for z in [.112,.652]:
                p(x,y,z,.129,.128,.08,'505253')
                p(x,.666*j,z,.038,.038,.021,ochre,8,rx=pi/2)
        for k in range(4):
            c=['AF7249','BD8859','AD754D','C68D64'][k]
            p(.47*i,0,.151+.16*k,.082,1.115,.152,c)
            p(0,.591*i,.151+.16*k,.878,.084,.152,c)
        p(0,.637*i,.388,.961,.034,.091,wood,ry=-.613)
    finish('T_Thung',.009)

if __name__=='__main__':
    out=os.path.abspath('ArtSource/Ch1_V2')+'/'
    os.makedirs(out,exist_ok=True)
    temple()
    if 'Mieu' not in sys.argv:
        out=os.path.abspath('ArtSource/Ch1_Stylized')+'/'
        bia()
        screen()
        camp()

