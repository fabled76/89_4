# 89.4 — NARRATIVE BIBLE

**Version:** 1.4  
**Date:** 2026-11-15  
**Status:** Pre-production / first playable episode completed in Unity  
**Project:** Game Off 2026 — theme **SHIFT**  
**Document owner:** Narrative / game design  
**Implementation:** Unity 2D, C#, Codex-assisted

> **Purpose:** The authoritative reference for the game's agreed narrative identity, player experience, character functions, and story-related mechanics. This document is deliberately **not** a complete screenplay or a mandate to implement every idea. Do not confuse an explored option with an approved decision.

## 0. Decision labels and precedence

- **CANON** — approved direction; changing it requires an explicit design decision.
- **WORKING** — preferred direction for prototyping, not final canon.
- **OPEN** — unanswered; do not invent an answer merely to fill a content gap.
- **REJECTED / DEFERRED** — not part of the current playable scope.

When older design notes conflict with this Bible, prefer the most recent **CANON** entry here. Existing code is not automatically narrative canon. A placeholder dialogue line is not proof that its fictional claims are true.

---

## 1. Identity and creative promise

**Working title:** **89.4** (**WORKING**, strongly preferred over *Dead Air*). The number suggests a radio frequency and a mystery; its exact in-world significance is **OPEN**. The town has no approved name.

**Genre:** Atmospheric supernatural detective mystery with psychological-horror tension (**CANON**).

**Format:** 2D, with optional layered/parallax depth and painterly presentation (**CANON: 2D sufficient; WORKING: layered visual style**). No need for full 3D.

**Setting:** A small town, approximately the 1970s–1980s, where the supernatural objectively exists (**CANON**). Late autumn, approximately 1981, is the preferred visual setting (**WORKING**, not a historical fact of the plot).

**Target experience:** Compact, coherent, investigation-led game. Original ambition 30–60 minutes; for the jam, a polished shorter release is preferable to an unfinished large game (**WORKING scope**).

**Emotional palette:** Melancholy, nostalgia, curiosity, dread, unease, moments of absurdity, and eventual reinterpretation of earlier events (**CANON creative direction**).

**Core dramatic promise:**

> **You can avoid most dangers by keeping the radio on, but then you will never learn the whole truth.**

The player should sometimes **choose to become vulnerable** because the truth is more valuable than safety. A frightening figure may be a witness rather than an enemy.

### What 89.4 is not

- Not a combat-focused survival horror.
- Not a game built around a health bar, conventional death, or repeated Game Over screens.
- Not merely a walking simulator where every clue is collected automatically.
- Not a simple visual-filter switch with no consequence or reward.
- Not a clinical portrayal of dissociative identity disorder unless the subject is later researched and deliberately chosen. No diagnosis has been approved.
- Not a retelling or plot copy of *Silver Pines*, *Kentucky Route Zero*, *Fran Bow*, *Silent Hill*, or *Resident Evil*. Those were discussed as tonal/design references, not story templates.

---

## 2. The world: two kinds of stability

### 2.1 Town-level stabilization — WORKING

A broadcast/signal seems to hold a particular version of the town together: its streets, records, inhabitants, and possibly shared memories. Whether the town physically changes, people's perception changes, or both remains **OPEN**.

### 2.2 Protagonist-level stabilization — WORKING

The journalist's portable radio seems to anchor the protagonist's perception and continuity of memory. Without it, the protagonist may perceive erased people, hidden passages, contradictory events, and unstable spaces. Exposure may also make recent memories unreliable.

### 2.3 The distinction matters

**The transmitter and the handheld receiver need not do the same thing.** A citywide broadcast can influence the dominant state of the town while a portable radio affects what the protagonist perceives and can resist locally. Do not automatically rewrite the entire city every time the player presses SHIFT.

