using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class UpgradeSave
{
    public List<string> owned = new();
}

// Remembers which upgrades have been ordered. Each upgrade's effect lives with the thing it changes.
public sealed class CampUpgrades : MonoBehaviour
{
    const string FileName = "upgrades";

    public ResearchLog research;

    UpgradeSave save = new();

    void OnEnable()
    {
        save = SaveFile.Read<UpgradeSave>(FileName);
    }

    // Waits for Start, so the credits have been loaded by now.
    void Start()
    {
        // The automated walk check must not touch the player's save.
        if (research.clock.walker.testing)
        {
            return;
        }
        int refund = RemovePockets(save);
        if (refund > 0)
        {
            SaveFile.Write(FileName, save);
            research.AddCredits(refund);
        }
    }

    // Two old upgrades made the inventory bigger. It has no limit now, so they are taken away.
    // Returns what they cost, to give back.
    public static int RemovePockets(UpgradeSave save)
    {
        int refund = 0;
        if (save.owned.Remove("pocket-1"))
        {
            refund += 80;
        }
        if (save.owned.Remove("pocket-2"))
        {
            refund += 160;
        }
        return refund;
    }

    public bool Has(string id)
    {
        return save.owned.Contains(id);
    }

    public void Buy(UpgradeType upgrade)
    {
        if (Has(upgrade.id))
        {
            return;
        }
        if (research.Spend(upgrade.cost))
        {
            save.owned.Add(upgrade.id);
            SaveFile.Write(FileName, save);
        }
    }

    // Restarting the opening takes them away again.
    public void Clear()
    {
        save.owned.Clear();
        SaveFile.Write(FileName, save);
    }
}
