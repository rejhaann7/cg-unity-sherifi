# Riri's Dream House - "Riri" perfume bottle, modelled with Blender (bpy) and textured with 3 PBR maps.
# Parts: rounded glass body (bevelled cube), gold neck ring, faceted pink cap with a gold ball.
# UVs: Smart UV Project (one atlas for the whole bottle). Maps painted per part into the atlas:
#   albedo (colour), metallic+smoothness (R = metallic, A = smoothness, Unity's format), normal (grooves + facets).
import bpy, bmesh, math, numpy as np
from mathutils import Vector

bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene

def obj_from_op(op, **kw):
    op(**kw); return bpy.context.active_object

def apply_mods(o):
    bpy.context.view_layer.objects.active = o
    for m in list(o.modifiers): bpy.ops.object.modifier_apply(modifier=m.name)

# --- body: bevelled box, slightly tapered (wider at the bottom) ---
body = obj_from_op(bpy.ops.mesh.primitive_cube_add, size=1, location=(0, 0, 0.36))
body.name = "Body"; body.scale = (0.56, 0.26, 0.72)
bpy.ops.object.transform_apply(scale=True)
me = body.data; bm = bmesh.new(); bm.from_mesh(me)
for v in bm.verts:
    if v.co.z > 0: v.co.x *= 0.86; v.co.y *= 0.9            # taper towards the shoulder
bm.to_mesh(me); bm.free()
bev = body.modifiers.new("Bevel", "BEVEL"); bev.width = 0.07; bev.segments = 5
apply_mods(body)
# --- neck ring (gold) ---
neck = obj_from_op(bpy.ops.mesh.primitive_cylinder_add, vertices=32, radius=0.085, depth=0.09, location=(0, 0, 0.765)); neck.name = "Neck"
bev = neck.modifiers.new("Bevel", "BEVEL"); bev.width = 0.012; bev.segments = 2; apply_mods(neck)
# --- cap: faceted (10 sides), pink, slightly wider in the middle ---
cap = obj_from_op(bpy.ops.mesh.primitive_cylinder_add, vertices=10, radius=0.13, depth=0.22, location=(0, 0, 0.92)); cap.name = "Cap"
bm = bmesh.new(); bm.from_mesh(cap.data)
for v in bm.verts:
    if v.co.z > 0: v.co.x *= 0.8; v.co.y *= 0.8
bm.to_mesh(cap.data); bm.free()
bev = cap.modifiers.new("Bevel", "BEVEL"); bev.width = 0.015; bev.segments = 2; apply_mods(cap)
ball = obj_from_op(bpy.ops.mesh.primitive_uv_sphere_add, segments=24, ring_count=12, radius=0.05, location=(0, 0, 1.07)); ball.name = "Ball"

# remember which part every face belongs to (custom face attribute), then join into one mesh
PART = {"Body": 0, "Neck": 1, "Cap": 2, "Ball": 1}
for o in (body, neck, cap, ball):
    a = o.data.attributes.new("part", "INT", "FACE")
    for i in range(len(o.data.polygons)): a.data[i].value = PART[o.name]
    for p in o.data.polygons: p.use_smooth = o.name in ("Body", "Ball", "Neck")
bpy.ops.object.select_all(action="DESELECT")
for o in (body, neck, cap, ball): o.select_set(True)
bpy.context.view_layer.objects.active = body
bpy.ops.object.join()
bottle = bpy.context.active_object; bottle.name = "RiriPerfume"

# --- UV unwrap: Smart UV Project into one atlas ---
bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT")
bpy.ops.uv.smart_project(angle_limit=math.radians(60), island_margin=0.02)
bpy.ops.object.mode_set(mode="OBJECT")

# --- paint the 3 maps into the UV atlas, face by face ---
N = 1024
alb = np.zeros((N, N, 4), np.float32); alb[..., :] = (1.0, 0.6, 0.8, 1)
met = np.zeros((N, N, 4), np.float32); met[..., :] = (0, 0, 0, 0.9)
nrm = np.zeros((N, N, 4), np.float32); nrm[..., :] = (0.5, 0.5, 1, 1)
PCOL = {0: (0.98, 0.55, 0.78), 1: (1.0, 0.78, 0.34), 2: (0.95, 0.2, 0.55)}
PMET = {0: (0.0, 0.92), 1: (1.0, 0.8), 2: (0.1, 0.7)}
me = bottle.data; uvl = me.uv_layers.active.data; part = me.attributes["part"].data

def fill_tri(img, a, b, c, func):
    xs = [a[0], b[0], c[0]]; ys = [a[1], b[1], c[1]]
    x0, x1 = max(int(min(xs)) - 1, 0), min(int(max(xs)) + 2, N); y0, y1 = max(int(min(ys)) - 1, 0), min(int(max(ys)) + 2, N)
    if x1 <= x0 or y1 <= y0: return
    X, Y = np.meshgrid(np.arange(x0, x1) + 0.5, np.arange(y0, y1) + 0.5)
    d = (b[1] - c[1]) * (a[0] - c[0]) + (c[0] - b[0]) * (a[1] - c[1])
    if abs(d) < 1e-9: return
    l1 = ((b[1] - c[1]) * (X - c[0]) + (c[0] - b[0]) * (Y - c[1])) / d
    l2 = ((c[1] - a[1]) * (X - c[0]) + (a[0] - c[0]) * (Y - c[1])) / d
    l3 = 1 - l1 - l2
    m = (l1 >= -0.02) & (l2 >= -0.02) & (l3 >= -0.02)   # a little bigger than the triangle -> no seams (padding)
    func(img, y0, y1, x0, x1, m, l1, l2, l3)

