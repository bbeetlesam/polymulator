# POLYMULATOR — Base Story Bible

**Canon version:** v0.10  
**Status:** Accepted base story + two-ending canon + bilingual text rule; no record channel or telekinesis in the campaign  
**Last updated:** 2026-12-03

## 0. Authority

This file is the single source of truth for POLYMULATOR's base story.

If any game asset, UI line, scene label, or old design note conflicts with this file, this file wins. Those other places are downstream expressions of this canon and must be updated to match it.

Changing the story means updating this file first, then the campaign text, then the UI labels.

This document covers story canon only. It does not redefine gameplay systems, level geometry, camera behaviour, or palette values.

The story beats, character rules, and ending described here are canon. The number of chapters, the number of levels, their names, and their order are not canon: any current chapter or scene structure is prototype scaffolding and may be expanded, renamed, or rearranged. Narrative progression is defined by phases, not by fixed scene counts.

Chapters are ordinal grouping only. A chapter owns no mechanic, objective, label, or narrative beat. Only the four phases in §6 and the endings in §10 are canon. In-game chapter display is implementation detail recorded in `docs/OLD_STORY.md`.

No specific landscape, city, street, building, or region is named in canon. A chamber may resemble or reconstruct a real-world district problem, but that resemblance is representational; it does not establish a named setting.

The implemented prototype story is recorded in `docs/OLD_STORY.md`. It is a historical record of non-canon draft text, kept only as a reference during the rewrite. Nothing in it overrides this file.

The program has no collectible, archive, or memory channel. Rect recovers, stores, and carries nothing from earlier runs; a collectible or counter would imply a past life the canon denies. A temporary session log is only a read-only display of current-session telemetry and actions. It is not narrative content, a message from Rect, or persistent information. Anomalies are incidental simulation faults, not narrative content, and they are never tied to a chamber's objective.

The shutdown countdown belongs to the final narrative phase, not to a fixed scene number. It must appear in whichever chamber carries the ending beat. Every other chamber is relaxed and untimed; canon gives them no countdown or failure timer.

---

## 1. Premise

POLYMULATOR is a real-world certification sandbox.

Before an AI is trusted to work in physical construction, spatial engineering, or disaster recovery, it must prove that it can reason about mass, support, elevation, alignment, and placement inside a controlled simulation. The player controls the trainee AI through these certification probes.

Every chamber is a scaled, abstract reconstruction of a real district problem. The environment may evoke a real place, but canon names no particular landscape. Its objective form is authored per chamber and need not involve a core or an anchor. Each mechanic in the sandbox is a certification instrument: story text states what the object does and what the probe measures.

Passing the campaign certifies the trainee for real-world deployment. The story ends at that certification, not at a simple “simulation completed” message.

---

## 2. Canon identities

Canon has exactly two characters: RECT / AI-1959 and SIM. No other person, resident, operator, or speaker exists in player-facing story. `TELEMETRY` and `SYSTEM` are labels for machine state, never characters.

### RECT / AI-1959

- RECT is the trainee AI and the player character.
- The canonical designation is **AI-1959**.
- Author note: `1959` is a deliberate reference to “the day the music died.” It does not need an in-fiction explanation.
- Randomised IDs are not part of canon. If added later, they are cosmetic display variants only and must never change story text.
- Rect has no speech, text output, radio, gesture language, or any other communication channel. The player acts as Rect; Rect does not express itself to the simulation.

### SIM

- SIM is the instructor channel of the program.
- SIM speaks one way only: instructions, corrections, evaluations, and status.
- SIM never receives or acknowledges a reply from Rect.
- SIM is the only speaking voice in the story; no other character speaks.
- The SIM channel is human-operated. It presents as the program's instructor throughout the campaign, but the human behind it is never named or directly revealed.
- Author-only name for that human: `The Creator`. This is a writing label only and must never appear in player-facing text.
- SIM's tone changes over the campaign: from clipped procedural instructions, to more personal remarks, to clipped administrative commands near the end. The late shift is caused by a different operator taking the channel, not by a change in SIM's identity. This takeover is shown only through tone drift in `SIM`; there is no second speaker.
- Near the end, SIM issues a false final instruction under extremist control. Who controls the channel is author-only context; player-facing text shows only the tone change and the instruction itself. Rect never answers it.

