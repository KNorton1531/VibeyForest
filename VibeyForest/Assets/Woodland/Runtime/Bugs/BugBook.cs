using System.Collections.Generic;

// Every bug in the game. To add one, copy a block, give it a new id and change the values.
// Then run Forest > Update Bug Guide in Unity to refresh Docs/Collectables/Bugs.md.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class BugBook
{
    public static readonly List<BugType> All = new()
    {
        // ---------- SPRING ----------
        new BugType
        {
            id = "bug.orange-tip", name = "Orange-tip",
            about = "A white butterfly with bright orange wing tips. One of the first signs of spring.",
            season = Season.Spring, rarity = Rarity.Common,
            fromHour = 9, toHour = 18,
            needs = BugWeather.Any, likes = BugWeather.Clear,
            smallest = 4, biggest = 5.2f,
            speed = 1.6f, flight = BugFlight.Flutter, lowest = .5f, highest = 1.6f, shyDistance = .8f,
            shape = BugShape.Butterfly, bodyColour = 0x4A4A42, wingColour = 0xF4F0DF, edgeColour = 0xF08A24,
        },
        new BugType
        {
            id = "bug.cockchafer", name = "Cockchafer",
            about = "A clumsy brown beetle, also called a May bug. It bumbles about after sunset.",
            season = Season.Spring, rarity = Rarity.Uncommon,
            fromHour = 19, toHour = 2,
            needs = BugWeather.Any, likes = BugWeather.Calm,
            smallest = 2.3f, biggest = 3.2f,
            speed = 1.9f, flight = BugFlight.Buzz, lowest = .8f, highest = 2.4f, shyDistance = 0,
            shape = BugShape.Beetle, bodyColour = 0x7A4426, wingColour = 0xC79A62, edgeColour = 0x3B2A20,
        },
        new BugType
        {
            id = "bug.emperor-moth", name = "Emperor Moth",
            about = "A big grey moth with a rosy edge to its wings. Fast, and only about at dusk.",
            season = Season.Spring, rarity = Rarity.Rare,
            fromHour = 16, toHour = 21,
            needs = BugWeather.Any, likes = BugWeather.Clear,
            smallest = 5.5f, biggest = 8.5f,
            speed = 2.8f, flight = BugFlight.Flutter, lowest = .7f, highest = 2.2f, shyDistance = 1.4f,
            shape = BugShape.Moth, bodyColour = 0x6B5A50, wingColour = 0xA79A94, edgeColour = 0xC4677A,
        },
        new BugType
        {
            id = "bug.camberwell-beauty", name = "Camberwell Beauty",
            about = "A dark velvet butterfly with cream edges. A very lucky sight in spring sunshine.",
            season = Season.Spring, rarity = Rarity.Legendary,
            fromHour = 10, toHour = 16,
            needs = BugWeather.Clear, likes = BugWeather.Calm,
            smallest = 6.5f, biggest = 9,
            speed = 3, flight = BugFlight.Flutter, lowest = .8f, highest = 2.4f, shyDistance = 1.8f,
            shape = BugShape.Butterfly, bodyColour = 0x2E2020, wingColour = 0x4E2230, edgeColour = 0xF0DFA6,
        },
        new BugType
        {
            id = "bug.dawnglass-mayfly", name = "Dawnglass Mayfly",
            about = "Its glassy wings catch the first light over the lake. It's gone by breakfast.",
            season = Season.Spring, rarity = Rarity.Mythic,
            fromHour = 4, toHour = 9, nearLake = true,
            needs = BugWeather.Any, likes = BugWeather.Misty,
            smallest = 4, biggest = 8,
            speed = 1.3f, flight = BugFlight.Drift, lowest = .6f, highest = 1.8f, shyDistance = 1.2f,
            shape = BugShape.Dragonfly, bodyColour = 0xD8C58A, wingColour = 0xBFE6E2, edgeColour = 0xFFE09A, glows = true,
        },

        // ---------- SUMMER ----------
        new BugType
        {
            id = "bug.common-blue", name = "Common Blue",
            about = "A small, bright blue butterfly that stays low over the grass.",
            season = Season.Summer, rarity = Rarity.Common,
            fromHour = 9, toHour = 19,
            needs = BugWeather.Any, likes = BugWeather.Clear,
            smallest = 2.8f, biggest = 3.8f,
            speed = 1.8f, flight = BugFlight.Flutter, lowest = .4f, highest = 1.2f, shyDistance = .6f,
            shape = BugShape.Butterfly, bodyColour = 0x5A6070, wingColour = 0x5C8FE8, edgeColour = 0xF2F2F2,
        },
        new BugType
        {
            id = "bug.firefly", name = "Firefly",
            about = "Slow and tiny, but its glowing tail gives it away after dark.",
            season = Season.Summer, rarity = Rarity.Uncommon,
            fromHour = 20, toHour = 4,
            needs = BugWeather.Any, likes = BugWeather.Calm,
            smallest = 1, biggest = 1.9f,
            speed = .6f, flight = BugFlight.Drift, lowest = .5f, highest = 1.8f, shyDistance = 0,
            shape = BugShape.Beetle, bodyColour = 0x3A3128, wingColour = 0x6A5A48, edgeColour = 0xFFD070, glows = true,
        },
        new BugType
        {
            id = "bug.emperor-dragonfly", name = "Emperor Dragonfly",
            about = "The fastest thing on the lake. Wait for it to stop and hover.",
            season = Season.Summer, rarity = Rarity.Rare,
            fromHour = 10, toHour = 19, nearLake = true,
            needs = BugWeather.Any, likes = BugWeather.Clear,
            smallest = 9, biggest = 12,
            speed = 4.6f, flight = BugFlight.Dart, lowest = .7f, highest = 2, shyDistance = 1.6f,
            shape = BugShape.Dragonfly, bodyColour = 0x2F8FC4, wingColour = 0xC8DDE0, edgeColour = 0x3E5A46,
        },
        new BugType
        {
            id = "bug.stag-beetle", name = "Stag Beetle",
            about = "A huge beetle that drones slowly through warm evenings.",
            season = Season.Summer, rarity = Rarity.Legendary,
            fromHour = 19, toHour = 24,
            needs = BugWeather.Clear, likes = BugWeather.Calm,
            smallest = 3.5f, biggest = 8,
            speed = 1.5f, flight = BugFlight.Buzz, lowest = .8f, highest = 2.2f, shyDistance = .5f,
            shape = BugShape.Beetle, bodyColour = 0x2A1A18, wingColour = 0x8A5A3A, edgeColour = 0x5A2A20,
        },
        new BugType
        {
            id = "bug.solstice-swallowtail", name = "Solstice Swallowtail",
            about = "A golden butterfly that only flies when the sun is at its highest.",
            season = Season.Summer, rarity = Rarity.Mythic,
            fromHour = 10, toHour = 15,
            needs = BugWeather.Clear, likes = BugWeather.Calm,
            smallest = 9, biggest = 14,
            speed = 3.6f, flight = BugFlight.Flutter, lowest = 1, highest = 2.6f, shyDistance = 2.2f,
            shape = BugShape.Butterfly, bodyColour = 0x3A2A18, wingColour = 0xF5C83A, edgeColour = 0xFFE28A, glows = true,
        },

        // ---------- AUTUMN ----------
        new BugType
        {
            id = "bug.red-admiral", name = "Red Admiral",
            about = "A bold black and red butterfly, out enjoying the last of the sun.",
            season = Season.Autumn, rarity = Rarity.Common,
            fromHour = 9, toHour = 18,
            needs = BugWeather.Any, likes = BugWeather.Clear,
            smallest = 5.5f, biggest = 7.8f,
            speed = 2.3f, flight = BugFlight.Flutter, lowest = .6f, highest = 1.8f, shyDistance = 1,
            shape = BugShape.Butterfly, bodyColour = 0x2A2422, wingColour = 0x2B2426, edgeColour = 0xD9422A,
        },
        new BugType
        {
            id = "bug.feathered-thorn", name = "Feathered Thorn",
            about = "A rusty moth that looks just like a falling leaf.",
            season = Season.Autumn, rarity = Rarity.Uncommon,
            fromHour = 17, toHour = 4,
            needs = BugWeather.Any, likes = BugWeather.Calm,
            smallest = 3.6f, biggest = 5.2f,
            speed = 1.4f, flight = BugFlight.Flutter, lowest = .6f, highest = 1.9f, shyDistance = .5f,
            shape = BugShape.Moth, bodyColour = 0x8A5030, wingColour = 0xB8683A, edgeColour = 0xE0A870,
        },
        new BugType
        {
            id = "bug.migrant-hawker", name = "Migrant Hawker",
            about = "A blue-spotted dragonfly that patrols the shore, then hangs in the air.",
            season = Season.Autumn, rarity = Rarity.Rare,
            fromHour = 10, toHour = 18, nearLake = true,
            needs = BugWeather.Any, likes = BugWeather.Clear,
            smallest = 7.5f, biggest = 9.8f,
            speed = 3.9f, flight = BugFlight.Dart, lowest = .9f, highest = 2.4f, shyDistance = 1.4f,
            shape = BugShape.Dragonfly, bodyColour = 0x3F5F8F, wingColour = 0xD6D2C0, edgeColour = 0x6A4A2A,
        },
        new BugType
        {
            id = "bug.clifden-nonpareil", name = "Clifden Nonpareil",
            about = "A giant grey moth hiding a band of blue. Collectors dream about this one.",
            season = Season.Autumn, rarity = Rarity.Legendary,
            fromHour = 19, toHour = 5,
            needs = BugWeather.Cloudy, likes = BugWeather.Calm,
            smallest = 8.5f, biggest = 12,
            speed = 3.1f, flight = BugFlight.Flutter, lowest = .8f, highest = 2.4f, shyDistance = 1.7f,
            shape = BugShape.Moth, bodyColour = 0x6A6664, wingColour = 0x8D8A88, edgeColour = 0x5C86D8,
        },
        new BugType
        {
            id = "bug.emberwing", name = "Emberwing Moth",
            about = "It rides windy evenings with wings that smoulder like a dying campfire.",
            season = Season.Autumn, rarity = Rarity.Mythic,
            fromHour = 17, toHour = 23,
            needs = BugWeather.Any, likes = BugWeather.Windy,
            smallest = 8, biggest = 13,
            speed = 2.8f, flight = BugFlight.Flutter, lowest = .9f, highest = 2.6f, shyDistance = 2,
            shape = BugShape.Moth, bodyColour = 0x33211C, wingColour = 0x7A2A1C, edgeColour = 0xFF9A3A, glows = true,
        },

        // ---------- WINTER ----------
        new BugType
        {
            id = "bug.winter-moth", name = "Winter Moth",
            about = "A small, pale moth that doesn't seem to mind the cold.",
            season = Season.Winter, rarity = Rarity.Common,
            fromHour = 16, toHour = 2,
            needs = BugWeather.Any, likes = BugWeather.Calm,
            smallest = 2, biggest = 3.2f,
            speed = .9f, flight = BugFlight.Flutter, lowest = .5f, highest = 1.5f, shyDistance = 0,
            shape = BugShape.Moth, bodyColour = 0x8A7A68, wingColour = 0xC4B49C, edgeColour = 0x9A886E,
        },
        new BugType
        {
            id = "bug.winter-gnat", name = "Winter Gnat",
            about = "A tiny gnat that dances up and down in patches of winter sun.",
            season = Season.Winter, rarity = Rarity.Uncommon,
            fromHour = 9, toHour = 16,
            needs = BugWeather.Any, likes = BugWeather.Clear,
            smallest = .9f, biggest = 1.8f,
            speed = .8f, flight = BugFlight.Drift, lowest = .9f, highest = 2.2f, shyDistance = 0,
            shape = BugShape.Fly, bodyColour = 0x3A342E, wingColour = 0xB8C0C4, edgeColour = 0x8A9298,
        },
        new BugType
        {
            id = "bug.december-moth", name = "December Moth",
            about = "A fluffy charcoal moth, wrapped up warm for the time of year.",
            season = Season.Winter, rarity = Rarity.Rare,
            fromHour = 17, toHour = 1,
            needs = BugWeather.Any, likes = BugWeather.Cloudy,
            smallest = 3, biggest = 4.8f,
            speed = 2.2f, flight = BugFlight.Flutter, lowest = .6f, highest = 1.9f, shyDistance = 1,
            shape = BugShape.Moth, bodyColour = 0x2E2A2C, wingColour = 0x4A4246, edgeColour = 0xE6D6B4,
        },
        new BugType
        {
            id = "bug.brimstone", name = "Winter Brimstone",
            about = "A yellow butterfly woken early by bright winter sun. It should still be asleep.",
            season = Season.Winter, rarity = Rarity.Legendary,
            fromHour = 10, toHour = 15,
            needs = BugWeather.Clear, likes = BugWeather.Calm,
            smallest = 5.8f, biggest = 8,
            speed = 2.6f, flight = BugFlight.Flutter, lowest = .7f, highest = 2, shyDistance = 1.6f,
            shape = BugShape.Butterfly, bodyColour = 0x6A6A58, wingColour = 0xEDE24A, edgeColour = 0xF6B23A,
        },
        new BugType
        {
            id = "bug.snowlight-moth", name = "Snowlight Moth",
            about = "A great white moth that glows softly through falling snow.",
            season = Season.Winter, rarity = Rarity.Mythic,
            fromHour = 19, toHour = 5,
            needs = BugWeather.Snowing, likes = BugWeather.Calm,
            smallest = 9, biggest = 15,
            speed = 1.9f, flight = BugFlight.Drift, lowest = .9f, highest = 2.6f, shyDistance = 1.8f,
            shape = BugShape.Moth, bodyColour = 0xE4E8EE, wingColour = 0xF2F6FA, edgeColour = 0xFFE0A0, glows = true,
        },

        // ---------- UNDER STONES, ALL YEAR ----------
        // These have legs instead of wings, and wingColour is the second body colour.
        // They come out onto dark earth, so keep the colours fairly light.
        // Keep at least one common bug here with no needs, so there is always something to find.
        new BugType
        {
            id = "bug.common-woodlouse", name = "Common Woodlouse",
            about = "A small grey tank with fourteen legs. It would rather be somewhere damp.",
            home = BugHome.UnderStones, rarity = Rarity.Common,
            fromHour = 0, toHour = 24,
            needs = BugWeather.Any, likes = BugWeather.Raining,
            smallest = 1, biggest = 1.8f,
            speed = .18f,
            shape = BugShape.Woodlouse, bodyColour = 0xB4BAC4, wingColour = 0x969CA8, edgeColour = 0xD8DCE2,
        },
        new BugType
        {
            id = "bug.pill-woodlouse", name = "Pill Woodlouse",
            about = "Smooth, shiny and round. It rolls into a ball when it has had enough.",
            home = BugHome.UnderStones, rarity = Rarity.Common,
            fromHour = 0, toHour = 24,
            needs = BugWeather.Any, likes = BugWeather.Clear,
            smallest = 1, biggest = 1.8f,
            speed = .15f,
            shape = BugShape.Woodlouse, bodyColour = 0x7C8CB8, wingColour = 0x94A4D0, edgeColour = 0xC0CCEC,
        },
        new BugType
        {
            id = "bug.snake-millipede", name = "Snake Millipede",
            about = "Far too many legs, and still in no hurry at all.",
            home = BugHome.UnderStones, rarity = Rarity.Common,
            fromHour = 0, toHour = 24,
            needs = BugWeather.Any, likes = BugWeather.Any,
            smallest = 1.5f, biggest = 3,
            speed = .16f,
            shape = BugShape.Centipede, bodyColour = 0xC07C68, wingColour = 0xDC9C84, edgeColour = 0xF0C4B0,
        },
        new BugType
        {
            id = "bug.stone-centipede", name = "Stone Centipede",
            about = "A chestnut hunter that hates the light. Quick, for something this low down.",
            home = BugHome.UnderStones, rarity = Rarity.Uncommon,
            fromHour = 0, toHour = 24,
            needs = BugWeather.Any, likes = BugWeather.Any,
            smallest = 1.8f, biggest = 3.2f,
            speed = .5f,
            shape = BugShape.Centipede, bodyColour = 0xE07A34, wingColour = 0xF09A4C, edgeColour = 0xFFC878,
        },
        new BugType
        {
            id = "bug.devils-coach-horse", name = "Devil's Coach Horse",
            about = "A long black beetle that curls up its tail to look fierce. It is mostly bluffing.",
            home = BugHome.UnderStones, rarity = Rarity.Uncommon,
            fromHour = 0, toHour = 24,
            needs = BugWeather.Any, likes = BugWeather.Cloudy,
            smallest = 2, biggest = 3.2f,
            speed = .36f,
            shape = BugShape.LongBeetle, bodyColour = 0x5A5A70, wingColour = 0x787890, edgeColour = 0xA4A4BC,
        },
        new BugType
        {
            id = "bug.violet-ground-beetle", name = "Violet Ground Beetle",
            about = "A dark beetle with a purple shine around its edges, resting between night hunts.",
            home = BugHome.UnderStones, rarity = Rarity.Rare,
            fromHour = 0, toHour = 24,
            needs = BugWeather.Any, likes = BugWeather.Raining,
            smallest = 2, biggest = 3.4f,
            speed = .42f,
            shape = BugShape.GroundBeetle, bodyColour = 0x6A4AA8, wingColour = 0x8E60D0, edgeColour = 0xBC90F0,
        },
        new BugType
        {
            id = "bug.blue-ground-beetle", name = "Blue Ground Beetle",
            about = "A brilliant metallic blue beetle from old, damp woods. Hardly anyone has seen one.",
            home = BugHome.UnderStones, rarity = Rarity.Legendary,
            fromHour = 0, toHour = 24,
            needs = BugWeather.Any, likes = BugWeather.Misty,
            smallest = 2.4f, biggest = 3.8f,
            speed = .4f,
            shape = BugShape.GroundBeetle, bodyColour = 0x1E3A8A, wingColour = 0x2E6CE0, edgeColour = 0x58A8F4,
        },
        new BugType
        {
            id = "bug.moonstone-woodlouse", name = "Moonstone Woodlouse",
            about = "Its shell glows like a tiny moon. It only wakes once the sun is down.",
            home = BugHome.UnderStones, rarity = Rarity.Mythic,
            fromHour = 19, toHour = 6,
            needs = BugWeather.Any, likes = BugWeather.Clear,
            smallest = 2.5f, biggest = 5,
            speed = .2f,
            shape = BugShape.Woodlouse, bodyColour = 0xC8D4E8, wingColour = 0xE4ECF8, edgeColour = 0xFFE8B0, glows = true,
        },

        // ---------- ON TREES, ALL YEAR ----------
        // These rest on a trunk all day and never move. TreeBugs picks them when the day starts.
        // Keep them any time and any weather, so every tree it picks can have one.
        // They sit on dark pine and pale birch, so use strong colours that show up on both.
        new BugType
        {
            id = "bug.seven-spot-ladybird", name = "Seven-spot Ladybird",
            about = "Bright red so that birds know it tastes awful. Count the spots.",
            home = BugHome.OnTrees, rarity = Rarity.Common,
            fromHour = 0, toHour = 24,
            needs = BugWeather.Any, likes = BugWeather.Clear,
            smallest = .5f, biggest = .8f,
            shape = BugShape.Ladybird, bodyColour = 0x26262C, wingColour = 0xE2321E, edgeColour = 0x1C1C22,
        },
        new BugType
        {
            id = "bug.hawthorn-shield-bug", name = "Hawthorn Shield Bug",
            about = "A little green and red shield. It makes a dreadful smell if you bother it.",
            home = BugHome.OnTrees, rarity = Rarity.Common,
            fromHour = 0, toHour = 24,
            needs = BugWeather.Any, likes = BugWeather.Any,
            smallest = 1.2f, biggest = 1.7f,
            shape = BugShape.ShieldBug, bodyColour = 0x5CB83C, wingColour = 0x7ED052, edgeColour = 0xB8402E,
        },
        new BugType
        {
            id = "bug.cardinal-beetle", name = "Cardinal Beetle",
            about = "Scarlet from the neck down. It hunts for smaller things under loose bark.",
            home = BugHome.OnTrees, rarity = Rarity.Common,
            fromHour = 0, toHour = 24,
            needs = BugWeather.Any, likes = BugWeather.Any,
            smallest = 1.2f, biggest = 1.9f,
            shape = BugShape.BarkBeetle, bodyColour = 0x2A1C1C, wingColour = 0xD83A20, edgeColour = 0xE8543A,
        },
        new BugType
        {
            id = "bug.wasp-beetle", name = "Wasp Beetle",
            about = "Dressed as a wasp, but completely harmless.",
            home = BugHome.OnTrees, rarity = Rarity.Uncommon,
            fromHour = 0, toHour = 24,
            needs = BugWeather.Any, likes = BugWeather.Clear,
            smallest = .9f, biggest = 1.7f,
            shape = BugShape.BarkBeetle, bodyColour = 0x2C2A26, wingColour = 0x2C2A26, edgeColour = 0xFFD02E,
        },
        new BugType
        {
            id = "bug.merveille-du-jour", name = "Merveille du Jour",
            about = "A minty green moth that thinks it is hidden. On lichen, it would be.",
            home = BugHome.OnTrees, rarity = Rarity.Uncommon,
            fromHour = 0, toHour = 24,
            needs = BugWeather.Any, likes = BugWeather.Misty,
            smallest = 4, biggest = 5.2f,
            shape = BugShape.RestingMoth, bodyColour = 0xC8F0CC, wingColour = 0x86DCA4, edgeColour = 0x24443A,
        },
        new BugType
        {
            id = "bug.red-underwing", name = "Red Underwing",
            about = "Grey and forgettable, until you spot the scarlet underneath.",
            home = BugHome.OnTrees, rarity = Rarity.Rare,
            fromHour = 0, toHour = 24,
            needs = BugWeather.Any, likes = BugWeather.Calm,
            smallest = 6.5f, biggest = 8,
            shape = BugShape.RestingMoth, bodyColour = 0x9A96A4, wingColour = 0xB0ACBC, edgeColour = 0xE83A34,
        },
        new BugType
        {
            id = "bug.purple-emperor", name = "Purple Emperor",
            about = "The king of the woods, down from the treetops to sip sap. Hardly anyone gets this close.",
            home = BugHome.OnTrees, rarity = Rarity.Legendary,
            fromHour = 0, toHour = 24,
            needs = BugWeather.Any, likes = BugWeather.Clear,
            smallest = 7.5f, biggest = 9.2f,
            shape = BugShape.RestingMoth, bodyColour = 0x4A3A78, wingColour = 0x7A48E0, edgeColour = 0xF6F2FF,
        },
        new BugType
        {
            id = "bug.lanternback-beetle", name = "Lanternback Beetle",
            about = "Golden bands glow across its back, as if someone left a light on inside.",
            home = BugHome.OnTrees, rarity = Rarity.Mythic,
            fromHour = 0, toHour = 24,
            needs = BugWeather.Any, likes = BugWeather.Any,
            smallest = 2.5f, biggest = 4,
            shape = BugShape.BarkBeetle, bodyColour = 0x2848B0, wingColour = 0x3A6CE8, edgeColour = 0xFFE0A0, glows = true,
        },
    };
}
