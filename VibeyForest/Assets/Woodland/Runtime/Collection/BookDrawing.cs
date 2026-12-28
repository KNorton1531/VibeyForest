using UnityEngine;

// Draws the parts of a collection book: the cover, pages, cards and tabs. CollectionPage decides where they go.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
static class BookDrawing
{
    public const float PageWidth = 380;
    public const float PageHeight = 490;
    const float CardWidth = 172;
    const float CardHeight = 134;
    const float CardGap = 8;

    static readonly Color paper = new(.93f, .88f, .74f);
    static readonly Color card = new(.99f, .97f, .9f);
    static readonly Color ink = new(.23f, .17f, .13f);
    static readonly Color fadedInk = new(.48f, .39f, .3f);
    static readonly Color levelGreen = new(.36f, .6f, .33f);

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

    // The hard cover, which sticks out a little around both pages.
    public static void Cover(Rect area, Color colour)
    {
        GameHud.Fill(new Rect(area.x + 5, area.y + 6, area.width, area.height), Color.black, .35f);
        GameHud.Fill(area, Darker(colour, .6f), 1);
        GameHud.Fill(new Rect(area.x + 2, area.y + 2, area.width - 4, area.height - 4), colour, 1);
    }

    public static void Page(Rect area, BookPage page, int number, bool isLeft, CollectionLog log)
    {
        GameHud.Fill(area, paper, 1);
        // The page curves down into the middle of the book.
        for (int i = 0; i < 5; i++)
        {
            float width = 4 + i * 5;
            float x = area.x;
            if (isLeft)
            {
                x = area.xMax - width;
            }
            GameHud.Fill(new Rect(x, area.y, width, area.height), ink, .05f);
        }
        if (page == null)
        {
            return;
        }

        if (page.heading != "")
        {
            GameHud.Text(new Rect(area.x + 14, area.y + 10, PageWidth - 28, 24), page.heading, 18, ink, 1,
                TextAnchor.MiddleCenter);
            GameHud.Fill(new Rect(area.x + 14, area.y + 37, PageWidth - 28, 2), page.tab.colour, 1);
        }
        if (page.skeleton.Count > 0)
        {
            Skeleton(area, page, log);
        }
        for (int i = 0; i < page.entries.Count; i++)
        {
            float x = area.x + 14 + i % 2 * (CardWidth + CardGap);
            float y = area.y + 46 + i / 2 * (CardHeight + CardGap);
            Card(new Rect(x, y, CardWidth, CardHeight), page.entries[i], page.tab, log);
        }
        GameHud.Text(new Rect(area.x + 140, area.yMax - 24, 100, 18), number.ToString(), 11, fadedInk, 1,
            TextAnchor.MiddleCenter);
    }

    // The found bones, each in its own place, twice the size of the picture.
    static void Skeleton(Rect area, BookPage page, CollectionLog log)
    {
        float left = area.x + 14;
        float width = PageWidth - 28;
        GameHud.Text(new Rect(left, area.y + 10, width, 24), page.tab.Title(log), 18, ink, 1,
            TextAnchor.MiddleLeft);
        GameHud.Fill(new Rect(left, area.y + 37, width, 2), page.tab.colour, 1);

        Rect frame = new(left, area.y + 60, BoneBook.PictureWidth * 2, BoneBook.PictureHeight * 2);
        GameHud.Fill(new Rect(frame.x - 2, frame.y - 2, frame.width + 4, frame.height + 4), ink, 1);
        GameHud.Fill(frame, Darker(page.tab.colour, .38f), 1);
        // The ground it stands on.
        GameHud.Fill(new Rect(frame.x, frame.yMax - 10, frame.width, 10), Darker(page.tab.colour, .25f), 1);
        int found = 0;
        foreach (BookEntry entry in page.skeleton)
        {
            if (log.Find(entry.id) != null)
            {
                found++;
            }
            if (log.IsShown(entry.id))
            {
                GUI.DrawTexture(frame, entry.placed);
            }
        }
        GameHud.Text(new Rect(left, area.y + 10, width, 24), found + " / " + page.skeleton.Count, 18, ink, 1,
            TextAnchor.MiddleRight);

        string words = "Dig up glowing cracks to find the missing bones.";
        if (found == page.skeleton.Count)
        {
            words = "Every bone is here. What a beauty!";
        }
        else if (!log.IsShown(page.tab.nameEntry))
        {
            words = "Who was this? The skull would give it away.";
        }
        GameHud.Text(new Rect(left, frame.yMax + 14, width, 20), words, 13, fadedInk, 1, TextAnchor.MiddleCenter);
    }

