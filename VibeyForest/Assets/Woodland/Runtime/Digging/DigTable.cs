using System.Collections.Generic;
using UnityEngine;

// The kinds of thing that can come out of the ground.
public enum DigKind { Bone }

public sealed class DigChance
{
    public DigKind kind;
    // Compared with the others in the list, so they don't have to add up to anything.
    public float weight;
}

// Decides what a glowing crack holds. To add a new kind of thing, give it a line in All and a case in Left,
// then tell DigSpots what to do with it.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class DigTable
{
    public static readonly DigChance[] All =
    {
        new() { kind = DigKind.Bone, weight = 100 },
    };

    // How many of one kind can still be dug up. Each bone is only found once.
    // For something that never runs out, return a big number.
    static int Left(DigKind kind, CollectionLog log)
    {
        switch (kind)
        {
            case DigKind.Bone:
                return BoneBook.Missing(log).Count;
            default:
                return 0;
        }
    }

    // There are never more cracks than this, so none of them is empty.
    public static int TotalLeft(CollectionLog log)
    {
        int total = 0;
        foreach (DigChance chance in All)
        {
            total += Left(chance.kind, log);
        }
        return total;
    }

    // Every roll goes from 0 to 1. Only call these when there is something left.
    public static DigKind RollKind(CollectionLog log, float roll)
    {
        List<DigChance> possible = new();
        float total = 0;
        foreach (DigChance chance in All)
        {
            if (Left(chance.kind, log) > 0)
            {
                possible.Add(chance);
                total += chance.weight;
            }
        }
        float left = roll * total;
        foreach (DigChance chance in possible)
        {
            left -= chance.weight;
            if (left < 0)
            {
                return chance.kind;
            }
        }
        // Only when the roll is exactly 1.
        return possible[possible.Count - 1].kind;
    }

    // Any bone that isn't in the book yet. They are all equally likely.
    public static BoneType RollBone(CollectionLog log, float roll)
    {
        List<BoneType> missing = BoneBook.Missing(log);
        int index = Mathf.FloorToInt(roll * missing.Count);
        return missing[Mathf.Min(index, missing.Count - 1)];
    }
}
