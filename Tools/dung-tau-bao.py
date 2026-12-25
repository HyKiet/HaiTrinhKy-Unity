"""Blender 5: ba tàu của đêm bão. Mặt nước z=0, mũi hướng -Y, 1 đơn vị = 1 m.
blender -b --factory-startup --python-exit-code 1 -P Tools/dung-tau-bao.py
"""
from pathlib import Path
from math import cos, sin, pi
import sys
import bpy

ROOT = Path(__file__).resolve().parent.parent
sys.path.insert(0, str(ROOT / 'Tools'))
from hinh import Hinh, T, V, SON, SANG

SRC = ROOT/'ArtSource/Ch2/Tau'
OUT = ROOT/'Assets/HaiTrinhKy/Art/Resources/TauBao'
SRC.mkdir(parents=True, exist_ok=True)
OUT.mkdir(parents=True, exist_ok=True)

INK, IRON, BLACK = '#152937','#496079','#17202b'
RED, OX, RUST, YELLOW = '#e64527','#842522','#a33a23','#ffbe52'
TEAL, AQUA, SEA = '#176565','#25bbaa','#16465c'
OAK, MAH, WOOD, SAND = '#b86e37','#6a331f','#d79856','#ecd195'
IVORY, LIGHT = '#fff1cb','#ffce77'


def box(x,y,z,w,d,h,c,bevel=0,slot=SON,**kw):
    mesh.hop(w,d,h,slot,c,T(x,y,z,**kw),vat=bevel,toi=.13)


def pole(a,b,r,c,n=5,slot=SON):
    mesh.ong([(a,r,r),(b,r,r)],slot,c,n=n,nap=False,toi=.12)


def lathe(x,y,z,profile,c,n=10,slot=SON):
    mesh.tien(profile,slot,c,T(x,y,z),n=n,toi=.15)


def face(points,c,slot=SON):
    mesh.tam(points,slot,c,tran=.034)


def hoop(x,y,z,r,t,c,**kw):
    mesh.vong(r,t,SON,c,T(x,y,z,**kw),n=14,m=5)


def rope(a,b,sag=.08,r=.022,c=SAND):
    pts=[V(a).lerp(V(b),i/5)-V((0,0,sag*4*i*(5-i)/25)) for i in range(6)]
    mesh.ong([(p,r,r) for p in pts],SON,c,n=4,nap=False)


def ring(x,y,z,r):
    # Phao tròn treo ở lan can, bốn dải sơn trắng
    hoop(x,y,z,r,r*.214,RED,ry=pi/2)
    for i in range(4):
        mesh.vong(r,r*.236,SON,IVORY,T(x,y,z,ry=pi/2)@T(rz=i*pi/2-.193),n=2,m=5,cung=.386)


def box_goods(x,y,z,s,cr=OAK):
    box(x,y,z,s,s,s*.77,cr,.033)
    for k in (-1,1):
        box(x+k*s*.32,y,z+.007,.051,s+.026,s*.78,MAH)
        box(x,y+k*s*.32,z,.025+s,.056,s*.765,WOOD)
    box(x,y,z+s*.77,s*.31,s*.2,.016,IVORY)


