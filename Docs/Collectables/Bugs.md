# Bugs

<!-- Made by Forest > Update Bug Guide in Unity. Edit BugBook.cs instead of this file. -->

All 36 bugs in the game: 20 that fly, 8 that hide under stones and 8 that rest on trees. This page is made from `Runtime/Bugs/BugBook.cs`, so change a bug there and then run **Forest → Update Bug Guide** in Unity.

## Rarity

| Rarity | Chance per roll | In weather it likes |
| --- | --- | --- |
| Common | 65% | 195 |
| Uncommon | 25% | 75 |
| Rare | 8% | 24 |
| Legendary | 1.6% | 4.8 |
| Mythic | 0.4% | 1.2 |

For flying bugs, the game rolls every few seconds while there is room for another. A bug can only be picked in its season, at its time of day, in the weather it needs and near the lake if it lives there. Otherwise its share is empty, and that roll may find nothing. Bugs of the same rarity split the chance between them.

The last column is a weight out of 100. If everything about adds up to more than 100, all the chances shrink to fit.

## Levels

Every bug has its own level, shown on its card. Catch more of the same bug to raise it. Levels don't do anything else yet. The rule is in `Runtime/Collection/FindLevel.cs`.

| Level | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Caught | 1 | 3 | 6 | 10 | 15 | 21 | 28 | 36 | 45 | 55 |

## Spring

| Bug | Rarity | Time | Where | Needs | Likes | Size | Speed | Flight | Shy within |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| **Orange-tip** | Common | 09:00 to 18:00 | Anywhere | Any | Clear | 4 to 5.2 cm | 1.6 m/s | Flutter | 0.8 m |
| **Cockchafer** | Uncommon | 19:00 to 02:00 | Anywhere | Any | Calm | 2.3 to 3.2 cm | 1.9 m/s | Buzz | Not shy |
| **Emperor Moth** | Rare | 16:00 to 21:00 | Anywhere | Any | Clear | 5.5 to 8.5 cm | 2.8 m/s | Flutter | 1.4 m |
| **Camberwell Beauty** | Legendary | 10:00 to 16:00 | Anywhere | Clear | Calm | 6.5 to 9 cm | 3 m/s | Flutter | 1.8 m |
| **Dawnglass Mayfly** | Mythic | 04:00 to 09:00 | By the lake | Any | Misty | 4 to 8 cm | 1.3 m/s | Drift | 1.2 m |

- **Orange-tip.** A white butterfly with bright orange wing tips. One of the first signs of spring.
- **Cockchafer.** A clumsy brown beetle, also called a May bug. It bumbles about after sunset.
- **Emperor Moth.** A big grey moth with a rosy edge to its wings. Fast, and only about at dusk.
- **Camberwell Beauty.** A dark velvet butterfly with cream edges. A very lucky sight in spring sunshine.
- **Dawnglass Mayfly.** Its glassy wings catch the first light over the lake. It's gone by breakfast.

## Summer

| Bug | Rarity | Time | Where | Needs | Likes | Size | Speed | Flight | Shy within |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| **Common Blue** | Common | 09:00 to 19:00 | Anywhere | Any | Clear | 2.8 to 3.8 cm | 1.8 m/s | Flutter | 0.6 m |
| **Firefly** | Uncommon | 20:00 to 04:00 | Anywhere | Any | Calm | 1 to 1.9 cm | 0.6 m/s | Drift | Not shy |
| **Emperor Dragonfly** | Rare | 10:00 to 19:00 | By the lake | Any | Clear | 9 to 12 cm | 4.6 m/s | Dart | 1.6 m |
| **Stag Beetle** | Legendary | 19:00 to 00:00 | Anywhere | Clear | Calm | 3.5 to 8 cm | 1.5 m/s | Buzz | 0.5 m |
| **Solstice Swallowtail** | Mythic | 10:00 to 15:00 | Anywhere | Clear | Calm | 9 to 14 cm | 3.6 m/s | Flutter | 2.2 m |

