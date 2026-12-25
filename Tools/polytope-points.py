"""Blender -b --factory-startup -P Tools/polytope-points.py"""
import os,sys,importlib,json,math,random
import numpy as np
sys.path.insert(0,os.path.dirname(__file__))
from co_cat_1b import meadow
m=importlib.import_module('dung-co-da')
h=m.mat_dat('DiaHinh.fbx','DiaHinh')
mask=meadow()
data=json.load(open('Tools/cho-co-cay.json'))['1B']
r=random.Random(1835)
os.makedirs('ArtSource/Nature',exist_ok=True)
with open('ArtSource/Nature/points.csv','w') as f:
 def emit(kind,x,y,size):
    base=h(x,y)
    if base<.12:return
    print(kind,*[round(v,4) for v in (-x,base,-y,size,r.uniform(0,360))],sep=',',file=f)
 def clear(x,y,d):
    a=np.arange(8)*math.pi/4
    return mask(np.float64(x),np.float64(y)) and mask(x+d*np.cos(a),y+d*np.sin(a)).all()
 for x,y,z,w,d,t in data['bui']:
    if clear(x,y,.48):emit('BuiThap',x,y,max(.65,t)*r.uniform(.88,1.22))
 for x,y,z,n in data['co']:
    if not clear(x,y,.63):continue
    scale=.39+.066*math.sin(x*.74+y*.52)
    emit('CoCat',x,y,scale*r.uniform(.88,1.17))
    if r.random()<.049:
        for j in range(r.randint(2,5)):
            a,b=x+r.uniform(-.54,.54),y+r.uniform(-.54,.54)
            if clear(a,b,.32):emit('MuongBien',a,b,r.uniform(.34,.6))
 for x,y,z,*_ in data['hoa']:
    if clear(x,y,.41):emit('MuongBien',x,y,.52)
