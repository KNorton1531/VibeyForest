using UnityEngine;

// The opening: drag the backpack from the boat to camp, unpack it, then set up what was inside.
// CampWork handles holding the mouse, and CampObjectives shows what to do next.
public sealed class CampSetup : MonoBehaviour
{
    const string StartReadyKey = "VibeyForest.StartWithCampReady";

    public ForestTime clock;
    public ForestWalker walker;
    public CampGrabber grabber;
    public CampWork work;
    public CampObjectives objectives;
    public CampCompass compass;
    public CampSupply backpack;
    public CampSupply[] supplies;
    [Tooltip("Places around the backpack where unpacked items can land. Spare ones avoid the player.")]
    public Transform[] unpackSpots;
    public CampSupply lantern;
    public BoxCollider tent;
    public Transform shoreStart;
    public Transform campStart;
    [Tooltip("Anything that falls below this height goes back to where it started. The lake surface is at 0.")]
    public float lowestHeight = -.1f;
    [Tooltip("Upward speed of items as they pop out of the backpack.")]
    [Min(0)] public float popSpeed = 1.5f;
    [Min(1)] public float messageSeconds = 6;

    string message = "";
    float messageEnds;
    GUIStyle messageStyle;

    // Remembered between runs, for testing.
    public static bool StartReady
    {
        get
        {
            return PlayerPrefs.GetInt(StartReadyKey, 0) == 1;
        }
        set
        {
            int saved = 0;
            if (value)
            {
                saved = 1;
            }
            PlayerPrefs.SetInt(StartReadyKey, saved);
            PlayerPrefs.Save();
        }
    }

    public bool Ready
    {
        get
        {
            foreach (CampSupply supply in supplies)
            {
                if (!supply.placed)
                {
                    return false;
                }
            }
            return true;
        }
    }

    void Start()
    {
        string[] arguments = System.Environment.GetCommandLineArgs();
        bool skip = System.Array.Exists(arguments, a => a == "-skipCamp");
        // The automated walk check always needs a finished camp.
        if (walker.testing || skip || StartReady)
        {
            FinishCamp();
        }
        else
        {
            Restart();
        }
    }

    // The backpack and everything inside it.
    public System.Collections.Generic.IEnumerable<CampSupply> Everything()
    {
        yield return backpack;
        foreach (CampSupply supply in supplies)
        {
            yield return supply;
        }
    }

    public void Restart()
    {
        grabber.Release();
        work.Cancel();
        compass.Hide();
        messageEnds = 0;
        // The day stays the same, so the stones and trees wouldn't refill by themselves.
        StoneField stones = FindAnyObjectByType<StoneField>();
        if (stones != null)
        {
            stones.Refill();
        }
        TreeBugs trees = FindAnyObjectByType<TreeBugs>();
        if (trees != null)
        {
            trees.Refill();
        }
        foreach (CampSupply supply in supplies)
        {
            supply.PutAway();
        }
        backpack.PutOut();
        // Let the player walk through the bag, so it can't get wedged against their legs.
        foreach (Collider part in backpack.GetComponents<Collider>())
        {
            Physics.IgnoreCollision(part, walker.GetComponent<CharacterController>());
        }
        walker.StartAt(shoreStart);
        clock.SetHour(clock.startHour);
        clock.held = true;
        objectives.Begin();
    }

    // Used by the debug button and by every way of starting with camp ready.
    public void Skip()
    {
        FinishCamp();
        ShowMessage("Camp is ready");
    }

    void FinishCamp()
    {
        grabber.Release();
        work.Cancel();
        objectives.Clear();
        compass.Hide();
        backpack.Place();
        foreach (CampSupply supply in supplies)
        {
            if (!supply.placed)
            {
                supply.Place();
            }
        }
        clock.held = false;
        walker.StartAt(campStart);
    }

    void FixedUpdate()
    {
        // Sprinting would outrun the backpack and drop it.
        walker.canSprint = !IsHeld(backpack);
        if (!backpack.placed)
        {
            if (!backpack.settled)
            {
                ReturnIfLost(backpack);
                if (backpack.IsNearGhost())
                {
                    SettleBackpack();
                }
            }
            return;
        }
        foreach (CampSupply supply in supplies)
        {
            if (supply.placed || supply.settled)
            {
                continue;
            }
            ReturnIfLost(supply);
            if (supply.IsNearGhost())
            {
                ReleaseIfHeld(supply);
                if (supply.workSeconds > 0)
                {
                    supply.Settle(supply.ghost.transform.position + Vector3.up * supply.restHeight);
                }
                else
                {
                    PlaceSupply(supply);
                }
            }
        }
    }

