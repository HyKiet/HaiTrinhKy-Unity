import bpy,math,random,json,os
from math import sin,cos,pi
random.seed(1836)
root=r'C:\Users\Admin\Documents\KLTN\hai-trinh-ky'
scene=bpy.data.scenes.new('1A | Cù Lao Ré • Học liệu')
result={}
def form(x,y,z,w,d,h,n,colors,lean=0):
    start=len(verts)
    for j,(r,b) in enumerate([(1,0),(.87,.64),(.55,1)]):
        for i in range(n):
            a=2*pi*i/n
            k=r*random.uniform(.88,1.1)
            verts.append((x+w*cos(a)*k+b*lean,y+d*sin(a)*k,z+h*b))
    for j in range(2):
        for i in range(n):
            a=start+j*n+i
            b=start+j*n+(i+1)%n
            face([a,b,b+n,a+n],colors[j+(i%4==1)])
    face(list(range(start+2*n,start+3*n)),colors[-1])
def face(ids,c):
    faces.append(ids); colors.append(c)
def save(name):
    m=bpy.data.meshes.new(name)
    m.from_pydata(verts,[],faces);m.update()
    o=bpy.data.objects.new(name,m);scene.collection.objects.link(o)
    o.location.x=len(result)*22
    for c in dict.fromkeys(colors):
        mat=bpy.data.materials.new('Mực '+c)
        mat.use_nodes=True
        rgba=tuple((int(c[i:i+2],16)/255)**2.2 for i in [0,2,4])+(1,)
        next(q for q in mat.node_tree.nodes if q.type=='BSDF_PRINCIPLED').inputs['Base Color'].default_value=rgba
        mat.diffuse_color=rgba;m.materials.append(mat)
    for p,c in zip(m.polygons,colors):p.material_index=list(dict.fromkeys(colors)).index(c)
    m.calc_loop_triangles()
    result[name]=[ [round(v,3) for v in (m.vertices[i].co.x,m.vertices[i].co.z,-m.vertices[i].co.y)] + [colors[t.polygon_index]] for t in m.loop_triangles for i in t.vertices ]
    verts.clear();faces.clear();colors.clear()
verts=[];faces=[];colors=[]
wood=['492834','864631','dc9150']
form(0,0,-.35,.85,.85,1.2,9,wood)
form(0,0,.4,.83,.83,.28,9,['db903d','ffe6a1','fff0c4'])
form(0,0,.65,.12,.12,3.6,6,wood)
form(0,0,4.16,.19,.19,.28,6,['e69a34','ffcc58','fff5ad'])
for k,c in enumerate(['a83029','e84a2e','ffcf58']):
    a=len(verts);x=k*.75
    verts.extend([(x,.15*sin(x*3),4-.15*x),(x,.15*sin(x*3),2.55+.32*x),(x+.75,.15*sin((x+.75)*3),2.55+.32*(x+.75)),(x+.75,.15*sin((x+.75)*3),4-.15*(x+.75))])
    face([a,a+1,a+2,a+3],c)
save('Phao')
for i in range(10):
    x,y=random.uniform(-3,3),random.uniform(-2,2)
    form(x,y,-.55,1.6,1.25,random.uniform(.7,1.9),6,['284353','7d5151','df916a'],.35)
    if i%2:form(x,y,.25,1,.85,1,7,['973948','e26e52','ffc393'],.45)
save('Ran')
form(0,0,-.6,10,6,1.7,17,['198a91','dea55b','ffe5a0'])
form(0,0,.8,7,4,1,14,['667137','97b240','c2ce60'])
for i in range(11):
    x,y=random.uniform(-5,5),random.uniform(-2,2)
    h=random.uniform(1,3)
    form(x,y,1,.25,.25,h,5,wood,.5)
    form(x+.5,y,h+1,1.85,1.45,1.7,7,['174f50','338456','96bf47'],.38)
save('Con')
bpy.data.libraries.write(os.path.join(root,'..','HTK-1B','HaiTrinh1A.blend'),{scene},compress=True)
with open(os.path.join(root,'src/scenes3d/haiTrinh.json'),'w') as f:json.dump(result,f,separators=(',',':'))
print({k:len(v)//3 for k,v in result.items()})
