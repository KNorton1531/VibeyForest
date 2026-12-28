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

    // Season and time only. Bugs already flying leave when this stops being true.
    public static bool IsActive(BugType bug, Season season, float hour)
    {
        if (bug.season != season)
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

    // Percent chance of this bug per roll. Bugs of the same rarity share that rarity's chance,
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
            if (other.rarity == bug.rarity && CanAppear(other, now))
            {
                sharing++;
            }
        }
        float chance = RarityChance(bug.rarity) / sharing;
        if (bug.likes != BugWeather.Any && IsWeather(bug.likes, now))
        {
            chance *= LikedWeatherBonus;
        }
        return chance;
    }

    // Pass in a random number from 0 to 1. Returns null when nothing turns up this time.
    public static BugType Roll(BugConditions now, float random)
    {
        float total = 0;
        foreach (BugType bug in BugBook.All)
        {
            total += Chance(bug, now);
        }
        // When few bugs are about, the gap up to 100 means "nothing this time".
        // Without it, a mythic would always win at an hour when nothing else is awake.
        float roll = random * Mathf.Max(100, total);
        foreach (BugType bug in BugBook.All)
        {
            roll -= Chance(bug, now);
            if (roll < 0)
            {
                return bug;
            }
        }
        return null;
    }

    // Two random numbers from 0 to 1. Averaging them makes middle sizes normal and
    // very small or very big ones special.
    public static float Size(BugType bug, float first, float second)
    {
        return Mathf.Lerp(bug.smallest, bug.biggest, (first + second) / 2);
    }
}
