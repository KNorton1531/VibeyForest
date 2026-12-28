// What the player can hold. None means empty hands.
public enum ToolKind { None, Pickaxe, Net, Shovel }

// One choice on the tool wheel.
public sealed class ToolType
{
    public ToolKind kind;
    public string name;
    // A small pixel picture. Each # is one filled square.
    public string[] icon;
}

// The tools from the first supply crate, and empty hands. Only the net does something so far.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class ToolBook
{
    public static readonly ToolType Hands = new() { kind = ToolKind.None, name = "Empty hands", icon = new[]
    {
        "....#.#.....",
        "..#.#.#.....",
        "..#.#.#.#...",
        "..#.#.#.#...",
        "..#.#.#.#...",
        "..#######...",
        "#.#######...",
        "##########..",
        ".########...",
        "..#######...",
        "...#####....",
        "...#####...."
    } };

    // In the order the bar shows them. HeldTools keeps its models in the same order.
    public static readonly ToolType[] All =
    {
        new() { kind = ToolKind.Pickaxe, name = "Pickaxe", icon = new[]
        {
            "...######...",
            ".#########..",
            "##....#####.",
            "#......####.",
            "......##.##.",
            ".....##..##.",
            "....##...##.",
            "...##.....#.",
            "..##......#.",
            ".##.........",
            "##..........",
            "#..........."
        } },
        new() { kind = ToolKind.Net, name = "Bug net", icon = new[]
        {
            ".....#####..",
            "....#.#.#.#.",
            "...#.#.#.#.#",
            "...##.#.#.##",
            "...#.#.#.#.#",
            "...##.#.#.##",
            "....#.#.#.#.",
            "....######..",
            "...##.......",
            "..##........",
            ".##.........",
            "##.........."
        } },
        new() { kind = ToolKind.Shovel, name = "Shovel", icon = new[]
        {
            ".........##.",
            "........####",
            ".........###",
            "........##..",
            ".......##...",
            "..#...##....",
            ".###.##.....",
            "######......",
            "######......",
            "#######.....",
            "######......",
            ".###........"
        } }
    };

    // Clockwise around the wheel, starting at the top.
    public static readonly ToolType[] Wheel = { All[1], All[0], Hands, All[2] };
}
