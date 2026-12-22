# Run in Blender with HoangSa_1B_Mieu_v04 open. Original art for Hai Trinh Ky.
import bpy, numpy as np, random, math, bmesh
from mathutils import Vector as V
from math import sin,cos,pi,sqrt
from pathlib import Path
D=Path('C:/Users/Admin/Documents/KLTN/HaiTrinhKy/ArtSource')
isle=bpy.data.scenes['HTK 1B | Đảo Hoàng Sa']
def enum(p,k):return next(i.identifier for i in p.enum_items if i.identifier==k)
# Swatches: tar/wood, hull trim, fibre, mat sails, lighter sails, storage
pal='291e24 45262a 593126 734031 8c4a30 a85c32 c17a40 d8924b 691f21 982720 c64228 e65c32 ffca6b 0d3549 166169 3c9692 221c21 fff0c2 965e31 be884a e3b266 522f22 a76b3b d3a75d bf7441 d18d4d d99f56 e4ae64 eabc77 f2c97b f4d891 ffe7ac d79b57 e1b06f efc981 f7d58f f8df9b fbe8ad ffecbd fff2cc 304664 426787 647d84 b07d57 93412c a9553b c27746 543a31'.split()
n=128
pix=np.ones((6*n,8*n,4),dtype='f')
G=np.random.default_rng(928)
y,x=np.mgrid[:n,:n]/n
for i,h in enumerate(pal):
 v=.935+.069*y+G.normal(0,.005,x.shape)
 for j in range(90):
  a=x-G.random();b=y-G.random()+.016*np.sin(j+7*x)
  v+=G.uniform(-.108,.106)*np.minimum(1,2*np.maximum(0,1-(a/G.uniform(.055,.52))**2-(b/G.uniform(.009,.066))**2))
 if i<8 or i in (21,22):
  v+=.046*np.sin(y*83+2*sin(i)+2*np.sin(6*x+13*y))-.24*(y<.071)+.079*(y>.913)
 if i in [20,23,43]:v+=.065*np.sin(x*180)*np.sign(np.sin(y*120))+.047*np.cos(y*110)
 if 24<=i<40:
  v+=.029*np.cos(y*184)+.014*np.sin(x*147)-.11*(x<.084)+.048*(x>.91)+.057*np.sin(4*x+3*y)-.09*(y<.12)+.04*(y>.88)
 pix[i//8*n:i//8*n+n,i%8*n:i%8*n+n,:3]=np.clip(np.array(list(bytes.fromhex(h)))*v[:,:,None]/255,0,1)
img=bpy.data.images.new('HTK • Sơn ghe và đệm buồm',1024,768)
img.pixels.foreach_set(pix.ravel());img.filepath_raw=str(D/'Ghe_NetCo.png');img.save();img.pack()
mat=bpy.data.materials.new('Ghe | Dầu rái • son • đệm');mat.use_nodes=True
ns=mat.node_tree.nodes;bs=next(n for n in ns if n.type=='BSDF_PRINCIPLED')
tex=ns.new('ShaderNodeTexImage');tex.image=img;tex.location=(-410,210)
mat.node_tree.links.new(tex.outputs[0],bs.inputs['Base Color']);bs.inputs['Roughness'].default_value=.86
verts=[];faces=[];uv=[]
def F(p,k,st=None):
 m=len(p);faces.append(tuple(range(len(verts),len(verts)+m)));verts.extend(p)
 coords=[(0,0),(1,0),(1,1),(0,1)] if m==4 else [(.5+.49*cos(i*2*pi/m),.5+.49*sin(i*2*pi/m)) for i in range(m)]
 uv.extend([((k%8+.05+.9*u)/8,(k//8+.05+.9*v)/6) for u,v in (st or coords)])
def end(label):
 name=key+'_'+label
 m=bpy.data.meshes.new(name);m.from_pydata(verts,[],faces);m.materials.append(mat)
 m.uv_layers.new().data.foreach_set('uv',np.array(uv,dtype='f').ravel())
 bm=bmesh.new();bm.from_mesh(m);bmesh.ops.remove_doubles(bm,verts=list(bm.verts),dist=.00002);bm.to_mesh(m);bm.free();m.update()
 o=col.objects.get(name)
 if o:o.data=m
 else:o=bpy.data.objects.new(name,m);col.objects.link(o)
 verts.clear();faces.clear();uv.clear()
def box(x,y,z,l,w,h,k):
 b=[(x+i*l/2,y+j*w/2,z-h/2) for i,j in [(-1,-1),(1,-1),(1,1),(-1,1)]]
 t=[(u,v,z+h/2) for u,v,_ in b]
 for i in range(4):F([b[i-1],b[i],t[i],t[i-1]],k)
 F(t,k);F(b[::-1],k)
def tube(pts,r,k,n=5,t=None,caps=True):
 pts=list(map(V,pts));rings=[];a=None
 for i,p in enumerate(pts):
  d=(pts[min(i+1,len(pts)-1)]-pts[max(0,i-1)]).normalized()
  a=d.orthogonal().normalized() if a==None else (a-d*a.dot(d)).normalized()
  b=d.cross(a);rad=r if t==None else r+(t-r)*i/(len(pts)-1)
  rings.append([p+rad*(a*cos(j*2*pi/n)+b*sin(j*2*pi/n)) for j in range(n)])
 for lo,hi in zip(rings,rings[1:]):
  for i in range(n):F([lo[i-1],hi[i-1],hi[i],lo[i]],k)
 if caps:F(rings[0][::-1],k);F(rings[-1],k)
def pole(p,q,r,k,n=6,t=None):tube([p,q],r,k,n,t)
allropes=[];sails=[]
def rope(p,q,r=.018,sag=.0,k=21):
 pts=[p,q] if not sag else [V(p).lerp(V(q),i/5)-V((0,0,sag*sin(pi*i/5))) for i in range(6)]
 allropes.append((pts,r));tube(pts,r,k,4,caps=False)
def arc(x,y,z,w,h):return [(x,y+w*cos(i*pi/10),z+h*sin(i*pi/10)) for i in range(11)]
def band(fn,start,stop,num,k):
 for i in range(num):
  u=start+(stop-start)*i/num;v=start+(stop-start)*(i+1)/num
  F([fn(u,0),fn(v,0),fn(v,1),fn(u,1)],k)
def make(cau):
 global key,col
 key='GheCau' if cau else 'GheBau'
 name='1A • '+key+' | Lý Sơn'
 sc=bpy.data.scenes.get(name) or bpy.data.scenes.new(name)
 bpy.context.window.scene=sc
 col=bpy.data.collections.get('HTK_'+key)
 if not col:
  col=bpy.data.collections.new('HTK_'+key);sc.collection.children.link(col)
 rng=random.Random(52)
 L,W,H=(5.8,1.25,.79) if cau else (7.5,2,1.16)
 def width(u):return .058+(W-.058)*max(0,1-abs(u)**2.18)**.73
 def rail(u):return H+(.79 if cau else 1.04)*u*u+(.39 if cau else .68)*u**8+.126*u
 def deck(u):return rail(u)-(.23 if cau else .36)-.21*u**6
 def hull(u,s,a,b):return (L*u,s*width(u)*a,rail(u)+b)
 grid=[-1,-.975,-.935,-.88,-.8,-.7,-.58,-.43,-.25,0,.25,.43,.58,.7,.8,.88,.935,.975,1]
 def section(u,s):
  h=rail(u);lo=-.75+.43*u**4+.67*u**12
  def p(a,f):return (L*u,s*width(u)*a,lo+(h-.66-lo)*f)
  return [p(0,0),p(.41,.053),p(.74,.234),p(.925,.55),p(.99,1)]+[hull(u,s,a,b) for a,b in [(1,-.55),(1,-.5),(1,-.405),(1,-.363),(1,-.067),(.995,0),(.92,0),(.92,deck(u)-h)]]
 for s in [-1,1]:
  for a,b in zip(grid,grid[1:]):
   p,q=section(a,s),section(b,s)
   for i,k in enumerate([1,43 if cau else 2,43 if cau else 3,3,4,12,14,12,10 if a>=.58 or b<=-.58 else 9,6,7,3]):
    F([p[i],q[i],q[i+1],p[i+1]],k)
   for j in range(5):
    def pl(u,j):return (L*u,s*width(u)*.92*j/5,deck(u))
    F([pl(a,j),pl(b,j),pl(b,j+1),pl(a,j+1)][::s],4+((j+1)%3))
  for a,z,r,k in [(1,-.56,.052,2),(1,-.365,.028,12),(.978,.005,.055,5)]:
   tube([hull(u,s,a,z) for u in grid],r,k,5)
  for u in [-.84,-.65,-.46,-.22,0,.23,.46,.65,.84]:
   pole(hull(u,s,.89,deck(u)-rail(u)),hull(u,s,.951,-.003),.045,4)
 for u in [-1,1]:
  l,r=section(u,-1),section(u,1)
  for j in range(len(l)-1):F([l[j],r[j],r[j+1],l[j+1]],3)
  pole((L*u,0,.32),(L*u,0,rail(u)+.19),.112,8,8,.139)
  pole((L*u,0,rail(u)+.18),(L*u,0,rail(u)+.23),.145,12,8)
 end('01_ThanVaBe')
 # conform painted eye to the faceted planking, rounded at bow, narrow tip aft
 for s in [-1,1]:
  def eye(a,b,off):
   u=.798+.118*a
   i=next(i for i in range(len(grid)-1) if grid[i]<=u<=grid[i+1])
   v,w=grid[i:i+2];f=(u-v)/(w-v)
   return (L*u,s*(width(v)*(1-f)+width(w)*f+off),rail(v)*(1-f)+rail(w)*f-.236-.08*a+.222*b)
  for size,k,o in [(1.25,8,.018),(1.10,0,.028),(.944,17,.041)]:
   def upper(t):return size*.93*sin(t*pi)**.75*(.48+.75*t)
   band(lambda t,b:eye((2*t-1)*size,upper(t)*(b*2-1)+.26*(1-t),o),0,1,18,k)
  for cx,cy,rx,ry,k,o in [(.39,.065,.23,.73,0,.056),(.436,.05,.137,.55,16,.068),(.49,.315,.048,.15,17,.079)]:
   def dot(t):return eye(cx+rx*cos(t),cy+ry*sin(t),o)
   for i in range(16):F([eye(cx,cy,o),dot(i*pi/8),dot((i+1)*pi/8)],k)
  tube([eye(t,1.21-.44*t*t,.038) for t in [-1.13,-.69,-.22,.13,.58,.94]],.034,0,5,.012)
 end('02_MatGhe')
 # Rudder blade, tiller, stern shelter
 pole((-L-.12,0,-1.04),(-L-.21,0,rail(-1)+.46),.096,2,8)
 pole((-L-.21,0,rail(-1)+.34),(-.674*L,0,rail(-1)+.12),.078,4,8,.052)
 for i in range(3):
  box(-L-.245-i*.201,0,.022-.086*i,.208,.123,2.19-.22*i,3+i)
 for z in [-.78,.59]:box(-L-.437,0,z,.671,.152,.088,1)
 for u in [-.91,-.21,.36,.816]:
  box(L*u,0,rail(u)+.041,.147,width(u)*2+.54,.15,3)
  for side in [-1,1]:
   y=side*(width(u)+.193);box(L*u,y,rail(u)+.154,.105,.131,.32,4)
   pole((L*u,y,rail(u)+.12),(L*u,y,rail(u)+.18),.088,19)
 for dz in [.68,rail(-1)-.23]:
  pole((-L+.062,0,dz),(-L-.28,0,dz),.126,3,8)
  for k in [-.057,.057]:pole((-L-.18,0,dz+k-.018),(-L-.18,0,dz+k+.018),.147,19,8)
 end('03_LaiVaThen')
 # woven bamboo canopy over after hold
 aa,bb=(-.68,-.39) if cau else (-.702,-.326)
 def shade(f):
  u=aa+(bb-aa)*f
  return arc(L*u,0,H+.49-.16*f,width(u)*.835,.715 if cau else 1.036)
 for j in range(9):
  q=shade(j/9);w=shade((j+1)/9)
  for i in range(10):F([q[i],w[i],w[i+1],q[i+1]],23 if j%3 else 20)
 for f in [0,1/3,2/3,1]:
  p=shade(f);tube(p,.043,3,5)
  for v in [p[0],p[-1]]:pole(v,(v[0],v[1],deck(v[0]/L)),.046,3)
 for j in [0,2,5,8,10]:
  tube([shade(i/4)[j] for i in range(5)],.036,4,5)
 for j in [0,10]:
  a,b=shade(0)[j],shade(1)[j]
  F([a,b,(b[0],b[1],b[2]-.276),(a[0],a[1],a[2]-.276)],40)
  pole((a[0],a[1],a[2]-.214),(b[0],b[1],b[2]-.214),.018,20,4)
 end('04_MuiCot')
 # forward and main mast and smaller starboard mizzen; tilted yards
 rigs=[('Long',.27 if cau else .325,0,9 if cau else 10.75,4.35 if cau else 5.49,1.42 if cau else 1.97),('Mui',.816,0,7 if cau else 7.83,2.64 if cau else 3.22,.97 if cau else 1.25)]
 if not cau:rigs.append(('Lai',-.615,-1.735,6.43,2.75,1.01))
 for idx,(name,u,m,h,breadth,swing) in enumerate(rigs):
  x=u*L;z=rail(u)+.11
  if idx==2:
   box(x,-.042,z-.061,.183,4.067,.171,4)
   rope((x,m,z),(-.44*L,-width(-.44),rail(-.44)),.036)
  else:
   for sign in [-1,1]:box(x,sign*.133,(deck(u)+z+.66)*.5,.196,.137,z+.66-deck(u),4)
   box(x,0,z+.182,.22,.486,.104,19)
  tilt=.72 if idx==0 else .165
  def mast(t):return V((x+t*tilt,m,z+t*h))
  pole(mast(-.026),mast(1),.106 if idx==0 else .084,4,9,.055)
  for t in [.078,.115,.663,.932,.976]:
   pole(mast(t),mast(t+.009),.119-.044*t,19 if t<.9 else 8,8)
  pole(mast(.994),mast(1.016),.074,11,8,.036)
  # t from leading edge to leech, v from foot to peak
  def sail(t,v):
   u0=.187+.093*t;u1=.413+.521*t
   frac=u0*(1-v)+u1*v
   return V((x+tilt*frac+breadth*(.266-t*(.947+.10*v)),m-.114-swing*(t-.25)-(.098*breadth*sin(pi*t)*sin(pi*v)),z+h*frac))
  nx,nz=[(14,8),(9,7),(8,6)][idx]
  sails.append((name,[sail(j/nx,l/nz) for j in range(nx+1) for l in range(nz+1)],[(i,i+nz+1,i+nz+2,i+1) for i in range(nx*(nz+1)) if i%(nz+1)<nz]))
  for j in range(nx):
   for l in range(nz):
    def pt(a,b):return sail((j+a)/nx,(l+b)/nz)
    k=[24,32,24][idx]+min(7,max(0,int(5.75-3.3*sin(pi*j/nx)+.72*cos(j*4.6))))
    F([pt(0,0),pt(1,0),pt(1,1),pt(0,1)],k,[(0,l/nz),(1,l/nz),(1,(l+1)/nz),(0,(l+1)/nz)])
  for v in (0,1):
   a,b=sail(0,v),sail(1,v);d=(b-a).normalized()
   tube([a-.148*d]+[sail(t/6,v) for t in range(7)]+[b+.146*d],.059 if v else .044,4,6,.033)
  for t in (0,1):
   tube([sail(t,l/nz) for l in range(nz+1)],.024,22,4)
   for v in [0,1]:
    F([sail(t,v)+V((0,-.014,0)),sail(.085+.83*t,v)+V((0,-.014,0)),sail(t,.118+.764*v)+V((0,-.014,0))],22)
  for j in range(1,nx):
   t=j/nx;tube([sail(t,l/nz) for l in range(nz+1)],.008,22 if idx!=1 else 20,3,caps=False)
  for v in (0,1):
   t=.266/(.947+.10*v);p=sail(t,v);a=mast((p.z-z)/h)
   rope(a,p,.043,0,19)
  end('05_Buom'+name)
  # halyard, shrouds with wooden blocks and sheet
  for t in [.21,.77]:rope(mast(.96),sail(t,1),.019,.045,21)
  rope(mast(.92),mast(.07)+V((.185,.087,.0)),.016,.073,19)
  for sign in [-1,1]:
   for j,d in enumerate(([-.24,-.08] if idx==0 else [-.127]) if sign==1 else ([.006,.145] if idx==0 else [.048] if idx==1 else [-.103])):
    uu=u+d
    a=V(hull(uu,sign,1,.038));p=mast(.843-.06*j if sign==1 else .93-.05*j)
    pole(a-V((0,0,.15)),a+V((0,0,.229)),.052,3)
    a.z+=.154
    b=a.lerp(p,.074)
    pole(b,b.lerp(p,.023),.065,5,7,.054)
    rope(b,p,.018,.014)
    for dx in [-.036,.036]:rope(a,b+V((dx,0,0)),.013,0,19)
  rope(sail(1,0),hull(max(-.94,u-.51),-1,.94,.071),.021,.114,2)
  if idx==1:rope(mast(.87),(L,-.082,rail(1)+.13),.02,.069)
  if idx==2:
   pole((-L,0,rail(-1)-.12),(-L-1.38,-.503,rail(-1)+.008),.067,3)
   rope(mast(.93),(-L-1.38,-.503,rail(-1)+.008),.017,.045)
  if idx==0:
   # rope ladder on port shrouds
   for i in range(1,14):
    r=i*.048+.021
    def sh(j):
     uu=u+[-.24,-.08][j]
     return (V(hull(uu,1,1,.192))).lerp(mast(.843-.06*j),r)
    rope(sh(0),sh(1),.017,0,19)
   # narrow wind telltale
   for j in range(8):
    def penn(i,t):
     f=i/8
     return mast(.992)+V((-1.67*f,.196*sin(7*f),.106*sin(7*f)-.225*f-t*(.244-.17*f)))
    F([penn(j,0),penn(j+1,0),penn(j+1,1),penn(j,1)],10 if j%3 else 9)
  end('06_Day'+name)
 # gear
 for u,y0 in [(-.083,-W*.53),(-.147,W*.396),(.562,W*.35)]:
  x=L*u;z=deck(u)
  for j in range(3):
   p=[(x+(.185+j*.042)*cos(t*pi/9),y0+(.135+j*.037)*sin(t*pi/9),z+.044+.033*j) for t in range(19)]
   tube(p,.025,19,5)
 for u,yy in [(-.14,-.04),(.498,-.31),(.588,-.29)]:
  x=L*u;y0=yy*W;z=deck(u)
  for h,r,top,k in [(0,.135,.201,44),(.248,.201,.156,45),(.338,.155,.089,44),(.397,.099,.113,47)]:
   endh={0:.248,.248:.338,.338:.397,.397:.431}[h]
   pole((x,y0,z+h),(x,y0,z+endh),r,k,9,top)
  pole((x,y0,z+.432),(x,y0,z+.464),.105,23,9)
 for side in [-1,1]:
  for j in range(2 if cau else 1):
   yy=side*(W*.765-j*.125)
   pole((-L*.23,yy,H+.015),(.274*L,yy,H+.159),.033,5)
   pole((L*.21,yy,H+.142),(.328*L,yy,H+.214),.039,6,5,.106)
 for s in [-1,1]:
  for u in [-.302,.433]:
   q=V(hull(u,s,.997,.10))
   pole(q-V((0,0,.24)),q+V((0,0,.12)),.061,3)
   for j in range(3):
    tube([(q.x+.119*cos(i*pi/7),q.y+s*(.059+j*.03),q.z-.284+.295*sin(i*pi/7)) for i in range(15)],.019,19,4)
   pole(q+V((0,0,.024)),q+V((0,0,.089)),.079,20)
 # hatch in middle hold, tied provision bundles
 for u,w in [(.113,.74),(-.268,.46)]:
  x=u*L;z=deck(u)
  box(x,0,z+.071,w*1.55,W*.87,.141,2)
  for j in range(6):box(x+w*(j-2.5)*.246,0,z+.156,w*.237,W*.807,.041,22 if j%2 else 5)
  for side in [-1,1]:box(x,side*.31*W,z+.187,w*1.52,.064,.046,3)
 if not cau:
  for i in range(3):
   x=-1.5;z=deck(-.2)+.202+.277*(i==2);y=-.86+(.34 if i==1 else .17 if i==2 else 0)
   pole((x-.466,y,z),(x+.466,y,z),.179,40 if i==2 else 23,9)
   for dx in [-.275,.275]:pole((x+dx-.023,y,z),(x+dx+.023,y,z),.189,19,9)
 end('07_TiepTe')
 print(key,len(col.objects),sum(len(o.data.loop_triangles) for o in col.objects))
 from mathutils.bvhtree import BVHTree
 for name,v,p in sails:
  bvh=BVHTree.FromPolygons(v,p)
  for pts,r in allropes:
   for a,b in zip(pts,pts[1:]):
    a,b=V(a),V(b);d=(b-a).normalized()
    pos,_,_,distance=bvh.ray_cast(a+d*.05,d,(b-a).length-.10) if (b-a).length>.1 else (None,)*4
    if pos:print('HIT',name,*[tuple(round(i,2) for i in x) for x in (pos,pts[0],pts[-1])])
 sails.clear();allropes.clear()
 return sc,col
gb,bau=make(False)
gc,cau=make(True)
bpy.context.window.scene=gb

