using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Writes Docs/Collectables/Bones.md from BoneBook, so the guide always matches the game.
static class BoneGuide
{
    [MenuItem("Forest/Update Bone Guide")]
    public static void Write()
    {
        string path = Path.GetFullPath(Path.Combine(Application.dataPath, "../../Docs/Collectables/Bones.md"));
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllText(path, Build());
        Debug.Log("Bone guide written to " + path);
    }

    public static string Build()
    {
        // The number is set on the Dig spots object in the scene.
        int perDay = 6;
        int places = 22;
        DigSpots digs = Object.FindAnyObjectByType<DigSpots>();
        if (digs != null)
        {
            perDay = digs.spotsPerDay;
            places = digs.spots.Length;
        }
        StringBuilder text = new();
        Line(text, "# Bones");
        Line(text, "");
        Line(text, "<!-- Made by Forest > Update Bone Guide in Unity. Edit BoneBook.cs instead of this file. -->");
        Line(text, "");
        Line(text, "All " + BoneBook.All.Count + " bones in the game. Each set builds one whole animal. This page is made"
            + " from `Runtime/Bones/BoneBook.cs`, so change a bone there and then run **Forest → Update Bone Guide**"
            + " in Unity.");
        Line(text, "");
        Line(text, "## Where they are");
        Line(text, "");
        Line(text, "Small cracks in the forest floor that glow from inside, among the trees and away from the path. Each day "
            + perDay + " of " + places + " places have one. Hold Q to choose the shovel, then click "
            + DigSpot.DigsNeeded + " times. Every glowing crack holds something.");
        Line(text, "");
        Line(text, "Every bone is equally easy to find, so they have no rarity. A bone you haven't found yet is "
            + Number(DigTable.NewBoneBonus) + " times as likely as one you have.");
        Line(text, "");
        Line(text, "A bone takes one inventory space, and shares the specimen crate's daily limit with bugs. The contact"
            + " pays " + Number(ResearchPay.BonePay) + " credits, or "
            + Number(ResearchPay.BonePay * ResearchPay.FirstTimeBonus) + " for the first of each.");
        Line(text, "");
        Line(text, "The book calls an animal \"" + BoneBook.UnknownAnimal + "\" until you find its skull.");
        Line(text, "");
        foreach (BoneAnimal animal in System.Enum.GetValues(typeof(BoneAnimal)))
        {
            AddAnimal(text, animal);
        }
        Line(text, "## Add a bone or an animal");
        Line(text, "");
        Line(text, "1. Copy a block in `BoneBook.cs` and change the values. The strokes are places on the skeleton"
            + " picture, and they also make the card and the model that pops out of the ground.");
        Line(text, "2. Give it a new `id`. Never change an id later, because the collection log saves it.");
        Line(text, "3. For a new animal, add it to `BoneAnimal`, `BoneBook.SkullId` and `BonePages.Make`.");
        Line(text, "4. Run **Forest → Update Bone Guide**.");
        Line(text, "5. In Play, press F1, open **Opening** and turn on **Show all cards** to see it in the book.");
        return text.ToString();
    }

    static void AddAnimal(StringBuilder text, BoneAnimal animal)
    {
        Line(text, "## " + animal);
        Line(text, "");
        Line(text, "| Bone | Length | About |");
        Line(text, "| --- | --- | --- |");
        foreach (BoneType bone in BoneBook.All)
        {
            if (bone.animal == animal)
            {
                Line(text, "| **" + bone.name + "** | " + Number(bone.length) + " cm | " + bone.about + " |");
            }
        }
        Line(text, "");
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
