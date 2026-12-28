using UnityEngine;

// The small box in the top left with the time, the day of the season and the weather.
// ForestPreview creates this component, so the scene does not need to know about it.
public sealed class WorldHud : MonoBehaviour
{
    public ForestTime clock;
    public ResearchLog research;
    public CampSetup camp;

    // Small pixel pictures. Each # is one filled square.
    static readonly string[] sunIcon =
    {
        ".....##.....",
        ".#...##...#.",
        "..#......#..",
        "....####....",
        "...######...",
        "##.######.##",
        "##.######.##",
        "...######...",
        "....####....",
        "..#......#..",
        ".#...##...#.",
        ".....##....."
    };
    static readonly string[] moonIcon =
    {
        "....####....",
        "..####......",
        ".####.......",
        ".###........",
        "####........",
        "####........",
        "####........",
        "#####.......",
        ".#####....#.",
        ".##########.",
        "..########..",
        "....####...."
    };
    static readonly string[] cloudIcon =
    {
        "............",
        "............",
        "....###.....",
        "...#####....",
        "..#######...",
        "..########..",
        ".##########.",
        "############",
        "############",
        ".##########.",
        "............",
        "............"
    };
    static readonly string[] rainIcon =
    {
        "....###.....",
        "...#####....",
        "..########..",
        ".##########.",
        "############",
        ".##########.",
        "............",
        "..#...#...#.",
        "..#...#...#.",
        "............",
        "#...#...#...",
        "#...#...#..."
    };
    static readonly string[] snowIcon =
    {
        ".....##.....",
        "...#.##.#...",
        ".#..####..#.",
        "..#..##..#..",
        ".#.#.##.#.#.",
        "############",
        "############",
        ".#.#.##.#.#.",
        "..#..##..#..",
        ".#..####..#.",
        "...#.##.#...",
        ".....##....."
    };
    static readonly string[] mistIcon =
    {
        "............",
        "..########..",
        "............",
        "............",
        "##########..",
        "............",
        "............",
        "..##########",
        "............",
        "............",
        ".########...",
        "............"
    };

    string TimeText()
    {
        // Move in ten minute steps, so the numbers don't flicker by.
        int minutes = Mathf.FloorToInt(clock.Hour * 6) * 10;
        return $"{minutes / 60:00}:{minutes % 60:00}";
    }

    string DayText()
    {
        if (!camp.objectives.IsDone(CampTask.Rest))
        {
            return $"{clock.Current}, arrival day";
        }
        return $"{clock.Current}, day {clock.DayOfSeason}";
    }

    string PartOfDay()
    {
        if (clock.paused)
        {
            return "Paused";
        }
        if (clock.Bedtime)
        {
            return "Bedtime";
        }
        if (clock.Hour < 5 || clock.Hour >= 21)
        {
            return "Night";
        }
        else if (clock.Hour < 12)
        {
            return "Morning";
        }
        else if (clock.Hour < 17)
        {
            return "Afternoon";
        }
        else
        {
            return "Evening";
        }
    }

    // The limits for cloud, mist and wind match the ones the bugs use in BugOdds.
    bool IsMisty()
    {
        return clock.Weather.Visibility.x > .1f;
    }

    string WeatherText()
    {
        float falling = clock.Weather.Amounts.x;
        float cloud = clock.Weather.Amounts.y;
        float wind = clock.Weather.Amounts.z;
        string text;
        if (falling > 0)
        {
            string kind = "rain";
            if (clock.Current == Season.Winter)
            {
                kind = "snow";
            }
            if (falling < .35f)
            {
                text = "Light " + kind;
            }
            else if (falling < .7f)
            {
                text = "Steady " + kind;
            }
            else
            {
                text = "Heavy " + kind;
            }
        }
        else if (IsMisty())
        {
            text = "Misty";
        }
        else if (cloud >= ForestWeather.CloudThreshold)
        {
            text = "Cloudy";
        }
        else
        {
            text = "Clear";
        }
        if (wind > .5f)
        {
            text += ", windy";
        }
        return text;
    }

    void OnGUI()
    {
        // Sit behind the collection log, which can reach this corner in a small window.
        GUI.depth = 1;
        // The F1 panel uses the same corner and shows the same details.
        if (Event.current.type != EventType.Repaint || clock.MenuOpen || clock.walker.testing)
        {
            return;
        }
        float scale = GameHud.Scale();
        Matrix4x4 oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
        Rect box = new(12, 12, 212, 74);
        GameHud.Panel(box, 1);
        DrawWeatherIcon(box.x + 14, box.y + 19);

        float x = box.x + 64;
        GameHud.Text(new Rect(x, box.y + 8, 60, 24), TimeText(), 20, GameHud.Cream, 1, TextAnchor.MiddleLeft);
        GameHud.Text(new Rect(x + 60, box.y + 10, 76, 22), PartOfDay(), 12, GameHud.Muted, 1, TextAnchor.MiddleRight);
        GameHud.Text(new Rect(x, box.y + 31, 136, 18), DayText(), 13,
            GameHud.Accent, 1, TextAnchor.MiddleLeft);
        GameHud.Text(new Rect(x, box.y + 48, 136, 18), WeatherText(), 12, GameHud.Cream, 1, TextAnchor.MiddleLeft);
        if (research != null)
        {
            DrawResearch(new Rect(box.x, box.yMax + 6, box.width, 28));
        }
        GUI.matrix = oldMatrix;
    }

    // How full the crate is today, and the credits earned so far.
    void DrawResearch(Rect box)
    {
        GameHud.Panel(box, 1);
        Rect inside = new(box.x + 14, box.y, box.width - 28, box.height);
        // The crate only appears once camp is built.
        string crate = "Research";
        if (camp.Ready)
        {
            crate = "Crate " + research.CrateCount + "/" + research.CrateSpaces;
        }
        GameHud.Text(inside, crate, 12, GameHud.Cream, 1, TextAnchor.MiddleLeft);
        GameHud.Text(inside, research.Credits + " credits", 12, GameHud.Accent, 1, TextAnchor.MiddleRight);
    }

    void DrawWeatherIcon(float x, float y)
    {
        if (clock.Weather.Amounts.x > 0)
        {
            if (clock.Current == Season.Winter)
            {
                DrawIcon(snowIcon, x, y, GameHud.Cream);
            }
            else
            {
                DrawIcon(rainIcon, x, y, GameHud.Muted);
            }
        }
        else if (IsMisty())
        {
            DrawIcon(mistIcon, x, y, GameHud.Muted);
        }
        else if (clock.Weather.Amounts.y >= ForestWeather.CloudThreshold)
        {
            DrawIcon(cloudIcon, x, y, GameHud.Muted);
        }
        else if (clock.Hour < 6 || clock.Hour >= 18)
        {
            // The sun rises at 6 and sets at 18.
            DrawIcon(moonIcon, x, y, GameHud.Cream);
        }
        else
        {
            DrawIcon(sunIcon, x, y, GameHud.Accent);
        }
    }

    static void DrawIcon(string[] rows, float x, float y, Color colour)
    {
        GameHud.Icon(rows, x, y, 3, colour);
    }
}
