# Collectables

Everything you can collect in the game, one page per group.

| Group | Page | How many | Status |
| --- | --- | --- | --- |
| Bugs | [Bugs](Bugs.md) | 36 | 20 flying bugs, 8 under stones and 8 on trees |
| Bones | [Bones](Bones.md) | 20 | 10 for a stag and 10 for a bear, dug up from glowing cracks |

Other groups, such as fish, plants and toys, are on the [idea sheet](../IDEAS.md#collection-groups). Add a row here when one gets its first item.

## How each group is kept

Follow the bugs as the example:

1. **One list in code.** `BugBook.cs` holds every bug, and nothing about a bug is written anywhere else.
2. **One page here, made from that list.** **Forest → Update Bug Guide** writes `Bugs.md`, so the page can't drift from the game.
3. **Ids that never change.** They start with the group, such as `bug.red-admiral`. The collection log saves them.
4. **The same five rarities.** Common, Uncommon, Rare, Legendary and Mythic. Bones are the exception. They are all equally easy to find, so they have none.
5. **The same collection log.** `CollectionLog.cs` saves an id, how many you found and the biggest. Finds go straight there and nowhere else. It doesn't care which group the id is from.
6. **Its own book.** `BugPages.cs` turns the bug list into a book with tabs. Write one like it for a new group and add it in `CollectionPage.cs`. `BonePages.cs` also shows how to add a page where a set builds something.
7. **Levels or one of each.** Bugs can be caught again and again, and each has a level from `FindLevel.cs`. Bones are found only once, so they have none. Pick one of these for a new group.
