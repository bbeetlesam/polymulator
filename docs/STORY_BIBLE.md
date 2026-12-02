# POLYMULATOR — Base Story Bible

**Canon version:** v0.6  
**Status:** Accepted base story + two-ending canon + bilingual text rule; chapters are ordinal only  
**Last updated:** 2026-12-02

## 0. Authority

This file is the single source of truth for POLYMULATOR's base story.

If a `LevelInfo` asset, `MemoryFragment` string, HUD line, scene label, or old design note conflicts with this file, this file wins. Those other places are downstream expressions of this canon and must be updated to match it.

Changing the story means updating this file first, then the campaign text, then the UI labels.

This document covers story canon only. It does not redefine gameplay systems, level geometry, camera behaviour, or palette values.

The story beats, character rules, and ending described here are canon. The number of chapters, the number of levels, their names, and their order are not canon: any current chapter or scene structure is prototype scaffolding and may be expanded, renamed, or rearranged. Narrative progression is defined by phases, not by fixed scene counts.

Chapters are ordinal grouping only. A chapter owns no mechanic, objective, label, or narrative beat. Only the four phases in §6 and the endings in §10 are canon. In game, a chapter is displayed only as `CHAPTER 1`, `CHAPTER 2`, and so on, never as a semantic title.

No specific landscape, city, street, building, or region is named in canon. A chamber may resemble or reconstruct a real-world district problem, but that resemblance is representational; it does not establish a named setting.

The implemented prototype story is recorded in `docs/OLD_STORY.md`. It is a historical record of non-canon draft text, kept only as a reference during the rewrite. Nothing in it overrides this file.

The runtime-reserve countdown belongs to the final narrative phase, not to a fixed scene number. It must appear in whichever chamber carries the ending beat.

---

## 1. Premise

POLYMULATOR is a real-world certification sandbox.

Before an AI is trusted to work in physical construction, spatial engineering, or disaster recovery, it must prove that it can reason about mass, support, elevation, alignment, and placement inside a controlled simulation. The player controls the trainee AI through these certification probes.

Every chamber is a scaled, abstract reconstruction of a real district problem. The environment may evoke a real place, but canon names no particular landscape. Its objective form is authored per chamber and need not involve a core or an anchor. A weighted plate is not just a switch; it is a load-bearing test. An energy bridge is not a reward; it is a restored access route. A golden core seated at the correct yaw is not a trophy; it is the certified placement of a critical component.

Passing the campaign certifies the trainee for real-world deployment. The story ends at that certification, not at a simple “simulation completed” message.

---

## 2. Canon identities

Canon has exactly two characters: RECT / AI-1959 and SIM. No other person, resident, operator, or speaker exists in player-facing story. `ARCHIVE`, `TELEMETRY`, and `SYSTEM` are labels for records and machine state, never characters.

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

### Non-character labels

These are labels, not characters:

- `ARCHIVE` — leaked source data from real districts and earlier runs.
- `TELEMETRY` — system-generated action feedback caused by Rect's inputs.
- `SYSTEM` — channel, runtime, and certification state notices.

They must never be written as people.

---

## 3. Hard rules

1. **Rect is silent.** No `RECT:` dialogue. No “internal monologue” shown to the player. No written messages from Rect. Rect's presence is expressed only through movement, manipulation, and telemetry.
2. **SIM is one-way.** SIM may command, correct, evaluate, or speculate, but it never holds a conversation.
3. **Fragments are records.** They are recovered archive material, not Rect's memories and not messages sent to Rect.
4. **Glitches are archive bleed.** Corruption is caused by real-world district data leaking into the certification sandbox. It is not random decoration and not a separate hostile system.
5. **The mechanism stays literal.** Plates, barriers, bridges, cores, anchors and other authored objects are certification instruments. Story text must describe what they do, not invent new abilities.
6. **Only two characters exist:** RECT / AI-1959 and SIM. Only SIM speaks; Rect never does. No other people, places, prior runs, or landscapes are named. All other source material appears only as anonymous `ARCHIVE` records.
7. **English is the story language.** Dialogue, hints, fragments, titles, district labels, and HUD story text use consistent English.
8. **No alternate SIM label.** The takeover near the end is shown only by `SIM` changing tone. There is no `FAKE SIM`, `OTHER VOICE`, or second speaker label.
9. **No explicit ending choice.** The final level presents no choice UI and no shutdown button. The player decides by completing the final task or not; finishing means Rect survives, stopping means Rect is erased. The dark ending is reached when the reserve expires or when the player leaves the chamber before finishing.
10. **No named organisations or operators.** The company, the extremist group, and the human behind SIM are never named in player-facing text. Only RECT / AI-1959 and SIM are named.
11. **The reserve notification is system state.** It is a `SYSTEM` runtime notice shown as a top-right push notification. It is not a new speaker, not a message from SIM, and not a character.
12. **Replay is a new iteration.** Returning to the level menu after either ending starts a fresh iteration. A terminated run is one iteration, not a permanent death.

