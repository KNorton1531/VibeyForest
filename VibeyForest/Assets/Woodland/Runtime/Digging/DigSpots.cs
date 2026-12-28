using UnityEngine;
using UnityEngine.InputSystem;

// Glowing cracks in the ground, and digging them up with the shovel.
// Forest > Install Dig Spots finds the places and saves them in order around the trail.
// Runs after everything else that can use a click, and before HeldTools swings the shovel.
[DefaultExecutionOrder(45)]
public sealed class DigSpots : MonoBehaviour
{
    public CampSetup camp;
    public HeldTools tools;
    public BugCatcher catcher;
    public DigSpot[] spots;
    [Tooltip("How many spots glow each day.")]
    [Min(0)] public int spotsPerDay = 6;
    [Min(1)] public float reach = 3.2f;
    [Tooltip("How far the centre dot can be from the middle of the cracks, in metres.")]
    [Min(.05f)] public float aimRadius = .5f;
    [Min(1)] public float messageSeconds = 8;

    // What a spot looks like after 0, 1, 2 and 3 digs.
    public Mesh[] looks;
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
        // Shows the text below, and stops the held tool from swinging by itself.
        camp.walker.UseAim();
        string reason = WhyNot();
        if (reason != "")
        {
            prompt = reason;
            return;
        }
        if (aimed.digs == 0)
        {
            prompt = "Dig here";
        }
        else
        {
            prompt = "Keep digging";
        }
        Mouse mouse = Mouse.current;
        // The shovel can't start again until its last swing is over, so fast clicks don't help.
        if (mouse != null && mouse.leftButton.wasPressedThisFrame && tools.ShovelIsReady)
        {
            digging = aimed;
            hitTime = Time.time + tools.SwingShovel();
        }
    }

    void FinishSwing()
    {
        camp.walker.UseAim();
        if (tools.Selected != ToolKind.Shovel || camp.walker.asleep)
        {
            // Put away halfway through, so it never reached the ground.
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
        // Holding something, or another job such as the crate, comes first.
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

    // The reason nothing can be dug up, or nothing when it can.
    string WhyNot()
    {
        if (tools.Selected != ToolKind.Shovel)
        {
            return "Hold Q and choose your shovel";
        }
        return catcher.NoRoomReason();
    }

    void Dig(DigSpot spot)
    {
        bool last = spot.digs == DigSpot.DigsNeeded - 1;
        if (last && !TakeFind(spot))
        {
            // No room after all, so the find stays in the ground.
            return;
        }
        spot.digs++;
        spot.Show(looks[spot.digs]);
        DirtPuff.Make(clod, spot.shape.GetComponent<MeshRenderer>().sharedMaterial, spot.Middle);
    }

    // Returns false when there is nowhere to put it.
    bool TakeFind(DigSpot spot)
    {
        string reason = catcher.NoRoomReason();
        if (reason != "")
        {
            catcher.ShowNote(reason);
            return false;
        }
        ItemKind kind = DigTable.RollKind(Random.value);
        if (kind == ItemKind.Bone)
        {
            TakeBone(spot, DigTable.RollBone(catcher.log, Random.value));
        }
        // Other kinds of find go here.
        camp.objectives.Add(CampTask.DigUp, 1);
        return true;
    }

    void TakeBone(DigSpot spot, BoneType bone)
    {
        CollectionLog log = catcher.log;
        catcher.inventory.Add(ItemKind.Bone, bone.id, bone.length);
        FindResult result = log.Record(bone.id, bone.length);
        string detail = CollectionLog.SizeText(bone.length) + "   " + BoneBook.AnimalName(bone.animal, log);
        if (result == FindResult.New)
        {
            detail += "   New discovery!";
            Celebrate(bone, log);
        }
        catcher.ShowMessage(bone.name, detail);
        FindPop.Make(new BoneModel().Make(bone), spot.shape.GetComponent<MeshRenderer>().sharedMaterial,
            spot.Middle, camp.walker.eyes.transform);
    }

    // Only for a bone that wasn't in the book before.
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
    }

    // Splits the trail into equal parts and uses one place in each, so the cracks are spread out.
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
        int count = Mathf.Min(spotsPerDay, spots.Length);
        for (int i = 0; i < count; i++)
        {
            int first = i * spots.Length / count;
            int end = (i + 1) * spots.Length / count;
            spots[Random.Range(first, end)].Show(looks[0]);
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
