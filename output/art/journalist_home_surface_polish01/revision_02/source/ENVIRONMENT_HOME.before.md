# Environment home — current props V02

Applied delivery: output/art/journalist_home_props_v02/manifest.json. Open Assets/_Game/Scenes/JournalistHome.unity. Eight separate updated sprites are now used: telephone cabinet, door, window frame, curtain pair, telephone, radio, case envelope and travel bag. The owner's current exterior/window material, furniture placement, R10 character and gameplay components are retained. Earlier missing-art planes are disabled, not deleted; anchor names still include historical MISSING_ART labels.

Flat RGBA masters: output/art/journalist_home_props_v02/source/*.png. Exports: sprites/*.png under that delivery. Runtime: Assets/_Game/Art/JournalistHome/Props_V02/*.png. registration.json in the delivery/runtime folders gives exact crop offsets, PPU, pivots and hashes. Built-in image_gen created five new assets and edited four existing props; source/prompts.json records the briefs/requests. These are not layered paintings. Optional exterior.png was not placed.

1. Edit one master and preserve its semantic support/canvas registration.
2. Export and replace the corresponding versioned sprite; preserve uniform scale and recorded pivot/PPU.
3. Move the parent FootAnchor/LeafAnchor rather than an unrelated gameplay trigger.
4. Adjust current home light components separately; no baked floor/cast shadows were added.

Existing desk/chair/bed masters remain output/art/sprite_room_furniture_batch01/source/*.ora. Prior legacy audit: output/art/journalist_home_sources/revision_01/source_map_v01.json.

Actual Unity camera image: output/art/journalist_home_props_v02/previews/home_finished_props_1600.png. Reference/hash/alpha/registration checks passed. Full gameplay route and audio were not replayed for this art update. Painted projection and form shading remain approximate.
