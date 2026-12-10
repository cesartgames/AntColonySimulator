# Gameplay Architecture

Status: Phase 0 proposal. This document defines boundaries for later implementation; it does not claim that any gameplay system exists or meets a performance target.

## Scope and assumptions

- Initial development targets a single-player Unreal Engine 5.8 C++ game.
- Colony simulation must continue while the player changes cameras or directly controls an ant.
- The visible ant representation and the ant's authoritative simulation state are separate concerns. A pawn may be created, hidden, or replaced without changing colony ownership, orders, resources, or save identity.
- No maximum ant count, simulation rate, network requirement, or final navigation technology is established yet. Those choices require prototypes and profiling.

## Ownership boundaries

Keep the first implementation in one game module, organized by domain. Split into Unreal modules only after dependencies and build ownership are stable.

| Domain | Owns | Must not own |
|---|---|---|
| Colony simulation | Colony records, population, needs, stockpiles, brood state, simulation clock | Actor transforms, UI widgets, rendered animation |
| Ant simulation | Stable ant IDs, role/capability, task, needs, health, life state, current navigation intent | Player camera, asset loading policy, resource node definitions |
| Command and task planning | Validated player orders, task queue, assignment, priorities, reservations, cancellation and retry rules | Widget state or direct animation calls |
| World and navigation | Surface/tunnel navigation providers, terrain and resource-node availability | Colony stockpile accounting or player mode |
| Presentation | Pawns, animation, effects, camera, selection visuals | Authoritative population or resource totals |
| Persistence | Versioned save records and load reconstruction | Long-lived references to actors or widgets |

The UI sends commands through a public command API and reads view data from query methods or read-only snapshots. It does not mutate simulation records directly. World systems expose navigation and resource-node services through narrow interfaces so gameplay does not depend on a specific terrain representation.

## Unreal types and data model

These are candidate boundaries, not a demand to create every class in Phase 0.

- `UColonySimulationSubsystem` (world-owned) advances active colonies and coordinates simulation services for the current world. It owns or coordinates plain-data records, not one ticking `UObject` per ant.
- `FColonyId` and `FAntId` are stable identifiers. Simulation records use IDs to refer to colonies, tasks, resource nodes, and brood. Actors are looked up through a presentation registry and may be absent.
- `FColonyState` holds colony-level population counts, resource ledger, queen/brood state, and progression references. `FAntState` holds an individual ant's role/capabilities, needs, health, task, navigation intent, and life state.
- `UAntSpeciesDataAsset`, `UAntRoleDataAsset`, and resource definition assets hold authored tuning and presentation references. Runtime state is stored separately so balance edits do not rewrite saves.
- Use `FGameplayTag` or equivalent typed identifiers for extensible roles, capabilities, orders, and effects where designers need composition. Keep stable serialized IDs separate from display names and tag text.
- Avoid actor pointers in save records. Resolve IDs to actors only at the presentation or interaction boundary.

## Simulation scale and representation

Treat simulation fidelity and visual fidelity as separate levels. The following tiers are a design direction to validate, not an implemented or measured system:

1. **Player-controlled ant:** full pawn, input, collision, animation, and close-range interactions.
2. **Nearby visible ants:** pawn representation with collision and animation; AI and expensive updates can run at a measured lower cadence than rendering.
3. **Distant active ants:** compact simulation records with coarse movement/task updates; create or restore a pawn when the ant becomes relevant to the camera or interaction.
4. **Off-screen colony activity:** scheduled or aggregated updates for needs, work, brood, and stockpiles, preserving the gameplay rules while avoiding per-ant actor ticks where detail is unnecessary.

Start with ordinary pawns for the one playable ant and small prototype populations. Keep stable IDs and movement/task interfaces so a later benchmark can compare ordinary actors, a data-oriented representation such as Mass, or a hybrid. Do not commit to Mass Entity, a custom ECS, or a target population before measuring memory, CPU cost, navigation cost, and implementation complexity on representative scenes. Instanced meshes may reduce visual draw overhead but must remain presentation only; they are not ant state.

Use a simulation accumulator or scheduled simulation steps instead of making every decision depend on frame delta. Separate decision cadence, movement update, and animation update. Long jobs should be event-driven where possible. Any reduced-rate tier must preserve order completion, resource accounting, and survival rules when an ant returns to detailed simulation.

## Orders, tasks, and roles

Player orders are intents, not direct animation or movement instructions. A command service validates and records commands, then a planner converts them into tasks that ants can claim and complete.

