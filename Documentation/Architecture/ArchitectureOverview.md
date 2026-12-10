# Architecture Overview

**Status:** Phase 0 proposal and empty project foundation. These boundaries guide later implementation; they do not mean that gameplay systems exist.

## Baseline

The project is a local single-player Unreal Engine 5.8 C++ project. The current game module is intentionally empty. Phase 1 implementation requires explicit approval after the Phase 0 report.

Keep the first implementation in one runtime module organized by domain. Split into Unreal modules only when dependencies, ownership, or build times justify the extra boundaries. Do not add third-party plugins or systems before a concrete requirement and a version-compatible fallback are documented.

## Ownership

- **Colony simulation:** population, brood, jobs, resources, needs, and colony progression.
- **Ant simulation:** stable ant identity, role and capabilities, task state, health, needs, and movement intent.
- **World and ecosystem:** regions, resources in the world, species populations, environmental state, and navigation providers.
- **Command planning:** validates orders, schedules work, tracks reservations, and reports completion or failure.
- **Player and presentation:** camera mode, input routing, selection, HUD, animation, sound, and visual feedback.
- **Persistence:** versioned records keyed by stable identifiers. Saves must not depend on live actor, widget, or navigation-cache pointers.

The simulation owns outcomes. Actors, widgets, animation blueprints, and effects present those outcomes. UI code submits typed requests and reads snapshots or events rather than directly mutating colony records.

## Scale strategy

Start with a normal pawn for the player-controlled ant and a small representative colony. Keep ant identity and simulation records independent from visual actors so future work can compare actor-only, data-oriented, and hybrid representations. Do not choose Mass Entity, a custom ECS, a maximum population, or a simulation tick rate until prototypes measure CPU, memory, navigation, rendering, and implementation cost.

Avoid a per-frame decision tick for every ant. Separate simulation cadence, movement, and animation. Use coarse or scheduled updates only after tests show they preserve order, resource, survival, and save behavior.

## Interfaces and integration

Use stable IDs at cross-domain boundaries. Proposed seams include a command request/result API, task assignment events, resource reservation and delivery transactions, navigation-provider requests, world interaction queries, and versioned save records. Domain code should depend on these contracts rather than concrete widgets, meshes, or map formats.

The specialist architecture notes describe proposed boundaries for gameplay, world/ecosystem, and presentation. Their options remain proposals until validated by the staged prototypes and profiling plan.

## Verification gates

Every implementation task must have a written acceptance condition. Compile the project, inspect Unreal logs, run relevant automated tests, and check system interactions. For playable features, test the running game. Record unperformed checks as NOT VERIFIED.

The 60 FPS target at 3440 × 1440 is an objective only. Report it as achieved only after repeatable profiling on representative gameplay with resolution, settings, scene, population, frame-time statistics, and hardware recorded.

## Open decisions

- Maximum population and simulation detail tiers.
- Actor-only versus data-oriented or hybrid ant representation.
- Surface pathfinding and underground tunnel navigation.
- Bounded maps versus World Partition and the point when streaming is justified.
- Nest cutaway versus a separate underground scene.
- Save schema, deterministic replay, multiplayer, mod support, and pause/slow-motion requirements.
- Which systems use Unreal Gameplay Ability System, Mass, PCG, or other plugins after version and prototype checks.
