# Presentation and Input Architecture

**Status:** Phase 0 proposal; no presentation or gameplay systems are implemented by this document.

## Responsibilities and boundaries

Presentation owns camera composition, input routing, selection feedback, HUD state, user settings, and presentation of simulation events. The colony simulation remains authoritative for ant state, resources, orders, and outcomes. UI widgets and camera code send intent through player-facing interfaces; they do not edit ant or colony internals directly.

Keep local-player concerns local. Camera mode, selected ants, open panels, key bindings, and UI scale belong to the local player/controller or local-player services. Shared colony state and world simulation belong to game/world systems. This keeps later multiplayer or replay possibilities from requiring a UI rewrite, without committing the project to multiplayer.

Use UMG for menus and HUD composition. Keep widgets view-oriented: a small presenter or view-model layer converts simulation events and queries into display data. Prefer event-driven updates for resource totals, selection, and command results; avoid per-frame widget bindings that poll large ant collections. Keep expensive world queries outside widget tick.

## Camera modes and input routing

Represent the three requested modes as explicit states managed by the player controller/camera layer. A mode switch changes camera behavior and active input mapping contexts, while the world simulation continues on its normal clock.

| Mode | Camera and input responsibilities | Typical presentation |
| --- | --- | --- |
| Strategic Colony Commander | Elevated free camera; pan, rotate, zoom; point or box selection; issue context commands; inspect colony and territory. | Selection outlines, command cursor, map/colony panels, readable tactical markers. |
| Exploration | Follow the selected ant with adjustable follow distance and look control; retain a clear return-to-strategy action. | Nearby terrain and ant remain readable; objective and status prompts stay compact. |
| Direct Ant Control | Route movement, attack, dodge, and interaction input to the controlled ant; camera follows with optional look control. | Distinct control feedback and target/interactable cues; strategic information remains available without blocking movement. |

Use Enhanced Input mapping contexts as an implementation option for mode-specific controls. Define a single mode transition path that activates one primary context, manages shared menu/pause contexts, and prevents duplicate actions when a mode changes. Input should be remappable. The transition should preserve the current selection and control target when valid, report when a target is lost, and provide a predictable path back to strategic mode.

Camera transitions should be authored as presentation behavior, with a short blend or an accessible instant-switch option. The camera must not determine simulation speed, pause colony AI, or alter ant orders. Camera collision and zoom limits must prevent clipping through soil and large props; underground camera behavior should be reviewed when nest presentation is prototyped.

## Selection, orders, and HUD seams

Keep selection as player-owned state containing stable ant/entity identifiers, not widget references or raw pointers that can outlive an ant. A selection service or controller component should expose selection changes and resolve current display data on demand. Selection visuals should use a presentation interface so the simulation can run without rendering-specific state.

Commands should pass through a typed command request boundary. A request can identify selected ants, a command kind, a target or world position, and optional parameters. The simulation validates and accepts or rejects the request, then emits a result/status event for the HUD. This supports attack, defend, patrol, escort, gather, explore, retreat, and ambush without letting button handlers directly manipulate AI state. Group and per-ant results should be summarized without producing one widget update per ant per frame.

Organize HUD widgets around stable information groups: colony resources/population, selected-ant details, available commands, alerts/objectives, and optional map/territory view. Keep transient contextual commands visually distinct from persistent colony information. Use a consistent icon-plus-label or icon-plus-shape language so command meaning does not depend on color alone. Tooltips should explain a command and its availability reason.

## Resolution, ultrawide, and layout

Support 16:9 and 21:9 layouts through responsive anchors, size rules, and safe margins rather than separate fixed-resolution screens. At 3440x1440, keep primary status and command controls inside a readable central/edge-safe area; use additional width for optional panels or map context instead of stretching text across the screen. At 1920x1080, collapse or tab secondary panels before shrinking essential controls below readable sizes.

Use Unreal's DPI scaling and test the chosen curve with actual UI at both 3440x1440 and 1920x1080. Provide an independent UI scale setting with a visible preview if practical. Respect platform safe zones, windowed/resolution changes, and system text scaling where available. Avoid relying on tiny screen-edge labels or on information conveyed only by spatial distance across an ultrawide display.

Camera framing must also be checked at both aspect ratios. Avoid stretching the image. Choose and document one field-of-view policy during the first camera prototype (for example, preserve vertical framing and reveal more horizontally, with limits that avoid competitive visibility differences). Check ant size, cursor accuracy, and selection bounds at both aspect ratios.

## Graphics and accessibility settings

Expose settings through a central settings layer backed by Unreal's user-settings facilities where appropriate. Persist graphics, display, input, and accessibility preferences separately from colony save data. Apply changes immediately when safe; clearly identify settings that require a restart. Include resolution/window mode, quality presets and individual quality options, VSync, and configurable frame caps for **60, 90, 120, 144, 160, and unlimited**. These are offered choices, not measured performance claims.

Provide remapping for keyboard/mouse and controller actions, sensitivity options, hold/toggle alternatives where useful, text/UI scaling, readable contrast, color-independent status cues, and reduced camera motion. Add subtitles and audio controls when audio is introduced. Pause/menu focus must be navigable without a mouse and must not leak gameplay input while a modal menu is open.

The visual direction is stylized natural realism. UI should support a naturalist field-guide tone with clear hierarchy and restrained material texture, while maintaining strong legibility over foliage, soil, and combat effects. Ant movement/animation state should be presented through animation-facing data (movement/action state and direction) rather than placing colony decisions in Animation Blueprints. Combat and interaction effects must have a readable low-intensity option and should not obscure small ants in crowded scenes.

## Validation plan

No performance target is verified in Phase 0. Once a representative playable scene exists, validate presentation separately at 3440x1440 and 1920x1080, including strategic selection, mode transitions, direct control, menu focus, UI scale, frame-cap behavior, and window/resolution changes. Record hardware, resolution, graphics settings, scene population, warm-up, capture duration, average frame time, 1% low frame time, and CPU/GPU frame time. Use Unreal Insights and built-in stat views to identify whether the game is CPU- or GPU-limited before optimization. Only report the 60 FPS objective as achieved after repeatable profiling in representative gameplay.

Accessibility and input checks should cover keyboard/mouse and controller, remapped controls, color-blind-safe cues, UI scale extremes, reduced motion, menu-only navigation, and switching modes while a selection or command is active. Ultrawide checks should inspect HUD safe areas and world framing, not just whether the game window fills the display.

## Decisions to validate during prototypes

- Whether strategic mode uses perspective, orthographic, or a configurable blend.
- Whether direct control is implemented through possession or through a command-routing layer while retaining a persistent player controller.
- The final camera field-of-view policy for 16:9 and 21:9.
- The HUD panel set, map representation, and default control scheme.
- Which graphics options can be changed live and which require restarting.
- Input-device priorities and any accessibility defaults after playtesting.

These are intentionally open. Resolve them with the first camera/UI prototype and profiling rather than treating this proposal as an implementation contract.
