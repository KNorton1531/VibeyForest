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

    public bool Has(string id)
    {
        return save.owned.Contains(id);
    }

    public bool IsUnlocked(UpgradeType upgrade)
    {
        return upgrade.needs == null || Has(upgrade.needs);
    }

    public void Buy(UpgradeType upgrade)
    {
        if (Has(upgrade.id) || !IsUnlocked(upgrade))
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
