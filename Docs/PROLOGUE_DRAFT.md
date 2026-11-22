# 89.4 — Prologue: The Assignment

Date: 2026-11-14. Version: 0.2.
Status: **APPROVED FOUNDATION / WORKING script and production details.**

> **2026-11-15 arrival revision:** The receiver is packed/OFF on motel arrival. The old arrival tuning/ON instruction in this historical script is superseded by `MOTEL_FIRST_NIGHT_V02.md`. No mandatory radio tutorial/use before the first motel meeting. The rented-room/editor/assignment foundation is unchanged; optional home playback may remain ordinary. Do not redesign prologue audio independently of the programmer's scoped revised route.

The owner approved the prologue foundation on 2026-11-14: rented room, freelance journalist/bureau relationship, delayed payment, editor assignment and paid motel lodging. The sequence from call/case review through packing and departure is the approved opening direction. Exact dialogue, document wording, optional props and production tuning remain WORKING; do not treat them as hidden-truth canon. Unity implementation has not been initiated. Read `89_4_NARRATIVE_BIBLE.md` and `89_4_CREATIVE_HISTORY.md` first. Related handoffs: `PROLOGUE_ART_PROMPT.md` and `PROLOGUE_PROGRAMMER_PROMPT.md`.

## 1. Purpose and canon boundaries

Introduce an economically insecure journalist, the assignment, the portable radio as an ordinary possession, and the motel as a motivated first destination. End with a concrete intention: check in, then establish what is known about the missing presenter.

Respects Bible sections 1, 3, 5, 7, 8 and 10–12. The supernatural reveal and voluntary witness reversal remain in the motel. No dangerous contact occurs here; the approved in-place aftermath is neither demonstrated nor explained.

Approved foundation and its boundaries:

- The protagonist is an underemployed freelance reporter working with a small, commercially opportunistic news bureau. Further biography remains OPEN.
- The bureau assigns a disappearance story. There is no invitation from the presenter and no established prior relationship.
- The prologue takes place in the protagonist's rented room, which doubles as a workspace. It is not the bureau's office.
- Money pressure appears through the assignment terms and overdue payment, not a diagnosis, drinking problem, family tragedy, or a fixed failure backstory.
- The bureau has arranged one inexpensive motel night. The motel is not established as the presenter's last known location. Avoid a convenient double connection.
- The radio already belongs to the protagonist. It is not a gift from a mysterious stranger and is not established as a recorder.
- Town identity, country/state, industry, exact year, personal names, frequency meaning, presenter fate and signal origin remain OPEN.

## 2. What is needed to write and produce it

### Approval and remaining decisions

The rented-room opening, bureau relationship, current financial pressure and paid motel stay are approved. One playable room is the baseline; the arrival still is optional. Exact wording, optional personal material and implementation tuning remain WORKING.

Names and geography can remain content variables during grayboxing. They must be selected before final signage, case documents, voiced proper names, or publication. Exact dates and a literal broadcast frequency are not prerequisites for this scene.

### Minimum content and assets

- One side-on room, fixed camera; one reusable protagonist visual.
- Desk, telephone, case envelope, radio, travel bag and exit. A clipped article with its byline removed is optional characterization.
- One readable case sheet with the short text in section 4; secondary documents are optional.
- One off-screen editor, presented through dialogue text. Voice acting is optional.
- Room ambience, telephone ring, receiver handling and radio playback/switch sounds. All can initially use clearly marked placeholders.
- Existing inspect/dialogue controls where suitable; a small prologue state flow; an explicit transition into a selected motel scene.
- Localizable text and variable substitutions. No readable clue text baked into art.

Relative cost: small additional location, moderate writing/UI integration, minimal animation. Optional arrival art is the first cut if scope grows. No driving, street exploration, lip sync, new enemy, branching quest, recording system, or persistence redesign is required.

## 3. Player experience and reasoning

Target: roughly 3–4 minutes for a first-time reader, not an enforced duration.

The player wants a paying assignment and a reason to take it seriously. They learn that a local presenter has been reported missing and that the absence of a replacement announcement has generated reader interest. That is a lead to verify, not proof of an impossible broadcast or a conspiracy.

The player may explore before or after the phone call, inspect optional personal material, and toggle the radio at any time. Reading and listening order is flexible. Acceptance is the authored premise, not a fake accept/refuse choice.

