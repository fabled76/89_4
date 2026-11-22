# 89.4 — CREATIVE HISTORY & DESIGN RATIONALE

**Version:** 1.4  
**Prepared:** 2026-11-13  
**Updated:** 2026-11-15  
**Companion document:** `NARRATIVE_BIBLE.md`  
**Audience:** Narrative director / game designer agent in Codex, and the human project owner  
**Status:** Retrospective reconstruction of our creative discussions, **not a verbatim chat export**.

> **Read this first:** This document captures the evolution of ideas, the reasons behind decisions, discarded alternatives, and questions still open. It is based on the conversation context available at the time of writing. It does **not** reproduce every message or establish exact quotations, dates, or an exhaustive chronology. The latest approved CANON in `NARRATIVE_BIBLE.md` takes precedence over this retrospective. Where the two conflict, flag the discrepancy for the owner rather than silently resolving it.

## 1. Why this game exists

The project grew out of a desire to create a small, atmospheric mystery game for **Game Off 2026**, whose theme is **SHIFT**. The owner is technically experienced in programming and engineering, but is learning Unity and does not identify as a skilled illustrator or sound designer. That shaped the production philosophy: a tightly controlled 2D game with one distinctive mechanic, strong writing, and deliberate audio can be more compelling and finishable than a large world with many systems.

The owner's taste was a significant design input: mysterious locations, gradually revealed stories, exploration, puzzles, atmosphere, and music, especially the experience of *Silver Pines*. *Kentucky Route Zero*, *Twin Peaks*, and *True Detective* were discussed as tonal touchstones, not plots or characters to reproduce. The desired tone is melancholy and strange, with genuine supernatural phenomena, human ambiguity, and occasional absurdity—not a continuous chase-horror game.

**Design consequence:** The narrative must make a modest number of locations feel meaningful. The game should reward looking, listening, revisiting, and reconsidering prior assumptions.

## 2. The title evolved from DEAD AIR to 89.4

Early working materials used **DEAD AIR**. The owner expressed a stronger preference for **89.4**, a concise, suggestive radio-frequency title. The number communicates the radio motif without explaining the mystery. The exact significance of the frequency remains unapproved, as does the town's name.

**Why this matters:** Do not invent a canonical origin for 89.4 just to justify the title. A mysterious title is allowed to remain mysterious while the story is developed. Check naming and distribution considerations separately before release.

## 3. The central SHIFT idea became a moral and investigative tradeoff

The key design idea is a **portable battery-powered radio**. With the radio **ON**, the protagonist experiences a relatively stable and safe version of the town, but crucial information is hidden. With it **OFF**, suppressed evidence, anomalies, people, or pathways may become perceptible; the environment becomes less reliable and more dangerous.

The discussion moved beyond a simple 'light versus dark' or 'safe versus dangerous' switch. The radio may stabilize not only the environment but also the protagonist's continuity of perception and memory. The town's broadcast infrastructure and the portable receiver are related but should not be conflated: the former may have a wider function; the latter is the player's local interface with it. The precise metaphysics remain OPEN.

The enduring creative principle is:

> **The player can avoid most danger by keeping the radio on, but cannot learn the whole truth that way.**

**Why this was chosen:** The player should not be forced to turn the radio off by arbitrary locked doors every time. Curiosity and investigative need should create voluntary risk. This gives SHIFT dramatic meaning beyond a visual filter.

**Avoid:** Turning OFF into a universally optimal 'detective vision' button; making ON simply the wrong choice; or explaining all radio physics before the player has experienced their consequences.

## 4. The motel corridor established the game's narrative grammar

The first prototype location became a **motel corridor**, a small and repeatable space appropriate for learning Unity and demonstrating the mechanic. Initial Codex work produced a basic corridor, batteries, signage, and radio toggling. Later, the owner reported that Codex implemented the first narrative episode and that it was acceptable as a prototype. No claim is made here that its implementation has been independently tested.

The critical narrative sequence discussed was:

1. The protagonist enters a seemingly ordinary motel corridor with the radio on.
2. Switching the radio off reveals a disturbing silhouette, provisionally **the Unaccepted** (*Непринятый*).
3. Switching the radio back on removes the apparent threat.
4. Exploring the motel's guest records yields information that reframes the figure as a possible witness to the missing radio host.
5. The player **chooses** to return, turn the radio off, and let the figure approach.
6. Instead of a conventional death, the figure offers a fragment of testimony and a new investigative lead.

**Why this matters:** The same phenomenon is first interpreted as a monster and then as a source of truth. The player's action is not 'defeat the enemy' but 'risk contact to understand.' This is the first dramatic demonstration of the game's promise.

