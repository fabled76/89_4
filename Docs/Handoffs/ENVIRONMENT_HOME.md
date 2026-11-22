# Environment home — props V02 / surfaces R02

Foreground **HOME_FOREGROUND_01**: `SourceArt/JournalistHome/Foreground01/HANDOFF.md`. One right-edge sprite:256×1024, PPU426.666657, pivot(.5,0), root(3.73,0,-4.5), rotationX12, order300. Private unlit/white tint; opaque body, soft alpha. Composition proof is offline; programmer verifies ceiling/fade/travel.

Open `Assets/_Game/Scenes/JournalistHome.unity`. Props V02 are applied; **HOME_SURFACES_02 is ready for programmer import**, not yet verified in Unity. Root `output/art/journalist_home_surface_polish01/READY.json` pins the preferred revision; R01 remains intact.

Surface entry: `output/art/journalist_home_surface_polish01/revision_02/HANDOFF.md`. Flat accepted masters: `source/Stucco_art_edit.png`, `source/Wood_art_edit.png` there; exports: `exports/Stucco_HomeR02.png`, `exports/Wood_WideBoardsR02.png`. Recipe: `settings.json` + `tools/FinishR02.cs`; not a layered painting.

Eight courses give30cm floorboards and28.333cm lower-wall boards, three rows across85cm. With meshUV=world/2, shader `_UvTransform` is floor `[5/6,5/6,0,0]`, lower wood `[5/6,15/17,0,0]`, plaster `[1,1,0,0]`. `source/color_and_tiling_contract.json` defines roles/tints: PNG pigment, one material tint, separate runtime light.

Current cabinet/door/window/curtains/phone/radio/envelope/bag masters and imagegen prompts: `SourceArt/JournalistHome/Props_V02/source/`; flat RGBA, not layered paintings. Exports: that package's `sprites/`; runtime: `Assets/_Game/Art/JournalistHome/Props_V02/`. `registration.json` records pivots/crops/PPU/hashes. Exterior was not replaced. Furniture ORA: `output/art/sprite_room_furniture_batch01/source/`.

1. Copy consumed delivery into a new revision; edit one accepted master in Krita.
2. Preserve prop registration; for surfaces adjust means/contrast in `settings.json` and retain8-course layout.
3. Run surface `tools/build.ps1`; inspect960 comparisons. Run `python tools/publish.py` after review.
4. Programmer imports UV/tint contract and checks actual R10 views; move FootAnchor/LeafAnchor, not gameplay triggers.

Surface afters are labelled offline UV-ratio mockups; warm/ambient before frames are actual R10. Dim ambient is not neutral-lit. Strong orange hero lighting/dark trouser separation remain separate light-review limits. No hero/furniture edits. Props checks did not replay full gameplay/audio.


2026-11-22 consolidation: only current authored-home dependencies remain active. Historical captures/revisions/recipes referenced above are preserved under LocalArchive/2026-11-22_PreHome, not active build inputs. Current source authority and restore instructions: ../JOURNALIST_HOME_START_HERE.md. Do not regenerate the room from older measurements.
