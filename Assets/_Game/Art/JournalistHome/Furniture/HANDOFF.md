# Furniture batch01 — designer handoff v01

Status: **three art assets delivered for bounded Unity integration; final art approval and engine verification pending**. See READY.json after validation. Authoritative item metadata: manifest_v01.json. This package does not change Unity, canon, camera, project settings or earlier studies.

## Exact delivery

- `sprites/desk.png`: independent empty writing desk, ivory laminate and warm walnut, nominal 1.35 × .65 m footprint, top .74 m. No receiver, papers, character or lamp glow.
- `sprites/chair.png`: independent rear-facing wooden chair, burgundy padded back/seat, .45 × .45 m footprint, seat .45 m, overall .85 m. Zero yaw, facing toward the desk. At this angle rear supports overlap the nearer pair.
- `sprites/bed.png`: independent bed, long axis world X, headboard on +X, 1.95 × .90 m footprint, mattress top .50 m, headboard .85 m. Ivory bedding, muted burgundy runner, low walnut frame.
- `shadows/*_contact.png`: three separate item-local alpha layers, never room/floor patches. Each uses the same canvas and pivot as its item.

These are photographic-looking/textured artistic sprites, generated individually from measured isolated geometry guides. They were not extracted from a generated room and are not renders of detailed runtime furniture. The desk received one additional art correction for unwanted tabletop convergence/proportion. Earlier attempts remain in source.

## Registration and integration

Pinned contract: `source/contract_v1.json`, copied from ProBuilder's `sprite_room_furniture_batch01_v1`. Use its exact camera: rotation (12,0,0), orthographic size 2.05, target (0,1.25,0), 16:9. No scene re-composition. Density is **263.4146341463415 px / projected metre**, also Unity PPU; scale (1,1,1). The protagonist's older source PPU is used ONLY to place that existing reference in the offline preview, never to size the furniture.

Each sprite has its own tightly padded canvas. `ground_anchor_px` is measured from top-left pixel edges; importer pivot = (anchor_x / width, 1 - anchor_y / height). It is the centre of the ground footprint, often on a transparent pixel. Do not choose alpha-bottom centre. All registration uses one uniform resample per asset; no anisotropic fit to the old rectangle. Exact canvas, alpha bounds, physical dimensions, master crop, source semantic anchor and resample factor are recorded in the manifest.

Apply camera-aligned rotation (12,0,0) ONCE to the preprojected art. Follow the frozen contract's depth-only offsets: visual -camera.forward*.50 m, contact -.51 m. These offsets do not change screen position under the orthographic camera; they prevent the lower bitmap from clipping the real floor. Do not project/tilt the bitmap a second time.

Preserve the saved roots: desk (-.85,0,.55), chair (-.90,0,.15), bed (2.05,0,.65). Keep furniture behind hero through the contract's SortingGroups. Chair is in front of desk. No occlusion split is needed at this composition. Unity import, moving an item .25 m and restoring it, collision with the floor, actual sorting and missing-reference checks belong to ProBuilder.

## Supports and shadows — limits

Footprint corners from the contract describe the reserved envelope. Real timber leg centres are inset: desk X ±.59, Z ±.265; chair X ±.19, Z ±.18; bed X ±.845, Z ±.36 metres relative to its root. Both envelope corners and four proposed support points are recorded. Near/front points were checked against the drawn soles. Far/rear support positions are symmetric inferred supports: zero-yaw artwork does not independently prove hidden 3D leg locations.

Contact layers are restrained procedural Gaussian coverage pads at those four projected support points, sigma .026 m on the floor X/Z plane, peak .18 each, dark plum-neutral. They are an explicit artistic approximation, not a physically solved lamp shadow. They may need strength adjustment after engine import. No long directional cast shadow, normal maps or relighting response is supplied.

RGB contains soft form shading, joinery occlusion and a mildly warm photographic material response. It is **not physically unlit albedo**. No heavy local lamp patch, neighbouring shadow, floor cast shadow or background plate is baked into item PNGs. Begin with the contract's Sprite-Unlit material. Dynamic response shared with architectural meshes remains unproven; avoid double lighting/grading. These objects do not establish a radio-controlled electricity rule.

## Reviews and editable sources

- `preview/neutral_960.png`: all three at actual supported gameplay scale, downsampled from the 1920 reference.
- `preview/room_mockup_960.png`: clearly labelled OFFLINE composition over an earlier actual Unity empty-shell screenshot, plus the existing selected static hero solely for scale. It excludes the other placeholder dressing. The snapshot has the older, stronger architectural texture treatment; the newer ProBuilder softened materials are not represented. This is not engine integration evidence and must never be used as a runtime room background.
- `preview/alpha_edges_1920.png`: actual sprite edges over light, teal and dark surfaces. Alpha is genuinely transparent, not a painted checkerboard.
- `source/furniture_*_v01.ora`: OpenRaster sources with separate sprite artwork, contact support and empty editable paint-retouch layer at runtime density. Open in an ORA-capable art editor. Higher-resolution accepted clean masters and untouched generated originals are retained separately.
- `tools/build.ps1` / `BuildFurniture.cs`: deterministic cleanup, uniform registration, contact matte construction and review composition. Requires Windows System.Drawing; does not touch Unity.
- `tools/package_and_validate.py`: read-only raster checks, ORA packaging and final metadata publication. Uses Pillow/NumPy for inspection only, not image editing.
- `source/prompts.json` and `source/desk_correction_prompt.txt`: exact built-in image_gen requests. Source guides, geometry recipe and camera crop notes are retained. Geometry is offline dimensional guidance only.

The artistic camera match remains a guided illustration, with small shape deviations rather than a calibrated 3D reconstruction. Measured top landmarks are within .015 m of the declared heights; width registration is within 2 output pixels including antialiasing. Check appearance in the real Game view before approval. No further furniture, character work or room generation is authorized by this handoff.

## Work record

Four art tool calls: three first-pass isolated objects, one desk correction. First desk had slight perspective convergence and a height mismatch; preserved as `source/desk_generated.png`, superseded by `desk_corrected.png`. No purchases, downloads, new accounts, external photographic furniture sources or reference-game imagery. See PROVENANCE.md and manifest for hashes and source roles. Actual checks cover file/alpha/density/registration/contact presence, not art quality or engine compatibility.
