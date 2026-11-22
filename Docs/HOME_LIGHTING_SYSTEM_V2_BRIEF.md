# Home lighting V2 — usable sources, occlusion and bounded shadows

2026-11-21. Owner explicitly authorized developing/reworking lighting and shadows beyond the radial two-source prototype. Deliver a functioning system in the existing JournalistHome, not another disconnected lab or architecture proposal. This supersedes the old lab's no-occlusion restriction for the scope below. Preserve current editable geometry, sprite-first composition and non-generative source policy.

## Baseline and scope

Current shared-light implementation has hard-coded warm/neon contributions, radial distance falloff and approximate sprite-facing response; it has no architectural light blocking or real cast-shadow support. Contact shadows were fixed in f327c93. Preserve that checkpoint and owner camera, post-processing, palette, R10 PNGs, controls, gait/cadence, foreground, ceiling and interaction setup. New source types should replace/extend the lighting behavior without stacking the old radial contribution underneath.

The room must remain simple architecture plus flat photographic/temporary sprite art. No detailed runtime3D people/furniture, new art generation, ray tracing, volumetric framework, animation-normal batch, package purchases or pipeline upgrade. A small native-pipeline/renderer adjustment or task-owned shader/refactor is authorized if needed by the selected coherent solution; inspect support first, document affected assets and preserve unrelated scenes. Do not rewrite gameplay or migrate the whole project to prove an effect.

## Required source behavior

- **Ambient:** explicit stable base illumination separate from local sources and material pigment.
- **Point:** local radial light for exposed bulbs; color, intensity, range and smooth falloff.
- **Spot:** oriented cone for a desk lamp or door beam; inner/outer angle, range, softness and gizmo. Rotating the source must rotate the beam; changing surface directionality alone is not a spot light.
- **Extended window/neon source:** editable rectangle/line extent, orientation and soft response. An artist-directed area/strip approximation is acceptable; disclose implementation and cost. A larger sphere labelled area is not sufficient.

Use sources with sensible defaults and a modest documented supported count instead of exactly two hard-coded named lights. Serialize references/configuration cleanly, enable/disable per source, expose presets only where useful. Handle adding/removing/inactive sources without stale contributions or errors. Keep the inspector understandable; no large editor framework is required.

Both architecture and sprites must receive a coordinated local light field. Preserve existing pigment texture and alpha; make no new source-specific baked image. A sprite can use a limited facing/normal approximation with a declared convention, but do not claim a real human volume or self-shadow. Check current3/4 idle, near-profile walk and left-facing integration. UI and deliberately unlit foreground/boundary effects must not become unintended light receivers.

## Shadow/occlusion behavior, in priority order

1. **Preserve simple contact:** one live soft oval under the actor and independent subtle furniture contacts. Expose opacity/size, follow floor/root anchors, no double shadows. These are art-directed support, not source-derived long shadows.
2. **Architectural blocking:** light outside a window must illuminate through the actual opening while adjacent solid wall blocks its direct contribution. Likewise a door opening. Use actual simple geometry or a clearly mapped simplified blocker representation with an explicit update workflow. Moving/editing a blocker cannot silently leave an old mask presented as live geometry. Demonstrate the case in this room, not only in a debug image.
3. **Limited cast-shadow proof:** support a selected static prop's simple shadow on the floor, consistent with one source; demonstrate source movement/on-off and enable/disable casting. A separate alpha silhouette or primitive hidden proxy is allowed. Document receiving planes, softness/range and mismatch limits. Do not make every sprite cast a billboard-shaped shadow by default or require a full animated hero shadow for completion. Architectural occlusion and controlled static shadow are higher priority than elaborate character shadows.

Keep controls separate: Receives light, Blocks light/Casts shadow, contact support. A world-boundary fade is not an occlusion system. A flat light mask can be a useful declared technique, but must remain aligned when camera moves. Do not rely on transparent sprite depth without proving its actual renderer behavior. Select the simplest method that genuinely passes these cases; native2D/native3D/custom methods must not be mixed merely by adding unrelated components.

## Decisive review scene

In JournalistHome provide one window/exterior source, one warm desk spot and a small movable point/neon source using the new source model. Keep current owner lighting appearance recoverable through pinned defaults or a documented baseline configuration, not a second primary scene.

Demonstrate: window source off/on → direct contribution blocked by wall and visible through window → desk cone rotated across tabletop/floor → source moved so one prop shadow changes → actor traverses half-shadow/light while contacts and sprite texture remain stable. Use current room and art; no new neon sign artwork is necessary. Preserve source-free neutral lighting as a diagnostic comparison.

Provide actual engine before/after960 frames and a short traversal/source-manipulation capture or timed Unity frame sequence. Offline edits, enabled gizmos and isolated test passes do not establish visual completion. Report light count/occluder/shadow cost under this bounded scene and avoid per-pixel CPU work or repeated full-room asset rebuilds each frame.

## Implementation and owner handoff

First inspect installed rendering features and actual depth/material/sorting constraints; choose a concrete approach and implement it without stopping at a comparison report. If a chosen approach fails the decisive case, report the exact failure and adapt within this bounded scope; do not silently rename a tint into a shadow system.

Keep the new code/material API scoped and reusable enough for the next small location; remove redundant active lab components only after their replacement works. Preserve historical source scenes. Run relevant checks for source lifecycle/shape, window blocking, cast-shadow toggle, camera independence, alpha/sorting and home interaction regression. Reopen the saved scene and confirm references/defaults survive. No repeated unrelated suite runs after scoped checks pass.

Commit coherent completed changes with required .meta and dependencies, avoiding blanket staging, push, history rewrite or consuming other agents' in-progress assets. Record baseline/replacement commit IDs. Update existing PROGRAMMER_HOME and START_HERE plus one concise lighting section: where to add a light, select type, adjust angle/extent, assign blocker/receiver/caster, tune contact softness, disable shadows, known limits and actual supported count. Keep final Russian response short and lead with the exact usable controls and remaining limits.

Completion requires a saved working home and visual evidence of source shape, architectural blocking and the bounded prop-shadow case. Do not end on an interim status when required integration remains unfinished. Final art approval remains with the owner; no narrative or setting facts change.
