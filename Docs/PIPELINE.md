# Unity implementation and test plan

Build, launch the game or run `-checkWalk` only when the owner asks. The owner playtests. The build and test steps below are for those requests. After an ordinary change, do one cheap compile check and tell the owner what to try.

## Establish the project

Work from the outer repository with VibeyForest/ as the Unity root. Locate the actual Assets, Packages and ProjectSettings before editing. If they exist elsewhere, adjust paths and ignore rules. Verify the Editor version in ProjectSettings/ProjectVersion.txt and the installed input and rendering packages. Keep the project's working versions.

Check Git status and local Unity CLI availability. When available, run `unity pipeline editors` and inspect `unity command --project-path="<absolute Unity root>"`. Match the connected Editor to the exact project. If authorised for setup, install the missing Pipeline package from that project with `unity pipeline install`. See [Unity Pipeline](https://docs.unity.com/en-us/unity-cli/unity-pipeline/unity-pipeline-package).

If unavailable, use C# editor scripts and the matching Unity executable with -batchmode, -projectPath, -executeMethod and -logFile for synchronous setup or builds. Never launch a second Editor against an occupied project. Use a graphics-capable run for visual checks. If access is limited, leave one repeatable Editor menu action, identify the blocker and complete independent checks.

## Small project layout

Create folders only when needed, relative to VibeyForest/Assets/Woodland/.

| Path | Responsibility |
| --- | --- |
| Scenes/Woodland.unity | One maintained scene containing camp, route and player |
| Runtime/Player | Movement, collision and mouse look |
| Runtime/World | Clock and seasonal appearance, introduced in steps 03–04 |
| Art | Shared URP shader. Edit movement values on Walker |
| Editor | Deterministic scene assembly, validation and Windows build entry points |
| Generated | Tool-owned meshes, textures, materials and prefabs |
| Tests | Standalone route checks |

Keep builds and captures under Artifacts/ at the outer root, separated by step and run. Track project settings, package manifests, scene assets, generators and .meta files. Never store credentials or local Unity caches in Git.

## 01 · The walk as built

This step is finished. Keep it working when you change the world.

- **Layout.** Units are metres. Camp is at (0, 0) in X/Z. The loop runs through the points in `bends` in Landscape.cs, which also defines the terrain height, shoreline and boundary walls. The owner has approved the current layout, so change it only when asked.
- **Movement.** ForestWalker uses a CharacterController with WASD, mouse look and gravity. Walking is 3 m/s, holding Shift sprints at 4.8 m/s and Space jumps about 0.4 m from the ground. Pitch stops at 82 degrees up or down. There is no head bob.
- **Cursor.** Escape releases the cursor and a click recaptures it. Left click also grabs camp objects, as described in step 07.
- **Input.** Read devices through the installed Input System package, as ForestWalker does.
- **Scene rules.** Keep one player camera, one audio listener and one directional light. Keep the lake and steep edges blocked. After assembly, check that none of these were duplicated.
- **Checks.** WalkCheck walks the loop in both directions and tests boundary contact, sprint, jump and the frame readout.
- **Frame readout.** FrameRateReadout.cs draws it. ForestPreview creates it at runtime, so the scene holds no reference to it. CPU and GPU times need `enableFrameTimingStats` in the Player settings, which is on.

### Reproducing the walk

- Open the saved Woodland scene. Use **Forest → Assemble** only to regenerate. Save edits first. This replaces the entire Vibey Forest (generated) hierarchy, including the camp props, and updates the generated assets in place. Keep overrides under separate scene roots and outside Generated/. Assembly selects Woodland as the sole build scene.
- Geometry.cs builds flat-shaded meshes and vertex colours. Landscape.cs defines the loop, height field, lake and boundaries. Scenery.cs places the trees, rock clusters, grass and camp. Woodland.cs owns the seed, lighting, camera, controller and build. No runtime generation.
- **Forest → Build** writes a new timestamped Windows x64 folder under Artifacts/08/Framerate/. Launch with `-checkWalk -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "<absolute log path>"` to save views, drive CharacterController.Move at simulated 60 Hz both ways, check contacts, log WALK ERRORS and exit. This bypasses device input.
- For automation run the Unity CLI from the nested project. Use `unity command asset refresh --wait`, `unity command script recompile_status` and `unity command editor invoke_menu --path Forest/Assemble` or `Forest/Build`. Check `assembly.txt` or `builds.txt` under Artifacts/08/Framerate/ for completion even if the CLI times out.
- The output folder is the `Output` constant in Editor/Woodland.cs. When a new piece of work starts, point it at a new folder under Artifacts/ and update the paths in this section.

### Building while the Editor is open

Unity can't open the same project twice. Earlier builds used a separate copy so the owner's Play session could keep running.

1. Copy `Assets`, `Packages` and `ProjectSettings` from VibeyForest/ to `Artifacts/Verify/VibeyForest/`. Replace those three folders on every run so deleted files don't linger. Unity recreates `Library`, so the first run is slow.
2. From the repository root, run this in PowerShell. Adjust the Editor path if Unity is installed elsewhere.

```powershell
$root = (Get-Location).Path
$unity = "C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe"
$arguments = "-batchmode -quit -projectPath `"$root\Artifacts\Verify\VibeyForest`" -executeMethod Woodland.Build -logFile `"$root\Artifacts\Verify\build.log`""
Start-Process $unity -ArgumentList $arguments -Wait
```

3. `Output` is relative to the project, so the copy writes its build under `Artifacts/Verify/Artifacts/`. Read `builds.txt` there for the result and the exe path, then run the exe with the `-checkWalk` arguments above.
4. Confirm the log contains `WALK ERRORS 0`. The exit code is the error count.

Never edit this build copy. Change the tracked project and copy again. If the owner is in Play, prepare changes in a different copy, as described in [AGENTS.md](../AGENTS.md#working-beside-the-open-editor).

### Measuring frame time

Run a Windows build with `-showFps -unlimitedFps -screen-fullscreen 0 -screen-width 1920 -screen-height 1080 -logFile "<absolute log path>"` for about 30 seconds. Read the `FPS SUMMARY` lines in the log and ignore the first, which includes loading. Keep the window focused, because the player pauses in the background. Record the hardware, resolution, frame limit and what was on screen. Without `-unlimitedFps` the result is capped and does not show the maximum speed.

FrameLimiter.cs sets the limit from code when play starts, so it holds for every quality level. A build uses `vSyncCount`. The Editor uses `targetFrameRate` at the monitor's refresh rate instead, because the Game view has its own VSync button. `-checkWalk` always runs without a limit.

Editing scripts while the owner is in Play makes Unity recompile and reload them mid-session, which clears objects created in Awake. Ask the owner to restart Play after a script change. To avoid the problem, they can set **Edit → Preferences → General → Script Changes While Playing** to **Recompile After Finished Playing**.

## 02 · The visual target

The active picture pass lives in Runtime/Player/Handheld.cs and Art/Resources/ForestHandheld.shader. The player camera renders normally, then a Render Graph pass reduces the image to a screen-proportional grid and expands it with nearest sampling before the native preview menu. The resolution names indicate output grid height. Colour zero retains the grid. F6 restores the original frame. Use F7 to cycle resolutions at a fixed time. No renderer asset edits or scene assembly are required for this pass.

The Windows -checkWalk run exports Original, Fine360, Camp and Chunky192 at 1920 × 1080, Classic4x3 at 1440 × 1080, then seasonal and route captures at 1280 × 720. WalkCheck samples interior pixel pairs and requires actual colour changes across cell boundaries for the integer-scale comparisons.

Make one pine, one birch, a tent, a granite cluster and one terrain patch look good together. Use simple custom meshes and small original colour textures generated in Unity. Seed variations once and retain placements. Test low-resolution rendering on the world camera with point upscaling and native resolution debug text. Compare at 1920 × 1080 and a different aspect ratio. Inspect motion for flicker and avoid stretching. Capture both resolutions before extending the scene.

### Campsite study

CampStudy.hlsl draws grid-based marks in world space on the existing geometry. The study reaches from the tent to the first bend and fades at its edge. F1 exposes Camp art, Scenery motion and Shimmer. Camp art controls the surface pattern and local shadow tint. Scenery motion controls the 10 Hz foliage sway and lantern flicker. Shimmer adjusts sampling sharpness across the picture and fractional pixel vertex snapping on nearby foliage. F6 bypasses the handheld pass and vertex snapping. The study art and motion have their own switches.

The -checkWalk comparison includes BeforeCampStudy, Camp and CampMotion from the same camera. BeforeCampStudy turns off the optional surface marks, scenery motion and shimmer. The ground blend is part of the base material in all modes.

### Ground blending

**Forest → Bake Terrain Appearance** updates the tracked `Generated/Terrain Blend.png` mask and its material binding without editing the scene. Assembly also calls this bake. The mask uses the existing spline, clearing and shoreline. Its linear RGB channels store dirt coverage, sand coverage and broad moss variation. Canopy.shader samples them with mipmaps and blends the seasonal colours and pixel motifs in world space. Keep its sampling bounds aligned with TerrainAppearance.cs and Landscape.cs.

Camp art controls the pixel marks, strongest near camp. The trail and beach keep their blended base when Camp art is off.
Canopy.shader also samples dirt and sand coverage on a fine world-space grid and blends those stepped values with the continuous mask. The stepped contribution fades as texels become smaller on screen. Adjust `TerrainCoverage` for the edge treatment.

The owner approved the result in `07924b6`. Use it as the visual reference for texture scale, contrast and edge softness across assets. Open Woodland, press Play, pause at noon with F5 and F2, and compare surfaces near the first trail bend at the default 270p setting. Check the new work while walking and repeat at dusk. [Approved texture style](../Woodland-Prototype.md#approved-texture-style)

## 03–04 · One clock, four appearances

ForestTime on the generated root owns a double-precision elapsed hour count. Its day and hour derive from that value. A day runs from 06:00 to 01:00, then time waits until StartNextDay moves to 06:00 on the next day in the same season. TentSleep calls it while the screen is black. The day number changes at 06:00, not midnight. The starting hour, season and real minutes from 06:00 to 01:00 are editable. Sunrise and sunset are 06:00 and 18:00. SleepOvernight is the F1 preview button. It starts the next day and steps one season. Midnight, the end of the day and manual hour changes never change seasons.

The C# generator stores surface IDs in vertex colour alpha. Keep Geometry.cs and Canopy.shader IDs aligned. The shader changes lighting, sky, lake, lantern and seasonal colours with global values. Colour, shadow and depth passes hide the same optional foliage. Do not regenerate on Play, redraw the shore or replace colliders when switching looks.

| Key | Effect |
| --- | --- |
| F1 | Toggle the preview panel and release or recapture the pointer |
| F2 | Freeze or resume time while retaining movement outside the panel |
| F3 | Add one hour even while frozen |
| F4 | Change season without moving the sun |
| F5 | Set noon, preserving playback state |

The panel provides 1×, 4× and 12× playback. The slider and dawn, noon, dusk and midnight buttons freeze the clock. Resume explicitly afterwards. The seasonal buttons and sleep preserve pause. These controls are for Editor and review builds.

Run the Windows player with the verification arguments above. WalkCheck additionally verifies pause, midnight, time stopping at 01:00, several days in a row, elapsed time, winter sleep into spring, unchanged collider positions and player position. It captures four noon seasons and three lighting presets, then runs the outward loop in autumn at noon and the reverse loop at winter midnight.
## 05 · Review evidence

When the owner asks for a tested build:

1. Run relevant tests and inspect new Console errors. Record the exact build path and launch the Windows player.
2. Walk both ways. Check shoreline, ridge, camera recapture and visibility of camp at night. Confirm all route landmarks survive seasonal changes.
3. Save four noon shots from one fixed viewpoint and dawn, dusk and midnight from camp. Check winter trail contrast, light continuity and unchanged tree positions. Include a short motion capture if available.
4. Measure frame time on the test machine if possible. Note resolution and build type. Report measured values separately from impressions.
5. Record issues and unrun checks in STATUS.md. Ask the owner which part of the walk felt least convincing.

## 06 · Atmospheric weather

**F1 → Weather** previews precipitation, cloud cover and wind from 0–100%. Changing a slider picks Manual. Precipitation requires at least 55% cloud cover. Raising the rain or snow slider lifts low cloud cover to that threshold. Lowering cloud cover below the threshold suppresses precipitation. **Next day** advances the forecast while holding the current hour and season. Manual overrides last until Auto is selected or Play restarts.

Auto rolls clear, cloudy or overcast for each day and season, using a seed picked at the start of Play. Scrubbing time within the same day preserves the forecast. Summer has a 64% clear chance and autumn 20%. Overcast days have a higher chance of precipitation, with room for dry overcast days. Only winter emits snow.

ForestWeather owns separate bounded world-space emitters for precipitation and gust streaks. Seasonal changes clear the previous precipitation type. Canopy.shader uses the same intensities for moving clouds, canopy sway, overcast lighting, rain-darkened ground, and haze. On flatter terrain, small shader pools grow with rain intensity and shrink as the ground dries. Snow clears the rain pools immediately.

WalkCheck captures light and heavy rain, light and heavy snowfall, strong wind and clouds over the lake. It samples the daily probabilities with a fixed seed and checks same-day stability, cloud gating, intensity, puddle growth and seasonal cleanup.

### Visibility

ForestWeather samples visibility independently of the daily precipitation, clouds and wind. A separate daily roll favours calm mornings and makes mist most likely in autumn, followed by spring. The morning curve peaks around 06:40 and clears by 09:12 in summer, 10:24 in spring and autumn, and 11:00 in winter. A spacing check avoids consecutive misty mornings within a season. Occasionally dry days with light cloud get extra visibility across the lake.

In **F1 → Weather**, the **Ground fog** slider holds the selected fog amount independently of the daily forecast. **Fog auto** restores the time-of-day behaviour. Use the time slider on Visual preview to compare dawn and late morning on the same day. The shader weights fog toward lower ground and keeps a clear gap around the player. The route test checks the frequency, season ordering and noon clearing, and captures the same lake viewpoint with fog and without it at 07:00.

## 07 · Grabbing camp objects

The checked-in scene already contains the movable camp props. **Forest → Install Camp Physics** upgrades earlier Woodland scenes in place, including the version with a movable post. It preserves the surrounding scene. Full assembly also creates these objects. Stop Play and reload Woodland when Unity reports an external scene change. A Play session started from the older scene will still show the older objects.

CampGrabber raycasts through the centre of the player camera. The first collider must belong to a rigidbody under Camp movable props. Hold left click to pull the target. Release the button, unlock the cursor, or open the preview menu to let go. The dot stays centred and the hand and mass appear beneath it for a grabbable target. A click that only recaptures the cursor does not start a grab.

The post is fixed. The lantern's joint keeps the chain attached, and the shader glow follows the lantern. Moving bodies use local coordinates for their surface detail so the texture follows their rotation and translation. Terrain and scenery still use world-space detail.

WalkCheck exercises the aim ray, motion, release, lantern attachment, glow anchor and local shader mapping. Check button feel and the texture in motion during an interactive session.

### Camp setup

The checked-in scene already contains the opening. **Forest → Install Camp Setup** adds it to an earlier Woodland scene that has the camp physics. It also upgrades the first version, which had three loose supplies beside the boat. It also upgrades the one-backpack version, adding objectives, the compass and holding to work. It does nothing if those are already there. Full assembly creates the same setup. The code is in Editor/CampOpening.cs.

- **Scene.** The Camp setup object holds the boat, stone ring, outlines, finished tent and fire, and the two start points. The backpack and supplies sit under Camp movable props so the grabber finds them. Only the backpack and its outline are saved switched on. The supplies, their outlines and the finished camp start switched off.
- **Tuning.** Edit weight on each supply's Rigidbody and **Snap Distance** on its CampSupply. Snapping ignores height. CampSetup has the unpack spots, pop speed, return height for lost supplies and message time. **Work Seconds** on each CampSupply is how long to hold (backpack 2, tent 3, firewood 2.5, lantern 0 for instant). CampWork on the player has the reach and aim radius. CampFire has brightness and flicker.
- **Objectives.** The list is in Runtime/World/OpeningTasks.cs, with each title, flavour line, page, earliest day and compass target. CampObjectives draws it and saves progress. Only add new CampTask values at the end, because the scene and the save file store them as numbers. North is +Z.
- **Backpack.** CampSetup moves it through three places: by the boat, worn, and at camp. CampWork handles each hold. It never moves by physics, and passes through the player so it can't wedge against them.
- **Clock.** `ForestTime.held` stops the clock separately from `paused`. Hanging the lantern or pressing F2 ends it. F3, F5 and the time slider work during the hold.
- **Firelight.** CampFire sends the fire's position and brightness to Canopy.shader as `_ForestFire`, so the scene still has one Light.
- **Starting ready.** `-skipCamp`, the F1 toggle and `-checkWalk` all start with camp finished and the player at the old camp position. The toggle is stored in PlayerPrefs as `VibeyForest.StartWithCampReady`.

If the upgrade also changes ProjectSettings.asset, check that `enableFrameTimingStats` is still 1 before committing. An open Editor can save older settings over the file.

### Flying bugs

**Forest → Install Stones** adds a Loose stones object to the saved Woodland scene, with 18 stones in fixed places and a patch of dirt under each. It needs Bugs first, replaces the first version that had no dirt, does nothing if the current version is already there, and full assembly adds it too. To place them again, delete Loose stones, save, and run it. The percent of stones that hide a bug is **Bug Chance** on that object.

**Forest → Install Tree Bugs** adds a Tree bugs object to the saved Woodland scene, with the 30 places on tree trunks where a bug can rest. They are measured from the visible bark, face the trail and avoid branches and birch marks. It needs Bugs first, does nothing if it is already there, and full assembly adds it too. To find the places again, delete Tree bugs, save, and run it. **Bugs Per Day** on that object is how many trees have a bug.

**Forest → Install Bugs** adds a Bugs object to the saved Woodland scene. It holds BugSpawner, BugCatcher, CollectionLog and CollectionPage. It does nothing if Bugs is already there, and full assembly adds it too.

- **Bug list.** Runtime/Bugs/BugBook.cs is the only place bugs are defined. After changing it, run **Forest → Update Bug Guide** to rewrite [the guide](Collectables/Bugs.md).
- **Spawn rules.** BugOdds has the rarity chances, weather checks and the liked weather bonus. It doesn't touch the scene, so it can be tested on its own.
- **Tuning.** BugSpawner has how many bugs, how often it rolls, how far away they appear and how much bigger than life they are drawn. BugCatcher has the reach and aim radius.
- **Models.** BugModel builds each bug from code with the shared Forest material. Glowing parts use the Flame surface ID, so keep `GlowSurface` in step with `Woodland.Surface`.
- **Books.** CollectionPage opens the books on R, turns pages and handles clicks. BookDrawing draws the cover, pages and cards. CollectionBook holds the tabs and pages, six cards to a page, and knows nothing about bugs. BugPages fills in the bug book from BugBook. BugPicture draws each card's picture from the BugModel shape, so new bugs need no artwork.
- **Another book.** Write a class like BugPages for the new group and add its book in `CollectionPage.MakeBooks`. It then appears in the row under the open book.
- **Saving.** CollectionLog writes `collection.json` to `Application.persistentDataPath`. The Editor and the Windows build share it. Delete the file to start the log again.
- **Testing.** F9 shows each bug in turn. `-checkWalk` runs without any bugs.

### Opening days

**Forest → Install Opening Days** adds an Opening days object to the saved Woodland scene and links the inventory, upgrades, supply crate and laptop to what is already there. It needs Stones and the Deposit Sites first, does nothing if it is already there, and full assembly adds it too. To place it again, delete Opening days, save, and run it. The code is in Editor/OpeningSetup.cs, Runtime/Inventory and Runtime/Opening.

- **Inventory.** Inventory.cs holds the items, with no limit. Loading splits up any stacks from older saves. InventoryPage draws the grid on Tab. For a new kind of item, add an ItemKind at the end, and add its picture and details to InventoryPage.
- **Upgrades.** Add one to UpgradeBook.cs, then check `upgrades.Has(id)` in the thing it changes. The two old pocket upgrades are gone. CampUpgrades takes them out of older saves once and pays back their 80 and 160 credits.
- **Supply crate.** One object is used for both deliveries. It falls when its objective comes up. Landing spots are trail points, so they can always be reached.
- **Saves.** opening.json, inventory.json and upgrades.json sit beside collection.json and research.json. `-checkWalk` never writes them.

### Held tools

**Forest → Install Held Tools** adds a Tool hand object under the walker's camera, with the pickaxe, net and shovel models. It adds HeldTools to the walker, and links BugCatcher and InventoryPage to it. It needs Opening Days first, does nothing if it is already there, and full assembly adds it too. To place it again, delete Tool hand and remove HeldTools from the walker, save, and run it. The code is in Editor/ToolSetup.cs, HeldTools.cs and ToolBook.cs.

- **Which tool.** `ToolBook.For` is the only place that says which tool a job uses. The player never chooses one. `ToolJob.BreakRock` already gives the pickaxe, but nothing asks for it yet.
- **A new job.** Add it to ToolJob, then call `tools.Use(job)` when the player clicks. It brings the tool out, plays the swing, puts it away, and returns how many seconds it takes to land. BugCatcher and DigSpots wait that long before anything happens.
- **Order.** `HeldTools.models` must match the order of `ToolBook.All`.
- **Movement.** The swings are in `HeldTools.AddSwing`. Their lengths, the hand's place, the bob and how long the shovel stays out between digs are settings on the component.
- **Clicks.** Anything that shows text under the dot or wants the click calls `ForestWalker.UseAim` each frame. DigSpots runs after them and leaves those clicks alone. New things to click should call it too.
- **Clipping.** The models have no colliders and are kept small and close to the camera, so they can still poke into something right in front of you.

### Glowing cracks

**Forest → Install Dig Spots** adds a Dig spots object to the saved Woodland scene, with 22 places that can be dug up. They are among the trees, 5 to 14 m from the trail, on ground that is nearly flat, at least 6 m apart, and clear of trunks, rocks, grass, loose stones, camp, the beach and the brown ground patches of spring. The installer spreads out from camp in half-metre squares where the player fits, and only uses places it reaches that way. It needs Held Tools first and full assembly adds it too. Running it again replaces the dig spots that are there, with the same result each time. The code is in Editor/DigSetup.cs and Runtime/Digging.

- **Tuning.** DigSpots has **Spots Per Day**, the reach and the aim radius. Runtime/Digging/DigTable.cs has what comes up and how likely it is.
- **Bone list.** Runtime/Bones/BoneBook.cs is the only place bones are defined, including the strokes that draw them. After changing it, run **Forest → Update Bone Guide** to rewrite [the guide](Collectables/Bones.md).
- **The hole.** The terrain has no real hole. Three shaders draw one in order, after everything solid. HoleMark marks the pixels where the flat opening can be seen, using the stencil buffer. HoleOpen pushes the depth of those pixels back to the far distance. HoleWalls then draws the walls that hang below the ground, only inside the mark. Trees and grass in front aren't marked, so they still cover it. The opening floats 3.5 cm above the ground, and the installer only picks ground with bumps under 2.8 cm.
- **Glow.** The light is baked into the wall meshes as vertex alpha, and HoleWalls turns it into colour. DigSpot changes `_Glow` as you dig. HoleSparks moves the sparks in the shader. None of it uses a Unity Light.

### Deposit sites and research credits

**Forest → Install Deposit Sites** adds the Bug bin and the Bone site to the saved Woodland scene. It also upgrades the version before it, which had one specimen crate, a tool wheel, an inventory bar and three test rocks by the campfire. It needs Camp Setup and Bugs first, does nothing if the bone site is already there, and full assembly adds both too. The code is in Editor/DepositSetup.cs and Runtime/Research.

- **Another site.** Every site is a DepositSite with its own ItemKind, name, prompt and model. Add an ItemKind, make a model with a collider, and call `AddSite` like `AddBoneSite` does.
- **Pay.** ResearchPay has the credits for each rarity and the first-time bonus. The smallest of a kind gets the base amount and the biggest gets double. It doesn't touch the scene.
- **The limit.** **Spaces Per Day** on each DepositSite is 6. The site only reads it through its `Spaces` property, so an upgrade can add to it there. A full site never stops catching or digging.
- **The night.** ResearchLog holds what is waiting at every site. It studies and empties them all whenever `ForestTime.Day` changes, so sleeping and the F1 day buttons all work. CampSetup does it for the first night, when the day number stays at 1. An unread letter gets longer instead of being replaced. Credits are paid when the letter is opened.
- **First time.** This means the first one the contact studies, not the first one caught. Bugs caught before the bug bin existed still count as new when another is sent.
- **Showing them.** DepositSite keeps its model hidden until camp is ready. Only the bug bin has the letter. LetterPage draws it, with ten finds at most and the rest added up in one row.
- **Saving.** ResearchLog writes `research.json` next to `collection.json`. Delete it to start research again. Loading sorts the shared crate of older saves into the right sites.
- **Testing.** F9 test bugs never go in the inventory, but still need the net from the first supply crate. `-checkWalk` never studies or saves anything.

### Movement and footsteps

ForestWalker owns the 3 m/s walk, 4.8 m/s sprint and approximately 0.4 m jump. Space jumps from the ground and either Shift key sprints while held. The camera keeps its existing eye height relative to the body and field of view.

ForestFootsteps uses actual horizontal travel to pace steps. It plays a step every 1.42 m walking or 1.80 m sprinting. It picks from five filtered dirt scuffs or five snow brushes based on the current season and plays a quiet landing after a jump. **Forest → Bake Footstep Audio** regenerates the original mono WAVs under Art/Resources/Footsteps. WalkCheck verifies sprint pace, the jump and landing, rejection of a second jump in the air, and dirt and snow clip selection.
