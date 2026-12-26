"""Nội thất trạm. Hệ trục Blender, Z hướng lên, mặt máy nhìn về -Y."""
from math import pi, sin, cos, hypot, acos, atan2
from hinh import T, V, SON, GIAY, DONG, SANG

INK, COAL, IRON, GOLD = '#17282e','#20242b','#517076','#ffca72'
OIL, JADE, GREEN, RED = '#123f42','#24756b','#469587','#c13d2d'
OAK, WALNUT, RIM, IVORY = '#a26037','#60372a','#d79454','#fff1cc'


def box(h, m, w, d, height, color, bevel=0, slot=SON):
    h.hop(w,d,height,slot,color,m,vat=bevel)


def band(h, m, w, height, color, slot=SON):
    # Vạch in, không cần tạo thành một hình hộp riêng.
    x,z=w/2,height/2
    h.tam([(-x,0,-z),(x,0,-z),(x,0,z),(-x,0,z)],slot,color,m)


def front(h, m, profile, color, n=12, slot=SON):
    h.tien(profile,slot,color,m@T(rx=pi/2),n=n,toi=.08)


def disc(h,m,r,d,color,n=10,slot=SON):
    front(h,m,[(r,0),(r,d)],color,n,slot)


def line(h,points,r,c,n=6,slot=SON):
    h.ong([(p,r,r) for p in points],slot,c,n=n,nap=False)


def mark(h,m,txt,size,color,slot=SON):
    h.chu(txt,size,slot,color,m@T(rx=pi/2),day=0,tran=0)


def dial(h,m,r,angle,label='',wide=False):
    # Ống viền hai bậc, mặt số lùi vào trong, kim và chốt trục nổi.
    front(h,m,[(r,0),(r,.17*r),(.93*r,.25*r),(.82*r,.25*r),(.80*r,.16*r)],GOLD,20,DONG)
    h.tam([(.81*r*cos(j*pi/10),-.178*r,.81*r*sin(j*pi/10)) for j in range(20)],SANG,IVORY,m)
    p=m@T(0,-.20*r)
    sweep=2.15 if wide else 1.16
    for j in range(13):
        q=p@T(ry=sweep*(j-6)/6)
        band(h,q@T(0,0,.642*r),r*(.055 if j%3==0 else .03),
             r*(.22 if j%3==0 else .115),RED if j>=10 else COAL)
    if label:
        mark(h,p@T(0,0,-.34*r),label,r*.26,INK)
    band(h,p@T(0,-.018*r,0,ry=angle)@T(0,0,.247*r),.05*r,.77*r,RED)
    disc(h,p@T(0,-.021*r),.102*r,.051*r,COAL,8)


def bolt(h,m,r=.025):
    disc(h,m,r,.015,GOLD,6)