**Continuity warning:** Specific ledger dates, guest names, witness dialogue, and the radio-station lead used in prototypes or illustrative UI examples are not necessarily approved final story facts. Verify them before promoting to CANON.

## 5. Why conventional death and health were set aside

The discussion rejected conventional HP depletion, frequent death screens, and combat as the main cost of exploration. Such systems would make the player treat anomalies as obstacles to survive rather than ambiguous beings or evidence.

Instead, contact can cause **recoverable** consequences: loss or obscuring of recent unrecorded observations, temporary perceptual distortions, route changes, displacement, or contradictions between what was seen and what can now be recalled. Mandatory clues must never be irretrievably lost; there must be alternate evidence, a witness, or a way to reconstruct what happened.

**2026-11-14 superseding decision:** Displacement was an explored alternative, not the selected contact resolution. The owner approved regaining control in the same physical location, preserving completed physical actions while perception or access to recent observations may change. See section 17 below and Narrative Bible section 6.1.

A visible 'sanity bar' and a comprehensive identity-shift simulation were considered but not adopted for the current scope. Subtle audiovisual changes are preferred to diagnostic labels or equating mental illness with monsters.

**Why this matters:** The player must fear the cost of knowledge without fearing a ruined save file. Narrative uncertainty should not become technical unreliability.

## 6. Memory and recording developed into a possible evidence mechanic

A radio or recording device may serve as a **diegetic anchor**: a way to record testimony, preserve facts, or compare conflicting versions of reality. This grew naturally from the idea that an encounter might interfere with memory.

The team distinguished **fictional memory preservation** from **actual save-game reliability**. The game must technically save progress even when the player has no batteries, the radio is off, or the character is confused. An in-world recording may affect the story; it must not be the only protection against losing real progress.

**Open design issue:** Exactly what is recordable, what can be forgotten, and whether an audio recording can reveal contradictions have not been fully approved. Prototype one narrow use case before designing a general memory system.

## 7. The protagonist and conspiracy are intentionally underdefined

A **journalist or investigator** arriving to look into a **missing radio host** became the working narrative setup. The protagonist's personal history, why this case matters to them, their reliability, and their relationship to the town are not settled. The radio host's identity and fate are not settled. The nature and motives of any organization maintaining the broadcast are also not settled.

Potential elements discussed include human **Tuners** who maintain the signal, an **Echo/double**, and zones of spatial looping or signal failure. These are options, not a mandate to include them. The Unaccepted is a functionally important first encounter; its ultimate ontology is still open.

**Why this matters:** A mystery must be designed backward from a coherent hidden truth, but that truth should be chosen deliberately by the human owner—not generated ad hoc by Codex while writing placeholder dialogue.

## 8. Detective play needs active inference, not only collectible clues

After the motel episode was implemented, the next design concern was that collecting a ledger entry and receiving a testimony does not yet amount to **investigating**. The proposed next layer was a small deduction mechanic: the player chooses two pieces of evidence and derives a conclusion, discovers a contradiction, or rules out a hypothesis.

An illustrative example used a guest ledger, a police report, and the Unaccepted's testimony to expose conflicting dates. **These exact dates and facts were a UI/design demonstration, not approved lore.**

**Why this was proposed:** A game about hidden truths should let the player perform some interpretive work. A journal that automatically connects everything can turn the mystery into a checklist. However, deduction must remain manageable and readable; do not expand it into a giant combinatorial puzzle system for a jam.

## 9. The 2D format was affirmed

The initial corridor prototype appeared like a side-view platformer. The question arose whether to add 2.5D depth movement. The owner subsequently said **2D is sufficient**. This is a meaningful scope decision: build visual depth with layers, parallax, lighting, framing, and sound rather than requiring a different locomotion system.

**Production implication:** Keep Unity implementation straightforward. Do not introduce full 3D or complex depth navigation without a new explicit decision.

## 10. Time, place, visual art, and music

A small town with 1970s–1980s texture is part of the creative direction. **Late autumn around 1981** was recommended for rain, mist, decaying signage, amber interiors, cold exteriors, and nostalgic radio sound. This is still a WORKING visual direction rather than locked plot chronology.

The owner raised a practical issue: being strong at programming but weaker at drawing and composing. The response was to keep the scope tight, create **one art-direction reference image and one polished corridor** before mass-producing assets, and use Codex for technical assembly—parallax, Unity 2D lighting, shaders, animation hooks, audio transitions—rather than expecting code generation to be a substitute for artistic direction.