- **Common Blue.** A small, bright blue butterfly that stays low over the grass.
- **Firefly.** Slow and tiny, but its glowing tail gives it away after dark.
- **Emperor Dragonfly.** The fastest thing on the lake. Wait for it to stop and hover.
- **Stag Beetle.** A huge beetle that drones slowly through warm evenings.
- **Solstice Swallowtail.** A golden butterfly that only flies when the sun is at its highest.

## Autumn

| Bug | Rarity | Time | Where | Needs | Likes | Size | Speed | Flight | Shy within |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| **Red Admiral** | Common | 09:00 to 18:00 | Anywhere | Any | Clear | 5.5 to 7.8 cm | 2.3 m/s | Flutter | 1 m |
| **Feathered Thorn** | Uncommon | 17:00 to 04:00 | Anywhere | Any | Calm | 3.6 to 5.2 cm | 1.4 m/s | Flutter | 0.5 m |
| **Migrant Hawker** | Rare | 10:00 to 18:00 | By the lake | Any | Clear | 7.5 to 9.8 cm | 3.9 m/s | Dart | 1.4 m |
| **Clifden Nonpareil** | Legendary | 19:00 to 05:00 | Anywhere | Cloudy | Calm | 8.5 to 12 cm | 3.1 m/s | Flutter | 1.7 m |
| **Emberwing Moth** | Mythic | 17:00 to 23:00 | Anywhere | Any | Windy | 8 to 13 cm | 2.8 m/s | Flutter | 2 m |

- **Red Admiral.** A bold black and red butterfly, out enjoying the last of the sun.
- **Feathered Thorn.** A rusty moth that looks just like a falling leaf.
- **Migrant Hawker.** A blue-spotted dragonfly that patrols the shore, then hangs in the air.
- **Clifden Nonpareil.** A giant grey moth hiding a band of blue. Collectors dream about this one.
- **Emberwing Moth.** It rides windy evenings with wings that smoulder like a dying campfire.

## Winter

| Bug | Rarity | Time | Where | Needs | Likes | Size | Speed | Flight | Shy within |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| **Winter Moth** | Common | 16:00 to 02:00 | Anywhere | Any | Calm | 2 to 3.2 cm | 0.9 m/s | Flutter | Not shy |
| **Winter Gnat** | Uncommon | 09:00 to 16:00 | Anywhere | Any | Clear | 0.9 to 1.8 cm | 0.8 m/s | Drift | Not shy |
| **December Moth** | Rare | 17:00 to 01:00 | Anywhere | Any | Cloudy | 3 to 4.8 cm | 2.2 m/s | Flutter | 1 m |
| **Winter Brimstone** | Legendary | 10:00 to 15:00 | Anywhere | Clear | Calm | 5.8 to 8 cm | 2.6 m/s | Flutter | 1.6 m |
| **Snowlight Moth** | Mythic | 19:00 to 05:00 | Anywhere | Snowing | Calm | 9 to 15 cm | 1.9 m/s | Drift | 1.8 m |

- **Winter Moth.** A small, pale moth that doesn't seem to mind the cold.
- **Winter Gnat.** A tiny gnat that dances up and down in patches of winter sun.
- **December Moth.** A fluffy charcoal moth, wrapped up warm for the time of year.
- **Winter Brimstone.** A yellow butterfly woken early by bright winter sun. It should still be asleep.
- **Snowlight Moth.** A great white moth that glows softly through falling snow.

## Under stones

Lift a loose stone clear of its spot and there's a 30% chance of a bug underneath. Each stone is checked once a day, then settles back for the next morning. These bugs crawl instead of flying, turn up in every season and burrow away after 40 seconds.

When a stone does hide something, there is always a bug. The rarities above decide which one, shared only between bugs under stones, so they never change the odds for flying bugs.