def dai_dien(h):
    # Tủ áp sát vách hậu. Gốc BanDien dùng chung mốc với MayPhat.
    m=T(3.55,2.66,.013)
    box(h,m,1.59,.58,.12,INK,.025)
    box(h,m@T(0,0,.12),1.51,.51,2.11,OIL,.047)
    box(h,m@T(0,0,2.22),1.57,.56,.087,WALNUT)
    box(h,m@T(0,-.268,2.212),1.53,.036,.032,GOLD)
    p=m@T(0,-.27)
    for x in (-.708,.708):
        box(h,p@T(x,0,.19),.046,.06,1.96,GREEN)
    box(h,p@T(0,0,1.25),1.34,.048,.86,'#51736f')
    box(h,p@T(0,0,.65),1.34,.048,.569,'#325557')
    for j,(letter,c) in enumerate((('V','#66fca3'),('A','#ffcb54'),('Hz','#ff6543'))):
        x=(j-1)*.432
        dial(h,p@T(x,-.025,1.82),.184,(.58,.24,-.12)[j],letter)
        disc(h,p@T(x,-.03,1.49),.082,.032,INK)
        disc(h,p@T(x,-.062,1.49),.063,.019,GOLD)
        front(h,p@T(x,-.083,1.49),[(.047,0),(.041,.034),(.024,.047)],c,10,SANG)
        box(h,p@T(x,-.033,1.295),.224,.036,.082,WALNUT)
        mark(h,p@T(x,-.056,1.336),('I','II','III')[j],.047,IVORY)
        a=p@T(x,-.036,.718)
        box(h,a,.283,.057,.427,COAL)
        for s in (-1,1):
            for z in (.067,.36):
                disc(h,a@T(.084*s,-.03,z),.036,.037,IVORY,8)
                disc(h,a@T(.084*s,-.067,z),.022,.029,GOLD,6)
            box(h,a@T(.084*s,-.097,.066,rx=.53),.033,.03,.331,GOLD)
        box(h,a@T(0,-.251,.303),.267,.069,.082,RED,.015)
        for i in range(4):
            box(h,p@T(x,-.021,.235+i*.08),.305,.048,.041,COAL)
            box(h,p@T(x,-.048,.268+i*.08,rx=.45),.315,.047,.02,IRON)
    for x in (-.628,.628):
        for z in (.707,1.168,1.308,2.045):
            bolt(h,p@T(x,-.024,z))
    # Đường dây trong ống thép men theo tường.
    for x in (2.99,3.22):
        line(h,[(x,2.77,2.245),(x,2.77,2.48),(x+.11,2.77,2.59),
                (4.34,2.77,2.59),(4.44,2.77,2.49),(4.44,2.77,1.1)] if x==2.99 else
             [(x,2.77,2.245),(x,2.77,2.34),(x+.11,2.77,2.45),
              (4.19,2.77,2.45),(4.28,2.77,2.36),(4.28,2.77,1.1)],.032,IRON)
    box(h,T(4.36,2.77,1.03),.34,.19,.36,OIL,.03)
    box(h,T(4.36,2.656,1.09),.226,.044,.23,IRON)


def flywheel(h):
    # Tâm bánh theo BanhDa, bán kính chừa khoảng hở trên bệ.
    q=T(rx=pi/2)
    h.vong(.812,.097,SON,'#8c2a21',q,n=32,m=6)
    h.vong(.81,.054,SON,'#dd5032',q@T(0,0,.071),n=32,m=5)
    h.vong(.873,.016,SON,GOLD,q@T(0,0,.077),n=32,m=4)
    for i in range(6):
        m=T(ry=pi/2+i*pi/3)
        h.tien([(.102,.15),(.065,.29),(.051,.62),(.092,.789)],SON,RED,m,n=6,bet=.83,nap=False)
        bolt(h,m@T(0,-.115,.813),.031)
    front(h,T(0,.124),[(.177,0),(.204,.05),(.196,.224),(.174,.266)],RED,16)
    disc(h,T(0,-.14),.147,.033,GOLD,14)
    disc(h,T(0,-.169),.103,.062,INK,8)
    disc(h,T(0,-.226),.055,.023,IRON,8)
    for i in range(6):
        bolt(h,T(0,-.173,ry=i*pi/3)@T(0,0,.125),.014)
    disc(h,T(.6,0,0),.042,.224,IRON)
    front(h,T(.6,-.145,0),[(.071,0),(.057,.053),(.075,.244),(.061,.286)],OAK,10)
    disc(h,T(.6,-.431),.038,.021,GOLD,8)


