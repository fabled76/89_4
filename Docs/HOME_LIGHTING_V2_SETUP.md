# Home lighting V2

Open saved `Assets/_Game/Scenes/JournalistHome.unity`; do not rerun the room builder or installer. Integration changes this home only: task-owned shader/material clones, no URP/package upgrade. Original materials, old sources and their settings remain; old LabLightField components are disabled, so their radial light is not added underneath V2. Contact checkpoint: f327c93. V2 runtime checkpoint: 0d41e39.

## Usable Inspector controls

- `Lighting/HomeLightingV2` â†’ **HomeLightField**: **Ambient**, **Ambient Color**, **Receivers**, **Source Root**, **Blocker Root**. Ambient is separate from material pigment. Sources off leaves ambient; white ambient1 is a unit-neutral inspection setting (restore after review).
- `Sources/Desk_Spot`, `Window_Rectangle`, `Movable_Point` â†’ **HomeLightSource**. **Is On**, color, intensity (art-directed units), range. In Play **F5** toggles desk, **F6** window, **F7** point; portable-radio Shift stays independent.
- Add an empty child under **Sources**, add **HomeLightSource**, choose **Point**, **Spot**, **Rectangle**. Discovery is automatic each field update, including disable/delete; no named Warm/Neon slots. Point is radial. Spot uses **Inner Angle/Outer Angle** and transform local **+Z/blue axis**; rotate the object to aim the cone. Rectangle emits toward +Z from its local XY plane; **Extent** is full width/height in metres. Height0 makes a strip. Select the light and enable Scene Gizmos to see range/cone/extent.
- **Casts Shadows** enables source occlusion; **Shadow Softness** is emitter radius for point/spot (0 uses one hard sample, nonzero four). Rectangle uses four positions across Extent. This is a bounded soft area/strip approximation; four-tap penumbra may show bands.

## Blocking, receiving and one static caster

`Blockers/Solid_*` â†’ **HomeLightBlocker.Geometry** references one existing solid wall/header/ceiling **MeshFilter**. Its mesh bounds and transform are read live, so ProBuilder edits/movement do not leave a stale baked mask. Do not map a whole wall mesh whose bounds span an opening: split into solid box segments, as this home's window/door aperture is mapped. Skirting/trim/curtains are not automatically blockers. A closed door sprite needs an explicit leaf blocker if it should obstruct light. Add a mapped blocker under Blockers, or leave Geometry empty and edit its local box size/centre and transform; selected gizmo shows the actual box. Disable the blocker to stop blocking.

Each lit renderer has **HomeLightReceiver** and a home-owned V2 material. **Receives Light** off gives unlit pigment; **Receives Shadows** off suppresses direct-light occlusion. **Floor Receiver** also admits the selected prop shadow. New renderer: copy an appropriate material from `Data/JournalistHome/LightingV2/` (sprite versus architectural depth/alpha settings differ), add HomeLightReceiver and append it to HomeLightField.Receivers. Existing36 are wired. UI, foreground, world fade and contact patches are excluded.

`Blockers/Desk_Tabletop_Blocker` is a thin hidden tabletop slab: **Local Centre(0,0.82,0)**, **Local Size(1.35,0.10,0.90)**, **Floor Shadow Only off**, **Only Source empty**. It blocks every V2 source, including Desk_Spot, for floor and other receivers below it. HomeShadowProxyAnchor follows Desk_FootAnchor. **Ignore Receiver = Furniture/Desk_FootAnchor/Visual**, **Own Surface Band Depth0.2m** exempt only the painted top band from false billboard self-shadow; lower legs still receive occlusion. This is an approximate tabletop volume, not detailed furniture geometry. No mesh is rendered, and the existing blocker slot is reused. Rays passing around the edge may still illuminate the floor in front; ambient/contact support remains independent.

