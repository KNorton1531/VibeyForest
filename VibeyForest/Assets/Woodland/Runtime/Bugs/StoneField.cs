using UnityEngine;

// Watches the loose stones. The first time each one is lifted in a day, there may be a bug underneath.
// Runs after CampGrabber, so it sees a grab on the same frame.
[DefaultExecutionOrder(50)]
public sealed class StoneField : MonoBehaviour
{
    public ForestTime clock;
    public CampGrabber grabber;
    public BugSpawner spawner;
    public CampObjectives objectives;
    public LooseStone[] stones;
    [Tooltip("Percent of stones that hide a bug.")]
    [Range(0, 100)] public float bugChance = 30;

    int day;
    Season season;
    BugCatcher catcher;

    void Start()
    {
        day = clock.Day;
        season = clock.Current;
        catcher = spawner.GetComponent<BugCatcher>();
    }

    // Put every stone back and make it worth checking again.
    // Used for a new day, a new season, restarting the opening and the F1 button.
    public void Refill()
    {
        foreach (LooseStone stone in stones)
        {
            stone.needsReset = true;
        }
    }

    void Update()
    {
        // The automated walk check needs an empty forest.
        if (clock.walker.testing)
        {
            return;
        }
        if (clock.Day != day || clock.Current != season)
        {
            day = clock.Day;
            season = clock.Current;
            Refill();
        }
        foreach (LooseStone stone in stones)
        {
            if (grabber.Held == stone.Body)
            {
                stone.Loosen();
                if (!stone.told && !stone.needsReset && stone.IsClear())
                {
                    // Only say something once each time it is picked up.
                    stone.told = true;
                    if (stone.looked)
                    {
                        catcher.ShowNote("Already checked today");
                    }
                    else
                    {
                        LookUnder(stone);
                    }
                }
            }
            else
            {
                stone.told = false;
                if (stone.needsReset)
                {
                    // A stone in the player's hand waits until they let go.
                    stone.PutBack();
                }
            }
        }
    }

    void LookUnder(LooseStone stone)
    {
        stone.looked = true;
        objectives.Add(CampTask.LookUnderStones, 1);
        string found = "nothing";
        if (Random.value * 100 < bugChance)
        {
            // Crawl away from the stone, so it isn't dropped on top of the bug.
            Vector3 away = stone.StartPosition - stone.transform.position;
            Bug bug = spawner.SpawnUnderStone(stone.StartPosition, away);
            found = bug.Type.name;
            // Bugs can't be caught with full hands, and the stone may be hiding it.
            catcher.ShowMessage("Something was hiding there!", "Let go of the stone, then click the bug");
        }
        else
        {
            catcher.ShowNote("Nothing under this one");
        }
#if UNITY_EDITOR
        Debug.Log("Stone: " + found);
#endif
    }
}
