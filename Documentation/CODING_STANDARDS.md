# Coding Standards

These standards apply when gameplay implementation begins. The current project module contains no gameplay code.

## Unreal C++ conventions

- Follow Unreal naming: U-prefixed UObject types, A-prefixed actors, F-prefixed structs, E-prefixed enums, and b-prefixed booleans.
- Keep reflected types and properties explicit with the appropriate UCLASS, USTRUCT, UENUM, UPROPERTY, and UFUNCTION declarations.
- Prefer Unreal object ownership and garbage collection. Use TObjectPtr for reflected UObject references and weak references for non-owning links where appropriate.
- Keep constructors lightweight. Load assets through explicit references or asynchronous asset APIs where loading cost matters.
- Include the owning header first in implementation files. Use forward declarations in headers when possible and include direct dependencies in implementation files.
- Avoid broad public dependencies. Add a module dependency only where source code needs it.
- Use Unreal logging categories and useful context. Do not leave high-volume per-ant logging enabled in normal play.

## Simulation and presentation

- Keep authoritative colony and ant state outside UI widgets and animation graphs.
- Keep persistent identity and save records independent from actor pointers.
- Do not add a per-frame actor tick to every ant for decision logic. Prefer scheduled, event-driven, or measured lower-rate work.
- Route player orders through a validated command boundary. Report accepted, rejected, completed, cancelled, and blocked outcomes.
- Keep simulation decisions separate from visual animation and effects.
- Do not add a data-oriented framework, gameplay plugin, or third-party dependency without an architecture note, version check, and a prototype or measurable need.

## Data and persistence

- Separate authored species, role, resource, and biome definitions from mutable runtime state.
- Use stable identifiers for saved entities and cross-system references.
- Store a save version and define a migration path when the schema changes.
- Do not serialize widgets, transient controller state, raw pointers, navigation caches, or derived animation state.
- Validate null, invalid, stale, and missing references at boundaries. Avoid silent fallback behavior that corrupts resource or population accounting.

## Change and verification workflow

- Keep changes focused and assign a clear owner for files with shared interfaces.
- Before editing shared APIs, coordinate the interface and migration with the Lead Developer.
- For every feature, record acceptance criteria and affected systems.
- Compile the relevant target, inspect build and runtime logs, run relevant automated tests, and test cross-system interactions.
- Mark tests NOT VERIFIED when they were not run. A successful compile does not prove runtime behavior.
- Profile on representative scenes before claiming performance. Record resolution, quality settings, population, capture length, average and 1% low frame times, and CPU/GPU frame times.
- Never commit generated binaries, Intermediate, Saved, or DerivedDataCache. Use Git LFS for appropriate source assets as defined in the source-control guide.
