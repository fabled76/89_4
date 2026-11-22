# JournalistHome

Open `Assets/_Game/Scenes/JournalistHome.unity`, or choose **89.4 > Play Current Game**. Opening never rebuilds the room. Build Settings includes only this scene. Integration checkpoint: **92e808a**.

Complete the phone call and read the case, prepare the travel bag, then use the exit. A/D walks horizontally and turns pages; E interacts; Esc cancels reading; The radio is a packable prop only; Shift does nothing in this home prologue. F1 opens EN/RU settings (1/2); the preference persists. F5/F6 are local light review switches. R restarts after the home endpoint.

Cancel and reopen documents freely. After packing, the bag can reopen the case. Departure ends this focused prototype; it does not enter the archived motel.

Editing and source guides:

- [Programmer: gameplay, scene wiring and verification](Handoffs/PROGRAMMER_HOME.md)
- [ProBuilder: camera, geometry and furniture anchors](Handoffs/PROBUILDER_HOME.md)
- [Environment: furniture/prop masters and exports](Handoffs/ENVIRONMENT_HOME.md)
- [Character: owner-corrected R10, timing and registration](Handoffs/CHARACTER_HOME.md)
- [Audio: REAPER media and runtime slots](Handoffs/AUDIO_HOME.md)

Unity verification: full EN/RU input-driven route, cancellation/review, restart, wall blocking/idle, radio/audio state, light switches and saved-scene references passed. Actual frames: `output/journalist_home/verified/`. Proof: `output/journalist_home/HOME_VERIFICATION.json`. Follow-up checks confirm correct rendered facing for A/D and F1 above the endpoint. These checks used an isolated Unity copy; no standalone build or human audio audition is claimed.

Historical material is **archived in place** to preserve GUIDs, scene strings, recipes and REAPER relative media. Inventory: `output/journalist_home/ARCHIVE_INVENTORY.json`; no physical moves/deletions. For the old connected route choose **89.4 > Archive > Play Historical Connected Route**. To test its departure, temporarily add `CurrentPrologue.unity` and `CurrentMotel.unity` to Build Profiles; restore home-only afterwards. The historical route PlayMode tests require that temporary historical build list before entering PlayMode.

Known limits: placeholder cabinet/door/window dressing; prelit borrowed props; sparse turns and mirrored left motion. Next: review motion/interaction pacing here, replace the missing home props, and audition/balance existing audio.

Movement tuning: select `Actor/PlayerBody` > `PlayerController2D` > **Move Speed** (default **2 m/s**). It responds immediately to Inspector changes, including during Play. Play-mode edits are temporary. Release stops horizontal physics on the next fixed step; the exit turn settles in place. The original entry/exit stepping clips remain in the pinned asset but are unused by this responsive controller. Walk cadence follows actual distance, so blocked movement does not keep stepping.

Leg cadence: `Actor/PlayerBody` > `HomeCharacterController` > **Walk Animation Speed**. Default **0.5** halves the distance-based frame cadence; try **0.35** for slower legs or **1** for the original cadence. It does not change Move Speed or idle timing. Tune outside Play to retain the value.


Current character selection: owner-corrected `Assets/_Game/Art/JournalistHome/Character_R10/` (**CHARACTER_HOME_R10_V1**). Playback references and rebuild import now use R10. Original timing, speed/cadence settings and owner PNG bytes are preserved. This supersedes R09 art in the historical verification checkpoint; this switch was checked at serialized-reference/hash level, without rerunning Unity Play.

Camera/boundary polish: **HomeCameraFollow** on `Architecture/Camera/HomeCamera_12deg_8x4.5m` exposes Room Horizontal Limits, Dead Zone Half Width (0.7m), Smooth Time (0.25s) and target. The current owner size2 and tilt12° are preserved: at16:9, room width7.36m allows≈0.249m horizontal travel. Larger viewports centre automatically; height/depth never follow gait. **HomeBoundaryFade** on `Architecture/BoundaryTransition_WorldAnchored` exposes exterior tint#29233D, opacity0.70, side feather0.30m, top0.38m and floor0.12m and world room bounds. It also supplies the camera background color. Keep its front feather away from feet. Actual960 frames and traversal CSV: `output/journalist_home/camera_surface_polish/`. HOME_SURFACES_02 remains an available authored revision; current owner-selected material assignments are preserved.


Current props: V02 applies cabinet, door, window frame/curtains and repaints telephone/radio/envelope/bag. Masters and exact registration: output/art/journalist_home_props_v02/. Existing owner exterior/light setup is retained; see ENVIRONMENT_HOME.md. Old missing-art planes are disabled historical references, not active placeholders.

Available R02 surfaces (current saved scene retains the owner’s subsequent material choices; inspect each MeshRenderer to see its actual assignment): `Assets/_Game/Data/JournalistHome/Materials/SurfacePolish02/` contains Warm_Plaster_Polish02, Wood_Floor_Polish02 and Wood_LowerWall_Polish02. Their `_MainTex` uses the READY exports in `Assets/_Game/Art/JournalistHome/Surfaces/Polish02/`. Mesh UV remains world/2; the owner's newer larger-feature request intentionally changes shader `_UvTransform`:

