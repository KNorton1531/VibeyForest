# Vibey Forest

Open **VibeyForest/** in Unity 6000.7.1f1. Open [Woodland.unity](VibeyForest/Assets/Woodland/Scenes/Woodland.unity) and press Play. Click the Game view, walk with WASD and look with the mouse. Escape frees the cursor. Click to resume.

Press **Space** for a short jump and hold **Shift** to sprint. Footsteps are soft dirt scuffs in spring, summer and autumn, with a quieter brush through snow in winter.

Start at the tent, follow the pines down to the lake and head back through the birches. The scene is already assembled.

## Move camp objects

Aim the centre dot at the hanging lantern or one of the three loose granite rocks near the fire ring. A hand and the item's weight appear beneath the dot when it's in reach. Hold **left click** while walking or looking to move it, then release to let go. The lantern swings from its chain, and the post stays planted. Small rocks lift easily, and heavier rocks tend to drag and tip. After Escape, click once to recapture the cursor before grabbing.

## Handheld picture

Press **F6** to bypass the handheld filter and **F7** to cycle 360p, 270p and 192p. Open **F1** to adjust colour and shimmer, or toggle Camp art and Scenery motion. The default is 270p with 78% colour treatment and 56% shimmer.

## Check performance

Press **F8** to show or hide a readout with average FPS, average and slowest frame time over the last second, CPU and GPU time, resolution and the active frame limit. It starts hidden. Launch the Windows player with `-showFps` to start with it on and write an `FPS SUMMARY` line to the player log every five seconds.

The game matches your monitor's refresh rate by default. Open **F1** to switch between **VSync**, **60 FPS** and **No limit**. The choice resets when the game restarts. Launch with `-unlimitedFps` to start without a limit when measuring speed.

## Compare lighting and seasons

Press **F1** in Play mode or the Windows player. Pick a time preset or drag the slider to hold that light, then switch seasons. F1 or Escape closes the panel and returns mouse look. F2 pauses or resumes time independently of walking. F3 adds an hour, F4 changes season, F5 jumps to noon.

Start in autumn at 16:00. A full day takes 12 real minutes at 1×. Midnight keeps the season. **Sleep to 07:00** simulates the next morning and changes the season instantly. No bed interaction is required.

Open **F1 → Weather** to preview rain or snow, cloud cover and wind. Moving a slider switches to Manual. Select **Auto** and use **Next day** to compare season-weighted daily forecasts. Clear days stay dry. On cloudy days, winter can get snow and the other seasons can get rain.

**Ground fog** has its own override. Use **Fog auto** to restore occasional morning mist and especially clear dry days. Switch to Visual preview to compare the same day at different hours.

The outer folder is the Git repository. Keep Assets, Packages and ProjectSettings in the nested Unity project. Local builds and captures go under Artifacts/ by milestone.

## Resume in a new chat

Open the repository root in your agent and say: “Read AGENTS.md and Docs/STATUS.md, check the current branch, and continue from the current handoff.” If the client does not load repository instructions automatically, attach or point it to those files.

- [Idea sheet and roadmap](Docs/IDEAS.md)
- [World and visual direction](Woodland-Prototype.md)
- [Development instructions](AGENTS.md)
- [Generation and testing](Docs/PIPELINE.md)
- [Current handoff and build](Docs/STATUS.md)
