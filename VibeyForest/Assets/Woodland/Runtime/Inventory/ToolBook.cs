// One tool from the first supply crate.
public sealed class ToolType
{
    public string name;
    // A small pixel picture. Each # is one filled square.
    public string[] icon;
}

// Every tool, in the order they are shown. Only the net does something so far.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class ToolBook
{
    public static readonly ToolType[] All =
    {
        new() { name = "Pickaxe", icon = new[]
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
        new() { name = "Bug net", icon = new[]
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
        new() { name = "Shovel", icon = new[]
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
}
