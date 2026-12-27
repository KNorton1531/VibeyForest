using UnityEngine;

// The opening: carry three supplies from the boat and place them to set up camp.
public sealed class CampSetup : MonoBehaviour
{
    const string StartReadyKey = "VibeyForest.StartWithCampReady";

    public ForestTime clock;
    public ForestWalker walker;
    public CampGrabber grabber;
    public CampSupply[] supplies;
    public CampSupply lantern;
    public BoxCollider tent;
    public Transform shoreStart;
    public Transform campStart;
    [Tooltip("Supplies that fall below this height go back to the boat. The lake surface is at 0.")]
    public float lowestHeight = -.1f;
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

    public void Restart()
    {
        grabber.Release();
        foreach (CampSupply supply in supplies)
        {
            supply.Restore();
        }
        walker.StartAt(shoreStart);
        clock.SetHour(clock.startHour);
        clock.held = true;
        ShowMessage("Carry your supplies up to the clearing");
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
        foreach (CampSupply supply in supplies)
        {
            if (supply.placed)
            {
                continue;
            }
            if (supply.transform.position.y < lowestHeight)
            {
                ReleaseIfHeld(supply);
                supply.ReturnToBoat();
            }
            else if (supply.IsNearGhost())
            {
                PlaceSupply(supply);
            }
        }
    }

    void PlaceSupply(CampSupply supply)
    {
        ReleaseIfHeld(supply);
        supply.Place();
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
        if (grabber.Held && grabber.Held.gameObject == supply.gameObject)
        {
            grabber.Release();
        }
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
        message = text;
        messageEnds = Time.time + messageSeconds;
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
