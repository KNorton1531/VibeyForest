using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public enum FindResult { New, Biggest, Normal }

// What the player has found of one thing.
[Serializable]
public sealed class CollectionRecord
{
    public string id;
    public int count;
    // In centimetres.
    public float biggest;
}

[Serializable]
public sealed class CollectionSave
{
    public List<CollectionRecord> records = new();
}

// Remembers every find between runs. It only knows ids and sizes, so fish or fossils can use it later.
public sealed class CollectionLog : MonoBehaviour
{
    // For testing. The books show everything while this is on, but nothing is saved.
    [NonSerialized] public bool showEverything;

    CollectionSave save = new();

    static string FilePath => Path.Combine(Application.persistentDataPath, "collection.json");

    void OnEnable()
    {
        Load();
    }

    // Returns null when it hasn't been found yet.
    public CollectionRecord Find(string id)
    {
        foreach (CollectionRecord record in save.records)
        {
            if (record.id == id)
            {
                return record;
            }
        }
        return null;
    }

    // True when the books should show it.
    public bool IsShown(string id)
    {
        return showEverything || Find(id) != null;
    }

    public FindResult Record(string id, float size)
    {
        FindResult result = FindResult.Normal;
        CollectionRecord record = Find(id);
        if (record == null)
        {
            record = new CollectionRecord();
            record.id = id;
            record.biggest = size;
            save.records.Add(record);
            result = FindResult.New;
        }
        else if (size > record.biggest)
        {
            record.biggest = size;
            result = FindResult.Biggest;
        }
        record.count++;
        Save();
        return result;
    }

    public static string SizeText(float size)
    {
        return size.ToString("0.0", CultureInfo.InvariantCulture) + " cm";
    }

    void Save()
    {
        try
        {
            File.WriteAllText(FilePath, JsonUtility.ToJson(save, true));
        }
        catch (Exception problem)
        {
            Debug.LogWarning("The collection log could not be saved: " + problem.Message);
        }
    }

    void Load()
    {
        save = new CollectionSave();
        if (!File.Exists(FilePath))
        {
            return;
        }
        try
        {
            CollectionSave loaded = JsonUtility.FromJson<CollectionSave>(File.ReadAllText(FilePath));
            if (loaded != null && loaded.records != null)
            {
                save = loaded;
            }
        }
        catch (Exception problem)
        {
            // Keep the damaged file, so the next save doesn't wipe it.
            Debug.LogWarning("The collection log could not be read: " + problem.Message);
            File.Copy(FilePath, FilePath + ".damaged", true);
        }
    }
}
