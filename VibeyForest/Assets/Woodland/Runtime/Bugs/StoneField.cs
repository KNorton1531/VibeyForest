using UnityEngine;

// Watches the loose stones. The first time each one is lifted in a day, there may be a bug underneath.
// Runs after CampGrabber, so it sees a grab on the same frame.
[DefaultExecutionOrder(50)]
public sealed class StoneField : MonoBehaviour
{
    public ForestTime clock;
    public CampGrabber grabber;
    public BugSpawner spawner;
    public LooseStone[] stones;
    [Tooltip("Percent of stones that hide a bug.")]
    [Range(0, 100)] public float bugChance = 30;

    int day;

    void Start()
    {
        day = clock.Day;
    }

    void Update()
    {
        // The automated walk check needs an empty forest.
        if (clock.walker.testing)
        {
            return;
        }
        if (clock.Day != day)
        {
            day = clock.Day;
            foreach (LooseStone stone in stones)
            {
                stone.needsReset = true;
            }
        }
        foreach (LooseStone stone in stones)
        {
            if (grabber.Held == stone.Body)
            {
                stone.Loosen();
                if (!stone.looked && !stone.needsReset && stone.IsClear())
                {
                    LookUnder(stone);
                }
            }
            else if (stone.needsReset)
            {
                // A stone in the player's hand waits until they let go.
                stone.PutBack();
            }
        }
    }

    void LookUnder(LooseStone stone)
    {
        stone.looked = true;
        if (Random.value * 100 < bugChance)
        {
            // Crawl away from the stone, so it isn't dropped on top of the bug.
            Vector3 away = stone.StartPosition - stone.transform.position;
            spawner.SpawnUnderStone(stone.StartPosition, away);
        }
    }
}