Sound is not decorative in this game. Stable music, station IDs, broadcast voices, hiss, electrical hum, and distorted reprises can tell the player what state the world is in and make the SHIFT mechanic emotionally legible. Asset licensing must be verified before distribution.

**Why this matters:** A small scene with coherent art and sound is more useful than a large scene made of inconsistent generated assets.

## 11. Localization entered the plan after the first playable episode

After the owner reported that Codex had made the motel episode, localization became a practical question. The recommendation was to prepare **English and Russian** support early, with English as the main development language, but not spend time translating the full unfinished story yet.

The suggested Unity approach was the official **Localization** package, String Tables, stable text keys, Cyrillic-capable TextMeshPro fonts, and a minimal language setting. Internal evidence IDs and game-state flags must remain language-neutral. Important clue text should not be baked into nonlocalizable images.

**Why this matters:** Detective stories rely on exact wording. Localization architecture is cheap to establish early and expensive to retrofit after hundreds of clues and notes are embedded in scripts and sprites.

## 12. Production process: creative authority separated from implementation

The owner uses the **Codex desktop app** and also has VS Code. Codex has been generating the Unity prototype. The intended workflow is:

- **Human owner:** approves creative decisions, scope, priorities, and final canon.
- **Narrative agent:** develops and critiques story, characters, clues, dialogue, pacing, thematic coherence, and gameplay experience. It does **not** silently implement code or finalize open lore.
- **Implementation Codex agent:** reads approved specifications and implements Unity features, reporting assumptions and ambiguities.

A `NARRATIVE_BIBLE.md` was created to preserve the approved direction. The owner then requested this **CREATIVE_HISTORY.md** so the narrative agent could understand **why** decisions were made and which alternatives were discussed. This history is explanatory context, not a replacement for the Bible and not a complete ChatGPT transcript.

**Recommended precedence:** (1) latest explicit owner decision, (2) current Narrative Bible CANON, (3) approved task specification, (4) this Creative History as rationale, (5) earlier brainstorming. If a contradiction matters, ask the owner.

## 13. Alternatives and temptations to resist

| Idea | Outcome | Reason or caution |
|---|---|---|
| Conventional combat, HP and Game Over | Deferred / against current core | Undermines ambiguous encounters and investigative risk |
| A visible sanity meter | Not adopted | Too gamey for the intended subtle psychological experience |
| Permanent destruction of mandatory clues | Rejected | Can soft-lock the mystery and punish experimentation |
| Full identity/memory simulation immediately | Deferred | High complexity before the core loop is proven |
| Broad city map and many locations early | Deferred | Finish one compelling episode first |
| Full 3D or mandatory 2.5D navigation | Not chosen | Owner confirmed 2D is sufficient |
| Automatically solving every clue connection | Discouraged | Removes player agency from investigation |
| Radio OFF as an all-purpose safe scanner | Discouraged | Removes the core safety-versus-truth dilemma |
| All supernatural figures are monsters | Against direction | First Unaccepted encounter intentionally challenges that reading |
| Full translation of unfinished script now | Deferred | Establish localization infrastructure first |
| Codex invents plot details while coding | Rejected as workflow | Canon must be reviewed and approved by the owner |

## 14. What is approved versus still unresolved

### Strongly established / CANON-level creative constraints

- The game is a compact, atmospheric **2D** supernatural detective mystery.
- The radio creates a meaningful **stability/safety versus hidden truth** tradeoff.
- Players must sometimes **voluntarily** turn the radio off to investigate.
- The motel's Unaccepted encounter should transform apparent danger into a possible source of testimony.
- No conventional HP/death/Game Over loop; failures are narratively meaningful and recoverable.
- Essential clues must remain recoverable.
- The game values ambiguity, gradual revelation, atmosphere, audio, and player deduction.

### Working direction, not final canon

- The title **89.4** and its frequency motif.
- A journalist investigating a missing radio host.
- Late autumn, approximately 1981.
- Recordings as in-world memory/evidence anchors.
- Human Tuners, the wider signal infrastructure, and other encounter archetypes.
- English/Russian localization as the initial language set.

### Open questions requiring the owner's approval

1. What exactly happened to the missing radio host?
2. Why did the protagonist come to this town, and what personal stake do they have?
3. What is the signal stabilizing: physical reality, perception, memory, or some combination?
4. Who benefits from keeping the broadcast on, and who suffers from it?
5. What does the Unaccepted actually represent, and what are the limits of their testimony?
6. What is the central conspiracy or human wrongdoing, if any?
7. What is the final revelation and what meaningful choice ends the game?
8. What evidence can the player record, lose, or reconstruct?
9. How does the game prevent accidental confusion between atmospheric ambiguity and unclear puzzle design?
10. What is the smallest complete release scope achievable by the jam deadline?

