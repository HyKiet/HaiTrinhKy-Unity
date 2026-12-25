"""Rebuild the Blender source collection from the same meshes as Unity."""
import bpy,os
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
for name in ['DiaHinh','CoCat','BuiThap','MuongBien','SanHo','CayPhongBa','CayPhongBa2','CayBangVuong']:
    bpy.ops.import_scene.fbx(filepath=os.path.abspath('Assets/HaiTrinhKy/Art/Models/'+name+'.fbx'),colors_type='LINEAR')
    ob=bpy.context.selected_objects[0]
    if name.startswith('Cay'):
        ob.location=(5*['CayPhongBa','CayPhongBa2','CayBangVuong'].index(name),-11,3)
    for mat in ob.data.materials:
        mat.use_nodes=True
        nt=mat.node_tree
        b=next(n for n in nt.nodes if n.type=='BSDF_PRINCIPLED')
        a=nt.nodes.new('ShaderNodeVertexColor')
        a.location=(-580,200)
        src=a.outputs[0]
        if name in ('CoCat','BuiThap') or mat.name.startswith('LA'):
            split=nt.nodes.new('ShaderNodeSeparateColor')
            split.location=(-410,200)
            nt.links.new(src,split.inputs[0])
            grad=nt.nodes.new('ShaderNodeValToRGB')
            grad.location=(-245,200)
            grad.color_ramp.elements[0].color=(.05,.2,.082,1)
            grad.color_ramp.elements[1].color=(.56,.86,.16,1)
            nt.links.new(split.outputs[0],grad.inputs[0])
            src=grad.outputs[0]
        if mat.name=='T_Cat':
            tex=nt.nodes.new('ShaderNodeTexImage')
            tex.location=(-670,-190)
            tex.image=bpy.data.images.load(os.path.abspath('Assets/HaiTrinhKy/Art/Textures/T_Cat.png'))
            tex.image.pack()
            src=tex.outputs[0]
        nt.links.new(src,b.inputs[0])
bpy.data.libraries.write(os.path.abspath('ArtSource/Ch1_V2/ThamThucVat.blend'),{scene},fake_user=True,compress=True)