| Bug | Rarity | Time | Likes | Size | Speed |
| --- | --- | --- | --- | --- | --- |
| **Common Woodlouse** | Common | Any time | Raining | 1 to 1.8 cm | 0.18 m/s |
| **Pill Woodlouse** | Common | Any time | Clear | 1 to 1.8 cm | 0.15 m/s |
| **Snake Millipede** | Common | Any time | Any | 1.5 to 3 cm | 0.16 m/s |
| **Stone Centipede** | Uncommon | Any time | Any | 1.8 to 3.2 cm | 0.5 m/s |
| **Devil's Coach Horse** | Uncommon | Any time | Cloudy | 2 to 3.2 cm | 0.36 m/s |
| **Violet Ground Beetle** | Rare | Any time | Raining | 2 to 3.4 cm | 0.42 m/s |
| **Blue Ground Beetle** | Legendary | Any time | Misty | 2.4 to 3.8 cm | 0.4 m/s |
| **Moonstone Woodlouse** | Mythic | 19:00 to 06:00 | Clear | 2.5 to 5 cm | 0.2 m/s |

- **Common Woodlouse.** A small grey tank with fourteen legs. It would rather be somewhere damp.
- **Pill Woodlouse.** Smooth, shiny and round. It rolls into a ball when it has had enough.
- **Snake Millipede.** Far too many legs, and still in no hurry at all.
- **Stone Centipede.** A chestnut hunter that hates the light. Quick, for something this low down.
- **Devil's Coach Horse.** A long black beetle that curls up its tail to look fierce. It is mostly bluffing.
- **Violet Ground Beetle.** A dark beetle with a purple shine around its edges, resting between night hunts.
- **Blue Ground Beetle.** A brilliant metallic blue beetle from old, damp woods. Hardly anyone has seen one.
- **Moonstone Woodlouse.** Its shell glows like a tiny moon. It only wakes once the sun is down.

## On trees

Each day, 8 trees near the trail have a bug resting on the trunk. They never move, turn up in every season and stay until they are caught or the day or season changes. The trees are spread around the trail and picked at random.

The rarities above decide which bug it is, shared only between bugs on trees. **Likes** uses the weather when the bugs are placed, which is usually 6 in the morning.

| Bug | Rarity | Likes | Size |
| --- | --- | --- | --- |
| **Seven-spot Ladybird** | Common | Clear | 0.5 to 0.8 cm |
| **Hawthorn Shield Bug** | Common | Any | 1.2 to 1.7 cm |
| **Cardinal Beetle** | Common | Any | 1.2 to 1.9 cm |
| **Wasp Beetle** | Uncommon | Clear | 0.9 to 1.7 cm |
| **Merveille du Jour** | Uncommon | Misty | 4 to 5.2 cm |
| **Red Underwing** | Rare | Calm | 6.5 to 8 cm |
| **Purple Emperor** | Legendary | Clear | 7.5 to 9.2 cm |
| **Lanternback Beetle** | Mythic | Any | 2.5 to 4 cm |

- **Seven-spot Ladybird.** Bright red so that birds know it tastes awful. Count the spots.
- **Hawthorn Shield Bug.** A little green and red shield. It makes a dreadful smell if you bother it.
- **Cardinal Beetle.** Scarlet from the neck down. It hunts for smaller things under loose bark.
- **Wasp Beetle.** Dressed as a wasp, but completely harmless.
- **Merveille du Jour.** A minty green moth that thinks it is hidden. On lichen, it would be.
- **Red Underwing.** Grey and forgettable, until you spot the scarlet underneath.
- **Purple Emperor.** The king of the woods, down from the treetops to sip sap. Hardly anyone gets this close.
- **Lanternback Beetle.** Golden bands glow across its back, as if someone left a light on inside.

## What the columns mean

- **Size** is the wingspan, or the body length for beetles, fireflies, shield bugs and bugs under stones. Every bug rolls its own size. Middle sizes are normal, and the collection log keeps your biggest.
- **Speed** compares with the player, who walks at 3 m/s and sprints at 4.8 m/s.
- **Flight.** Flutter bobs along. Dart dashes, then hovers. Drift floats slowly. Buzz is heavy and slow to turn.
- **Shy within** is how close you can get before it flies off.
- **Needs** is weather it never appears without. **Likes** is weather that makes it more common.

## Add a bug

1. Copy a block in `BugBook.cs` and change the values.
2. Give it a new `id`. Never change an id later, because the collection log saves it.
3. Run **Forest → Update Bug Guide**.
4. Press F9 in Play to look through every bug in turn.

The bug book needs no other changes. It adds a card for the new bug, and another page when one has more than six.