def courroie(h):
    # Dây đai theo hai tiếp tuyến ngoài của puli, có độ dày ở cả đoạn ôm.
    x,dz=2.,.78-1.142
    r1,r2=.451,.267
    a=atan2(dz,x)
    b=acos((r1-r2)/hypot(x,dz))
    loops=[]
    for cx,cz,r,start,arc in [(0,1.142,r1,a+b,2*pi-2*b),(x,.78,r2,a-b,2*b)]:
        for j in range(13):
            t=start+arc*j/12
            loops.append([(cx+(r+u)*cos(t),y,cz+(r+u)*sin(t))
                          for u,y in ((0,-.833),(.032,-.833),(.032,-.699),(0,-.699))])
    for f,g in zip(loops,loops[1:]+loops[:1]):
        for j in range(4):
            k=(j+1)%4
            h.tam([f[j],f[k],g[k],g[j]],SON,'#442d25' if j==1 else '#241f1c')


def engine(h):
    # Bệ, chân bắt bu lông và thân gang tráng men.
    box(h,T(.695,0,.012),3.78,2.54,.153,'#938677',.04)
    box(h,T(.695,0,.165),3.71,2.47,.042,'#bdafa0')
    for x in (-.83,.83,1.61,2.39):
        box(h,T(x,0,.207),.158,1.82,.079,INK)
        for y in (-.791,.79):
            h.tien([(.053,0),(.053,.045)],SON,'#cca45a',T(x,y,.286),n=6)
    box(h,T(0,.12,.283),1.78,1.34,.172,OIL,.047)
    box(h,T(0,.12,.453),1.46,1.23,1.016,JADE,.133)
    box(h,T(0,.12,1.446),1.41,1.25,.115,OIL)
    # Nắp hông, gân tăng cứng và áp kế.
    for s in (-1,1):
        m=T(s*.734,.09,.554,rz=s*pi/2)
        box(h,m,.875,.055,.79,OIL)
        box(h,m@T(0,-.036,.057),.78,.04,.677,GREEN)
        for j in range(5):
            box(h,m@T(-.256+j*.128,-.067,.138),.041,.07,.508,JADE)
        for x in (-.381,.381):
            for z in (.079,.708):
                bolt(h,m@T(x,-.052,z),.029)
    h.tien([(.53,1.557),(.52,1.653),(.427,1.684),(.427,2.164),(.515,2.195),(.51,2.26),(.36,2.37),(.185,2.397)],SON,OIL,T(0,.18),n=16)
    for i in range(5):
        z=1.683+i*.097
        h.tien([(.435,z),(.511,z+.026),(.516,z+.052),(.435,z+.072)],SON,GREEN,T(0,.18),n=14,nap=False)
    for z in (1.582,2.2):
        h.tien([(.536,z),(.536,z+.036)],DONG,GOLD,T(0,.18),n=16,nap=False)
    for s in (-1,1):
        h.tien([(.046,1.535),(.046,2.287),(.068,2.307),(.066,2.36)],SON,IRON,T(s*.447,-.117),n=7)
        for z in (1.579,2.196):
            h.tien([(.071,z),(.071,z+.075)],DONG,GOLD,T(s*.447,-.117),n=6)
    line(h,[(-.4,.17,1.984),(-.73,.17,1.984),(-.85,.09,2.084),(-.85,-.097,2.19)],.042,GOLD,7,DONG)
    dial(h,T(-.85,-.09,2.202),.178,-.48,'P')
    # Ống xả khớp trục ống khói trên mái tại (-5.30,11.20).
    line(h,[(.4,.22,2.018),(.979,.22,2.018),(1.17,.31,2.09),(1.3,.6,2.38),(1.3,.6,3.39)],.095,'#bd6d3d',10,DONG)
    for z in (2.42,2.99,3.31):
        h.tien([(.122,z),(.122,z+.078)],SON,IRON,T(1.3,.6),n=10)
    h.tien([(.225,3.323),(.23,3.365)],SON,COAL,T(1.3,.6),n=12)
    line(h,[(.585,-.08,1.295),(.907,-.08,1.295),(1.02,-.08,1.415),
            (1.02,-.08,1.786),(.907,-.08,1.903),(.42,-.08,1.903)],.045,'#ed9350',7,DONG)
    disc(h,T(1.02,-.055,1.615),.067,.457,GOLD,8,DONG)
    h.vong(.207,.028,SON,RED,T(1.02,-.51,1.615,rx=pi/2),n=16,m=5)
    for i in range(2):
        box(h,T(1.02,-.51,1.615,ry=pi*i/2)@T(0,0,-.21),.033,.028,.42,RED)
    bolt(h,T(1.02,-.512,1.615),.048)
    # Máy phát có cánh tản nhiệt dọc và hộp đấu dây
    box(h,T(2,0,.283),.975,1.34,.11,IRON)
    front(h,T(2,.63,.78),[(.363,0),(.435,.083),(.435,1.068),(.368,1.148)],'#d18d32',18)
    for i in range(-6,7):
        box(h,T(2,.045,.78,ry=i*pi/9)@T(0,0,.42),.044,.886,.067,'#f3b946')
    for y in (-.417,.48):
        disc(h,T(2,y,.78),.463,.06,OIL,18)
    for i in range(10):
        m=T(2,-.52,.78,ry=i*pi/5)
        band(h,m@T(0,0,.288),.049,.08,COAL)
        bolt(h,m@T(0,0,.357),.022)
    box(h,T(2,.12,1.226),.423,.36,.181,JADE,.029)
    box(h,T(2,.12,1.406),.465,.394,.04,OIL)
    line(h,[(1.79,.12,1.32),(1.57,.14,1.32),(1.425,.16,1.21),(1.345,.16,.475),(1.25,.16,.374),(.78,.16,.374)],.031,COAL)
    for x,z,r in ((0,1.142,.451),(2,.78,.267)):
        disc(h,T(x,-.453,z),.085,.569,IRON)
        disc(h,T(x,-.674,z),r,.184,RED if x else INK,24)
        disc(h,T(x,-.86,z),r*.772,.037,OIL,16)
        disc(h,T(x,-.895,z),.131,.047,GOLD,10,DONG)
    courroie(h)