def hull(L,B,D,base,trim,rail):
    # Mặt cắt dọc thân theo nửa chiều dài, bề rộng và độ vểnh.
    stations=[(-1,.018,.62),(-.92,.31,.397),(-.77,.63,.203),(-.55,.86,.072),
              (-.27,.98,.012),(0,1,0),(.35,.992,.008),(.64,.936,.06),(.85,.786,.162),(1,.645,.237)]
    if low:
        stations=[stations[i] for i in (0,2,3,5,7,9)]
    layers=[(.29,-1.18),(.77,-.64),(.91,-.073),(.933,.108),(.965,.218),
            (.981,.303),(1,.758),(1,.819),(1,.89),(1.022,.926),(1.022,1),(.914,1),(.914,.78)]
    paint=[OX,RUST,RED,IVORY,trim,base,trim,base,MAH,rail,WOOD,trim]
    if low:
        layers=[layers[i] for i in (0,2,4,6,7,10,11,12)]
        paint=[RUST,IVORY,base,trim,rail,WOOD,MAH]
    def pt(s,st,i):
        u,w,dz=st
        b,k=layers[i]
        # Mép trong lùi vào boong. Không gập lớp sơn ngược xuống mặt đuôi.
        inside = i % len(layers) >= len(layers)-2
        inset = (.17 if u>0 else .075) if inside and abs(u)==1 else 0
        return (s*w*B*b,u*(L*(1-.066*max(-k,0))-inset),D*k+dz*max(k,0))
    def center(st):
        return (0,pt(1,st,-1)[1],D*.78)
    for s in (-1,1):
        for a,b in zip(stations,stations[1:]):
            for i,color in enumerate(paint):
                pts=[pt(s,a,i),pt(s,b,i),pt(s,b,i+1),pt(s,a,i+1)]
                face(pts[::s],color)
            face([pt(s,a,-1),pt(s,b,-1),center(b),center(a)][::s],OAK)
    for st in (stations[0],stations[-1]):
        direction=1 if st[0]<0 else -1
        # Chỉ đóng mặt ngoài tới đỉnh nẹp, sau đó nối nẹp và thành trong.
        for i,color in enumerate(paint[:-2]):
            face([pt(-1,st,i),pt(1,st,i),pt(1,st,i+1),pt(-1,st,i+1)][::direction],color)
        face([pt(-1,st,-3),pt(1,st,-3),pt(1,st,-2),pt(-1,st,-2)][::direction],rail)
        face([pt(-1,st,-2),pt(1,st,-2),pt(1,st,-1),center(st),pt(-1,st,-1)][::direction],paint[-1])
        assert pt(1,st,-3)[2] == pt(1,st,-2)[2]
        assert abs(pt(1,st,-1)[1])+0.07 < L
    for a,b in zip(stations,stations[1:]):
        face([pt(-1,a,0),pt(-1,b,0),pt(1,b,0),pt(1,a,0)],OX)
    if low: return
    # Đệm va và dây néo dọc mạn
    for s in (-1,1):
        for a,b in zip(stations[1:],stations[2:]):
            pole(pt(s,a,6),pt(s,b,6),.045,WOOD)
        for i in (3,4,5,6,7,8):
            a=stations[i]
            u,w,dz=a
            x=s*w*B
            if i in (3,5,7):
                hoop(x*1.03,u*L,D+dz-.441,.298,.079,BLACK,ry=pi/2)
                pole((x*.99,u*L,D+dz+.09),(x*1.03,u*L,D+dz-.25),.027,SAND)
            if i in (3,7):
                lathe(x*.955,u*L,D+dz,[(.092,0),(.079,.184),(.122,.21),(.108,.253)],IRON,7)
        # Mắt thuyền hai bên mũi, áp theo mạn cong.
        if base!=INK:
            a,b=stations[2:4]
            p=V(pt(s,a,5)); q=V(pt(s,b,5))
            mid=p.lerp(q,.44)+V((s*.065,0,D*.216))
            for r,ht,col,delta in ((.512,.208,MAH,0),(.427,.163,IVORY,.018),(.128,.128,BLACK,.036)):
                m=mid+V((s*delta,-delta*1.85,.008))
                axis=(q-p).normalized()
                rim=[m+axis*(r*cos(j*pi/6))+V((0,0,ht*sin(j*pi/6))) for j in range(12)]
                face(rim[::s],col)
    for j in range(-4,5):
        y=-L*.72+.086*abs(j)*L
        pole((j*B*.175,y,D*.78+.011),(j*B*.175,L*.81,D*.78+.011),.014,MAH,4)


def railing(x0,y0,x1,y1,z,n,c=IVORY,height=.67):
    for i in range(n+1):
        u=i/n
        x=x0+(x1-x0)*u; y=y0+(y1-y0)*u
        pole((x,y,z),(x,y,z+height),.032,c)
    for a in (.49,1):
        pole((x0,y0,z+height*a),(x1,y1,z+height*a),.029,c)