---

## 4. World vocabulary

| Term                | Canon meaning                                                                                                                             |
| ------------------- | ----------------------------------------------------------------------------------------------------------------------------------------- |
| Certification probe | A level task that tests one part of real-world spatial reasoning.                                                                         |
| Chapter             | Ordinal grouping of chambers only. It has no mechanic, objective, label, or narrative meaning.                                            |
| Objective           | The chamber's authored goal. Its form varies — placement, access, stability, routing, or other spatial problems — and several may be combined. |
| Iteration           | A run or retry counter. It is not Rect's identity and not a sign of age.                                                                  |
| Archive             | Imported source data from real districts and earlier certification runs.                                                                  |
| Archive bleed       | Corruption caused by archive material surfacing inside the clean sandbox.                                                                 |
| Core                | The certification component that must be recovered and seated.                                                                            |
| Anchor              | The fixed socket that verifies placement and orientation.                                                                                 |
| Container           | A physical robot body prepared to hold a certified trainee. Named at the ending, never shown.                                             |
| Lockout             | External suspension of the program's operation. Implied through SIM status, never explained.                                              |
| Control handoff     | Reassignment of the SIM channel from its usual operator to another. Shown only as tone drift.                                             |
| Operator trace      | Archive metadata that hints at a human maintainer without naming them.                                                                    |
| Power feed          | The external supply that keeps Polymulator running. Its loss is reported, never explained.                                                |
| Runtime reserve     | Time Polymulator can keep running after the external feed is lost. Shown only in the final chamber.                                       |
| Shutdown command    | Formal termination of Polymulator. Only the operator can trigger it. Rect and the attackers cannot. Power loss is not a shutdown command. |
| Deployment          | Real-world use after certification. It is named at the ending, never shown.                                                               |

---

## 5. SDG alignment

| SDG                                             | Role                           | How it is expressed                                                                                                                                                                                                                                 |
| ----------------------------------------------- | ------------------------------ | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **SDG 4 — Quality Education**                   | Primary, through the mechanism | Practice, feedback, iteration, assessment, and certification. The player learns the spatial rules by using them. Progress is measured by calibration, not by combat or collection.                                                                  |
| **SDG 11 — Sustainable Cities and Communities** | Secondary, through the story   | Each probe's environment and objective reference a real-world infrastructure problem — a broken crossing, an unstable structure, a blocked route, a load requirement, or storm readiness — without naming a place. Resident records make the reconstructions consequential. The ending states that certification authorises real-world reconstruction work. |

SDG 11 must not become decorative. Every chamber should read as a component of a live district recovery problem: access, shelter, records, connection, and storm readiness. References become more explicit and compounded as the four phases progress. Objective forms are authored per chamber and may combine.

---

## 6. Story spine

The campaign moves through four narrative phases. The phases and the order of their reveals are canon. Phase names are canon; any chapter title or subtitle shown in the prototype is provisional and may be renamed, split, or expanded as levels are designed. The number of chambers per phase is not fixed.

Phases govern narrative reveal order only. They do not assign mechanics or objective types. First chambers are tutorial-like and teach controls; later chambers introduce new objective forms and may combine several in one probe.

### Phase 1 — Clean certification

The sandbox presents itself as a clean certification environment. SIM is procedural and clipped. The player learns load, placement, and access. Small label mismatches appear. The first clear-state glitch confirms archive bleed.

### Phase 2 — Imported place data