def radio(h,m):
    # Vỏ gỗ viền đồng, máy thu men xanh với hai đồng hồ và thước dò sóng.
    for x in (-.51,.51):
        box(h,m@T(x,0),.164,.446,.055,COAL)
    box(h,m@T(0,0,.052),1.366,.565,.824,WALNUT,.055)
    box(h,m@T(0,-.039,.07),1.264,.556,.782,JADE,.043)
    p=m@T(0,-.319)
    box(h,p@T(0,0,.109),1.181,.022,.702,OIL)
    for s in (-1,1):
        box(h,p@T(.596*s,-.015,.119),.018,.014,.678,GOLD)
        for z in (.113,.8):
            bolt(h,p@T(s*.551,-.013,z),.018)
        box(h,m@T(s*.268,0,.872),.114,.137,.055,GOLD)
        box(h,m@T(s*.268,0,.926),.059,.09,.082,WALNUT)
    box(h,m@T(0,0,.993),.619,.106,.061,OAK)
    for z in (.104,.811):
        box(h,p@T(0,-.014,z),1.169,.015,.014,GOLD)
    dial(h,p@T(-.338,-.016,.622),.153,-.34,'V')
    dial(h,p@T(.036,-.016,.622),.153,.47,'A')
    box(h,p@T(-.152,-.018,.353),.704,.023,.091,GOLD)
    band(h,p@T(-.152,-.034,.398),.661,.063,IVORY,SANG)
    for i in range(27):
        band(h,p@T(-.458+i*.0235,-.039,.401),.006,.046 if i%5==0 else .023,COAL)
    band(h,p@T(-.219,-.042,.398),.011,.064,RED)
    for i in range(4):
        x=-.431+.181*i
        r=.078 if i in (0,3) else .057
        disc(h,p@T(x,-.016,.229),r,.026,GOLD,12)
        front(h,p@T(x,-.038,.229),[(.86*r,0),(.86*r,.046),(.7*r,.062)],COAL)
        band(h,p@T(x,-.104,.229,ry=-.5+i*.35)@T(0,0,r*.41),.009,r*.52,IVORY)
    box(h,p@T(.387,-.018,.177),.292,.021,.403,COAL)
    for i in range(8):
        box(h,p@T(.385,-.034,.198+i*.049),.27,.021,.017,'#639082')
    disc(h,p@T(.391,-.026,.689),.06,.032,GOLD)
    disc(h,p@T(.391,-.059,.689),.035,.018,'#ff6836',10,SANG)
    for s in (-1,1):
        box(h,p@T(.65*s,-.055,.228),.035,.049,.464,GOLD)
        for z in (.212,.676):
            box(h,p@T(.65*s,.004,z),.044,.156,.042,IRON)