def pilothouse(y,z,w,d,h,c,top):
    box(0,y,z,w,d,h,c,.062)
    box(0,y,z+h*.354,w+.08,d+.08,.087,top)
    box(0,y,z+h,w+.47,d+.48,.167,top,.047)
    box(0,y,z+h+.155,w+.29,d+.321,.064,IVORY)
    for s in (-1,1):
        # Kính và khung cửa buồng lái
        for j in range(4):
            x=(j-1.5)*w*.234
            box(x,y+s*(d*.5+.019),z+h*.48,w*.213,.057,h*.422,INK)
            box(x,y+s*(d*.5+.052),z+h*.525,w*.18,.026,h*.33,LIGHT if (j!=1 or s<0) else '#518caa',slot=SANG)
        for j in range(3):
            dy=(j-1)*d*.278
            box(s*(w*.5+.016),y+dy,z+h*.48,.054,d*.253,h*.425,INK)
            box(s*(w*.5+.053),y+dy,z+h*.522,.027,d*.22,h*.337,LIGHT if j!=2 else '#4c8197',slot=SANG)
        if low: continue
        box(s*(w*.5+.049),y,z+h*.42,.123,d*.94,.056,WOOD)
        box(s*(w*.5+.133),y-d*.39,z+h+.16,.24,.32,.206,INK)
        box(s*(w*.5+.139),y-d*.39,z+h+.365,.17,.23,.151,'#fe503b' if s>0 else '#63ffb8',slot=SANG)
        for j in range(4):
            box((j-1.5)*w*.234,y-s*(d*.5+.075),z+h*.71,.029,.028,h*.311,IRON)
        ring(s*(w*.5+.125),y+d*.19,z+.51,.295)


def mast(x,y,z,top,c,span):
    lathe(x,y,z,[(.148,0),(.137,.27),(.083,top-z-.27),(.075,top-z)],c,8)
    for a in (-.87,-.39):
        bar=span*(1 if a<-.5 else .59)
        pole((x-bar,y,top+a),(x+bar,y,top+a),.051,c)
    if low:return
    for s in (-1,1):
        pole((x,y,top-1.49),(x+s*span*.79,y,top-.87),.03,c)
        rope((x+s*span*.99,y,top-.87),(x+s*span*.59,y,top-.39),.048,.018)
    for dz in (.08,.229,.36):
        lathe(x,y,z+dz,[(.156,0),(.156,.055)],INK,8)
    lathe(x,y,top-.18,[(.13,0),(.16,.14),(.136,.24)],IRON,8)

