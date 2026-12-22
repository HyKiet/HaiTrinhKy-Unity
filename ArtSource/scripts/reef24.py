"""Blender --background --factory-startup --python reef24.py"""
from pathlib import Path
from math import sin, cos, pi, hypot, radians
import bpy, re, json
root=Path(__file__).resolve().parent
src=root.parent/'hai-trinh-ky'/'src'
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
groups={}
for key,title in [('hoang-sa','Hoàng Sa'),('truong-sa','Trường Sa')]:
    groups[key]=bpy.data.collections.new(title)
    scene.collection.children.link(groups[key])
# Long/short radii, bearing on the tabletop, asymmetry and spit
profiles={
'hoang-sa':(1.34,1.11,-23,.065,.04),'quang-anh':(1.62,.76,0,.16,.17),
'huu-nhat':(1.19,.94,28,.08,.13),'duy-mong':(1.3,.87,-34,.12,-.19),
'quang-hoa':(1.46,.84,-52,.08,.2),'luoi-liem':(1.52,.99,-28,.12,.06),
'phu-lam':(1.32,1.03,-31,.12,.12),'dao-cay':(1.14,.96,17,.15,.12),
'dao-bac':(1.55,.73,32,.11,.22),'tri-ton':(1.35,.96,3,.12,-.04),
'song-tu-tay':(1.43,.91,-42,.13,.1),'son-ca':(1.58,.78,-36,.09,.2),
'nam-yet':(1.66,.69,3,.045,.08),'sinh-ton':(1.53,.81,-6,.07,-.16),
'truong-sa-lon':(1.12,1.09,-52,.0,0),'ts-ran-1':(1.33,1,-42,.15,.05),
'gac-ma':(1.37,.92,31,.21,.08),'co-lin':(1.52,.86,54,.09,.14),
'len-dao':(1.64,.74,-20,.12,.18)}
out={}
defs=list(re.findall(r"id: '([^']+)'.*?group: '([^']+)', x: ([-.\d]+), z: ([-.\d]+), r: ([.\d]+), kind: '(\w+)'",(src/'content/archipelago.ts').read_text('utf8')))
for idx,(name,group,x,z,r,kind) in enumerate(defs):
    x,z,r=map(float,(x,z,r))
    reef=kind=='reef'
    cay=kind=='cay'
    hs=name=='hoang-sa'
    ts=name=='truong-sa-lon'
    phase=idx*2.4
    rx,rz,angle,bend,tip=profiles.get(name,(1.39,.87,idx*73,.15,.13))
    t=radians(angle)
    n=48 if r>.3 else 36 if r>.15 else 22
    top=.087 if cay else min(.148,.076+r*.36)
    beach=min(.082,.058+r*.12)
    palette=['599d90','e2af87','fff4cc'] if reef else ['89503a','191521','d7985a','ffe1a0','fff1c7','f7cd89' if cay else '408560','ffedb6' if cay else '8cc765']
    rings=[[] for _ in palette]+([[]] if reef else [])
    for i in range(n):
        a=i*2*pi/n
        m=1+bend*cos(3*a+phase)+.051*sin(5*a-phase)+.026*cos(8*a+phase)
        if ts: m=1.62/(1.18+.34*cos(3*a))+.02*sin(7*a)
        u=rx*cos(a)*m*(1+tip*cos(a))
        v=rz*sin(a)*m+.11*cos(2*a+phase)
        dx,dz=u*cos(t)-v*sin(t),v*cos(t)+u*sin(t)
        d=hypot(dx,dz)
        if hs or ts: d=max(1.13,d)
        if name=='quang-anh' and dx>0: d*=.73
        if name=='dao-bac': d*=.83
        def ring(j,k,h):
            rings[j].append((dx/hypot(dx,dz)*k*r,-dz/hypot(dx,dz)*k*r,h))
        if reef:
            # Two passes through the windward rim, with a shallow inner apron
            h=.001+.024*sin(2*a+phase)+.014*cos(5*a-phase)+.012*sin(9*a)
            if name=='luoi-liem' and sin(a)<.12: h=-.034
            w=.17+.065*sin(3*a+phase)
            for _,_,cx,cz,rad,typ in defs:
                if typ!='reef' and hypot(x+dx*r*(1-w)-float(cx),z+dz*r*(1-w)-float(cz))<1.64*float(rad)+.048:
                    h=-.05
            ring(0,d,-.046)
            ring(1,d*(1-w*.52),h-.013)
            ring(2,d*(1-w),h)
            ring(3,d*(1-w*1.7),-.042)
        else:
            edge=.763+.04*sin(3*a)+.026*cos(5*a) if hs else d*(.72+.075*sin(a+phase)+.033*cos(4*a))
            lawn=min(edge-.038,.69+.105*max(0,-dx)+.035*sin(4*a)) if hs else max(.66,edge-.084) if ts else edge*.82
            edge=max(edge,lawn+.04)
            ring(0,d*1.09,-.035)
            ring(1,d*1.015,.019)
            ring(2,d*.99,.027)
            ring(3,d*.948,.041+.008*sin(4*a))
            ring(4,d*.89,beach)
            ring(5,edge,beach)
            ring(6,lawn,top)
    verts=sum(rings,[])
    faces=[]
    for j in range(len(rings)-1):
        for i in range(n):
            k=j*n+i
            b=j*n+(i+1)%n
            faces.extend([(k,k+n,b),(k+n,b+n,b)])
    if not reef:
        verts.append((0,0,top))
        faces.extend([(6*n+i,7*n,6*n+(i+1)%n) for i in range(n)])
    mesh=bpy.data.meshes.new(name)
    mesh.from_pydata(verts,[],faces)
    mesh.update()
    obj=bpy.data.objects.new(name,mesh)
    obj.location=(x,-z,0)
    groups[group].objects.link(obj)
    attr=mesh.color_attributes.new(name='Gouache',type='BYTE_COLOR',domain='CORNER')
    for p in mesh.polygons:
        col=bytes.fromhex(palette[p.index//(2*n)])
        for loop in p.loop_indices: attr.data[loop].color_srgb=(*(c/255 for c in col),1)
    # Mesh vertex order = outer to inner rings; export in Three.js coordinates
    out[name]={'n':n,'colors':['#'+c for c in palette],'xyz':[round(v*10000) for pt in mesh.vertices for v in (pt.co.x,pt.co.z,-pt.co.y)]}
assert len(out)==26,len(out)
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        space=area.spaces.active
        space.shading.color_type='VERTEX'
        space.overlay.show_floor=False
        space.region_3d.view_distance=8
        space.region_3d.view_location=(1.6,0,0)
        space.region_3d.view_perspective='ORTHO'
bpy.ops.wm.save_as_mainfile(filepath=str(root/'HoangSa-TruongSa.blend'))
(src/'engine3d/diorama/isles.json').write_text(json.dumps(out,separators=(',',':'))+'\n')
