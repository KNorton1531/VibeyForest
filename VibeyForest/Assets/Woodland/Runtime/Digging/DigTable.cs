using System.Collections.Generic;

// One kind of thing that can come out of the ground.
public sealed class DigChance
{
    public ItemKind kind;
    // Compared with the others in the list, so they don't have to add up to anything.
    public float weight;
}

// Decides what a glowing crack holds. To add a new kind of thing, give it a line here,
// then tell DigSpots what to do with it.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class DigTable
{
    // Bones the player hasn't found yet are this many times as likely as the others.
    public const float NewBoneBonus = 3;

    public static readonly DigChance[] All =
    {
        new() { kind = ItemKind.Bone, weight = 100 },
    };

    // Every roll goes from 0 to 1.
    public static ItemKind RollKind(float roll)
    {
        float total = 0;
        foreach (DigChance chance in All)
        {
            total += chance.weight;
        }
        float left = roll * total;
        foreach (DigChance chance in All)
        {
            left -= chance.weight;
            if (left < 0)
            {
                return chance.kind;
            }
        }
        // Only when the roll is exactly 1.
        return All[All.Length - 1].kind;
    }

    public static BoneType RollBone(CollectionLog log, float roll)
    {
        List<BoneType> bones = BoneBook.All;
        float total = 0;
        foreach (BoneType bone in bones)
        {
            total += BoneWeight(bone, log);
        }
        float left = roll * total;
        foreach (BoneType bone in bones)
        {
            left -= BoneWeight(bone, log);
            if (left < 0)
            {
                return bone;
            }
        }
        return bones[bones.Count - 1];
    }

    static float BoneWeight(BoneType bone, CollectionLog log)
    {
        if (log.Find(bone.id) == null)
        {
            return NewBoneBonus;
        }
        else
        {
            return 1;
        }
    }
}
