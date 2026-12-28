using System.Collections.Generic;
using UnityEngine;

// A spot on a tree trunk where a bug can rest.
[System.Serializable]
public sealed class TreePerch
{
    public Vector3 spot;
    // Points straight out of the bark.
    public Vector3 outward;
}

// Puts a few resting bugs on tree trunks. They stay until they are caught or the day or season changes.
// Forest > Install Tree Bugs finds the perches and saves them in order around the trail.
public sealed class TreeBugs : MonoBehaviour
{
    public ForestTime clock;
    public BugSpawner spawner;
    [Tooltip("How many trees have a bug on them each day.")]
    [Min(0)] public int bugsPerDay = 8;
    public TreePerch[] perches;

    readonly List<Bug> resting = new();
    int day;
    Season season;
    bool needsRefill = true;

    // Used by a new day, a new season, restarting the opening and the F1 button.
    public void Refill()
    {
        needsRefill = true;
    }

    // Runs after ForestTime has worked out the new day's weather.
    void LateUpdate()
    {
        // The automated walk check needs an empty forest.
        if (clock.walker.testing)
        {
            return;
        }
        if (clock.Day != day || clock.Current != season)
        {
            Refill();
        }
        if (needsRefill)
        {
            needsRefill = false;
            day = clock.Day;
            season = clock.Current;
            RemoveBugs();
            PlaceBugs();
        }
    }

    void RemoveBugs()
    {
        foreach (Bug bug in resting)
        {
            // Caught bugs are already gone.
            if (bug != null)
            {
                spawner.Remove(bug);
            }
        }
        resting.Clear();
    }

    // Splits the trail into equal parts and uses one tree in each, so the bugs are spread out.
    void PlaceBugs()
    {
        int count = Mathf.Min(bugsPerDay, perches.Length);
        for (int i = 0; i < count; i++)
        {
            int first = i * perches.Length / count;
            int end = (i + 1) * perches.Length / count;
            resting.Add(spawner.SpawnOnTree(perches[Random.Range(first, end)]));
        }
    }

    // The nearest perch without a bug on it, or null if there isn't one this close. Used by the F9 test key.
    public TreePerch FindFree(Vector3 position, float furthest)
    {
        TreePerch best = null;
        foreach (TreePerch perch in perches)
        {
            float distance = Vector3.Distance(perch.spot, position);
            if (distance < furthest && !IsTaken(perch))
            {
                best = perch;
                furthest = distance;
            }
        }
        return best;
    }

    bool IsTaken(TreePerch perch)
    {
        foreach (Bug bug in spawner.Bugs)
        {
            if (bug != null && Vector3.Distance(bug.transform.position, perch.spot) < .3f)
            {
                return true;
            }
        }
        return false;
    }
}