The scene contains no scored deduction. It establishes the difference between a reported fact and an attractive interpretation. The motel must still provide the first complete investigative reversal.

Before entering the motel the player should know: who they are professionally, why they are travelling, what remains unverified, why the radio is with them, and why they are staying at the motel.

## 4. Full scene script — English source draft

Dialogue below is WORKING text for the approved scene. It may be used as editable prototype content without promoting every line's implication into lore. Production keys are identifiers, not player-facing text. Character labels remain JOURNALIST and EDITOR.

### Beat 1 — The room

One cramped rented room in early evening. The desk is cleared only where someone needs to write. A travel bag rests near the door. Rain is audible outside. Nothing in the room behaves supernaturally.

The journalist stands near the desk. Avoid a bespoke getting-out-of-chair animation. A quiet instrumental broadcast plays from the portable radio on the desk. This is an ordinary station, not established as the destination town's signal.

The telephone rings. It repeats at unhurried intervals until answered. No timed failure.

`prologue.objective.answer_phone`: **Answer the telephone.**

Nearby interaction labels identify the telephone and radio. A small control hint allows radio toggling before pickup; switching it off makes the ringing more distinct. Subtitles remain fully readable even with the radio on. Neither toggling nor physically picking up the radio is a progression gate.

### Beat 2 — An offer

On answering, the radio mix is lowered if it is on; it is not silently switched off. Restore its prior level when the conversation ends.

`prologue.call.01` — EDITOR: "Your envelope arrived?"

`prologue.call.02` — JOURNALIST: "The assignment did. The payment didn't."

`prologue.call.03` — EDITOR: "Accounts have it."

`prologue.call.04` — JOURNALIST: "They had it last week."

`prologue.call.05` — EDITOR: "I've put an advance on this one."

`prologue.call.06` — JOURNALIST: "What's the story?"

`prologue.call.07` — EDITOR: "Local radio presenter. Reported missing. A reader sent us the cutting."

`prologue.call.08` — JOURNALIST: "Why us?"

`prologue.call.09` — EDITOR: "They wrote to three papers. We answered."

`prologue.call.10` — JOURNALIST: "What have you checked?"

`prologue.call.11` — EDITOR: "Enough to send someone. The rest is your job."

`prologue.call.12` — JOURNALIST: "Travel?"

`prologue.call.13` — EDITOR: "Return fare. One night at the motel. The booking's in the envelope."

`prologue.call.14` — JOURNALIST: "And if it takes longer?"

`prologue.call.15` — EDITOR: "Call me when you have something."

`prologue.call.16` — JOURNALIST: "I'll call when I know something."

`prologue.call.17` — EDITOR: "Fine. Keep the receipts."

The call ends without an ominous interruption. The editor is economical and evasive about money, not established as corrupt or connected to the town. The journalist's final line suggests professional standards without defining an entire moral biography.

`prologue.objective.review_case`: **Review the assignment.** If already reviewed, show the prepare-to-leave objective instead.

### Beat 3 — The envelope

Interact to read a short bureau summary. The original clipping and reader's letter may remain represented by this summary in the first graybox; three separate document interfaces are unnecessary.

`prologue.case.title`: **Assignment: [TOWN_NAME]**

`prologue.case.body`:

> A presenter at [STATION_NAME] has been reported missing.
>
> A reader asks why the station has made no announcement about a replacement. This has not been independently verified.
>
> Establish the presenter's last confirmed movements. Speak to the station and seek corroboration outside it.
>
> Expenses authorized: return fare and one night at [MOTEL_NAME]. Booking enclosed.

Use neutral fallback labels if proper names remain unset: "the town", "the local station", and "the motel". Never display raw tokens in a playable build.

`prologue.case.observation` — JOURNALIST: "No announcement isn't proof of anything. Start with the people who worked with them."

This is a modest professional observation, not a solved mystery. The reader's claim is a claim; the presenter is reported missing rather than proven erased. No supernatural contradiction or exact timeline is established.

On completing inspection, retain the case summary for review. A separate full evidence-board system is unnecessary.

### Beat 4 — Personal space, optional

An old published article is clipped above the desk. Its bottom edge, where the byline would be, has been cut away. No readable sensational headline is necessary.

`prologue.article.title`: **Published cutting**

`prologue.article.observation` — JOURNALIST: "They kept the headline. Cut my name."