for poly in me.polygons:
    pid = part[poly.index].value
    loops = list(poly.loop_indices)
    pts = [uvl[li].uv * N for li in loops]
    z = [me.vertices[me.loops[li].vertex_index].co.z for li in loops]
    for k in range(1, len(pts) - 1):
        a, b, c = pts[0], pts[k], pts[k + 1]; za, zb, zc = z[0], z[k], z[k + 1]
        col = PCOL[pid]; mm = PMET[pid]
        def f_alb(img, y0, y1, x0, x1, m, l1, l2, l3):
            zz = l1 * za + l2 * zb + l3 * zc
            shade = 1.0 if pid != 0 else (0.85 + 0.15 * np.clip(zz / 0.72, 0, 1))    # glass a bit darker at the bottom
            for ch in range(3): img[y0:y1, x0:x1, ch][m] = (col[ch] * shade if np.ndim(shade) == 0 else col[ch] * shade[m])
            img[y0:y1, x0:x1, 3][m] = 1
        def f_met(img, y0, y1, x0, x1, m, l1, l2, l3):
            img[y0:y1, x0:x1, 0][m] = mm[0]; img[y0:y1, x0:x1, 1][m] = mm[0]; img[y0:y1, x0:x1, 2][m] = mm[0]; img[y0:y1, x0:x1, 3][m] = mm[1]
        def f_nrm(img, y0, y1, x0, x1, m, l1, l2, l3):
            if pid == 0:   # horizontal grooves on the glass: the normal tilts up/down along height
                zz = l1 * za + l2 * zb + l3 * zc
                g = np.cos(zz * 2 * math.pi * 9) * 0.35
                img[y0:y1, x0:x1, 0][m] = 0.5; img[y0:y1, x0:x1, 1][m] = (0.5 + 0.5 * g)[m]; img[y0:y1, x0:x1, 2][m] = 0.94
            elif pid == 2: # tiny diamond pattern on the cap
                g = np.sin(l1 * 40) * np.sin(l2 * 40) * 0.3
                img[y0:y1, x0:x1, 0][m] = (0.5 + 0.5 * g)[m]; img[y0:y1, x0:x1, 1][m] = (0.5 - 0.5 * g)[m]; img[y0:y1, x0:x1, 2][m] = 0.95
        fill_tri(alb, a, b, c, f_alb); fill_tri(met, a, b, c, f_met); fill_tri(nrm, a, b, c, f_nrm)

def save_img(name, arr, path, noncolor=False):
    img = bpy.data.images.new(name, N, N, alpha=True)
    if noncolor: img.colorspace_settings.name = "Non-Color"
    img.pixels = arr.ravel().tolist()
    img.filepath_raw = path; img.file_format = "PNG"; img.save()
    return img

out = "/home/claude/blender/out/"
import os; os.makedirs(out, exist_ok=True)
ia = save_img("RiriPerfume_Albedo", alb, out + "RiriPerfume_Albedo.png")
im = save_img("RiriPerfume_MetallicSmoothness", met, out + "RiriPerfume_MetallicSmoothness.png", True)
inn = save_img("RiriPerfume_Normal", nrm, out + "RiriPerfume_Normal.png", True)

# --- a Principled BSDF material using the 3 maps (so it also looks right inside Blender) ---
mat = bpy.data.materials.new("RiriPerfumeMat"); mat.use_nodes = True
nt = mat.node_tree; bsdf = nt.nodes["Principled BSDF"]
ta = nt.nodes.new("ShaderNodeTexImage"); ta.image = ia; nt.links.new(ta.outputs["Color"], bsdf.inputs["Base Color"])
tm = nt.nodes.new("ShaderNodeTexImage"); tm.image = im
sep = nt.nodes.new("ShaderNodeSeparateColor"); nt.links.new(tm.outputs["Color"], sep.inputs["Color"])
nt.links.new(sep.outputs["Red"], bsdf.inputs["Metallic"])
tn = nt.nodes.new("ShaderNodeTexImage"); tn.image = inn
nm = nt.nodes.new("ShaderNodeNormalMap"); nt.links.new(tn.outputs["Color"], nm.inputs["Color"]); nt.links.new(nm.outputs["Normal"], bsdf.inputs["Normal"])
bsdf.inputs["Roughness"].default_value = 0.15
bottle.data.materials.clear(); bottle.data.materials.append(mat)

bpy.ops.wm.save_as_mainfile(filepath=out + "RiriPerfume.blend")
bpy.ops.export_scene.fbx(filepath=out + "RiriPerfume.fbx", use_selection=False, apply_unit_scale=True, axis_forward="-Z", axis_up="Y",
                         mesh_smooth_type="FACE", path_mode="STRIP", object_types={"MESH"})
print("verts", len(bottle.data.vertices), "faces", len(bottle.data.polygons))
