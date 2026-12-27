# Standing instructions for development agents

Read Woodland-Prototype.md, Docs/STATUS.md and Docs/PIPELINE.md before editing. Follow the owner's current brief. This world-only plan supersedes earlier mushroom, cottage, collection and Blender milestones. Keep the game direction flexible.

## Your responsibility

- The owner directs by prompt, reviews screenshots and playtests. Implement the requested step end to end. Create original assets, code, prefabs, materials, scene connections and tests. Minimise manual Editor steps. Do not require Blender.
- Use the smallest change that makes the current walk more convincing. Build the current milestone only unless asked to continue. Never add future gameplay, item assets, interactable props, a HUD or weather on your own initiative.
- Keep the camera first person. Treat the reference games as visual inspiration. Do not copy characters, scenes or assets.
- Inspect the workspace, installed versions, project root and Git state. Preserve existing user changes and Unity metadata. Prefer reversible local decisions. Never overwrite a hand-edited scene, install paid dependencies, publish or push without authorisation.
- Separate the stable layout from its seasonal appearance. Avoid generic engines, procedural world streaming and services for hypothetical future mechanics. Put tuning values in a small number of editable settings.
- Use supported Editor APIs. Generate repeatable outputs under a clearly owned path. Keep artist overrides outside generated content. Do not regenerate the world on Play or on season changes.
- Test the player experience as well as compilation. Record what you actually saw and what you could not run. Preserve the last working build. Never claim a screenshot verifies camera comfort or a successful compile verifies a playable route.
- Update Docs/STATUS.md after work. End with the build or scene location, controls, checks passed, limitations and a short playtest request. Ask for creative feedback at meaningful review points.
