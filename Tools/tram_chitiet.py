"""Chi tiết Chương 2. Không thay pivot, thứ tự material hay tên mesh Unity."""
from hinh import T, SON, DONG, SANG, GIAY, V, pi, math

NGA, NGOC, DAM, GO, SON_DO, DONG_VANG, SAT = (
    '#fff1cb', '#268478', '#15404a', '#78432d', '#c53a2c', '#efb055', '#343e49')


def hop(h, m, w, d, z, c, vat=0):
    h.hop(w, d, z, SON, c, m, vat=vat)


def doc(h, a, b, r, c, n=4):
    h.ong([(a, r, r), (b, r, r)], SON, c, n=n, nap=False)


def thap(h):
    # Đế bê tông, kho chân tháp có vạch nhận dạng, khung thép thu dần.
    h.tien([(3.3,-1.2),(3.3,.33),(3.15,.46)], SON, '#ada499', n=16)
    for z, w, height, c in ((.4,4.48,.46,'#cec0a4'),(.86,4.14,1.45,NGA),
                            (2.31,4.14,1.16,SON_DO),(3.47,4.14,1.18,NGA),
                            (4.65,4.32,.22,SAT),(4.87,4.52,.17,NGA)):
        hop(h,T(0,0,z),w,w,height,c,.04 if w>4.2 else 0)
    for i in range(4):
        m=T(rz=i*pi/2) @ T(0,-2.08)
        for s in (-1,1):
            hop(h,m@T(s*1.97,0,.84),.19,.16,3.8,'#ecd2ad')
        if i == 0:
            hop(h,m@T(0,-.12,.83),1.55,.34,2.54,NGA,.06)
            hop(h,m@T(0,-.3,.84),1.17,.08,2.27,DAM)
            for x in (-.44, .44):
                for z in (1.13,2.74):
                    hop(h,m@T(x,-.36,z),.34,.05,.085,DONG_VANG)
            for j in range(4):
                hop(h,m@T(0,-.47-.36*j,.65-.21*j),1.95+j*.18,.55,.21,'#dcc9ad',.026)
            hop(h,m@T(0,-.3,3.29,rx=.14),1.99,1.03,.12,NGOC)
        else:
            for x in (-.82,.82):
                hop(h,m@T(x,-.01,1.26),.86,.12,.95,SAT)
                for j in range(4):
                    hop(h,m@T(x,-.1,1.3+j*.21,rx=.34),.74,.11,.13,NGOC)
                hop(h,m@T(x,-.06,1.16),1,.25,.1,NGA)
    zs=[5,7.65,10.1,12.48,14.86]
    def r(z): return 1.83-.088*(z-5)
    for j,(za,zb) in enumerate(zip(zs,zs[1:])):
        a,b=r(za),r(zb)
        c = SON_DO if j%2==0 else NGA
        for k in range(4):
            m=T(rz=k*pi/2)
            p=lambda x,z: m @ V((x,-r(z),z))
            doc(h,p(-a,za),p(-b,zb),.167,c,6)
            doc(h,p(-a,za),p(b,zb),.089,c)
            doc(h,p(a,za),p(-b,zb),.089,c)
            hop(h,m@T(0,-b,zb-.11),b*2+.14,.18,.22,c)
            hop(h,m@T(-a,-a,za-.13),.36,.36,.29,SAT)
            hop(h,m@T(0,-r((za+zb)/2),(za+zb)/2-.15,ry=pi/4),.27,.19,.27,c)
    # Thang giữa và chiếu nghỉ
    for x in (-.32,.32):
        hop(h,T(x,-.22,5),.075,.08,10,SAT)
    for j in range(27):
        hop(h,T(0,-.22,5.18+j*.36),.65,.07,.05,'#c28643')
    hop(h,T(0,0,9.94),2.8,2.8,.14,SAT)
    for i in range(8):
        m=T(rz=pi*i/4)
        doc(h,m@V((0,-1.03,14.15)),m@V((0,-2.07,15.33)),.088,SAT)


def phong_den(h):
    for z,r,c in [(15.49,2.26,SON_DO),(16.15,1.32,DONG_VANG),(17.94,1.38,DAM),(18.05,1.63,SON_DO)]:
        h.tien([(r,z-.055),(r,z+.055)],SON,c,n=20,nap=False)
    for i in range(8):
        m=T(rz=pi*i/4)
        h.ong([((0,-r,z),.043,.043) for r,z in [(1.56,18.12),(1.35,18.63),(.83,19.1),(.24,19.37)]],SON,GO,m,n=4,nap=False)
    for z in (16.68,16.87,17.08,17.29,17.48):
        h.tien([(.58,z-.074),(.68,z),(.58,z+.074)],SANG,'#ffd584',n=10,nap=False,toi=0)