- Wall `[1,1,0,0]`: repeat2m; broad20–40cm plaster forms.
- Floor `[0.8333333,0.8333333,0,0]`: repeat2.4m; eight courses yield0.30m boards along worldZ.
- Lower wall `[0.8333333,0.88235294,0,0]`: repeat2.4m horizontally/2.266667m vertically; course height0.283333m. Same wood image, separate darker tint.

Edit `_Tint` only once per material; the texture carries pigment, not a second baked tint or lamp patch. Original materials/images and SurfacePolish01 remain available. The importer clones the material actually assigned in the scene, preserving current owner tint/shader settings. Normal opening/play never imports or regenerates anything. New import refuses existing R02 materials to preserve manual edits.

Preferred source/recipe/scale and colour contract: `output/art/journalist_home_surface_polish01/revision_02/`. After consumption, create another source revision rather than overwrite it. Exact matched960 existing-light and unit-neutral engine captures: `output/journalist_home/camera_surface_polish/revision02/{before,after}/`; actual traversal is in `after/`. Neutral reference temporarily uses white ambient1 with warm/fill off; original dim ambient is also shown. Saved lights remain unchanged. Three scoped PlayMode checks plus saved-scene reopening passed in the isolated current-project copy. Proof: that revision02 folder's `verification.json`.

Palette C is retained. Neutral views keep tobacco R10, brown wood, ivory action surfaces and burgundy upholstery coherent; no furniture replacement was needed. Current coral/warm lighting still makes R10 visibly orange and the original dim ambient reduces trouser/wood separation. These are recorded lighting limitations, not compensated through a global LUT or hero recolour. Baked artwork shading and the unlit window photo remain unchanged. Do not reapply R02 automatically over current owner-selected materials.


Foreground/ceiling follow-up (2026-11-21): `Architecture/Ceiling_RearReveal01` is a thin editable ProBuilder rear upper reveal, with its own mesh/material under `Data/JournalistHome/Foreground01/`. `Foreground/CabinetEdge_Foreground01` uses READY HOME_FOREGROUND_01: opaque dark plum/brown interior, soft contour, private unlit material, sorting300 behind overlay UI. Original wardrobe/carton experiments remain disabled. Keep the world anchor(3.73,0,-4.5) and canvas minX3.43; this deliberately narrow cropped edge protects the whole R10 silhouette and exit. Do not move it inward to show the entire sprite.

Boundary opacity/side/top/floor feather are independently editable in HomeBoundaryFade. This world-anchored interior treatment is optional for future outdoor scenes; no new screen fog, particles or blur was added. Current camera2, R10, movement/cadence, lights, owner post effects and independent latest carton edits were retained. Actual matched960 before/after and traversal: `output/journalist_home/foreground01/`; proof `verification.json`. Three scoped PlayMode tests and saved-scene reopening passed in an isolated Unity copy. Reopen the saved scene to load the integration, preserving any newer unsaved edits first.


Source policy (2026-11-21): [Art Bible v0.7](ART_BIBLE.md) supersedes older generative-art permissions. New artwork uses real photo/video sources with documented usable rights, deterministic processing and manual drawing; no new imagegen/generative fill. Current generated-origin assets, including owner-edited R10 and the Foreground01 cabinet, remain temporary and honestly labelled; this home is not yet wholly photographic. Preserve the working scene and manual edits. The next gate is one photo-based furniture proof, imported only after actual READY and source/licensing review, followed by Unity validation before any wider batch. Technical ceiling geometry, masks, shaders and existing geometry/pivot/light contracts remain useful. See the programmer handoff for integration checks.


Lighting V2 (2026-11-21): the saved home now uses `Lighting/HomeLightingV2`, with independent ambient, auto-discovered Point/Spot/Rectangle sources, live box occlusion mapped to solid architectural segments, and one source-dependent desk-floor shadow. Contact ovals retained; old LabLightField components disabled, original materials/settings preserved. F5/F6/F7 toggle desk/window/point. [Inspector/add-light/blocker/receiver/caster guide and limits](HOME_LIGHTING_V2_SETUP.md). Actual decisive Unity960 and A/D traversal: `output/journalist_home/lighting_v2/frames/`; validation `verification.json`. Owner camera2.5, R10, light pigment controls, floor/UV, postfx, foreground and gameplay retained. New local light shapes naturally alter illumination; final visual acceptance remains with the owner. No new artwork or renderer/package migration.


Character floor shadow: `Lighting/HomeLightingV2/Blockers/Character_DynamicFloorShadow` follows R10 feet and attenuates direct V2 light on the floor. HomeLightBlocker exposes Shadow Opacity0.8, Maximum Floor Reach2.2m and Local Size; disable this component to remove the cast. Actor contact oval retained. This is a coarse ellipsoid, not an animated limb silhouette/self-shadow;16 existing blockers, capacity32 after the follow-up. [Inspector guide](HOME_LIGHTING_V2_SETUP.md). Actual source-direction/height/off checks and saved reopening: `output/journalist_home/character_shadow01/`.


Blocker limit is now32 (still8 lights), so a centre-window divider can be added to the saved16. Existing placements are not rebuilt. Keep the blocker under HomeLightField.Blocker Root; window blockers need Floor Shadow Only off and no unintended Only Source filter. The field context menu **Log Lighting Capacity** prints current counts; old Console warnings can be cleared after compilation. [Setup and32nd-slot engine proof](HOME_LIGHTING_V2_SETUP.md).
