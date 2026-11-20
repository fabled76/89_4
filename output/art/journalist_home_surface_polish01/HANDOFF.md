# HOME_SURFACES_01 — preferred wall and wood

Use `exports/Stucco_HomePolish01.png` for Warm_Plaster and `exports/Wood_HomePolish01.png` for BOTH Wood_Floor and Wood_LowerWall. Files are2048×2048 RGBA, opaque sRGB, same orientation and material scale as current home inputs. Keep world UV /2, phase, Repeat and mipmaps. No new pattern or geometric rescaling. READY means art files and diagnostics exist; current R10 Unity comparison remains programmer-owned.

`source/tint_contract.json` pins actual current material tints: preserve them. PNGs retain existing mean pigment; material `_Tint` owns per-surface tint, runtime SharedLightField owns illumination. Lower-wall wood deliberately shares the floor derivative but keeps its darker existing material tint. Do not add a second colour grade. Current shader uses `_MainTex`, `_Tint`, `_UvTransform`; leftover `_Saturation`/`_Contrast` fields are not implemented controls.

Editable master is **parameterized processing of flat rasters**, not a layered painting. `source/*_Quiet_original.png` are byte-identical input snapshots. Two bounded image_gen detail edits are retained as guides, not shipped directly: tool returned1254²; guide is uniformly aligned to2048 and contributes only3–4% of one medium-detail band. Original large-scale pattern owns structure. Guide contribution fades out at edges. Periodic scale-band reconstruction preserves original texel phase; a directional original-wood edge mask protects board structure. Fine grain and medium contrast have independent wall/floor gains. Source channel means are restored; no lamp/neon/vignette is introduced.

1. Edit `settings.json` (wall/wood medium_gain and fine_gain separately; smaller = quieter). Copy to a new revision once this delivery is consumed.
2. From the package directory run `powershell -NoProfile -ExecutionPolicy Bypass -File tools/build.ps1`. It writes only package exports/previews.
3. Inspect `preview/texture_crops_960.png`, full tiles and room comparison at960.
4. Run `python tools/publish.py` after review. It checks source hashes, alpha, dimensions and frequency/edge diagnostics, then publishes manifest/READY. Programmer imports home-owned copies and verifies engine sampling/current R10 appearance.

Room comparison is **offline and approximate**: selective screen-space frequency reduction on the last available verified1600 frame, not an actual mapped render of these PNGs. Protected character/furniture/UI pixels are unchanged. Capture predates owner R10 art; do not treat it as R10 evidence. Surface mask is retained. No runtime room background is supplied. Actual before/after engine shots, camera/boundaries and light checks belong to programmer.

First numeric settings softened wood too much; the preferred revision uses a narrower fine-detail band and stronger board-edge retention. Only the preferred pair is published. No Unity/Assets, character, furniture or camera changes by designer. See PROVENANCE.md and manifest_v01.json.
