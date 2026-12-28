using System.Collections.Generic;
using UnityEngine;

// Every bone in the game. Change a bone here, then run Forest > Update Bone Guide in Unity to refresh
// Docs/Collectables/Bones.md.
//
// The strokes are places on a skeleton picture that is 176 wide and 140 high. The animal faces right.
// Later bones are drawn in front of earlier ones.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class BoneBook
{
    public const int PictureWidth = 176;
    public const int PictureHeight = 140;

    public static readonly List<BoneType> All = new()
    {
        // ---------- STAG ----------
        new BoneType
        {
            id = "bone.stag-left-antler", name = "Left Antler",
            about = "A branching antler, worn smooth at the tips. It must have been heavy.",
            animal = BoneAnimal.Stag, length = 88,
            parts = new[]
            {
                Far(5, 3, 129, 104, 119, 113, 114, 125, 118, 136), Far(3, 2, 122, 110, 111, 111),
                Far(3, 2, 115, 121, 103, 125), Far(3, 2, 115, 129, 106, 136),
            },
        },
        new BoneType
        {
            id = "bone.stag-backbone", name = "Long Backbone",
            about = "A long, light row of bones, with a stubby tail at the end.",
            animal = BoneAnimal.Stag, length = 130,
            parts = new[]
            {
                Line(3, 2, 38, 76, 28, 70), Line(6, 6, 38, 76, 104, 78),
                Line(3, 2, 48, 78, 46, 83), Line(3, 2, 56, 78, 54, 83), Line(3, 2, 64, 78, 62, 84),
                Line(3, 2, 72, 78, 70, 84), Line(3, 2, 80, 79, 78, 85), Line(3, 2, 88, 79, 86, 86),
                Line(3, 2, 96, 80, 94, 87), Line(3, 2, 103, 80, 101, 87),
            },
        },
        new BoneType
        {
            id = "bone.stag-neck", name = "Slender Neck Bones",
            about = "They fit together like beads, and reach up high.",
            animal = BoneAnimal.Stag, length = 55,
            parts = new[]
            {
                Dot(8, 109, 80), Dot(8, 115, 84), Dot(8, 120, 89), Dot(8, 124, 95),
                Line(3, 2, 114, 86, 110, 90), Line(3, 2, 119, 91, 114, 95),
            },
        },
        new BoneType
        {
            id = "bone.stag-ribs", name = "Narrow Ribs",
            about = "A slim ribcage, good for slipping between trees.",
            animal = BoneAnimal.Stag, length = 60,
            parts = new[]
            {
                Line(3, 2, 60, 73, 61, 64, 57, 56), Line(3, 2, 66, 73, 68, 62, 64, 52),
                Line(3, 2, 72, 73, 75, 60, 71, 49), Line(3, 2, 78, 73, 81, 60, 78, 47),
                Line(3, 2, 84, 73, 87, 60, 85, 46), Line(3, 2, 90, 74, 93, 61, 92, 46),
                Line(3, 2, 96, 74, 99, 62, 99, 47), Line(4, 4, 78, 46, 104, 48),
            },
        },
        new BoneType
        {
            id = "bone.stag-hips", name = "Light Hips",
            about = "Small and springy. The round gap is where a leg fits in.",
            animal = BoneAnimal.Stag, length = 36,
            parts = new[] { Line(8, 8, 48, 76, 39, 68), Line(6, 4, 38, 67, 29, 61), Hole(5, 40, 67) },
        },
        new BoneType
        {
            id = "bone.stag-front-legs", name = "Slim Front Legs",
            about = "A pair of thin legs, each with a neat hoof.",
            animal = BoneAnimal.Stag, length = 95,
            parts = new[]
            {
                Far(5, 4, 108, 52, 107, 27), Far(4, 4, 107, 27, 109, 8), Far(4, 7, 109, 8, 112, 4),
                Line(10, 5, 97, 74, 104, 57), Line(6, 6, 104, 57, 97, 46), Line(5, 4, 97, 46, 99, 26),
                Line(4, 4, 99, 26, 97, 8), Line(4, 7, 97, 8, 100, 4),
            },
        },
        new BoneType
        {
            id = "bone.stag-back-legs", name = "Leaping Back Legs",
            about = "Long and bent, like a spring waiting to go off.",
            animal = BoneAnimal.Stag, length = 105,
            parts = new[]
            {
                Far(5, 4, 41, 50, 28, 31), Far(4, 4, 28, 31, 31, 8), Far(4, 7, 31, 8, 34, 4),
                Line(8, 6, 41, 66, 53, 49), Line(6, 4, 53, 49, 40, 31), Line(4, 4, 40, 31, 43, 8),
                Line(4, 7, 43, 8, 46, 4),
            },
        },
        new BoneType
        {
            id = "bone.stag-jaw", name = "Slender Jaw",
            about = "Flat teeth at the back, for chewing leaves all day.",
            animal = BoneAnimal.Stag, length = 32,
            parts = new[] { Line(6, 5, 131, 91, 135, 84), Line(5, 4, 135, 84, 144, 80, 156, 79) },
        },
        new BoneType
        {
            id = "bone.stag-skull", name = "Stag Skull",
            about = "So that's who this was! A proud old stag.",
            animal = BoneAnimal.Stag, length = 42,
            parts = new[]
            {
                Line(16, 13, 131, 99, 139, 96), Line(12, 7, 139, 95, 157, 87), Hole(5, 138, 98),
                Hole(3, 155, 88),
            },
        },
        new BoneType
        {
            id = "bone.stag-right-antler", name = "Right Antler",
            about = "It has one more point than the left. Show-off.",
            animal = BoneAnimal.Stag, length = 91,
            parts = new[]
            {
                Line(5, 3, 134, 105, 129, 117, 133, 128, 143, 136), Line(3, 2, 132, 110, 145, 113),
                Line(3, 2, 129, 117, 143, 123), Line(3, 2, 133, 127, 126, 136), Line(3, 2, 137, 131, 149, 130),
            },
        },

        // ---------- BEAR ----------
        new BoneType
        {
            id = "bone.bear-backbone", name = "Sturdy Backbone",
            about = "Thick bones that rise to a hump, with almost no tail at all.",
            animal = BoneAnimal.Bear, length = 140,
            parts = new[]
            {
                Line(4, 2, 34, 70, 26, 64), Line(8, 8, 34, 70, 60, 76, 84, 80, 102, 82),
                Line(4, 3, 46, 75, 44, 80), Line(4, 3, 56, 78, 54, 84), Line(4, 3, 66, 80, 64, 86),
                Line(4, 3, 76, 81, 74, 89), Line(4, 3, 86, 83, 84, 93), Line(4, 3, 95, 84, 93, 95),
            },
        },
        new BoneType
        {
            id = "bone.bear-neck", name = "Thick Neck Bones",
            about = "Short and very strong. Nobody pushes this neck around.",
            animal = BoneAnimal.Bear, length = 34,
            parts = new[]
            {
                Dot(12, 108, 83), Dot(12, 115, 83), Dot(12, 122, 83), Line(4, 3, 107, 88, 105, 94),
                Line(4, 3, 114, 88, 113, 93),
            },
        },
        new BoneType
        {
            id = "bone.bear-ribs", name = "Barrel Ribs",
            about = "A great big ribcage, with room for a great big lunch.",
            animal = BoneAnimal.Bear, length = 75,
            parts = new[]
            {
                Line(4, 3, 54, 71, 55, 59, 50, 50), Line(4, 3, 61, 72, 64, 57, 59, 45),
                Line(4, 3, 68, 73, 72, 56, 68, 42), Line(4, 3, 75, 74, 79, 56, 76, 40),
                Line(4, 3, 82, 75, 86, 57, 84, 39), Line(4, 3, 89, 76, 93, 58, 92, 39),
                Line(4, 3, 96, 77, 100, 59, 100, 40), Line(5, 5, 76, 38, 104, 40),
            },
        },
        new BoneType
        {
            id = "bone.bear-hips", name = "Wide Hips",
            about = "Wide enough to sit down and stay sat down.",
            animal = BoneAnimal.Bear, length = 45,
            parts = new[] { Line(14, 14, 45, 69, 36, 60), Line(9, 6, 35, 60, 25, 55), Hole(6, 38, 60) },
        },
        new BoneType
        {
            id = "bone.bear-front-legs", name = "Heavy Front Legs",
            about = "Built for digging. You two would have got along.",
            animal = BoneAnimal.Bear, length = 68,
            parts = new[]
            {
                Far(8, 7, 111, 52, 115, 34), Far(8, 7, 115, 34, 118, 16),
                Line(15, 8, 95, 76, 104, 57), Line(9, 8, 104, 57, 97, 37), Line(8, 7, 97, 37, 99, 15),
            },
        },
        new BoneType
        {
            id = "bone.bear-back-legs", name = "Heavy Back Legs",
            about = "Strong enough to stand up tall and reach the honey.",
            animal = BoneAnimal.Bear, length = 72,
            parts = new[]
            {
                Far(8, 7, 34, 48, 31, 34), Far(8, 7, 31, 34, 22, 16),
                Line(11, 9, 38, 59, 50, 38), Line(9, 7, 50, 38, 42, 15),
            },
        },
        new BoneType
        {
            id = "bone.bear-front-paws", name = "Front Paws",
            about = "Small bones and long claws. Lots of them, so mind your fingers.",
            animal = BoneAnimal.Bear, length = 24,
            parts = new[]
            {
                Far(9, 8, 118, 9, 126, 6), Far(3, 1, 129, 7, 136, 3), Far(3, 1, 128, 5, 133, 2),
                Line(9, 8, 98, 9, 106, 6), Line(3, 1, 109, 7, 116, 3), Line(3, 1, 108, 5, 113, 2),
            },
        },
        new BoneType
        {
            id = "bone.bear-back-paws", name = "Back Paws",
            about = "Long flat feet. It walked on its heels, a bit like you.",
            animal = BoneAnimal.Bear, length = 29,
            parts = new[]
            {
                Far(9, 8, 20, 9, 31, 6), Far(3, 1, 33, 6, 38, 2),
                Line(10, 8, 41, 9, 55, 6), Line(3, 1, 57, 7, 63, 3), Line(3, 1, 56, 5, 60, 2),
            },
        },
        new BoneType
        {
            id = "bone.bear-jaw", name = "Mighty Jaw",
            about = "Big teeth at the front, and crunchy ones behind.",
            animal = BoneAnimal.Bear, length = 27,
            parts = new[]
            {
                Line(10, 8, 129, 71, 136, 63), Line(8, 6, 136, 63, 155, 61), Line(4, 1, 154, 62, 155, 68),
            },
        },
        new BoneType
        {
            id = "bone.bear-skull", name = "Bear Skull",
            about = "A bear! Luckily, it's a very old one.",
            animal = BoneAnimal.Bear, length = 36,
            parts = new[]
            {
                Line(22, 17, 131, 84, 140, 81), Line(14, 11, 140, 79, 157, 75), Hole(5, 143, 83),
                Hole(4, 159, 77), Line(4, 1, 151, 71, 151, 65),
            },
        },
    };

    static BonePart Line(float startWidth, float endWidth, params float[] places)
    {
        BonePart part = new();
        part.startWidth = startWidth;
        part.endWidth = endWidth;
        part.line = new Vector2[places.Length / 2];
        for (int i = 0; i < part.line.Length; i++)
        {
            part.line[i] = new Vector2(places[i * 2], places[i * 2 + 1]);
        }
        return part;
    }

    static BonePart Far(float startWidth, float endWidth, params float[] places)
    {
        BonePart part = Line(startWidth, endWidth, places);
        part.far = true;
        return part;
    }

    static BonePart Dot(float width, float x, float y)
    {
        return Line(width, width, x, y, x + .5f, y);
    }

    static BonePart Hole(float width, float x, float y)
    {
        BonePart part = Dot(width, x, y);
        part.hole = true;
        return part;
    }

    // Returns null if the bone is no longer in the game, or if this isn't a bone.
    public static BoneType Find(string id)
    {
        foreach (BoneType bone in All)
        {
            if (bone.id == id)
            {
                return bone;
            }
        }
        return null;
    }

    // Finding this one tells the player which animal it is.
    public static string SkullId(BoneAnimal animal)
    {
        if (animal == BoneAnimal.Stag)
        {
            return "bone.stag-skull";
        }
        else
        {
            return "bone.bear-skull";
        }
    }

    // The animal stays a secret until its skull turns up.
    public static string AnimalName(BoneAnimal animal, CollectionLog log)
    {
        if (log.IsShown(SkullId(animal)))
        {
            return animal.ToString();
        }
        else
        {
            return UnknownAnimal;
        }
    }

    public const string UnknownAnimal = "Unknown animal";

    // Every bone that isn't in the book yet.
    public static List<BoneType> Missing(CollectionLog log)
    {
        List<BoneType> missing = new();
        foreach (BoneType bone in All)
        {
            if (log.Find(bone.id) == null)
            {
                missing.Add(bone);
            }
        }
        return missing;
    }

    public static bool IsFinished(BoneAnimal animal, CollectionLog log)
    {
        foreach (BoneType bone in All)
        {
            if (bone.animal == animal && log.Find(bone.id) == null)
            {
                return false;
            }
        }
        return true;
    }
}