def banc(h,m):
    # Ca trực, các chân và gối tủ cùng cao độ mặt sàn.
    box(h,m@T(0,0,.801),3.51,1.13,.057,WALNUT)
    box(h,m@T(0,0,.857),3.59,1.18,.093,OAK)
    box(h,m@T(0,-.59,.879),3.54,.015,.024,RIM)
    for s in (-1,1):
        b=m@T(1.372*s)
        box(h,b,.653,1.035,.098,WALNUT)
        box(h,b@T(0,0,.098),.617,.977,.704,'#6c3c27',.035)
        for j in range(3):
            d=b@T(0,-.5,.127+j*.219)
            box(h,d,.538,.057,.199,'#b07243')
            box(h,d@T(0,-.031,.03),.47,.019,.138,OAK)
            box(h,d@T(0,-.046,.068),.183,.014,.066,WALNUT)
            for x in (-.071,.071):
                disc(h,d@T(x,-.054,.102),.023,.038,GOLD,8,DONG)
            box(h,d@T(0,-.097,.096),.158,.024,.024,GOLD)
    box(h,m@T(0,.413,.25),2.13,.082,.551,WALNUT)
    # Ghế đệm, chân loe, đai gác chân
    p=m@T(0,-1.03)
    for x in (-1,1):
        for y in (-1,1):
            line(h,[p@V((x*.207,y*.207,.002)),p@V((x*.144,y*.144,.475))],.036,OAK)
    h.vong(.257,.017,SON,'#bb804a',p@T(0,0,.169),n=16,m=4)
    h.tien([(.272,.444),(.32,.475),(.316,.527)],SON,WALNUT,p,n=16)
    h.tien([(.306,.527),(.319,.548),(.295,.603),(.246,.621)],SON,'#256459',p,n=16)
    h.tien([(.321,.54),(.321,.552)],SON,RIM,p,n=16,nap=False)


