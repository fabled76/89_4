# Playable journalist home

Checkpoint **92e808a** integrates the released shell (9312e78 / 5ca1393), frozen **CHARACTER_HOME_R09_V1** and b90e107 shared lighting. Open `Assets/_Game/Scenes/JournalistHome.unity`; **89.4 > Play Current Game** opens this saved scene without regeneration. It is the sole active build scene.

Move Speed=2; Walk Animation Speed=0.5; release stops immediately. Walk A/D; E interacts; A/D reads; Esc cancels; Shift toggles radio; F1 opens language selection (1 EN / 2 RU). F5/F6 independently toggle warm/window light for review. Finish phone and case, pack the bag, then use the exit. The endpoint offers R restart; it never loads the historical motel. Packed case text remains accessible through the bag.

Owner editing:
1. Move furniture by its FootAnchor; keep local contact children together. Camera: `Architecture/Camera`.
2. Adjust home materials in `Data/JournalistHome/Materials`: `_Tint`, `_MainTex`, `_UvTransform`.
3. Edit `Lighting` source components/field; one actor oval follows the foot anchor.
4. Character timing/sprites: `Data/JournalistHome/Integration/HomeCharacterMotion.asset`. Preserve native PPU/pivot. Sources: frozen delivery under `output/art/protagonist_sprite_v01/`.
5. Audio: `Audio/Prologue` sources; replace clips with exports from the pinned REAPER session. Text uses existing Prototype tables and evidence assets.

Unity 6000.3.8f1: complete EN/RU real-input PlayMode route and saved-scene EditMode check passed in an isolated project. Screenshots/proof: `output/journalist_home/HOME_VERIFICATION.json`. Follow-up A/D facing and F1 overlay checks passed. Main Editor was left open; no standalone build or hearing-based audio acceptance.

Facing uses the visual transform once; physics stays unmirrored. Limits: left art is mirrored; authored turns remain sparse; cabinet/door/curtains/exterior are placeholders; borrowed props retain baked shading. Reading immediately interrupts motion. Archive stays in place; see [start guide](../JOURNALIST_HOME_START_HERE.md).
