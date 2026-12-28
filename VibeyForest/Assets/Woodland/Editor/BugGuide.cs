using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Writes Docs/Collectables/Bugs.md from BugBook, so the guide always matches the game.
static class BugGuide
{
    [MenuItem("Forest/Update Bug Guide")]
    public static void Write()
    {
        string path = Path.GetFullPath(Path.Combine(Application.dataPath, "../../Docs/Collectables/Bugs.md"));
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllText(path, Build());
        Debug.Log("Bug guide written to " + path);
    }

    public static string Build()
    {
        StringBuilder text = new();
        Line(text, "# Bugs");
        Line(text, "");
        Line(text, "<!-- Made by Forest > Update Bug Guide in Unity. Edit BugBook.cs instead of this file. -->");
        Line(text, "");
        Line(text, "All " + BugBook.All.Count + " bugs in the game: " + Count(BugHome.Air) + " that fly, "
            + Count(BugHome.UnderStones) + " that hide under stones and " + Count(BugHome.OnTrees) + " that rest on trees. This page is made from `Runtime/Bugs/BugBook.cs`,"
            + " so change a bug there and then run **Forest → Update Bug Guide** in Unity.");
        Line(text, "");
        AddRarities(text);
        AddLevels(text);
        foreach (Season season in System.Enum.GetValues(typeof(Season)))
        {
            AddSeason(text, season);
        }
        AddUnderStones(text);
        AddOnTrees(text);
        AddNotes(text);
        return text.ToString();
    }

    static int Count(BugHome home)
    {
        int count = 0;
        foreach (BugType bug in BugBook.All)
        {
            if (bug.home == home)
            {
                count++;
            }
        }
        return count;
    }

    static void AddUnderStones(StringBuilder text)
    {
        // The chance is set on the Loose stones object in the scene.
        float chance = 30;
        StoneField field = Object.FindAnyObjectByType<StoneField>();
        if (field != null)
        {
            chance = field.bugChance;
        }
        Line(text, "## Under stones");
        Line(text, "");
        Line(text, "Lift a loose stone clear of its spot and there's a " + Number(chance) + "% chance of a bug underneath."
            + " Each stone is checked once a day, then settles back for the next morning. These bugs crawl instead of"
            + " flying, turn up in every season and burrow away after 40 seconds.");
        Line(text, "");
        Line(text, "When a stone does hide something, there is always a bug. The rarities above decide which one, shared"
            + " only between bugs under stones, so they never change the odds for flying bugs.");
        Line(text, "");
        Line(text, "| Bug | Rarity | Time | Likes | Size | Speed |");
        Line(text, "| --- | --- | --- | --- | --- | --- |");
        foreach (BugType bug in BugBook.All)
        {
            if (bug.home == BugHome.UnderStones)
            {
                string time = "Any time";
                if (bug.fromHour != 0 || bug.toHour != 24)
                {
                    time = Hour(bug.fromHour) + " to " + Hour(bug.toHour);
                }
                Line(text, "| **" + bug.name + "** | " + bug.rarity + " | " + time + " | " + bug.likes + " | "
                    + Number(bug.smallest) + " to " + Number(bug.biggest) + " cm | " + Number(bug.speed) + " m/s |");
            }
        }
        Line(text, "");
        foreach (BugType bug in BugBook.All)
        {
            if (bug.home == BugHome.UnderStones)
            {
                Line(text, "- **" + bug.name + ".** " + bug.about);
            }
        }
        Line(text, "");
    }

    static void AddOnTrees(StringBuilder text)
    {
        // The number is set on the Tree bugs object in the scene.
        int perDay = 8;
        TreeBugs trees = Object.FindAnyObjectByType<TreeBugs>();
        if (trees != null)
        {
            perDay = trees.bugsPerDay;
        }
        Line(text, "## On trees");
        Line(text, "");
        Line(text, "Each day, " + perDay + " trees near the trail have a bug resting on the trunk. They never move, turn up in"
            + " every season and stay until they are caught or the day or season changes. The trees are spread around the"
            + " trail and picked at random.");
        Line(text, "");
        Line(text, "The rarities above decide which bug it is, shared only between bugs on trees. **Likes** uses the"
            + " weather when the bugs are placed, which is usually 6 in the morning.");
        Line(text, "");
        Line(text, "| Bug | Rarity | Likes | Size |");
        Line(text, "| --- | --- | --- | --- |");
        foreach (BugType bug in BugBook.All)
        {
            if (bug.home == BugHome.OnTrees)
            {
                Line(text, "| **" + bug.name + "** | " + bug.rarity + " | " + bug.likes + " | "
                    + Number(bug.smallest) + " to " + Number(bug.biggest) + " cm |");
            }
        }
        Line(text, "");
        foreach (BugType bug in BugBook.All)
        {
            if (bug.home == BugHome.OnTrees)
            {
                Line(text, "- **" + bug.name + ".** " + bug.about);
            }
        }
        Line(text, "");
    }

