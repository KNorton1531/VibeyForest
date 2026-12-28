using UnityEngine;

// Where the backpack is on its way from the boat to being unpacked.
public enum BackpackPlace { ByBoat, Worn, AtCamp }

// The opening: wear the backpack from the boat to camp, unpack it, then set up what was inside.
// CampWork handles holding the mouse, and CampObjectives shows what to do next and saves it.
public sealed class CampSetup : MonoBehaviour
{
    const string StartReadyKey = "VibeyForest.StartWithCampReady";

    public ForestTime clock;
    public ForestWalker walker;
    public CampGrabber grabber;
    public CampWork work;
    public CampObjectives objectives;
    public CampCompass compass;
    public CampUpgrades upgrades;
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

    BackpackPlace backpackPlace;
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

    // The inventory bar only makes sense once there is a bag to put things in.
    public bool HasBackpack => backpackPlace != BackpackPlace.ByBoat;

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
        objectives.Load();
        // The automated walk check always needs a finished camp.
        if (walker.testing)
        {
            objectives.FinishAll();
            FinishCamp();
        }
        else if (skip || StartReady)
        {
            SkipOpening();
        }
        else if (CampIsSaved())
        {
            Continue();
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

    // Camp itself is only saved once all of it is built.
    bool CampIsSaved()
    {
        return objectives.IsDone(CampTask.PitchTent) && objectives.IsDone(CampTask.BuildFire)
            && objectives.IsDone(CampTask.HangLantern);
    }

    void Continue()
    {
        FinishCamp();
        // Before the first night it's still the afternoon you arrived.
        if (objectives.IsDone(CampTask.Rest))
        {
            clock.StartDay(objectives.SavedDay);
        }
    }

    public void Restart()
    {
        grabber.Release();
        work.Cancel();
        compass.Hide();
        messageEnds = 0;
        upgrades.Clear();
        RefillSpots();
        foreach (CampSupply supply in supplies)
        {
            supply.PutAway();
        }
        backpack.PutOut();
        backpack.Settle(backpack.home.position + backpack.home.up * backpack.restHeight, backpack.home.rotation);
        SetBackpackWork(BackpackPlace.ByBoat, 1, "Hold to put on your backpack");
        LetPlayerThroughBackpack();
        walker.StartAt(shoreStart);
        clock.StartDay(1);
        clock.SetHour(clock.startHour);
        clock.held = true;
        objectives.Begin();
    }

    // The day may stay the same, so the stones, trees and glowing cracks wouldn't refill by themselves.
    // The F1 button uses this too.
    public void RefillSpots()
    {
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
        DigSpots digs = FindAnyObjectByType<DigSpots>();
        if (digs != null)
        {
            digs.Refill();
        }
    }

    void SetBackpackWork(BackpackPlace place, float seconds, string prompt)
    {
        backpackPlace = place;
        backpack.workSeconds = seconds;
        backpack.prompt = prompt;
    }

    // So it can't get wedged against their legs. Unity forgets this whenever the bag is switched off.
    void LetPlayerThroughBackpack()
    {
        foreach (Collider part in backpack.GetComponents<Collider>())
        {
            Physics.IgnoreCollision(part, walker.GetComponent<CharacterController>());
        }
    }

    // Used by the debug button and by every way of starting with the opening finished.
    public void SkipOpening()
    {
        int day = clock.Day;
        // The laptop is the last page, so this also works out the day it would arrive.
        objectives.JumpTo(CampTask.UseLaptop);
        day = Mathf.Max(day, objectives.PageDay);
        objectives.FinishAll();
        FinishCamp();
        if (clock.Day != day)
        {
            clock.StartDay(day);
        }
        objectives.Save();
        ShowMessage("Camp is ready");
    }

    // Debug buttons use this to start from any step after camp is built.
    public void JumpTo(CampTask task)
    {
        FinishCamp();
        objectives.JumpTo(task);
        clock.StartDay(objectives.PageDay);
        if (task == CampTask.Rest)
        {
            clock.SetHour(clock.startHour);
        }
        RefillSpots();
        objectives.Save();
    }

    // TentSleep calls this while the screen is black.
    public void StartNewDay()
    {
        if (objectives.IsDone(CampTask.Rest))
        {
            clock.StartNextDay();
        }
        else
        {
            // The afternoon you arrive doesn't count, so the first morning is day 1.
            clock.StartDay(1);
            upgrades.research.StudyCrate();
            objectives.Complete(CampTask.Rest);
            RefillSpots();
        }
    }

    void FinishCamp()
    {
        grabber.Release();
        work.Cancel();
        compass.Hide();
        backpack.Place();
        backpackPlace = BackpackPlace.AtCamp;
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
        if (!backpack.placed)
        {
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

    void PutOnBackpack()
    {
        backpack.Wear();
        SetBackpackWork(BackpackPlace.Worn, .6f, "Hold to put down your backpack");
        objectives.Complete(CampTask.WearBackpack);
    }

    void PutDownBackpack()
    {
        backpack.worn = false;
        backpack.gameObject.SetActive(true);
        backpack.Settle(backpack.ghost.transform.position);
        backpack.ghost.SetActive(false);
        SetBackpackWork(BackpackPlace.AtCamp, 2, "Hold to unpack");
        LetPlayerThroughBackpack();
        objectives.Complete(CampTask.FindCamp);
    }

    // CampWork calls this once the player has held left click for long enough.
    public void FinishWork(CampSupply supply)
    {
        if (supply == backpack)
        {
            if (backpackPlace == BackpackPlace.ByBoat)
            {
                PutOnBackpack();
            }
            else if (backpackPlace == BackpackPlace.Worn)
            {
                PutDownBackpack();
            }
            else
            {
                Unpack();
            }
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
            ShowMessage("Camp is ready. You've earned a rest.");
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
