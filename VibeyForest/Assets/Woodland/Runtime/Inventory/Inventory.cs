using System;
using System.Collections.Generic;
using UnityEngine;

// Add new kinds of item to the end, because these are saved as numbers.
public enum ItemKind { Bug }

// One space in the bar. It holds a few of the same thing.
[Serializable]
public sealed class InventorySpace
{
    public ItemKind kind;
    public string id;
    // One entry for each item. In centimetres for bugs.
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
    [Tooltip("How many of the same thing fit in one space.")]
    [Min(1)] public int mostPerSpace = 5;

    InventorySave save = new();

    public List<InventorySpace> Spaces => save.spaces;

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
    }

    // Returns false when there is no room.
    public bool Add(ItemKind kind, string id, float size)
    {
        InventorySpace space = FindRoom(kind, id);
        if (space == null)
        {
            if (save.spaces.Count >= SpaceCount)
            {
                return false;
            }
            space = new InventorySpace();
            space.kind = kind;
            space.id = id;
            save.spaces.Add(space);
        }
        space.sizes.Add(size);
        SaveFile.Write(FileName, save);
        return true;
    }

    // A space that already has this item and isn't full yet.
    InventorySpace FindRoom(ItemKind kind, string id)
    {
        foreach (InventorySpace space in save.spaces)
        {
            if (space.kind == kind && space.id == id && space.sizes.Count < mostPerSpace)
            {
                return space;
            }
        }
        return null;
    }

    public int Count(ItemKind kind)
    {
        int count = 0;
        foreach (InventorySpace space in save.spaces)
        {
            if (space.kind == kind)
            {
                count += space.sizes.Count;
            }
        }
        return count;
    }

    // Empties every space with this kind of item and hands them over.
    public List<InventorySpace> TakeAll(ItemKind kind)
    {
        List<InventorySpace> taken = new();
        List<InventorySpace> left = new();
        foreach (InventorySpace space in save.spaces)
        {
            if (space.kind == kind)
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
