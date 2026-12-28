using UnityEngine;

// How many research credits a bug is worth. Nothing here touches the scene, so the numbers are easy to change.
public static class ResearchPay
{
    // The first of each kind the contact ever studies pays this many times more.
    public const float FirstTimeBonus = 3;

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

    public static int Credits(BugType bug, float size, bool isNew)
    {
        // 0 for the smallest of its kind and 1 for the biggest.
        float bigness = Mathf.InverseLerp(bug.smallest, bug.biggest, size);
        float pay = BasePay(bug.rarity) * (1 + bigness);
        if (isNew)
        {
            pay *= FirstTimeBonus;
        }
        return Mathf.RoundToInt(pay);
    }

    // Returns null if the bug is no longer in the game.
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
