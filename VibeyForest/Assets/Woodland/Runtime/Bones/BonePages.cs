using System.Collections.Generic;
using UnityEngine;

// Turns the list in BoneBook into the book the player reads. Each animal has a tab, with its skeleton first.
public static class BonePages
{
    public static CollectionBook Make()
    {
        CollectionBook book = new("Bones", new Color(.42f, .3f, .22f));
        AddAnimal(book, BoneAnimal.Stag, new Color(.86f, .68f, .45f));
        AddAnimal(book, BoneAnimal.Bear, new Color(.72f, .66f, .82f));
        return book;
    }

    static void AddAnimal(CollectionBook book, BoneAnimal animal, Color colour)
    {
        List<BookEntry> cards = new();
        foreach (BoneType bone in BoneBook.All)
        {
            if (bone.animal == animal)
            {
                cards.Add(MakeCard(bone, colour));
            }
        }
        BookTab tab = book.AddTab(animal.ToString(), colour);
        tab.unknownName = BoneBook.UnknownAnimal;
        tab.nameEntry = BoneBook.SkullId(animal);
        book.AddSkeleton(tab, cards);
        book.AddCards(tab, "Bones", cards);
    }

    static BookEntry MakeCard(BoneType bone, Color colour)
    {
        BookEntry card = new();
        card.id = bone.id;
        card.name = bone.name;
        card.about = bone.about;
        // Every bone is as easy to find as the others, so there is no rarity to show.
        card.kind = "";
        card.colour = colour;
        card.sizeWord = "Length";
        card.foundWord = "Found";
        // Each bone is only found once.
        card.hasLevel = false;
        card.picture = BonePicture.DrawCard(bone);
        card.placed = BonePicture.DrawOnSkeleton(bone);
        return card;
    }
}