**OPEN:** What emits the signal? Who controls it? Does it protect the town, conceal a crime, preserve a lie, or do several things at once? Why does it affect cognition? Can the town shift while the receiver remains on? Is 89.4 the frequency of the stabilizing broadcast or of something hidden beneath it?

---

## 3. Protagonist

### The Journalist — CANON role and opening circumstances

The protagonist is an underemployed freelance journalist working with a small, commercially opportunistic news bureau. They work from a rented room and face delayed payment for prior work. The bureau assigns them to investigate a reported disappearance of a local radio presenter and arranges return travel and one inexpensive motel night. These opening circumstances were approved on 2026-11-14. Journalism supports interviewing people, examining archives, gathering contradictory testimony, and making deductions.

The assignment comes from the bureau, not an invitation from the missing presenter. No prior relationship with the presenter has been established. Further professional history, the degree of the bureau's dishonesty, and the protagonist's eventual moral choices remain OPEN.

**Confirmed player experience:** The protagonist carries a portable radio in ordinary play, explores places, collects evidence, records observations, and chooses when to enter unsafe states.

**Not established:** Name, age, gender, personal history beyond the approved opening circumstances, connection to the town, deeper personal stakes, whether they have a second identity, whether they have unreliable memories, and their ultimate fate. These must remain unfilled until approved.

**Narrative constraint:** The player's knowledge and the character's memory are not identical. A character can forget a fact the player still remembers; this should generate an interesting detective problem rather than an unfair lockout.

---

## 4. Character and faction roster

### 4.1 The Unaccepted / Rejected (Непринятые) — CANON concept

People or human-like figures hidden/suppressed by the stable signal. They are frightening and may approach or pursue the protagonist, but are **not inherently evil**. Some may have been erased from the town's official reality and may hold indispensable testimony.

**CANON narrative function (revised 2026-11-15):** An initially ordinary human encounter becomes questionable through later evidence. On the first night the journalist returns to the room for the receiver, checks the broadcast and comes back to an empty corridor. The absence is not proof of suppression or supernatural activity. A morning inquiry opens a verifiable contradiction; discovering the ON/OFF relationship happens later. This supersedes both the initial monster scare and the on-screen disappearance tutorial.

**WORKING contact effects:** Obscure recent unrecorded observations; temporarily distort perception; change navigation. Do not permanently destroy mandatory evidence.

**OPEN:** Are they displaced residents, living witnesses, copies, manifestations of memory, or something else? Can they lie? Can they communicate while the radio is on?

### 4.2 The Motel Witness — CANON narrative role

The first Unaccepted figure encountered in the motel corridor. Its name, appearance, personality, biography, and exact dialogue are **OPEN**.

The motel guest register is intended to help connect this figure to the disappearance of a radio presenter; the exact evidence is WORKING. Initial conversation is allowed without a ledger prerequisite. Later facts and fuller testimony must emerge through investigation, with voluntary radio-OFF contact once its significance is understood. There is no requirement to leave the area or collect a document merely to be allowed to speak. The encounter must not resolve as a conventional attack or death. Former night employee is a WORKING identity, not a settled biography.

### 4.3 The Missing Radio Presenter — CANON initial assignment / OPEN explanation

A local radio host/presenter is reported missing; investigating that report is the protagonist's approved initial assignment. The motel witness is linked to the disappearance. The report does not establish a supernatural cause or a town-wide conspiracy. Name, disappearance date, culpability, broadcast transcript, actual fate, and final explanation are **OPEN**.

### 4.4 Ordinary townspeople — WORKING

Potential motel clerk, diner patrons, technicians, archivists, and local officials. Their everyday routines should make the town believable. No specific NPC biography, dialogue, or moral allegiance has been approved.

### 4.5 The Tuners / Настройщики — DEFERRED option

Ordinary human technicians or authorities who maintain the signal and potentially conceal the town's secret. Possible stealth, surveillance, and witness gameplay; not required for the first release.

### 4.6 The Echo / Doppelgänger — DEFERRED option

