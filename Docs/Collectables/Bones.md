# Bones

<!-- Made by Forest > Update Bone Guide in Unity. Edit BoneBook.cs instead of this file. -->

All 20 bones in the game. Each set builds one whole animal. This page is made from `Runtime/Bones/BoneBook.cs`, so change a bone there and then run **Forest → Update Bone Guide** in Unity.

## Where they are

Small cracks in the forest floor that glow from inside, among the trees and away from the path. Each day 6 of 22 places have one. Hold Q to choose the shovel, then click 3 times. Every glowing crack holds something.

Every bone is equally easy to find, so they have no rarity. A bone you haven't found yet is 3 times as likely as one you have.

A bone takes one inventory space, and shares the specimen crate's daily limit with bugs. The contact pays 10 credits, or 30 for the first of each.

The book calls an animal "Unknown animal" until you find its skull.

## Stag

| Bone | Length | About |
| --- | --- | --- |
| **Left Antler** | 88 cm | A branching antler, worn smooth at the tips. It must have been heavy. |
| **Long Backbone** | 130 cm | A long, light row of bones, with a stubby tail at the end. |
| **Slender Neck Bones** | 55 cm | They fit together like beads, and reach up high. |
| **Narrow Ribs** | 60 cm | A slim ribcage, good for slipping between trees. |
| **Light Hips** | 36 cm | Small and springy. The round gap is where a leg fits in. |
| **Slim Front Legs** | 95 cm | A pair of thin legs, each with a neat hoof. |
| **Leaping Back Legs** | 105 cm | Long and bent, like a spring waiting to go off. |
| **Slender Jaw** | 32 cm | Flat teeth at the back, for chewing leaves all day. |
| **Stag Skull** | 42 cm | So that's who this was! A proud old stag. |
| **Right Antler** | 91 cm | It has one more point than the left. Show-off. |

## Bear

| Bone | Length | About |
| --- | --- | --- |
| **Sturdy Backbone** | 140 cm | Thick bones that rise to a hump, with almost no tail at all. |
| **Thick Neck Bones** | 34 cm | Short and very strong. Nobody pushes this neck around. |
| **Barrel Ribs** | 75 cm | A great big ribcage, with room for a great big lunch. |
| **Wide Hips** | 45 cm | Wide enough to sit down and stay sat down. |
| **Heavy Front Legs** | 68 cm | Built for digging. You two would have got along. |
| **Heavy Back Legs** | 72 cm | Strong enough to stand up tall and reach the honey. |
| **Front Paws** | 24 cm | Small bones and long claws. Lots of them, so mind your fingers. |
| **Back Paws** | 29 cm | Long flat feet. It walked on its heels, a bit like you. |
| **Mighty Jaw** | 27 cm | Big teeth at the front, and crunchy ones behind. |
| **Bear Skull** | 36 cm | A bear! Luckily, it's a very old one. |

## Add a bone or an animal

1. Copy a block in `BoneBook.cs` and change the values. The strokes are places on the skeleton picture, and they also make the card and the model that pops out of the ground.
2. Give it a new `id`. Never change an id later, because the collection log saves it.
3. For a new animal, add it to `BoneAnimal`, `BoneBook.SkullId` and `BonePages.Make`.
4. Run **Forest → Update Bone Guide**.
5. In Play, press F1, open **Opening** and turn on **Show all cards** to see it in the book.
