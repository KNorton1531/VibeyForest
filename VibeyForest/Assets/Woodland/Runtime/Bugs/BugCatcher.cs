using UnityEngine;
using UnityEngine.InputSystem;

// Aim the centre dot near a bug and click to catch it.
[DefaultExecutionOrder(10)]
public sealed class BugCatcher : MonoBehaviour
{
    public ForestWalker walker;
    public CampGrabber grabber;
    public BugSpawner spawner;
    public CollectionLog log;
    public Inventory inventory;
    public CampUpgrades upgrades;
    public CampObjectives objectives;
    public HeldTools tools;
    [Min(1)] public float reach = 3.4f;
    [Tooltip("Extra reach from the longer net, in metres.")]
    [Min(0)] public float longNetReach = 1.2f;
    [Tooltip("How far the centre dot can be from the bug, in metres.")]
    [Min(.05f)] public float aimRadius = .45f;
    [Min(1)] public float messageSeconds = 4;

    Bug aimed;
    string title = "";
    string detail = "";
    float messageEnds;
    // A small line of text for things that matter less, like an empty stone.
    const float NoteSeconds = 2;
    string note = "";
    float noteEnds;
    int catchFrame = -1;
    // Why the bug under the dot can't be caught. Empty when it can, or when there isn't one.
    string blocked = "";

    // HeldTools reads these two, so the net swings once for a catch and not at all for a blocked one.
    internal bool CaughtNow => catchFrame == Time.frameCount;
    internal bool IsBlocked => blocked != "";

    // True when left click belongs to a bug, so TentSleep leaves it alone.
    internal bool UsingClick => aimed != null || catchFrame == Time.frameCount;

    void Update()
    {
        aimed = null;
        blocked = "";
        if (walker.testing || !walker.CanInteract || grabber.Held)
        {
            return;
        }
        aimed = FindBug();
        Mouse mouse = Mouse.current;
        // The net comes in the first supply crate.
        if (aimed != null && !objectives.IsDone(CampTask.OpenTools))
        {
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                ShowNote("You'll need a net for that");
            }
            aimed = null;
        }
        if (aimed != null)
        {
            blocked = WhyNot(aimed);
            if (blocked != "")
            {
                // Leave the click alone, so a passing bug never gets in the way of the crate or tent.
                aimed = null;
            }
        }
        if (aimed != null && mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            Catch(aimed);
            catchFrame = Time.frameCount;
            // The same click shouldn't also pick up the stone behind the bug.
            grabber.IgnoreClick();
            aimed = null;
        }
    }

    // The reason this bug can't be caught, or nothing when it can.
    string WhyNot(Bug bug)
    {
        if (tools.Selected != ToolKind.Net)
        {
            return "Hold Q and choose your net";
        }
        // Test bugs are never saved, so they don't need any room.
        if (bug.IsTest)
        {
            return "";
        }
        return NoRoomReason();
    }

    // Why nothing else can be picked up, or nothing when it can. Digging uses this too.
    internal string NoRoomReason()
    {
        if (upgrades.research.CrateRoom == 0)
        {
            return "The crate is full for today. Get some sleep.";
        }
        if (inventory.IsFull)
        {
            return "Your bag is full. Pack your finds at camp.";
        }
        return "";
    }

    Bug FindBug()
    {
        Bug best = null;
        float bestMiss = aimRadius;
        float furthest = reach;
        if (upgrades.Has(UpgradeBook.LongNet))
        {
            furthest += longNetReach;
        }
        Transform eyes = walker.eyes.transform;
        foreach (Bug bug in spawner.Bugs)
        {
            if (bug == null)
            {
                continue;
            }
            Vector3 gap = bug.transform.position - eyes.position;
            float forward = Vector3.Dot(gap, eyes.forward);
            float miss = (gap - eyes.forward * forward).magnitude;
            if (forward <= 0 || gap.magnitude > furthest || miss > bestMiss)
            {
                continue;
            }
            // No catching through trees and rocks.
            if (!Physics.Linecast(eyes.position, bug.CatchPoint))
            {
                best = bug;
                bestMiss = miss;
            }
        }
        return best;
    }

    void Catch(Bug bug)
    {
        title = bug.Type.name;
        detail = CollectionLog.SizeText(bug.Size) + "   " + bug.Type.rarity;
        if (bug.IsTest)
        {
            detail += "   Test bug, not saved";
        }
        else
        {
            FindResult result = log.Record(bug.Type.id, bug.Size);
            if (result == FindResult.New)
            {
                detail += "   New discovery!";
            }
            else if (result == FindResult.Biggest)
            {
                detail += "   Your biggest yet!";
            }
            inventory.Add(ItemKind.Bug, bug.Type.id, bug.Size);
            objectives.Add(CampTask.CatchBug, 1);
            objectives.Add(CampTask.CatchMore, 1);
        }
        ShowMessage(title, detail);
        spawner.Remove(bug);
    }

    public void ShowMessage(string newTitle, string newDetail)
    {
        title = newTitle;
        detail = newDetail;
        messageEnds = Time.time + messageSeconds;
    }

    public void ShowNote(string text)
    {
        note = text;
        noteEnds = Time.time + NoteSeconds;
    }

    void OnGUI()
    {
        if (Event.current.type != EventType.Repaint)
        {
            return;
        }
        float scale = GameHud.Scale();
        Matrix4x4 oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
        float middle = Screen.width / scale * .5f;
        float screenHeight = Screen.height / scale;

        if (aimed != null)
        {
            string label = "Catch it!";
            if (log.Find(aimed.Type.id) != null)
            {
                label = "Catch " + aimed.Type.name;
            }
            GameHud.ShadowText(new Rect(middle - 150, screenHeight * .5f + 14, 300, 20), label, 14, GameHud.Cream, 1);
        }
        else if (blocked != "" && walker.CanInteract && !walker.AimIsUsed)
        {
            // Anything else under the dot shows its own text in the same place.
            GameHud.ShadowText(new Rect(middle - 150, screenHeight * .5f + 14, 300, 20), blocked, 14,
                GameHud.Cream, 1);
        }

        float left = messageEnds - Time.time;
        if (left > 0)
        {
            float alpha = Mathf.Clamp01(left);
            Rect box = new(middle - 190, screenHeight * .6f, 380, 58);
            GameHud.Panel(box, alpha);
            GameHud.Text(new Rect(box.x, box.y + 9, box.width, 22), title, 17, GameHud.Accent, alpha,
                TextAnchor.MiddleCenter);
            GameHud.Text(new Rect(box.x, box.y + 32, box.width, 18), detail, 12, GameHud.Cream, alpha,
                TextAnchor.MiddleCenter);
        }
        else if (noteEnds > Time.time)
        {
            float alpha = Mathf.Clamp01((noteEnds - Time.time) * 2);
            GameHud.ShadowText(new Rect(middle - 150, screenHeight * .6f, 300, 20), note, 14, GameHud.Cream, alpha);
        }
        GUI.matrix = oldMatrix;
    }
}