Contact support stays independent: `Furniture/*_FootAnchor/ContactShadow_Procedural` â†’ Opacity, Radius, Depth Radius, Local Floor Offset; actor retains its single LabContactOval. Original furniture PNG shadows remain disabled. Neither a contact oval nor boundary fade is architectural occlusion.

## Cost, validation and baseline

Limit: **8 active lights /32 live blocker volumes** per field, with an explicit warning on overflow. Initial V2 checkpoint: **3 lights,12 source samples,15 boxes,36 receivers**; worst bound180 ray/box checks per lit fragment before early exits. No CPU per-pixel work or per-frame texture rebuild. CPU field-update timing in `output/journalist_home/lighting_v2/cost.txt` is an Editor100-call mean, not GPU timing/FPS or a mobile performance guarantee. Keep sources/ranges/boxes modest.

Geometry and sprites share world-space rays and material pigment/alpha. Sprite normals are only a double-sided facing/optional inherited curvature approximation, including mirrored R10; no inferred human volume or self-shadow. Concave geometry needs split box blockers. The table slab blocks all participating receivers except its own painted top band. The character ellipsoid remains floor-only.

Actual Unity6000.3.8f1 checks: window blocked/unblocked, live wall move, cone rotation, cast enable/source move/off, source lifecycle, camera offset, real A/D traversal, E interaction/cancellation, endpoint/restart and saved reopening. `output/journalist_home/lighting_v2/frames/` contains matched before/default and decisive960 frames plus traversal. `verification.json` records actual results; no standalone build or primary Editor playthrough claimed. Existing screenshot helper clones overlay UI to camera, so owner postfx can fringe capture text; actual canvases remain Overlay.

Recoverable old appearance: `material-map.json` lists each renderer fileID and untouched original material; `legacy-baseline.json` pins source/field settings (including latest retained owner changes). For an explicit legacy review, disable HomeLightField, reassign the listed original materials and re-enable the retained LabLightField components; restore new material assignments and disable legacy fields to return to V2. Never run both fields together. For legacy F5/F6 also clear the three V2 references on HomeLightControls; restore them for V2. Work on an unsaved preview or save intentionally. New source defaults live in the saved scene; no automatic migration/reset occurs on open.


## Character floor shadow — 2026-11-21

`Lighting/HomeLightingV2/Blockers/Character_DynamicFloorShadow` → **HomeLightBlocker**: Volume **Ellipsoid**, Local Centre(0,0.85,0), Local Size(0.42,1.7,0.30), **Shadow Opacity0.8**, **Maximum Floor Reach2.2m**. The final quarter fades out. Keep Floor Shadow Only on. Only Source empty receives all active V2 source contributions; assign a source to restrict it. HomeShadowProxyAnchor.Anchor is the existing R10 foot anchor, independent of visual mirroring/gait. It follows real movement; no second sprite, renderer, collider or art asset is added. Disable this blocker to disable the cast, or set opacity0 (still consumes a slot). Source Shadow Softness controls penumbra as before. The contact oval remains a separate component and is not duplicated.

The moving ellipsoid is a coarse body volume, **not an animated arm/leg silhouette or character self-shadow**. It only attenuates direct light on flagged floor receivers, so source-off/ambient does not retain a baked long shadow. Direction and natural length follow source position/height; Maximum Floor Reach bounds long low-light projections. Existing boxes default to Box/opacity1/unlimited reach, preserving wall/table behavior.

The character-shadow checkpoint used **16 blockers** with all default sources on (8-light limit,12 emitter samples; bound192 intersection tests per lit fragment before early exits). The later capacity follow-up below raises the limit to32, leaving room for window mullions and other small architectural blockers. This is a bounded desktop prototype, not measured mobile/GPU certification.

Owner's newer ambient0.15, foreground adjustment and deletion of obsolete legacy sources were retained; the archived baseline map records older configuration rather than automatically recreating it. Actual same-position left/right/high-source on/off frames, source-off control, movement frames and reopen proof: `output/journalist_home/character_shadow01/`. Tests use noise-tolerant floor-region comparisons because the owner's existing postprocessing varies between frames. No new screen fog/grain/art. Tune outside Play to persist Inspector edits.