Tasks introduce elevation and multi-platform balance. Place data becomes more specific: housing, balconies, towers, and logistics. Records start to imply residents without naming them. SIM begins mixing test language with repair language and more personal remarks.

### Phase 3 — Operator hints

Orientation becomes the certification focus. The yaw rule is not a new power; it is "fit the original structure." Unindexed rooms and resident records surface. SIM starts correcting archive leaks that it should not know about, hinting at a human behind the channel.

### Phase 4 — External pressure and takeover

Earlier systems recombine. The bridge, archive, and storm tasks are revealed as parts of one recovery scenario. Under external shutdown pressure, SIM's instructions become hurried. In the final chamber, a `SYSTEM` push notification reports that the external power feed has been interrupted and a runtime reserve has begun. SIM's tone turns cold and administrative only after that first notification, as control passes to another operator. The final task still stands. Completing it before reserve expires certifies Rect and triggers a pre-arranged container transfer; the deployment itself is never shown.

---

## 7. Prototype scene reference

The current prototype chambers and their draft story are recorded in `docs/OLD_STORY.md`. They are not canon and may be expanded, renamed, or rearranged during the storyboard. Only the phases in §6 and the endings in §10 are canon.

Objectives are authored per chamber. They are not assigned by phase or chapter, and several forms may be combined in one probe. Illustrative objective families (examples, not a fixed list):

| Objective family | Example spatial problem |
|---|---|
| Restoring a crossing | A broken bridge or gap Rect must make passable. |
| Stabilising a structure | An unstable build that needs added or redistributed mass. |
| Reopening a route | A blocked path needing debris moved or a barrier lifted. |
| Load balancing | Weights distributed across plates or supports. |
| Alignment | A component fitted at a required orientation. |
| Decomposition and recombination | A bulky part split for two constraints, or light parts fused to meet a load requirement. |

Objective forms are introduced gradually: early chambers use simple objectives, later chambers introduce new forms and combine them. The order in which abilities are taught is a mechanics decision in `docs/MECHANICS.md`, not a chapter rule.

Mechanic fields in the catalog and scenes are not changed by a text-only story change: spawn grids, plate positions, masses, barriers, bridges, props, par values, yaw rules and clear-state flags stay as they are. A structural story refactor may change objectives and level geometry when separately approved.

---

## 8. Fragment inventory

There are seven archive fragments. The MainMenu counter must read `MEMORIES {n} / 7`. Fragment titles are anonymous record types, not named places or people.

| Canon title                   | Record type           | Meaning                                                                           |
| ----------------------------- | --------------------- | --------------------------------------------------------------------------------- |
| `ARCHIVE / CIVILIAN DRAWING`  | Civilian record       | Establishes that the sandbox contains imported human material.                    |
| `ARCHIVE / UNINDEXED TAG`     | Unindexed tag         | Shows that some source data lacks a valid archive index.                          |
| `ARCHIVE / AUDIO SAMPLE`      | Audio record          | Gives the music motif a source without naming a person.                           |
| `ARCHIVE / RESIDENT RECORD`   | Civilian record       | Confirms that "data rows" correspond to lived lives.                              |
| `ARCHIVE / PRESERVATION NOTE` | Preservation note     | Establishes that unindexed spaces can be deliberate, not only errors.             |
| `ARCHIVE / TRANSMISSION ECHO` | Resident transmission | Supports the SDG 11 reading: connection matters during disruption.                |
| `ARCHIVE / PRIOR RUN LOG`     | Trainee record        | Bridges earlier iterations to the final operator reveal. It is not Rect speaking. |

Every fragment uses `ARCHIVE` as its speaker. If Rect appears to observe something, the line is written as `TELEMETRY`, never as Rect dialogue. SIM may reply with a correction or dismissal.

An easter-egg reference to the program's owner may appear only as a `PI//` stamp in fragment metadata. It is never expanded into a company name, never spoken, and never explained. It is a detail for attentive players, not a reveal.

---

## 9. Corruption progression