## 15. Guidance for the narrative agent: how to use this history

**First task:** Read `NARRATIVE_BIBLE.md`, then this file. Summarize the narrative pillars and identify any apparent inconsistencies between them and the current Unity prototype. Do not edit code or silently revise canon.

**When proposing new story material:**
1. State the dramatic purpose and the player's experience.
2. State which existing canon constraints it respects.
3. Offer at most 2–3 distinct options when a core mystery question is open.
4. Explain each option's implications for the radio mechanic and investigation.
5. Mark proposed facts **PROPOSED**, not **CANON**.
6. Wait for explicit owner approval before changing the Bible.

**When preparing implementation handoffs:** Provide scene beats, required interactions, evidence IDs and player-facing text, localization keys, edge cases, and acceptance criteria. Leave C# implementation choices to the programming agent.

**When reviewing the motel episode:** Ask whether the player understands the radio tradeoff without exposition, whether the first appearance is genuinely unsettling, whether the ledger reframes the figure rather than simply instructing the player, whether approaching it is a voluntary risk, and whether the testimony raises a stronger question than it answers.

## 16. Suggested next creative milestone

Develop a **one-page hidden-truth outline** for the central mystery before adding many locations. It should define: what truly happened, who knows, who lies or misremembers, what the radio hides, why the protagonist matters, and what the player will eventually have to decide. Then derive a **small evidence graph** (approximately 5–8 clues) and test whether the motel scene foreshadows that truth without revealing it prematurely.

This milestone is a **proposal**, not an approved plot. The owner should select the direction.

---

## 17. Approved follow-up: contact without spatial reset — 2026-11-14

The owner preferred remaining at the encounter location over waking up at an earlier safe position, and explicitly approved documenting that direction.

**Previous state:** Recoverable contact outcomes were established, but displacement and other resolution locations remained alternatives.

**New CANON:** Dangerous supernatural contact resolves at the protagonist's current physical location. No respawn, checkpoint reload, or rollback of completed physical progress. Consequences may affect perception or access to recent observations; mandatory clues remain recoverable, and knowledge retained by the human player must remain usable. The motel witness's voluntary approach continues to reward testimony without a mandatory setback.

**Rationale:** Staying in place lets the player compare the same environment before and after contact and makes the consequence part of the investigation rather than a disguised death/retry loop.

**WORKING:** A short settling period prevents immediate repeat contact and permits a meaningful next action. It is not automatically full Radio ON protection or free saving/anchoring. Exact timing, audiovisual presentation, and the first concrete consequence remain to be designed.

**Affected scenes:** Future dangerous encounters; preserve the established motel witness exception. No implementation was authorized by this documentation decision.

**Separate OPEN proposal:** The owner also suggested autosaving/anchoring while the radio is ON, without a separate player-facing technical save. Strict ON-only persistence versus quit/resume suspension was discussed but not selected. Do not infer approval of persistence rules, automatic recording, immortality, or a world-restoration system from the approved contact location.

---

## 18. Approved follow-up: the rented-room prologue — 2026-11-14

**Previous state:** Journalist was the preferred role; personal circumstances, assignment source and arrival motive were unresolved. A presenter invitation, an already assigned investigation and several town concepts were explored as alternatives.

**Owner approval:** After reviewing the prologue draft and Russian summary, the owner approved its foundation: a rented room, a call concerning an overdue fee, a bureau assignment and the motel as paid accommodation. See Narrative Bible sections 3, 4.3 and 7.

**New CANON foundation:** An underemployed freelance journalist works with a small commercially opportunistic news bureau. The bureau assigns the reported disappearance of a local presenter, covers return travel and one inexpensive motel night. The opening proceeds through room exploration, the editor call, case review, packing and deliberate departure, then a brief travel/arrival transition. The reporter already owns the radio and brings it to hear the destination station; its protective nature is discovered in the motel, not explained in the prologue.

**Rationale:** The protagonist has a practical reason to accept the assignment and visit the motel. Delayed payment gives the opening specific economic pressure without requiring an invented tragedy or clinical backstory. Ordinary radio use precedes supernatural reinterpretation. One playable room keeps production contained.

**Still WORKING:** Exact English dialogue and document wording, the optional clipped article, audiovisual cues, target duration, detailed interaction flow and arrival illustration. The draft's reader assertion is provisional case text, not approved hidden truth. Names, geography, town industry, presenter fate, signal rules and deeper personal history remain OPEN.

