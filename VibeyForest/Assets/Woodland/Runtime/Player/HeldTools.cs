using UnityEngine;
using UnityEngine.InputSystem;

// Shows the chosen tool in the player's hand and plays its movement on left click.
// Runs after everything that can use a click, so it only swings when nothing else wanted it.
[DefaultExecutionOrder(60)]
public sealed class HeldTools : MonoBehaviour
{
    public ForestWalker walker;
    public CampGrabber grabber;
    public BugCatcher catcher;
    public CampObjectives objectives;
    public CampUpgrades upgrades;
    // Follows the camera. This script moves it for the bobbing and the swings.
    public Transform hand;
    // In the same order as ToolBook.All.
    public GameObject[] models;

    [Tooltip("Where the hand sits, in metres from the camera.")]
    public Vector3 handPlace = new(.27f, -.25f, .42f);
    [Tooltip("How the tool leans while it's just being carried.")]
    public Vector3 handTurn = new(32, 0, 4);
    [Min(.05f)] public float switchSeconds = .18f;
    [Min(.05f)] public float netSeconds = .45f;
    [Min(.05f)] public float pickaxeSeconds = .65f;
    [Min(.05f)] public float shovelSeconds = .85f;
    [Tooltip("How far the tool bobs while walking, in metres.")]
    [Min(0)] public float bobSize = .009f;
    [Tooltip("How far the longer net moves up in the hand, in the model's own size.")]
    [Min(0)] public float longNetShift = .2f;

    ToolKind selected = ToolKind.None;
    // The model on screen. It stays behind while it's lowered, and then swaps.
    ToolKind shown = ToolKind.None;
    // 0 is out of sight and 1 is all the way up.
    float raised;
    bool swinging;
    float swingTime;
    float bobTime;
    float bobAmount;
    Vector3 lastPlace;

    public ToolKind Selected => selected;

    // How much of the shovel's swing has passed when the blade hits the ground.
    const float ShovelHit = .35f;

    // True when the shovel is up and its last swing is over. DigSpots uses these two.
    internal bool ShovelIsReady => shown == ToolKind.Shovel && selected == shown && raised >= 1 && !swinging;

    // Starts a swing, and returns how many seconds it takes to reach the ground.
    internal float SwingShovel()
    {
        swinging = true;
        swingTime = 0;
        return shovelSeconds * ShovelHit;
    }

    // The tools come in the first supply crate.
    public bool HasTools => objectives.IsDone(CampTask.OpenTools);

    void Awake()
    {
        // Keeps the surface markings fixed to the tool while it moves.
        MaterialPropertyBlock properties = new();
        properties.SetFloat("_PropLocalDetail", 1);
        foreach (GameObject model in models)
        {
            model.GetComponent<MeshRenderer>().SetPropertyBlock(properties);
        }
    }

    void OnEnable()
    {
        PutAway();
        lastPlace = walker.transform.position;
    }

    void OnDisable()
    {
        PutAway();
    }

    void PutAway()
    {
        raised = 0;
        swinging = false;
        Show(ToolKind.None);
    }

    public void Select(ToolKind tool)
    {
        selected = tool;
    }

    void Update()
    {
        // The automated walk check never holds anything.
        if (walker.testing)
        {
            return;
        }
        if (!HasTools)
        {
            // Restarting the opening takes them away again.
            selected = ToolKind.None;
        }
        RaiseOrLower();
        Swing();
        Bob();
        MoveHand();
    }

    void RaiseOrLower()
    {
        // Out of the way while carrying something or sleeping.
        bool wanted = shown == selected && !grabber.Held && !walker.asleep;
        float target = 0;
        if (wanted)
        {
            target = 1;
        }
        raised = Mathf.MoveTowards(raised, target, Time.deltaTime / switchSeconds);
        if (raised <= 0 && shown != selected)
        {
            swinging = false;
            Show(selected);
        }
    }

    void Show(ToolKind tool)
    {
        shown = tool;
        for (int i = 0; i < models.Length; i++)
        {
            if (models[i] != null)
            {
                models[i].SetActive(ToolBook.All[i].kind == tool);
            }
        }
    }