    static void Card(Rect area, BookEntry entry, BookTab tab, CollectionLog log)
    {
        GameHud.Fill(new Rect(area.x + 2, area.y + 2, area.width, area.height), ink, .25f);
        GameHud.Fill(area, ink, 1);
        Rect inside = new(area.x + 1, area.y + 1, area.width - 2, area.height - 2);
        if (log.IsShown(entry.id))
        {
            string kind = entry.kind;
            if (kind == "")
            {
                kind = tab.Title(log);
            }
            // There is no record when only the F1 test switch is showing the card.
            FoundCard(inside, entry, kind, log.Find(entry.id));
        }
        else
        {
            HiddenCard(inside, tab);
        }
    }

    // The back of the card. It gives nothing away.
    static void HiddenCard(Rect area, BookTab tab)
    {
        GameHud.Fill(area, Darker(tab.colour, .5f), 1);
        GameHud.Fill(new Rect(area.x + 6, area.y + 6, area.width - 12, area.height - 12), tab.colour, .35f);
        GameHud.Fill(new Rect(area.x + 8, area.y + 8, area.width - 16, area.height - 16), Darker(tab.colour, .5f), 1);
        GameHud.Text(area, "?", 44, tab.colour, .8f, TextAnchor.MiddleCenter);
    }

    static void FoundCard(Rect area, BookEntry entry, string kind, CollectionRecord record)
    {
        string size = "Not found yet";
        string found = "";
        if (record != null)
        {
            size = entry.sizeWord + " " + CollectionLog.SizeText(record.biggest);
            found = entry.foundWord;
            if (entry.hasLevel)
            {
                found += " " + record.count;
            }
        }
        GameHud.Fill(area, card, 1);
        GameHud.Fill(new Rect(area.x, area.y, area.width, 22), entry.colour, 1);
        GameHud.Text(new Rect(area.x + 6, area.y, area.width - 12, 22), entry.name, 13, ink, 1,
            TextAnchor.MiddleLeft);

        Rect frame = new(area.x + 6, area.y + 27, 58, 58);
        GameHud.Fill(frame, entry.colour, .35f);
        GUI.DrawTexture(new Rect(frame.x + 3, frame.y + 3, 52, 52), entry.picture);

        float x = area.x + 72;
        GameHud.Text(new Rect(x, area.y + 25, 96, 15), kind, 12, ink, 1, TextAnchor.MiddleLeft);
        GameHud.Text(new Rect(x, area.y + 39, 96, 14), size, 11, fadedInk, 1, TextAnchor.MiddleLeft);
        GameHud.Text(new Rect(x, area.y + 52, 96, 14), found, 11, fadedInk, 1, TextAnchor.MiddleLeft);
        if (entry.hasLevel && record != null)
        {
            Level(new Rect(x, area.y + 65, 92, 20), record.count);
        }
        GameHud.Paragraph(new Rect(area.x + 6, area.y + 90, area.width - 12, 40), entry.about, 10, ink);
    }

    // The level, how many more it takes to reach the next one, and a small bar.
    static void Level(Rect area, int finds)
    {
        int level = FindLevel.For(finds);
        string next = "Max";
        if (level < FindLevel.Highest)
        {
            next = FindLevel.FindsNeeded(level + 1) - finds + " more";
        }
        Rect words = new(area.x, area.y, area.width, 14);
        GameHud.Text(words, "Level " + level, 11, ink, 1, TextAnchor.MiddleLeft);
        GameHud.Text(words, next, 10, fadedInk, 1, TextAnchor.MiddleRight);
        Rect bar = new(area.x, area.y + 15, area.width, 5);
        GameHud.Fill(bar, ink, .2f);
        GameHud.Fill(new Rect(bar.x, bar.y, bar.width * FindLevel.Progress(finds), bar.height), levelGreen, 1);
    }

    // The bottom of a tab tucks in behind the cover, so the text sits a little high.
    public const float TabTuck = 6;

    public static void Tab(Rect area, string text, Color colour, bool active)
    {
        Color textColour = ink;
        if (!active)
        {
            colour = Darker(colour, .6f);
            textColour = card;
        }
        GameHud.Fill(area, ink, 1);
        GameHud.Fill(new Rect(area.x + 1, area.y + 1, area.width - 2, area.height - 2), colour, 1);
        GameHud.Text(new Rect(area.x, area.y, area.width, area.height - TabTuck), text, 13, textColour, 1,
            TextAnchor.MiddleCenter);
    }

    // A small arrow in the bottom corner of a page. Direction is 1 for right and -1 for left.
    public static void Arrow(Rect area, int direction)
    {
        const int steps = 5;
        for (int i = 0; i < steps; i++)
        {
            float x = area.center.x + (i - steps * .5f) * 2 * direction;
            float height = (steps - i) * 4 - 2;
            GameHud.Fill(new Rect(x, area.center.y - height * .5f, 2, height), fadedInk, 1);
        }
    }

    static Color Darker(Color colour, float amount)
    {
        return new Color(colour.r * amount, colour.g * amount, colour.b * amount);
    }
}
