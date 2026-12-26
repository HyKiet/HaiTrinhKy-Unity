"""Năm bản tóm tắt dùng trong game, cùng dữ liệu với câu đố dựng trạm."""
import os, json, math
import bpy
from hinh import Hinh, T, SON
from giay import Giay

def giay_bay():
    paper = Hinh('GiayBay')
    def corner(i,j):
        u,v = i/8,j/12
        r = max(0, u+v-1.74)
        w = .31 if i not in (0,8) else .31+.002*math.sin(23*v)
        x = (2*u-1)*w - 1.15*r*r
        y = (.5-v)*.86 + r*r
        z = .046*math.sin(6*v+.7*u)+.025*(u-.4)**2+.019*abs(v-.49)+r*.45
        return (x,y,z),(u,1-v)
    for i in range(8):
        for j in range(12):
            quad=[corner(i,j),corner(i,j+1),corner(i+1,j+1),corner(i+1,j)]
            paper.tam([a for a,b in quad],SON,uv=[b for a,b in quad])
    return paper

def phieu(root):
    folder=os.path.join(root,'Assets','HaiTrinhKy')
    out=os.path.join(folder,'Art','Resources','PhieuTram')
    os.makedirs(out, exist_ok=True)
    with open(os.path.join(folder,'Data','loi-choi-moi.json'),encoding='utf-8-sig') as f:
        data = next(d['dung']['giay'] for d in json.load(f).values() if isinstance(d,dict) and 'dung' in d and 'choGiay' in d['dung'])
    folder=os.path.join(root,'ArtSource','Ch2','QuanTrac')
    os.makedirs(folder, exist_ok=True)
    paper=bpy.data.objects['GiayBay']
    for i,(ma,d) in enumerate(data.items()):
        red,ink,teal='#973729','#44311c','#175353'
        g=Giay(600,832,'#fff0ce',840+i)
        def rule(y,w=1,col=ink,a=.58,x=58,end=542): g.net([(x,y),(end,y)],w,col,a)
        for b,w in [(25,3),(33,1.5)]:
            g.net([(b,b),(600-b,b),(600-b,832-b),(b,832-b),(b,b)],w,ink,.73)
        def text(y,s,n,c=ink):
            g.chu(300,y,s,n,c,neo='CENTER')
        text(89,'HỒ SƠ  •  BIỂN ĐÔNG',37,teal)
        rule(109,3,teal)
        text(214,d['nam'],75 if len(d['nam'])>6 else 108,red)
        rule(243,2,ink,.55,178,422)
        def wrap(s,limit):
            line=''
            for word in s.split():
                if len(line)+len(word)>limit:
                    yield line
                    line=''
                line=(line+' '+word).strip()
            yield line
        for j,line in enumerate(wrap(d['ten'],19)): text(313+54*j,line,47)
        for j in range(4): rule(470+j*55,1.5,teal,.42)
        for j,line in enumerate(wrap(d['tom'],24)): text(460+j*55,line,35,teal)
        g.chu(65,719,'TRÍCH YẾU',30,ink)
        rule(736,2,ink,.8,67,264)
        g.chu(66,771,'Tư liệu   /   0'+str(i+1),26,red)
        for radius,w in [(65,6),(56,2),(47,1)]:
            g.vong(449,697,radius,w,red,.86)
        g.chu(449,711,'0'+str(i+1),49,red,neo='CENTER')
        for x in [72,78,515,521]:
            g.net([(x,36),(x+8,58)],3,red,.75)
        for y in [395,398]: rule(y,3,ink,.08,5,595)
        import numpy as np
        im=bpy.data.images.new(ma,g.w,g.h,alpha=False)
        im.pixels.foreach_set(np.concatenate([np.clip(g.a[::-1],0,1),np.ones((g.h,g.w,1))],2).astype(np.float32).ravel())
        im.filepath_raw=os.path.abspath(os.path.join(out,ma+'.png'))
        im.file_format='PNG'
        im.save()
        im.pack()
        mat=bpy.data.materials.new(ma)
        mat.use_nodes=True
        tex=mat.node_tree.nodes.new('ShaderNodeTexImage')
        tex.image=im
        mat.node_tree.links.new(tex.outputs['Color'],mat.node_tree.nodes.get('Principled BSDF').inputs['Base Color'])
        o=paper.copy()
        o.data=paper.data.copy()
        o.data.materials[0]=mat
        o.location.x=.68*(i-2)
        o.name=ma
        bpy.context.collection.objects.link(o)
    bpy.context.collection.objects.unlink(paper)
    scene=bpy.context.scene
    scene.display.shading.color_type='TEXTURE'
    for area in bpy.context.screen.areas:
        if area.type=='VIEW_3D':
            area.spaces.active.shading.color_type='TEXTURE'
            area.spaces.active.region_3d.view_distance=3
    bpy.context.preferences.filepaths.save_version=0
    bpy.ops.wm.save_as_mainfile(filepath=os.path.abspath(os.path.join(folder,'GiayTo.blend')),copy=True,compress=True)

