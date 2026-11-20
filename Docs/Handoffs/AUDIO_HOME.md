# Home audio handoff

2026-11-20. Pin: **home-audio-reuse-2026-11-20-v01**. No audio generation, Unity edits or commit in this handoff.

Open [Prologue_SourceDesign_v01.rpp](../../AudioProduction/PrologueAssignment/Session/Prologue_SourceDesign_v01.rpp). Keep its sibling `Source/` intact: 15 component WAVs. The [pinned manifest](../../AudioProduction/PrologueAssignment/PINNED_HOME_AUDIO_v01.json) lists exact readable paths, tracks, hashes, GUIDs and runtime slots.

SourceDesign markers → exports → runtime:

- 0 s: `room_air` + `outside_rain_softened` → `amb_prologue_room_loop` → ambience.
- 42 s: `receiver_hiss` → `radio_prologue_loop` → broadcast, **hiss only**.
- 68 s: `bell_a/b` → `sfx_phone_ring`; 72 s: contacts/friction → `sfx_phone_pickup`; 74 s: contacts/friction → `sfx_phone_hangup`.
- 76/78 s: dry switches → `sfx_radio_on/off`.
- 83 s: road/glass layers → `sfx_travel_transition` → CurrentJourney departure.
- 80 s tuning is historical: assigned but bypassed by the current arrival mode.

CurrentPrologue uses `Assets/_Game/Audio/Prologue/v01/`; all nine imports match production exports. Room/broadcast/ring/pickup gains are 0.8; switches/hangup 1; journey 0.3. Programmer owns JournalistHome migration and its home-only endpoint.

1. Save an editing copy beside the original RPP.
2. Solo the named component group; adjust its balance without moving media.
3. Select its complete marker interval; render WAV PCM, 48 kHz/24-bit, mono for localized effects, stereo for ambience/travel. Preserve loop joins; exclude preview ducking.
4. Use a new export filename; supply programmer the file and manifest slot. Keep originals/GUIDs; verify replacement in the new home.

[Historical mix session](../../AudioProduction/PrologueAssignment/Session/Prologue_ListeningPreview_v01.rpp) requires nine `Exports/` WAVs; its arrival tuning is obsolete. Both sessions and sources are **TEMP procedural drafts**, without audition/final-quality approval. REAPER render parity remains unverified. No final radio program or character voices. Production is currently untracked: checkpoint KEEP dependencies before archival; only Python bytecode is a cache candidate.
