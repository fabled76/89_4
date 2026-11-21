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

`Blockers/Desk_StaticProxy_FloorOnly` is a disclosed coarse box for the table, with **Floor Shadow Only** and **Only Source = Movable_Point**. **HomeShadowProxyAnchor.Anchor** follows Desk_FootAnchor; **Local Centre/Local Size** shape the simple envelope. Move the point or toggle caster/source to change/remove its floor shadow. This is not per-leg furniture geometry, a sprite-alpha shadow or character self-shadow. No mesh is rendered for the proxy. Other furniture/hero do not automatically cast long shadows.

Contact support stays independent: `Furniture/*_FootAnchor/ContactShadow_Procedural` â†’ Opacity, Radius, Depth Radius, Local Floor Offset; actor retains its single LabContactOval. Original furniture PNG shadows remain disabled. Neither a contact oval nor boundary fade is architectural occlusion.

## Cost, validation and baseline

Limit: **8 active lights /16 live boxes** per field, with an explicit warning on overflow. This home: **3 lights,12 source samples,15 boxes,36 receivers**; worst bound180 ray/box checks per lit fragment before early exits. No CPU per-pixel work or per-frame texture rebuild. CPU field-update timing in `output/journalist_home/lighting_v2/cost.txt` is an Editor100-call mean, not GPU timing/FPS or a mobile performance guarantee. Keep sources/ranges/boxes modest.

Geometry and sprites share world-space rays and material pigment/alpha. Sprite normals are only a double-sided facing/optional inherited curvature approximation, including mirrored R10; no inferred human volume or self-shadow. Concave geometry needs split box blockers. The static caster only affects the flagged floor and selected source.

Actual Unity6000.3.8f1 checks: window blocked/unblocked, live wall move, cone rotation, cast enable/source move/off, source lifecycle, camera offset, real A/D traversal, E interaction/cancellation, endpoint/restart and saved reopening. `output/journalist_home/lighting_v2/frames/` contains matched before/default and decisive960 frames plus traversal. `verification.json` records actual results; no standalone build or primary Editor playthrough claimed. Existing screenshot helper clones overlay UI to camera, so owner postfx can fringe capture text; actual canvases remain Overlay.

Recoverable old appearance: `material-map.json` lists each renderer fileID and untouched original material; `legacy-baseline.json` pins source/field settings (including latest retained owner changes). For an explicit legacy review, disable HomeLightField, reassign the listed original materials and re-enable the retained LabLightField components; restore new material assignments and disable legacy fields to return to V2. Never run both fields together. For legacy F5/F6 also clear the three V2 references on HomeLightControls; restore them for V2. Work on an unsaved preview or save intentionally. New source defaults live in the saved scene; no automatic migration/reset occurs on open.