    void Swing()
    {
        if (swinging)
        {
            swingTime += Time.deltaTime / SwingSeconds();
            if (swingTime >= 1)
            {
                swinging = false;
            }
        }
        if (WantsSwing())
        {
            swinging = true;
            swingTime = 0;
        }
    }

    bool WantsSwing()
    {
        if (selected == ToolKind.None || shown != selected)
        {
            return false;
        }
        // A catch always swings the net, even if the last swing hasn't finished.
        if (catcher.CaughtNow)
        {
            return true;
        }
        Mouse mouse = Mouse.current;
        if (swinging || mouse == null || !mouse.leftButton.wasPressedThisFrame)
        {
            return false;
        }
        return walker.CanInteract && !walker.AimIsUsed && !catcher.IsBlocked;
    }

    float SwingSeconds()
    {
        if (shown == ToolKind.Net)
        {
            return netSeconds;
        }
        else if (shown == ToolKind.Pickaxe)
        {
            return pickaxeSeconds;
        }
        else
        {
            return shovelSeconds;
        }
    }

    void Bob()
    {
        Vector3 moved = walker.transform.position - lastPlace;
        lastPlace = walker.transform.position;
        moved.y = 0;
        float distance = moved.magnitude;
        float target = 0;
        // A big jump is the player being moved somewhere else, not a step.
        if (distance > .001f && distance < 1)
        {
            target = 1;
            bobTime += distance * 4;
        }
        bobAmount = Mathf.MoveTowards(bobAmount, target, Time.deltaTime * 5);
    }

    void MoveHand()
    {
        Vector3 place = handPlace;
        Quaternion turn = Quaternion.Euler(handTurn);
        place.x += Mathf.Sin(bobTime) * bobSize * bobAmount;
        place.y -= Mathf.Abs(Mathf.Cos(bobTime)) * bobSize * bobAmount;

        if (swinging)
        {
            AddSwing(ref place, ref turn);
        }

        float lowered = 1 - Mathf.SmoothStep(0, 1, raised);
        place.y -= lowered * .45f;
        turn = Quaternion.Euler(lowered * 25, 0, 0) * turn;
        hand.localPosition = place;
        hand.localRotation = turn;

        // The longer net sits further up in the hand, so more of its handle shows.
        float shift = 0;
        if (upgrades.Has(UpgradeBook.LongNet))
        {
            shift = longNetShift;
        }
        models[1].transform.localPosition = Vector3.up * shift;
    }

    void AddSwing(ref Vector3 place, ref Quaternion turn)
    {
        if (shown == ToolKind.Net)
        {
            // Lean out to the right, then sweep across to the left.
            float back = Pulse(0, .2f, .4f);
            float across = Pulse(.2f, .5f, 1);
            place += new Vector3(.05f * back - .16f * across, .05f * across, .08f * across);
            turn = Quaternion.Euler(22 * across, 0, 58 * across - 22 * back) * turn;
        }
        else if (shown == ToolKind.Pickaxe)
        {
            // Up over the shoulder, then down hard.
            float back = Pulse(0, .35f, .55f);
            float down = Pulse(.35f, .55f, 1);
            place += new Vector3(-.05f * down, .1f * back + .02f * down, .06f * down);
            turn = Quaternion.Euler(62 * down - 48 * back, 0, 0) * turn;
        }
        else
        {
            // Push the blade down into the ground, then lift it out.
            float push = Pulse(0, ShovelHit, .7f);
            float lift = Pulse(.45f, .75f, 1);
            place += new Vector3(-.1f * push, .14f * push + .1f * lift, .1f * push);
            turn = Quaternion.Euler(100 * push + 25 * lift, 0, 0) * turn;
        }
    }

    // Rises smoothly from 0 to 1 at the peak, and back to 0 at the end. Times are parts of the swing.
    float Pulse(float start, float peak, float end)
    {
        if (swingTime < peak)
        {
            return Mathf.SmoothStep(0, 1, Mathf.InverseLerp(start, peak, swingTime));
        }
        else
        {
            return Mathf.SmoothStep(1, 0, Mathf.InverseLerp(peak, end, swingTime));
        }
    }
}
