# HOME_FOREGROUND_01 — one right cabinet edge

One preferred dark plum-brown cropped cabinet corner; no left counterweight. Export: `sprites/cabinet_edge.png`. Master: `source/cabinet_edge_generated.png`; exact editable recipe: `settings.json`, `tools/PrepareForeground.cs`. Flat raster, not layered painting. Raw left crop was mirrored and its cropped opaque outer plane continued offscreen; contour was not stretched.

Pinned programmer contract/capture: `source/slot_contract.json`, `source/clean960.png`. Current saved camera: ortho2, tilt12°,16:9. Never reset to old1.5/2.25 framing.

Import **Single / Full Rect**,256×1024, PPU426.6666565, pivot(.5,0), scale1. Root `(3.73,0,-4.5)`, visual rotation `(12,0,0)`, sorting300, behind overlay UI. Root is the cropped-canvas bottom centre, not visible furniture feet. Right/bottom remain clipped; do not shift inward to reveal the object.

Use private **Sprite-Unlit-Default**, renderer white/alpha1; PNG already owns dark pigment. Clamp/bilinear/sRGB/alpha transparency, uncompressed for review. No shared-light-field replacement, repeated tint or ground shadow. Interior alpha255; only top/left contour feathered, sigma3.8 export pixels≈1.2px at960.

1. Copy consumed delivery to a new revision; edit the flat master/crop/colour settings.
2. Run `tools/build.ps1` with Windows PowerShell/System.Drawing.
3. Run `tools/compose.ps1`, inspect960 proof, then `python tools/verify_art.py` and `python tools/publish.py`.
4. Programmer imports and checks camera travel, interactions, ceiling/fade/UI layering before disabling old experiments.

`preview/placement_comparison_960.png` is an **offline composite on an actual current Unity clean capture**, not imported-engine evidence. Alpha stays beyond protected hero+margin worldX3.40. Programmer owns real travel tests. Original wardrobe, owner art, hero, surfaces and Unity were not edited by designer.