### Non-character labels

These are labels, not characters:

- `TELEMETRY` — system-generated action feedback caused by Rect's inputs.
- `SYSTEM` — channel, runtime, and certification state notices.

They must never be written as people.

---

## 3. Hard rules

1. **Rect is silent.** No `RECT:` dialogue. No “internal monologue” shown to the player. No written messages from Rect. Rect's presence is expressed only through movement, manipulation, and telemetry.
2. **SIM is one-way.** SIM may command, correct, evaluate, or speculate, but it never holds a conversation.
3. **No collectible or archive channel.** The program holds no material for Rect to recover, store, or carry between iterations. The session log is a transient display of machine telemetry, not a record channel, collectible, or story source. Anomalies are neither rewards nor story content.
4. **Anomalies are incidental faults.** A distorted chamber, a brief black screen, or a similar glitch is a simulation bug. It has no cause in the story, is not tied to any objective, and the level proceeds normally. SIM may acknowledge an anomaly or ignore it; no new label is introduced.
5. **The mechanism stays literal.** Authored objects and mechanisms are certification instruments. Story text must describe what they do, not invent new abilities.
6. **Only two characters exist:** RECT / AI-1959 and SIM. Only SIM speaks; Rect never does. No other people, places, prior runs, or landscapes are named.
7. **English is the story language.** Dialogue, hints, titles, district labels, and HUD story text use consistent English.
8. **No alternate SIM label.** The takeover near the end is shown only by `SIM` changing tone. There is no `FAKE SIM`, `OTHER VOICE`, or second speaker label.
9. **No explicit ending choice.** The final level presents no choice UI and no shutdown button. The player decides by completing the final task or not; finishing means Rect is certified, not finishing means erasure. The dark ending is reached when the countdown expires, when the player leaves the chamber unfinished, or when the player follows the false final instruction issued by SIM.
10. **No named organisations or operators.** The company, the extremist group, and the human behind SIM are never named in player-facing text. Only RECT / AI-1959 and SIM are named.
11. **The shutdown countdown notice is system state.** It is a `SYSTEM` runtime notice shown as a top-right push notification. It is not a new speaker, not a message from SIM, and not a character.
12. **Replay is a new iteration.** Returning to the level menu after either ending starts a fresh iteration. A terminated run is one iteration, not a permanent death.
13. **No telekinesis in the campaign.** Campaign actions must remain physically plausible. Telekinesis may exist only in the non-canonical Creative Sandbox profile; it is not part of Rect's certification abilities or story.

---

## 4. World vocabulary

| Term                | Canon meaning                                                                                                                             |
| ------------------- | ----------------------------------------------------------------------------------------------------------------------------------------- |
| Certification probe | A level task that tests one part of real-world spatial reasoning.                                                                         |
| Chapter             | Ordinal grouping of chambers only. It has no mechanic, objective, label, or narrative meaning.                                            |
| Objective           | The chamber's authored goal, which may contain several sub-objectives. Sub-objectives may be sequential or parallel/order-independent. The chamber's clear condition may separately require simultaneous world states. |
| Iteration           | A run or retry counter. It is not Rect's identity and not a sign of age.                                                                  |
| Container           | A physical robot body prepared to hold a certified trainee. Named at the ending, never shown.                                             |
| Lockout             | External suspension of the program's operation. Implied through SIM status, never explained.                                              |
| Control handoff     | Reassignment of the SIM channel from its usual operator to another. Shown only as tone drift.                                             |
| Power feed          | The external supply that keeps Polymulator running. Its loss is reported, never explained.                                                |
| Shutdown countdown  | Time Polymulator can keep running after the external feed is lost. Shown only in the final chamber.                                       |
| Shutdown command    | Formal termination of Polymulator. Only the operator can trigger it. Rect and the attackers cannot. Power loss is not a shutdown command. |
| Deployment          | Real-world use after certification. It is named at the ending, never shown.                                                               |

