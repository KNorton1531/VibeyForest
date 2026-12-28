# Collectables

Everything you can collect in the game, one page per group.

| Group | Page | How many | Status |
| --- | --- | --- | --- |
| Bugs | [Bugs](Bugs.md) | 20 | Flying bugs are in. Hidden and crawling bugs are not started |

Other groups, such as fish, plants and toys, are on the [idea sheet](../IDEAS.md#collection-groups). Add a row here when one gets its first item.

## How each group is kept

Follow the bugs as the example:

1. **One list in code.** `BugBook.cs` holds every bug, and nothing about a bug is written anywhere else.
2. **One page here, made from that list.** **Forest → Update Bug Guide** writes `Bugs.md`, so the page can't drift from the game.
3. **Ids that never change.** They start with the group, such as `bug.red-admiral`. The collection log saves them.
4. **The same five rarities.** Common, Uncommon, Rare, Legendary and Mythic.
5. **The same collection log.** `CollectionLog.cs` saves an id, how many you found and the biggest. It doesn't care which group the id is from.
