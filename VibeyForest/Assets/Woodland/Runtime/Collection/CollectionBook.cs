using System.Collections.Generic;
using UnityEngine;

// One card in a book.
public sealed class BookEntry
{
    // The same id that CollectionLog saves.
    public string id;
    public string name;
    public string about;
    // A word on the card, such as a rarity. When it's empty the card shows the tab's name.
    public string kind;
    public Color colour;
    // The word in front of the size, such as "Biggest".
    public string sizeWord;
    // Such as "Caught" or "Found".
    public string foundWord;
    // True for things that can be found again and again. The card then shows how many, and a level.
    public bool hasLevel;
    public Texture2D picture;
    // Only for sets that build something, such as a skeleton. The same size as the whole skeleton.
    public Texture2D placed;
}

public sealed class BookPage
{
    public BookTab tab;
    public string heading = "";
    public readonly List<BookEntry> entries = new();
    // Only on a skeleton page. These have their own cards on other pages, so they aren't counted here.
    public readonly List<BookEntry> skeleton = new();
}

// A coloured tab at the top of a book, such as Flying or Trees.
public sealed class BookTab
{
    public string name;
    public Color colour;
    public int firstPage;
    // Some tabs keep their name a secret until one special thing is found.
    public string unknownName = "";
    public string nameEntry = "";

    public string Title(CollectionLog log)
    {
        if (nameEntry != "" && !log.IsShown(nameEntry))
        {
            return unknownName;
        }
        else
        {
            return name;
        }
    }
}

// A book for one group of collectables. It knows nothing about bugs, so any group can use it.
// See BugPages for how to fill one in.
public sealed class CollectionBook
{
    public const int CardsPerPage = 6;

    public readonly string title;
    public readonly Color cover;
    public readonly List<BookTab> tabs = new();
    public readonly List<BookPage> pages = new();

    // Two pages are open at a time.
    public int SpreadCount => (pages.Count + 1) / 2;

    public CollectionBook(string title, Color cover)
    {
        this.title = title;
        this.cover = cover;
    }

    public BookTab AddTab(string name, Color colour)
    {
        // Every tab starts on a left page, so leave the right one blank if it isn't used.
        if (pages.Count % 2 == 1)
        {
            BookPage blank = new();
            blank.tab = pages[pages.Count - 1].tab;
            pages.Add(blank);
        }
        BookTab tab = new();
        tab.name = name;
        tab.colour = colour;
        tab.firstPage = pages.Count;
        tabs.Add(tab);
        return tab;
    }

    // Adds a page where everything found so far is drawn in its place.
    public void AddSkeleton(BookTab tab, List<BookEntry> entries)
    {
        BookPage page = new();
        page.tab = tab;
        page.skeleton.AddRange(entries);
        pages.Add(page);
    }

    // Adds cards under one heading. It starts another page each time one fills up.
    public void AddCards(BookTab tab, string heading, List<BookEntry> entries)
    {
        BookPage page = null;
        foreach (BookEntry entry in entries)
        {
            if (page == null || page.entries.Count == CardsPerPage)
            {
                page = new BookPage();
                page.tab = tab;
                page.heading = heading;
                pages.Add(page);
            }
            page.entries.Add(entry);
        }
    }
}