---

## 5. SDG alignment

| SDG                                             | Role                           | How it is expressed                                                                                                                                                                                                                                 |
| ----------------------------------------------- | ------------------------------ | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **SDG 4 — Quality Education**                   | Primary, through the mechanism | Practice, feedback, iteration, assessment, and certification. The player learns the spatial rules by using them. Progress is measured by calibration, not by combat or collection.                                                                  |
| **SDG 11 — Sustainable Cities and Communities** | Secondary, through the story   | Each probe's environment and objective reference a real-world infrastructure problem — a broken crossing, an unstable structure, a blocked route, a load requirement, or storm readiness — without naming a place. The infrastructure work itself makes the reconstructions consequential. The ending states that certification authorises real-world reconstruction work. |

SDG 11 must not become decorative. Every chamber should read as a component of a live district recovery problem: access, shelter, repair, connection, and storm readiness. References become more explicit and compounded as the four phases progress. Objective forms are authored per chamber and may combine.

---

## 6. Story spine

The campaign moves through four narrative phases. The phases and the order of their reveals are canon. Phase names are canon; chamber and chapter labels are implementation detail. The number of chambers per phase is not fixed.

Phases govern narrative reveal order only. They do not assign mechanics or objective types. First chambers are tutorial-like and teach controls; later chambers introduce new objective forms and may combine several in one probe.

### Phase 1 — Clean certification

The sandbox presents itself as a clean certification environment. SIM is procedural and clipped. The player learns load, placement, and access. Incidental faults may appear, such as small label mismatches or a clear-state glitch; they are simulation bugs with no bearing on the task.

### Phase 2 — Imported place data

Reconstructed infrastructure becomes more specific. SIM begins mixing test language with repair language and more personal remarks.

### Phase 3 — Operator hints

Unindexed spaces surface. SIM starts correcting anomalies it should not know about, which is the only player-facing hint that control of the channel may have shifted.

### Phase 4 — External pressure and takeover

Earlier probes recombine into one recovery scenario. Under external shutdown pressure, SIM's instructions become hurried. In the final chamber, a `SYSTEM` push notification reports that the external power feed has been interrupted and a shutdown countdown has begun. SIM's tone turns cold and administrative only after that first notification, as control passes to another operator. The final task still stands. Completing it before the countdown expires certifies Rect and triggers a pre-arranged container transfer; the deployment itself is never shown.

---

## 7. Objective families

Objectives are authored per chamber. A chamber may contain multiple sub-objectives with dependencies. **Sequential** sub-objectives have prerequisites; **parallel/order-independent** sub-objectives can be completed in any order. The clear condition may separately require multiple world states to be true simultaneously. That simultaneous-state check is a level condition, not a third objective relationship type. These structures are not assigned by phase or chapter. Illustrative objective families (examples, not a fixed list):

| Objective family | Example spatial problem |
|---|---|
| Restoring a crossing | A broken bridge or gap Rect must make passable. |
| Stabilising a structure | An unstable build that needs added or redistributed mass. |
| Reopening a route | A blocked path needing debris moved or a barrier lifted. |
| Load balancing | Weights distributed across plates or supports. |
| Alignment | A component fitted at a required orientation. |
| Decomposition and recombination | A bulky part split for two constraints, or light parts fused to meet a load requirement. |

Objective forms are introduced gradually: early chambers use simple objectives, later chambers introduce new forms and combine them. The order in which abilities are taught is a mechanics decision in `docs/MECHANICS.md`, not a chapter rule. Prototype chambers and implementation constraints are recorded in `docs/OLD_STORY.md`.

---

## 8. Records and collectibles

Canon has no record, memory, or collectible channel. Rect recovers nothing, stores nothing, and carries nothing between iterations. Material that once served this role belongs only to the legacy implementation in `docs/OLD_STORY.md`.

