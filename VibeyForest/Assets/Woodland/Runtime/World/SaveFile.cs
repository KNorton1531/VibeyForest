using System;
using System.IO;
using UnityEngine;

// Reads and writes one small save file in the player's save folder.
public static class SaveFile
{
    public static void Write(string name, object save)
    {
        try
        {
            File.WriteAllText(FilePath(name), JsonUtility.ToJson(save, true));
        }
        catch (Exception problem)
        {
            Debug.LogWarning(name + " could not be saved: " + problem.Message);
        }
    }

    // Returns a fresh save when there isn't one yet.
    public static T Read<T>(string name) where T : class, new()
    {
        string path = FilePath(name);
        if (!File.Exists(path))
        {
            return new T();
        }
        try
        {
            T loaded = JsonUtility.FromJson<T>(File.ReadAllText(path));
            if (loaded != null)
            {
                return loaded;
            }
        }
        catch (Exception problem)
        {
            // Keep the damaged file, so the next save doesn't wipe it.
            Debug.LogWarning(name + " could not be read: " + problem.Message);
            File.Copy(path, path + ".damaged", true);
        }
        return new T();
    }

    static string FilePath(string name)
    {
        return Path.Combine(Application.persistentDataPath, name + ".json");
    }
}