Desk Spot leak fix: the former coarse desk box was restricted to Movable_Point/floor, so Desk_Spot never saw it. It is now the all-source tabletop slab above. Source transforms/angles/intensity and furniture/camera/art remain untouched;16 active blockers unchanged (later capacity is32). Actual before/fixed default aim and straight-down diagnostic, with saved reopening: `output/journalist_home/desk_spot_block01/`. Move the FootAnchor to carry the slab; edit Local Size/Centre if the tabletop footprint changes. No new inventory/physics/art/pipeline system.


## Blocker capacity and a window divider

Capacity is now **32 active blockers**, still8 lights. C# buffers and shader arrays are changed together; pixel work loops only over actual active volumes. The saved home has16; a new divider normally makes17 (12 emitter samples → upper bound204 intersections per lit fragment versus192 at16). Capacity32 is a bounded desktop setting, not a GPU/mobile performance guarantee. Disable or consolidate unused blockers before exceeding32.

Keep the already placed divider; no automatic scene rebuild/replacement is required. Its HomeLightBlocker must be discovered under `HomeLightField.Blocker Root` (normally `Lighting/HomeLightingV2/Blockers`). For visible partition geometry outside that group, keep its mesh in Architecture and use an empty mapped blocker under Blockers, with **Geometry = the partition's MeshFilter**. Bounds/transform then follow that mesh live; Local Size is ignored when Geometry is assigned. For a manual invisible volume, leave Geometry empty, choose Box and set Local Size/transform to the divider. Approximate current window-centre test: world position(-0.2,1.775,1.6), Local Size(0.14,1.15,0.22). Do not cover the whole opening.

Window blocker: **Floor Shadow Only off**, **Only Source empty** (or explicitly Window_Rectangle), **Shadow Opacity1**, **Maximum Floor Reach0**, Ignore Receiver empty. The source must have Casts Shadows on; the receiving renderer must receive shadows. Select the blocker and enable Scene Gizmos to check its box.

After scripts compile, the field automatically discovers an already placed active blocker; old Console warnings remain history until Clear. On HomeLightField's component context menu choose **Log Lighting Capacity** to print evaluated counts and overflow status. No scene file was changed by this capacity update, and no duplicate divider was added. Actual engine evidence tests the divider in the32nd slot, overflow at33 and recovery after removal; temporary test volumes are not saved: `output/journalist_home/blocker_capacity01/`.

Migration detail: occlusion arrays use fresh private `_HomeOcclusion*` keys so an existing Editor renderer can retain its old16-slot MaterialPropertyBlock without truncating the new32-slot upload or losing unrelated custom data. Unity fixes an array property's length on its first insertion: [official API reference](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/materialpropertyblock/setvectorarray). The migration path and preservation of an unrelated property are tested.


### Repairing an already open Editor scene

If an open Editor still contains `Desk_StaticProxy_FloorOnly` with Only Source=Movable_Point, saving that stale scene can overwrite the repaired file. Use **Assets > Refresh** if the new menu is missing, then **89.4 > Home Lighting > Repair Desk Tabletop Blocker** outside Play. This explicit command edits the loaded JournalistHome, records Undo, selects the corrected blocker and saves the scene with its current authoring edits. It never opens/replaces another scene or creates another proxy. It accepts the old or repaired proxy name. Undo records are flushed before saving. Normal opening/play does not run a migration.

On2026-11-21 the primary Editor was checked, refreshed, repaired through this menu and saved; the Inspector showed the corrected all-source thin slab and a clean saved title. The actual saved scene, including the owner's current light colours and window divider (17 blockers), was then used for scoped render/reopen checks: `output/journalist_home/desk_spot_check02/`. This supersedes the older on-disk-only handoff.