def phu_kien(h,p):
    # Tai nghe đặt trên giá riêng, dây cắm chạy về phía sau máy.
    q=p@T(-1.397,.031)
    h.tien([(.164,0),(.148,.033),(.044,.064),(.025,.419),(.061,.44)],DONG,GOLD,q,n=10)
    box(h,q@T(0,0,.432),.172,.076,.044,WALNUT)
    h.vong(.192,.021,SON,COAL,q@T(0,0,.306,rx=pi/2),n=14,m=5,cung=pi)
    for s in (-1,1):
        box(h,q@T(s*.192,0,.166),.029,.042,.148,GOLD)
        front(h,q@T(s*.148,0,.163,rz=s*pi/2),[(.085,0),(.101,.019),(.098,.066),(.064,.093)],COAL)
        disc(h,q@T(s*.231,0,.163,rz=s*pi/2),.05,.016,GOLD,8,DONG)
    line(h,[q@V((x,y,z)) for x,y,z in ((.202,0,.143),(.21,-.083,.029),(.302,-.25,.016),
                                       (.45,-.273,.016),(.561,-.16,.025),(.608,-.12,.168))],.012,COAL,5)
    # Khóa Morse đế gỗ ở giữa bàn.
    k=p@T(.304,-.278)
    box(h,k,.348,.196,.035,WALNUT)
    box(h,k@T(0,0,.035),.307,.15,.017,GOLD)
    for x in (-.095,.064):
        box(h,k@T(x,0,.052),.038,.068,.059,IRON)
    box(h,k@T(0,0,.11,ry=.08),.267,.036,.024,GOLD)
    h.tien([(.023,.119),(.024,.154),(.049,.164),(.047,.187)],SON,COAL,k@T(-.104),n=10)
    # Nhật ký mở, hai trang, cột số đo và bút.
    a=p@T(1.046,-.193,rz=-.073)
    box(h,a,.793,.502,.021,WALNUT)
    for s in (-1,1):
        b=a@T(s*.191,0,.021)
        box(h,b,.367,.468,.033,IVORY,slot=GIAY)
        for i in range(8):
            box(h,b@T(0,.158-.046*i,.033),.31,.004,.002,'#75918c')
        box(h,b@T(-.076,0,.033),.004,.374,.0035,RED)
        for i in range(5):
            box(h,b@T(.016,.089-.046*i,.035),.131+.022*((i+1)%3),.009,.002,IRON)
    box(h,a@T(.291,-.031,.061,rz=-.23),.016,.316,.017,'#982e23')
    # Đèn bàn chao xanh, khớp đồng.
    l=p@T(1.371,.302)
    h.tien([(.174,0),(.178,.022),(.148,.05),(.079,.067),(.047,.103)],DONG,GOLD,l,n=14)
    for s in (-1,1):
        line(h,[l@V((s*x,y,z)) for x,y,z in ((.02,0,.06),(.066,0,.155),(.066,0,.332),
                                                (.197,0,.38),(.22,0,.451))],.017,GOLD,7,DONG)
        disc(h,l@T(.216*s,.024,.459),.035,.069,GOLD,8,DONG)
    lamp=l@T(0,.002,.458,ry=pi/2)
    h.ong([((0,0,z),r,r) for z,r in ((-.203,.115),(-.176,.155),(.176,.155),(.203,.115))],
          SON,JADE,lamp,n=12,phang=True)
    box(h,l@T(0,-.029,.341),.394,.303,.026,GOLD)
    box(h,l@T(0,-.034,.32),.351,.248,.022,'#ffdd8d',slot=SANG)


def ban_do(h,m):
    # Bản đồ theo dõi bão: tránh mép cửa bên phải, không để máy che lưới.
    box(h,m,2.244,.072,1.246,WALNUT,.026)
    p=m@T(0,-.045,.055)
    box(h,p,2.136,.034,1.136,'#b9dad0',slot='VC')
    for j in range(11):
        band(h,p@T((j-5)*.189,-.019,.565),.004,1.09,'#709595')
    for j in range(6):
        band(h,p@T(0,-.0205,.098+j*.187),2.081,.004,'#709595')
    # Dải bờ và cụm đảo minh họa, ký hiệu tâm, đường đi của bão.
    coast=[(-.671,1.11),(-.796,.948),(-.728,.876),(-.622,.734),(-.534,.609),
           (-.517,.464),(-.655,.334),(-.86,.29),(-.914,.123),(-1.043,.098)]
    for (x,z),(u,v) in zip(coast,coast[1:]):
        h.tam([(-1.05,-.022,v),(u,-.022,v),(x,-.022,z),(-1.05,-.022,z)],'VC','#d5b16f',p)
    for x,z,rx,rz in ((-.309,.973,.13,.081),(.838,.18,.064,.102),(.914,.422,.052,.123),
                       (-.19,.603,.036,.016),(-.124,.58,.018,.01),(.079,.241,.033,.017),(.13,.19,.022,.009)):
        h.cau(rx,.008,rz,'VC','#d1a35d',p@T(x,-.029,z),u=7,v=3,toi=0)
    for i in range(3):
        h.vong(.102+.106*i,.007,'VC','#a76043',p@T(.182,-.037,.619,rx=pi/2),n=22,m=3)
    for j in range(7):
        disc(h,p@T(.183+.108*j,-.048,.618-.026*j-.007*j*j),.021,.005,RED,7)
    q=p@T(.866,-.029,.929)
    for j in range(8):
        r=.133 if j%2==0 else .077
        h.tam([(-.023,0,0),(.023,0,0),(0,0,r)],'VC',OIL if j%2==0 else RED,q@T(0,-.003*(j%2),0,ry=j*pi/4))
    for s in (-1,1):
        for z in (.027,1.212):
            bolt(h,m@T(s*1.069,-.041,z),.015)


