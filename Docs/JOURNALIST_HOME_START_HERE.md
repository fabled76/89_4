# JournalistHome — current project

Open `Assets/_Game/Scenes/JournalistHome.unity` in Unity6000.3.8f1. **89.4 > Play Current Game** opens the authored scene; it never regenerates it. Build Settings contains only this scene.

A/D walks/reads; E interacts; Esc closes reading; F1 then1/2 selects EN/RU. Phone → case → bag → exit. R restarts at the endpoint. Radio is a visible packable prop only; no Shift ability, radio tutorial, broadcast or switch audio in this prologue. F5/F6/F7 review desk/window/point lighting.

## Current inputs

- `Assets/_Game/`: actual saved scene and dependency-complete runtime assets, scripts, localization and active tests. A few shared resources keep their existing Studies paths to preserve GUIDs; only dependencies remain there.
- `SourceArt/JournalistHome/Character_R10`: exact selected34 PNGs, registration, six clip contracts and frozen READY/manifest. `owner_editables/` retains the two existing Krita masters. Owner PNGs are authoritative; no animation/art regeneration.
- `SourceArt/JournalistHome/{Furniture01,Props_V02,Foreground01}`: selected editable masters/inputs and original provenance. Furniture has three ORA masters. `INPUTS.json` hashes the kept payload. Existing generated-origin art remains temporary; this house is not claimed to be wholly photographic. New sources follow Art Bible0.7. Current raw owner photographs remain beside runtime home art; licensing confirmation is still pending where no license was supplied.
- `AudioProduction/JournalistHome/Session/JournalistHome_SourceDesign.rpp`: original room/rain and phone tracks, local sibling media and four unchanged exports. No new audio or REAPER audition/render-parity claim.
- `SourceArt/JournalistHome/Setup/JournalistHome.unity[.meta]`: kept authored baseline. **Restore Missing Scene From Kept Baseline** restores only if the scene is missing; refuses to overwrite an existing/dirty scene. No CurrentPlayable/motel data or ignored output required. This is a checkpoint, not an automatic synchronization mechanism for later edits.

Run `python Tools/JournalistHome/current_inputs.py` and `python Tools/JournalistHome/pin_character.py` from the project root. The latter verifies pinned source/clip data, preserves existing owner PNGs and never writes the scene. New content uses Unity String Tables and Inspector page keys; see [localization](LOCALIZATION.md). [Programmer controls/checks](Handoffs/PROGRAMMER_HOME.md).

## Local archive and restoration

`LocalArchive/2026-11-22_PreHome/` contains old motel/CurrentPlayable routes, unused studies, builders/tests, production revisions and old output evidence, with Unity asset/meta pairs. It is outside Assets and ignored by Git. `manifest.json` records original/archive paths, sizes and SHA256; `README.md` gives restore steps. Original versions of scoped edited files are under `OriginalFiles/`. Archive contents are local only; back up this directory separately if historical work must survive disk loss. Git history remains intact.

Restore a coherent route group with its assets/meta and dependencies into a separate project copy, verify hashes, then allow Unity to import. Never overwrite current files or regenerate GUIDs. Archived UI/tests/code are not dependencies of the current home. The separately active `output/art/protagonist_home_actions01/` offline proofs are protected and not integrated or archived by this cleanup.

Meaningful current tests are under `Assets/_Game/Tests`; retained captures write `TestResults/`. Final cleanup validation uses a Git-index-only project without LocalArchive/output. Results and limitations are recorded in the programmer handoff. No standalone build or destructive Git maintenance is claimed.
