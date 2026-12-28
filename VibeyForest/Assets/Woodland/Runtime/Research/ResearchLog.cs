using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// One bug or bone, on its way to the research contact. Ids start with the group, such as "bone.",
// so nothing else is needed to tell them apart.
[Serializable]
public sealed class Specimen
{
    public string id;
    // In centimetres.
    public float size;
}

// One line of the morning letter.
[Serializable]
public sealed class StudyResult
{
    public string id;
    public float size;
    public bool isNew;
    public int credits;
}

// Everything dropped off at one site today.
[Serializable]
public sealed class SiteSave
{
    public ItemKind kind;
    public List<Specimen> finds = new();
}

[Serializable]
public sealed class ResearchSave
{
    public int credits;
    // Only in older saves, from when everything went in one crate. Loading moves these to their own sites.
    public List<Specimen> bag = new();
    public List<Specimen> crate = new();
    // Waiting for tonight.
    public List<SiteSave> sites = new();
    // Every kind the contact has studied so far.
    public List<string> studied = new();
    // The letter that hasn't been read yet. Empty when there isn't one.
    public List<StudyResult> letter = new();
}

// Remembers what is waiting at every deposit site, the letter and the credits between runs.
// The collection log is separate, so handing a bug in never changes its card.
public sealed class ResearchLog : MonoBehaviour
{
    public ForestTime clock;
    public Inventory inventory;

    ResearchSave save = new();
    // 0 means the day hasn't been checked yet.
    int day;

    static string FilePath => Path.Combine(Application.persistentDataPath, "research.json");

    public int Credits => save.credits;
    public bool HasLetter => save.letter.Count > 0;

    void OnEnable()
    {
        Load();
    }

    // Sleeping and the F1 day buttons all end up here.
    void LateUpdate()
    {
        // The automated walk check skips through days, and must not touch the player's save.
        if (clock.walker.testing)
        {
            return;
        }
        // Jumping back a day with F1 counts too, or a full site would stay full.
        if (day != 0 && clock.Day != day)
        {
            StudyFinds();
        }
        day = clock.Day;
    }

    // Every site is emptied at night, so this is also how many were dropped off today.
    public int WaitingCount(ItemKind kind)
    {
        return FindSite(save, kind).finds.Count;
    }

    // Moves finds of one kind from the inventory to their site. DepositSite decides how many fit.
    public void DropOff(ItemKind kind, int most)
    {
        foreach (InventoryItem item in inventory.Take(kind, most))
        {
            Specimen find = new();
            find.id = item.id;
            find.size = item.size;
            FindSite(save, kind).finds.Add(find);
        }
        Save();
    }

    // Makes an empty one the first time a new kind is used.
    static SiteSave FindSite(ResearchSave save, ItemKind kind)
    {
        foreach (SiteSave site in save.sites)
        {
            if (site.kind == kind)
            {
                return site;
            }
        }
        SiteSave made = new();
        made.kind = kind;
        save.sites.Add(made);
        return made;
    }

    // Older saves kept bugs and bones together in one crate.
    public static void SortOldCrate(ResearchSave save)
    {
        save.crate.AddRange(save.bag);
        foreach (Specimen find in save.crate)
        {
            ItemKind kind = ItemKind.Bug;
            if (BoneBook.Find(find.id) != null)
            {
                kind = ItemKind.Bone;
            }
            FindSite(save, kind).finds.Add(find);
        }
        save.bag.Clear();
        save.crate.Clear();
    }

    // Returns false when there aren't enough credits.
    public bool Spend(int amount)
    {
        if (amount > save.credits)
        {
            return false;
        }
        save.credits -= amount;
        Save();
        return true;
    }

    public void AddCredits(int amount)
    {
        save.credits += amount;
        Save();
    }

    // Turns everything at every site into lines of the next letter.
    // CampSetup also calls this for the first night, because the day number doesn't change then.
    public void StudyFinds()
    {
        List<Specimen> finds = new();
        foreach (SiteSave site in save.sites)
        {
            finds.AddRange(site.finds);
            site.finds.Clear();
        }
        if (finds.Count == 0)
        {
            return;
        }
        // Biggest first, so the first-time bonus goes to the best one.
        finds.Sort((a, b) => b.size.CompareTo(a.size));
        foreach (Specimen find in finds)
        {
            if (!ResearchPay.IsKnown(find.id))
            {
                continue;
            }
            StudyResult result = new();
            result.id = find.id;
            result.size = find.size;
            result.isNew = !save.studied.Contains(find.id);
            result.credits = ResearchPay.Credits(find.id, find.size, result.isNew);
            if (result.isNew)
            {
                save.studied.Add(find.id);
            }
            // An unread letter just gets longer, so no credits are lost.
            save.letter.Add(result);
        }
        Save();
    }

    // Pays the credits and hands over the letter's lines, best paid first.
    public List<StudyResult> TakeLetter()
    {
        List<StudyResult> lines = save.letter;
        lines.Sort((a, b) => b.credits.CompareTo(a.credits));
        foreach (StudyResult line in lines)
        {
            save.credits += line.credits;
        }
        save.letter = new List<StudyResult>();
        Save();
        return lines;
    }

    // "2 bugs" or "1 bone".
    public static string CountText(ItemKind kind, int count)
    {
        string text = count + " " + kind.ToString().ToLowerInvariant();
        if (count != 1)
        {
            text += "s";
        }
        return text;
    }

    // "2 bugs", "1 bone", or "3 finds" when they are mixed.
    public static string FindCountText(List<string> ids)
    {
        int bones = 0;
        foreach (string id in ids)
        {
            if (BoneBook.Find(id) != null)
            {
                bones++;
            }
        }
        string word = "find";
        if (bones == ids.Count)
        {
            word = "bone";
        }
        else if (bones == 0)
        {
            word = "bug";
        }
        if (ids.Count != 1)
        {
            word += "s";
        }
        return ids.Count + " " + word;
    }

    void Save()
    {
        try
        {
            File.WriteAllText(FilePath, JsonUtility.ToJson(save, true));
        }
        catch (Exception problem)
        {
            Debug.LogWarning("The research could not be saved: " + problem.Message);
        }
    }

    void Load()
    {
        save = new ResearchSave();
        if (!File.Exists(FilePath))
        {
            return;
        }
        try
        {
            ResearchSave loaded = JsonUtility.FromJson<ResearchSave>(File.ReadAllText(FilePath));
            if (loaded != null)
            {
                save = loaded;
                SortOldCrate(save);
            }
        }
        catch (Exception problem)
        {
            // Keep the damaged file, so the next save doesn't wipe it.
            Debug.LogWarning("The research could not be read: " + problem.Message);
            File.Copy(FilePath, FilePath + ".damaged", true);
        }
    }
}
