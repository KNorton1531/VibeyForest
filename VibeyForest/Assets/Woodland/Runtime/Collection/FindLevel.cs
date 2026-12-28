// The level of anything that can be found again and again, such as a bug. It only depends on how many were
// found, so there is nothing extra to save. Levels don't do anything else yet.
public static class FindLevel
{
    public const int Highest = 10;

    // Each level takes one more find than the last: 1, 3, 6, 10, 15 and so on, up to 55.
    public static int FindsNeeded(int level)
    {
        return level * (level + 1) / 2;
    }

    // 0 when it hasn't been found yet.
    public static int For(int finds)
    {
        int level = 0;
        while (level < Highest && finds >= FindsNeeded(level + 1))
        {
            level++;
        }
        return level;
    }

    // How far it is to the next level, from 0 to 1. Full at the highest level.
    public static float Progress(int finds)
    {
        int level = For(finds);
        if (level == Highest)
        {
            return 1;
        }
        int start = FindsNeeded(level);
        int end = FindsNeeded(level + 1);
        return (finds - start) / (float)(end - start);
    }
}
