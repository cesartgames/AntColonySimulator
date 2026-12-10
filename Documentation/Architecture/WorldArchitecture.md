# World and Ecosystem Architecture

**Status:** Phase 0 proposal
**Target baseline:** Unreal Engine 5.8.4, Windows 11
**Scope:** World, biome, underground terrain, environmental state, and ecosystem boundaries. This document defines design seams only; it does not implement gameplay or claim measured performance.

## Guiding decisions

1. Keep authored definitions separate from mutable simulation state. Biomes, species, resources, and environment profiles are data assets or tables. Runtime state refers to stable IDs and stores only values that change during play.
2. Treat visible actors as representations of authoritative world records. Streaming or LOD changes may remove and recreate a representation without erasing its simulation state.
3. Use high-detail simulation near active play and cheaper, interval-based simulation for distant populations and regions. Do not give every ant, resource, or environmental cell a per-frame tick.
4. Start with the simplest world structure that supports the first playable area. Adopt large-world streaming and runtime procedural generation only when map scope and profiling justify them.

## World ownership and boundaries

Use the UWorld as the lifetime boundary for one loaded play world. A proposed World Simulation Subsystem owns region registries, stable entity IDs, simulation time, and access to world-state services. It coordinates data; it should not contain every species' decision logic.

Keep campaign-level save orchestration and persistent settings outside the loaded map, for example in a UGameInstanceSubsystem. Store durable state through versioned save data rather than relying on live actor instances. On map load or cell activation, reconstruct actors and visuals from saved world records.

Conceptual service boundaries:

- **World/region service:** world seed, region identity, spatial lookups, and streaming-aware actor registration.
- **Biome service:** resolves which static biome definition applies at a location and provides environment/resource-generation rules.
- **Environment service:** stores coarse climate and local patch state, then publishes changes to agents and resource sites.
- **Nest service:** owns tunnel/chamber topology and its room-level simulation state.
- **Ecosystem service:** advances distant populations and relationships at intervals, and requests detailed actors only when needed.
- **Save service:** serializes versioned IDs and state records, not navigation meshes, transient actors, or pointers to assets.

These are logical boundaries; they do not require one Unreal subsystem per bullet. Merge small services until actual responsibilities and test needs are clear.

## Terrain, biomes, and world generation

For the first woodland clearing, prefer a hand-authored or editor-generated bounded map. A standard level is enough if the playable area is small. World Partition is a candidate for the later continuous overworld when the world is large enough to benefit from cell streaming; its setup and grid sizes need a representative prototype. Streaming sources should account for both the active ant and the strategic camera so commanded destinations are not unloaded unexpectedly.

Use Landscape or authored meshes for the surface after testing terrain scale and ant locomotion. Keep base terrain mostly static. Surface flora, leaf litter, stones, and decorative detail should use instancing or baked PCG output where practical instead of one ticking actor per prop. Keep collision enabled only where agents or interactions need it.

Represent biomes as data-defined regions with stable IDs and priority/blend rules. A Biome Definition should describe:

- Surface/environment profile and visual asset sets.
- Resource and wildlife spawn tables, including density and season constraints.
- Traversal tags or modifiers, such as water, steepness, or loose soil.
- Local climate overrides and event responses.

Store biome definitions in UPrimaryDataAsset-style assets or data tables, selected consistently after comparing editor workflow, asset loading, and validation. Runtime code should hold asset references/IDs and resolved values, not mutate the shared definition.

Use PCG first for editor-time authoring and repeatable generation that can be inspected and source-controlled. Runtime PCG, especially broad regeneration during play, is a later option requiring profiling and save-diff rules. Do not make the project depend on an experimental biome plugin without checking its UE 5.8.4 status and a fallback path. Keep generated output local to a region so updating one patch does not rebuild the entire world.

## Resources and species data

Use one data definition per resource/species type, with stable identifiers. Definitions can describe appearance, habitat, size class, movement profile, diet, hostility/avoidance tendencies, resource yield, and simulation tier. Runtime records carry changing state such as remaining quantity, health, current task, hunger, inventory, or local population count.

The environment and ecosystem should expose narrow queries/events rather than direct references between every species:

- FindResources(query, radius) returns candidates filtered by habitat and availability.
- RequestInteraction(agentId, targetId, interactionType) validates range and ownership.
- ReportPopulationDelta(regionId, speciesId, delta) updates coarse regional populations.
- OnEnvironmentChanged(regionId, changedFields) lets interested systems re-evaluate only affected records.

Use gameplay tags or equivalent stable category IDs for broad classification. Avoid hard-coded species-name branches spread through world logic. Unique behaviors can be provided by behavior profiles or specialized components behind a shared interaction contract. Data definitions remain read-only during play.

## Ecosystem simulation tiers

Use simulation detail based on relevance and distance:

- **Detailed tier:** nearby or selected creatures use full movement, animation, perception, and interaction. Only active encounters need frequent decisions.
- **Regional tier:** distant creatures and colony groups use compact records and periodic updates for travel, foraging, population, and resource exchange.
- **Abstract tier:** unloaded regions may advance aggregate counts and scheduled events without individual actors.