A version of the protagonist that repeats or anticipates their actions. Could support identity themes if later chosen. **Not approved** as an actual second personality, antagonist, or explanation for the mystery.

---

## 5. The radio — signature SHIFT mechanic

**CANON:** The radio is the main SHIFT instrument. The protagonist normally carries a portable, battery-powered receiver. Switching it on or off changes access to safety, clues, entities, and/or perception. Battery availability creates tension and choices, not a punishment that prevents completing the game.

### Radio ON — stable/safer

- Ordinary environment feels coherent.
- Many Unaccepted figures are suppressed or disappear.
- Familiar information and ordinary interactions are accessible.
- Some anomalous clues, witnesses, and passages remain concealed.
- The receiver may consume battery while active (**WORKING tuning rule**).

### Radio OFF — drift/risk/reward

- Hidden entities, routes, objects, sounds, or contradictions can become available.
- Perception and environment become less trustworthy.
- Some encounters can obscure fresh, unrecorded information.
- The player can obtain evidence impossible to collect while protected.
- Voluntary radio-off decisions are central to the emotional experience.

### Portable and stationary radios — WORKING

- **Portable receiver:** available through ordinary exploration; direct SHIFT interaction.
- **Stationary radios:** may create wider or stronger stable zones, support recording, or help recover observations.
- **Radio tower/transmitter:** potential landmark and mystery source.
- Rare scripted temporary loss of the handheld receiver is an optional set piece, not a routine removal of player agency.

**OPEN:** Exact battery capacity, drain rates, coverage radius, frequencies, whether tuning is more important than on/off, whether a recording costs energy, and what happens when the whole town shifts.

---

## 6. Memory, recordings, and nonlethal failure

### 6.1 No conventional death — CANON

There is no traditional health bar or lethal enemy encounter loop. A dangerous contact should change the **conditions of investigation**, not end the run. This is a central design principle.

**Approved contact resolution (2026-11-14):** After a dangerous supernatural contact, the protagonist regains control **in the same physical location**. Do not respawn, teleport, reload an earlier checkpoint, or roll back completed physical actions. Consequences affect perception and/or access to recent observations; mandatory evidence remains recoverable. The exact consequence is still **OPEN** and should be tested one effect at a time.

A brief settling period must give the player a readable opportunity to act and prevent immediate repeated contact. This is not automatically full Radio ON stabilization, a free recording, or a save. Its duration and presentation are **WORKING**. This rule does not establish literal immortality or explain the supernatural ontology.

**First-witness exception:** Voluntarily allowing the motel witness to approach rewards the player with testimony. Do not make memory loss or another setback a mandatory cost of that canonical conversation. Prototype dangerous-contact consequences in a separate encounter.

### 6.2 Unrecorded memories — CANON direction / WORKING implementation

Contact with certain Unaccepted may cause the protagonist to lose access to part of what they learned **since the last in-world radio recording**. The exact implementation is experimental; do not blindly delete journal entries or evidence objects.

Suggested observation states (**WORKING**):

- `Fresh` — observed, but not secured.
- `Anchored` — preserved by a diegetic recording.
- `Obscured` — currently inaccessible to the protagonist.
- `Recovered` — reconstructed from an independent source or recording.

An obscured observation must have a clear recovery route (re-examine the physical source, replay a record, interview a witness, deduce from other evidence). A failure that merely makes the player repeat several minutes is bad design.

### 6.3 Diegetic recording versus technical saving — CANON distinction

**Technical save/load** must reliably preserve actual progress and allow safe quit/resume, independent of batteries. **Diegetic radio recordings** are an in-world mechanic that may preserve observations, evidence, or later possibly identity. These are conceptually separate even if presented through the same fictional device.

The original idea that a lack of batteries might prevent 'saving the story' should be interpreted as a potential **in-world memory/recording limitation**, not as permission to corrupt or erase actual game progress.