- Represent commands such as attack, defend, patrol, escort, gather, explore, retreat, and ambush as typed data containing issuer, target or location, priority, scope, and creation sequence.
- Keep selected ants and command presentation in the player controller. The command service receives stable ant IDs and reports accepted, rejected, or partially applicable orders.
- The task planner matches tasks to capabilities, role preferences, distance, current assignment, and urgency. Role should influence suitability without preventing sensible reassignment unless a rule explicitly requires specialization.
- Tasks need explicit lifecycle states: available, reserved, active, completed, cancelled, or failed. Reservations for finite resource nodes and carried loads prevent duplicate work. Retries need a reason and backoff policy so blocked ants do not spin continuously.
- Resource transfers and construction costs go through the colony ledger as transactions. An ant carrying food is not itself the colony's stockpile; delivery, loss, consumption, and drop-off each change ledger state once.
- Queen, workers, soldiers, scouts, nurses, farmers, and engineers are data-driven role/capability configurations. Species progression changes available capabilities or tuning through data, not branching checks scattered through movement and UI code.

## Navigation and AI boundary

Define a navigation-provider interface that accepts an ant ID, movement profile, start, and goal and returns a route/status or a retry reason. The surface provider can use Unreal navigation; an underground provider can later use a tunnel graph. The task planner requests movement but does not know how either provider stores its graph.

Use a small high-level ant state/task policy (for example: idle, travel, work, return, flee) and keep steering/path following below it. Avoid running a full behavior tree at high frequency for every simulated ant before profiling demonstrates a need. A pawn's AI controller may drive its detailed representation, while the simulation record remains authoritative for assignment and life state. Navigation failure must feed back to task planning so the ant can wait, re-route, abandon, or report a blocked task.

## Player control modes

Use one player controller as the owner of selection, current control mode, and input routing. Mode changes affect the player's view and control target; they do not pause or replace the colony simulation.

- **Strategic Colony Commander:** possess or view a strategic camera pawn; select ants and issue colony commands through the command service.
- **Exploration Mode:** follow a chosen ant with a camera target. The camera can observe without taking ownership of the ant's work task.
- **Direct Ant Control:** possess the chosen ant pawn, or route input to its control component. The ant retains its stable simulation ID and the colony continues its scheduled updates.

Keep selection, camera transitions, and input mappings in presentation/player code. On unpossess or mode change, restore the ant's previous AI/task policy without resetting its task or duplicating it. Verify handoff and return-to-commander behavior in an early integration test.

## Combat and progression seams

Combat is a domain service that resolves attack intent, range, defenses, damage, poison/effects, retreat, and death against ant/insect state. Animations and hit effects reflect the resolved result; they do not decide authoritative damage. Keep combat rules callable from both direct control and colony orders so direct player actions and squad commands share the same health and damage accounting. Ability-system adoption is an open decision; first establish the needed effects, stacking, status duration, and save behavior before adding that complexity.

Progression owns research unlocks, species availability, upgrades, and specialization records. Ant state references a species/role definition and any acquired traits; the presentation layer resolves those references to meshes, animation sets, and materials. Research costs use the same colony ledger transactions as construction and consumption.

## Events and persistence

Cross-domain changes should be explicit commands or events: task assigned/completed, resource reserved/delivered/consumed, ant spawned/lost, damage resolved, brood changed, and unlock granted. Events carry stable IDs and sequence/time information. Avoid direct chains of actor-to-actor calls for colony-wide rules.

Save at a simulation boundary. A versioned save object should store world seed/time, colony records, ant records needed for restoration, task and reservation state, resource totals, brood, progression, and stable world-object IDs. Do not serialize transient widgets, controller selection, actor pointers, navigation caches, or derived animation state. On load, validate IDs and references, rebuild runtime registries and representations, then resume simulation. Define migration tests whenever a serialized field or meaning changes.

## Validation gates before committing to scale

- Phase 1: create one controllable ant and commander camera; prove mode handoff does not pause the world clock or discard the ant ID.
- Early Phase 2: test task claim/release, worker gathering, delivery ledger transactions, and navigation failure/retry with a small colony.
- Before increasing population: profile CPU, memory, navigation, rendering, and save/load at successively larger populations. Record measured counts, machine, resolution, settings, and scene state. The 3440x1440 60 FPS objective remains unverified until those representative tests exist.
- Compare actor-based and data-oriented population options using the same behavior workload before selecting a long-term representation.
- Test saves with active tasks, carried loads, reservations, dead ants, and progression changes; test a version migration before treating a save format as stable.

## Open decisions

- Target population and split between detailed and coarse simulation.
- Actor-only versus hybrid/data-oriented ant representation after measurement.
- Surface navigation backend and underground tunnel graph contract.
- Whether deterministic replay, multiplayer, mod support, or simulation pause/slow-motion is required.
- Exact simulation step rate and how weather, moisture, temperature, flooding, and soil stability feed colony decisions.
- Whether combat and status effects justify Gameplay Ability System or a smaller custom service.
