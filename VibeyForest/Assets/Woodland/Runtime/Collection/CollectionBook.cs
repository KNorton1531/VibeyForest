using System.Collections.Generic;
using UnityEngine;

// One card in a book.
public sealed class BookEntry
{
    // The same id that CollectionLog saves.
    public string id;
    public string name;
    public string about;
    public Rarity rarity;
    public Texture2D picture;
}

public sealed class BookPage
{
    public BookTab tab;
    public string heading = "";
    public readonly List<BookEntry> entries = new();
}

// A coloured tab at the top of a book, such as Flying or Trees.
public sealed class BookTab
{
    public string name;
    public Color colour;
    public int firstPage;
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
