# JournalistHome — programmer handoff

Open `Assets/_Game/Scenes/JournalistHome.unity` or **89.4 > Play Current Game**. The saved scene is never regenerated on open. Phone → case → packing → exit ends the home milestone; R restarts. A/D walks/reads, E interacts, Esc cancels, Shift switches radio, F1 selects language. F5/F6 review source lights.

Owner controls:
1. `Actor/PlayerBody`: **Move Speed** and **Walk Animation Speed** remain owner settings. R10 PNGs and the pinned motion asset are preserved.
2. `Architecture/Camera/HomeCamera_12deg_8x4.5m`: **HomeCameraFollow** target, **Room Horizontal Limits**, **Dead Zone Half Width**, **Smooth Time**. The legacy object name does not describe the current owner zoom: size1.5, tilt12°. At16:9 useful camera travel is≈2.03m; wider views use a centred fallback. Only X follows.
3. `Architecture/BoundaryTransition_WorldAnchored`: **HomeBoundaryFade** tint, opacity, feather width and room bounds. Tint also owns camera exterior color. Default plum-blue#29233D, feather0.22m; keep the front edge clear of feet. No blur/grain/screen vignette.
4. Furniture moves by FootAnchor. Lights remain under Lighting; one actor oval is retained. Audio sources remain under Audio/Prologue.

Unity6000.3.8f1 checks: matched960 before/after, static/follow comparison, real A/D traversal, camera clamps/fallback, five interaction accesses, light toggles, wall blocking, endpoint/restart. Current R10 and owner light/material edits were used unchanged in an isolated project. No standalone build or human audio audition.

Evidence: `output/journalist_home/camera_surface_polish/verification.json`. READY **HOME_SURFACES_01** is imported: `Data/JournalistHome/Materials/SurfacePolish01/` owns the rendered wall/floor/lower-wall materials. Their `_Tint` and `_UvTransform` preserve existing values; originals remain available. Source recipe: `output/art/journalist_home_surface_polish01/`. [Source/edit index](../JOURNALIST_HOME_START_HERE.md).
