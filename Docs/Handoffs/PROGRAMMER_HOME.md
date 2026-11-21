# JournalistHome — programmer handoff

Open `Assets/_Game/Scenes/JournalistHome.unity` or **89.4 > Play Current Game**. Opening never regenerates the room. Reopen the saved scene to load this integration; keep any newer unsaved edits first.

Phone → case → packing → exit; R restarts. A/D walks/reads, E interacts, Esc cancels, Shift switches radio, F1 selects language. F5/F6/F7 review desk/window/point lights (V2).

Owner controls:
1. `Actor/PlayerBody`: **Move Speed**, **Walk Animation Speed**. Current R10, movement/cadence and contact shadow preserved.
2. `Architecture/Camera/HomeCamera_12deg_8x4.5m`: **HomeCameraFollow** limits, dead zone and smooth time. Legacy name is misleading: current owner ortho **2**, tilt12°. At16:9 camera travel is only≈0.249m; wider views centre automatically. Height never follows gait.
3. `Architecture/Ceiling_RearReveal01`: editable ProBuilder rear upper reveal; own mesh/material in `Data/JournalistHome/Foreground01/`. Centre(0,2.73,1.35), size(7.36,0.06,0.6), bottom joins wallY2.7.
4. `Architecture/BoundaryTransition_WorldAnchored`: **HomeBoundaryFade** opacity0.70, side feather0.30m, top0.38m, floor0.12m, tint#29233D; room bounds include ceiling. Zero per-edge width inherits side width. World anchored; optional per interior, do not auto-add outdoors. Existing owner post effects remain unchanged.
5. `Foreground/CabinetEdge_Foreground01`: private URP2D unlit material, sorting300, world anchor(3.73,0,-4.5), size0.6×2.4m. Keep X≥3.43 to protect hero/exit; intentionally narrow cropped edge. Parent transform retained. Old wardrobe/carton disabled, originals retained.

Current owner-selected surface assignments are preserved; R02 materials remain available, not forcibly reassigned. Furniture moves by FootAnchor; source lights remain under Lighting.

Unity6000.3.8f1 isolated current-project copy: three PlayMode checks passed (traversal, camera extremes, interactions, panels, endpoint/restart, light toggles, ceiling/alpha/order/contact); saved-scene EditMode reopening passed. No standalone build or primary Editor playthrough claimed. Proof and matched960 frames: `output/journalist_home/foreground01/verification.json`, `after/`. Source/recipe: `output/art/journalist_home_foreground01/`. [Source/edit index](../JOURNALIST_HOME_START_HERE.md).


Source-policy transition — 2026-11-21, [Art Bible v0.7](../ART_BIBLE.md): new production art must use real photographs/filmed reference with documented usable rights, deterministic processing and manual paintover; no imagegen/generative fill, including generated inputs hidden under filters. The current house is **not fully photographic**: owner-edited R10 and the generated-origin HOME_FOREGROUND_01 cabinet remain temporary working assets with their provenance intact. No mass replacement or automatic import. Keep current camera, lights, interactions and registration contracts. Technical primitive ceiling geometry, feather masks and shaders remain permitted. Next art integration is limited to **one photo-based furniture proof**, only after its actual READY, source/licensing map and non-generative derivative chain are reviewed; then check scale/pivot/alpha/order/contact/light and traversal in Unity before expansion. No replacement has been imported under this new policy yet.


Contact-shadow fix (2026-11-21): select `Furniture/{Desk,Chair,Bed}_FootAnchor/ContactShadow_Procedural` → **HomeFurnitureContactShadow** → **Opacity**, **Radius**, **Depth Radius**, **Local Floor Offset** (Y0.008). New own materials/quad: `Data/JournalistHome/ContactShadows01/`; existing ContactOval shader. Old PNG SpriteRenderers disabled to prevent doubled shadows. FootAnchor carries the new patch. Latest owner camera is now2.5; current scene and owner foreground/light edits supersede earlier framing snapshots above. One scoped PlayMode test passed, with actual same-position on/off and desk-move captures: `output/journalist_home/contact_shadow01/`. No new image generation or photoasset replacement.


Lighting V2 supersedes the old Warm/Neon field: `Lighting/HomeLightingV2` → Ambient/Receivers; Sources → HomeLightSource type, range, angles, extent, shadow softness. F5 desk Spot /F6 window Rectangle /F7 movable Point. Blockers read live solid MeshFilter bounds, preserving structural apertures; Desk_Tabletop_Blocker now blocks all sources; see the desk leak fix below. Legacy fields disabled; original materials/settings retained. Actor/furniture contacts unchanged. Limit8lights/32blockers; initial checkpoint3/15 with12 emitter samples. [Exact add/aim/block/receive/cast and recovery guide](../HOME_LIGHTING_V2_SETUP.md). Actual window/spot/cast/movement frames and scoped PlayMode+reopen proof: `output/journalist_home/lighting_v2/`. Billboard-facing lighting is approximate; no volumetric character/self-shadow. No new art or pipeline upgrade.


Character cast shadow: `Lighting/HomeLightingV2/Blockers/Character_DynamicFloorShadow` → HomeLightBlocker **Shadow Opacity**, **Maximum Floor Reach**, **Local Size/Centre**. Ellipsoid follows existing R10 feet through HomeShadowProxyAnchor; all V2 sources, floor only. Opacity0.8/reach2.2m; no per-frame limb silhouette/self-shadow. Contact oval retained. Character checkpoint used16 blockers; capacity is now32 after the later follow-up. Owner ambient0.15/foreground/legacy-source pruning preserved. Same-position light-left/right/high and off captures, A/D regression and saved reopen: `output/journalist_home/character_shadow01/`; [knobs/limits](../HOME_LIGHTING_V2_SETUP.md).


Desk lamp leak fixed: `Lighting/HomeLightingV2/Blockers/Desk_Tabletop_Blocker` replaces the Point-only coarse desk box in the same slot. Floor Shadow Only off /Only Source empty; Local Centre(0,0.82,0), Size(1.35,0.10,0.90). Ignore Receiver=desk Visual; Own Surface Band Depth0.2 protects only painted tabletop from false self-shadow, while legs/other receivers below are occluded. Source and furniture transforms unchanged. Edge spill on the floor is legitimate. Actual before/after and proof: `output/journalist_home/desk_spot_block01/`; knobs in the lighting guide.


Blocker capacity now32 (C#+shader, still8 lights), leaving room beyond the saved16 for window mullions. No scene rewrite/duplicate divider. Place/map HomeLightBlocker under field.Blocker Root; for a window divider use Floor Shadow Only off, Only Source empty and opacity1. Geometry-linked bounds follow the MeshFilter; otherwise edit Local Size. HomeLightField context menu → Log Lighting Capacity; Clear removes old Console history. Actual32nd-slot window render, overflow33/recovery, legacy16-array migration, desk/character regressions and reopen proof: `output/journalist_home/blocker_capacity01/`. [Exact setup](../HOME_LIGHTING_V2_SETUP.md).


Open-Editor repair verified: the old desk proxy had returned in the actual Editor/saved scene. Assets > Refresh, then **89.4 > Home Lighting > Repair Desk Tabletop Blocker** now repairs the loaded scene (old/new name accepted), preserves current authoring edits, records Undo and saves. No reopen/rebuild/auto-migration. Applied in the primary Editor and Ctrl+S confirmed; current light colours, camera, R10 and owner's window divider retained (17 blockers). Proof: `output/journalist_home/desk_spot_check02/`.