def mat_tien(h):
    # Biển men cũ của bảo tàng, số và viền nổi. Tránh chìm sau mái hiên.
    q=T(0,-6.63,2.76)
    h.chu('48860',.39,SON,'#fff6d9',q@T(0,0,0,rx=pi/2),day=.009)
    for s in (-1,1):
        hop(h,q@T(0,0,.302*s-.014),2.13,.022,.028,DONG_VANG)
        hop(h,q@T(s*1.048,0,-.31),.03,.022,.62,DONG_VANG)
        hop(h,q@T(s*.87,0,0,ry=pi/4)@T(0,0,-.069),.138,.032,.138,DONG_VANG)
    cols=(-6.9,-3.95,-1.35,1.35,3.95,6.9)
    for x in cols:
        for z,r,c in [(.57,.27,DAM),(.66,.24,NGOC),(2.54,.208,NGOC),(2.63,.227,DONG_VANG)]:
            h.tien([(r,z),(r,z+.073)],SON,c,T(x,-6.25),n=10)
    for a,b in zip(cols,cols[1:]):
        if a<0<b: continue
        x=(a+b)*.5
        hop(h,T(x,-6.25,1.24),b-a-.31,.23,.062,NGOC)
        hop(h,T(x,-6.25,.36),b-a-.43,.21,.095,'#d8b580')
        hop(h,T(x,-6.25,2.89),b-a-.25,.23,.095,DAM)
        for s in (-1,1):
            u=x+s*((b-a)/2-.16)
            doc(h,(u,-6.25,2.21),(u-s*.8,-6.25,2.95),.078,NGOC)
            doc(h,(u,-6.25,2.46),(u-s*.5,-6.25,2.94),.042,DONG_VANG)
    # Ống thoát nước hai đầu hồi
    for s in (-1,1):
        x=s*7.31
        h.ong([((x,y,z),.068,.068) for y,z in [(-6.97,3.12),(-6.97,2.85),(-6.42,2.54),(-6.42,.36),(-6.81,.23)]],SON,'#507675',n=6)
        for z in (.64,2.23):
            hop(h,T(s*7.17,-6.42,z),.5,.18,.067,GO)


def mai(h):
    hop(h,T(0,-7.071,3.02),15.23,.15,.086,DAM)
    hop(h,T(0,-7.096,3.10),15.24,.13,.044,'#d89750')
    for j in range(24):
        if j not in (10,11,12,13):
            hop(h,T((j-11.5)*.63,-5.98,3.22,rx=.24),.12,2.29,.145,GO)
    for s in (-1,1):
        hop(h,T(s*7.5,-5.94,3.44,rx=.24),.17,2.49,.189,NGA)
        hop(h,T(s*7.85,0,3.47),.15,9.86,.11,DAM)
        for j in range(13):
            hop(h,T(s*7.44,(j-6)*.73,3.35),.8,.13,.18,GO)
    for i in range(3):
        hop(h,T(-5.3,1.2,5.51+i*.25),.84,.84,.055,'#a44c36')

def vuon(h):
    # Cửa lều, giằng chân, đường lát từ cổng tới bậc đọc số
    for x in (-2.12,-1.28):
        doc(h,(x,-.94,.24),(x,-.26,1.2),.042,NGOC)
    for s in (-1,1):
        doc(h,(-1.7+s*.42,-.94,.21),(-1.7-s*.42,-.94,1.24),.044,NGOC)
        for z in (1.48,1.96):
            hop(h,T(-1.7+s*.42,-1.063,z),.16,.045,.046,SAT)
    hop(h,T(-1.7,-1.045,1.37),.052,.05,.78,NGA)
    hop(h,T(-1.64,-1.09,1.65),.043,.055,.19,GO)
    for i in range(2):
        hop(h,T(-1.7,-1.68+.31*i,.1),1.03,.32,.19*(i+1),GO)
        hop(h,T(-1.7,-1.68+.31*i,.29+.19*i),1.09,.34,.052,'#cb955b')
    for x,y in [(0,-2.53),(0,-1.96),(-.61,-1.73),(-1.09,-1.97),(.03,-1.36),(.12,-.79),(.2,-.23),(.12,.34),(.08,.93)]:
        hop(h,T(x,y,.075,rz=.08*math.sin(x+y)),.44,.42,.05,'#e4d5b8')
    for x in (-.61,.61,-3.1,3.1):
        hop(h,T(x,-2.6,.05),.167,.17,1,NGA)
        hop(h,T(x,-2.6,.92),.205,.2,.15,NGOC)
        h.tien([(.16,1.07),(.025,1.21)],SON,DAM,T(x,-2.6),n=4)
    for x in (-.2,.2):
        hop(h,T(x,1.68,.38),.04,.05,4.16,SAT)
    # Đầu thu nước mưa tối, thước và vạch chia bên hông
    h.tien([(.174,.776),(.174,.784)],SON,DAM,T(1.9,-1.3),n=12)
    hop(h,T(1.9,-1.502,.17),.087,.03,.49,NGA)
    for i in range(8):
        hop(h,T(1.9,-1.523,.21+i*.054),.068 if i%2 else .04,.012,.01,SAT)
    for x in (-2.5,2.5):
        hop(h,T(x,2.23,.08),.34,.36,.24,'#c7b09d')
    # Bồn bốc hơi, vành cuốn và ống tĩnh
    m=T(1.91,.82,.1)
    for y in (-.41,0,.41):
        hop(h,m@T(0,y),1.31,.18,.12,GO)
    h.tien([(.59,.12),(.59,.4),(.61,.43),(.56,.43),(.56,.33)],SON,'#7b9da1',m,n=16)
    h.tien([(.555,.329),(.555,.336)],SON,'#60bacc',m,n=16)
    h.tien([(.068,.33),(.068,.52)],DONG,DONG_VANG,m@T(.34,.1),n=8)


