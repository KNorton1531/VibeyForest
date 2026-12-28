using System.Collections.Generic;
using UnityEngine;

// Turns the list in BugBook into the book the player reads.
public static class BugPages
{
    public static CollectionBook Make()
    {
        CollectionBook book = new("Bugs", new Color(.24f, .4f, .27f));

        BookTab flying = book.AddTab("Flying", new Color(.55f, .77f, .9f));
        foreach (Season season in System.Enum.GetValues(typeof(Season)))
        {
            List<BookEntry> cards = new();
            foreach (BugType bug in BugBook.All)
            {
                if (bug.home == BugHome.Air && bug.season == season)
                {
                    cards.Add(MakeCard(bug));
                }
            }
            book.AddCards(flying, season.ToString(), cards);
        }

        BookTab rocks = book.AddTab("Rocks", new Color(.78f, .74f, .68f));
        book.AddCards(rocks, "Under rocks", CardsFor(BugHome.UnderStones));

        BookTab trees = book.AddTab("Trees", new Color(.64f, .8f, .48f));
        book.AddCards(trees, "On tree trunks", CardsFor(BugHome.OnTrees));
        return book;
    }

    static List<BookEntry> CardsFor(BugHome home)
    {
        List<BookEntry> cards = new();
        foreach (BugType bug in BugBook.All)
        {
            if (bug.home == home)
            {
                cards.Add(MakeCard(bug));
            }
        }
        return cards;
    }

    static BookEntry MakeCard(BugType bug)
    {
        BookEntry card = new();
        card.id = bug.id;
        card.name = bug.name;
        card.about = bug.about;
        card.kind = bug.rarity.ToString();
        card.colour = BookDrawing.RarityColour(bug.rarity);
        card.sizeWord = "Biggest";
        card.foundWord = "Caught";
        card.hasLevel = true;
        card.picture = BugPicture.Draw(bug);
        return card;
    }
}
