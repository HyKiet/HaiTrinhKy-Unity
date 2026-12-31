"""Blender -b --factory-startup -P Tools/dung-cua-bien.py"""
import bpy
import runpy
from pathlib import Path
from mathutils import Vector

vk = runpy.run_path(str(Path(__file__).with_name("dung-van-kho.py")))
mat = vk["mat"]
shell, belly, foot, claw = "DD4930", "FFD59B", "982E24", "F97638"
parts = []

def ball(p, scale, c, level=1):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=level, radius=1, location=p)
    obj = bpy.context.object
    obj.scale = scale
    obj.data.materials.append(mat(c))
    parts.append(obj)
    return obj

def segment(a, b, r, c):
    v = Vector(b)-Vector(a)
    o = ball((Vector(a)+Vector(b))/2, (r,r,v.length*.64), c)
    o.rotation_euler = v.to_track_quat("Z","Y").to_euler()

def group(name, origin):
    bpy.ops.object.select_all(action="DESELECT")
    for o in parts:
        o.select_set(True)
    bpy.context.view_layer.objects.active = parts[0]
    bpy.ops.object.join()
    ob = bpy.context.object
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    bpy.context.scene.cursor.location = origin
    bpy.ops.object.origin_set(type="ORIGIN_CURSOR")
    ob.name = name
    mesh = ob.data
    colors = mesh.color_attributes.new(name="Mau",type="BYTE_COLOR",domain="CORNER")
    for f in mesh.polygons:
        for i in f.loop_indices:
            colors.data[i].color = mesh.materials[f.material_index].diffuse_color
    mesh.materials.clear()
    mesh.materials.append(paint)
    parts.clear()

paint = bpy.data.materials.new("CuaBien")
tree = paint.node_tree
node = tree.nodes.new("ShaderNodeVertexColor")
node.layer_name = "Mau"
shader = next(n for n in tree.nodes if n.type == "BSDF_PRINCIPLED")
tree.links.new(node.outputs[0],shader.inputs["Base Color"])
ball((0,0,.225),(.36,.26,.126),belly,2)
ball((0,0,.28),(.388,.28,.152),shell,2)
for s in (-1,1):
    ball((s*.15,.02,.415),(.064,.08,.018),claw)
    ball((s*.239,.05,.39),(.041,.055,.018),belly)
    segment((s*.108,-.18,.28),(s*.15,-.24,.445),.049,shell)
    ball((s*.15,-.24,.452),(.064,.058,.072),"34212A",2)
    ball((s*.145,-.29,.481),(.019,.016,.02),"FFF5C9")
group("Mai",(0,0,.225))
for s, name in [(-1,"CangT"),(1,"CangP")]:
    joint=(s*.255,-.12,.25)
    segment(joint,(s*.434,-.32,.35),.075,foot)
    ball((s*.446,-.34,.39),(.124,.108,.124),claw,2)
    segment((s*.435,-.34,.41),(s*.346,-.369,.557),.056,belly)
    segment((s*.494,-.34,.42),(s*.512,-.38,.589),.065,shell)
    group(name,joint)
for j,name in enumerate(["ChanA","ChanB"]):
    for s in (-1,1):
        for i in range((j+int(s>0))%2,4,2):
            y=(i-1.3)*.115
            knee=(s*(.59-abs(y)*.46),y*1.6,.25)
            segment((s*.24,y,.22),knee,.067,claw)
            segment(knee,(s*.64,y*2.1,.018),.048,foot)
    group(name,(0,0,.2))
bpy.context.scene.cursor.location = (0,0,0)
bpy.ops.export_scene.fbx(filepath=str(vk["out"]/"CuaBien.fbx"),
    object_types={"MESH"}, apply_scale_options="FBX_SCALE_ALL",colors_type="SRGB",bake_anim=False)
bpy.ops.wm.save_as_mainfile(filepath=str(vk["src"]/"CuaBien.blend"),compress=True)