**Affected scenes and handoffs:** `PROLOGUE_DRAFT.md`, `PROLOGUE_ART_PROMPT.md`, `PROLOGUE_PROGRAMMER_PROMPT.md`, and the motel arrival/check-in bridge. The bridge still needs design; the approval does not grant unexplained access to guest records. It does not authorize this narrative agent to implement code or alter scenes. Radio-ON saving remains a separate OPEN proposal.

---

## 19. Approved revision: ordinary contact before the uncanny reveal — 2026-11-14

The owner found the previous radio tutorial insufficiently motivated and proposed reaching the motel room first, switching OFF, hearing movement, and meeting the Unaccepted in the corridor without immediately recognizing a supernatural event. After discussion, the owner requested distributing production tasks for that sequence.

**Previous state:** First appearance was an overtly threatening figure; ON was the defensive reaction. No actual check-in or guest room existed in the playable route.

**New CANON sequence:** Check-in and the protagonist's own motel room precede the encounter. The journalist listens to the destination station for the assignment, switches OFF and hears corridor sounds. They carry the receiver into an apparently ordinary human meeting. A statement about the missing presenter's current program motivates checking the broadcast; ON suppresses the figure. The player later returns knowingly for substantive testimony after finding identifying evidence.

**Why:** Radio use follows the journalist's work and ordinary behavior. Fear can emerge retrospectively from an impossible disappearance, rather than being announced by a monster presentation. This explicitly supersedes the earlier scare-first requirement; historical descriptions above remain a record of the prior direction.

**WORKING:** Exact dialogue, nightly-employee identity, check-in wording, room staging and audio. Smoking was suggested as one possible reason to go out, not approved as a required habit. A photo/shift-signature identification chain remains a proposal; names, dates and ledger-access permission are not settled. The initial exchange must not deliver or pre-complete the later testimony.

**Production:** `MOTEL_ARRIVAL_FIRST_CONTACT.md` scopes a separate graybox through the first disappearance, with an explicit end boundary before the unresolved ledger bridge. Existing prologue and corridor trials are preserved. Artist, programmer and sound tasks have separate ownership; the narrative agent does not implement Unity changes. The existing music-free motel scare study remains historical production material, not the required mix for this revised introduction.

---

## 20. Approved direction: fetch the receiver, discover an absence — 2026-11-15

The owner questioned why the journalist would carry a receiver into an ordinary corridor meeting. They preferred going back to the room for it after hearing the man's claim, finding ordinary programming, returning with the receiver and finding the man gone. After discussion the owner explicitly chose to work from this direction.

**Previous state:** A carried receiver switched ON in front of the figure caused an immediately observable disappearance. Arrival was authored ON and the room required initial listening.

**New CANON direction:** No mandatory radio use before this meeting. The receiver is packed/OFF at arrival and left with belongings for the first excursion. Ordinary corridor sounds lead to a human conversation. The man's statement about the presenter's current program motivates retrieving/listening to the receiver in the room. The journalist returns with it to clarify the claim; the corridor is empty. No visible vanishing and no claim that absence proves ON suppression. A morning inquiry with motel staff opens the next investigative question.

**Rationale:** Item use follows a concrete professional need. Ordinary explanations remain plausible overnight; the uncanny develops through later verification. The player must still discover the signal relationship later, not receive an unsupported automatic deduction.

**WORKING/OPEN:** The preferred morning scene offers a verifiable contradiction, but its exact content, staff recognition, photograph, biography, dates and access to records are not approved facts. Later radio-rule discovery remains to design. A small physical travel-bag inventory plus a separate observation notebook is a promising proposal; UI, capacity, shortcuts, recording hardware and a full inventory system are not approved requirements. Smoking remains optional.

**Production:** `MOTEL_FIRST_NIGHT_V02.md` supersedes the four 2026-11-14 arrival briefs. Preserve the existing visible-disappearance trial/report as historical work. Update only a separate revised trial, reuse assets and keep the first delivered scope at the empty-corridor endpoint. The morning is a narrative handoff still to be completed. Approved prologue foundation survives; its arrival ON/tuning cue and mandatory motel listening are superseded. This decision does not approve saving or literal immortality.

---

### Provenance note

This is a structured retrospective of the conversation's available design context, produced to help a separate agent inherit creative intent. It is **not** a transcript, does not quote every original message, and should not be treated as evidence that a speculative plot detail was approved. For exact wording or exhaustive message history, use an actual ChatGPT data export.