**Current discussion — OPEN, not a replacement for the above:** The owner proposed automatic saving/anchoring while the radio is ON, without a separate player-facing technical-save action. Strict ON-only persistence versus quit/resume suspension remains undecided, as does whether automatic anchoring replaces deliberate recordings. The approved same-location contact resolution does not itself approve a new persistence model.

### 6.4 Mental stability — OPEN

A visible sanity/coherence meter has **not** been approved. Prefer audio, dialogue, camera, signage, and visual cues initially. Low stability should potentially reveal information as well as create danger; it is not simply HP under a different name.

### 6.5 Identity — OPEN

Splitting identity, alternate memories, and a second self were explored as ideas. No psychiatric diagnosis or literal second personality has been approved. The signal's effects on personal continuity are a hypothesis to explore, not a finalized twist.

---

## 7. Approved opening and the first canonical investigative episode

### Prologue: The Assignment — CANON foundation (2026-11-14)

The opening takes place in the journalist's rented room/workspace. A telephone conversation with the bureau's editor establishes delayed payment and a new assignment. The player reviews the case, prepares their belongings and deliberately leaves for the town. The motel is the bureau-arranged lodging, not an established last known location of the presenter.

The portable receiver already belongs to the protagonist. They pack it to listen to the destination station as part of the assignment. Mandatory radio use/tutorial before the first motel conversation is not required. If used in the home room, playback is ordinary, not supernatural. A short travel transition leads to arrival with the receiver packed and OFF (2026-11-15 revision, superseding authored arrival ON). No playable journey is required.

One playable room is the baseline scope; an arrival still is optional. Approximate duration, exact dialogue, case wording, optional personal props, audiovisual details and interaction tuning remain WORKING. Names, country/state, town identity and the significance of 89.4 remain OPEN. Source script and handoffs: `PROLOGUE_DRAFT.md`, `PROLOGUE_ART_PROMPT.md`, `PROLOGUE_PROGRAMMER_PROMPT.md`. Narrative approval does not initiate Unity implementation.

### Motel corridor: The First Witness

**Episode working name:** *The First Witness*  
**Status:** Revised sequence below **CANON** (owner selected 2026-11-15); dialogue, exact props, chronology, and implementation details **WORKING/OPEN**. Existing trial reports describe earlier versions, not validation of this revision. Current handoff: `MOTEL_FIRST_NIGHT_V02.md`; the on-screen disappearance brief `MOTEL_ARRIVAL_FIRST_CONTACT.md` is superseded.

### Required dramatic sequence

1. **Arrival.** Check in and reach the assigned room. The receiver is packed/OFF and can be left with the belongings. It was brought for the assignment, not as known protection.
2. **Ordinary corridor movement.** Hearing movement outside motivates going out without automatically collecting the receiver. Smoking remains an optional suggestion, not approved biography.
3. **Human meeting.** An apparently ordinary man says the missing presenter's program is on now. This is a claim, not proof that the presenter is currently live or alive.
4. **Motivated receiver use.** Return to the room, retrieve the radio and check the station. Ordinary programming does not settle the man's claim. Return to ask what he meant, now carrying the receiver.
5. **Absence.** The corridor is empty. The man has left while unobserved; do not stage an on-screen vanishing or mark a witnessed supernatural/radio event. The radio's causal role is not established.
6. **Morning inquiry.** Ask the motel staff about the man. The scene should open a verifiable contradiction; exact recognition, identity, records and testimony remain WORKING/OPEN. No full day/night simulation is required.
7. **Investigation and later contact.** Verify identifying facts and explore the radio connection later. No arbitrary ledger gate on speaking. Voluntary OFF becomes meaningful after the player has reasons to understand its consequences.
8. **Testimony and deduction.** Compare relevant testimony with independent evidence/official claims, identify a supported contradiction and gain a lead. Specific clue contents and chronology remain WORKING.

### Suggested evidence chain — WORKING