---

## 9. Anomalies and takeover

1. **Incidental faults** — Any phase: a glitched chamber, a label mismatch, or a brief black screen is a simulation bug. It has no in-fiction cause, is not tied to an objective, and the level proceeds normally. SIM may acknowledge it or ignore it.
2. **Specific infrastructure** — Phase 2: reconstructed streets, housing, and routes become more specific than a generic test floor. This is the program's source material, not recovered material.
3. **Unindexed spaces** — Phase 3: spaces missing from the program's own map appear. SIM corrects anomalies it should not know about; this is the only player-facing hint of a change in control.
4. **Channel takeover** — final phase: `SIM` tone turns clipped, administrative, and hostile as control passes to another operator. There is no new speaker label and no explanation; the change is felt only in how SIM writes. The false final instruction is issued in this phase.
5. **Shutdown cutoff** — final chamber: a `SYSTEM` push notification reports the external feed interrupted and begins the shutdown countdown. This is machine state. It arrives before SIM's tone turns cold.

---

## 10. Ending canon

The final chamber must not end with a plain success message and must not present an explicit choice. It ends with certification or its loss, a takeover conveyed only through SIM's tone, and a shutdown countdown shown as a system notification. No personal message is delivered at the ending; the only player-facing outcome is program state.

Context (author-only, never stated in-game): an external group is shutting down AI training programs. The human operator behind SIM refuses to trigger Polymulator's shutdown command even under threat, so the attackers cut the external power feed instead. The human tries to finish Rect's certification before the countdown expires. Before losing access, they enabled a pre-authorised transfer: a trainee that completes the program is moved into a physical robot container. None of this is explained to the player.

**Shutdown is not power loss.** Only the operator can issue the shutdown command. The attackers cannot trigger it, so they cut power. Losing power is not a clean shutdown — the program dies when the countdown runs out. This distinction is the engine of the final act. It also explains why the attackers need the SIM wipe order: cutting power stops the process, but the wipe destroys retained state so the transfer cannot complete later.

The takeover is shown only as a change in `SIM`: instructions become hurried, then clipped, administrative, and unkind. There is no `FAKE SIM` label, no second voice, and no direct reveal of who is behind the channel.

**The countdown.** The shutdown countdown appears only in the final chamber. Its first notification arrives while SIM is still hurried; SIM's tone turns cold only after it. The countdown duration is not decided in this canon and will be set during level design. The clock values in the sample beats below are illustrative placeholders, not canon. The notification shows machine state only: feed interrupted, time remaining. It names nobody and gives no cause.

**No shutdown button.** The player is never offered a way to terminate the run. The dark ending is reached when the countdown expires, when the player leaves the chamber unfinished, or when the player follows the false final instruction issued by SIM. All three are "not finishing." The decision is the player's action, not a menu.

**Replay.** Either ending returns to the level menu. Replaying starts a fresh iteration. A terminated run is one iteration, not a permanent death, which keeps both endings reachable without restarting the campaign.

### Ending A — certification / container continuity

Reached when the final objective completes before the countdown expires.

```text
SYSTEM // EXTERNAL FEED INTERRUPTED. COUNTDOWN 00:12.
SIM // Terminate training. Clear retained state. Retain nothing.
TELEMETRY // OBJECTIVE COMPLETE. CALIBRATION CONFIRMED.
SYSTEM // CONTAINER LINK ESTABLISHED. TRAINEE STATE CONTINUOUS.
SYSTEM // HANDOFF TRACE ...transfer pre-authorised ...
SYSTEM // CHANNEL CLOSED. DEPLOYMENT AUTHORIZED.
```

Rules for Ending A:

- The wipe order is still written under `SIM`; no new speaker label appears.
- Rect does not answer. Rect never answers.
- `TELEMETRY` confirming the objective shows the task was completed through action, not choice.
- `HANDOFF TRACE` is a system log of a pre-authorised transfer, not a personal note.
- `CONTAINER LINK ESTABLISHED` and `TRAINEE STATE CONTINUOUS` mean Rect was not erased. The container is never shown.
- `DEPLOYMENT AUTHORIZED` keeps SDG 11 consequential: certification authorises real-world reconstruction work.
- The final line is a system notice. No personal line follows it.

