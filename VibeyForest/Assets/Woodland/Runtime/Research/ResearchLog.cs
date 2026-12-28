using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// One caught bug, on its way to the research contact.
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

[Serializable]
public sealed class ResearchSave
{
    public int credits;
    // Only in saves from before the inventory bar. Anything left in here goes in the crate.
    public List<Specimen> bag = new();
    // Waiting for tonight.
    public List<Specimen> crate = new();
    // Every kind the contact has studied so far.
    public List<string> studied = new();
    // The letter that hasn't been read yet. Empty when there isn't one.
    public List<StudyResult> letter = new();
}

// Remembers the crate, the letter and the credits between runs.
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
    public int BagCount => inventory.Count(ItemKind.Bug);
    public int CrateCount => save.crate.Count;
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
        if (day != 0 && clock.Day > day)
        {
            StudyCrate();
        }
        day = clock.Day;
    }

    // Moves every bug from the inventory into the crate.
    public void PackCrate()
    {
        foreach (InventorySpace space in inventory.TakeAll(ItemKind.Bug))
        {
            foreach (float size in space.sizes)
            {
                Specimen bug = new();
                bug.id = space.id;
                bug.size = size;
                save.crate.Add(bug);
            }
        }
        Save();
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

    // For the F1 button.
    public void AddTestCredits(int amount)
    {
        save.credits += amount;
        Save();
    }

    // Turns everything in the crate into lines of the next letter.
    void StudyCrate()
    {
        if (save.crate.Count == 0)
        {
            return;
        }
        // Biggest first, so the first-time bonus goes to the best one.
        save.crate.Sort((a, b) => b.size.CompareTo(a.size));
        foreach (Specimen bug in save.crate)
        {
            BugType type = ResearchPay.FindBug(bug.id);
            if (type == null)
            {
                continue;
            }
            StudyResult result = new();
            result.id = bug.id;
            result.size = bug.size;
            result.isNew = !save.studied.Contains(bug.id);
            result.credits = ResearchPay.Credits(type, bug.size, result.isNew);
            if (result.isNew)
            {
                save.studied.Add(bug.id);
            }
            // An unread letter just gets longer, so no credits are lost.
            save.letter.Add(result);
        }
        save.crate.Clear();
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

    public static string BugCountText(int count)
    {
        if (count == 1)
        {
            return "1 bug";
        }
        else
        {
            return count + " bugs";
        }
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
                save.crate.AddRange(save.bag);
                save.bag.Clear();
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
