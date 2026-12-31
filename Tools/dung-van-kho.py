"""Blender 5.2 -b --factory-startup -P Tools/dung-van-kho.py"""
import bpy
import random
from math import pi, sin, cos
from pathlib import Path
from mathutils import Vector

root = Path(__file__).resolve().parents[1]
game = root / 'Assets/HaiTrinhKy'
src = root / 'ArtSource/Ch3'
out = game / 'Resources/VanKho'
for folder in (src, out):
    folder.mkdir(parents=True, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
s = bpy.context.scene
s.render.engine = 'CYCLES'
s.cycles.samples = 12
s.cycles.use_denoising = True
s.render.resolution_x, s.render.resolution_y = 1920, 1080
s.render.resolution_percentage = 100
s.render.image_settings.file_format = 'PNG'
s.render.image_settings.color_mode = 'RGB'
s.view_settings.view_transform = 'AgX'
s.view_settings.look = 'AgX - Medium High Contrast'
s.world = bpy.data.worlds.new('Chieu')
s.world.color = (.23, .29, .36)
bpy.context.preferences.filepaths.save_version = 0
random.seed(1956)
db = {}
gold, dark, red, moss, paper = 'DBA757', '342023', 'A63622', '214940', 'E3C894'

def mat(c):
    if c not in db:
        m = bpy.data.materials.new(c)
        m.diffuse_color = (*[(b / 255)**2.2 for b in bytes.fromhex(c)], 1)
        m.metallic = .55 if c == gold else 0
        m.roughness = .38 if c in (gold, red, moss) else .7
        bsdf = m.node_tree.nodes.get('Principled BSDF')
        bsdf.inputs['Base Color'].default_value = m.diffuse_color
        bsdf.inputs['Metallic'].default_value = m.metallic
        bsdf.inputs['Roughness'].default_value = m.roughness
        db[c] = m
    return db[c]

def finish(name, c, bevel, angle=0):
    o = bpy.context.object
    o.name = name
    o.rotation_euler.z = angle
    o.data.materials.append(mat(c))
    if bevel:
        b = o.modifiers.new('Canh', 'BEVEL')
        b.width, b.segments = bevel, 2
        o.modifiers.new('Phap tuyen', 'WEIGHTED_NORMAL')
    return o

def box(name, xyz, size, c, b=.025, a=0):
    bpy.ops.mesh.primitive_cube_add(size=1, location=xyz)
    o = bpy.context.object
    o.dimensions = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    return finish(name, c, b, a)

def lathe(name, xyz, profile, c, n=24):
    v = [(r*cos(2*pi*i/n), r*sin(2*pi*i/n), z) for z,r in profile for i in range(n)]
    faces = [tuple(reversed(range(n))), tuple(range(len(v)-n,len(v)))]
    for j in range(0,len(v)-n,n):
        for i in range(n):
            a,b = j+i, j+(i+1)%n
            faces.append((a,b,b+n,a+n))
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(v, [], faces)
    mesh.materials.append(mat(c))
    o = bpy.data.objects.new(name, mesh)
    s.collection.objects.link(o)
    o.location = xyz
    return o

def disc(name, xyz, r, h, c):
    return lathe(name, xyz, [(0,r), (h,r)], c, 48)

def export(name, pivot):
    bpy.ops.object.select_all(action='DESELECT')
    for obj in s.objects:
        if obj.type == 'MESH' and not obj.get('exported'):
            obj.select_set(True)
    bpy.context.view_layer.objects.active = bpy.data.objects[pivot]
    bpy.ops.object.convert(target='MESH')
    bpy.ops.object.join()
    stamp = bpy.context.object
    stamp.name = name
    stamp['exported'] = True
    bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
    mesh = stamp.data
    col = mesh.color_attributes.new(name='Mau',type='BYTE_COLOR',domain='CORNER')
    for face in mesh.polygons:
        for i in face.loop_indices:
            col.data[i].color = mesh.materials[face.material_index].diffuse_color
    mesh.materials.clear()
    vm = bpy.data.materials.new(name)
    tree = vm.node_tree
    vc = tree.nodes.new('ShaderNodeVertexColor')
    vc.layer_name = 'Mau'
    tree.links.new(vc.outputs[0],tree.nodes.get('Principled BSDF').inputs[0])
    mesh.materials.append(vm)
    bpy.ops.export_scene.fbx(filepath=str(out/(name+'.fbx')),use_selection=True,
        apply_scale_options='FBX_SCALE_ALL',colors_type='SRGB',bake_anim=False)

    bpy.ops.object.select_all(action='DESELECT')
    return stamp

if __name__ == '__main__':
    # Single vertex-painted, bottom-pivoted stamp, shared by desk and island.
    box('Mat in',(0,0,.04),(.72,.72,.08),'77221B',.02)
    box('De',(0,0,.155),(.76,.76,.17),dark,.045)
    box('Vien dong',(0,0,.23),(.77,.77,.045),gold,.015)
    box('Vai',(0,0,.295),(.71,.71,.1),red,.035)
    lathe('Tay cam',(0,0,0),[(.33,.29),(.41,.26),(.48,.18),(.66,.135),(.81,.15),(.96,.24),(1.1,.3),(1.23,.29),(1.33,.22),(1.37,.14)],red)
    lathe('Khop',(0,0,0),[(.335,.29),(.38,.31),(.42,.31),(.5,.207),(.54,.205)],gold)
    disc('Vong',(0,0,.809),.166,.042,gold)
    disc('Nut',(0,0,1.36),.145,.038,gold)
    disc('Son',(0,0,1.398),.1,.01,dark)
    stamp = export('DauVanKho','De')
    stamp.location = (7.78,-2.32,.04)
    stamp.scale = (1.65,)*3
    stamp.rotation_euler.z = -.21

    # Framing props stay outside the work area for the game's live UI.
    for i in range(-4,5):
        y = i*1.55
        box('Go',(0,y,-.16),(22,1.545,.32),random.choice(['77442F','72402D','693D2F']),.035)
        for _ in range(28):
            box('Van',(random.uniform(-10,10),y+random.uniform(-.73,.73),.001),
                (random.uniform(.6,5),random.uniform(.006,.023),.002),random.choice(['593228','895338']),0)
    box('Lot da',(0,-.53,.04),(13.7,8.42,.08),'122C29',.04)
    box('Chi dong',(0,-.53,.085),(13.48,8.23,.02),'A18149',.009)
    box('Ni',(0,-.53,.1),(13.42,8.17,.02),'244940',.009)
    for x in (-6.46,6.46):
        for y in (-4.36,3.3):
            disc('Tan',(x,y,.11),.075,.03,gold)
    for j,(x,y,a,c) in enumerate([(-8.5,-2.6,.19,moss),(-8.4,-2.32,-.15,'993A28'),(8.5,2.8,-.24,'233E51')]):
        z=.06+j*.45
        for dz,w,h,colr in [(0,3,.08,c),(.21,2.9,.36,paper),(.43,3,.085,c)]:
            box('So',(x,y,z+dz),(w,3.55,h),colr,.028,a)
        for v in [-1.22,-1.14,1.25]:
            box('Nhu',(x+v*cos(a),y+v*sin(a),z+.48),(.035,3.4,.014),gold,.006,a)
        box('Nhan',(x-.53*sin(a),y+.53*cos(a),z+.49),(1.72,.84,.02),gold,.006,a)
        box('Nhan',(x-.53*sin(a),y+.53*cos(a),z+.505),(1.64,.76,.02),paper,.006,a)
    # Brass compass with enamel needle.
    x,y=-8.04,-2.63
    for z,r,h,c in [(1,1.06,.19,dark),(1.19,1,.14,gold),(1.33,.91,.03,'614028'),(1.36,.86,.03,paper)]:
        disc('La ban',(x,y,z),r,h,c)
    for i in range(48):
        a=2*pi*i/48
        box('Vach',(x-.72*sin(a),y+.72*cos(a),1.398),(.024,.2 if i%4==0 else .092,.012),dark,0,a)
    for i,c in enumerate([red,moss]):
        a=.48+pi*i
        o=lathe('Kim',(x,y,1.45),[(0,.12),(.72,.004)],c,4)
        o.rotation_euler=(pi/2,0,a)
    disc('Truc',(x,y,1.52),.115,.08,gold)
    # Banker's lamp, green enamel, stepped spun brass foot.
    x,y=-8,2.16
    lathe('Den',(x,y,0),[(0,1.16),(.18,1.16),(.28,1.05),(.34,.84),(.44,.78),(.58,.31),(.65,.24),(2.28,.13)],gold,48)
    for z,r in [(.18,1.17),(.43,.8),(.67,.24),(2.17,.21)]:
        disc('Vien den',(x,y,z),r,.058,dark)
    box('Chao den',(x,y,2.52),(3.62,1.57,.82),'136047',.38,-.24)
    box('Nep den',(x,y,2.24),(3.65,1.61,.12),gold,.055,-.24)
    for i in range(15):
        disc('Day keo',(-9.41,2.31,2.16-i*.093),.037,.083,gold)
    disc('Hat',(-9.41,2.31,.64),.098,.16,gold)
    for i,(c,a) in enumerate([(dark,-.45),('AE4823',-.31)]):
        x,y=7.55+i*.45,-.1
        for offset,h,r,color in [(0,3,.093,c),(1.3,.2,.102,gold),(-1.51,.18,.09,gold),(-1.7,.24,.04,dark)]:
            o=disc('But',(x-(offset-h/2)*sin(a),y+(offset-h/2)*cos(a),.21),r,h,color)
            o.rotation_euler=(-pi/2,0,a)

    def light(pos,target,power,color,size):
        bpy.ops.object.light_add(type='AREA',location=pos)
        o=bpy.context.object
        o.data.energy, o.data.color, o.data.size=power,color,size
        o.rotation_euler=(Vector(target)-o.location).to_track_quat('-Z','Y').to_euler()

    light((-7.6,1.67,2.08),(-5,0,0),210,(1,.62,.29),2.5)
    light((-3,-3,10),(0,0,0),980,(1,.8,.56),6)
    light((8,6,7),(6,0,0),660,(.55,.78,1),5)
    bpy.ops.object.camera_add(location=(0,-4.5,28))
    s.camera=bpy.context.object
    s.camera.rotation_euler=(-s.camera.location).to_track_quat('-Z','Y').to_euler()
    s.camera.data.type='ORTHO'
    s.camera.data.ortho_scale=19.2
    s.render.filepath=str(game/'UI/BanVanKho.png')
    bpy.ops.wm.save_as_mainfile(filepath=str(src/'VanKho.blend'),compress=True)
    bpy.ops.render.render(write_still=True)