    void ReturnIfLost(CampSupply supply)
    {
        if (supply.transform.position.y < lowestHeight)
        {
            ReleaseIfHeld(supply);
            supply.GoHome();
        }
    }

    void SettleBackpack()
    {
        ReleaseIfHeld(backpack);
        backpack.Settle(backpack.ghost.transform.position);
        backpack.ghost.SetActive(false);
        objectives.Complete(CampTask.FindCamp);
    }

    // CampWork calls this once the player has held left click for long enough.
    public void FinishWork(CampSupply supply)
    {
        if (supply == backpack)
        {
            Unpack();
        }
        else
        {
            PlaceSupply(supply);
        }
    }

    void Unpack()
    {
        backpack.Place();
        int next = 0;
        for (int i = 0; i < supplies.Length; i++)
        {
            // Skip blocked spots while there are still enough left for the other items.
            int itemsLeft = supplies.Length - i;
            while (unpackSpots.Length - next > itemsLeft && !IsClear(unpackSpots[next]))
            {
                next++;
            }
            supplies[i].home = unpackSpots[next];
            supplies[i].PutOut();
            supplies[i].GetComponent<Rigidbody>().linearVelocity = Vector3.up * popSpeed;
            next++;
        }
        objectives.Complete(backpack.task);
    }

    // True when neither the player nor a loose rock is on this spot.
    bool IsClear(Transform spot)
    {
        Vector3 gap = spot.position - walker.transform.position;
        gap.y = 0;
        bool playerClear = gap.magnitude > 1;
        bool nothingThere = !Physics.CheckSphere(spot.position + Vector3.up * .5f, .4f);
        return playerClear && nothingThere;
    }

    void PlaceSupply(CampSupply supply)
    {
        supply.Place();
        objectives.Complete(supply.task);
        if (supply.finished == tent.transform.parent.gameObject)
        {
            KeepPlayerOutOfTent();
        }
        if (supply == lantern)
        {
            clock.held = false;
        }
        if (Ready)
        {
            ShowMessage("Camp is ready");
        }
    }

    void ReleaseIfHeld(CampSupply supply)
    {
        if (IsHeld(supply))
        {
            grabber.Release();
        }
    }

    bool IsHeld(CampSupply supply)
    {
        return grabber.Held && grabber.Held.gameObject == supply.gameObject;
    }

    // The tent is solid, so step the player out in front if it appears around them.
    void KeepPlayerOutOfTent()
    {
        const float playerSpace = .5f;
        Vector3 player = tent.transform.InverseTransformPoint(walker.transform.position);
        Vector3 half = tent.size * .5f;
        bool insideWidth = Mathf.Abs(player.x) < half.x + playerSpace;
        bool insideLength = Mathf.Abs(player.z) < half.z + playerSpace;
        if (insideWidth && insideLength)
        {
            Vector3 front = tent.transform.TransformPoint(0, 0, -half.z - playerSpace - .2f);
            front.y = campStart.position.y;
            walker.Teleport(front);
        }
    }

    void ShowMessage(string text)
    {
        ShowMessage(text, messageSeconds);
    }

    public void ShowMessage(string text, float seconds)
    {
        message = text;
        messageEnds = Time.time + seconds;
    }

    void OnGUI()
    {
        float left = messageEnds - Time.time;
        if (Event.current.type != EventType.Repaint || clock.MenuOpen || left <= 0)
        {
            return;
        }
        if (messageStyle == null)
        {
            messageStyle = new GUIStyle(GUI.skin.label);
            messageStyle.alignment = TextAnchor.MiddleCenter;
        }
        messageStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height / 32f), 16, 40);

        // Fade out over the last second and a half.
        float alpha = Mathf.Clamp01(left / 1.5f);
        var area = new Rect(0, Screen.height * .72f, Screen.width, 60);
        var shadow = new Rect(area.x + 2, area.y + 2, area.width, area.height);
        messageStyle.normal.textColor = new Color(0, 0, 0, .85f * alpha);
        GUI.Label(shadow, message, messageStyle);
        messageStyle.normal.textColor = new Color(1, .96f, .85f, alpha);
        GUI.Label(area, message, messageStyle);
    }
}