    static void AddRarities(StringBuilder text)
    {
        Line(text, "## Rarity");
        Line(text, "");
        Line(text, "| Rarity | Chance per roll | In weather it likes |");
        Line(text, "| --- | --- | --- |");
        foreach (Rarity rarity in System.Enum.GetValues(typeof(Rarity)))
        {
            float chance = BugOdds.RarityChance(rarity);
            Line(text, "| " + rarity + " | " + Number(chance) + "% | "
                + Number(chance * BugOdds.LikedWeatherBonus) + " |");
        }
        Line(text, "");
        Line(text, "For flying bugs, the game rolls every few seconds while there is room for another. A bug can only be picked in its"
            + " season, at its time of day, in the weather it needs and near the lake if it lives there. Otherwise its"
            + " share is empty, and that roll may find nothing. Bugs of the same rarity split the chance between them.");
        Line(text, "");
        Line(text, "The last column is a weight out of 100. If everything about adds up to more than 100, all the chances"
            + " shrink to fit.");
        Line(text, "");
    }

    static void AddLevels(StringBuilder text)
    {
        Line(text, "## Levels");
        Line(text, "");
        Line(text, "Every bug has its own level, shown on its card. Catch more of the same bug to raise it. Levels don't do"
            + " anything else yet. The rule is in `Runtime/Collection/FindLevel.cs`.");
        Line(text, "");
        string levels = "| Level |";
        string line = "| --- |";
        string caught = "| Caught |";
        for (int level = 1; level <= FindLevel.Highest; level++)
        {
            levels += " " + level + " |";
            line += " --- |";
            caught += " " + FindLevel.FindsNeeded(level) + " |";
        }
        Line(text, levels);
        Line(text, line);
        Line(text, caught);
        Line(text, "");
    }

    static void AddSeason(StringBuilder text, Season season)
    {
        Line(text, "## " + season);
        Line(text, "");
        Line(text, "| Bug | Rarity | Time | Where | Needs | Likes | Size | Speed | Flight | Shy within |");
        Line(text, "| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |");
        foreach (BugType bug in BugBook.All)
        {
            if (bug.home != BugHome.Air || bug.season != season)
            {
                continue;
            }
            string where = "Anywhere";
            if (bug.nearLake)
            {
                where = "By the lake";
            }
            string shy = "Not shy";
            if (bug.shyDistance > 0)
            {
                shy = Number(bug.shyDistance) + " m";
            }
            Line(text, "| **" + bug.name + "** | " + bug.rarity + " | " + Hour(bug.fromHour) + " to " + Hour(bug.toHour)
                + " | " + where + " | " + bug.needs + " | " + bug.likes + " | " + Number(bug.smallest) + " to "
                + Number(bug.biggest) + " cm | " + Number(bug.speed) + " m/s | " + bug.flight + " | " + shy + " |");
        }
        Line(text, "");
        foreach (BugType bug in BugBook.All)
        {
            if (bug.home == BugHome.Air && bug.season == season)
            {
                Line(text, "- **" + bug.name + ".** " + bug.about);
            }
        }
        Line(text, "");
    }

    static void AddNotes(StringBuilder text)
    {
        Line(text, "## What the columns mean");
        Line(text, "");
        Line(text, "- **Size** is the wingspan, or the body length for beetles, fireflies, shield bugs and bugs under stones. Every bug rolls its own size."
            + " Middle sizes are normal, and the collection log keeps your biggest.");
        Line(text, "- **Speed** compares with the player, who walks at 3 m/s and sprints at 4.8 m/s.");
        Line(text, "- **Flight.** Flutter bobs along. Dart dashes, then hovers. Drift floats slowly. Buzz is heavy and"
            + " slow to turn.");
        Line(text, "- **Shy within** is how close you can get before it flies off.");
        Line(text, "- **Needs** is weather it never appears without. **Likes** is weather that makes it more common.");
        Line(text, "");
        Line(text, "## Add a bug");
        Line(text, "");
        Line(text, "1. Copy a block in `BugBook.cs` and change the values.");
        Line(text, "2. Give it a new `id`. Never change an id later, because the collection log saves it.");
        Line(text, "3. Run **Forest → Update Bug Guide**.");
        Line(text, "4. Press F9 in Play to look through every bug in turn.");
        Line(text, "");
        Line(text, "The bug book needs no other changes. It adds a card for the new bug, and another page when one has more than six.");
    }

    static string Hour(float hour)
    {
        int whole = Mathf.FloorToInt(hour) % 24;
        int minutes = Mathf.RoundToInt((hour - Mathf.Floor(hour)) * 60);
        return whole.ToString("00") + ":" + minutes.ToString("00");
    }

    static string Number(float value)
    {
        return value.ToString("0.##", CultureInfo.InvariantCulture);
    }

    static void Line(StringBuilder text, string line)
    {
        text.Append(line);
        text.Append('\n');
    }
}
