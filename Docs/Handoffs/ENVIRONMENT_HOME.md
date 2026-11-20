# Environment home — source handoff

Delivery: **HOME-SOURCES-01**, 2026-11-20. Source audit and furniture pin are ready; complete home art/camera integration is not.

Open `output/art/journalist_home_sources/revision_01/source_map_v01.json`: exact paths, hashes, crop offsets, current Unity GUIDs, legacy placement and per-item limitations. `furniture_pin_v01.json` beside it pins the existing desk/chair/bed without moving dependencies.

**Sources/exports:** `output/art/sideview_asset_pack_01/sprites/` contains `telephone.png`, `radio_portable.png`, `envelope.png`, `travel_bag.png`: flat generated RGBA masters, **not layered paintings**. Corresponding cropped exports are in `output/art/motel_arrival_trial/v03_floor_integration/runtime/`; existing imports are in `Assets/_Game/Art/CurrentPlayable/`. Original prompts: `output/art/sideview_asset_pack_01/prompts.json`.

Window, curtains and wooden home door remain baked into `output/art/motel_arrival_trial/v03_floor_integration/runtime/home_base.png`; no independent home masters found. Do not substitute motel dressing or ship that full-room plate as editable architecture.

Furniture: `output/art/sprite_room_furniture_batch01/source/furniture_desk_v01.ora`, `furniture_chair_v01.ora`, `furniture_bed_v01.ora`; exports `sprites/desk.png`, `chair.png`, `bed.png` under that package. ORA separates artwork/contact/retouch; base artwork remains flattened. High-resolution flat masters, imagegen prompts and PowerShell/System.Drawing registration recipe are retained there.

1. Select one mapped master; copy to a new revision.
2. Edit locally in an RGBA/ORA-capable editor; preserve silhouette, canvas and semantic support. No new clues.
3. Export PNG RGBA; record crop offset, pivot and hash. Never overwrite legacy dependencies.
4. Check at960 against the final home camera, then give paths to ProBuilder/programmer.

Furniture is preprojected12°, D=263.4146341463415; legacy home was ortho2.25. Do not inherit stretching. Phone has elevated perspective; warm shading is baked. No pixel cleanup was necessary; final camera/light compatibility remains pending. Unity and character outputs untouched.
