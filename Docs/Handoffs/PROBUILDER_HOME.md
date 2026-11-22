# ProBuilder home — shell handoff

Open **`Assets/_Game/Scenes/JournalistHome.unity`** or **89.4 > Journalist Home > Open Saved Home**. The shell preserves the original home's arrangement: bed left, writing desk/window middle, telephone to its left, exit right. It is independently editable; opening/playing never rebuilds it.

Hierarchy: **Architecture / Furniture / Props / Actor / Lighting / Audio / Interaction / ReviewGuides**. Geometry is ProBuilder; furniture uses three pinned READY sprites with local contact layers. Actor is static frozen R09 idle with one reused soft floor oval. Audio and interactions are unconfigured; source-light anchors are empty. Gameplay, animation and shared-light integration belong to the programmer after SHELL_READY.

Dimensions: room7×3×2.7m, floorY0, pathZ−.2. Camera12° downward, orthographic2.25, target(0,1.22,0), 16:9; projected1920 density240px/m. Furniture retains nativePPU263.414634 and unit scale; R09 retains331.034472 and≈1.756m height.

Editable/runtime assets: `Assets/_Game/{Art,Data}/JournalistHome/`; construction: `Assets/_Game/Editor/Studies/JournalistHomeBuilder.cs`. Exact masters, copies and hashes: `Assets/_Game/Art/JournalistHome/source_map.json`. Original composition: `CurrentPrologue.unity`; furniture: `output/art/sprite_room_furniture_batch01/`; actor: `output/art/protagonist_sprite_v01/delivery_home_r09_v1/`.

1. Move an item by its **FootAnchor**, carrying its visual/contact layer together.
2. Edit architectural faces with ProBuilder; preserve opening gaps and floorY0.
3. Change task-owned material tint/tiling in `Data/JournalistHome/Materials/`.
4. Replace a sprite using its recorded semantic pivot and PPU; keep uniform scale.
5. Adjust Camera under Architecture; save Ctrl+S. Frame Scene View Only changes no Game camera.

Missing art: telephone cabinet, home door, curtains/frame and exterior. Plain planes disclose these gaps. Borrowed props retain baked warm shading/perspective. Shell materials are unlit; no complete playable home or dynamic relighting is claimed. Commit/hash/ownership release: `output/journalist_home/SHELL_READY.json`.


2026-11-22 consolidation: only current authored-home dependencies remain active. Historical captures/revisions/recipes referenced above are preserved under LocalArchive/2026-11-22_PreHome, not active build inputs. Current source authority and restore instructions: ../JOURNALIST_HOME_START_HERE.md. Do not regenerate the room from older measurements.