- **Motel guest ledger:** a name and a date linked to the missing presenter.
- **Official broadcast transcript or report:** the accepted timeline.
- **Unaccepted witness testimony:** an alternate account of that night.
- **Player deduction:** at least one element of the official chronology is false.

Specific names, dates, wording, and whether the motel was officially closed are **placeholder examples**, not canon.

### What makes the episode successful

A player should first treat the figure as a person and use the radio to check their claim. The empty corridor allows an ordinary explanation. Later independently verifiable evidence makes the meeting troubling and worth pursuing. The player must eventually discover, rather than be told without evidence, how ON/OFF changes access to that person. This replaces the on-screen disappearance tutorial.

### Implementation guardrails

- Do not force the player to be caught before they understand the risk.
- Do not require combat or a death animation.
- Do not allow accidental permanent loss of a mandatory clue.
- The figure can be scripted; sophisticated chase AI is unnecessary.
- Keep the player in control at the key moment of choosing to turn the radio off.

---

## 8. Investigation and player agency

**CANON:** The protagonist must **investigate**, not merely walk through automatic story triggers. The game should include discoverable evidence, contradictions, and at least one deduction requiring player input.

### Preferred investigation loop

Explore a familiar place → inspect ordinary evidence → deliberately enter drift → uncover suppressed testimony → record or compare observations → choose an interpretation → unlock a new lead.

### Deduction system — WORKING

The player may choose two or more clues and form a conclusion. Correct conclusions unlock leads; incorrect attempts receive informative feedback without consuming evidence or softlocking progress. Avoid overexplaining deductions through automatic narration.

### Fairness principles

- Important revelations must be foreshadowed.
- Every mandatory fact must be recoverable.
- Anomalies can be strange without being arbitrary.
- Dangerous encounters should have readable cues and meaningful payoffs.
- The player should feel responsible for taking risks, not punished by hidden rules.
- A remembered fact may be used by the human player even if the protagonist's access to it is obscured. Do not require pointless recollection of evidence solely to satisfy a memory flag.

---

## 9. Locations and spatial storytelling

### Motel corridor / reception — CANON as prototype location

The first playable environment. Corridor, doors, battery pickups, radio state switch, interaction signs, and a first witness episode are already part of the current prototype as reported by the developer.

**Narrative role:** Motivate receiver retrieval through a person's statement, then develop an initially ordinary absence into an investigation. Reception, own motel room and morning inquiry are approved directions; exact art, staging and morning contradiction remain WORKING.

### Radio station — WORKING

A likely destination and central mystery location connected to the missing presenter and town signal. Not yet approved as a fully built level.

### Diner, streets, forest, radio tower — OPTIONS

Useful for nostalgia, ordinary town life, atmospheric contrast, signal geography, and later revelations. Do not expand to these until the motel episode is satisfying.

### Spatial anomalies — WORKING

Without the radio, doors or corridors might lead somewhere different, labels may change, and previously hidden spaces may become accessible. These should be consistent enough to support deduction, not random teleportation.

---

## 10. Visual direction

**CANON preferences:** Painterly / hand-drawn atmosphere, 2D presentation, strong composition, melancholy and nostalgic visual identity. Prioritize mood and readability over elaborate animation.

**WORKING:** Late autumn around 1981: wet asphalt, bare trees, fog, early nightfall, amber windows, cold blue-green streets, faded signage, modest fluorescent interiors.

**Visual contrast:**

- **Stable:** recognizable architecture, routine life, warm practical lights, familiar geometry.
- **Drift:** same place but details become inconsistent, shadows shift, silhouettes emerge, signs contradict memory. Do **not** rely only on a simple color tint.

**Production rule:** Use a limited, consistent palette and layered 2D backgrounds/parallax. Graybox mechanics before spending time on polished art. Existing prototype art is not final aesthetic canon.

---

## 11. Audio direction

**CANON creative priority:** Audio is central to the identity of 89.4, especially radio signal, static, silence, and the relationship between two versions of the same place.