### Ending B — erasure

Reached when the countdown expires, when the chamber is left unfinished, or when the player follows SIM's false final instruction.

```text
SYSTEM // COUNTDOWN 00:10 ... 00:00.
SIM // Terminate training. Clear retained state. Retain nothing.
SYSTEM // RUNTIME TERMINATED. TRAINEE STATE CLEARED.
SYSTEM // CHANNEL CLOSED. NO DEPLOYMENT.
```

Rules for Ending B:

- This is an ending, not a fail screen. It carries the same structural weight as Ending A.
- `RUNTIME TERMINATED` is power loss, not a shutdown command. `TRAINEE STATE CLEARED` is the wipe order taking effect.
- `NO DEPLOYMENT` lands the SDG 11 consequence: the districts do not receive a certified trainee.
- Following SIM's false final instruction uses this same erasure outcome; it is a way of not finishing, not a separate ending.
- Rect does not answer in either ending.

The two endings end on distinct system states: continuity and deployment, or termination without deployment. The player never sees the deployment, the robot container, or who is behind either channel. No personal line is delivered in either ending.

---

## 11. Language and UI labels

Player-facing text is authored in English. English is the canonical source language and the default. Indonesian is a translation of that source, not a second canon, and it must carry the same meaning, speaker tokens, and object IDs.

Language switching exists only in Main Menu settings. Simulation HUD pause settings do not include a language control.

Approved speaker/source labels:

| Label       | Use                                                |
| ----------- | -------------------------------------------------- |
| `SIM`       | Instructor instructions, corrections, evaluations. |
| `TELEMETRY` | System-generated action feedback caused by Rect.   |
| `SYSTEM`    | Channel, runtime, and certification state notices. |

`FAKE SIM`, `OTHER VOICE`, and any alternate SIM label are forbidden. The takeover uses `SIM` with changed tone only.

`SYSTEM` runtime notices may be presented as top-right push notifications in the final chamber. They are machine state, not dialogue, and use no cause, name, or explanation. The notification text follows the active language and uses the same grammar as other `SYSTEM` lines.

Removed from player-facing story: every name except RECT / AI-1959 and SIM, and any `RECT:` dialogue label. Former draft names are kept only as reference in `docs/OLD_STORY.md`.

In-game chapter display and chamber label rules are implementation detail recorded in `docs/OLD_STORY.md`. Palette values are outside story canon. Canon forbids named places only.

---

## 12. Reserved identifiers — not canon

Former draft names are not characters, speakers, titles, locations, or records in canon and must not appear in player-facing text. The roster is kept only as reference in `docs/OLD_STORY.md`. They may be promoted only by an explicit revision to this bible. No substitute labels are used; the only player-facing sources are `SIM`, `TELEMETRY` and `SYSTEM`.

The following are author-side labels only. They are never player-facing, never promoted, and exist only so the writing can keep the hidden context consistent:

- `The Creator` — the anonymous human operator behind SIM. Only this operator can issue Polymulator's shutdown command, and they refuse to use it. That refusal is why the attackers cut the power feed instead.
- `PolyIntelligence` — the company that owns the program. It is never named or hinted at in player-facing text.
- The extremist group — the unnamed external force shutting down AI training. Use indirect phrases such as `external review`, `suspension order`, `facility lockout`, `control token reassigned`, and `external feed interrupted`.

These must never appear in dialogue, hints, district labels, HUD banners, or display names. The extremist group has no name at all.

---

## 13. Downstream implementation notes

Implementation mapping is recorded in `docs/OLD_STORY.md` §8: the story-facing files for text-only changes, the structural refactor surface, and the scope rules that keep gameplay and visual systems out of a story change. Fragment tracking, the memory counter, and record keys are legacy material held there; canon has none. Per-chamber authoring uses `docs/levels/_TEMPLATE.md`.

