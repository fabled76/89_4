# HOME_SURFACES_02 — wide boards, broad plaster, one preferred set

Supersedes HOME_SURFACES_01 as the preferred art proposal. Earlier exports/recipe remain unchanged. No Unity scene/material, hero, furniture or source dependency was edited.

## Import and physical construction

Use `exports/Stucco_HomeR02.png` and `exports/Wood_WideBoardsR02.png`, both2048² opaque sRGB. Wood has **8 equal horizontal board courses**, sparse staggered end joints and simplified broad grain. This is a controlled reconstruction from the home's wood identity and an explicit8-course layout, not stretching or Gaussian-blurring the old dense texture. Wall has broad soft20–40cm trowel/paint forms, no added cracks or coarse relief.

The actual mesh UV basis remains world position /2. Change the custom shader's **`_UvTransform`**, not a second mesh transform or an ignored texture ST:

- Wall: `[1,1,0,0]`, repeat2×2m. Same neutral ivory pigment; existing Warm_Plaster tint.
- Floor: `[0.8333333333,0.8333333333,0,0]`, repeat2.4×2.4m;8 courses give **.30m board width along world Z**, grain/long edges along world X.
- Lower wall: `[0.8333333333,0.8823529412,0,0]`, repeat2.4m along world X and2.2666667m vertically;8 courses give **.2833333m course height**, three courses across the .85m wainscot. Keep its separate darker tint.

Lower-wall geometry has no individual board divisions: these widths are supplied by image+UV sampling only, with no physical bevel/collision/self-shadow. No ProBuilder cuts are required. At the current960 reference,12°/ortho1.5, D=180: floor course spacing projects to≈11.23px and lower-wall course height≈49.89px. Window/door/geometry positions remain unchanged.

## Pigment, tint and harmony

`source/color_and_tiling_contract.json` is authoritative for suggested values/roles. PNG means: plaster `[228,225,217]`; natural wood `[118,88,59]`. Wood reduces excess orange chroma locally; no global orange/teal LUT, purple cast, lamp patch or vignette. Keep current material `_Tint` exactly once: wall#D5B5A0, floor#D7BDA6, lower wood#96765D. Illumination remains owned by the existing runtime field. Do not multiply those tints into the PNG and then apply them again in Unity.

The warm coral field, subdued brown wood, fixed tobacco R10, ivory desk/bedding and burgundy upholstery retain the selected C family without making every surface an accent. Teal/plum roles are references for existing accents/exterior, not instructions to recolour props. Large planes have quiet detail and lower value than ivory action surfaces. Warm/neon capture still pushes the fixed hero's face/hair/jacket strongly orange; this is an existing light-response issue, not fixed by recolouring R10. Optional future correction belongs to the existing local light field after review. Dark ambient mode also limits trouser/wood separation; no silhouette-readability guarantee in arbitrary darkness is claimed.

## Evidence and edit/re-export

Actual current-R10 engine **before** frames are retained as `source/warm_R10.png` and `ambient_R10.png`. The latter is dim lights-off ambient, **not unit-neutral lighting**. Each has a matched OFFLINE after in `preview/*_comparison_960.png`. These use UV-ratio replacement on the current screenshot, with alpha masks from actual scene objects and a conservative captured-R10 safety contour. Fixed opaque foreground/UI pixels are unchanged. They approximate projection/mip filtering and camera masks; they are NOT actual R02 Unity renders. `neutral_material_comparison_960.png` is a separate computed unit-neutral material comparison using the same tint, not an engine neutral-lit scene. No neutral-lit current engine capture was available. Programmer must capture actual R02 warm/ambient/neutral before/after after import.

1. Open retained flat `source/*_art_edit.png` in Krita for bounded form/grain edits. `eight_board_layout.png` defines the8-course construction. These are flat rasters, not layered paintings.
2. Adjust `settings.json` for local contrast/target mean; physical repeats/board counts are explicit metadata. Preserve8 courses unless the contract is revised deliberately.
3. Run `powershell -NoProfile -ExecutionPolicy Bypass -File tools/build.ps1` from this directory. It writes only versioned exports and offline comparisons; no Unity operations.
4. Inspect materials, warm and dim-ambient views at960. `tools/project_occluders.py` can rebuild masks from a changed scene, but matching screenshots/poses must also be refreshed. Do not interpret old frames as current proof.
5. Run `python tools/publish.py` after review. It validates existing files/hashes, colour/edge/dimension checks and protected foreground, then publishes revision READY and root READY pointer. Use a new revision after consumption.

Raw imagegen outputs were1254², uniformly resampled to2048 for delivery; no extra source resolution is claimed. Only the outer24px strip receives periodic edge correction; a thin periodic board joint closes the eighth course. No uniform blur is used in this revision. Provenance/prompts/layout, actual current material snapshots, settings and executable recipe are retained. Programmer alone imports and verifies current owner changes.
