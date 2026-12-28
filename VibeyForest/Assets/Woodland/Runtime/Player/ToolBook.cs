// Every tool in the game. None means empty hands, which is how the player usually walks around.
public enum ToolKind { None, Pickaxe, Net, Shovel }

// Everything that needs a tool.
public enum ToolJob { CatchBug, Dig, BreakRock }

// The tools from the supply crate, and which one each job uses.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class ToolBook
{
    // HeldTools keeps its models in this order.
    public static readonly ToolKind[] All = { ToolKind.Pickaxe, ToolKind.Net, ToolKind.Shovel };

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
}