def ben(h):
    for s in (-1,1):
        x=s*1.22
        for j in range(7):
            y=.4+j*3
            h.tien([(.166,.14),(.16,.59)],SON,'#485e57',T(x,y),n=8,nap=False)
            h.tien([(.16,1.28),(.16,1.42)],SON,SAT,T(x,y),n=8,nap=False)
            if j<6:
                doc(h,(x,y,.08),(x,y+1.31,.99),.098,GO)
                doc(h,(x,y+3,.08),(x,y+1.69,.99),.098,GO)
        for y in (6.4,12.4):
            # Bốn dải phản quang quấn trên phao
            q=T(x+s*.22,y,1.24,rx=pi/2,rz=pi/2)
            h.vong(.41,.104,SON,'#f34e22',q,n=20,m=6)
            for i in range(4):
                h.vong(.41,.113,SON,NGA,q@T(rz=pi*.5*i-.21),n=2,m=6,cung=.42)
            hop(h,T(x+s*.12,y,1.59),.32,.07,.11,SAT)
        for y in (.4,18.4):
            for z in (1.66,1.745):
                h.vong(.177,.044,SON,'#deb977',T(x,y,z),n=8,m=4)
    for y in (9.15,9.86):
        hop(h,T(1.39,y,-.12),.07,.08,1.62,SAT)
        hop(h,T(1.23,y,1.39),.35,.08,.1,SAT)
    for i in range(5):
        hop(h,T(1.39,9.5,.13+i*.265),.075,.77,.07,DONG_VANG)
    for x,y,size,angle in ((.7,15.6,.7,.2),(.75,14.7,.6,-.3),(.72,15.3,.5,.6)):
        for dx in (-.29,.29):
            m=T(x,y,1.22 if size>.55 else 1.92,rz=angle)@T(dx*size,0,-.01)
            hop(h,m,.042,size+.052,size+.021,SAT)


def nen(h):
    # Dải gạch viền, thảm gạch hình thoi dẫn vào cửa.
    for y in (-6.69,-4.26):
        hop(h,T(0,y,.348),14.92,.108,.009,GO)
    for s in (-1,1):
        hop(h,T(7.41*s,-5.47,.348),.11,2.37,.009,GO)
        hop(h,T(.99*s,-5.47,.349),.056,2.39,.014,NGOC)
    for i in range(3):
        for x in (-.58,0,.58):
            m=T(x,-4.79-.68*i,.362,rz=pi/4)
            for r,c,z in ((.36,NGOC,0),(.25,NGA,.003),(.13,'#b45539',.006)):
                h.tam([(-r/2,-r/2,z),(r/2,-r/2,z),(r/2,r/2,z),(-r/2,r/2,z)],SON,c,m)
    for j in range(3):
        hop(h,T(0,-7.153-.36*j,.149-.15*j),2.97+.28*j,.024,.044,'#b07553')


def cot_song(h):
    # Vòng thao tác và sứ cách điện ở đoạn nối dây
    for i in range(4):
        m=T(rz=i*pi/2)
        hop(h,m@T(0,-.45,10.91),1.01,.19,.115,SAT)
        hop(h,m@T(.44,-.44,10.93),.061,.058,.71,SON_DO)
        hop(h,m@T(0,-.44,11.6),.93,.061,.058,NGA)
    for x in (-1.12,1.12):
        for z in (12.32,14.12):
            h.tien([(.086,0),(.134,.073),(.084,.14),(.114,.195),(.046,.29)],SON,'#66acaa',T(x,0,z-.08),n=6)


def bo_sung(h):
    fn = {'Nen': nen, 'CotSong': cot_song,
          'TuongTruoc': mat_tien, 'Mai': mai, 'KhiTuong': vuon,
          'HaiDang': phong_den, 'CauTau': ben}.get(h.ten)
    if fn:
        fn(h)
