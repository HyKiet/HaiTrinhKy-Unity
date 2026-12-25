"""Cỏ cát 1B. Dùng với Tools/dung-co-da.py, giữ khoảng trống theo cho-co-cay.json."""
import numpy as np

def meadow():
    """Tra cùng UV như DiaHinh.fbx. T_Cat dùng sRGB, pixel Blender từ dưới lên."""
    import bpy, os
    path = os.path.join(os.path.dirname(__file__), '../Assets/HaiTrinhKy/Art/Textures/T_Cat.png')
    tex = bpy.data.images.load(os.path.abspath(path))
    tex.colorspace_settings.name = 'Non-Color'
    w,h = tex.size
    pixels = np.empty(w*h*4,'f')
    tex.pixels.foreach_get(pixels)
    rgb = pixels.reshape(h,w,4)
    # Cỏ vàng có kênh lam thấp như cỏ xanh, khác với cát khô và cát ướt.
    ok = (rgb[:,:,2]<.467) & (rgb[:,:,1]>.63)
    bpy.data.images.remove(tex)
    def mask(x,y):
        u = np.clip(((x/160+.5)*w).astype(int),0,w-1)
        v = np.clip(((y/128+.5)*h).astype(int),0,h-1)
        # Khép khe xanh giữa sân và đường đi, theo cùng elip với HTKStylized.
        junction = (x*.68)**2 + (y+3.18)**2
        return ok[v,u] & (junction > 2.12**2)
    return mask

def dong_co(k, points, ground):
    # Cánh dài có khớp uốn, cánh ngắn chỉ một tam giác. Chia sẻ nhịp gió theo vạt.
    rng = np.random.default_rng(1836)
    xy = np.array(points)[:, :2]
    mask = meadow()
    for count, curved in [(4, True), (23, False)]:
        x,y = np.repeat(xy, count, axis=0).T
        n = len(x)
        a = rng.uniform(0, 2*np.pi, n)
        d = np.sqrt(rng.random(n)) * (.32 if curved else .81)
        x += np.cos(a)*d
        y += np.sin(a)*d
        z = np.array([ground(i,j) for i,j in zip(x,y)])
        root = np.c_[x,y,z-.036]
        patch = .5+.25*np.sin(x*.87+y*.39)+.25*np.sin(y*1.6-x*.22)
        h = (.28+.17*patch)*rng.uniform(.77,1.22,n)*(1-.42*d)
        side = a+rng.normal(0,.53,n)
        width = rng.uniform(.028,.057,n)[:,None]*np.c_[-np.sin(side),np.cos(side),np.zeros(n)]
        bend = np.c_[.35+.47*np.cos(a), .16+.47*np.sin(a), np.zeros(n)]*h[:,None]
        up = np.c_[np.zeros((n,2)),h]
        tip = root+up+bend
        pts = [root-width,root+width]
        if curved:
            mid = root+.54*up+.20*bend
            pts.extend([mid-width*.68,mid+width*.68])
        pts.append(tip)
        # Kiểm tra cả thân và biên dao động tối đa của đỉnh (M_Co, gió 0.16 m).
        keep = mask(x,y)
        for point in pts:
            for dx,dy in [(0,0),(.19,0),(-.19,0),(0,.19),(0,-.19)]:
                keep &= mask(point[:,0]+dx,point[:,1]+dy)
        print('CoCat',n,'->',keep.sum(),'blades')
        m=len(pts)
        V=np.stack(pts,axis=1).reshape(-1,3)
        F=np.arange(n)[:,None,None]*m+np.array([(0,1,3),(0,3,2),(2,3,4)] if curved else [(0,1,2)])
        N=np.repeat(np.c_[.25*np.cos(a),.25*np.sin(a),np.ones(n)],m,axis=0)
        height=np.tile([0,0,.57,.57,1] if curved else [0,0,1],n)
        tint=np.repeat(np.clip(.12+.56*patch+rng.normal(0,.067,n),0,.8),m)
        # UV.y > 1 phân biệt với lá/hệ sinh thái chương 2.
        vkeep=np.repeat(keep,m)
        F=F[:keep.sum()]
        assert mask(V[vkeep,0],V[vkeep,1]).all()
        k.them('CO',V[vkeep],F.reshape(-1,3),N[vkeep],np.c_[height,tint,height**2*.55][vkeep],np.c_[height,2+height][vkeep])
