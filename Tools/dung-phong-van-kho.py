"""Blender -b --factory-startup -P Tools/dung-phong-van-kho.py"""
import bpy
import runpy
from pathlib import Path
from math import pi
from random import Random

kit = runpy.run_path(str(Path(__file__).with_name('dung-van-kho.py')))
box, lathe, export = (kit[k] for k in ('box','lathe','export'))
rng = Random(48860)
gold, teak, dark, honey, teal, paper = 'E1AD55','884831','492B2B','B97444','1D5255','F7DEAC'
books = ['A23D2C','266360','255267','CD903F','63403C','E5BE80','4E7056']
# Blender Y faces the reader, Unity Z points into the shelves.
def plank(name,x,y,z,w,d,h,c,b=.009):
    return box(name,(x,y,z),(w,d,h),c,b)

def shelf(x,z):
    for j in range(10):
        xx=x-.9+j*.20
        h=rng.uniform(.34,.53)
        c=rng.choice(books)
        plank('So',xx,.02,z+h/2,.182,.43,h,c)
        for dz in [.068,h-.07]:
            plank('Gay',xx,.243,z+dz,.168,.018,.022,gold,.003)
        if j%3==1:
            plank('Nhan',xx,.247,z+h*.56,.109,.016,.092,paper,.003)

plank('Lung',0,-.32,1.83,2.3,.12,3.66,dark)
for x in [-1.09,1.09]:
    plank('Tru',x,0,1.81,.14,.79,3.62,teak)
    plank('Soi',x,.409,1.88,.04,.028,3.27,honey)
for z in [.1,.82,1.56,2.22,2.88,3.54]:
    plank('Ngan',0,0,z,2.27,.78,.088,honey)
for z in [.47,1.88]:
    for x in [-.5,.5]:
        plank('Tu',x,.29,z,.97,.17,.56,teak)
        plank('Mat',x,.39,z,.85,.05,.43,honey)
        plank('The',x,.43,z,.34,.04,.13,gold)
        plank('Giay',x,.455,z,.28,.02,.082,paper)
for z in [2.27,2.93]: shelf(0,z)
plank('De',0,0,.09,2.49,.91,.165,dark)
plank('Noc',0,0,3.66,2.51,.91,.16,teak)
plank('Nep',0,0,3.57,2.43,.92,.042,gold)
export('TuVanKho','Lung')

plank('Day',0,0,.052,1.99,.69,.09,dark)
plank('Nganke',0,.34,.335,2.01,.105,.635,teak)
plank('O',0,.405,.335,1.84,.04,.508,honey)
plank('The',0,.433,.425,.58,.02,.166,gold)
plank('TheChu',0,.448,.425,.52,.02,.121,paper)
for x in [-.966,.966]:
    plank('Hong',x,0,.2,.06,.66,.35,teak)
for x in [-.22,.22]:
    plank('Chot',x,.49,.232,.057,.14,.069,gold)
plank('TayNam',0,.56,.232,.502,.055,.065,gold)
export('NganKeo','Day')

plank('Bia',0,0,.025,.65,.43,.05,'AC462C')
plank('Giay',0,0,.083,.617,.414,.075,paper)
plank('BiaTren',0,0,.14,.65,.432,.046,'CC8640')
plank('The',.124,.08,.168,.261,.136,.013,'FAE6C2')
plank('Day',-.129,0,.09,.052,.443,.18,'963830')
plank('Buoc',0,0,.089,.661,.039,.18,'963830')
lathe('Niem',(-.129,0,.177),[(0,.064),(.02,.061),(.03,.051)],'A8291B')
export('TapHoSo','Bia')

plank('Ban',0,0,.95,2.62,1.35,.13,honey,.035)
plank('Da',0,0,1.025,2.17,1.07,.02,teal)
plank('Vien',0,0,.88,2.52,1.26,.04,gold)
for x in [-1.08,1.08]:
    for y in [-.49,.49]:
        plank('Chan',x,y,.45,.19,.19,.9,teak)
        plank('Nep',x,y,.14,.215,.215,.072,gold)
plank('Yem',0,-.39,.63,2.4,.16,.48,teak)
lathe('Den',(-.88,-.37,1.04),[(0,.2),(.06,.21),(.09,.11),(.13,.045),(.65,.039),(.73,.073)],gold)
lathe('Chao',(-.88,-.37,1.65),[(0,.318),(.08,.309),(.22,.2),(.27,.05)],'317767')
lathe('Nep',(-.88,-.37,1.64),[(0,.321),(.04,.327)],gold)
lathe('Bong',(-.88,-.37,1.56),[(0,.078),(.045,.13),(.08,.135)],'FFF0A7')
for i in range(4):
    box('Sach',(.81,-.19,1.09+i*.11),(.59,.56,.105),books[i],.016,i*.11)
export('BanTraCuu','Ban')

plank('Tuong',0,-4.6,2.65,13,.22,5.5,'E2B772')
for k in range(23):
    plank('Van',0,-4.25+k*.64,-.064,13,.637,.125,rng.choice(['AE734A','A97046','975E3E']),.005)
for x in [-6.21,6.21]:
    plank('Vach',x,2.4,2.65,.16,14,5.45,'D8B077')
    for y in [-4,-1,2,5,8]:
        plank('Cot',x*.975,y,2.65,.24,.21,5.3,teak)
    for z in [.24,1.27,4.58]:
        plank('Go',x*.976,2.4,z,.17,14,.16,teak)
for x in [-4.74,4.74]:
    plank('Kinh',x,-4.43,2.51,2.26,.082,3.3,'A6D7CC')
    for k in range(5):
        plank('Song',x-1.12+k*.56,-4.35,2.51,.072,.12,3.36,honey)
    for k in range(4):
        plank('GoNgang',x,-4.35,.86+k*1.1,2.28,.13,.082,honey)
    plank('Bac',x,-4.26,.79,2.43,.5,.115,teak)
for z in [4.01,4.45,5.15]:
    plank('Xa',0,-4.35,z,12.5,.3,.17,teak)
plank('Tran',0,2.4,5.4,13,14,.12,dark)
for y in [-2.6,1.1,4.8,8]:
    plank('Dam',0,y,5.17,13,.26,.36,teak)
plank('Tham',0,.69,.009,4.25,9.06,.016,'77302A')
for x in [-1.91,1.91,-1.79,1.79]:
    plank('Vien',x,.69,.02,.043,9.05,.007,gold,.001)
for x in [-3,0,3]:
    lathe('DenTreo',(x,-1.2,4.25),[(0,.22),(.065,.29),(.32,.18),(.36,.04),(.92,.03)],gold)
    lathe('Bong',(x,-1.2,4.15),[(0,.12),(.07,.21),(.13,.22)],'FFF5CB')
export('PhongVanKho','Tuong')
for name,x in [('BanTraCuu',-3.6),('TuVanKho',0),('NganKeo',0),('TapHoSo',0)]:
    bpy.data.objects[name].location=(x,-3.85 if not x else 0,{'NganKeo':.87,'TapHoSo':1}.get(name,0))
bpy.ops.wm.save_as_mainfile(filepath=str(kit['src']/'PhongVanKho.blend'),compress=True)
