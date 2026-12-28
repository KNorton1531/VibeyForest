# Vibey Forest | The first walk

**Prototype brief · Windows PC · First person · Unity URP**

Start beside a canvas tent in a Finnish-inspired pine forest. Through the trunks you can just see a strip of lake. Walk down to the water, turn uphill through pale birches and catch sight of the warm campsite lantern on the way back. Return in winter and recognise the same bend in the path under snow.

**The first design question** is whether you want to take that walk again just to see how the place has changed.

## The boundary

Build a small world, comfortable movement, a handheld-style picture, a day/night cycle and four seasons. The first gameplay experiment lets the player swing the chain-hung campsite lantern and move three rocks with different masses. Time controls are development tools.

Later, discoveries and skills could unlock camp improvements and conveniences. A large collection of illustrated cards or log entries could give players reasons to return. Keep space around camp for that possibility. Leave the rules open. The owner has since opened gameplay planning. See the [idea sheet and roadmap](Docs/IDEAS.md), which takes priority over this brief on gameplay. The game now opens on the shore with a short camp setup, and an objective box and compass guide only that part.

**Atmospheric weather.** Each day rolls a season-weighted sky and only cloudy days can get precipitation. Summer is usually clearer and drier. Rain varies from drizzle to heavy rain in spring, summer and autumn. Winter uses snowfall instead. Wind varies on clear and cloudy days and occasionally carries visible streaks. Puddles spread on flatter ground in heavier rain. Winter ground cover belongs to the seasonal appearance.

Keep rain, snowfall, cloud cover and wind steady through the day. Visibility can change with the light and hour. On occasional calm mornings, let mist sit over the lake and low ground, then lift by late morning. Keep the nearby trail legible and let exceptionally clear dry days reveal more of the far shoreline.

Keep the grab experiment limited to moving physical objects in the scene. Inventory, cards, skills, quests, crafting, survival and persistence are outside this milestone.

## One small, memorable place

Start with roughly **120 × 120 metres** of walkable woodland. Aim for a 60–90 second stroll including pauses. Adjust distances by walking them. A designed loop is easier to evaluate than a randomly laid out forest.

| Along the route | What the player sees | What it tests |
| --- | --- | --- |
| Campsite on a rise | A tent, a lantern, a ring of stones and open ground. Face the gap between two pines | A clear starting direction without an objective marker |
| Pine trail | A narrow curve, dark trunks and a glimpse of sky ahead | Camera comfort, scale and pixel shimmer in motion |
| Lake edge | The tree line opens into a broad, bright view across still water | Distance, reflections of sky colour and readable shoreline |
| Birch ridge | White trunks separate the uphill return from the darker outward path | Navigation by shape and colour |
| Return to camp | The tent silhouette and lantern reappear before the path meets camp | Finding home at dusk without a map |

Use a shallow bank, sloping rocks and dense woodland to signal boundaries. Keep the shoreline fixed, including in winter. Avoid letting decorative grass, branches or small stones snag the player.

## Visual direction

Borrow the low-resolution intimacy of **Nintendogs**, the clear silhouettes and colour blocks of **A Short Hike**, the seasonal familiarity of **Animal Crossing** and the bold, recognisable locations of **Club Penguin**. Create original scenery. Take the references as guidance for different qualities, with a first-person camera throughout.

- Start with broad, faceted shapes, irregular layered pines, white birches, rounded granite and clusters of moss. A few readable shapes beat a carpet of noisy detail.
- Compare 640 × 360 and 480 × 270 at 16:9. Render the scene at low resolution, upscale with nearest-neighbour sampling and keep tools sharp. Preserve other aspect ratios. Choose the look while walking.
- Start with a steady camera, no head bob, a 1.6 m eye height and 3 m/s walking speed. Shift sprints at 4.8 m/s and Space gives a short 0.4 m jump. Keep sensitivity and field of view adjustable.
- Limit warm amber accents to camp. Let pale water draw the eye on the outward walk. Keep a cool, visible path after dark.

### Approved texture style

Use the stepped terrain blend approved in commit `07924b6` as the texture reference for all new or revised world assets. Keep broad colour shapes readable and use small, irregular pixel clusters for grain, marks and material transitions. Where materials meet, aim for several visible steps across a soft edge. Avoid large square borders, perfectly smooth gradients and evenly scattered noise.

Match the apparent scale and contrast of the trail detail when adding bark, stone, foliage or fabric. Let each surface have its own pattern and pixel size. Keep the marks crisp nearby and let fine detail fade with distance so silhouettes stay readable while walking. Review from player eye height in motion and in daylight and low light. [Approved trail capture](Docs/Reference/ApprovedTrail.png)

## World time

Use an accelerated local clock for quick testing. Start at 16:00 in early autumn. Try a **12-minute day** with sunrise at 06:00 and sunset at 18:00. A natural first walk should reach dusk around the return to camp. Sleeping in the tent keeps the season for now, and season length is undecided. Midnight alone leaves the season unchanged. The owner chose days from 06:00 to 01:00 on 28 December 2026. Time then stops until the player sleeps in the tent, and the next day starts at 06:00. These are test values. Leave real-world time and long-term pacing undecided.

| Season | Ground | Trees and shore |
| --- | --- | --- |
| Spring | Thawing earth and light green growth | Sparse new birch leaves and pale water |
| Summer | Deep moss and full grass | Dense green birch crowns and blue water |
| Autumn | Ochre ground and amber leaf patches | Gold birches against dark green pines |
| Winter | Settled snow with a darker, legible trail | Bare birches, snow on pine branches and steel-blue water |

Keep the same trees, paths, shore and collision in every season. Expose debug controls to pause time, advance the hour and cycle seasons. A reviewer should be able to compare all four seasons in under a minute.

## Build order and acceptance

| Step | Build | Accept when |
| --- | --- | --- |
| 01 · First walk | One scene, simple landmark shapes, controller, collision and a Windows build | Launch outside Unity, walk the full route and return without getting stuck, falling through terrain or needing directions |
| 02 · Visual target | Finish one view from camp to the lake, compare resolutions, then extend the chosen look around the route | The lake draws you forward, the camp is easy to spot on return and foliage stays readable in motion |
| 03 · Day and night | One clock drives sky, sun, ambient light, lake tint and lantern | Sunset feels continuous, midnight is navigable and the clock wraps correctly |
| 04 · Seasons | Four appearances, overnight changes and quick previews | Identify each season from the same viewpoint without labels. Winter rolls into spring without moving scenery |
| 05 · Playable review | Rebuild Windows, test the route, capture comparisons | Verify the first walk and identify any visibility or navigation problems |
| 06 · Atmospheric weather | Variable rain, winter snowfall, wind and cloud cover | Light and heavy conditions read differently, and the trail remains visible |
| 07 · Camp objects and movement | Swinging lantern, three movable rocks, sprint, jump and footsteps | Weights feel different, the lantern stays on its chain and the full route still passes |

**Review in five minutes.** Launch the build. Walk to the lake, turn around and find camp. Pause at the ridge, compare all seasons at noon, then check midnight. Resume and move across a season boundary. Check that the path, terrain and camera remain stable. Give feedback on what drew your eye, where you lost your bearings and which scene you would revisit.

## Opening the prototype

Open the outer VibeyForest folder for development and its nested VibeyForest/ directory in Unity Hub. Use the existing URP project. See [the current handoff](Docs/STATUS.md) for the scene and checks. The debug menu previews time and seasons. Use F6 and F7 to compare the handheld treatment and pixel sizes.


