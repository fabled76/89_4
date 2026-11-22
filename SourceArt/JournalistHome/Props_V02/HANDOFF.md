# Home props V02

Current scene: Assets/_Game/Scenes/JournalistHome.unity. Eight separate sprites are applied: telephone cabinet, door leaf, window frame, curtain pair, telephone, radio, envelope and travel bag. Existing anchors, interactions, owner exterior material, R10 character and lighting settings remain. Original missing-art plane renderers are disabled, retained under their existing anchors.

Masters: source/*.png here, generated/edited with built-in image_gen; these are flat RGBA rasters, not layered paintings. Cropped exports: sprites/*.png. Unity imports: Assets/_Game/Art/JournalistHome/Props_V02/*.png. registration.json records source crop, native PPU, semantic pivot and exact runtime hash for every item. No nonuniform stretching or new cast-shadow layers. Exterior.png is an optional unplaced alternative; the owner's existing window view is used.

Edit one master in an RGBA editor, export its crop with the recorded registration, and replace its versioned Unity sprite deliberately. Move the parent anchor to retain gameplay alignment; preserve scale=1. Cabinet uses bottom support; telephone pivot is its body/base contact, excluding the hanging cord. Window frame openings retain transparency; curtains are a separate sprite from the frame.

The explicit editor command 89.4 > Journalist Home > Apply Finished Props V02 updates only these prop renderers and their light-field registration; it does not build or open a scene. It saves the current home, so use it deliberately rather than as a startup action. Scope-limited import null-handling was corrected before successful integration.

Actual Unity camera render: previews/home_finished_props_1600.png. verification.json checks eight live sprite references, hashes, retained R10 pixels and the single actor oval. Full gameplay route/audio was not retested. Painted camera/shading remains an approximation; the owner retains current composition/light choices. Prompts/provenance: source/prompts.json.
