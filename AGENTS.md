# Standing instructions for development agents

Use the repository as the handoff between chats and agents. Follow the owner's current brief. The [idea sheet and roadmap](Docs/IDEAS.md) holds the current game direction and supersedes earlier mushroom, cottage, collection and Blender milestones. Keep it flexible.

**Current focus: confirm the next step with the owner.** The owner opened gameplay on 27 December 2026. Roadmap step 1, camp setup, is done as a prototype. On 28 December the owner started step 2 with flying bugs, then approved bugs under stones and asked for bugs that rest on trees. The owner said bugs are done for now after that, so don't add more unasked. The owner then agreed to a daily loop of packing bugs in a crate and earning research credits by letter, which is in as a first version. The owner then said collecting is the goal and credits only assist, and asked for the foundation of the opening days: a worn backpack, supply crates, starter tools, quests, a laptop for upgrades and an inventory. That is in as a rough version. After playing it, the owner asked for no stacking, a daily deposit limit and models for the held tools. An upgrade for that limit is wanted later. The owner then asked for glowing cracks to dig up with the shovel, holding a range of items, starting with bones that build two whole animals. That is in as a first version. The owner then asked for much subtler cracks, in the forest instead of along the path and with no dirt around them. Those were too thin, so the owner asked for very obvious cracks with light inside the hole. The owner likes that style, and had them made smaller with 2 or 3 points. The owner then asked for a tidy-up before merging to `main`: no test rocks at camp, empty hands with tools that come out by themselves, an unlimited grid inventory on Tab, the collection books on R, and a deposit site for each collection. Those are in, waiting for the owner to play them. Bug levels, skills, mining and other things to dig up are not approved to build yet. The owner also asked for every group of collectables to be kept neat in [Docs/Collectables](Docs/Collectables/README.md). Follow the [idea sheet and roadmap](Docs/IDEAS.md), which is loose on purpose. Its suggestions and later roadmap steps are not approved work, so confirm each step with the owner before starting it. Update the sheet when the owner changes direction. The owner switches between agents, sometimes mid-task, so the repository must always explain itself.

## Start or resume work

1. Check the current Git branch, working tree and recent commits. Read [the current handoff](Docs/STATUS.md), [the idea sheet](Docs/IDEAS.md), [the design brief](Woodland-Prototype.md) and [the Unity pipeline](Docs/PIPELINE.md) before editing.
2. Confirm the active milestone and next action against the owner's latest request and the actual project. Record any durable decision made in chat in the appropriate project document.
3. Keep `main` playable. Do development on the current work branch or a short-lived branch from `main`. Preserve the owner's local edits and branch choice. The owner reviews and merges through Fork.

## Your responsibility

- The owner directs by prompt, reviews screenshots and playtests. Implement the requested step end to end. Create original assets, code, prefabs, materials and scene connections. Minimise manual Editor steps. Do not require Blender.
- Use the smallest change that completes the current step. Build the current milestone only unless asked to continue. Never add gameplay from later roadmap steps, item assets, interactable props, more HUD or weather on your own initiative.
- Keep the camera first person. Treat the reference games as visual inspiration. Do not copy characters, scenes or assets.
- Inspect the workspace, installed versions, project root and Git state. Preserve existing user changes and Unity metadata. Prefer reversible local decisions. Never overwrite a hand-edited scene, install paid dependencies, publish or push without authorisation.
- Separate the stable layout from its seasonal appearance. Avoid generic engines, procedural world streaming and services for hypothetical future mechanics. Put tuning values in a small number of editable settings.
- Use supported Editor APIs. Generate repeatable outputs under a clearly owned path. Keep artist overrides outside generated content. Do not regenerate the world on Play or on season changes.
- **The owner playtests and wants to save usage.** Don't build, launch the game or run `-checkWalk` unless the owner asks. Do one cheap compile check, such as reading the open Editor's log. Say what was not run and give the owner a short list of what to try.
- Record what you actually saw and what you did not run. Preserve the last working build. Never claim a screenshot verifies camera comfort or a successful compile verifies a playable route.

## Working beside the open Editor

- Check Unity's Play state, unsaved scene changes and Git state before editing. From the nested project, `unity command editor status` shows `playMode` and `sceneDirty`.
- Never edit scripts or the scene while the owner is in Play, and don't stop Play yourself. Prepare the change in a separate project copy under `Artifacts/`, then ask the owner to stop.
- If the open scene has unsaved changes, stop and tell the owner.
- Change the scene with a targeted upgrade such as **Forest → Install Camp Setup**. Don't regenerate the world.
- Don't commit `ProjectSettings.asset` changes that Unity makes when saving. Check `git status` before each commit.
- Write simple, junior-level code with full if/else blocks and no conditional shorthand.

## Before handing off

- A session can end without warning. Commit finished steps to the work branch as you go, and record unfinished work in STATUS.md before starting anything long.
- Update [Docs/STATUS.md](Docs/STATUS.md) for each meaningful change and before pausing incomplete work. Keep its top section current. Record what changed, what remains, checks actually run and their results, any blocker or owner feedback, and the next concrete action. For a playable change, include the scene or build, relevant controls and a focused playtest request.
- When a collectable changes, update its data file in code and regenerate its guide in [Docs/Collectables](Docs/Collectables/README.md).
- Update [README.md](README.md) for changed setup or controls, [Docs/PIPELINE.md](Docs/PIPELINE.md) for changed build or verification procedures, [Docs/IDEAS.md](Docs/IDEAS.md) for game direction and roadmap changes, and [Woodland-Prototype.md](Woodland-Prototype.md) for approved world and visual changes. Update this file for durable workflow rules. Keep client-specific agent files as pointers to this file.
- Include the relevant docs with the corresponding change in Git so the handoff follows the branch. Label screenshots, logs and builds under `Artifacts/` as local and give a way to reproduce important checks from a fresh clone. Keep older review notes below the current handoff when they are still useful.
