using System;
using System.Collections.Generic;
using UnityEngine;

// Add new kinds of item to the end, because these are saved as numbers.
public enum ItemKind { Bug }

// One space in the bar. It always holds a single item.
[Serializable]
public sealed class InventorySpace
{
    public ItemKind kind;
    public string id;
    // In centimetres for bugs.
    public float size;
    // Only in saves from when a space could hold a stack. Loading splits these up.
    public List<float> sizes = new();
}

[Serializable]
public sealed class InventorySave
{
    public List<InventorySpace> spaces = new();
}

// Everything the player is carrying. Tools are kept separately and never take up a space.
public sealed class Inventory : MonoBehaviour
{
    const string FileName = "inventory";

    public CampUpgrades upgrades;
    [Min(1)] public int startSpaces = 3;

    InventorySave save = new();

    public List<InventorySpace> Spaces => save.spaces;
    public bool IsFull => save.spaces.Count >= SpaceCount;

    public int SpaceCount
    {
        get
        {
            int count = startSpaces;
            if (upgrades.Has(UpgradeBook.FirstPocket))
            {
                count++;
            }
            if (upgrades.Has(UpgradeBook.SecondPocket))
            {
                count++;
            }
            return count;
        }
    }

    void OnEnable()
    {
        save = SaveFile.Read<InventorySave>(FileName);
        SplitStacks();
    }

    // Older saves kept up to five of the same bug in one space. Give each its own, so none are lost.
    // This can fill more spaces than the player has, and the bar shows the extra ones.
    void SplitStacks()
    {
        List<InventorySpace> split = new();
        foreach (InventorySpace space in save.spaces)
        {
            if (space.sizes.Count == 0)
            {
                split.Add(space);
                continue;
            }
            foreach (float size in space.sizes)
            {
                split.Add(MakeSpace(space.kind, space.id, size));
            }
        }
        save.spaces = split;
    }

    static InventorySpace MakeSpace(ItemKind kind, string id, float size)
    {
        InventorySpace space = new();
        space.kind = kind;
        space.id = id;
        space.size = size;
        return space;
    }

    // Returns false when there is no room.
    public bool Add(ItemKind kind, string id, float size)
    {
        if (IsFull)
        {
            return false;
        }
        save.spaces.Add(MakeSpace(kind, id, size));
        SaveFile.Write(FileName, save);
        return true;
    }

    public int Count(ItemKind kind)
    {
        int count = 0;
        foreach (InventorySpace space in save.spaces)
        {
            if (space.kind == kind)
            {
                count++;
            }
        }
        return count;
    }

    // Takes out this kind of item, oldest first, and hands them over. Anything past the limit stays.
    public List<InventorySpace> Take(ItemKind kind, int most)
    {
        List<InventorySpace> taken = new();
        List<InventorySpace> left = new();
        foreach (InventorySpace space in save.spaces)
        {
            if (space.kind == kind && taken.Count < most)
            {
                taken.Add(space);
            }
            else
            {
                left.Add(space);
            }
        }
        save.spaces = left;
        SaveFile.Write(FileName, save);
        return taken;
    }
}