Promotion from a coarse tier to a detailed actor must reconstruct a coherent position, needs, inventory, and intent. Demotion must write those values back before the actor is removed. Randomness should use a saved world/region seed and controlled streams so loading order does not silently change results.

Neutral and beneficial species must be first-class behavior outcomes. Hostility, flight, territoriality, symbiosis, and resource association belong in data/profile logic rather than a universal “insect attacks player” rule.

## Underground nest and digging model

**Proposal:** Make the nest's cell/chamber graph authoritative. Do not model every tunnel segment as an independent high-cost actor.

A nest state can contain stable room/tunnel IDs, cell coordinates, connectivity, dimensions, material, occupancy, and environmental values. Construction or digging changes this logical structure. A renderer builds or updates mesh sections for only the affected chunk; collision and navigation are updated only for the changed region. Room functions such as nursery or storage should be state attached to a room ID rather than inferred from its mesh.

Evaluate two presentation options before committing:

1. **Cutaway surface:** terrain is hidden or clipped around the active nest view while the nest is rendered as connected chamber geometry.
2. **Separate nest scene:** a dedicated underground level or scene is loaded for detailed colony interaction, with the surface map and nest records connected through stable IDs.

A hybrid may use a surface entrance and an underground scene while retaining one save model. Avoid duplicating the authoritative nest topology between surface and underground levels.

## Moisture, temperature, flooding, and soil stability

Use a coarse spatial grid for environmental conditions, with finer local records only at important chambers or interactive sites. A cell may carry moisture, temperature, water depth/risk, and soil stability. Climate, rainfall, and seasonal events update cells at a fixed simulation interval; local interactions can request an immediate re-evaluation of nearby cells.

Use event-driven updates: a flooded cell notifies rooms and agents whose locations overlap it; it should not require every ant to poll every environmental value each frame. Clamp or quantize precision where gameplay allows, and save only state that cannot be reconstructed from world seed plus event history.

Do not tie water or soil state directly to per-frame physics. Visual water and particles can represent a slower simulation field; the gameplay state remains deterministic and serializable.

## Streaming, persistence, and navigation

World streaming removes representations, not durable state. Before an actor or region unloads, write its changing values to the owning world record. On load, resolve data asset IDs, reconstruct needed actors, and restore only the state required for that area.

Surface navigation can use Unreal navigation for broad routes with local steering or movement constraints for ant-scale traversal. Nest navigation should use the tunnel/chamber graph. This hybrid is a proposal: surface gaps, roots, vertical surfaces, narrow passages, and frequent terrain changes need prototype tests before choosing a single pathing solution.

Use stable IDs rather than actor names or object addresses in saves. Save schema should include a version, world seed, region/nest IDs, important changes, and compact population/resource state. Provide migration points for renamed assets and schema changes. Avoid saving transient AI requests, animation state, navmesh data, or cached procedural output unless a measured restore requirement depends on it.

## Performance risks and validation gates

No frame-rate or population target is verified by this architecture. Profile in the representative 3440 × 1440 scene before making claims. Main risks include:

- Per-frame ticking or AI controllers for large numbers of ants and wildlife.
- Too many dynamic actors for grass, leaf litter, or resource decoration.
- Frequent navigation rebuilds after digging or terrain edits.
- Regenerating broad PCG regions for small local changes.
- Fine-grained environment grids updated every frame.
- Streaming a region before its commanded agents or camera can reach it.
- Saving large actor graphs or loading assets synchronously during promotion.

Prototype validations, in order:

1. **Phase 1:** bounded clearing, terrain traversal, camera streaming needs, and a representative surface route. Keep the map simple until these tests inform its scale.
2. **Phase 2:** compare detailed and regional simulation with increasing ant counts; measure game-thread time, navigation cost, memory, and state promotion/demotion correctness.
3. **Phase 3:** build and serialize a small tunnel graph; test local mesh/collision updates, room connectivity, flooding, and reload after save.
4. **Phase 4+:** test neutral/hostile species interactions and regional population updates; verify that unloading/reloading does not duplicate or lose creatures or resources.
5. **Open-world phase:** select World Partition cell sizes, streaming sources, and PCG strategy from measurements on the actual map.

Record measurements, hardware, resolution, scene, population counts, and settings. Until those checks run, performance remains **NOT VERIFIED**.

## Open decisions

- World Partition versus a bounded level plus explicit level streaming: decide after the open-world scope and surface prototype are clear.
- Landscape versus modular/mesh terrain: compare ant-scale surface traversal, close-up material quality, collision cost, and edit workflow.
- Nest cutaway versus a separate underground scene: test navigation, camera continuity, and save transitions.
- Environment grid resolution and simulation interval: derive from room-scale behavior and profiling.
- PCG runtime use and any biome plugin: check UE 5.8.4 support, stability, generated-content diffs, and platform build behavior before adoption.

## References

- [World Partition in Unreal Engine](https://dev.epicgames.com/documentation/en-us/unreal-engine/world-partition-in-unreal-engine?application_version=5.8)
- [PCG Development Guides](https://dev.epicgames.com/documentation/en-us/unreal-engine/pcg-development-guides?application_version=5.8)
- [World Partitioned Navigation Mesh](https://dev.epicgames.com/documentation/en-us/unreal-engine/world-partitioned-navigation-mesh?application_version=5.8)
