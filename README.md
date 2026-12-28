# Vibey Forest

Open **VibeyForest/** in Unity 6000.7.1f1. Open [Woodland.unity](VibeyForest/Assets/Woodland/Scenes/Woodland.unity) and press Play. Click the Game view, walk with WASD and look with the mouse. Escape frees the cursor. Click to resume.

Press **Space** for a short jump and hold **Shift** to sprint. Footsteps are soft dirt scuffs in spring, summer and autumn, with a quieter brush through snow in winter.

You start on the lake shore beside a rowing boat. The scene is already assembled.

## Set up camp

1. Hold **left click** on the backpack beside the boat to put it on, then walk up to the clearing. The clearing is south-southwest of the boat and uphill, straight across the open ground or round by the trail.
2. Aim at the glowing outline and hold **left click** to put the backpack down. Hold **left click** on it again to unpack the tent, lantern and firewood.
3. Move each one to its own outline a few steps away, in any order. Hold **left click** again to pitch the tent and build the fire. The lantern hangs straight away.

Letting go or looking away keeps your progress. The box in the top right shows what to do and strikes out finished objectives. While you're looking for camp, a compass at the top shows its direction and distance.

Time holds at 16:00 until the lantern is hung. Then sleep in the tent to start day 1. Lost items return to where they were unpacked.

To skip this while testing, press **F1** in Play mode or the Windows player:

- **Opening**, at the top of the panel, jumps to any step and can add test credits.
- **Skip opening** finishes everything up to the laptop and moves you to camp.
- **Restart opening** takes you back to the boat at 16:00 and removes your upgrades. Your books, credits and inventory are kept.
- **Start ready** starts Play with the whole opening finished, and is remembered between runs. Turn it off to play the opening again.

Launching the Windows player with `-skipCamp` also skips the opening.

Your progress is saved once camp is built. The next run starts at camp, at 06:00 on the day you had reached. If you hadn't slept yet, it starts at 16:00.

## The first days

1. On the first morning a crate falls from the sky onto the trail. Follow the compass and hold **left click** to open it. It holds a pickaxe, a bug net and a shovel.
2. For three days, the box in the top right gives you small quests to explore, catch bugs, drop them off for your contact and dig up a glowing crack.
3. On the morning of day 4, once those are done, a second crate brings a laptop. Hold **left click** at its outline in camp to set it up. Click it to spend credits on upgrades.

## Your tools

Your hands are empty as you walk. **Left click** something and the right tool comes out, does its job and goes away again. Bugs bring out the net, and glowing cracks bring out the shovel. The pickaxe is for breaking rocks, but there are none to break yet. You lift loose stones by hand. Until you have opened the first supply crate, a short line tells you when you need a tool.

## Your inventory

Press **Tab** to see everything you're carrying in a grid. There is no limit. Each cell holds one bug or bone, because every find has its own size. Point at one to see its name, size and rarity, or which animal a bone is from. Scroll the **mouse wheel** when there are more than fit. Your tools are in the row underneath. **Tab**, **Escape** or the X closes it. Time carries on while it's open.

## Move camp objects

Once camp is set up, aim the centre dot at the hanging lantern. A hand and the item's weight appear beneath the dot when it's in reach. Hold **left click** while walking or looking to move it, then release to let go. The lantern swings from its chain, and the post stays planted. The [loose stones](#look-under-stones) that hide bugs move the same way. After Escape, click once to recapture the cursor before grabbing.

## Catch bugs

Bugs turn up near you as you explore, depending on the season, time of day and weather. Aim the centre dot at one within reach and **left click**. Your net comes out and catches it. Some fly off if you get too close.

## Read your collection books

Press **R** to open your collection log. Each group of collectables has its own book. Click **Bugs** or **Bones** underneath to change book. Every bug has a card, which stays face down until you catch one. Then it shows a picture, the rarity, your biggest and how many you've caught.

- **A** and **D**, the arrow keys, or the arrows in the page corners turn the page.
- **Q**, or a click on a coloured tab, moves between tabs: Flying, Rocks and Trees for bugs, and one for each animal for bones.
- **R**, **Escape** or the X closes the book.

You stand still while reading, but time carries on. Finds are saved between runs. The full lists are in the [bug guide](Docs/Collectables/Bugs.md) and the [bone guide](Docs/Collectables/Bones.md).

## Send bugs to your research contact

Every bug you catch and bone you dig up also goes in your inventory. Each kind of find has its own place to drop it off, and both appear once camp is ready. The box under the clock shows your research credits.

| Place | Takes | Where |
| --- | --- | --- |
| **Bug bin** | Bugs | The wooden crate to the left of the tent door |
| **Bone site** | Bones | The low tray with a blue cloth and a bone on a post, across camp from the bug bin |

1. Aim at one and hold **left click** for a second to drop off what you have for it.
2. Each takes 6 a day, and shows how many it has. Any that don't fit wait in your inventory for another day. You can always keep catching and digging.
3. Sleep in the tent. Your contact studies everything overnight, which empties both.
4. In the morning one letter lies on the bug bin. **Left click** it to read it and collect your credits.

The first of each kind you send, rarer bugs and bigger bugs pay more. Bones all pay the same. Your cards and biggest sizes never change when you send something. What you dropped off, the letter and your credits are saved between runs.

## Look under stones

Loose stones sit on patches of dark dirt, just off the trails and around camp. Grey rocks without dirt are fixed scenery. Aim at one until the hand appears, then hold **left click** and move it clear of its spot. About three in ten hide a bug that crawls out of the dirt slowly, and a message tells you when one does. Let go of the stone, then click the bug to catch it. It burrows away after 40 seconds.

Each stone is checked once a day, and a short note tells you when it was empty or already checked. A new day, a new season or **Restart opening** puts every stone back, ready to look under again. For testing, **F1 → Refill all spots** does it straight away, for stones, trees and glowing cracks.

## Check the trees

Each day, eight trees near the trail have a bug resting on the trunk, at about chest to head height. They never move, so walk up and **left click** to catch one. New ones settle on other trees when the day or season changes, or after **Restart opening**.

For testing, press **F9** to bring out each bug in turn, right in front of you. Test bugs are never saved.

## Digging for bones

Once you have your tools, small cracks open in the forest floor, among the trees and away from the path. They glow from deep inside, and small sparks drift up from them. Aim at one and **left click** three times to dig up what's inside. New cracks appear each day.

Every bone belongs to an animal. The bone book draws the ones you've found in their places on its skeleton. You won't know which animal it is until you find the skull.

For testing, **F1 → Opening → Show all cards** fills in both books without saving anything.

## Time, season and weather

The box in the top left shows the time in ten minute steps, the season, how many days into it you are, and the weather. The day count starts again at 1 when the season changes. The box says **Paused** when time is stopped by F1 or F2, and hides while F1 is open.

Time stops at 01:00, the box says **Bedtime** and a message suggests getting some sleep. Once camp is ready, aim the centre dot at the tent and hold **left click** for a second to sleep. This works at any time of day. The screen fades to black and the next day starts at 06:00 in the same season.

## Handheld picture

Press **F6** to bypass the handheld filter and **F7** to cycle 360p, 270p and 192p. Open **F1** to adjust colour and shimmer, or toggle Camp art and Scenery motion. The default is 270p with 78% colour treatment and 56% shimmer.

## Check performance

Press **F8** to show or hide a readout with average FPS, average and slowest frame time over the last second, CPU and GPU time, resolution and the active frame limit. It starts hidden. Launch the Windows player with `-showFps` to start with it on and write an `FPS SUMMARY` line to the player log every five seconds.

The game matches your monitor's refresh rate by default. Open **F1** to switch between **VSync**, **60 FPS** and **No limit**. The choice resets when the game restarts. Launch with `-unlimitedFps` to start without a limit when measuring speed.

## Compare lighting and seasons

Press **F1** in Play mode or the Windows player. Pick a time preset or drag the slider to hold that light, then switch seasons. F1 or Escape closes the panel and returns mouse look. F2 pauses or resumes time independently of walking. It also ends the hold during camp setup. F3 adds an hour, F4 changes season, F5 jumps to noon.

Start in autumn at 16:00. Each day runs from 06:00 to 01:00 and takes 12 real minutes at 1×. Time then waits until you sleep in the tent. For testing, **Sleep to 06:00** skips to the next morning and changes the season instantly.

Open **F1 → Weather** to preview rain or snow, cloud cover and wind. Moving a slider switches to Manual. Select **Auto** and use **Next day** to compare season-weighted daily forecasts. Clear days stay dry. On cloudy days, winter can get snow and the other seasons can get rain.

**Ground fog** has its own override. Use **Fog auto** to restore occasional morning mist and especially clear dry days. Switch to Visual preview to compare the same day at different hours.

The outer folder is the Git repository. Keep Assets, Packages and ProjectSettings in the nested Unity project. Local builds and captures go under Artifacts/ by milestone.

## Resume in a new chat

Open the repository root in your agent and say: “Read AGENTS.md and Docs/STATUS.md, check the current branch, and continue from the current handoff.” If the client does not load repository instructions automatically, attach or point it to those files.

- [Idea sheet and roadmap](Docs/IDEAS.md)
- [Collectables](Docs/Collectables/README.md)
- [World and visual direction](Woodland-Prototype.md)
- [Development instructions](AGENTS.md)
- [Generation and testing](Docs/PIPELINE.md)
- [Current handoff and build](Docs/STATUS.md)
