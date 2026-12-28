using UnityEngine;
using UnityEngine.InputSystem;

// Hold Tab to see the bug pages of the collection log, and press Q to switch between them.
public sealed class CollectionPage : MonoBehaviour
{
    public ForestWalker walker;
    public CollectionLog log;

    bool showing;
    BugHome page = BugHome.Air;

    void Update()
    {
        Keyboard keys = Keyboard.current;
        showing = keys != null && !walker.testing && walker.CanInteract && keys.tabKey.isPressed;
        if (showing && keys.qKey.wasPressedThisFrame)
        {
            if (page == BugHome.Air)
            {
                page = BugHome.UnderStones;
            }
            else if (page == BugHome.UnderStones)
            {
                page = BugHome.OnTrees;
            }
            else
            {
                page = BugHome.Air;
            }
        }
    }

    public static Color RarityColour(Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Common:
                return new Color(.78f, .82f, .78f);
            case Rarity.Uncommon:
                return new Color(.45f, .82f, .46f);
            case Rarity.Rare:
                return new Color(.38f, .66f, .98f);
            case Rarity.Legendary:
                return new Color(.99f, .7f, .25f);
            default:
                return new Color(.95f, .42f, .72f);
        }
    }

    void OnGUI()
    {
        if (!showing || Event.current.type != EventType.Repaint)
        {
            return;
        }
        const float width = 740;
        const float height = 520;
        // Shrink to fit short windows too.
        float scale = Mathf.Min(GameHud.Scale(), Screen.height / (height + 40));
        Matrix4x4 oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
        Rect box = new((Screen.width / scale - width) * .5f, (Screen.height / scale - height) * .5f, width, height);
        GameHud.Panel(box, 1);

        string title = "FLYING BUGS";
        string hint = "Q   Under stones";
        if (page == BugHome.UnderStones)
        {
            title = "UNDER STONES";
            hint = "Q   On trees";
        }
        else if (page == BugHome.OnTrees)
        {
            title = "ON TREES";
            hint = "Q   Flying bugs";
        }
        int found = 0;
        int total = 0;
        foreach (BugType bug in BugBook.All)
        {
            if (bug.home != page)
            {
                continue;
            }
            total++;
            if (log.Find(bug.id) != null)
            {
                found++;
            }
        }
        GameHud.Text(new Rect(box.x + 22, box.y + 14, 300, 24), title, 18, GameHud.Accent, 1, TextAnchor.MiddleLeft);
        GameHud.Text(new Rect(box.xMax - 222, box.y + 14, 200, 24), found + " / " + total + " found", 14,
            GameHud.Cream, 1, TextAnchor.MiddleRight);

        GameHud.Text(new Rect(box.x + width * .5f - 100, box.y + 14, 200, 24), hint, 12, GameHud.Muted, 1,
            TextAnchor.MiddleCenter);

        if (page == BugHome.Air)
        {
            DrawSeason(Season.Spring, box.x + 22, box.y + 50);
            DrawSeason(Season.Summer, box.x + 382, box.y + 50);
            DrawSeason(Season.Autumn, box.x + 22, box.y + 282);
            DrawSeason(Season.Winter, box.x + 382, box.y + 282);
        }
        else
        {
            DrawAllYear(page, box.x + 22, box.y + 50);
        }
        GUI.matrix = oldMatrix;
    }

    // Two columns, filled from the top left.
    void DrawAllYear(BugHome home, float x, float y)
    {
        GameHud.Text(new Rect(x, y, 330, 20), "ALL YEAR", 12, GameHud.Muted, 1, TextAnchor.MiddleLeft);
        y += 26;
        const int rows = 10;
        int index = 0;
        foreach (BugType bug in BugBook.All)
        {
            if (bug.home == home)
            {
                int column = index / rows;
                int row = index % rows;
                DrawBug(bug, x + column * 360, y + row * 38);
                index++;
            }
        }
    }

    void DrawSeason(Season season, float x, float y)
    {
        GameHud.Text(new Rect(x, y, 330, 20), season.ToString().ToUpper(), 12, GameHud.Muted, 1, TextAnchor.MiddleLeft);
        y += 26;
        foreach (BugType bug in BugBook.All)
        {
            if (bug.home == BugHome.Air && bug.season == season)
            {
                DrawBug(bug, x, y);
                y += 38;
            }
        }
    }

    void DrawBug(BugType bug, float x, float y)
    {
        CollectionRecord record = log.Find(bug.id);
        Color rarity = RarityColour(bug.rarity);
        GameHud.Fill(new Rect(x, y + 3, 4, 28), rarity, 1);
        if (record == null)
        {
            GameHud.Text(new Rect(x + 14, y, 190, 18), "???", 14, GameHud.Muted, 1, TextAnchor.MiddleLeft);
            GameHud.Text(new Rect(x + 14, y + 17, 190, 16), bug.rarity.ToString(), 11, rarity, 1, TextAnchor.MiddleLeft);
        }
        else
        {
            GameHud.Text(new Rect(x + 14, y, 190, 18), bug.name, 14, GameHud.Cream, 1, TextAnchor.MiddleLeft);
            GameHud.Text(new Rect(x + 14, y + 17, 190, 16), bug.rarity.ToString(), 11, rarity, 1, TextAnchor.MiddleLeft);
            GameHud.Text(new Rect(x + 200, y, 130, 18), "Biggest " + CollectionLog.SizeText(record.biggest), 12,
                GameHud.Cream, 1, TextAnchor.MiddleRight);
            GameHud.Text(new Rect(x + 200, y + 17, 130, 16), "Caught " + record.count, 11, GameHud.Muted, 1,
                TextAnchor.MiddleRight);
        }
    }
}
