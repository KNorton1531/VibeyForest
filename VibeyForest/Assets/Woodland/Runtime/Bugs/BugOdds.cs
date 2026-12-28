using System.Collections.Generic;
using UnityEngine;

// What the world is like at the moment a bug might appear.
public sealed class BugConditions
{
    public Season season;
    public float hour;
    public bool nearLake;
    // These all go from 0 to 1.
    public float falling;
    public float cloud;
    public float wind;
    public float mist;
    // How many times more likely rare, legendary and mythic bugs are. The bigger campfire raises it.
    public float rareBonus = 1;
}

// The spawn rules. Nothing here touches the scene, so the numbers are easy to check and change.
public static class BugOdds
{
    // How many times more likely a bug is in the weather it likes.
    public const float LikedWeatherBonus = 3;

    // Percent chance per roll. These add up to 100.
    public static float RarityChance(Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Common:
                return 65;
            case Rarity.Uncommon:
                return 25;
            case Rarity.Rare:
                return 8;
            case Rarity.Legendary:
                return 1.6f;
            default:
                return .4f;
        }
    }

    public static bool IsWeather(BugWeather weather, BugConditions now)
    {
        switch (weather)
        {
            case BugWeather.Clear:
                return now.cloud < ForestWeather.CloudThreshold && now.falling <= 0;
            case BugWeather.Cloudy:
                return now.cloud >= ForestWeather.CloudThreshold;
            case BugWeather.Raining:
                return now.falling > 0 && now.season != Season.Winter;
            case BugWeather.Snowing:
                return now.falling > 0 && now.season == Season.Winter;
            case BugWeather.Misty:
                return now.mist > .1f;
            case BugWeather.Windy:
                return now.wind > .5f;
            case BugWeather.Calm:
                return now.wind < .35f;
            default:
                return true;
        }
    }

    // Season and time only. Bugs that are already out leave when this stops being true.
    public static bool IsActive(BugType bug, Season season, float hour)
    {
        if (bug.home == BugHome.Air && bug.season != season)
        {
            return false;
        }
        if (bug.fromHour < bug.toHour)
        {
            return hour >= bug.fromHour && hour < bug.toHour;
        }
        else
        {
            // Runs past midnight.
            return hour >= bug.fromHour || hour < bug.toHour;
        }
    }

    public static bool CanAppear(BugType bug, BugConditions now)
    {
        if (!IsActive(bug, now.season, now.hour))
        {
            return false;
        }
        if (bug.nearLake && !now.nearLake)
        {
            return false;
        }
        return IsWeather(bug.needs, now);
    }

    // Percent chance of this bug per roll. Bugs of the same home and rarity share that rarity's chance,
    // so adding more common bugs later never makes the mythic ones harder to find.
    public static float Chance(BugType bug, BugConditions now)
    {
        if (!CanAppear(bug, now))
        {
            return 0;
        }
        int sharing = 0;
        foreach (BugType other in BugBook.All)
        {
            if (other.home == bug.home && other.rarity == bug.rarity && CanAppear(other, now))
            {
                sharing++;
            }
        }
        float chance = RarityChance(bug.rarity) / sharing;
        if (bug.rarity >= Rarity.Rare)
        {
            chance *= now.rareBonus;
        }
        if (bug.likes != BugWeather.Any && IsWeather(bug.likes, now))
        {
            chance *= LikedWeatherBonus;
        }
        return chance;
    }

    static float TotalChance(BugHome home, BugConditions now)
    {
        float total = 0;
        foreach (BugType bug in BugBook.All)
        {
            if (bug.home == home)
            {
                total += Chance(bug, now);
            }
        }
        return total;
    }

    static BugType Pick(BugHome home, BugConditions now, float roll)
    {
        foreach (BugType bug in BugBook.All)
        {
            if (bug.home == home)
            {
                roll -= Chance(bug, now);
                if (roll < 0)
                {
                    return bug;
                }
            }
        }
        return null;
    }

    // Flying bugs. Pass in a random number from 0 to 1. Returns null when nothing turns up this time.
    public static BugType Roll(BugConditions now, float random)
    {
        float total = TotalChance(BugHome.Air, now);
        // When few bugs are about, the gap up to 100 means "nothing this time".
        // Without it, a mythic would always win at an hour when nothing else is awake.
        float roll = random * Mathf.Max(100, total);
        return Pick(BugHome.Air, now, roll);
    }

    // For a stone that does hide a bug, so this always finds one. StoneField decides how many stones do.
    public static BugType RollUnderStone(BugConditions now, float random)
    {
        return AlwaysPick(BugHome.UnderStones, now, random);
    }

    // For a tree that has a bug on it, so this always finds one too. TreeBugs decides how many trees do.
    public static BugType RollOnTree(BugConditions now, float random)
    {
        return AlwaysPick(BugHome.OnTrees, now, random);
    }

    static BugType AlwaysPick(BugHome home, BugConditions now, float random)
    {
        float total = TotalChance(home, now);
        BugType found = Pick(home, now, random * total);
        if (found == null)
        {
            // A roll of exactly 1 can land just past the end, so use the most common kind.
            found = Pick(home, now, 0);
        }
        return found;
    }

    // Two random numbers from 0 to 1. Averaging them makes middle sizes normal and
    // very small or very big ones special.
    public static float Size(BugType bug, float first, float second)
    {
        return Mathf.Lerp(bug.smallest, bug.biggest, (first + second) / 2);
    }
}
