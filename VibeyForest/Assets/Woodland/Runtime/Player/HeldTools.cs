using UnityEngine;

// Brings out the right tool for a job, plays its movement and puts it away again.
// The player never chooses one, so their hands are empty the rest of the time.
// Runs after everything that can ask for a tool, so it starts moving on the same frame.
[DefaultExecutionOrder(60)]
public sealed class HeldTools : MonoBehaviour
{
    public ForestWalker walker;
    public CampGrabber grabber;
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
    [Tooltip("How long a tool takes to come up or go away.")]
    [Min(.05f)] public float switchSeconds = .18f;
    [Min(.05f)] public float netSeconds = .45f;
    [Min(.05f)] public float pickaxeSeconds = .65f;
    [Min(.05f)] public float shovelSeconds = .85f;
    [Tooltip("The shovel waits this long before it goes away, because a crack takes a few digs.")]
    [Min(0)] public float shovelWaitSeconds = 1.2f;
    [Tooltip("How far the tool bobs while walking, in metres.")]
    [Min(0)] public float bobSize = .009f;
    [Tooltip("How far the longer net moves up in the hand, in the model's own size.")]
    [Min(0)] public float longNetShift = .2f;

    // The tool on screen. None once it has been lowered all the way.
    ToolKind shown = ToolKind.None;
    // 0 is out of sight and 1 is all the way up.
    float raised;
    bool swinging;
    float swingTime;
    // When the tool goes away after its last swing.
    float waitEnds;
    float bobTime;
    float bobAmount;
    Vector3 lastPlace;

    // How much of a swing has passed when the tool reaches what it's aimed at.
    const float NetHit = .4f;
    const float PickaxeHit = .55f;
    const float ShovelHit = .35f;

    internal ToolKind Shown => shown;
    internal bool IsSwinging => swinging;

    // Starts a swing with the right tool. Returns how many seconds it takes to land.
    internal float Use(ToolJob job)
    {
        ToolKind tool = ToolBook.For(job);
        if (shown != tool)
        {
            raised = 0;
            Show(tool);
        }
        swinging = true;
        swingTime = 0;
        if (tool == ToolKind.Net)
        {
            return netSeconds * NetHit;
        }
        else if (tool == ToolKind.Pickaxe)
        {
            return pickaxeSeconds * PickaxeHit;
        }
        else
        {
            return shovelSeconds * ShovelHit;
        }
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
        waitEnds = 0;
        Show(ToolKind.None);
    }

    void Update()
    {
        // The automated walk check never holds anything.
        if (walker.testing)
        {
            return;
        }
        if (grabber.Held || walker.asleep)
        {
            // Their hands are full, or they're in bed.
            swinging = false;
            waitEnds = 0;
        }
        Swing();
        RaiseOrLower();
        Bob();
        MoveHand();
    }

    void Swing()
    {
        if (!swinging)
        {
            return;
        }
        swingTime += Time.deltaTime / SwingSeconds();
        if (swingTime >= 1)
        {
            swinging = false;
            if (shown == ToolKind.Shovel)
            {
                waitEnds = Time.time + shovelWaitSeconds;
            }
        }
    }

    void RaiseOrLower()
    {
        float target = 0;
        if (swinging || Time.time < waitEnds)
        {
            target = 1;
        }
        raised = Mathf.MoveTowards(raised, target, Time.deltaTime / switchSeconds);
        if (raised <= 0 && target == 0 && shown != ToolKind.None)
        {
            Show(ToolKind.None);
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
