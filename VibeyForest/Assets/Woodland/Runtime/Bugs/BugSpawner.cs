using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Rolls for a new bug every few seconds and places it near the player.
// BugOdds decides which bug turns up.
public sealed class BugSpawner : MonoBehaviour
{
    public ForestTime clock;
    public ForestWalker walker;
    public Collider ground;
    public Material material;
    public CampUpgrades upgrades;

    [Header("How many")]
    [Min(0)] public int mostAtOnce = 7;
    [Min(.5f)] public float secondsBetweenRolls = 6;
    [Tooltip("A bug leaves after this long.")]
    [Min(5)] public float staySeconds = 90;

    [Tooltip("How many times more likely rare bugs are with the bigger campfire.")]
    [Min(1)] public float bigFireBonus = 1.5f;

    [Header("Where")]
    [Min(1)] public float nearest = 8;
    [Min(2)] public float furthest = 18;
    [Tooltip("Bugs further away than this leave.")]
    [Min(5)] public float forgetDistance = 35;
    [Tooltip("How far a bug roams from where it appeared.")]
    [Min(1)] public float wanderRadius = 4;
    [Tooltip("Ground lower than this counts as near the lake. The water is at 0 and camp is at 5.7.")]
    public float lakeHeight = 2.5f;

    [Header("Looks")]
    [Tooltip("How much bigger than life bugs are drawn. The size in the log stays real.")]
    [Min(1)] public float drawScale = 3;

    readonly List<Bug> bugs = new();
    float nextRoll;
    int nextTest;

    public List<Bug> Bugs => bugs;

    void Update()
    {
        // The automated walk check needs an empty forest.
        if (walker.testing)
        {
            return;
        }
        RemoveOldBugs();
        Keyboard keys = Keyboard.current;
        if (keys != null && keys.f9Key.wasPressedThisFrame)
        {
            SpawnTest();
        }
        if (Time.time < nextRoll)
        {
            return;
        }
        nextRoll = Time.time + secondsBetweenRolls;
        if (CountFlying() < mostAtOnce)
        {
            BugType type = BugOdds.Roll(ReadConditions(), Random.value);
            if (type != null && FindSpot(type, out Vector3 spot))
            {
                Spawn(type, spot, false);
            }
        }
    }

    // Bugs from under stones and on trees don't take up room for flying ones.
    int CountFlying()
    {
        int count = 0;
        foreach (Bug bug in bugs)
        {
            if (bug != null && bug.Type != null && bug.Type.home == BugHome.Air)
            {
                count++;
            }
        }
        return count;
    }

    // StoneField calls this when a stone was hiding something. The bug crawls off in the given direction.
    public Bug SpawnUnderStone(Vector3 spot, Vector3 direction)
    {
        BugType type = BugOdds.RollUnderStone(ReadConditions(), Random.value);
        Bug bug = Spawn(type, spot, false);
        bug.CrawlAway(direction);
        return bug;
    }

    // TreeBugs calls this for each tree it picks.
    public Bug SpawnOnTree(TreePerch perch)
    {
        BugType type = BugOdds.RollOnTree(ReadConditions(), Random.value);
        Bug bug = Spawn(type, perch.spot, false);
        bug.RestOn(perch);
        return bug;
    }

    public BugConditions ReadConditions()
    {
        ForestWeather weather = clock.Weather;
        BugConditions now = new();
        now.season = clock.Current;
        if (upgrades.Has(UpgradeBook.BigFire))
        {
            now.rareBonus = bigFireBonus;
        }
        now.hour = clock.Hour;
        now.falling = weather.Amounts.x;
        now.cloud = weather.Amounts.y;
        now.wind = weather.Amounts.z;
        now.mist = weather.Visibility.x;
        now.nearLake = FindGround(walker.transform.position, out float height) && height < lakeHeight;
        return now;
    }

    // Height of the ground, or the water surface over the lake. False when off the map.
    public bool FindGround(Vector3 spot, out float height)
    {
        Ray down = new(new Vector3(spot.x, 60, spot.z), Vector3.down);
        if (ground.Raycast(down, out RaycastHit hit, 120))
        {
            height = Mathf.Max(0, hit.point.y);
            return true;
        }
        else
        {
            height = 0;
            return false;
        }
    }

    bool FindSpot(BugType type, out Vector3 spot)
    {
        for (int i = 0; i < 12; i++)
        {
            float angle = Random.value * Mathf.PI * 2;
            float distance = Random.Range(nearest, furthest);
            spot = walker.transform.position + new Vector3(Mathf.Sin(angle), 0, Mathf.Cos(angle)) * distance;
            if (!FindGround(spot, out float height))
            {
                continue;
            }
            // An invisible wall runs along the waterline, so a bug over the lake could never be reached.
            if (height <= 0)
            {
                continue;
            }
            if (type.nearLake && height > lakeHeight)
            {
                continue;
            }
            spot.y = height + Random.Range(type.lowest, type.highest);
            if (!Physics.CheckSphere(spot, .3f))
            {
                return true;
            }
        }
        spot = Vector3.zero;
        return false;
    }

    Bug Spawn(BugType type, Vector3 spot, bool isTest)
    {
        GameObject thing = new(type.name);
        thing.transform.SetParent(transform);
        thing.transform.position = spot;
        Bug bug = thing.AddComponent<Bug>();
        bug.Begin(this, type, BugOdds.Size(type, Random.value, Random.value), isTest);
        bugs.Add(bug);
        return bug;
    }

    // F9 shows each bug in turn, right in front of the player, whatever the season or weather.
    void SpawnTest()
    {
        BugType type = BugBook.All[nextTest];
        nextTest = (nextTest + 1) % BugBook.All.Count;
        Vector3 forward = walker.transform.forward;
        Vector3 spot = walker.eyes.transform.position + forward * 3;
        // Bugs from under stones move down to the ground by themselves.
        Bug bug = Spawn(type, spot, true);
        if (type.home == BugHome.OnTrees)
        {
            TreePerch perch = null;
            TreeBugs trees = FindAnyObjectByType<TreeBugs>();
            if (trees != null)
            {
                perch = trees.FindFree(spot, 4);
            }
            if (perch == null)
            {
                // No tree close by, so show its back to the player in mid-air.
                perch = new TreePerch { spot = spot, outward = -forward };
            }
            bug.RestOn(perch);
        }
    }

    void RemoveOldBugs()
    {
        for (int i = bugs.Count - 1; i >= 0; i--)
        {
            Bug bug = bugs[i];
            if (bug == null)
            {
                bugs.RemoveAt(i);
                continue;
            }
            if (bug.Type != null && bug.Type.home == BugHome.OnTrees && !bug.IsTest)
            {
                // These wait all day. TreeBugs clears them away.
                continue;
            }
            float distance = Vector3.Distance(bug.transform.position, walker.transform.position);
            bool tooOld = Time.time > bug.LeaveTime;
            bool tooFar = distance > forgetDistance;
            bool wrongTime = !bug.IsTest && !BugOdds.IsActive(bug.Type, clock.Current, clock.Hour);
            if (bug.Type.home == BugHome.UnderStones)
            {
                // These only stay a short while, so let the player catch one even if the hour changes.
                wrongTime = false;
            }
            if (tooOld || tooFar || wrongTime)
            {
                bug.Leave();
            }
        }
    }

    public void Remove(Bug bug)
    {
        bugs.Remove(bug);
        Destroy(bug.gameObject);
    }
}