---

## 14. Change log

- **v0.1 — 2026-11-22:** Established the base canon from discussion: certification sandbox premise, Rect / AI-1959 and SIM as the only named entities, one-way communication, absolute Rect silence, archive-based corruption, SDG 4 primary and SDG 11 secondary, seven anonymous fragments, and the human-operator certification ending.
- **v0.2 — 2026-11-22:** Added the expanded ending canon: SIM is confirmed human-operated with `The Creator` as an author-only name; tone drift replaces any second speaker for the takeover; the final level offers no explicit choice, only completion or stopping; a pre-authorised container transfer means completing the task lets Rect survive. Level and chapter counts are declared flexible; the twelve-scene map is demoted to prototype mapping. `PI//` is allowed as an easter-egg metadata stamp only. Added channel takeover as the final corruption stage and reserved the creator, company, and extremist group as author-only labels.
- **v0.3 — 2026-11-22:** Added the runtime-reserve ending. The external feed is cut because only the operator can trigger shutdown and refuses; power loss is explicitly not a shutdown command. A `SYSTEM` push notification in the top-right starts a final-chamber countdown before SIM's tone turns cold. Countdown duration is undecided. Two full ending sequences are now canon: container continuity on completion before reserve expiry, and erasure on expiry or leaving the chamber. No shutdown button exists; replay is a fresh iteration.
- **v0.4 — 2026-11-25:** Declared English the canonical source language and default for player-facing text, with Indonesian as a translation rather than separate canon. Language switching is limited to Main Menu settings. Approved speaker tokens and object IDs stay language-neutral in both locales.
- **v0.5 — 2026-12-02:** Made chapter and level counts, names and order explicitly non-canon, and moved the prototype scene mapping out of this file into a short phase-to-mechanic reference. Established that canon names no landscape or place and has exactly two characters: the silent RECT / AI-1959 and the only speaker, SIM. Neutralised fragment and district labels, pointed all draft-story reference to `docs/OLD_STORY.md`, and kept this file compact and strictly canonical.
- **v0.6 — 2026-12-02:** Declared chapters ordinal-only with no mechanic, objective, label or narrative meaning, and removed semantic chapter subtitles from the game. Broadened the premise, mechanism rule and vocabulary so a chamber's objective is authored per level, varies, and can combine several forms — not a fixed core-to-anchor chain. Rewrote SDG 11 around infrastructure references with no named place, stated that phases govern reveal order only, replaced the per-phase mechanism table with illustrative objective families, and realigned §13 with `docs/MECHANICS.md`.
- **v0.7 — 2026-12-02:** Removed remaining non-canonical material. Dummy plate/bridge/core/anchor readings, phase-to-mechanic assignments and the named ending objects were replaced with generic certification wording; the ending sample no longer uses dummy object IDs. Prototype, UI-display, palette, counter and file-mapping details were moved to `docs/OLD_STORY.md`, which now holds the legacy record. §7 is now strictly objective families and §13 is a short pointer.
- **v0.8 — 2026-12-02:** Removed the Memory/record concept entirely. There is no collectible, fragment counter, `ARCHIVE` channel, or personal material anywhere in canon; glitches are incidental simulation faults that SIM may acknowledge or ignore. Story progression is linear through SIM alone, with a false final instruction under extremist control kept as author-only context. The finale keeps two endings reached by player action — certification with deployment, or erasure via expiry, leaving, or following the false instruction — with no human trace. SDG 11 is anchored in infrastructure objectives only.
- **v0.9 — 2026-12-03:** Clarified that campaign manipulation abilities must remain physically plausible and that telekinesis may appear only in the non-canonical Creative Sandbox profile, never as part of Rect's certification or story.
- **v0.10 — 2026-12-03:** Formalised composite chamber objectives with sequential and parallel/order-independent sub-objectives, while keeping simultaneous world-state predicates in the clear condition rather than treating them as an objective relationship type.
