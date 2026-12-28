// Something the player can order on the laptop.
public sealed class UpgradeType
{
    // Saved, so never change an id once it's in the game.
    public string id;
    public string name;
    public string about;
    public int cost;
}

// Every upgrade, in the order the laptop shows them.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class UpgradeBook
{
    public const string LongNet = "net-long";
    public const string BigFire = "fire-big";

    public static readonly UpgradeType[] All =
    {
        new() { id = LongNet, name = "Longer net", about = "Catch bugs from a step further away.", cost = 60 },
        new() { id = BigFire, name = "Bigger campfire", about = "The glow draws rarer bugs to the island.",
            cost = 150 }
    };
}
