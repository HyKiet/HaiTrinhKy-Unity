# HTK • character workshop. Blender 5.3. Stills only.
import bpy,bmesh,numpy as np, math,random
from math import pi,sin,cos,sqrt
from mathutils import Vector as V
from pathlib import Path
D=Path('C:/Users/Admin/Documents/KLTN/HaiTrinhKy/ArtSource')
isle=bpy.data.scenes['HTK 1B | Đảo Hoàng Sa']
def enum(p,k):return next(i.identifier for i in p.enum_items if i.identifier==k)
pal='321d25 45262b 633435 874338 a35840 bc6949 b66b47 eea36e 1d1821 30232a 443135 5e4240 89645b af9080 eeb681 ffd098 392433 512c30 683532 844537 a15940 b46d49 d78d50 e9ad6d 101729 19233c 263659 314a73 435e84 6181a0 9cb1bd d4dbcf 561c29 7c2328 9e302c be4431 d75934 e79039 f1b84e ffdf89 522d27 815035 a0693c b37b43 cd9253 dda964 f4cc87 ffe2ad 1b2433 283445 3c4c59 586873 6c8188 987856 e2c59a fff0d9 35252b 54403a 6e5345 996c53 cb885e bd7450 d78c5c f8cd91'.split()
G=np.random.default_rng(1836)
n=96
a=np.ones((8*n,8*n,4),dtype='f')
y,x=np.mgrid[0:n,0:n]/n
for i,h in enumerate(pal):
 v=.957+.059*y+.027*np.sin(6*x+2*y)+G.normal(0,.005,x.shape)
 for j in range(86):
  u=x-G.random()+.22*y+.012*np.sin(6*y+j);w=y-G.random()
  v+=G.uniform(-.081,.081)*np.clip(2*(1-(u/G.uniform(.008,.112))**2-(w/G.uniform(.04,.47))**2),0,1)
 if i in [4,5,6,7,14,15,59,60,61,62,63]:v=.971+.205*(v-.96)+.037*y
 if 40<=i<=47:v+=.034*np.sin(166*x)+.017*np.cos(123*y)
 if i==55:v=np.ones_like(x)*1.03
 a[n*(i//8):n*(i//8+1),n*(i%8):n*(i%8+1),:3]=np.clip(np.array(list(bytes.fromhex(h)))*v[:,:,None]/255,0,1)
img=bpy.data.images.new('HS • Nét cọ nhân vật',768,768)
img.pixels.foreach_set(a.ravel());img.filepath_raw=str(D/'NhanVat_NetCo.png');img.save();img.pack()
mat=bpy.data.materials.new('HTK | Vải, da và lá');mat.use_nodes=True
ns=mat.node_tree.nodes;bs=next(n for n in ns if n.type=='BSDF_PRINCIPLED')
tex=ns.new('ShaderNodeTexImage');tex.image=img;tex.location=(-410,210)
mat.node_tree.links.new(tex.outputs[0],bs.inputs['Base Color']);bs.inputs['Roughness'].default_value=.95
bs.inputs['Specular IOR Level'].default_value=.18
verts=[];faces=[];uv=[]
def F(p,k):
 m=len(p);faces.append(tuple(range(len(verts),len(verts)+m)));verts.extend(p)
 coords=[(0,0),(1,0),(1,1),(0,1)] if m==4 else [(.5+.47*cos(i*2*pi/m),.5+.47*sin(i*2*pi/m)) for i in range(m)]
 uv.extend([((k%8+.058+.88*u)/8,(k//8+.058+.88*v)/8) for u,v in coords])
def end(label,bone):
 name=key+'_'+label
 m=bpy.data.meshes.new(name);m.from_pydata(verts,[],faces);m.materials.append(mat)
 m.uv_layers.new().data.foreach_set('uv',np.array(uv,dtype='f').ravel())
 bm=bmesh.new();bm.from_mesh(m);bmesh.ops.remove_doubles(bm,verts=list(bm.verts),dist=.000004);bm.to_mesh(m);bm.free();m.update()
 o=col.objects.get(name)
 if o:o.data=m
 else:o=bpy.data.objects.new(name,m);col.objects.link(o)
 o['joint']=bone
 verts.clear();faces.clear();uv.clear()
def span(a,b,k):
 for j in range(len(a)):F([a[j-1],a[j],b[j],b[j-1]],k if type(k)==int else k[j%len(k)])
def loft(L,k,n=12,caps=True,tw=0):
 prev=None
 for i,(x,y,z,w,d) in enumerate(L):
  ring=[(x+w*sin(2*pi*j/n+tw),y-d*cos(2*pi*j/n+tw),z) for j in range(n)]
  if i:span(prev,ring,k if type(k)==int else k[i-1])
  elif caps:F(ring[::-1],k if type(k)==int else k[0])
  prev=ring
 if caps:F(ring,k if type(k)==int else k[-1])
def tube(pts,r,k,n=6,caps=True):
 pts=list(map(V,pts));prev=None
 for i,p in enumerate(pts):
  d=(pts[min(i+1,len(pts)-1)]-pts[max(0,i-1)]).normalized()
  a=d.orthogonal().normalized() if not i else (a-d*a.dot(d)).normalized()
  b=d.cross(a);rad=r if type(r)!=list else r[i]
  ring=[p+rad*(a*cos(j*2*pi/n)+b*sin(j*2*pi/n)) for j in range(n)]
  if i:span(prev,ring,k if type(k)==int else k[i-1])
  elif caps:F(ring[::-1],k if type(k)==int else k[0])
  prev=ring
 if caps:F(ring,k if type(k)==int else k[-1])
def ell(x,y,z,w,d,h,k,n=8):
 loft([(x,y,z+h*sin(t),w*cos(t),d*cos(t)) for t in [-1.29,-.62,0,.62,1.29]],k,n)
def strip(p,q,k):
 for i in range(1,len(p)):F([p[i-1],p[i],q[i],q[i-1]],k)
def make(officer):
 global col,key
 key='PhamHuuNhat' if officer else 'CaiThuyen'
 name='1B • '+('Phạm Hữu Nhật' if officer else 'Cai thuyền')
 sc=bpy.data.scenes.get(name) or bpy.data.scenes.new(name)
 bpy.context.window.scene=sc
 col=bpy.data.collections.get('HTK_'+key)
 if not col:col=bpy.data.collections.new('HTK_'+key);sc.collection.children.link(col)
 skin=62 if officer else 6
 shade=60 if officer else 5
 light=63 if officer else 7
 C=26 if officer else 19
 trim=34 if officer else 20
 Z=1.463 if officer else 1.425
 # cheek, mandible, forehead. Local units at chin, front -Y
 S=.151 if officer else .158
 def H(x,y,z):return V((x*S,y*S,Z+z*S))
 rows=[(0,.241,.656,.14),(.076,.337 if officer else .47,.78,.31),(.28,.601 if officer else .751,.818,.55),(.53,.75 if officer else .821,.862,.772),(.781,.891,.872,.94),(1.02,.91,.818,1.018),(1.245,.91,.882,1.058),(1.48,.89,.844,1.027),(1.73,.785,.704,.914),(1.935,.548,.487,.652),(2.053,.204,.208,.313)]
 def front(x,z):
  for (z0,w,f,b),(z1,w1,f1,b1) in zip(rows,rows[1:]):
   if z<=z1:
    t=(z-z0)/(z1-z0);return -(f*(1-t)+f1*t)*sqrt(max(.012,1-(x/(w*(1-t)+w1*t))**2))
  return 0
 def hs(x,z,o=.0):return H(x,front(x,z)-o,z)
 for i,(z,w,f,b) in enumerate(rows):
  ring=[H(w*sin(j*pi/12),-(f if cos(j*pi/12)>0 else b)*cos(j*pi/12),z) for j in range(24)]
  if i:span(prev,ring,[shade if officer else 10,skin,skin,skin,skin,skin,shade,shade,shade,shade][i-1])
  else:F(ring[::-1],shade)
  prev=ring
 F(prev,skin)
 for s in [-1,1]:
  ell(*H(s*.876,.007,.734),S*.169,S*.114,S*.262,shade,8)
  ell(*H(.919*s,-.084,.749),S*.092,S*.054,S*.157,4,6)
  tube([H(s*.923,-.125,.622),H(s*.985,-.119,.759),H(s*.93,-.092,.917)],[.005,.007,.003],skin,5)
 # nose bridge, tip and alae
 for i,(z,w,d) in enumerate([(.558,.105,.024),(.631,.208,.179),(.697,.155,.271),(.835,.103,.133),(1.099,.093,.014)]):
  a=[hs(j*w*(.9 if officer else 1.08)/2,z,(1-abs(j/2)**1.35)*d+.006) for j in range(-2,3)]
  if i:strip(p,a,([shade,skin,skin,skin][i-1]))
  p=a
 for s in [-1,1]:
  F([hs(.049*s,.611,.115),hs(.142*s,.607,.069),hs(.169*s,.645,.055),hs(.096*s,.645,.136)],3)
 # tapered eye line and iris
 def patch(L,k,d):F([hs(x,z,d) for x,z in L],k)
 def stroke(L,k,d):strip([hs(x,z,d) for x,z,r in L],[hs(x,z+r,d+.002) for x,z,r in L],k)
 for s in [-1,1]:
  def st(L,k,d):stroke([(s*x,z,h) for x,z,h in L],k,d)
  up=[(.142,.923,.006),(.25,.982,.028),(.405,1.019,.036),(.541,1.015,.034),(.684,.975,.027),(.739,1.008,.001)]
  low=[(.142,.923,0),(.262,.893,.014),(.415,.878,.014),(.559,.907,.01),(.684,.975,0)]
  if not officer:
   up=[(x,z-.019*sin((x-.145)*5.8),r*.81) for x,z,r in up];low=[(x,z+.014*sin((x-.145)*5.8),r) for x,z,r in low]
  strip([hs(s*x,z,.026) for x,z,r in up[:5]],[hs(s*x,z,.026) for x,z,r in low],54)
  def disc(x,z,w,h,k,d,n=10):
   for i in range(n):
    def P(j):return hs(s*(x+w*cos(j*pi*2/n)),z+h*sin(j*pi*2/n),d)
    F([hs(x*s,z,d),P(i),P(i+1)],k)
  disc(.414,.953,.084 if officer else .074,.071 if officer else .054,1,.041);disc(.414,.951,.06 if officer else .049,.065 if officer else .05,8,.051)
  disc(.414-s*.039,.984,.024,.019,55,.061,6)
  st(up,8,.059);st(low,3,.041)
  st([(.18,1.022,.005),(.401,1.091,.019),(.538,1.087,.014),(.689,1.039,.001)],4,.019)
  st([(.124,1.095 if officer else 1.128,.05),(.24,1.106 if officer else 1.145,.084),(.466,1.177 if officer else 1.201,.086),(.595,1.174,.076),(.754,1.119,.003)],8,.041)
  st([(.19,1.169,.018),(.39,1.239,.027),(.65,1.218,.001)],10,.049)
  st([(.24,.832,.004),(.43,.801,.012),(.646,.872,.002)],shade,.021)
  st([(.36,.757,.001),(.53,.775,.045),(.676,.855,.003)],light,.019)
  if not officer:
   st([(.535,.821,.011),(.632,.858,.012),(.767,.87,.001)],4,.026)
   st([(.627,.96,.004),(.76,.993,.015),(.822,1.022,.001)],3,.025)
   st([(.074,1.12,.008),(.093,1.195,.013),(.152,1.249,.001)],4,.025)
   st([(.333,.689,.005),(.564,.736,.029),(.722,.79,.002)],5,.019)
   st([(.56,.854,.008),(.712,.9,.006),(.804,.916,.001)],4,.02)
   st([(.228,.564,.004),(.329,.502,.016),(.419,.379,.001)],4,.022)
 # lips
 stroke([(-.337,.386,.003),(-.181,.382,.04),(0,.373,.045),(.181,.382,.04),(.337,.386,.003)],44,.026)
 stroke([(-.324,.45 if not officer else .401,.003),(-.176,.39,.021),(0,.4,.017),(.18,.395,.019),(.329,.45 if not officer else .401,.005)],1,.044)
 stroke([(-.183,.329,.001),(0,.333,.031),(.18,.343,.003)],light,.024)
 if not officer:
  for s in [-1,1]:
   st([(.0,.459,.056),(.084,.457,.087),(.239,.456,.081),(.331,.433,.066),(.387,.36,.002)],10,.047)
   st([(.065,.486,.015),(.183,.5,.022),(.329,.458,.001)],11,.054)
   for j in range(8):
    def edge(i,v):
     x=.58*(i/8)
     z=.068+.17*(i/8)**2
     return hs(s*x,z+v*(.126-.125*(i/8)+.012*sin(5*i)),.051)
    F([edge(j,0),edge(j+1,0),edge(j+1,1),edge(j,1)],10 if j%3 else 11)
   for i in range(5):
    x=.023+i*.062
    patch([(s*x,.097),(s*(x+.04),.102),(s*(x+.031),.203-.009*i)],11,.059)
  patch([(-.117,.262),(.124,.262),(.03,.192),(-.045,.208)],11,.026)
 end('01_GuongMat','Head')
 # hair shell and locks
 loft([(0,y*S,Z+z*S,w*S,d*S) for y,z,w,d in [(.59,.231,.648,.447),(.488,.556,.818,.65),(.46,1.09,.91,.704),(.273,1.564,.931,.867),(.103,1.84,.809,.843),(.088,2.091,.488,.527)]],9,14)
 for s in [-1,1]:
  for j in range(3):
   x=.685+j*.088
   tube([H(s*x*.75,-.563+j*.11,1.5 if officer else 1.79),H(s*x,-.584+j*.102,1.21 if officer else 1.378),H(s*(x+.093),-.413+j*.105,1.012),H(s*(.762+j*.053),-.329+j*.073,.587+.113*j)],[.018,.022,.014,.0005],(8+j%2) if officer else [9,13,10,9][j],4)
  for j in range(2):
   tube([H(s*.77,.391+j*.16,1.08),H(s*.82,.482+j*.128,.481),H(s*(.731+.072*j),.566+j*.129,.102+.024*j)],[.023,.022,.001],9 if j!=1 else 10,4)
 if officer:
  ell(0,.158,Z+.215,.098,.083,.087,8,10)
  loft([(0,.012,Z+z*S,w*S,d*S) for z,w,d in [(1.31,.942,1.024),(1.515,1.024,1.11),(1.82,.986,1.046),(2.061,.743,.835),(2.124,.466,.508)]],[33,34,33,32],16)
  for i in range(3):
   def fold(a,d):return H((1.048-.012*i)*sin(a),.078-(1.136-.022*i)*cos(a),1.316+.168*i+(.088 if i%2 else -.083)*sin(a)+d+.055*sin(2*a))
   for j in range(20):
    a,b=j*pi/10,(j+1)*pi/10
    F([fold(a,0),fold(b,0),fold(b,.123),fold(a,.123)],35 if i==1 else 34)
  for i in [-1,1]:
   tube([H(.73,.765,1.56),H(.942,.802,1.051),H(1.1,.816+i*.17,.17),H(1.21,.766+i*.21,-.224+i*.17)],[.022,.027,.018,.007],34,4)
 else:
  for i in range(3):
   tube([H(.381+i*.113,-.672,1.851),H(.141+i*.113,-.871,1.622),H(-.157+i*.157,-.822,1.435+.087*i)],[.021,.018,.0008],9+i%2,4)
 end('02_TocKhan','Head')
 if not officer:
  def hat(a,r,z=0):return V((r*sin(a),.026-r*cos(a),Z+.401-.584*r+.303*r*cos(a)+z))
  for j in range(32):
   a,b=j*pi/16,(j+1)*pi/16
   F([hat(a,.0),hat(a,.356),hat(b,.356)], [44,45,44,43,44,45,45,44][j%8])
   F([hat(a,0,-.012),hat(b,.356,-.01),hat(a,.356,-.01)],41 if j%3 else 42)
   F([hat(a,.356),hat(a,.356,-.011),hat(b,.356,-.011),hat(b,.356)],45)
   if j%2==0:tube([hat(a,.022,.001),hat(a,.355,.002)],.0019,46,3,False)
  for r in [.306,.349]:
   strip([hat(i*pi/16,r-.0026,.002) for i in range(33)],[hat(i*pi/16,r+.0026,.002) for i in range(33)],42)
  for s in [-1,1]:
   tube([hat(s*1.51,.208,-.003),H(s*.959,-.245,.714),H(s*.578,-.371,.109),H(s*.378,-.531,.007),H(0,-.595,-.041)],.0045,2,4)
  end('03_NonLa','Head')
 # neck, tunic, welt 
 loft([(0,.012,1.268,.132,.102),(0,.015,1.396,.093,.087),(0,.01,Z+.092,.087,.077)],shade,11)
 end('04_Co','Neck')
 def ring(z,w,d,dy=.0):return (0,dy,z,w,d)
 body=[ring(.599 if officer else .699,.257,.163),ring(.804,.25,.158),ring(.978,.176,.132),ring(1.126,.213,.148,-.01),ring(1.267,.258,.157,-.009),ring(1.343,.22,.12,.003),ring(1.385,.116,.101,.01)]
 loft(body,[C,C,C,C,C,C],16)
 # front opening and frog closures
 def lap(z):
  for a,b in zip(body,body[1:]):
   if z<=b[2]:
    f=(z-a[2])/(b[2]-a[2]);return a[1]-a[4]+(b[1]-b[4]-a[1]+a[4])*f
  return -.09
 for s in [-1,1]:
  def lapel(w):return [(s*(x+w),lap(z)-.005+.011*(z>1.31),z) for x,z in [(0,body[0][2]),(.0,.804),(.0,.978),(.0,1.126),(.0,1.262),(.031 if not officer else .002,1.338),(.062 if not officer else .032,1.385)]]
  strip(lapel(.001),lapel(.012),trim if officer else 17)
 for i in range(5):
  z=1.047+.061*i
  tube([(-.022,lap(z)-.007,z),(.019,lap(z)-.007,z)],.0045,37 if officer else 17,5)
  ell(.014,lap(z)-.009,z,.007,.006,.007,38 if officer else 21,4)
 for s in [-1,1]:
  for j in range(3):
   x=.048+j*.045
   F([(s*x,-.16+.013*j,body[0][2]+.008),(s*(x+.028),-.157+.013*j,body[0][2]+.008),(s*(x-.016),-.133+.012*j,.914)],C-1)
  # collar with slit
  for j in range(7):
   def neck(k,r): 
    t=(.0 if officer else .46)+(pi-(.0 if officer else .46))*k/7
    return (s*(.129-.023*r)*sin(t),.009-(.116-.012*r)*cos(t),1.363+.057*r-.013*cos(t))
   F([neck(j,0),neck(j+1,0),neck(j+1,1),neck(j,1)],C-1)
   F([neck(j,1),neck(j+1,1),neck(j+1,1.12),neck(j,1.12)],trim)
 if officer:
  loft([ring(1.248,.298,.177,-.008),ring(1.272,.296,.177,-.007),ring(1.344,.239,.14),ring(1.395,.121,.111,.01)],[34,25,25],16)
  loft([ring(1.254,.3,.179,-.008),ring(1.265,.301,.18,-.008)],37,16,False)
 end('05_Ao','Spine')
 belt=37 if officer else 13+13
 loft([ring(.903,.202,.15),ring(.92,.207,.153),ring(.986,.19,.145),ring(1.003,.189,.145)],[belt-1,belt,belt+1],16)
 ell(.123,-.118,.953,.052,.04,.041,belt+1)
 for j in [-1,1]:
  def p(x):return [(.126+x,-.14,.949),(.148+j*.021+x,-.153,.879),(.16+j*.055+x,-.152,.781),(.177+j*.067+x,-.16,.667+j*.049)]
  strip(p(-.026),p(.025),belt if j==1 else belt-1)
 end('06_DaiLung','Hips')
 bones={'Hips':((0,0,.818),(0,0,.965),None),'Spine':((0,0,.965),(0,0,1.33),'Hips'),'Neck':((0,0,1.33),(0,0,Z+.009),'Spine'),'Head':((0,0,Z+.009),(0,0,Z+.274),'Neck')}
 for s in [-1,1]:
  side='L' if s==1 else 'R'
  sh=(s*.222,0,1.279);el=(s*.322,-.008,1.021)
  bent=(s==1 if officer else s==-1)
  wr=(s*.195,-.261,1.014) if bent else (s*.31,-.087,.783)
  hand=(s*.132,-.296,1.049) if bent else (s*.312,-.104,.713)
  bones['Upper'+side]=(sh,el,'Spine');bones['Fore'+side]=(el,wr,'Upper'+side);bones['Hand'+side]=(wr,hand,'Fore'+side)
  tube([(s*.169,0,1.283),sh,(s*.275,0,1.193),(s*.307,.004,1.115),el],[.079,.086,.091,.082,.08],[C,C,C,C-1],9)
  end('07_TayAo'+side,'Upper'+side)
  a=V(el);b=V(wr)
  def arm(t):return a.lerp(b,t)
  tube([arm(-.14),a,arm(.45),arm(.829),b],[.069,.077,.064,.043,.039],shade if not officer else C,9)
  t=.906 if officer else .333
  tube([arm(t-.231),arm(t-.151),arm(t-.039),arm(t)],[.083,.087,.079,.08] if not officer else [.068,.065,.065,.068],[C,C+1,trim],9)
  end('08_CangTay'+side,'Fore'+side)
  if bent:
   tube([wr,hand,(s*.089,-.311,1.05)],[.04,.054,.042],skin,8)
   for j in range(4):
    x=s*(.093+j*.025)
    tube([(x,-.312,1.012),(x,-.343,1.035),(x,-.345,1.073),(x,-.324,1.092)],[.014,.015,.014,.01],skin,4)
   tube([(s*.174,-.305,1.053),(s*.15,-.304,1.097),(s*.112,-.317,1.107)],[.023,.02,.012],skin,6)
  else:
   loft([(s*.313,-.111,.674,.034,.049),(*hand,.041,.055),(*wr,.034,.039)],skin,8)
   for j in range(4):
    y=-.146+.023*j
    tube([(s*.311,y,.692),(s*.306,y-.003,.647),(s*.279,y-.001,.624+.01*abs(j-1))],[.015,.014,.01],skin,4)
   tube([(s*.304,-.14,.742),(s*.29,-.171,.694),(s*.274,-.166,.662)],[.025,.018,.011],shade,6)
  end('09_BanTay'+side,'Hand'+side)
  x=s*(.151 if officer else .174);y=s*.038
  hip=(s*.113,0,.859);knee=(s*.143,y-.029,.463);ankle=(x,y,.089)
  bones['Thigh'+side]=(hip,knee,'Hips');bones['Shin'+side]=(knee,ankle,'Thigh'+side);bones['Foot'+side]=(ankle,(x,y-.17,.051),'Shin'+side)
  loft([(*knee,.094,.108),(s*.13,y,.583,.081,.100),(*hip,.083,.098)],49 if not officer else 48,10)
  end('10_Quan'+side,'Thigh'+side)
  loft([(*ankle,.041,.051),(x,y,.194,.056,.061),(x,y,.31,.072,.08),(*knee,.081,.091)],shade if not officer else 50,9)
  lo=.314 if officer else .238
  loft([(x,y,lo,.084,.083),(x,y,lo+.04,.099,.099),(x,y,lo+.068,.093,.095),(s*.143,y-.027,.473,.101,.11)],[50,48,49],10)
  if officer:
   for i in range(4):
    z=.115+.049*i;w=.05+.008*i
    loft([(x,y,z,w,w+.007),(x,y,z+.013,w+.004,w+.015)],51,9,False)
  end('11_XaCap'+side,'Shin'+side)
  loft([(x,y-.057,.004,.062,.127),(x,y-.063,.036,.066,.13),(x,y-.031,.073,.058,.093),(*ankle,.043,.059)],shade,10)
  for j in range(5):
   t=.018-.00145*j
   tube([(x+s*(j*.024-.045),y-.143,.032),(x+s*(j*.024-.045),y-.206+j*.009,.026)],[t,t*.84],skin,4)
  end('12_Chan'+side,'Foot'+side)
 if officer:
  def doc(t):return (.136+t,-.312+.067*t,1.053+.221*t)
  tube([doc(-.229),doc(.233)],.025,4,8)
  tube([doc(-.187),doc(.194)],.037,54,10)
  for x in [-.135,.106,.141]:tube([doc(x),doc(x+.013)],.039,34,10)
 else:
  for j in range(3):
   tube([(-.133+(.11+.015*j)*cos(i*pi/8),-.302-.016*j,.928+.147*sin(i*pi/8)) for i in range(17)],.009,20 if j!=1 else 19,4,False)
  tube([(-.139,-.31,.8),(-.124,-.302,.674)],.009,20,5)
  tube([(-.124,-.302,.674),(-.124,-.302,.577)],[.018,.039],51,8)
 end('13_DaoCu','HandL' if officer else 'HandR')
 print(name,sum(len(o.data.loop_triangles) for o in col.objects if o.type=='MESH'))
 return sc,col,bones
ct=make(False)
ph=make(True)
bpy.context.window.scene=ct[0]

import bpy,math
from mathutils import Vector as V
from pathlib import Path
D=Path('C:/Users/Admin/Documents/KLTN/HaiTrinhKy/ArtSource')
isle=bpy.data.scenes['HTK 1B | Đảo Hoàng Sa']
def enum(p,k):return next(i.identifier for i in p.enum_items if i.identifier==k)
def add(s,name,data=None):
 o=bpy.data.objects.new(name,data);s.collection.objects.link(o);return o
def instance(sc,col,x,y,z,rot):
 o=add(sc,col.name);o.instance_type=enum(bpy.types.Object.bl_rna.properties['instance_type'],'COLLECTION')
 o.instance_collection=col;o.location=(x,y,z);o.rotation_euler.z=rot;return o
def lens(sc,name,eye,tar,width):
 cam=add(sc,name,bpy.data.cameras.new(name))
 cam.location=eye;cam.rotation_euler=(V(tar)-V(eye)).to_track_quat('-Z','Y').to_euler()
 cam.data.type=enum(bpy.types.Camera.bl_rna.properties['type'],'ORTHO');cam.data.ortho_scale=width;return cam

def bind(key,name,officer):
 sc=bpy.data.scenes['1B • '+name];col=bpy.data.collections['HTK_'+key]
 bpy.context.window.scene=sc
 Z=1.463 if officer else 1.425
 bones={'Hips':((0,0,.818),(0,0,.965),None),'Spine':((0,0,.965),(0,0,1.33),'Hips'),'Neck':((0,0,1.33),(0,0,Z+.009),'Spine'),'Head':((0,0,Z+.009),(0,0,Z+.274),'Neck')}
 for s in [-1,1]:
  side='L' if s==1 else 'R'
  sh=(s*.222,0,1.279);el=(s*.322,-.008,1.021)
  bent=(s==1 if officer else s==-1)
  wr=(s*.195,-.261,1.014) if bent else (s*.31,-.087,.783)
  hand=(s*.132,-.296,1.049) if bent else (s*.312,-.104,.713)
  bones['Upper'+side]=(sh,el,'Spine');bones['Fore'+side]=(el,wr,'Upper'+side);bones['Hand'+side]=(wr,hand,'Fore'+side)
  x=s*(.151 if officer else .174);y=s*.038
  hip=(s*.113,0,.859);knee=(s*.143,y-.029,.463);ankle=(x,y,.089)
  bones['Thigh'+side]=(hip,knee,'Hips');bones['Shin'+side]=(knee,ankle,'Thigh'+side);bones['Foot'+side]=(ankle,(x,y-.17,.051),'Shin'+side)

 rig=col.objects.get('Rig_'+key)
 if not rig:
  ar=bpy.data.armatures.new('BoXuong_'+key);rig=bpy.data.objects.new('Rig_'+key,ar);col.objects.link(rig)
  bpy.context.view_layer.objects.active=rig;rig.select_set(True)
  modes=bpy.ops.object.mode_set.get_rna_type().properties['mode']
  bpy.ops.object.mode_set(mode=enum(modes,'EDIT'))
  for b,(a,t,p) in bones.items():
   e=ar.edit_bones.new(b);e.head=a;e.tail=t
   if p:e.parent=ar.edit_bones[p]
  bpy.ops.object.mode_set(mode=enum(modes,'OBJECT'))
 for o in col.objects:
  if o==rig:continue
  o.parent=rig
  group=o.vertex_groups.get(o['joint']) or o.vertex_groups.new(name=o['joint'])
  group.add(list(range(len(o.data.vertices))),1.,'REPLACE')
  if not len(o.modifiers):
   mod=o.modifiers.new('Rig',enum(bpy.types.Modifier.bl_rna.properties['type'],'ARMATURE'));mod.object=rig
 for o in sc.objects:o.select_set(o.name in col.objects)
 bpy.context.view_layer.objects.active=rig
 bpy.ops.export_scene.gltf(filepath=str(D/(key+'.glb')),use_selection=True,use_active_scene=True,export_yup=True,export_animations=False)
 for o in sc.objects:o.select_set(False)
 print(key,len(rig.data.bones))
bind('CaiThuyen','Cai thuyền',False)
bind('PhamHuuNhat','Phạm Hữu Nhật',True)
bpy.context.window.scene=bpy.data.scenes['1B • Hai nhân vật']
print(bpy.ops.wm.save_as_mainfile(filepath=str(D/'HoangSa_1B_NhanVat_v10.blend'),compress=True))
