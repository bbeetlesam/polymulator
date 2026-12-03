# Level X.Y — [Title]

> Copy this file for a new level. This is a template, not a playable level.

Status: Draft

## Role

[What this level teaches or tests. State whether it is a tutorial chamber, which abilities it introduces or assesses, and whether its sub-objectives are sequential, parallel/order-independent, or mixed.]

## World State

- `chamberMode`: `Grid` or `Freeform`
- `sandboxProfile`: optional; `Creative` only for Sandbox chambers
- Starting player position:
- Starting world:
- Starting HUD:
- Audio: optional / required
- Other starting state:

## Objective Breakdown

List one row per sub-objective. A single-goal level uses one row. Every required sub-objective must satisfy its completion predicate before the clear condition passes.

| ID       | Sub-objective | Depends on | Completion predicate |
| -------- | ------------- | ---------- | -------------------- |
| `OBJ-01` |               | None       |                      |
| `OBJ-02` |               |            |                      |

- A sub-objective with no dependencies is parallel/order-independent and may be completed in any order.
- List prerequisite IDs under `Depends on` for sequential dependencies. Multiple prerequisites mean all listed prerequisites must be complete.
- Do not use this table to describe world states that must hold simultaneously; list those under Clear Condition instead.

## Clear Condition

| Requirement                         | Definition                                |
| ----------------------------------- | ----------------------------------------- |
| Required sub-objectives             |                                           |
| Simultaneous world-state predicates | None /                                    |
| Evaluation timing                   | At clear check / maintained until clear / |

State whether simultaneous predicates are checked only when the clear condition is evaluated or must remain true for a specified duration. These predicates are state requirements, not a third objective relationship type.

## Beat Table

Each beat's `End condition` should reference an `OBJ-` ID or the final clear condition. Exact SIM text and trigger timing are defined in [SIM Dialogue and Event Timeline](#sim-dialogue-and-event-timeline). This table uses those IDs.

| Beat | Phase | SIM cue | Player action | World response | End condition |
| --- | --- | --- | --- | --- | --- |
| 1. [Name] | `[Phase]` | `SIM-01` |  |  |  |
| 2. [Name] | `[Phase]` | Silent |  |  |  |

## SIM Dialogue and Event Timeline

This section is canonical for the exact text SIM displays and the events tied to each line. One row is one displayed SIM line. `Before line` lists the state required before the line appears. `After line` lists what happens after the full line finishes displaying.

[List every SIM line in this level. Add `No other SIM lines occur in this level.` when complete.]

| ID | Beat | Exact SIM line | Before line | After line | Hold until |
| --- | --- | --- | --- | --- | --- |
| `SIM-01` | `[Beat]` | `SIM: [exact player-facing text]` |  |  |  |
| `SIM-02` | `[Beat]` | `SIM: [exact player-facing text]` |  |  |  |

Timeline rules:

- SIM speaks at the start of a beat and stays silent during the task.
- No mid-task reminders or hints.
- Response lines are optional by default. Mark a line as optional in `Before line`.
- Use `SIM` only. Do not add `RECT:` lines or named speakers.
- Keep player-facing text in English.

## Spatial Setup

- [Object name]: [role, starting position, relevant properties]
- [Goal object]: [role, starting visibility, activation rule]

## Rules

- [Rule that governs the beat flow.]
- [Rule that governs clear conditions.]
- [Rule that governs implementation constraints.]

## Terminal State

| State | Value |
| --- | --- |
| `status` | `Complete` |
| `iterationCount` |  |
| `objectTransform` |  |
| `notes` |  |

## Implementation Notes

- [Current prototype debt or required implementation change.]
- [Fixed mode statement.]
- [Clear condition statement.]