def fishing():
    hull(7.35,2.04,1.57,'#148782',IVORY,RED)
    pilothouse(1.56,1.22,2.82,2.87,2.09,'#e8d6a5',RED)
    box(0,1.58,3.55,2.67,2.43,.26,TEAL,.064)
    mast(0,.85,3.78,7.07,IVORY,1.22)
    lathe(.91,2.39,3.75,[(.174,0),(.17,.83),(.224,.91),(.214,1.01)],IRON)
    for s in (-1,1):
        pole((s*1.49,3.94,1.36),(s*1.33,4.46,4.18),.091,TEAL)
        pole((s*1.46,5.83,1.37),(s*1.33,4.46,4.18),.059,IVORY)
        rope((0,.85,6.86),(s*1.33,4.46,4.18),.19,.024)
        rope((0,.85,6.8),(s*1.15,-4.96,1.79),.129,.022)
        if low: continue
        railing(s*1.72,-3.8,s*1.94,-.7,1.59,4)
        railing(s*1.855,2.8,s*1.47,5.78,1.6,4)
        rope((s*1.32,4.51,4.11),(s*1.46,5.91,1.67),.158,.029,INK)
        for j in range(6):
            mesh.cau(.123,.123,.141,SON,YELLOW if j%2 else RED,T(s*1.87,3.38+j*.268,1.62),u=7,v=4)
        for j in range(3):
            x=s*(.49+.383*j)
            lathe(x,4.43,3.837,[(.161,0),(.143,.192),(.068,.284)],INK,7)
            mesh.cau(.101,.101,.124,SANG,'#ffedac',T(x,4.43,3.82),u=6,v=4)
    pole((-1.58,4.46,4.18),(1.58,4.46,4.18),.115,RED)
    box(0,-1.94,1.23,2.36,2.72,.38,SEA,.08)
    box(0,-1.94,1.61,2.49,2.83,.16,'#71b8a6',.046)
    box(0,-5.11,1.37,1.79,1.39,.45,TEAL)
    if low:return
    # Nắp hầm cá, tời thu lưới, cuộn dây và lưới phao.
    for i in range(3):
        box(0,-3.03+i*1.076,1.766,2.41,.078,.037,IVORY)
    for s in (-1,1):
        box(.72*s,-5.08,1.78,.108,.68,.621,RED)
        for i in range(3):
            box_goods(.55*s,3.89+i*.862,1.264,.785,WOOD)
    pole((-.812,-5.06,2.137),(.812,-5.06,2.137),.227,IRON,10)
    for j in range(6):
        hoop((j-2.5)*.137,-5.06,2.137,.235,.059,SAND,ry=pi/2)
    mesh.cau(.876,.774,.456,SON,'#588662',T(0,5.19,2.312),u=11,v=5)
    for j in (-1,0,1):
        hoop(.34*j,5.19,2.312,.632,.032,'#ddc982',ry=pi/2)
    for s in (-1,1):
        for j in range(4):
            mesh.cau(.111,.111,.119,SON,RED if j%2 else SAND,T(s*.65,4.78+j*.255,2.526),u=6,v=3)
    for j in range(5):
        box(0,.83,4.33+j*.214,.91,.078,.057,RED)
    for x in (-.451,.451):
        pole((x,.83,3.76),(x,.83,5.34),.039,IRON)
    # Dải vải báo gió
    for i in range(3):
        face([(i*.4,.85,6.75-i*.085),((i+1)*.4,.85,6.665-i*.085),
              ((i+1)*.4,.85,6.376-i*.047),(i*.4,.85,6.423-i*.047)],RED if i%2==0 else YELLOW)


def merchant():
    hull(10.64,2.73,2.32,INK,'#f1b641',IVORY)
    box(0,2.96,1.812,4.39,5.51,2,IVORY,.114)
    box(0,2.96,3.804,4.713,5.89,.193,SEA,.05)
    pilothouse(1.83,3.995,3.853,2.838,1.785,'#ecd09a',SEA)
    mast(0,1.93,6,8.19,IRON,1.33)
    # Ống khói và cặp ống thông gió.
    lathe(0,4.608,3.954,[(.846,0),(.791,.39),(.768,3.22)],RUST,14)
    for z,r,c in ((4.27,.812,INK),(5.95,.811,YELLOW),(6.29,.802,IVORY),(6.65,.824,INK),(7.04,.855,BLACK)):
        lathe(0,4.608,z,[(r,0),(r,.351)],c,14)
    for s in (-1,1):
        pole((s*1.484,4.44,3.93),(s*1.484,4.44,5.047),.174,IVORY,8)
        mesh.tien([(.19,0),(.297,.273),(.316,.406)],SON,IVORY,T(s*1.484,4.59,5.037,rx=pi/2),n=9)
        mesh.tien([(.253,0),(.253,.031)],SON,OX,T(s*1.484,4.181,5.037,rx=pi/2),n=9)
        pole((s*1.71,-2.311,2.002),(s*1.162,-5.92,5.287),.112,YELLOW)
        rope((s*1.162,-5.92,5.287),(0,-2.151,7.799),.054,.035)
        pole((s*1.162,-5.92,5.287),(s*1.162,-5.92,3.006),.032,IRON)
        if low:continue
        for j in range(5):
            q=T(s*2.204,.903+j*1.038,3.139,ry=s*pi/2)
            mesh.tien([(.251,0),(.225,.065)],SON,IRON,q,n=10)
            mesh.tien([(.164,.071),(.164,.084)],SANG,LIGHT,q,n=10)
        for j in range(8):
            q=T(2.715*s,-3.52+j*.982,1.208,ry=s*pi/2)
            mesh.tien([(.148,0),(.148,.061)],SON,'#ac7851',q,n=8)
            mesh.tien([(.101,.061),(.101,.071)],SON,BLACK,q,n=8)
        railing(s*2.308,3.451,s*2.308,5.717,4,4)
        railing(s*2.416,-5.533,s*2.644,-2.91,2.359,3)
        railing(s*2.644,-2.91,s*2.644,3.979,2.321,7)
        railing(s*2.644,3.979,s*2.2,7.9,2.351,4)
        # Xuồng cứu sinh hai mạn
        for y in (3.627,5.34):
            pole((s*2.175,y,3.914),(s*2.736,y,4.739),.053,IVORY)
            pole((s*2.736,y,4.739),(s*2.736,y,3.605),.028,SAND)
        mesh.cau(.439,1.602,.347,SON,'#e95823',T(s*2.615,4.488,3.925),u=10,v=5)
        mesh.cau(.417,1.486,.14,SON,IVORY,T(s*2.615,4.488,4.092),u=10,v=4)
        for j in range(3):
            box_goods(s*.719,6.41+j*1.182,1.849,1.115)
        ring(2.693*s,1.35,2.808,.36)
    mast(0,-2.151,1.84,7.814,YELLOW,1.69)
    for y in (-4.239,-6.864):
        box(0,y,1.838,3.339,2.176,.867,'#93432b',.079)
        box(0,y,2.692,3.427,2.279,.187,'#bc7545',.047)
        if not low:
            for j in range(5):
                box(0,y+(j-2)*.449,2.881,3.22,.061,.041,IRON)
    if low:return
    for x in (-1.502,1.502):
        box(x,-1.003,1.822,.731,1.331,.69,TEAL)
    for y in (-8.612,9.871):
        for x in (-1,1):
            lathe(x,y,2.126,[(.187,0),(.189,.411),(.297,.481),(.296,.561)],IRON,8)
    for i in range(6):
        box(0,9.47+i*.089,1.813+i*.056,1.32,.082,.042,IVORY)