**WORKING motifs:** Vintage broadcasts, local ads, radio jingles, tape flutter, rain, fluorescent hum, footsteps, distant voices, soft melancholic music.

**Narrative audio principle:** The same motif can sound warm and recognizable under stable reception, then detuned, incomplete, reversed, or fragmented in drift. A recurring figure may have a recognizable sonic motif that changes meaning when revealed as a witness.

**Audio implementation direction:** Layered/interactive mixing in Unity, with signal-dependent transitions. Codex can build integration and tools; it does not substitute for music composition or visual asset creation. Verify licenses for any generated or third-party audio.

---

## 12. Localization and narrative content workflow

**WORKING release plan:** English as the primary writing language, Russian localization planned. Use Unity Localization String Tables or an equivalent keyed content system. Dialogue, clue descriptions, prompts, and essential document text should be externalized from gameplay scripts.

**Narrative rules:**

- Stable language-independent IDs for clues and dialogue.
- Localize text, not internal class names or evidence IDs.
- Avoid baking mandatory clues into uneditable textures.
- Test typography and Cyrillic coverage.
- Keep tone and ambiguity consistent across languages; an intentionally misleading witness must not become unambiguously truthful through translation.

---

## 13. Inspiration and boundaries

Creative references discussed: *Silver Pines* (mystery, exploration, atmosphere), *Kentucky Route Zero* (melancholy, surreal place and storytelling), *Fran Bow* (altered perception), *Silent Hill* (psychological unease and space), *Resident Evil* (focused environmental exploration and memorable tension).

These are **influences, not blueprints**. Do not reproduce distinctive characters, settings, dialogue, plot twists, or recognizable sequences. The game's own defining idea is **radio-mediated safety versus truth, coupled to recoverable memory and active investigation**.

---

## 14. Open narrative questions — DO NOT AUTOFILL

1. What is the town called, and what is its geographic/cultural context?
2. What exactly is **89.4**: station, frequency, number from a recording, or something else?
3. Who is the journalist, why are they here, and what do they personally stand to lose?
4. What happened to the missing presenter? Was it disappearance, erasure, concealment, or a different event?
5. Who or what maintains the broadcast? Is the broadcast itself culpable?
6. What are the Unaccepted? What rules govern their existence and testimony?
7. How do citywide stabilization and personal perception interact?
8. Does the protagonist's memory change objectively, or only their access to it?
9. Can recordings be trusted? Can someone manipulate them?
10. Is there an identity-related twist? If so, how is it foreshadowed without reducing the mystery to a diagnosis?
11. What is the final player deduction, and what ethical decision does it force?
12. What is the ending? **No ending is currently approved.**

---

## 15. Deferred or rejected paths

- Grandfather/grandchild memory-walk story: explored earlier, **not** the chosen direction.
- Personal-life anthology: explored earlier, **not** the chosen structure.
- Generic monster combat and health system: **rejected** for current direction.
- Full sanity meter: **deferred**.
- Literal dual personality or psychiatric diagnosis: **open**, not canon.
- Fully simulated city with complex timelines: **deferred** beyond initial prototype.
- Full voice acting, multiple endings, extensive NPC schedules: **deferred** until core loop is proven.

---

## 16. Guidance for Codex and narrative agents

### Role separation

**Narrative/game-design agent:** defines player experience, emotional beats, clue logic, dialogue, character motivations, and unresolved design questions. Produces proposals and design specifications. Does **not** silently alter code or canon.

**Codex implementation agent:** reads this Bible, implements only approved tasks in Unity, keeps internal content configurable/localizable, and reports discrepancies or missing decisions. Does **not** invent final lore, character backstories, hidden villains, or endings to satisfy implementation needs.

### Required response format for any new creative proposal

