# Provenance and source roles

All three final furniture images are AI-assisted artistic assets created with the built-in image_gen tool in this Codex session on 2026-11-19. The tool does not expose a pinned model version. Outputs were copied into this workspace; untouched originals, exact prompts and accepted clean masters are retained. They have a photographic/textured appearance; no external furniture photograph was downloaded or represented as a licensed source. No reference-game pixels, brand labels or lore content are used. This note records provenance; it is not a claim of human-only painting or a legal opinion on generated imagery.

`source/*_geometry_guide.png` were made locally with Blender 5.3 from the retained `source/make_guides.py`, using only primitive dimensional shapes. These are measurement guides, not final runtime models or an asset batch. The basis is the frozen 12-degree zero-yaw orthographic projection; the tighter source crop increases reference density without changing the projection. Final runtime registration uses the ProBuilder contract, not the guide crop's scale.

Desk: `desk_generated.png` first pass, then `desk_corrected.png` bounded projection correction; master is derived from the latter. Chair: `chair_generated.png`. Bed: `bed_generated.png`. Every image was generated as one isolated object on transparent alpha. No furniture was cropped out of a room image. Tool output alpha is retained; technical cleanup zeros nearly transparent pixels and normalizes coverage >=250 to opaque before uniform resampling. No new random grain is added.

Contact layers are locally authored deterministic Gaussian coverage masks, with editable parameters in BuildFurniture.cs. They contain no sampled room texture or another item's shadow.

`source/hero_reference.png` is a byte copy of the already imported selected static hero, used only in the offline mockup. This assignment creates no protagonist design, animation, lighting or shadow asset. Do not ship or re-import this duplicate as a new character asset.

`source/room_empty_reference.png` is a byte copy of `output/sprite_room_probuilder/game_empty_shell.png`, an existing actual Unity screenshot. It is used only as a labelled review backdrop, not a furniture source or deliverable room plate. Its architecture uses the existing Poly Haven CC0 textures documented in `Assets/_Game/Art/Studies/SpriteRoom/TextureProvenance.json` and `TextureLicense.txt`: white_stucco_02 (Dimitrios Savva) and old_wooden_floor_02 (Charlotte Baglioni / Jenelle van Heerden). No new architectural image source was acquired here. Original source/license documents remain in place.

`source/contract_v1.json` is an unmodified snapshot of the other agent's published slot/scale contract. Its hash is recorded and checked against the live file before publishing READY. All package image/source hashes are recorded in manifest_v01.json; older studies remain untouched.
