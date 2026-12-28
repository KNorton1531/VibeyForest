using UnityEngine;

// How many research credits a find is worth. Nothing here touches the scene, so the numbers are easy to change.
public static class ResearchPay
{
    // The first of each kind the contact ever studies pays this many times more.
    public const float FirstTimeBonus = 3;
    // Every bone pays the same.
    public const float BonePay = 10;

    // For the smallest bug of its kind. The biggest one pays double.
    static float BasePay(Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Common:
                return 5;
            case Rarity.Uncommon:
                return 10;
            case Rarity.Rare:
                return 25;
            case Rarity.Legendary:
                return 75;
            default:
                return 200;
        }
    }

    // Works for anything that can go in the crate. Pays nothing for something that's no longer in the game.
    public static int Credits(string id, float size, bool isNew)
    {
        float pay = 0;
        BugType bug = FindBug(id);
        if (bug != null)
        {
            // 0 for the smallest of its kind and 1 for the biggest.
            float bigness = Mathf.InverseLerp(bug.smallest, bug.biggest, size);
            pay = BasePay(bug.rarity) * (1 + bigness);
        }
        else if (BoneBook.Find(id) != null)
        {
            pay = BonePay;
        }
        if (isNew)
        {
            pay *= FirstTimeBonus;
        }
        return Mathf.RoundToInt(pay);
    }

    // False if it was taken out of the game while it was in the crate.
    public static bool IsKnown(string id)
    {
        return FindBug(id) != null || BoneBook.Find(id) != null;
    }

    // Returns null if the bug is no longer in the game, or if this isn't a bug.
    public static BugType FindBug(string id)
    {
        foreach (BugType bug in BugBook.All)
        {
            if (bug.id == id)
            {
                return bug;
            }
        }
        return null;
    }
}