1. **Current canon affected** — cite relevant section of this Bible.
2. **Proposal** — concise playable idea.
3. **Player experience** — what player sees, does, fears, and learns.
4. **Clue logic** — what evidence supports the inference.
5. **Risks/contradictions** — what could undermine the mystery.
6. **Decision requested** — what needs explicit approval.

### Change control

For each approved narrative change, add an entry to the decision log below with date, previous state, new state, and affected scenes. Keep unapproved proposals in separate brainstorming notes, not in the canon sections.

---

## 17. Decision log

| Date | Decision | Status | Notes |
|---|---|---|---|
| 2026-11-13 | 89.4 preferred working title | WORKING | City name and final title remain open |
| 2026-11-13 | Small-town supernatural detective, 1970s–1980s | CANON | Journalist is preferred protagonist role |
| 2026-11-13 | Radio as SHIFT / safety-versus-truth mechanism | CANON | Core dramatic promise |
| 2026-11-13 | Motel figure disappears when radio ON; later recognized as witness; player voluntarily approaches OFF | CANON | First canonical reversal |
| 2026-11-13 | No traditional death, HP or combat fail loop | CANON | Failures should complicate investigation |
| 2026-11-13 | Contact may obscure recent unrecorded memories, with recovery | CANON direction | Exact algorithm WORKING |
| 2026-11-13 | Technical saves separate from diegetic recordings | CANON | No battery-related permanent loss of real progress |
| 2026-11-13 | Signal stabilizes town and protagonist cognition | WORKING | Ontology, coverage and precise rules OPEN |
| 2026-11-13 | Portable radio normally carried; stationary radios may create safe pockets | WORKING | First part of prototype established; expansion optional |
| 2026-11-13 | 2D sufficient; painterly, late-autumn atmosphere | CANON / WORKING | 2D CANON; exact year/season WORKING |
| 2026-11-13 | English and Russian localization architecture | WORKING | Translation not narrative canon |
| 2026-11-14 | Dangerous contact resolves in place, without respawn or rollback of physical progress | CANON | Previous resolution location unspecified; now same physical location. Perception/recent-observation consequences remain recoverable. Affected: future dangerous encounters; motel witness retains testimony-only resolution. Exact effects OPEN; settling presentation WORKING. Radio-ON autosave remains under discussion. |
| 2026-11-14 | Rented-room prologue, freelance journalist/bureau assignment, delayed payment and paid motel lodging | CANON foundation | Previous protagonist role and arrival motive WORKING/OPEN; now approved opening sequence. Affected: prologue and motel arrival. Own radio introduced as ordinary equipment; supernatural discovery stays in motel. Dialogue/production detail WORKING; names, geography and mystery explanation OPEN. |
| 2026-11-14 | Motel check-in/room before first corridor contact; human-first encounter, disappearance on checking broadcast | CANON revised sequence | Supersedes scare-first beats in sections 4 and 7. Receiver has a reporting purpose; OFF reveals ordinary corridor sounds. Introductory conversation is distinct from later evidence-led testimony. Smoking, night-worker biography and exact lines remain WORKING/OPEN. Separate trial implementation preserves historical corridor. |
| 2026-11-15 | Retrieve receiver after human meeting; empty corridor on return; morning inquiry | CANON revised direction | Supersedes 2026-11-14 visible ON disappearance and authored arrival ON. No mandatory pre-meeting listening/tutorial. Absence is initially inconclusive. Morning contradiction, later radio discovery and bag UI WORKING/OPEN. Affected: prologue arrival cue, motel trial, audio and art handoffs. |

---

## 18. Immediate next narrative milestone

**Make the revised motel encounter a real investigation rather than a sequence of automatic triggers.** First validate the human conversation, motivated retrieval/listening, and inconclusive empty corridor. Then design the morning's verifiable contradiction and later discovery of radio effects before substantive testimony/deduction. Do not treat the first night's absence as proof of the signal's rule. Avoid town expansion or sophisticated memory systems before this loop works.

**North star:** *The signal keeps you safe. Silence lets you know.*
