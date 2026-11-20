# JournalistHome

Open `Assets/_Game/Scenes/JournalistHome.unity`, or choose **89.4 > Play Current Game**. Opening never rebuilds the room. Build Settings includes only this scene. Integration checkpoint: **92e808a**.

Complete the phone call and read the case, prepare the travel bag, then use the exit. A/D walks horizontally and turns pages; E interacts; Esc cancels reading; Shift controls radio. F1 opens EN/RU settings (1/2); the preference persists. F5/F6 are local light review switches. R restarts after the home endpoint.

Cancel and reopen documents freely. After packing, the bag can reopen the case. Departure ends this focused prototype; it does not enter the archived motel.

Editing and source guides:

- [Programmer: gameplay, scene wiring and verification](Handoffs/PROGRAMMER_HOME.md)
- [ProBuilder: camera, geometry and furniture anchors](Handoffs/PROBUILDER_HOME.md)
- [Environment: furniture/prop masters and exports](Handoffs/ENVIRONMENT_HOME.md)
- [Character: frozen R09 masters, timing and registration](Handoffs/CHARACTER_HOME.md)
- [Audio: REAPER media and runtime slots](Handoffs/AUDIO_HOME.md)

Unity verification: full EN/RU input-driven route, cancellation/review, restart, wall blocking/idle, radio/audio state, light switches and saved-scene references passed. Actual frames: `output/journalist_home/verified/`. Proof: `output/journalist_home/HOME_VERIFICATION.json`. Follow-up checks confirm correct rendered facing for A/D and F1 above the endpoint. These checks used an isolated Unity copy; no standalone build or human audio audition is claimed.

Historical material is **archived in place** to preserve GUIDs, scene strings, recipes and REAPER relative media. Inventory: `output/journalist_home/ARCHIVE_INVENTORY.json`; no physical moves/deletions. For the old connected route choose **89.4 > Archive > Play Historical Connected Route**. To test its departure, temporarily add `CurrentPrologue.unity` and `CurrentMotel.unity` to Build Profiles; restore home-only afterwards. The historical route PlayMode tests require that temporary historical build list before entering PlayMode.

Known limits: placeholder cabinet/door/window dressing; prelit borrowed props; sparse turns and mirrored left motion. Next: review motion/interaction pacing here, replace the missing home props, and audition/balance existing audio.

Movement tuning: select `Actor/PlayerBody` > `PlayerController2D` > **Move Speed** (default **2 m/s**). It responds immediately to Inspector changes, including during Play. Play-mode edits are temporary. Release stops horizontal physics on the next fixed step; the exit turn settles in place. The original entry/exit stepping clips remain in the pinned asset but are unused by this responsive controller. Walk cadence follows actual distance, so blocked movement does not keep stepping.

Leg cadence: `Actor/PlayerBody` > `HomeCharacterController` > **Walk Animation Speed**. Default **0.5** halves the distance-based frame cadence; try **0.35** for slower legs or **1** for the original cadence. It does not change Move Speed or idle timing. Tune outside Play to retain the value.

Camera/boundary polish: **HomeCameraFollow** on `Architecture/Camera/HomeCamera_12deg_8x4.5m` exposes Room Horizontal Limits, Dead Zone Half Width (0.7m), Smooth Time (0.25s) and target. The current owner size1.5 and tilt12° are preserved: at16:9, room width7.36m allows≈2.03m horizontal travel. Larger viewports centre automatically; height/depth never follow gait. **HomeBoundaryFade** on `Architecture/BoundaryTransition_WorldAnchored` exposes exterior tint#29233D, opacity1, feather0.22m and world room bounds. It also supplies the camera background color. Keep its front feather away from feet. Actual960 frames and traversal CSV: `output/journalist_home/camera_surface_polish/`. READY HOME_SURFACES_01 is now imported.

Rendered surfaces: `Assets/_Game/Data/JournalistHome/Materials/SurfacePolish01/` contains Warm_Plaster_Polish01, Wood_Floor_Polish01 and Wood_LowerWall_Polish01. Edit `_Tint` for each material; `_UvTransform` retains physical UV scale/phase. Their `_MainTex` uses the two exports in `Assets/_Game/Art/JournalistHome/Surfaces/Polish01/`. Floor and lower wall share wood RGB but retain separate existing tints. Original materials/textures are preserved. Editing recipe and provenance: `output/art/journalist_home_surface_polish01/`; change a new version of settings.json and rebuild/publish as described in its HANDOFF.md. Matched current-R10 before/after960 frames and actual traversal: `output/journalist_home/camera_surface_polish/final/`. Final three scoped PlayMode checks passed in the isolated current-project copy. Later props V02 edits were merged before these captures; scene publication changed only three material GUIDs. Camera phase checkpoint: d889cae (serialization correction721e3d5).