This offers a specific sign of professional frustration. It does not establish why the article was edited or whether the reporter was right. It can be removed without changing progression.

The travel bag may be inspected before required reading is complete.

`prologue.bag.early` — JOURNALIST: "I'd better read what they're paying for."

After both the case summary and completed call:

`prologue.objective.prepare`: **Take your things.**

### Beat 5 — The radio

Inspect the same portable receiver already visible on the desk.

`prologue.radio.observation` — JOURNALIST: "Take this. See what their station sounds like when I get there."

The line becomes available after the case has been reviewed; before that the inspection simply identifies a working portable receiver. The journalist does not claim to hear a distant local station from home.

Radio ON/OFF changes only ordinary playback in this room. No lights flicker, names change, observations disappear, or save messages appear. Do not teach unsettled saving rules through a visual indicator.

On using the travel bag after the prerequisites, the radio and folder are packed with the other belongings, whether or not separately inspected. A cut or simple sprite swap suffices; no inventory-combination puzzle. The departing radio is off, with usable charge. The motel's start state is authored separately below.

`prologue.objective.leave`: **Leave for [TOWN_NAME].** Fallback: **Leave for the assignment.**

### Beat 6 — Departure and arrival

Interact with the exit to leave. No automatic departure when the bag is used; permit last inspections.

A brief fade, a bus engine and rain against glass convey the journey. The journey crosses time and space normally; it is unrelated to contact resolution. No playable bus, driver or moving street is needed.

Optional single arrival still: an unremarkable motel entrance at dusk. Omit the still if no appropriate art exists. A plain **Later** caption can carry the cut. Do not invent the town's industry through background landmarks before it is selected.

`prologue.arrival.line` — JOURNALIST: "Check in. Find out when the station opens."

The motel scene begins with the carried radio ON and functioning. A short ordinary tuning sound during the arrival cut motivates the transition from packed OFF to ON; do not imply it turned itself on. This is an authored arrival state, not battery recharge, loading a save, or proof that the protagonist knows the radio protects them. The sound must have a caption if needed for clarity.

**End of prologue.**

### Motel bridge — next scene requirement, not an extra prologue level

First objective: **Check in.** A brief reception exchange must establish the protagonist's guest status and legitimate access to the corridor. Then use the existing canonical witness sequence. Do not automatically authorize reading private guest records; the motel scene still needs an explicit access justification.

The arrival still and line do not themselves implement check-in. If the prototype has no reception interaction, it remains a declared bridge gap, not permission to invent an unseen conversation or pretend the corridor alone completes this script.

## 5. Risks and production cuts

- A passive phone monologue: keep the scene short and allow physical inspection before/after. The call is not the investigation's climax.
- The editor becoming a stock villain: preserve mundane budget concerns and avoid threats, insults, or secret knowledge.
- Making the protagonist morally perfect: this draft only shows a preference for verification; later decisions must test it.
- Excessive mandatory errands: only call, case, bag and exit gate progression. Optional radio operation and personal material never block departure.
- Premature lore: no supernatural phone voice, impossible date, secret warning, save tutorial, or named faction.
- Scope: cut the personal clipping and arrival still first. Do not commission multiple town exteriors or character animation sets for this scene.
- Saving remains OPEN in Bible section 6.3. The prologue must not select a persistence design by accident.

## 6. Acceptance and review

- A first-time player can explain the assignment and why the journalist accepts it without reading a lore summary.
- The player knows the missing-person report and reader's assertion still need verification.
- The motel is a paid lodging choice; no approved presenter–motel connection is implied.
- Radio operation is familiar but its protective power is not revealed here.
- Call/inspection ordering, cancelled reading and repeated interactions cannot strand the player.
- Ordinary radio OFF does not trigger a supernatural state in this location.
- Missing voice/music/art does not block a text-first graybox.
- Proper names remain editable and unset names have readable fallbacks.
- No required clue is audio-only. No arbitrary timer forces departure or failure.
- The motel still begins stable and retains its first-witness reversal.

The owner approved the foundation on 2026-11-14; it is recorded in the Bible and Creative History. The handoffs are ready for owner-directed production. No further approval of the same foundation is needed. Exact wording, optional details and the motel check-in/ledger-access bridge remain subject to refinement; implementation and final asset production have not been initiated by this documentation update.
