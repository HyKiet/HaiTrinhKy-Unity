"""Blender -b --factory-startup -P Tools/dung-kinh-lup.py"""
from pathlib import Path
from math import pi, cos, sin
import runpy
import bpy
from mathutils import Vector

vk = runpy.run_path(str(Path(__file__).with_name('dung-van-kho.py')))
gold, glint, patina, dark = 'DBA757', 'FFE4A0', '24605A', '55291D'
lathe = vk['lathe']

# The clear opening is filled by live magnified text in Unity.
def rim(name, radius, tube, z, color):
    bpy.ops.mesh.primitive_torus_add(major_radius=radius, minor_radius=tube,
        location=(0, 0, z), major_segments=96, minor_segments=12)
    return vk['finish'](name, color, 0)

rim('Vanh', .98, .109, 0, 'A25C2C')
rim('Men', .98, .071, .059, patina)
rim('Go ngoai', 1.052, .036, .091, gold)
rim('Canh sang', 1.04, .014, .123, glint)
rim('Go trong', .897, .038, .084, gold)
rim('Mep kinh', .871, .012, .109, glint)
for i in range(32):
    a = i*pi/16
    d = .046 if i % 4 == 0 else .018
    vk['box']('Kham', (.973*cos(a), .973*sin(a), .129),
              (d, d, .019), glint, .004, a+pi/4)

axis = Vector((-.71, .704, 0)).normalized()
def grip(name, color, profile):
    o = lathe(name, (0,0,0), profile, color, 32)
    o.rotation_euler = axis.to_track_quat('Z','Y').to_euler()

grip('Co', gold, [(.99,.12),(1.11,.169),(1.19,.124),(1.29,.116),(1.34,.151),(1.4,.135)])
grip('Can go', dark, [(1.33,.125),(1.49,.177),(1.69,.14),(2.21,.165),(2.5,.204),(2.61,.175)])
grip('Son', '953F24', [(1.66,.147),(1.8,.145),(2.17,.174),(2.39,.193)])
for x,r in [(1.13,.17),(1.37,.16),(1.49,.186),(1.62,.16),(2.405,.205),(2.49,.216)]:
    grip('Dai', gold, [(x-.026,r-.01),(x-.016,r),(x+.016,r),(x+.026,r-.01)])
grip('Chuoi', gold, [(2.55,.187),(2.61,.2),(2.67,.16),(2.71,.11)])
grip('Ngoc', patina, [(2.7,.102),(2.74,.096),(2.78,.034)])
vk['export']('KinhLup','Vanh')
bpy.ops.wm.save_as_mainfile(filepath=str(vk['src']/'KinhLup.blend'),compress=True)
