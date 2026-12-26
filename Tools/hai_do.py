"""Lược đồ trò chơi, không theo tỉ lệ. Trục bờ – Cù Lao Ré – Bãi Cát Vàng.
Tư liệu về xứ Quảng Nam, Đỗ Bá (1686) và địa hình đảo Lý Sơn:
https://baotanglichsu.vn/VI/Articles/3091/16530/cac-bao-tang-trong-nuoc-tich-cuc-tuyen-truyen-gioi-thieu-ve-chu-quyen-bien-djao-cua-viet-nam-bang-hoat-djong-trung-bay-chuyen-dje-trien-lam.html
https://baotanglichsu.vn/VI/Articles/3127/71372/di-chi-xom-oc-ly-son-quang-ngai.html
Chạy Blender -b --factory-startup -P Tools/hai_do.py để xuất riêng T_HaiDo.
"""
import os, sys
from math import pi, cos, sin
import numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from giay import Giay

def hai_do():
    g = Giay(1920, 1200, '#f4dfad', 1686)
    r = g.r
    ink, red, sea, hill, gold = '#4a3624','#a34224','#285963','#566846','#ce9144'
    def line(p, w=2, col=ink, a=.86, jit=.48):
        g.net(np.array(p)*12, w, col, a, jit)
    def fill(p,col,a=1):
        g.to(np.array(p)*12,col,a)
    def ring(x,y,d,w=2,col=ink,a=.9):
        g.vong(x*12,y*12,d*12,w,col,a,72)
    def contour(p,dev=.19):
        out=[]
        for a,b in zip(p,p[1:]):
            for t in np.arange(0,1,.25):
                out.append(np.array(a)*(1-t)+np.array(b)*t+r.normal(0,dev,2))
        return np.array(out+[p[-1]])
    # Mực nước, vân giấy và các đường phương vị mờ.
    g.a *= [.98,.98,.97]
    coast=contour([(30,2),(29,6),(32,10),(31,12),(35,16),(34,18),(37,19),(36,22),(33,23),(32,27),(35,30),(35,33),(38,34),(38,36),(36,37),(36,40),(38,43),(37,46),(39,48),(38,50),(41,55),(40,60),(43,65),(42,68),(45,72),(44,75),(48,80),(49,86),(53,90),(51,92),(54,98)])
    fill([*coast,(158,98),(158,2)],'#699e95',.215)
    for x,y in [(138,79),(49,18)]:
        for a in np.arange(0,pi,pi/12):
            d=np.array([cos(a),sin(a)])*180
            line([(x,y)-d,(x,y)+d],1.4,sea,.16,0)
    for i in range(250):
        x,y=r.uniform(37,155),r.uniform(5,95)
        if (x<54 and y>58) or (x>105 and y<12) or (x-138)**2+(y-79)**2<210: continue
        l=r.uniform(1,3.9)
        for j in range(r.integers(1,4)):
            line([(x+t*l+j*.52,y+j*.46+.23*sin(t*2*pi)) for t in np.arange(0,1.45,.1)],1.35,sea,.4,.24)
    for d in (4,2.8,1.9,1.1,.55):
        line(coast+[d,0],1.8,sea,.44)
    fill([(2,2),*coast,(2,98)],'#dda458',.58)
    line(coast,4)
    # Hai cửa sông, các dãy núi chồng lớp và làng ven biển.
    for path in [[(2,27),(10,29),(14,34),(22,33),(25,36),(31,34),(37,36)],[(2,64),(11,61),(20,65),(28,62),(31,65),(37,64),(43,66)]]:
        p=contour(path)
        line(p,15,ink,.74);line(p,11,'#8daca1',1)
    def peak(x,y,h):
        p=[(x+h*u,y+v*h) for u,v in [(-1,0),(-.61,-.38),(-.25,-.94),(0,-1),(.32,-.71),(.63,-.24),(1,0)]]
        fill(p,hill,.8)
        fill([p[0],p[1],p[2],p[3],(x-h*.37,y-h*.09)],'#ebcd8a',.82)
        line(p,2.2)
        for t in range(7):
            u=t/10
            line([(x+h*(u-.12),y-h*(.92-u)),(x+h*(u+.17),y-h*.1)],1.6,ink,.65)
        line([(x-h,y),(x+h*.91,y)],1.2,ink,.56)
    for x,y,h in [(12,16,7),(21,19,5),(9,22,6),(16,24,5),(26,27,3),(9,38,4),(12,44,5),(10,60,3),(15,75,8),(26,76,6),(35,80,5),(9,83,5),(22,84,6),(32,89,6),(42,92,4)]:
        peak(x,y,h)
    for x,y in [(24,41),(28,42),(32,40),(29,39),(22,43),(36,57),(32,59),(18,29)]:
        fill([(x-1,y),(x-1,y-1.5),(x+1,y-1.5),(x+1,y)],'#ffdf9f')
        line([(x-1,y),(x-1,y-1.5),(x+1,y-1.5),(x+1,y),(x-1,y)])
        fill([(x-1.9,y-1.2),(x-.5,y-2.4),(x+.8,y-2.4),(x+1.9,y-1.2)],red)
    def isle(x,y,w,h):
        p=np.array([(w*cos(a),h*sin(a)) for a in np.arange(0,2*pi+.15,.15)])
        p*=r.uniform(.81,1.16,(len(p),1))
        for scale in (1.65,1.36,1.2):
            line(p*scale+(x,y),1.5,sea,.62)
        fill(p+(x,y),'#eec47a');line(p+(x,y),2.9)
    isle(60.8,33,6,2.7);isle(55,27,1.7,1)
    for x,h in [(58,2),(60,2.6),(62.5,1.8),(64,1.2)]: peak(x,33.5,h)
    for x,y,w,h in [(113,15,3.7,1.6),(122,19,6,2.1),(131,22,3,1),(138,26,2.6,1.4),(141,32,1.9,1.1),(107,20,1,.8),(117,21,1.1,.8)]:
        isle(x,y,w,h)
    for i in range(380):
        x=r.uniform(102,145); y=13+(x-102)*.39+r.normal(0,2.6)
        if y<11 or (x<138 and y>24):continue
        line([(x,y),(x+.12,y+.05)],r.uniform(1.2,3.8),ink,.7)
    # Ghe bầu, cánh buồm có nan và dây chằng.
    def ghe(x,y,k):
        def p(*v): return np.array(v)*k+(x,y)
        hull=p((-11,-3),(-7,-1.9),(5,-1.5),(11,-3.6),(8,-.3),(4,.5),(-7,.5))
        fill(hull,ink);line(hull,3)
        line(p((-10,-2.5),(-5,-1),(5,-.8),(10,-2.6)),2.7,gold)
        for u,h in [(-5,10),(1,15),(6,8)]:
            line(p((u,-2),(u,-h-1)),3)
            sail=p((u,-h),(u-3,-h+2),(u-4,-4),(u+.55,-3),(u+1,-h*.65))
            fill(sail,red if u==1 else '#b06b35',.88);line(sail,2.5)
            for j in range(1,5):
                t=j/5
                line([sail[1]*(1-t)+sail[2]*t,sail[0]*(1-t)+sail[3]*t],2)
            line(p((u,-h),(u+4,-2)),1.6)
        for j in range(3): line(p((-10+j,1+j*.58),(3,1+j*.55),(11-j*2,.7+j*.6)),2,sea)
    ghe(86,70,1.08);ghe(107,60,.52)
    # Hoa gió và khung thước in hai màu.
    x,y=138,79
    for d,w in [(14,2),(13.45,4),(12.1,2),(9,2),(4,2)]: ring(x,y,d,w,ink)
    def polar(a,d): return (x+sin(a)*d,y-cos(a)*d)
    for i in range(96):
        a=i*pi/48;line([polar(a,13.5),polar(a,12.1 if i%3==0 else 12.85)],1.8)
    for i in range(16):
        a=i*pi/8; d=12 if i%4==0 else 8.8 if i%2==0 else 6
        for j in [-1,1]:
            p=[(x,y),polar(a,d),polar(a+j*pi/16,3.8),(x,y)]
            fill(p,('#f6d796' if j<0 else red if i%4==0 else sea));line(p,1.6)
    ring(x,y,1.15,5,ink);ring(x,y,.5,10,red)
    for x in (53,107):
        line([(x,2),(x,98)],11,ink,.08,0);line([(x+.45,2),(x+.45,98)],5,'#fff7ca',.34,0)
    for d,w,c in [(1.55,3,red),(2,3,ink),(3.35,2,ink),(3.7,1.4,red)]:
        line([(d,d),(160-d,d),(160-d,100-d),(d,100-d),(d,d)],w,c)
    for u in range(4,156,4):
        for v in [2,96.65]:
            fill([(u,v),(u+2,v),(u+2,v+1.35),(u,v+1.35)],red if u%8 else ink,.85)
    for u in range(4,96,4):
        for v in [2,156.65]:
            fill([(v,u),(v,u+2),(v+1.35,u+2),(v+1.35,u)],red if u%8 else ink,.85)
    g.chu(950,1035,'HẢI ĐỒ CHÉP TAY',63,ink,neo='CENTER',gian=1.12)
    line([(58,88),(102,88)],2.8,red)
    g.chu(950,1110,'Phỏng theo địa đồ Đỗ Bá  ·  1686',37,red,neo='CENTER')
    return g

if __name__ == '__main__':
    hai_do().luu('T_HaiDo')