def truc(h):
    # Giữ thứ tự material cũ của mesh Tram cho các cảnh Unity đã lưu.
    assert h.slot == ['T_Go',SON,'KINH']
    h.slot.extend([DONG,SANG,GIAY,'VC'])
    m=T(3.16,2.789,.362)
    banc(h,m)
    p=m@T(0,0,.95)
    radio(h,p@T(-.369,.171))
    phu_kien(h,p)
    ban_do(h,T(3.155,3.699,2.224))
    # Mảng lam ốp gỗ đứng, chỉ ở dưới bậu cửa.
    for j in range(29):
        box(h,T(-2.048+j*.308,3.65,.38),.021,.036,.852,WALNUT)
    box(h,T(2.3,3.613,.377),8.78,.078,.122,WALNUT)
    box(h,T(2.3,3.635,3.528),8.76,.052,.061,WALNUT)


def barometer(h):
    # Gốc xoay của kim khí áp và kịch bản sửa trạm không đổi.
    # Unity lập thứ tự submesh theo mặt đầu tiên của mỗi material.
    box(h,T(0,-.014,-1.033),.538,.095,1.494,WALNUT,.032)
    box(h,T(0,-.074,-.972),.388,.042,1.103,OAK)
    for z in (-1.047,-.982):
        box(h,T(0,-.077,z),.594,.119,.055,WALNUT)
    q=T(0,-.083)
    front(h,q,[(.467,0),(.522,.03),(.523,.067),(.478,.096)],OAK,32)
    front(h,q,[(.476,.079),(.482,.119),(.448,.146),(.419,.12)],GOLD,32,DONG)
    box(h,T(0,-.107,-.9),.149,.033,.52,IVORY,slot='VC')
    for j in range(12):
        band(h,T(.033,-.128,-.852+.031*j),.041 if j%3==0 else .028,.005,INK,'VC')
    box(h,T(-.021,-.136,-.84),.017,.018,.282,RED,slot='VC')
    disc(h,T(-.021,-.128,-.851),.028,.027,RED,8,'VC')
    disc(h,q@T(0,-.117),.42,.014,IVORY,32,'VC')
    p=q@T(0,-.14)
    for i in range(41):
        a=(i-20)*pi*.038
        band(h,p@T(ry=a)@T(0,0,.357),.012 if i%5==0 else .006,.073 if i%5==0 else .034,INK,'VC')
    for j in range(3):
        h.vong(.305,.007,'VC',('#487e95','#d7ac41','#b44532')[j],
               p@T(rx=pi/2)@T(rz=-pi/4+j*pi/2),n=10,m=3,cung=1.541)
    for j,t in enumerate(('96','98','100','102','104')):
        a=(j-2)*pi*.32
        mark(h,p@T(.241*sin(a),0,.241*cos(a)),t,.051,INK,'VC')
    mark(h,p@T(0,0,-.177),'kPa',.046,INK,'VC')
    h.tam([(-.023,0,-.08),(.023,0,-.08),(0,0,.364)],'VC',RED,p@T(0,-.015,0,ry=-1.9))
    disc(h,p@T(0,-.02),.046,.032,GOLD,10,DONG)
    for x in (-.214,.214):
        bolt(h,T(x,-.138,-.982),.02)