def junk():
    hull(8.113,1.981,1.497,'#a14a28','#40b7b5','#c33320')
    mast(0,-2.329,1.17,9.556,OAK,.961)
    mast(0,5.417,1.32,5.821,MAH,.685)
    # Buồm nâu bó bớt khi có giông, uốn cong theo nẹp tre.
    def sail(y,z,h,w):
        def p(i,j):
            u,v=i/5,j/5
            return (.11+.52*sin(pi*u)*(.75+.25*v)+u*.83,
                    y+.37*v+u*w*(1-.27*v),z+v*h+u*(.28+.69*v)+.134*sin(pi*u))
        for j in range(5):
            for i in range(5):
                face([p(i,j),p(i+1,j),p(i+1,j+1),p(i,j+1)],
                     ['#ad4b24','#cf652a','#de813c','#eea04d','#db7533'][j])
        for j in range(6):
            if low and j not in (0,5): continue
            mesh.ong([(p(i,j),.048,.049) for i in range(6)],SON,MAH,n=5,nap=False)
        for i in (0,5):
            pole(p(i,0),p(i,5),.047,SAND)
        if not low:
            rope(p(5,0),(-.87,y+w+.46,1.63),.108,.027)
            rope((0,y,z+h+1.221),p(5,5),.109)
    sail(-2.329,4.084,3.964,4.87)
    sail(5.417,2.869,1.671,1.783)
    # Cánh buồm tam giác phía mũi
    pole((0,-6.03,1.74),(0,-9.168,2.603),.103,MAH)
    pole((0,-9.16,2.615),(0,-2.329,9.31),.042,SAND)
    face([(0,-8.558,2.808),(.346,-3.03,3.268),(.077,-2.76,8.396)],'#f0b768')
    for s in (-1,1):
        rope((0,-2.329,9.304),(s*1.951,.314,1.55),.083,.032)
        rope((0,-2.329,9.12),(s*1.318,-5.727,1.69),.056,.027)
        rope((0,5.417,5.79),(s*1.528,6.778,1.661),.101)
    rope((0,-2.329,9.28),(0,5.417,5.644),.449)
    box(0,2,1.188,2.74,4.561,.41,MAH)
    # Mui nan, từng lát mây có sắc độ khác nhau.
    for j in range(9):
        y=.115+j*.483
        def rib(i,k):
            a=pi*i/10
            return (1.449*cos(a),k,1.624+1.497*sin(a))
        for i in range(10):
            face([rib(i,y),rib(i+1,y),rib(i+1,y+.483),rib(i,y+.483)],SAND if j%2 else '#c8954b')
        if not low and j%2==0:
            mesh.ong([(rib(i,y),.048,.048) for i in range(11)],SON,MAH,n=5,nap=False)
    box(0,3.653,1.597,2.251,.12,.937,MAH)
    box(0,3.573,1.814,1.319,.07,.407,LIGHT,slot=SANG)
    if low:return
    for s in (-1,1):
        pole((s*1.447,.105,1.646),(s*1.447,4.499,1.646),.069,MAH)
        for j in range(3):
            box_goods(s*.47,-3.071-j*.904,1.204,.85)
        for j in range(5):
            mesh.cau(.186,.186,.191,SON,RED if j%2 else YELLOW,T(s*1.74,-1.853+j*.405,1.622),u=7,v=4)
        pole((s*1.687,3.742,1.79),(s*2.23,7.98,.607),.073,WOOD)
        pole((s*2.23,7.98,.607),(s*2.303,8.729,.397),.124,MAH)
        ring(s*1.963,2.108,1.914,.293)
    for i in range(4):
        hoop(0,-5.828,1.437+i*.093,.44,.063,SAND)
    for y in (-2.329,5.417):
        lathe(0,y,2.432,[(.085,0),(.157,.098),(.157,.329),(.081,.434)],'#ff9528',8,SANG)
    for i in range(3):
        box(0,6.584+i*.376,1.168,2.18,.312,.123,WOOD)


bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
scene.view_settings.view_transform='Standard'
bpy.context.preferences.filepaths.save_version=0
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        space=area.spaces.active
        space.shading.type='SOLID'
        space.shading.color_type='VERTEX'
        space.shading.show_cavity=True
        space.overlay.show_overlays=False
        space.region_3d.view_rotation=V((-.94,1,-.48)).to_track_quat('-Z','Y')
        space.region_3d.view_location=(0,0,3)
        space.region_3d.view_distance=25

for name,fn in [('TauCa',fishing),('TauBuon',merchant),('GheChai',junk)]:
    for low in [False,True]:
        mesh=Hinh(name)
        fn()
        obj=mesh.xong(name+('_Xa' if low else '_Gan'),38)
        print(obj.name,sum(len(p.vertices)-2 for p in obj.data.polygons),list(s.name for s in obj.material_slots))
        if low: obj.hide_set(True)
    bpy.ops.wm.save_as_mainfile(filepath=str(SRC/(name+'.blend')),copy=True,compress=True)
    for obj in scene.objects: obj.hide_set(False)
    # Dùng chung hai vật liệu của trạm, giữ nguyên GUID sau lần xuất đầu.
    meta=OUT/(name+'.fbx.meta')
    if not meta.exists():
        import uuid
        ref=(OUT.parent.parent/'Models/Tram48860.fbx.meta').read_text(encoding='utf8')
        head,rest=ref.split('  externalObjects:\n')
        sections,tail=rest.split('  materials:\n',1)
        sections=''.join('  - first:'+e for e in sections.split('  - first:') if 'name: T_NetSon\n' in e or 'name: SANG\n' in e)
        meta.write_text(head.replace('336b82d5cc298ff46a269957ff28bf75',uuid.uuid4().hex)+'  externalObjects:\n'+sections+'  materials:\n'+tail,encoding='utf8')
    bpy.ops.export_scene.fbx(filepath=str(OUT/(name+'.fbx')),object_types={'MESH'},apply_scale_options='FBX_SCALE_ALL',
                             mesh_smooth_type='OFF',colors_type='LINEAR',bake_anim=False,add_leaf_bones=False)
    for obj in list(scene.objects):
        data=obj.data
        bpy.data.objects.remove(obj,do_unlink=True)
        bpy.data.meshes.remove(data)
