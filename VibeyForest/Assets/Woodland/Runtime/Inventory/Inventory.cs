using System;
using System.Collections.Generic;
using UnityEngine;

// Add new kinds of item to the end, because these are saved as numbers.
public enum ItemKind { Bug, Bone }

// One thing the player is carrying. Items never stack, because each has its own size.
[Serializable]
public sealed class InventoryItem
{
    public ItemKind kind;
    public string id;
    // In centimetres.
    public float size;
    // Only in saves from when a space could hold a stack. Loading splits these up.
    public List<float> sizes = new();
}

[Serializable]
public sealed class InventorySave
{
    // Called spaces because older saves use that name.
    public List<InventoryItem> spaces = new();
}

// Everything the player is carrying. There is no limit. Tools are kept separately, in HeldTools.
public sealed class Inventory : MonoBehaviour
{
    const string FileName = "inventory";

    InventorySave save = new();

    public List<InventoryItem> Items => save.spaces;

    void OnEnable()
    {
        save = SaveFile.Read<InventorySave>(FileName);
        SplitStacks(save);
    }

    // Older saves kept up to five of the same bug in one space. Give each its own, so none are lost.
    public static void SplitStacks(InventorySave save)
    {
        List<InventoryItem> split = new();
        foreach (InventoryItem item in save.spaces)
        {
            if (item.sizes.Count == 0)
            {
                split.Add(item);
                continue;
            }
            foreach (float size in item.sizes)
            {
                split.Add(MakeItem(item.kind, item.id, size));
            }
        }
        save.spaces = split;
    }

    static InventoryItem MakeItem(ItemKind kind, string id, float size)
    {
        InventoryItem item = new();
        item.kind = kind;
        item.id = id;
        item.size = size;
        return item;
    }

    public void Add(ItemKind kind, string id, float size)
    {
        save.spaces.Add(MakeItem(kind, id, size));
        SaveFile.Write(FileName, save);
    }

    // How many of one kind the player is carrying.
    public int Count(ItemKind kind)
    {
        int count = 0;
        foreach (InventoryItem item in save.spaces)
        {
            if (item.kind == kind)
            {
                count++;
            }
        }
        return count;
    }

    // Takes out items of one kind, oldest first, and hands them over. Everything else stays.
    public List<InventoryItem> Take(ItemKind kind, int most)
    {
        List<InventoryItem> taken = new();
        List<InventoryItem> kept = new();
        foreach (InventoryItem item in save.spaces)
        {
            if (item.kind == kind && taken.Count < most)
            {
                taken.Add(item);
            }
            else
            {
                kept.Add(item);
            }
        }
        save.spaces = kept;
        SaveFile.Write(FileName, save);
        return taken;
    }
}
