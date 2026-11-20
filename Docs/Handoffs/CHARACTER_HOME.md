# Character home — CHARACTER_HOME_R09_V1

Frozen working delivery: `output/art/protagonist_sprite_v01/delivery_home_r09_v1/manifest.json`; readiness and manifest hash: `READY.json` beside it. This is the chosen R09, with inherited R08/R06 idle, turn, timing and registration resolved locally; no manifest chain is required.

Import only delivery `runtime/character/*.png`: 34 RGBA frames, eight walk poses. `contracts/clips.json` supplies exact order, holds, roots and endpoints; the manifest embeds these facts too. Idle is 3/4; entry is turn→step→near-profile walk; exit is step→turn→idle. Walk: 0.96s, 0.72m/s, 0.6912m/cycle. Idle: 4s. Entry/exit: 0.96s each. Stop is authored at walk_00, not arbitrary phase.

Editing:
1. Copy the frozen delivery into a new working version; preserve this baseline.
2. Appearance masters: delivery `source_snapshot/source/masters/{profile,three_quarter}/profile_authority.png` for continuous face/coat/arm; `part_leg.png` and `part_leg_far.png` for trousers/boots. These are raster masters, not layered paintings. Masks, joints and deformation live in `source_snapshot/source/model.py`; derived `bind_*`/`continuous_upper.png` are not the input authority.
3. Change pose/geometry/timing in that recipe/build and re-export; update clip holds, displacement and manifest together. Historical script dependencies are pinned in `source_dependencies.json`; keep original revisions in place.
4. Import at PPU331.03447187244575, canvas480×640, pivot(0.5,0.046875), root(240,610) from top-left; nominal height≈1.756m. No rescale to1.8m. Camera reference:12°. Right-facing only; left mirroring/up-down views remain unvalidated.

Use **one programmer soft floor oval**. `evidence/contact` and `evidence/silhouette` are audit/debug exports, not additional live shadows. Sparse turns still visibly switch historical paintings. Synchronize stepping with actual travel; stop stepping when blocked. No Unity integration or new art iteration was performed. Audit results: delivery `audit.json`.