1. **Label drift** — Phase 1: harmless-looking mismatches, unindexed tags, and the first clear-state glitch.
2. **Imported place data** — Phase 2: structures, routes, and audio samples become too specific for a generic test floor.
3. **Unindexed spaces and personal traces** — Phase 3: hidden rooms and resident records imply deliberate preservation, not just corrupted files.
4. **Operator bleed** — Phase 4: the archive exposes the human channel behind SIM. The glitch and the archive audio motif at the end of the phase are the final rupture before certification.
5. **Channel takeover** — final phase: `SIM` tone turns clipped, administrative, and hostile as control passes to another operator. There is no new speaker label and no explanation; the change is felt only in how SIM writes.
6. **Runtime cutoff** — final chamber: a `SYSTEM` push notification reports the external feed interrupted and begins the reserve countdown. This is machine state, not archive bleed and not corruption. It arrives before SIM's tone turns cold.

---

## 10. Ending canon

The final chamber must not end with a plain success message and must not present an explicit choice. It ends with certification or its loss, a takeover conveyed only through SIM's tone, and a runtime deadline shown as a system notification.

Context (author-only, never stated in-game): an external group is shutting down AI training programs. The human operator behind SIM refuses to trigger Polymulator's shutdown command even under threat, so the attackers cut the external power feed instead. The human tries to finish Rect's certification before the reserve expires. Before losing access, they enabled a pre-authorised transfer: a trainee that completes the program is moved into a physical robot container. None of this is explained to the player.

**Shutdown is not power loss.** Only the operator can issue the shutdown command. The attackers cannot trigger it, so they cut power. Losing power is not a clean shutdown — the program dies when reserve runs out. This distinction is the engine of the final act. It also explains why the attackers need the SIM wipe order: cutting power stops the process, but the wipe destroys retained state so the transfer cannot complete later.

The takeover is shown only as a change in `SIM`: instructions become hurried, then clipped, administrative, and unkind. There is no `FAKE SIM` label, no second voice, and no direct reveal of who is behind the channel.

**The countdown.** The reserve appears only in the final chamber. Its first notification arrives while SIM is still hurried and personal; SIM's tone turns cold only after it. The countdown duration is not decided in this canon and will be set during level design. The clock values in the sample beats below are illustrative placeholders, not canon. The notification shows machine state only: feed interrupted, reserve remaining. It names nobody and gives no cause.

**No shutdown button.** The player is never offered a way to terminate the run. The dark ending is reached when the reserve expires or when the player leaves the chamber unfinished. Both are "not finishing." The decision is the player's action, not a menu.

**Replay.** Either ending returns to the level menu. Replaying starts a fresh iteration. A terminated run is one iteration, not a permanent death, which keeps both endings reachable without restarting the campaign.

### Ending A — certification / container continuity

Reached when the anchor lock completes before reserve expires.

```text
SYSTEM // EXTERNAL FEED INTERRUPTED. RESERVE 00:12.
SIM // Terminate training. Clear retained state. Retain nothing.
TELEMETRY // CORE-01 LOCKED. ANCHOR-01 CALIBRATED.
SYSTEM // CONTAINER LINK ESTABLISHED. TRAINEE STATE CONTINUOUS.
ARCHIVE // [HANDOFF TRACE] ...transfer pre-authorised ...
SYSTEM // CHANNEL CLOSED. DEPLOYMENT AUTHORIZED.
ARCHIVE // [OPERATOR NOTE] ...if the container wakes, the bridge was real.
```

Rules for Ending A:

- The wipe order is still written under `SIM`; no new speaker label appears.
- Rect does not answer. Rect never answers.
- `TELEMETRY` confirming the anchor lock shows the task was completed through action, not choice.
- `HANDOFF TRACE` and `OPERATOR NOTE` hint at a human operator and a transfer without naming anyone.
- `CONTAINER LINK ESTABLISHED` and `TRAINEE STATE CONTINUOUS` imply Rect was not erased. The container is never shown.
- `DEPLOYMENT AUTHORIZED` keeps SDG 11 consequential: certification authorises real-world reconstruction work.
- The final line is the human trace, not a system notice.

### Ending B — erasure

Reached when the reserve expires or the chamber is left unfinished.

```text
SYSTEM // RESERVE 00:10 ... 00:00.
SIM // Terminate training. Clear retained state. Retain nothing.
SYSTEM // RUNTIME TERMINATED. TRAINEE STATE CLEARED.
ARCHIVE // [OPERATOR NOTE] ...this was not my instruction ...
SYSTEM // CHANNEL CLOSED. NO DEPLOYMENT.
```

