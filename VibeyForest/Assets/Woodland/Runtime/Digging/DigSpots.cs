using UnityEngine;
using UnityEngine.InputSystem;

// Glowing cracks among the trees. Click one to dig it up, and the shovel comes out by itself.
// Forest > Install Dig Spots finds the places and saves them in order around the island.
// Runs after everything else that can use a click, and before HeldTools moves the shovel.
[DefaultExecutionOrder(45)]
public sealed class DigSpots : MonoBehaviour
{
    public CampSetup camp;
    public HeldTools tools;
    public BugCatcher catcher;
    public DigSpot[] spots;
    [Tooltip("How many spots glow each day. Fewer when there is less than this left to find.")]
    [Min(0)] public int spotsPerDay = 6;
    [Min(1)] public float reach = 3.2f;
    [Tooltip("How far the centre dot can be from the middle of the cracks, in metres.")]
    [Min(.05f)] public float aimRadius = .5f;
    [Min(1)] public float messageSeconds = 8;

    // What the dirt and the bones are drawn with.
    public Material material;
    // One lump of flying dirt.
    public Mesh clod;

    // The spot being dug right now. The shovel takes a moment to reach the ground.
    DigSpot digging;
    float hitTime;
    string prompt = "";

    int day;
    Season season;
    bool hadTools;
    bool needsRefill = true;

    // Used by a new day, a new season, restarting the opening and the F1 button.
    public void Refill()
    {
        needsRefill = true;
    }

    void Update()
    {
        prompt = "";
        if (camp.walker.testing)
        {
            return;
        }
        if (digging != null)
        {
            FinishSwing();
            return;
        }
        DigSpot aimed = FindSpot();
        if (aimed == null)
        {
            return;
        }
        if (aimed.Digs == 0)
        {
            prompt = "Dig here";
        }
        else
        {
            prompt = "Keep digging";
        }
        Mouse mouse = Mouse.current;
        // The shovel can't start again until its last swing is over, so fast clicks don't help.
        if (mouse != null && mouse.leftButton.wasPressedThisFrame && !tools.IsSwinging)
        {
            digging = aimed;
            hitTime = Time.time + tools.Use(ToolJob.Dig);
        }
    }

    void FinishSwing()
    {
        if (tools.Shown != ToolKind.Shovel)
        {
            // The player picked something up or swung the net instead, so it never reached the ground.
            digging = null;
        }
        else if (Time.time >= hitTime)
        {
            Dig(digging);
            digging = null;
        }
    }

    DigSpot FindSpot()
    {
        // Holding something, or another job such as the tent, comes first.
        if (!camp.walker.CanInteract || camp.walker.AimIsUsed || camp.grabber.Held || catcher.UsingClick)
        {
            return null;
        }
        foreach (DigSpot spot in spots)
        {
            if (spot.HasFind && camp.walker.IsLookingAt(spot.Middle, reach, aimRadius)
                && !Physics.Linecast(camp.walker.eyes.transform.position, spot.Middle))
            {
                return spot;
            }
        }
        return null;
    }

    void Dig(DigSpot spot)
    {
        if (spot.Digs == DigSpot.DigsNeeded - 1)
        {
            TakeFind(spot);
        }
        spot.Dig();
        DirtPuff.Make(clod, material, spot.Middle);
    }

    void TakeFind(DigSpot spot)
    {
        DigKind kind = DigTable.RollKind(catcher.log, Random.value);
        if (kind == DigKind.Bone)
        {
            TakeBone(spot, DigTable.RollBone(catcher.log, Random.value));
        }
        // Other kinds of find go here.
        camp.objectives.Add(CampTask.DigUp, 1);
    }

    void TakeBone(DigSpot spot, BoneType bone)
    {
        CollectionLog log = catcher.log;
        // DigTable only picks bones that aren't in the book yet, so this is always a new one.
        log.Record(bone.id, bone.length);
        string detail = CollectionLog.SizeText(bone.length) + "   " + BoneBook.AnimalName(bone.animal, log);
        catcher.ShowMessage(bone.name, detail + "   New discovery!");
        Celebrate(bone, log);
        FindPop.Make(new BoneModel().Make(bone), material, spot.Middle,
            camp.walker.eyes.transform);
    }

    void Celebrate(BoneType bone, CollectionLog log)
    {
        string animal = bone.animal.ToString().ToLowerInvariant();
        if (BoneBook.IsFinished(bone.animal, log))
        {
            camp.ShowMessage("That's every bone! You've built a whole " + animal + ".", messageSeconds);
        }
        else if (bone.id == BoneBook.SkullId(bone.animal))
        {
            camp.ShowMessage("Mystery solved. These are the bones of a " + animal + "!", messageSeconds);
        }
    }

    // Runs after ForestTime has worked out the day.
    void LateUpdate()
    {
        // The automated walk check needs an empty forest.
        if (camp.walker.testing)
        {
            return;
        }
        ForestTime clock = camp.clock;
        if (clock.Day != day || clock.Current != season || tools.HasTools != hadTools)
        {
            Refill();
        }
        if (needsRefill)
        {
            needsRefill = false;
            day = clock.Day;
            season = clock.Current;
            hadTools = tools.HasTools;
            ChooseSpots();
        }
        // With every bone found there is nothing to dig up, so don't leave the player stuck on it.
        if (camp.objectives.IsCurrent(CampTask.DigUp) && DigTable.TotalLeft(catcher.log) == 0)
        {
            camp.objectives.Complete(CampTask.DigUp);
        }
    }

    // The places go around the island in order. This splits them into equal parts and uses one in each,
    // so the cracks are spread out.
    void ChooseSpots()
    {
        // A swing that hasn't landed yet would hit yesterday's spot.
        digging = null;
        foreach (DigSpot spot in spots)
        {
            spot.Hide();
        }
        if (!hadTools)
        {
            return;
        }
        // Every crack has to hold something.
        int count = Mathf.Min(spotsPerDay, spots.Length);
        count = Mathf.Min(count, DigTable.TotalLeft(catcher.log));
        for (int i = 0; i < count; i++)
        {
            int first = i * spots.Length / count;
            int end = (i + 1) * spots.Length / count;
            spots[Random.Range(first, end)].Refill();
        }
    }

    void OnGUI()
    {
        if (Event.current.type == EventType.Repaint && prompt != "" && camp.walker.CanInteract)
        {
            GameHud.AimText(prompt);
        }
    }

    void OnDisable()
    {
        digging = null;
        prompt = "";
    }
}
