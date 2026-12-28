// Every tool in the game. None means empty hands, which is how the player usually walks around.
public enum ToolKind { None, Pickaxe, Net, Shovel }

// Everything that needs a tool.
public enum ToolJob { CatchBug, Dig, BreakRock }

public sealed class ToolType
{
    public ToolKind kind;
    // A small pixel picture. Each # is one filled square.
    public string[] icon;
}

// The tools from the first supply crate, and which one each job uses.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class ToolBook
{
    // The player never chooses a tool. Whatever they click asks HeldTools for one of these jobs.
    public static ToolKind For(ToolJob job)
    {
        switch (job)
        {
            case ToolJob.CatchBug:
                return ToolKind.Net;
            case ToolJob.Dig:
                return ToolKind.Shovel;
            default:
                // Ready for mining. There are no rocks to break yet.
                return ToolKind.Pickaxe;
        }
    }

    // In the order the inventory shows them. HeldTools keeps its models in the same order.
    public static readonly ToolType[] All =
    {
        new() { kind = ToolKind.Pickaxe, icon = new[]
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
        new() { kind = ToolKind.Net, icon = new[]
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
        new() { kind = ToolKind.Shovel, icon = new[]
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