Rules for Ending B:

- This is an ending, not a fail screen. It carries the same structural weight as Ending A.
- `RUNTIME TERMINATED` is power loss, not a shutdown command. `TRAINEE STATE CLEARED` is the wipe order taking effect.
- `NO DEPLOYMENT` lands the SDG 11 consequence: the districts do not receive a certified trainee.
- `this was not my instruction` is the last human trace. It hints that the real operator opposed the wipe without naming or revealing them.
- Rect does not answer in either ending.

The two endings end on distinct final lines: Ending A on a human trace that survives, Ending B on a human trace that grieves over a void. The player never sees the deployment, the robot container, or who is behind either channel.

---

## 11. Language and UI labels

Player-facing text is authored in English. English is the canonical source language and the default. Indonesian is a translation of that source, not a second canon, and it must carry the same meaning, speaker tokens, and object IDs.

Language switching exists only in Main Menu settings. Simulation HUD pause settings do not include a language control.

Approved speaker/source labels:

| Label       | Use                                                |
| ----------- | -------------------------------------------------- |
| `SIM`       | Instructor instructions, corrections, evaluations. |
| `TELEMETRY` | System-generated action feedback caused by Rect.   |
| `ARCHIVE`   | Recovered record text and archive bleed.           |
| `SYSTEM`    | Channel, runtime, and certification state notices. |

`FAKE SIM`, `OTHER VOICE`, and any alternate SIM label are forbidden. The takeover uses `SIM` with changed tone only.

`SYSTEM` runtime notices may be presented as top-right push notifications in the final chamber. They are machine state, not dialogue, and use no cause, name, or explanation. The notification text follows the active language and uses the same grammar as other `SYSTEM` lines.

`PI//` may appear only as a metadata stamp in archive fragments. It is never a speaker label, never spoken, and never expanded into a company name.

Removed from player-facing story: every name except RECT / AI-1959 and SIM, and any `RECT:` dialogue label. Former draft names are listed in §12 and recorded in `docs/OLD_STORY.md`.

Chamber and district labels are functional identifiers, not named landscapes: `TEST CHAMBER 01`, `CHAMBER 02`, `FINAL CHAMBER`, and similar. The Indonesian locale translates the function without changing the neutral identifier. No real city, street, building, or region may be used as a canon label.

Chapters are ordinal only. The game displays `CHAPTER 1`, `CHAPTER 2`, and so on, with no semantic title or subtitle. Phase names are authoring terms in this bible and are not displayed as chapter labels in game.

Palette usage remains exact. Lavender stays `#B4BEFF`; Mantle stays `#11111B` for MainMenu and fade contexts.

---

## 12. Reserved identifiers — not canon

Former draft names — Mira, Danu, SIGNAL, Adi, Nara, Vela and RECT-126 — are not characters, speakers, titles, locations, or records in canon. They must not appear in player-facing text. They may be promoted only by an explicit revision to this bible; they are kept only as reference in `docs/OLD_STORY.md`. Until then, anonymous labels such as `ARCHIVE / RESIDENT RECORD` or `ARCHIVE / PRIOR RUN LOG` are used instead.

The following are author-side labels only. They are never player-facing, never promoted, and exist only so the writing can keep the hidden context consistent:

- `The Creator` — the anonymous human operator behind SIM. Only this operator can issue Polymulator's shutdown command, and they refuse to use it. That refusal is why the attackers cut the power feed instead.
- `PolyIntelligence` — the company that owns the program. In player-facing text it may only appear as the `PI//` metadata stamp, never in full.
- The extremist group — the unnamed external force shutting down AI training. Use indirect phrases such as `external review`, `suspension order`, `facility lockout`, `control token reassigned`, and `external feed interrupted`.

These must never appear in dialogue, hints, fragments, district labels, HUD banners, or display names. The extremist group has no name at all.

---

## 13. Downstream implementation notes

The implemented draft story is documented in `docs/OLD_STORY.md`; per-chamber authoring uses `docs/levels/_TEMPLATE.md`. A **text-only** change touches only these story-facing files, using canonical English text:

