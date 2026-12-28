public enum Rarity { Common, Uncommon, Rare, Legendary, Mythic }

public enum BugWeather { Any, Clear, Cloudy, Raining, Snowing, Misty, Windy, Calm }

// How the bug's body and wings are built. See BugModel.
// The second row crawls, so those have legs instead of wings. The last row rests flat against a tree.
public enum BugShape
{
    Butterfly, Moth, Dragonfly, Beetle, Fly,
    Woodlouse, GroundBeetle, LongBeetle, Centipede,
    Ladybird, ShieldBug, BarkBeetle, RestingMoth
}

// Where the bug is found. Each home has its own roll, so they never change each other's odds.
public enum BugHome { Air, UnderStones, OnTrees }

// How a flying bug moves. See Bug.
public enum BugFlight { Flutter, Dart, Drift, Buzz }

// Everything that makes one kind of bug different from another. The full list is in BugBook.
public sealed class BugType
{
    // Saved in the collection log, so never change an id once the bug is in the game.
    public string id;
    public string name;
    public string about;
    public BugHome home = BugHome.Air;
    // Only for flying bugs. The others turn up in every season.
    public Season season;
    public Rarity rarity;

    // When and where it appears. The hours can run past midnight, such as 20 to 3.
    public float fromHour;
    public float toHour;
    public bool nearLake;
    // It never appears without this weather.
    public BugWeather needs = BugWeather.Any;
    // It appears more often in this weather.
    public BugWeather likes = BugWeather.Any;

    // Wingspan in centimetres. Beetles and crawling bugs use body length instead.
    public float smallest;
    public float biggest;

    // Metres per second. Bugs on trees never move. The player walks at 3 and sprints at 4.8.
    public float speed;
    public BugFlight flight;
    // Metres above the ground. Crawling bugs ignore these.
    public float lowest = .6f;
    public float highest = 2;
    // It flies off when the player gets closer than this, in metres.
    public float shyDistance;

    public BugShape shape;
    public int bodyColour;
    public int wingColour;
    public int edgeColour;
    // Makes the edge colour shine like the campfire. Good for bugs that come out at night.
    public bool glows;
}
