"""Blender -b --factory-startup -P Tools/ch1-phao.py. Keep the original Con/Ran nodes."""
import os,sys,bpy,math
from math import sin,cos,pi
sys.path.insert(0,os.path.dirname(__file__))
from khoi import Khoi,hx
from mathutils import Vector
import numpy as np
root=os.path.abspath('Assets/HaiTrinhKy/Art/Models/Web/HaiTrinh.fbx')
out=os.path.abspath('ArtSource/Ch1_Stylized/HaiTrinh')
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=root,colors_type='LINEAR')
src=bpy.data.objects['Phao']
k=Khoi()
def lathe(profile,n):
    for (z,r,c),(top,r2,c2) in zip(profile,profile[1:]):
        V=[];F=[];N=[];C=[]
        for i in range(n):
            t=i*2*pi/n
            for a,b,col in [(z,r,c),(top,r2,c2)]:
                V.append([cos(t)*b,sin(t)*b,a])
                N.append([cos(t),sin(t),(r-r2)/(top-z)])
                C.append(hx('#'+col))
            j=i*2;b=(j+2)%(2*n);F.extend([(j,b,b+1),(j,b+1,j+1)])
        k.them('VC',V,F,N,C)
lathe([(-.35,.54,'533731'),(.06,.84,'925034'),(.14,.84,'FFE2A3'),(.25,.77,'E75528'),(.48,.59,'DC4127'),(.51,.57,'FBC561'),(.57,.26,'ECA749'),(.59,.015,'974833')],14)
lathe([(.56,.115,'553A30'),(.73,.106,'82583B'),(4.37,.064,'C68742'),(4.44,.008,'F1C761')],9)
for z in [.63,.72,2.87,4.19]:
    lathe([(z,.107,'663323'),(z+.036,.124,'FECC75'),(z+.075,.109,'D08743')],9)
for j in range(3):
    V=[];N=[];F=[];C=[]
    for i in range(9):
        t=i/8
        for v in [0,1]:
            h=[0,.105,.89,1][j+v]
            V.append([.061+2.17*t,.16*sin(8*t)+.024*h,4.22-1.25*h+.155*sin(6*t)-.12*t+.21*t*h])
            C.append(hx('#'+(['F3A446','DB3522','FDB740'][j]))*(.85+.15*cos(8*t)))
            N.append([.55*cos(t*8),-1,.1])
        if i:
            a=2*i;F.extend([(a-2,a-1,a),(a,a-1,a+1)])
    k.them('VC',V,F,N,C)
tmp,n=k.luoi('PhaoNew')
old=src.data;src.data=tmp.data;old.name='old';src.data.name='Phao'
bpy.data.objects.remove(tmp,do_unlink=True)
print('phao',n)
bpy.data.libraries.write(out+'.blend',{bpy.context.scene},fake_user=True,compress=True)
bpy.ops.export_scene.fbx(filepath=out+'.fbx',object_types={'MESH'},apply_scale_options='FBX_SCALE_ALL',colors_type='LINEAR',bake_anim=False)
