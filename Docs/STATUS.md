# Vibey Forest · Current handoff

28 December 2026 · A second tidy-up is on World-dev. The laptop, upgrades, credits, drop-off places and inventory are gone. Finds only fill in the books, and each bug has a level. Waiting for the owner to play it.

## Start here

- **Where things stand.** Camp setup is done. Flying bugs, the first part of roadmap step 2, are in. See [flying bugs](#earlier-change--flying-bugs). A box with the time, season day and weather was added after them. See [the box](#earlier-change--time-season-and-weather-box). The owner then asked for [days from 6am to 1am](#earlier-change--days-from-6am-to-1am), and for [sleeping in the tent](#earlier-change--sleep-in-the-tent) to end them. [Bugs under stones](#earlier-change--bugs-under-stones) came next. The owner played them and saw none, so they were [made easier to see](#earlier-change--dirt-patches-and-clearer-bugs). Then the bugs appeared, but stopped later on. That was fixed by [refilling the stones](#earlier-change--stones-that-refill). [Bugs on trees](#earlier-change--bugs-on-trees) were merged into main. The [collection books](#earlier-change--collection-books) followed. The [specimen crate and research credits](#earlier-change--specimen-crate-and-research-credits) came next, and the owner said to leave them as they are. The [opening days and inventory bar](#earlier-change--opening-days-and-inventory-bar) followed. The owner played them and asked for [limits, held tools and a tool wheel](#earlier-change--limits-held-tools-and-the-tool-wheel). The owner said those are good enough for now and asked for [glowing cracks to dig up, and bones](#earlier-change--glowing-cracks-and-bones). After seeing them, the owner asked for [subtler cracks in the forest](#earlier-change--subtler-cracks-in-the-forest). Those were far too thin, so the owner asked for [very obvious cracks with light inside](#earlier-change--wide-cracks-lit-from-inside). The owner liked that style but wanted them [smaller, with a couple of points](#earlier-change--smaller-cracks-with-fewer-points). The owner said those work well and asked for a [tidy-up](#earlier-change--tidy-up-before-the-merge). That went well, but the owner felt things were moving too quickly and asked for a [second tidy-up](#latest-change--only-the-collection-books), which is the latest change.
- **Next action.** The owner plays the [second tidy-up](#latest-change--only-the-collection-books), then merges World-dev into `main`. After that, the focus is [more to collect](IDEAS.md#focus-right-now): new groups, items and ways to collect them. Ask which one first. Don't add or suggest upgrades, credits, an inventory or other progression. Choose sensible defaults instead of asking about numbers.
- **Branch.** Development happens on `World-dev`, and the owner merges and pushes through Fork. Don't rely on this file for what has been merged. Run `git status -sb` and `git log --oneline main..World-dev`. No output from the second command means `main` has everything.
- **Open the game.** Open the nested `VibeyForest/` project in Unity 6000.7.1f1, then [Woodland.unity](../VibeyForest/Assets/Woodland/Scenes/Woodland.unity), and start a fresh Play session. Controls are in the [README](../README.md).
- **Build and test.** Only when the owner asks. The owner playtests to save usage. When asked, follow the [Unity pipeline](PIPELINE.md). It covers building while the Editor is open.

## Gotchas

The working rules are in [AGENTS.md](../AGENTS.md#working-beside-the-open-editor). These are the current facts behind them.

- **Play state.** The owner often has Unity open and playing. Check before touching scripts or the scene, and never edit either during Play.
- **ProjectSettings.asset.** Saving the scene from the open Editor once rewrote this file with older settings. That sets `enableFrameTimingStats` to 0, which breaks the CPU and GPU times on F8. The committed value of 1 is correct. Don't commit Unity's version.
- **Footsteps error after a recompile during Play.** Known and not fixed. ForestWalker creates its footsteps in Awake, so a recompile clears them and movement logs an error every frame. Restarting Play clears it.
- **Test copy.** `Artifacts/CampSetup` is over 2 GB, ignored by Git and safe for the owner to delete. It holds the only copy of the scripts used to test camp setup, so later tests would need new ones. Agents shouldn't delete it.
- **Skipping the opening.** F1 has **Start ready**, which is remembered between runs. If the opening doesn't appear, check whether it is on. Finished steps are saved too, so use **F1 → Restart opening** to see it again.

## What is done

- **World.** Lake, trails and camp in a stepped pixel-texture style, with a day and night cycle, four seasons, daily weather and morning mist.
- **Movement.** Walk, sprint, jump, footsteps, and grabbing loose stones and the hanging lantern by weight.
- **Camp setup, roadmap step 1.** Boat start, the backpack, holding to unpack and build, objectives, compass, and the F1 skip, restart and start-ready options. [Details](#earlier-change--objectives-holding-and-compass)
- **Performance tools.** F8 readout, `-showFps` logging, and a frame limit with F1 buttons.

- **Flying bugs, part of roadmap step 2.** 20 bugs, spawn odds, click to catch and saved records. [Details](#earlier-change--flying-bugs)
- **Time, season and weather box.** Top left, always on. [Details](#earlier-change--time-season-and-weather-box)
- **Days from 6am to 1am.** [Details](#earlier-change--days-from-6am-to-1am)
- **Sleeping in the tent.** Fades to black and starts the next day. [Details](#earlier-change--sleep-in-the-tent)
- **Bugs under stones, part of roadmap step 2.** 18 stones to lift, on dirt patches, and 8 crawling bugs. [Details](#earlier-change--dirt-patches-and-clearer-bugs)
- **Bugs on trees, part of roadmap step 2.** 8 bugs that rest on trunks, on 8 of 30 trees each day. [Details](#earlier-change--bugs-on-trees)
- **Collection books.** The books on R, with tabs, turning pages and cards. [Details](#earlier-change--collection-books) Each bug has a [level](#latest-change--only-the-collection-books).
- **Opening days and the supply crate.** [Details](#earlier-change--opening-days-and-inventory-bar), without the laptop and inventory described there.
- **Automatic tools.** [Details](#earlier-change--tidy-up-before-the-merge)
- **Glowing cracks in the forest, digging and 20 bones, with their own book.** [Details](#earlier-change--glowing-cracks-and-bones)

Bugs and bones are the only finds, and there are no skills yet. The pickaxe has nothing to work on, so it never comes out yet. The collection log, opening progress, day number and start-ready option are remembered between runs.

## What is approved

- The camp setup prototype as a starting point: the boat start, backpack, holding to unpack and build, objectives and compass. The owner didn't comment on individual details such as hold times, wording or sizes, so treat those as adjustable.
- The stepped pixel-texture style, seasonal daily weather and current world layout. [Texture reference](Reference/ApprovedTrail.png)
- A fixed lamppost with a lantern swinging from its chain.
- The quieter footsteps and wider step spacing, for now.

## Open list

These come from earlier reviews. None is approved work, so ask before starting one.

- **Owner to judge by playing:** shimmer strength at dusk, preferred picture size (360p, 270p or 192p), left-click grab feel, rock markings while turning, and footstep volume.
- **Possible world work:** lighting and water polish, which the owner named as future directions. Foliage cards were deferred from the campsite study. Spring and summer look the most alike.
- **Small camp setup flaw:** some grass pokes through the boat.
- **Not measured:** frame time while walking, in heavy weather, in other seasons or on slower hardware.

## Last verification

- **Never checked in a Windows build or with `-checkWalk`:** the frame limit, the readout fix after a recompile, and all of camp setup. The build and check results below are from before those changes.
- **Camp setup** was checked by compiling in the open Editor, by scripted tests and still pictures in a separate copy, and by the owner playing it. The owner didn't report on specific cases. Still unconfirmed are uneven frame rates, Escape or focus loss partway through a hold, the F1 buttons at each stage, and the remembered start-ready option.
- **Frame limit** compiles, but there is no recorded test or owner feedback for its F1 buttons.
- On 27 December 2026 the Windows build with the framerate readout succeeded and its automated check passed with `WALK ERRORS 0` and exit code 0. The build of `ec4688b` before it passed too. The check covers both routes, sprint, jump, grabbing, weather, footsteps and the readout. It bypasses the keyboard and mouse, so it does not prove comfort or sound balance.
- Both were built from a separate project copy while the owner's Editor stayed open, using the [pipeline steps](PIPELINE.md#building-while-the-editor-is-open) as written. The first build took about three and a half minutes, including creating `Library`. The second took 25 seconds.
- **Frame time.** Standing at camp at 1920 x 1080 windowed with VSync off, two five-second samples gave 987 and 999 FPS, about 1.0 ms average, with slowest frames of 4.5 and 13.6 ms. CPU was about 0.5 ms and GPU 0.7 ms. The PC has an RTX 4070 Ti and an i7-13700K, and the Unity Editor was open. The run ended normally after about 18 seconds instead of the planned 30, probably because the window was closed.
- Windows logged a memory growth warning (`RADAR_PRE_LEAK_64`) for the player during the first automated check. That check creates many large screenshots, which may explain it. It was not investigated.
- The Camp, Trail30, Winter and HeavyRain captures were viewed and show the approved style. Two things for the owner to judge: the camp's movable rocks look perched on an edge, with the far one seeming to hover in some views, and heavy rain still shows blue sky and sunlit ground. Neither was investigated or changed.
- Links to `Artifacts/` below are local to the owner's PC and missing from a fresh clone. Recreate them with the pipeline.

## Latest change · Only the collection books

- **Owner request.** "I think I'm moving a little too quick. I'm not liking some of my own ideas." The laptop and upgrades "need to go", and so do the bone station and dropping off bugs: "Everything right now is purely a collection log feature. No dropping off, no credits. Just filling in a book." Also: "have each bug have their own level in the log. Catching more increases that level, that's it for now", and "Bones are found only once, dupes aren't possible". The reason: "I think it's important to flesh out the world and what we want to be collecting before we add any gameplay or upgrading stuff."
- **Removed.** The laptop, its page, every upgrade and the second supply crate. Credits, letters, the bug bin, the bone site and the box under the clock. The inventory, so Tab does nothing. The code, models and scene objects are deleted, not switched off. The last commit that has them is `3ffb60f`. The net's reach and the campfire are back to their normal size.
- **Bug levels.** Level 1 at the first catch, then 3, 6, 10, 15, 21, 28, 36, 45 and 55 catches for level 10. The card shows the level, a small bar and how many more are needed. The catch message says when a bug levels up. Old catches count, because the level comes from the saved number.
- **Bones.** Each crack gives a bone you're missing, picked evenly. There are never more cracks than bones left, and none once all 20 are found. Cards only say Found. Older saves with two of a bone show it as found.
- **Opening.** After the crate: catch a bug, then on day 2 catch 3 more and dig up a crack, then on day 3 look under 5 stones. The dig objective ticks itself off if there are no bones left. Older saves carry on, and retired objectives in them are ignored.
- **Old save files.** `inventory.json`, `upgrades.json` and `research.json` are no longer read. They are left alone.
- **Agent's choices, not confirmed by the owner.** The number of catches for each level, 10 as the highest, the card layout, the wording, and keeping one opening page a day.
- **Checked.** Compiled in the open Editor with no errors or warnings. **Forest → Install Opening Days** removed the old objects from the scene. No missing scripts. The only empty links are the finished colliders on three camp supplies, which are meant to be empty. Still one light.
- **Tested outside Play, in a project copy.** Every level step from 0 to 80 catches. Digging from 20 bones down to none 40 times, with no repeat and never too many cracks. Copies of the owner's own saves, which stay finished on day 8 with every bug and bone, and older saves stopped at retired objectives.
- **Pictures.** Camp from the side and above with nothing left behind, bug cards at several levels including the highest, both bone pages, and the F1 opening page. These came from the same project copy.
- **Not run.** Play, a build, `-checkWalk` and **Forest → Assemble**, which was updated to match.
- **Playtest.** Catch a few of the same bug, watch for the level-up message, then press R and look at its card. Dig up a crack and check the bone is a new one. Look round camp for anything left over. Press F1, choose **Restart opening** and see how the first three days feel without the laptop.
- **Next.** Fix anything the playtest finds, then the owner merges. Then ask what to collect next.

## Earlier change · Tidy-up before the merge

- **Owner request.** "Can we remove the testing rocks at spawn please. Let's also remove the functionality needed to manually swap tools. Players should by default, have nothing in their hands. Tools are used automatically, rocks -> pickaxe, bugs -> net etc... Let's also change up your inventory. I think limiting it will become too annoying later on. I think tab should bring up a minecraft, grid style inventory, also similar to animal crossing. R will be the new button to bring up collection logs. I also think we should have different deposit sites for each collection. Bug bin, bone site, stuff like that."
- **Test rocks.** The three granite rocks by the campfire are gone, with their dirt. The 18 loose stones that hide bugs are all still there, and 3 of those are around camp.
- **Tools.** The wheel, the tool panel and choosing a tool are gone. Clicking a bug brings out the net, and clicking a crack brings out the shovel, which waits about a second between digs. A catch now lands about a fifth of a second after the click, as the net arrives. It never misses. The pickaxe is mapped to rocks, but there are none to break and mining isn't approved.
- **Inventory.** Tab opens a grid of 9 by 4 cells that scrolls, with no limit. The bar at the bottom is gone.
- **Books.** R opens and closes them. Q still changes tabs inside.
- **Deposit sites.** The specimen crate is now the bug bin, in the same place. The bone site is new: a low tray with a blue cloth and a bone on a post, between the fire and the laptop. Each takes 6 a day of its own kind. One letter still covers everything, on the bug bin.
- **Upgrades.** The two pocket upgrades are gone. Anyone who owned them gets their 80 and 160 credits back the next time the game starts.
- **HUD.** The box under the clock shows only credits.
- **Opening.** The quests about packing are now about the bug bin, and bones no longer count for them. Existing opening saves carry on.
- **Agent's choices, not confirmed by the owner.** A full site no longer stops catching or digging, the 6 a day for each site, the bone site's look and place, one letter for both, the short delay on a catch, and the credits paid back.
- **Checked.** Compiled in the open Editor with no errors or warnings. **Forest → Install Deposit Sites** upgraded the scene. No missing scripts, and the only empty links are ones meant to be empty: the bone site has no letter, and three supplies have no finished collider. Still one light. Only the objects above changed in the scene.
- **Old saves.** Tested in memory, without writing any real save. A stacked inventory splits with nothing lost, a shared crate sorts into the two sites, and the pocket credits are paid back once.
- **Pictures.** Camp from the side and above, both sites up close, and the grid when empty, with 20 items and scrolled with 60. These came from a project copy. The bone site is clear of the fire, tent door, laptop, trail and unpacking spots.
- **Not run.** Play, a build, `-checkWalk` and **Forest → Assemble**. The tools coming out, the net's delay, the mouse wheel and dropping things off have not been tried in the game. WalkCheck no longer expects the rocks, but hasn't been run since.
- **Playtest.** Catch a bug and dig up a crack. Do the net and shovel feel quick enough? Press Tab, point at things and scroll. Press R for the books. Drop off bugs and bones, sleep, and read the letter.
- **Next.** Fix anything the playtest finds, then the owner merges. After that, confirm the next step.

## Earlier change · Smaller cracks with fewer points

- **Owner request.** "Those cracks are much better style wise, however lets tone down how actually big they are. It should be a couple points to the crack at most"
- **Size.** About half as big: 1 to 1.15 m from tip to tip, about 30 to 35 cm wide in the middle and 32 cm deep. They were about 2 m, 60 cm and 48 cm.
- **Points.** Four of the 5 shapes are one jagged split with 2 points. The other has 3. None of them fork.
- **Kept.** The depth, light, sparks, digging, closing, aiming and all 22 places are the same. The sparks rise from a narrower area and are drawn slightly bigger from far away, because the small crack relies on them more.
- **Checked.** Compiled in the open Editor with no errors or warnings. The installer replaced the old spots with the same 22 places. No empty links, bad materials or shader errors, and still one light in the scene.
- **Pictures.** Viewed through the 270p look in a project copy, from two sides, at noon and at night, in autumn and winter. At 2 m the crack is clear and you can see down into it. At 6 m it's small, with the sparks above it. At 10 m you mostly see the sparks, which are easy to spot at night and smaller at noon.
- **Not run.** Play, a build, `-checkWalk` and **Forest → Assemble**.
- **Playtest.** Press F1, choose **Refill all spots** and walk into the trees. Is the size right now? Can you still find them? Does aiming the shovel feel easy enough? Dig one up and watch the light grow and the crack close.
- **Next.** Tune it from the owner's playtest, then confirm the next step.

## Earlier change · Wide cracks lit from inside

- **Owner request.** "Those cracks aren't working. Let's do it this way. Do a very obvious crack in the floor. The subtly actually illuminate the hole. Right now it's way too thin." The owner's reference picture shows real openings with a wide jagged middle, pointed arms and walls you can see. They glow white-gold deep down and fade to dark brown at the edge, with untouched ground around them.
- **Look.** Each crack is now a hole you see down into, about 2 m from tip to tip and nearly half a metre deep. The middle is about 60 cm wide with 8 to 10 bent arms, and some arms split. There are 5 shapes. The light sits deep in the middle and the arms are dark earth. It pulses slowly, and a few square sparks drift up.
- **How.** The terrain isn't cut and its collider is unchanged, so you can walk across. [The pipeline](PIPELINE.md) explains how the hole is drawn. No Unity Light was added.
- **Place.** 22 places, down from 24, because a wide crack needs more room. They're at least 6 m apart and still 5 to 14 m from the trail, among the trees, and reachable by the same route check. They also stay off the brown ground patches that appear in spring, which looked like a dirt circle.
- **Digging.** Still three clicks. Each dig makes the light stronger. After the find pops out, the light dies and the crack closes, leaving nothing.
- **Agent's choices, not confirmed by the owner.** The size, colours, number of sparks, 22 places, and deeper orange sparks on winter days so they show against snow.
- **Checked.** Compiled in the open Editor with no errors. The installer replaced the old spots, with no empty links, bad materials or shader errors, and still one light in the scene.
- **Pictures.** Viewed through the 270p look in a project copy, from two sides, at noon and at night, in spring, autumn and winter. At 2 m it's very obvious and the depth looks right from both sides. At 6 m it's clear. At 10 m it's small but noticeable, mostly by its glow and sparks. At 15 m you mainly see the sparks, which are easy to spot at night and easy to miss at noon in autumn.
- **Not run.** Play, a build, `-checkWalk` and **Forest → Assemble**. The pulse, moving sparks, digging and closing have only been seen as stills.
- **Playtest.** Press F1, choose **Refill all spots** and walk into the trees. Is the crack obvious enough, and is the light right? Walk around one and across it. Does the depth hold up, with no flicker at the edge? Dig one up. Does the light grow, and does the crack close well?
- **Next.** Tune it from the owner's playtest, then confirm the next step.

## Earlier change · Subtler cracks in the forest

- **Owner request.** "I think the cracks shouldn't follow the path, they should be in the forest. Also they need to be much subtler. Only have small glowing cracks, not a dirt circle around it." The owner's reference picture shows a thin jagged crack that forks into long branches, glows warm gold in the middle and fades to dark hairlines, with the ground untouched right up to its edge.
- **Look.** The dirt patch is gone. Each spot is only a crack lying on the ground, about a metre long and 4 cm at its widest. There are 5 shapes, each turned a different way.
- **Place.** 24 places among the trees, 5 to 14 m from the trail, and away from camp and the beach. 6 have a crack each day, spread around the island.
- **Digging.** Still three clicks. A small hole opens and grows. The glow goes out as the find pops up, then the hole closes and nothing is left until the next refill.
- **Quest.** The day 2 objective now says to look among the trees, away from the path.
- **Agent's choices, not confirmed by the owner.** The size, the brightness, the number of places, and leaving nothing behind.
- **Checked.** Compiled in the open Editor with no errors or warnings, and the installer ran. 24 places, the closest pair 8.2 m apart, one Dig spots group, no empty links and the Console clean. To check that places can be reached, the installer spreads out from camp in half-metre squares where the player's own capsule fits between colliders and the ground isn't too steep, and only uses squares it gets to. Nobody has walked to them.
- **Pictures.** Four of the places were viewed through the 270p look in a project copy, in spring and autumn, at noon and at night. The cracks are clear at 2 m and faint at 4 m. At 6 m they're nearly invisible at noon and a small gold line at night. The three hole stages looked right as stills.
- **Not run.** Play, a build, `-checkWalk` and **Forest → Assemble**. The digging, the closing hole and aiming have not been tried in Play.
- **Playtest.** Press F1 and choose **Refill all spots** if needed, then walk into the trees. Are the cracks too hard to find, or still too obvious? Does aiming with the shovel feel right on the smaller shape? Does the hole close cleanly? Is every crack you find easy to walk up to?
- **Next.** Tune the size and glow from the owner's playtest, then confirm the next step.

## Earlier change · Glowing cracks and bones

- **Owner request.** "Let's add functionality to other tools. Similarly to the rocks we move for bugs, let's add subtle cracks in the ground that have slightly glowing cracks. These are diggable spots that can have a range of items. For now, let's add a new group. Bones. There should be sets of bones that eventually build an entire animal. Let's just do 2 animals for now, two groups, consisting of about 10 bones each."
- **Cracks.** 16 fixed places near the trail and camp, and 6 of them glow each day. They appear once the player has the tools. A new day, a new season, **Restart opening** or **F1 → Refill all spots** picks again.
- **Digging.** Needs the shovel. Three clicks, one dig for each swing. The hole grows, dirt flies up, and the third dig throws the find into the air. The spot then stays dug over. A crack always holds something.
- **Full bag or crate.** Blocks each dig with the reason under the dot. If the third dig finds no room, the find stays in the ground. A spot that refills halfway through a swing cancels the swing.
- **Dig table.** `Runtime/Digging/DigTable.cs` picks what kind of thing comes up. Only bones for now. Bones not found yet are 3 times as likely.
- **Bones.** 20, in [the bone guide](Collectables/Bones.md): 10 for a stag and 10 for a bear. Each takes one space, and they share the crate and its 6 a day with bugs. The contact pays 10 credits, or 30 for the first of each.
- **Bone book.** The second book on Tab. Each animal has a tab, a page where found bones are drawn in place on the skeleton, and its cards. It's called "Unknown animal" until the skull is found. Finishing one shows a message.
- **Opening.** Day 2 has a new objective, **Dig up a glowing crack**. An opening save that is already past day 2 counts it as done, so nobody is sent back. **Pack more bugs** is now **Pack more finds**, and bones count.
- **Testing help.** **F1 → Opening → Show all cards** shows every card and both full skeletons, without saving anything.
- **Agent's choices, not confirmed by the owner.** The two animals, all bone names and wording, 6 spots a day, three digs, the odds, the pay, and keeping the animal secret until its skull turns up.
- **Not built.** Anything else in the cracks, mining, and displaying a skeleton in the world.
- **Checked.** The open Editor (Unity 6000.7.1f1) compiled the scripts with no errors, and its Console showed no errors or warnings. **Forest → Install Dig Spots** was run. All 16 places were found, at least 3 m apart, and no link in the saved scene is empty. The odds, pay, mixed crate text, an older research save, the opening save rule, the book's pages and all 20 models were run on their own in the Editor, without touching the save files.
- **Pictures viewed.** Both finished skeletons and all 20 cards. A dig spot at each stage, close up, at noon and at night, in autumn and summer. The cracks can be seen from 10 m, but in autumn at noon they are small at that distance. These were rendered without the handheld filter.
- **Not run.** No Play session, build or `-checkWalk`. Digging, the flying dirt, the find box, the crate with bones and the bone book on screen haven't been tried in the game.
- **Playtest request.** Look for glowing cracks near camp, or press **F1 → Refill all spots** for new ones. Try one with empty hands, then hold Q and choose the shovel. Dig one up, then press Tab and click **Bones** under the book. Fill your bag and try another. Pack a bug and a bone together, sleep, and read the letter. Then turn on **F1 → Opening → Show all cards** and look at both skeletons.

## Earlier change · Limits, held tools and the tool wheel

- **Owner request.** After playing the opening: bugs must not stack, and a full inventory means no picking up and no letting go. Models for each tool, held, used and animated, with the correct tool needed for the job, chosen from a wheel. A daily limit on the deposit box, upgradeable later, and no picking up bugs when it's full.
- **Inventory.** One bug in each space. Stacks in an older save are split into separate spaces when it loads, so none are lost.
- **Full bag or crate.** The click does nothing, the bug stays, and nothing is recorded. A line under the dot says why. A blocked bug never gets in the way of clicking the crate or tent.
- **Crate limit.** 6 a day. Packing takes as many as fit and leaves the rest. It empties overnight. The box under the clock shows it, such as "Crate 3/6".
- **Tools.** Hold **Q** for the wheel: net, pickaxe, empty hands and shovel. The net sweeps, the pickaxe swings down and the shovel digs and lifts. The tool lowers while you carry something or sleep. The first supply crate puts the net in your hand.
- **Right tool.** Catching needs the net. Stones, camp jobs, the crates, tent and laptop work with anything, and those clicks don't swing the tool.
- **Agent's choices, not confirmed by the owner.** The limit of 6, the Q key, the wheel's order, swing speeds, model shapes and starting each run with empty hands. The longer net upgrade shows more of its handle.
- **Not built.** Mining, digging, and the upgrade for the crate limit. `ResearchLog.CrateSpaces` is the place to add it.
- **Checked.** The open Editor (Unity 6000.7.1f1) compiled the scripts with no errors, and its Console showed no errors or warnings. **Forest → Install Held Tools** was run, and every new link in the saved scene is filled in. Still pictures of each tool, at rest and partway through its swing, were rendered in the Editor and viewed. Splitting old stacks and the four wheel directions were run on their own in the Editor, without touching the save files.
- **Not run.** No Play session, build or `-checkWalk`. The wheel, the swings in motion, the limits and the prompts haven't been tried in the game.
- **Playtest request.** Press F1, choose **Opening**, then **Day 1, First bug, with tools**. Hold Q and try each tool. Try to catch a bug without the net. Catch three, then try a fourth. Pack six in a day, then try to catch another. Sleep and check that the crate is empty again.

## Earlier change · Opening days and inventory bar

- **Owner request.** Collecting is the goal and credits only assist. Wear the backpack instead of dragging it, build camp, rest, get basic tools from an airdrop, explore for three days with quests, then get a laptop for camp upgrades. Also a very simple inventory bar that starts with 3 spaces. The owner asked for the foundation only.
- **Backpack.** Hold to put it on, walk to camp, hold to put it down, hold to unpack. Pitching, building and hanging are unchanged.
- **First morning.** Sleeping on the arrival day starts day 1, so the arrival afternoon isn't counted.
- **Supply crate.** Falls by parachute onto the trail, 13 to 25 metres from camp. The compass points to it. The first holds a pickaxe, bug net and shovel. The second comes on the morning of day 4, once the quests are done, with the laptop.
- **Quests.** Day 1: catch a bug and pack it. Day 2: read the letter and catch 3. Day 3: look under 5 stones and pack 3. Unfinished quests carry over.
- **Inventory.** 3 spaces. Stacking and letting go of bugs were in this version and have since been removed. Bugs left in the old unlimited bag move into the crate.
- **Laptop.** Four one-off upgrades: longer net (60), extra pocket (80), another pocket (160) and bigger campfire (150), which makes rare or better bugs 1.5 times as likely.
- **Agent's choices, not confirmed by the owner.** The quests, upgrades, prices, laptop day and all positions. Tools don't use inventory spaces, catching needs the net, and progress is saved.
- **Not built.** Digging, mining, tool levels, events from upgrades, and quests after the laptop.
- **Checked.** The open Editor (Unity 6000.7.1f1) compiled the scripts with no errors, after one leftover line that set the old bag link was removed from `CrateSetup.cs`, and its Console showed no errors or warnings. **Forest → Install Opening Days** was then run, and the saved scene has the new objects, 12 landing spots and all of their links filled in.
- **Not run.** No Play session, build or `-checkWalk`. The new objects haven't been seen in the game.
- **Playtest request.** Press F1 and choose **Restart opening**, then play to the first supply crate. Use **F1 → Opening** to jump to the laptop, add credits and buy the bigger campfire.

## Earlier change · Specimen crate and research credits

- **Owner request.** "First let's implement the credit earning and deliveries each day." The owner agreed to a crate at camp, overnight study and a morning letter, and asked for levels to be thought about later.
- **Loop.** Each caught bug goes in the bag. Hold left click on the crate to pack everything. When the day changes the contact studies it, and a letter lies on the crate. Clicking it pays the credits.
- **Pay for the smallest of a kind.** Common 5, Uncommon 10, Rare 25, Legendary 75, Mythic 200. The biggest gets double. The first of each kind the contact studies gets three times as much.
- **Kept.** The collection log is separate and doesn't change when a bug is packed.
- **On screen.** A small box under the clock shows the bag and the credits.
- **Agent's choices, not confirmed by the owner.** All the numbers, the crate's place left of the tent, packing everything at once, credits paid on opening the letter, and the letter's wording. The contact has no name yet.
- **Not built.** Per-bug levels, a bag limit, skills, requests and a shop. They are on the [idea sheet](IDEAS.md#levels).
- **Checked.** The real saving, study and pay code was run outside Unity against small stand-ins. Packing, a night, an unread letter growing, restarting partway and paying only once all passed.
- **Compile check.** The open Editor (Unity 6000.7.1f1) compiled the scripts with no errors, and its Console showed no errors or warnings. **Forest → Install Specimen Crate** was then run, and the saved scene has the crate with all of its links filled in.
- **Not run.** No Play session, build or `-checkWalk`. The crate, the letter and the box haven't been seen in the game.
- **Playtest request.** Catch two or three bugs, pack them in the crate, sleep, and read the letter. Then check that the book still shows the same cards and sizes.

## Earlier change · Collection books

- **Owner request.** "Let's turn the Collection log into a set of books. Each group of collectables has its own book. Books have tabs for each type, like tree, flying and rocks. Pages are turnable, entries for each bug in the book are card-like. Hidden until found."
- **Book.** Bugs is the only book so far. A row under the open book lists every book, ready for more. Tabs are Flying, Rocks and Trees, each with its own count. Flying has a page per season.
- **Cards.** Six to a page. A found card has a picture, name, rarity, biggest, number caught and description. A hidden card is face down with a question mark. Ids and the save file didn't change.
- **Controls.** Tab now opens and closes the book instead of being held, so the mouse is free to click. A, D, the arrow keys or the page corners turn pages. Q or a click changes tab. Escape and the X close it too.
- **Agent's choices, not confirmed by the owner.** Tab as a toggle, hiding the rarity until found (the old page showed it), time carrying on while reading, and all colours and sizes.
- **Checked.** The real book code was run outside Unity against small stand-ins for Unity's classes. All 36 cards were made, and turning, tabs, corners, closing, reopening and F1 passed. Pictures drawn from it at 1920 x 1080 and 1024 x 576 showed the text fitting on the pages viewed.
- **Compile check.** Compiled in the open Unity 6000.7.1f1 Editor on 28 December with no errors, and the Console showed no warnings afterwards. **Forest → Update Bug Guide** was run and its output matches the committed `Bugs.md`.
- **Not run.** No Play session, build or `-checkWalk`. The book hasn't been seen in the game.
- **Playtest request.** Press **Tab**, turn pages with **D**, and click each tab. Close it, catch something new, and check that its card has turned over.

## Earlier change · Bugs on trees

- **Owner request.** "I think for now we need one more style of bug. One that can be found on trees. Simply have some static on trees is all we need. Add a new category of bug that simply rest on tree trunks. We can be done with bugs after this."
- **Bugs.** Seven-spot Ladybird, Hawthorn Shield Bug and Cardinal Beetle are common. Wasp Beetle and Merveille du Jour are uncommon, Red Underwing is rare, Purple Emperor is legendary and the glowing Lanternback Beetle is mythic. All turn up in any season, at any time and in any weather.
- **Where.** 30 trees near the trail have a fixed place on the bark, 1 to 1.7 m up. Each day 8 of them have a bug, one in each eighth of the trail. A new day, a new season, **Restart camp setup** or a new Play session picks again. A caught bug isn't replaced before then.
- **Log, F9 and F1.** On trees is the third page with Q. F9 includes them, on a nearby trunk if there is one. **Refill stones** is now **Refill bug spots** and does both.
- **Checked.** The Editor recompiled with no C# errors or warnings. The real code was run in the Editor without Play. All 30 places could be caught from in front, from 40 degrees to each side and from 2.8 m away, and none through the trunk. Over 400 days there were always 8 bugs on 8 different trees. 200,000 flying rolls and 200,000 stone rolls matched the version before this one. All 36 ids are different and the old 28 are unchanged. Pictures at the game's 270p size, without the handheld filter, show every bug clearly in autumn, winter and at night, though the Wasp Beetle and Shield Bug are dim on dark pine at night. The scene only gained the Tree bugs object.
- **Not run.** No Play session, build or `-checkWalk`. Catching with a real click, the new log page and F1 button on screen are untested.
- **Console.** The check left "Destroy may not be called from edit mode" errors in the owner's Console. They came from the check, not the game.
- **Playtest request.** Walk the trail and look at the trunks facing it. Catch one, then hold **Tab** and press **Q** twice.

## Earlier change · Stones that refill

- **Owner feedback.** "So I did have the bugs appearing in the first play, but after a couple days and when I swapped to winter, and restarted I couldn't get them to spawn. I was testing a lot of rocks over and over and non were spawning."
- **Cause.** Each stone is checked once a day, and only a new day refilled them. Changing season with F4 or F1, and **Restart camp setup**, keep the same day, so checked stones stayed used up. Lifting one again did nothing and said nothing. Winter itself doesn't stop these bugs.
- **Evidence.** The real code was run in the Editor without Play. Before the fix, 21 lifts after F4 to winter, after Restart camp setup, or of the same stones again gave 0 rolls. The owner's Console lines show three Play sessions. The first had 13 rolls and 4 bugs, all of them caught, ending with 8 empty stones in a row. The second had 3 rolls, all empty. The third had none.
- **Not proven.** Which restart the owner meant, and whether any stones were lifted in the third session. A new Play session always refilled the stones, so its 3 empty ones look like bad luck. The log doesn't record repeated lifts.
- **Fix.** Stones refill on a new day, a new season, **Restart camp setup** and a new Play session. Still 30%, and one check per stone per day.
- **Notes on screen.** "Nothing under this one" and "Already checked today" show as one small line for two seconds.
- **F1.** **Refill stones** is new, for testing. **Start with camp ready** is now called **Start ready**, to make room.
- **Also fixed.** The Moonstone Woodlouse left early if 6am came while it was out. Bugs from under stones now always stay their 40 seconds, unless caught or left far behind.
- **Checked.** The Editor recompiled with no C# errors or warnings. The same sequence after the fix gave 21 rolls from 21 stones after every refill, including winter, paused, 1am and Restart camp setup, and 0 when repeated on the same day. In all four seasons, at five times of day, no under-stone bug was sent away by the hour, day or season.
- **Not run.** No Play session, build or `-checkWalk`. The notes and the F1 button haven't been seen on screen, and the 40 second timer wasn't run in real time.
- **Playtest request.** Lift some stones, press F4, and lift the same ones again. Then try **F1 → Refill stones**.

## Earlier change · Dirt patches and clearer bugs

Correction: being hard to see was only part of the problem. The missing refills described above also stopped bugs appearing. The check described here only covered fresh stones.


- **Owner feedback.** "Sleeping works well, however I'm not seeing any bugs under the rocks. I've moved about 20 and seen nothing. Can you place a patch of dirt under these rocks so we can see where they should be spawning?"
- **Cause.** The bugs were almost certainly there but too hard to see. Without Play, the real code grabbed all 18 stones, and 3,600 lifts gave 3,600 rolls and 1,039 bugs (28.9%). In a test picture at the game's 270p size, most were dark smudges a few pixels tall. They were drawn 8 to 18 cm long and partly sunk into the ground, and they crawl away behind the stone in your hand. Nothing said one had appeared. The owner's own session had ended, so this wasn't seen happening live.
- **Clearer bugs.** They are drawn 21 to 40 cm long, stand on the ground and have lighter colours. Sizes in the log are unchanged. A message now says when a stone was hiding something.
- **Dirt.** Every stone sits on a ragged patch of dark earth that stays put when the stone moves. It shows in every season, including snow. Bugs come out of the middle.
- **Stones.** The 18 stones moved to new spots clear of grass. The three campfire rocks look the same, so they now hide bugs too, which makes 21. The chance is still 30%.
- **Editor log.** Each lift writes one line to the Console, such as "Stone: nothing" or "Stone: Pill Woodlouse". It isn't in builds.
- **Checked.** The open Unity 6000.7.1f1 Editor recompiled with no C# errors or warnings. The same check on the new version grabbed all 21 stones, and 420 lifts gave 420 rolls and 118 bugs (28.1%). Pictures rendered in the Editor show the bugs clearly on the dirt in autumn and winter. In the scene, only the stones and the three campfire rocks changed.
- **Not run.** No Play session, build or `-checkWalk`. The pictures don't include the handheld filter. Crawling, catching and the message are untested in the game.
- **Playtest request.** Move stones around camp and watch the dirt. When the message appears, let go and click the bug. If nothing shows up, check the Console for the "Stone:" lines.

## Earlier change · Bugs under stones

The first version. The owner saw no bugs in it, so their size and colours, the stone positions and the campfire rocks changed as described above.


- **Owner request.** "Yes please, let's start on the stones. These should still be bugs, but these don't fly, and pretty slow. Don't make every rock produce a bug, only a small percentage to start, like 30%"
- **Stones.** 18 loose stones of 2.5 to 6 kg: 15 around the trail loop and 3 around camp. They stay fixed in the ground until grabbed, so nothing else knocks them loose. The three campfire rocks are unchanged and never hide bugs.
- **Finding.** The first time a stone is lifted half a metre from its spot, there's a 30% chance of a bug. Each stone is checked once a day. A new day puts every stone back. One in the player's hand waits until it's released.
- **Bugs.** Common Woodlouse, Pill Woodlouse and Snake Millipede are common. Stone Centipede and Devil's Coach Horse are uncommon. Violet Ground Beetle is rare, Blue Ground Beetle is legendary and Moonstone Woodlouse is mythic and only out from 19:00. They turn up in every season. [Bug guide](Collectables/Bugs.md)
- **Movement.** They crawl at 0.15 to 0.5 m/s, starting away from the stone, with short rests. They turn back at trees, big rocks and the lake, and burrow after 40 seconds.
- **Log.** Hold Tab and press Q to switch pages. Each page has its own count. Saved finds are kept.
- **Code.** `StoneField.cs` and `LooseStone.cs` handle the stones, and `StoneSetup.cs` places them through **Forest → Install Stones**. The crawling bugs use the same BugBook, BugSpawner and BugCatcher as the flying ones. Their `home` keeps the two sets of odds apart.
- **Agent's choices, not confirmed by the owner.** The number and places of stones, the species and all numbers except 30%. Crawling bugs are drawn at six times life size, twice as large as flying ones, so they can be seen in the grass. Nothing is shown when a stone is empty.
- **Checked.** The open Unity 6000.7.1f1 Editor recompiled with no C# errors or warnings. Installing the stones only added lines to the scene, with every reference set. All 18 stones are at least 1.6 m from the middle of the path, 3 m apart and above the water. Run outside Unity on the compiled code: 200,000 flying rolls gave the same bug before and after this change, and 600,000 stone rolls always found a bug. The 28 ids are unique and the old 20 are unchanged.
- **Not run.** No Play session, build or `-checkWalk`. How the stones and bugs look, how lifting feels, crawling on slopes, catching at ground level and the new log page are all untested.
- **Playtest request.** Press F9 past the 20 flying bugs to see the crawling ones. Then lift stones around camp and along the trail, let go, and catch what comes out. Hold Tab and press Q. Sleep and check that the stones are back. To find bugs faster while testing, raise **Bug Chance** on Loose stones, and don't save the scene.

## Earlier change · Sleep in the tent

- **Owner request.** "Instead of swapping to morning at 1am, pause time and mention you should get some sleep. Interacting with the tent should fade to black, then a new day"
- **At 1am.** Time stops, the box says **Bedtime**, and "It's late. You should get some sleep." shows for eight seconds. This is separate from pausing with F2. The reminder shows once each night.
- **Sleeping.** Once camp is ready, aim at the tent and hold left click. The screen fades to black, the next day starts at 06:00 while it's fully black, and then it fades back in. The code is in `TentSleep.cs`. ForestPreview creates it, so the scene didn't change.
- **Control during the fade.** `ForestWalker.asleep` stops walking, looking, grabbing and catching, and the F1 to F5 keys are ignored. Escape and clicking to recapture the cursor still work. Control returns when the fade ends or if TentSleep is switched off.
- **Agent's choices, not confirmed by the owner.** Sleeping works at any hour once camp is ready. The hold is one second, each fade is one second and the black lasts 0.7 seconds. The season stays the same, and the player stays where they are. If time was paused with F2 it stays paused.
- **Known limit.** If the player hangs the lantern but hasn't finished the tent and fire by 1am, they have to finish them before they can sleep.
- **Checked.** The open Unity 6000.7.1f1 Editor recompiled the scripts after the edits, and its log shows the build succeeded with no C# errors or warnings. Ten clock checks on that compiled code, run outside Unity, passed. They covered stopping at 1am, **F3** not going past it, starting the next day in the same season, sleeping in the daytime and at midnight, and 400 days in a row. Everything on screen, the tent hold and the control block only compiled.
- **Not run.** No Play session, build or `-checkWalk`. The fade, the hold, the reminder and getting control back are untested in the game. The WalkCheck tests were updated but not run.
- **Playtest request.** Use **12x** in F1 to reach 1am. Check the reminder and Bedtime, then hold left click on the tent. Check that you can move again afterwards, that the day goes up and the season stays. Try letting go early, sleeping in the daytime, and pressing Escape during the fade.

## Earlier change · Days from 6am to 1am

At 1am time now stops until the player sleeps, as described above. The rest still applies.


- **Owner request.** "The clock doesn't seem to go past 7pm. Can we make the days go from 6am - 1am"
- **Why it stopped at 7pm.** Not confirmed. Play had already ended when this was checked, so the live clock couldn't be read. Nothing in the code stops the clock at 19:00, the saved scene has time running at normal speed, and the Editor log shows no script errors from the last Play session. The likely cause is that time was paused. Dragging the F1 time slider, picking an F1 time preset and pressing F2 all pause it, and the box didn't show that.
- **What changed.** A day runs from 06:00 to 01:00, then jumps to 06:00 the next day in the same season. The day number changes at 06:00 instead of midnight. The F1 slider covers the same hours, and sleeping wakes at 06:00. The box says **Paused** when time is stopped by F1 or F2. The rules are `DayStart` and `DayEnd` in `ForestTime.cs`.
- **Agent's choices, not confirmed by the owner.** A day still takes 12 real minutes, so each hour is a little longer than before. 1am jumps straight to 6am with no fade, and the player stays where they are. The evening's weather holds past midnight.
- **Bugs.** Their hours in `BugBook.cs` are unchanged. Hours between 1am and 6am never happen now, so the Dawnglass Mayfly (4 to 9) only has 6 to 9.
- **Checked.** The open Unity 6000.7.1f1 Editor recompiled the scripts after the edits, and its log shows the build succeeded with no C# errors or warnings. Ten clock checks on that compiled code, run outside Unity, passed. They covered running past 19:00, midnight keeping the day, 1am becoming 6am the next day, a five day skip, clock speed, **F3**, **Next day** and sleeping after midnight. The weather rule, slider and Paused label only compiled.
- **Not run.** No Play session, build or `-checkWalk`. The WalkCheck tests were updated for the new day but not run.
- **Playtest request.** Let time run past 7pm and midnight to 1am, and check that it becomes 06:00 the next day. Press F2 and check that the box says Paused. If the clock sticks again without saying Paused, stay in Play and tell the agent.

## Earlier change · Time, season and weather box

- **Owner request.** Show the time of day, the day in the season and the current weather on screen.
- **What it does.** A small box in the top left has the time in ten minute steps, the part of the day, the season and its day, the weather in words and a pixel weather icon. It hides while F1 is open, because that panel uses the same corner and shows the same details. The code is in `WorldHud.cs`. ForestPreview creates it, so the scene didn't change.
- **Day of the season.** `ForestTime.DayOfSeason` starts again at 1 whenever the season changes. Sleeping in the tent now adds a day and keeps the season. **Next day** in F1 does too. How long a season lasts is still an open question in the [idea sheet](IDEAS.md).
- **Agent's choices, not confirmed by the owner.** The corner, 24-hour time, ten minute steps, wording and icons. Cloud, mist and wind use the same limits as the bugs.
- **Checked.** The open Unity 6000.7.1f1 Editor recompiled the scripts after they were added, and its log shows the build succeeded with no C# errors or warnings. The icons and layout were drawn as a flat picture outside Unity.
- **Not run.** No Play session, build or `-checkWalk`. How the box looks over the forest is untested.
- **Playtest request.** Watch the time move once the lantern is hung. In F1 → Weather, try rain, cloud and fog, closing F1 each time to see the box. Use **Next day**, then change season, and check the day count goes up and then back to 1.

## Earlier change · Flying bugs

- **Owner request.** About 20 flying bugs, five per season, with weighted spawns, common to mythic rarities, conditions, and different speeds and sizes. It should be easy to add more, with a log of the biggest finds and a neat reference for every group of collectables.
- **What it does.** Each season has one bug of each rarity. A roll every six seconds picks a bug by rarity, season, time, weather and distance from the lake. Bugs of one rarity share its chance, so adding more commons doesn't make mythics harder to find. Every bug gets its own size. [Bug guide](Collectables/Bugs.md) · [Collectables](Collectables/README.md)
- **Agent's choices, not confirmed by the owner.** Click to catch, the plain log page on Tab, saving to a file, bugs drawn at three times life size, the F9 test key, and all names and numbers.
- **Checked.** The spawn rules were run outside Unity for 20,000 forecast days per season. Every bug could appear, hours and seasons were respected, and a mythic alone at its hour came up 0.4% of the time as intended. The bug shapes were drawn flat to check colours and wing direction. In the open Unity Editor the scripts compiled with no C# errors or warnings, and **Forest → Install Bugs** added only the Bugs object to the scene, with every reference set. **Forest → Update Bug Guide** wrote the same guide as the draft.
- **Not run.** No Play session, build or `-checkWalk`. How bugs look in the forest, how they fly, how catching feels, and whether saving works in the game are all untested.
- **Playtest request.** Press F9 a few times to see each bug. Then catch some without F9, hold Tab, restart Play and check the log is still there. Try each season and a night in F1.

## Earlier change · Objectives, holding and compass

- **Owner feedback.** The backpack version is great progress. The owner asked for a little more depth: an objective box, flavour text, holding to unpack and build, and a mini compass for certain objectives.
- **Objective box.** Top right, one page at a time: find a spot for camp, unpack, then the tent, fire and lantern together. Finished objectives are struck out, the page holds for 1.6 seconds, then the next one appears. It replaces the hint text and moves below the F8 readout. "Camp is ready" still appears at the end.
- **Holding.** The bag, tent and firewood settle at their outline and wait. Aim and hold left click for 2, 3 and 2.5 seconds. Progress stays if the player lets go or looks away, and it needs a fresh press, so dragging can't run into it. The item shakes and the tent rises. The tent only becomes solid when finished. The lantern hangs instantly.
- **Compass.** Top centre, only for "Find a spot for camp". The tent marker stops at the nearer end when camp is out of view. It hides while F1 is open, because the panel can reach it in a narrow window.
- **Owner feedback on this version.** "Yep, perfect prototyping start."
- **Checked.** The scripts compile without errors in the open Editor, and its scene was upgraded through the menu. Tested in a separate project copy with an Editor script that calls the real setup, grab and hold code. Skip and restart passed from nine stages, including partway through a hold. Fresh press, kept progress, cancelling, the objective order, compass direction and distance, the clock hold and starting with camp ready passed. The eight simulated drags still reached camp. Still pictures at 800 x 600, 1024 x 768, 1280 x 720 and 1920 x 1080 showed no overlaps. F1 and F8 were open together in the first three sizes.
- **Not run by the agent.** No Play session, build or `-checkWalk`. See [Last verification](#last-verification) for what is still unconfirmed.

## Earlier change · One backpack for camp setup

The owner played this version and called it great progress. The bag now waits to be unpacked, as described above.

- **Owner feedback.** The first camp setup plays well and is a great start. Instead of dragging each part up the hill, the owner wants one bag to drag to camp and unpack there.
- **What it does.** One 18 kg backpack starts beside the boat. At its outline in the clearing it unpacks into the tent, lantern and firewood, and their outlines appear. The flattened bag stays as scenery with no collider. The clock hold, "Camp is ready", F1 buttons, `-skipCamp` and `-checkWalk` start work as before.
- **Dragging.** The bag slides along the ground and pulls harder when it falls behind. It passes through the player, and sprinting is off while holding it. Rocks and the hanging lantern keep their grab settings.
- **Positions (X, Z).** Backpack start (23.0, 54.6), backpack outline (0.8, 0.4). The five unpack spots are around the outline, and spots near the player are skipped.
- **Checked.** The scripts compile without errors in the open Editor. The saved scene was tested in a separate project copy with an Editor script that calls the real grab, movement and setup code. Eight simulated drags at walking speed reached camp with no drops or stalls: both trail directions and the open ground, looking level, ahead and down. The bag stayed put when released on slopes up to 15 degrees. Skip and restart worked packed, unpacked and partly placed. Unpacked items came to rest apart, and never overlapped the player from 96 positions around the bag.
- **Not run at the time.** No Play session, build or `-checkWalk`. Mouse feel, uneven frame rates, messages and the F1 buttons in play are untested.

## Earlier change · Camp setup prototype

The owner has played this version. Its three loose supplies are replaced by the backpack above.

- **What it does.** The player starts on the shore beside a rowing boat. A tent (8 kg), lantern (2.4 kg) and firewood (5 kg) snap into outlines in the clearing, in any order. A short line of text says to carry them up, and "Camp is ready" appears at the end. Time holds at 16:00 until the lantern is hung.
- **Debug.** F1 has **Skip camp setup**, **Restart camp setup** and **Start with camp ready**, which is remembered. `-skipCamp` works in a build. Details are in the [README](../README.md#set-up-camp) and [pipeline](PIPELINE.md#camp-setup).
- **Positions (X, Z).** Shore start (24.5, 56.3), boat (21.9, 56.2), tent (-3.2, 3.8), lantern (0.0, 2.7), fire (2.9, 1.5). Camp start is unchanged at (-1, -2).
- **Checked.** The scripts and shaders compile without errors in the open Editor. The saved scene was reopened in a separate project copy. References, starting states and ground heights were right, and nothing blocks the spawn, supplies or the step onto the trail. Placing, returning from the lake, stepping the player out of the tent, the clock hold, skip and restart passed when called from an Editor script. Still pictures of the shore and camp looked right.
- **Not run at the time.** No Play session, build or `-checkWalk`. Carrying with the mouse, how the supplies settle and handle on the hill, the F1 buttons, messages, the remembered toggle and the moving flames are untested in play.
- **Known limits.** Some grass pokes through the boat. Placing the tent while standing on its spot moves the player out in front. Nothing is saved, so camp starts again each run unless the toggle is on.

## Earlier change · Frame limit

- The owner asked for a limit. The game now starts with VSync in a build, and at the monitor's refresh rate in the Editor. F1 has buttons for VSync, 60 FPS and No limit, plus the readout toggle. The choice resets on restart.
- `-unlimitedFps` starts without a limit for measuring. `-checkWalk` is always unlimited. The F8 readout shows the active limit.
- The scripts compile without errors or warnings using Unity's bundled C# compiler. The limit has not been built or run.
- **Fixed after owner feedback.** The readout stuck on "Measuring..." because Unity recompiled the scripts during a Play session. That cleared the readout's link to the frame limit, so every refresh failed with a null error in Editor.log. ForestPreview now restores the link in OnEnable, which Unity calls again after a recompile. The limit returns to its default at that point.
- **Known issue, not fixed.** A recompile during Play also clears ForestWalker's footsteps, which logs an error every frame until Play restarts. This happened before the readout was added. Restarting Play clears it.
- **Playtest request.** Start a fresh Play session and press F8. FPS should sit near the monitor's refresh rate. Open F1, try each limit and check the readout follows. Check the taller F1 panel still fits the window.

## Earlier change · Framerate readout

- F8 shows average FPS, average and slowest frame time over the last second, CPU and GPU time, resolution and VSync. It is hidden by default. `-showFps` starts with it on and logs a summary every five seconds. No visuals or quality settings changed.
- Captures at 1280 x 720 show the readout is legible and clear of the F1 panel and centre dot. The F8 key itself was not pressed in testing, because the automated check bypasses the keyboard.
- [Windows build](../Artifacts/Verify/Artifacts/08/Framerate/20261227-182857/Vibey%20Forest.exe) · [Readout capture](../Artifacts/Verify/Artifacts/08/Framerate/20261227-182857/Readout.png)
- **Playtest request.** Press F8, then walk the full loop. Note the lowest FPS and any visible stutter, and where it happened. Try heavy rain from F1 → Weather as well.

## Earlier change · Softer footsteps

- Owner feedback was that the previous clips were too crunchy and drum-like, and steps arrived too often. The new dirt scuffs and snow brushes use filtered friction sounds with a gradual attack. Playback and the landing cue are quieter.
- Step distance is 1.42 m walking and 1.80 m sprinting, up from 0.87 m and 1.09 m. At full speed this is about 0.47 seconds between walking steps and 0.38 between sprinting steps. Movement speed and jump remain the same.
- [Updated Windows build](../Artifacts/07/MovementAudio/SoftSteps/20261227-180336/Vibey%20Forest.exe) · [Woodland scene](../VibeyForest/Assets/Woodland/Scenes/Woodland.unity). Move with WASD, sprint with Shift and jump with Space. Use F1 to compare winter with the other seasons. Start a fresh Play session to load the updated clips.
- The [automated build check](../Artifacts/07/MovementAudio/SoftSteps/20261227-180336/walk.log) passed both walking routes, sprint, jump, grab, clip selection, and checks for silence at the previous shorter step distances. A low-band sample estimate also showed less bass in both first takes. In-game loudness and cadence remain for manual review.

---
## Archived movement and footsteps review

27 December 2026 · Camp movement quality-of-life pass on World-dev.

- [Woodland scene](../VibeyForest/Assets/Woodland/Scenes/Woodland.unity) · [Windows review build](../Artifacts/07/MovementAudio/20261227-175839/Vibey%20Forest.exe). WASD and mouse remain the basic controls. Tap **Space** for a short jump and hold either **Shift** to sprint. Hold left click to grab and release to let go.
- Sprint is 4.8 m/s against 3 m/s walking. The jump targets roughly 0.4 m and requires ground contact. No forced camera bob or sprint field-of-view change.
- Five variations each for dirt and snow. Direction and actual ground travel pace the footsteps. Winter chooses snow and the other seasons choose dirt. A short landing sound plays after a jump. Step mixing and the choice to vary by season rather than individual terrain patches are provisional. [Audio regeneration](PIPELINE.md#movement-and-footsteps)
- The isolated Windows build passed both routes, grab checks, movement and sound selection. In the [test log](../Artifacts/07/MovementAudio/20261227-175839/walk.log), the character walked 1.20 m, sprinted 1.92 m over the same interval, and jumped 0.44 m. The test verifies clip selection and bypasses device keys. The original Unity Play session was left running.
- For review, sprint a few steps from camp, jump and land, then switch to Winter in F1 and listen for the crunch. Restart Play to use the updated controller and sounds. First-hand key feel and the mix still need a manual playtest.

---
## Archived hanging lantern and grab review

27 December 2026 · Camp physics follow-up on World-dev.

- [Woodland scene](../VibeyForest/Assets/Woodland/Scenes/Woodland.unity) · [Windows review build](../Artifacts/07/HangingLantern/20261227-174800/Vibey%20Forest.exe). WASD and mouse to move. The centre dot stays visible in Play. A hand and the weight appear below when a movable object is in reach. Hold **left mouse** to grab and release to drop. After Escape, the first click recaptures the cursor.
- The fixed post holds a 2.4 kg lantern on a short chain. The joint limits its swing and keeps the pivot attached when released. Its glow follows the lantern. The three rocks remain 3, 9 and 28 kg.
- The previous live preview had zero movable bodies and no grabber because it was running a stale copy of the scene. Reloaded the saved scene and verified four movable bodies in Unity. [Editor capture of dot, hand and 2.4 kg label](../Artifacts/07/HangingLantern/EditorHover.png). The capture predates the input change and depicts the same crosshair layout.
- Rock details were projected in world space. Moving props now project markings in object space so they follow translation and rotation. Lighting still responds to the object's world orientation. The terrain continues to use world-space patterns.
- The [latest standalone test](../Artifacts/07/HangingLantern/20261227-174800/walk.log) passed both routes and checked target acquisition, weight, release, lantern pivot and glow, and local mapping on all four props. The computer-use check of the final left-click change was stopped with Escape. Hand-test left-click and watch the rock markings during rotation.
- Reopen or restart Play if an older scene is still showing. If Unity prompts about the external scene edit, choose Reload when the scene has no unsaved changes. See the [pipeline](PIPELINE.md) to rebuild.

---
## Archived first camp physics review

27 December 2026 · First grab-and-move review on World-dev.

- [Woodland scene](../VibeyForest/Assets/Woodland/Scenes/Woodland.unity) · [Windows review build](../Artifacts/07/20261227-173615/Vibey%20Forest.exe). WASD and mouse to move and look. Aim the centre dot at a nearby movable object. When the hand appears, hold **middle mouse** to grab. Walk or look to pull it and release the button to let go. Escape, opening the preview menu and losing window focus also release the grab.
- Camp has 3 kg, 9 kg and 28 kg granite rocks. The 18 kg lamppost has a physical base and lantern colliders. The light follows it after it moves or tips. Grab force is limited and heavy props receive less upward support, so the bigger pieces drag while lighter rocks lift.
- A targeted scene upgrade split the baked lamppost out of the campsite mesh and added the grab component and props. Terrain, route and other scenery remain in place. Restart Play to reset prop positions. The [pipeline](PIPELINE.md) documents the scene upgrade and rebuild.
- [Camp before moving objects](../Artifacts/07/20261227-173615/Camp.png) · [Camp after the physics test](../Artifacts/07/20261227-173615/CampProps.png). The initial build barely moved the heavy rock. After tuning the pull budget, the final [walk log](../Artifacts/07/20261227-173615/walk.log) reported zero errors. In the scripted pull the 3 kg rock lifted about 2.1 m, the 28 kg rock moved about 0.25 m and stayed low, and the post moved and tipped with its glow.
- Verified the Windows build, both walks, ray targets, force, release, relative lift and lantern anchor. The automated test called the shared grab methods and bypassed mouse input. The main Editor Play session was left alone. If Unity prompts about the external scene edit, leave Play and open the saved scene again.
- Review by moving the small rock, then dragging the large one and tipping the post near dusk. Judge reach, button comfort and whether the weight difference matches the intended feel.

---
## Archived visibility and morning mist review

27 December 2026 · Visibility review on World-dev.

- [Woodland scene](../VibeyForest/Assets/Woodland/Scenes/Woodland.unity) · [Windows review build](../Artifacts/06/Visibility/20261227-171921/Vibey%20Forest.exe). WASD and mouse to walk. In **F1 → Weather**, adjust **Ground fog** to compare densities or select **Fog auto** to restore the daily visibility roll. The control is independent of the weather forecast.
- Rain, snowfall, clouds and wind keep their daily amounts while visibility can change with the time of day. Mist favours calm mornings, peaks around 06:40, and lifts by late morning. Autumn and spring have more mist than summer. Automatic mist mornings cannot occur consecutively within a season. Most days use regular visibility, and a few dry days reveal more of the far shoreline.
- A height-weighted shader keeps mist stronger around the lake and low land. The nearby trail retains its contrast, and the handheld texture treatment remains active. [07:00 with mist](../Artifacts/06/Visibility/20261227-171921/MorningMist.png) · [07:00 without mist](../Artifacts/06/Visibility/20261227-171921/MorningMistOff.png) · [Exceptionally clear noon](../Artifacts/06/Visibility/20261227-171921/CrispLake.png).
- The isolated Windows build and [route checks](../Artifacts/06/Visibility/20261227-171921/walk.log) passed. Across 1,024 sample days per season, mist occurred on 30 summer, 53 spring, 60 autumn and 32 winter mornings. Denser mist occurred on about 1–2% of days per season and was gone by noon in every sample. Checks also verified that a fog override leaves the weather amounts alone. The comparison captures use controlled visibility values.
- Review the walk from camp to the lake around 07:00 and then scrub toward noon. Check how much the far view opens up while the nearby path stays legible. Manual comfort and menu input remain for owner playtest. Local outputs can be reproduced using the [Unity pipeline](PIPELINE.md).

---
## Archived daily forecast review

27 December 2026 · Daily weather review on World-dev.

- [Woodland scene](../VibeyForest/Assets/Woodland/Scenes/Woodland.unity) · [Windows review build](../Artifacts/06/Daily/20261227-170830/Vibey%20Forest.exe). Walk with WASD and mouse. In **F1 → Weather**, select Auto and press **Next day** to sample the next forecast at the same hour and season. The per-run seed is picked on Play, and time scrubbing within one day preserves the forecast.
- Auto rolls a clear, cloudy or overcast sky first. Only cloudy and overcast days can get precipitation. Some cloudy days stay dry, and overcast days are more likely to get stronger precipitation. Each season has its own weights. In the fixed-seed test over 240 days per season, summer had 158 clear days and 30 wet days. Autumn had 57 clear days and 110 wet days.
- Manual sliders retain a 55% minimum for falling precipitation. Raising rain or snow raises cloud cover to the minimum if needed. Lowering cover suppresses precipitation. Winter precipitation is snow. Day preview holds the season, and the sleep preview still advances it.
- Wind adds small drifting streaks alongside foliage sway. Shader puddles form on flatter terrain, grow with rain intensity and recede during dry weather. Winter clears the pools. The puddles are visual and have no effect on movement or collision.
- [Light rain](../Artifacts/06/Daily/20261227-170830/LightRain.png) · [Heavy rain and larger puddles](../Artifacts/06/Daily/20261227-170830/HeavyRain.png) · [Strong wind](../Artifacts/06/Daily/20261227-170830/HighWind.png).
- The isolated Windows build passed. The [walk log](../Artifacts/06/Daily/20261227-170830/walk.log) shows zero errors, covering forecast stability, seasonal and manual cloud gates, wind particle counts, puddle growth, the two walk directions and existing regression checks. Menu controls and effect feel still need a manual walk. Local outputs can be reproduced using the [Unity pipeline](PIPELINE.md).
- Review the variety of Auto days, then compare drizzle and heavy rain while looking down near the campsite. Check whether the gust streaks feel natural while walking.

---
## Archived atmospheric weather review

27 December 2026 · First rain, snowfall, moving clouds and wind pass on World-dev.

- [Woodland scene](../VibeyForest/Assets/Woodland/Scenes/Woodland.unity) · [Windows review build](../Artifacts/06/20261227-165947/Vibey%20Forest.exe). WASD and mouse to walk. Open **F1 → Weather** for independent precipitation, cloud cover and wind sliders. Auto is the default. Editing a slider switches to Manual until Auto is selected or Play restarts.
- Winter uses snow. Spring, summer and autumn use rain. Wind and cloud cover vary through every season and persist through dry spells. Wind moves foliage and drifts precipitation and clouds. Cloud cover softens daylight, and precipitation adds distance haze. Rain darkens the ground, while winter ground cover follows the season.
- F5 sets noon and F2 holds the clock and automatic amounts while the visual effects continue to move. Season buttons on the weather page make rapid comparisons possible.
- [Light rain](../Artifacts/06/20261227-165947/LightRain.png) · [Heavy rain](../Artifacts/06/20261227-165947/HeavyRain.png) · [Light snow](../Artifacts/06/20261227-165947/LightSnow.png) · [Heavy snow](../Artifacts/06/20261227-165947/HeavySnow.png) · [Clouds over the lake](../Artifacts/06/20261227-165947/CloudsOverLake.png).
- Unity 6000.7.1f1 built the isolated Windows copy. The [walk log](../Artifacts/06/20261227-165947/walk.log) reports zero failures. It checked light versus heavy particle counts for both precipitation types, seasonal cleanup, year-round variation, both routes, collision, time and pixel-grid regressions. The original Editor session was left alone. Menu clicks and feel in motion remain for a manual playtest.
- Next review. Compare a light shower at dusk and heavy snow beside the lantern. Check whether wind reads against nearby branches and whether the path remains comfortable to follow at high intensities. Local captures and the build can be recreated from the [Unity pipeline](PIPELINE.md).

---
## Archived ground and surface detail review

27 December 2026 · Terrain texture pass on World-dev.

- **Approved texture target** — The owner approved the stepped terrain blend in `07924b6` and asked to use this level of texture detail across the game. Follow the [texture style in the brief](../Woodland-Prototype.md#approved-texture-style) for future asset work. The [approved trail capture](../Artifacts/02/SurfaceDetail/20261227-164845/Trail6.png) is the local visual reference.
- [Current Windows build](../Artifacts/02/SurfaceDetail/20261227-164845/Vibey%20Forest.exe) · [Lakeshore](../Artifacts/02/SurfaceDetail/20261227-164845/Trail30.png) · [Winter midnight](../Artifacts/02/SurfaceDetail/20261227-164845/WinterNight66.png). The build compiled and [both automated routes passed](../Artifacts/02/SurfaceDetail/20261227-164845/walk.log) with zero errors. The main Play session was left alone. Restart Play to check the edge in motion.

### Previous surface pass

- The owner liked the campsite texture direction and asked for softer ground borders and more detail on existing assets. Lighting, water and weather are directions for future visual work.
- Dirt, moss and beach sand now share a continuous mask baked from the existing trail, clearing and shoreline. Seasonal colours, pixel marks and night trail visibility follow the same blend. The scene, collision and handheld resolution are unchanged.
- Added small grit, mineral flecks, foliage marks and a canvas weave. Camp art controls their visibility. The base terrain blend stays active. The shader keeps these motifs crisp nearby and fades them as they recede.
- [Woodland scene](../VibeyForest/Assets/Woodland/Scenes/Woodland.unity) · [Windows build](../Artifacts/02/SurfaceDetail/20261227-164013/Vibey%20Forest.exe). WASD and mouse to explore. F1 opens the preview controls, F2 pauses time, and F6 toggles the handheld filter.
- The isolated Windows build succeeded and its [walk log](../Artifacts/02/SurfaceDetail/20261227-164013/walk.log) reports zero errors for the route, collision, clock, seasons and pixel grid. Checked the saved texture binding and left the main Editor Play session alone. Restart Play to preview the latest changes there.
- [Autumn trail](../Artifacts/02/SurfaceDetail/20261227-164013/Trail6.png) · [Shore](../Artifacts/02/SurfaceDetail/20261227-164013/Trail30.png) · [Winter ridge at midnight](../Artifacts/02/SurfaceDetail/20261227-164013/WinterNight66.png). The trail reads through the softer edges in the captures. Motion and readability on the owner's display remain for manual review.
- For review, walk from the tent to the lake and look down at the edge of the trail. Check whether it feels naturally worn and whether the details look busy in motion. Local builds and captures can be recreated using the [Unity pipeline](PIPELINE.md).

---
## Archived campsite visual study

27 December 2026 · Review the new look around the tent and first trail bend.

- **Handoff** — The owner liked the direction of the campsite study. The next review is to choose a shimmer strength while walking at dusk. Foliage cards remain an experiment for a later pass. No additional world changes were requested in the documentation pass.
- **Git** — The playable baseline on `main` was published to GitHub as `8446cc6` (`Initial prototype`). The documentation pass started on the owner's `World-dev` branch. Check the live branch and working tree when resuming.
- **Fresh clone** — Open the tracked scene in Unity and press Play. The build, screenshot and log links in this handoff are local outputs. Use the build and verification instructions to reproduce them. [Unity pipeline](PIPELINE.md)
- [Woodland scene](../VibeyForest/Assets/Woodland/Scenes/Woodland.unity) in Unity 6000.7.1f1. [Windows build](../Artifacts/02/CampStudy/20261227-161948/Vibey%20Forest.exe). The prior build remains available below.
- WASD and mouse to explore. F1 opens the preview menu. Use Camp art to compare pixel motifs and local cool lighting. Scenery motion controls the 10 Hz grass, birch foliage and lantern. Shimmer defaults to 56% and adjusts centre sampling and small foliage vertex steps. F2 freezes time for comparisons, F6 bypasses the handheld pass and F7 cycles picture size.
- CampStudy.hlsl paints original marks on the existing terrain, tent, trees and rocks. The pass uses the current scenery meshes. New foliage cards and asset remodels were deferred to keep the study small. Day/night and seasonal settings still work.
- [Previous treatment](../Artifacts/02/CampStudy/20261227-161948/BeforeCampStudy.png) · [Study](../Artifacts/02/CampStudy/20261227-161948/Camp.png) · [Midnight](../Artifacts/02/CampStudy/20261227-161948/Hour0.png). The foreground dirt and canvas show more texture, and the lantern remains clear against cool shadows.
- The isolated Windows build compiled and [both route checks](../Artifacts/02/CampStudy/20261227-161948/walk.log) passed with zero failures. Pixel grid, clock, seasons and collision regression checks passed. Fixed-camera frames at separate animation times differ. The main Editor Play session was left alone. The standalone capture bypasses manual input and does not verify comfort or the new menu controls by hand.
- For review, pause the clock at dusk, turn slowly under the pines and try shimmer at 0%, 56% and 100%. Check where the movement starts to feel distracting.

---
## Archived handheld picture review

27 December 2026 · First visual pass inspired by early handheld games.

- [Woodland scene](../VibeyForest/Assets/Woodland/Scenes/Woodland.unity) under VibeyForest/ in Unity 6000.7.1f1. [Windows x64 build](../Artifacts/02/20261227-154120/Vibey%20Forest.exe). Previous builds remain intact.
- WASD and mouse. F1 opens the [preview menu](../Artifacts/02/Menu.png). F2 pauses the clock. F6 bypasses or restores the entire treatment. F7 cycles 360, 270 and 192 lines. Colour adjusts grading, reduced palette and dithering without changing resolution. Settings reset on the next run.
- Handheld.cs attaches a URP pass to ForestWalker only. ForestHandheld.shader averages four taps, warms highlights, cools shadows, increases saturation and applies 5-bit channel steps with ordered dithering. The 270p / 78% defaults are provisional. No edits to world placement, time or season logic.
- [Original](../Artifacts/02/20261227-154120/Original.png) · [360p](../Artifacts/02/20261227-154120/Fine360.png) · [270p](../Artifacts/02/20261227-154120/Camp.png) · [192p](../Artifacts/02/20261227-154120/Chunky192.png) · [4:3](../Artifacts/02/20261227-154120/Classic4x3.png)
- [Autumn ridge](../Artifacts/02/20261227-154120/Trail54.png) shows the stepped foliage and warmer light. [Midnight](../Artifacts/02/20261227-154120/Hour0.png) retains the lantern and cool trail. The [winter night path](../Artifacts/02/20261227-154120/WinterNight66.png) remains distinct from snow.
- Verified with Unity CLI 1.4.0 and Pipeline 1.2.0. Fixed a reserved shader identifier. Play mode advanced, simulated F1/F2/F6/F7 and captured Game view. Stopped Play. Windows [walk and grid checks](../Artifacts/02/20261227-154120/walk.log) passed both directions and sampled equal-colour blocks at 1920 × 1080 and 1440 × 1080.
- Final console reported no errors. Build warnings include the installed AI inference package and future collision pre-baking changes for the existing Moss and trail mesh. Ground contact passed in this player.
- The camera renders at native resolution before the effect. No rendering speedup is assumed. Check fine foliage shimmer, slider feel and comfort in motion by hand. Choose a favourite resolution before further detailing.

---
## Archived lighting and seasons review

27 December 2026 · Owner requested day/night and seasons before resolution experiments.

## Play

- Project **VibeyForest/** in Unity 6000.7.1f1, CLI 1.4.0, Pipeline 1.2.0. [Woodland scene](../VibeyForest/Assets/Woodland/Scenes/Woodland.unity) or [Windows x64 build](../Artifacts/04/20261227-153014/Vibey%20Forest.exe). The first build remains available below.
- WASD, mouse look, Escape to release, click to recapture. **F1** opens the [debug menu](../Artifacts/04/Menu.png). Select a time or drag to pause there. F1 or Escape closes the menu. F2 pauses or resumes, F3 adds one hour, F4 cycles seasons and F5 sets noon.
- 16:00 autumn start, 12 real minutes per day, 1×/4×/12× playback. Midnight leaves the season alone. Sleep to 07:00 advances one morning and one season immediately, preserving the freeze setting. It simulates overnight sleep. No bed interaction, weather or persistence.
- [Spring](../Artifacts/04/20261227-153014/Spring.png) · [Summer](../Artifacts/04/20261227-153014/Summer.png) · [Autumn](../Artifacts/04/20261227-153014/Autumn.png) · [Winter](../Artifacts/04/20261227-153014/Winter.png)
- [Dawn](../Artifacts/04/20261227-153014/Hour6.png) · [Dusk](../Artifacts/04/20261227-153014/Hour18.png) · [Midnight](../Artifacts/04/20261227-153014/Hour0.png) · [Winter ridge](../Artifacts/04/20261227-153014/WinterNight66.png)

## Verification and decisions

- ForestTime.cs and ForestPreview.cs handle lighting and debug controls. ForestWalker.cs suspends look and movement while using the panel. The generator tags surface types for Canopy.shader. Seasonal switches reuse existing meshes and colliders. The scene still has 961 colliders and seven scenery meshes. Stored transform and collider dimensions matched Phase 01.
- Unity CLI asset refresh, script recompile_status and console status passed. In Play, simulated F1, F2, F4, Escape and F5, observed advancing frames, pointer lock on close and winter sleep into spring at 07:00. The later Play session was left running. The final shader tweak may need Editor focus to refresh.
- Built from an isolated copy to avoid disturbing Play. [Windows test log](../Artifacts/04/20261227-153014/walk.log) recorded zero failures. Autumn noon and winter midnight routes took 60.4 and 59.6 simulated seconds. Contact checks, pause, midnight, multi-day skip, clock rate, seasonal wrap and stable collider positions passed.
- The first winter midnight test showed the trail disappearing against the snow. Removed its night brightening in winter. The final ridge capture shows a dark blue trail against lighter snow. The lantern casts a warm patch on the tent against a blue starry sky. Spring and summer have the closest palettes.
- No manual comfort or pacing assessment. Automated movement follows known points. Review spring versus summer on the birch ridge and try following the trail after dark. Confirm which lighting and palette should guide the next art pass.

---
## Archived Phase 01 handoff

27 December 2026 · First walk ready for owner review.

## Open and walk

- The outer directory is the local Git repository on main. Unity root is VibeyForest/. Unity 6000.7.1f1, URP 17.7.0, Input System 6.7.0, Pipeline 1.2.0, CLI 1.4.0 and Git 2.41.0.windows.3.
- Open [Woodland](../VibeyForest/Assets/Woodland/Scenes/Woodland.unity) and press Play. It is the active scene and sole enabled build scene. SampleScene remains on disk.
- [Windows x64 player](../Artifacts/01/20261227-151452/Vibey%20Forest.exe). Keep the folder intact. Earlier timestamped builds are superseded test runs. Artifacts are local and ignored.
- WASD and mouse. Escape releases the cursor, click to recapture. Walker exposes speed (3 m/s), sensitivity and vertical FOV (68 degrees). Eye height is 1.6 m.

## Scope

A deterministic C# mesh generator creates the campsite, lantern, stone ring, pine descent, still lake, winding trail, birch ridge, mossy rocks, undergrowth and terrain. A custom URP shader shades the vertex colours with fixed sun, shadows and distance haze. The lantern is bright decorative geometry. The saved scene loads directly without generating on Play. See [pipeline](PIPELINE.md) before regenerating.

No inventory, collectables, interaction, gameplay loop, weather, seasons or clock. Resolution experiments belong to Phase 02.

## Checks and evidence

- Verified the running Editor path with Unity CLI and tested additive scene creation and closure. Repeated assembly gave matching counts. After the route correction the generated root contains seven meshes and 961 colliders. Fixed a URP include error and replaced obsolete test APIs. Final Editor Play check showed zero current Console errors and warnings. The Editor log also contained unrelated service entitlement messages.
- The first hidden screenshot attempt failed, then blank frames required explicit camera rendering. The first completed movement test caught a blocked return behind the tent. Moved the last bend south into the clearing and rebuilt.
- [Final player log](../Artifacts/01/20261227-151452/walk.log) shows zero test errors. At simulated 60 Hz the actual controller completed the loop in 60.4 and 59.6 seconds and returned within 0.1 m of the route origin. Shore, south boundary and trunk contact passed. One camera, audio listener and directional light.
- [Editor start](../Artifacts/01/Editor.png) shows the tent and lantern left of the trail and a narrow glimpse of water ahead. [Lake](../Artifacts/01/20261227-151452/Trail30.png) opens onto pale water with a hazy tree line. [Ridge](../Artifacts/01/20261227-151452/Trail54.png) has white trunks beside the uphill path. [Return](../Artifacts/01/20261227-151452/Trail78.png) shows the lantern just beyond the tent.
- The scripted walk bypasses input and follows known points. It does not establish mouse comfort, cursor recapture, frame pacing, unaided navigation or every off-trail collision. No owner feedback yet.

## Review

Walk down to the lake and try finding camp through the birches. Where did the route become unclear, and how did the turn speed feel? Await direction before Phase 02.