- `Assets/Editor/CampaignLevelCatalog.cs` — dialogue, hints, titles, district labels, fragment text, and the source-of-truth pointer comment.
- `Assets/Resources/Levels/LevelInfo` assets — story fields only; regenerate from the catalog.
- `Assets/Localization/strings.csv` — source of all displayed EN/ID text; regenerate locale assets with Rebuild Localization Tables.
- `Assets/Scripts/UI/SimulationHUDController.cs` — speaker labels and colour mapping for `SIM`, `TELEMETRY`, `ARCHIVE` and `SYSTEM`, plus the final-chamber `SYSTEM` runtime notification in the top-right slot.
- `Assets/Scripts/UI/MainMenu/MainMenuTitleView.cs` — memory counter denominator `7`.
- `Assets/Scripts/Audio/SimulationAudio.cs` — rename the piano motif hook to a generic archive name if needed.

A **structural** story refactor also touches:

- `Assets/Editor/PrototypeSceneBuilder.cs` — regenerate scenes and LevelInfo assets after catalog changes.
- `Assets/Scripts/World/EndingChoiceController.cs`, `EndingSocketTrigger.cs` and `Assets/Scenes/Level5.2.unity` — remove the three explicit choice sockets; the finale has no choice UI.
- `Assets/Scripts/World/SimulationProgress.cs` — store the canonical ending state and track seven fragments.

Do not change level geometry, interaction code, camera configuration, ribbon behaviour, passed-dot colours, HUD overlay structure, or palette values in a text-only change. A structural refactor that changes chamber objectives or geometry is a separate approved change and must keep this file and `docs/MECHANICS.md` aligned.

---

## 14. Change log

- **v0.1 — 2026-11-22:** Established the base canon from discussion: certification sandbox premise, Rect / AI-1959 and SIM as the only named entities, one-way communication, absolute Rect silence, archive-based corruption, SDG 4 primary and SDG 11 secondary, seven anonymous fragments, and the human-operator certification ending.
- **v0.2 — 2026-11-22:** Added the expanded ending canon: SIM is confirmed human-operated with `The Creator` as an author-only name; tone drift replaces any second speaker for the takeover; the final level offers no explicit choice, only completion or stopping; a pre-authorised container transfer means completing the task lets Rect survive. Level and chapter counts are declared flexible; the twelve-scene map is demoted to prototype mapping. `PI//` is allowed as an easter-egg metadata stamp only. Added channel takeover as the final corruption stage and reserved the creator, company, and extremist group as author-only labels.
- **v0.3 — 2026-11-22:** Added the runtime-reserve ending. The external feed is cut because only the operator can trigger shutdown and refuses; power loss is explicitly not a shutdown command. A `SYSTEM` push notification in the top-right starts a final-chamber countdown before SIM's tone turns cold. Countdown duration is undecided. Two full ending sequences are now canon: container continuity on completion before reserve expiry, and erasure on expiry or leaving the chamber. No shutdown button exists; replay is a fresh iteration.
- **v0.4 — 2026-11-25:** Declared English the canonical source language and default for player-facing text, with Indonesian as a translation rather than separate canon. Language switching is limited to Main Menu settings. Approved speaker tokens and object IDs stay language-neutral in both locales.
- **v0.5 — 2026-12-02:** Made chapter and level counts, names and order explicitly non-canon, and moved the prototype scene mapping out of this file into a short phase-to-mechanic reference. Established that canon names no landscape or place and has exactly two characters: the silent RECT / AI-1959 and the only speaker, SIM. Neutralised fragment and district labels, pointed all draft-story reference to `docs/OLD_STORY.md`, and kept this file compact and strictly canonical.
- **v0.6 — 2026-12-02:** Declared chapters ordinal-only with no mechanic, objective, label or narrative meaning, and removed semantic chapter subtitles from the game. Broadened the premise, mechanism rule and vocabulary so a chamber's objective is authored per level, varies, and can combine several forms — not a fixed core-to-anchor chain. Rewrote SDG 11 around infrastructure references with no named place, stated that phases govern reveal order only, replaced the per-phase mechanism table with illustrative objective families, and realigned §13 with `docs/MECHANICS.md`.
